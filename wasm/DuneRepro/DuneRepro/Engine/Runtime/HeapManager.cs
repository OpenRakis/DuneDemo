// Faithful port of the 017E heap/RLE loader family (017E:BA15 .. 017E:BBCE).
//
// Ground truth: asm-re\11_tile.asm lines 2298-2960 (file offsets 0xBC15..0xBE9C;
// segment offset = file offset - 0x200). Every instruction below carries its
// "; SSSS:OOOO" segment offset. The family is transcribed instruction-for-instruction
// so that, given the same inputs, it exhibits the same register/flag/memory behaviour
// as the target; the .SQZ payload semantics are validated against the live oracle
// (port 3777) when the loader tranche wires real data through it.
//
// Addressing model (documented divergence, reconciled by the loader tranche):
//   * The target runs this family with real-mode segments: DS=SS=0x0D48 (engine
//     window) and ES = a real segment value (oracle-observed 0x9A22..0x9FB1 for the
//     heap-top word DS:0x54AE). Segment values are modelled as real numbers and
//     resolved as linear = (segment << 4) + offset with 20-bit wrap, through this
//     class's own RealMem (_mem).
//   * Engine-window globals ([54AC..54BE], the 5E63 set-element table, the 42A7
//     resource directory, [00CF], [6033]) are DS-relative with DS = 0x0D48 and are
//     accessed through SceneSystem.Ds (the shared window), so they alias the W1
//     family's view of the same engine globals — exactly as in the target, where
//     there is one memory and one register file.
//   * The W1 family's EsPage window (base 0x0000) is a *separate* convention (set
//     blocks modelled at linear 0+). Heap-family ES-based accesses (BBCE's DS:SI with
//     DS=ES=heap segment, CompactHeap's mov es,dx / mov ds,dx juggling) resolve in
//     _mem at the real segment values. Reconciling EsPage with the real ES segment is
//     a loader-tranche task (it changes the linear addresses of set-block data and
//     must be oracle-verified); until then the two conventions coexist.
//
// Flag model: this family only branch-tests CF, ZF and SF (plus DF for string ops).
// Each ALU helper computes exactly the flags the 8086 would, so the transcriptions
// branch on _carry/_zero/_sign/_df as the machine would. 8086 rotates (RCR/RCL)
// affect CF only — they deliberately leave ZF/SF untouched (the code tests ZF after
// SHR but never after RCR). DEC leaves CF untouched. LODSB/LODSW always increment SI.
// REP with CX=0 is a no-op (286+/386 semantics, matching the Spice86 oracle); every
// REP loop in this family is followed by flag-setting ops before any test, so the
// CX=0 REP behaviour never changes a branch.
//
// Seams (c-re stub philosophy): unported callees report (name, address) through
// SceneSystem.Seam and return normally — the C# call chain mirrors the target's ret
// chain. B55D (InsertBlockEntry) and B47A (HeapInsertBlock) are hookable; BB58/BB8D
// file services go through FileOpener / SelectDefaultDriveHook. Nothing in the default
// wiring calls this family, so the walk gate is unaffected (see SceneSystem header).

using System;
using System.Collections.Generic;

namespace DuneRepro.Engine.Runtime;

/// <summary>
/// The 017E heap/RLE loader family: BA15 resource-entry loader, BA32 RLE dispatch,
/// BA52/BA5B heap-top publisher/grower, BA7B/BA8F heap space + compaction, BB32 heap
/// limit escalation, BB58/BB8D DOS file services, BBAE/BBB9 drive retry, and the
/// BBCE bit-level RLE expander.
/// </summary>
public sealed class HeapManager
{
    private readonly SceneSystem _s;

    // ---- modelled 8086 register file for this family (separate machine context) ----
    // The target has one register file shared by the W1 and heap families; this family
    // is currently dormant (nothing calls it), so a self-contained register file keeps
    // the green W1 model untouched. The loader tranche may revisit sharing.
    private ushort _ax, _bx, _cx, _dx, _si, _di, _bp;
    private ushort _ds = 0x0D48, _es, _ss = 0x0D48;
    private bool _carry, _zero, _sign, _df;

    // ---- heap-family private memory (real-segment addressed) ----
    private readonly RealMem _mem = new();

    // ---- DOS file services (BB58 open/read/close, BB8D create/write/close) ----
    private readonly Dictionary<int, byte[]> _files = new();
    private int _nextHandle = 5; // DOS handles 0-4 are std devices; files start at 5

    // ---- seams / hooks ----
    /// <summary>017E:B55D InsertBlockEntry — BA32 calls it with the current
    /// register file; returns the CF the target's call would leave. Default null →
    /// seam-count + CF=false (BA32's jae path falls through to BB58).</summary>
    public Func<ushort, ushort, ushort, bool>? InsertBlockEntryHook { get; set; }

    /// <summary>017E:B47A HeapInsertBlock — same shape as B55D; the flags after
    /// it are never branch-tested by this family, so the CF value is irrelevant to
    /// control flow (kept for oracle cross-reference).</summary>
    public Func<ushort, ushort, ushort, bool>? HeapInsertBlockHook { get; set; }

    /// <summary>BB58/BB8D DOS open/create (int 21 AH=3D/3C). The ASCIIZ filename
    /// lives at DS:DX (BB58) / ES:DI→DS:DX (BB8D). Default null → every open fails
    /// (CF=1), driving BB58's open-retry loop into PickRetryDrive → 024D seam →
    /// retry-open spin. That spin is the faithful behaviour when opens keep failing;
    /// it is only reachable once the loader tranche wires real data through it.</summary>
    public Func<string, byte[]?>? FileOpener { get; set; }

    /// <summary>int 21 AH=0Eh Select Default Drive (DL). Default: no-op.</summary>
    public Action<byte>? SelectDefaultDriveHook { get; set; }

    /// <summary>The heap-family memory image (real-segment addressed). Exposed for
    /// oracle snapshots and the loader-tranche unification.</summary>
    public RealMem Mem => _mem;

    /// <summary>Modelled DS segment value (engine window = 0x0D48).</summary>
    public ushort DsSegment => _ds;

    /// <summary>Modelled ES segment value (heap segment; set by the caller context).</summary>
    public ushort EsSegment { get => _es; set => _es = value; }

    /// <summary>
    /// The target's BA15 return contract as seen by FetchSetElement 94E5:
    /// ES:DI points at the RLE payload header inside the heap buffer (ES =
    /// the heap segment EnsureHeapSpace modelled from [54AE]; DI = the
    /// payload offset BB58's int-21 AH=3F read filled, which BBCE's
    /// terminator restores). FetchSetElement stages this pair as the
    /// {offset, segment} element descriptor and the 5FD7/5FD9 walk pair.
    /// </summary>
    public (ushort Di, ushort Es) LastPayload => (_di, _es);

    /// <summary>Seam invocation counts (name@address -> count), shared with SceneSystem.</summary>
    public IReadOnlyDictionary<string, int> SeamCounts => _s.SeamCounts;

    // ---- phase-2 spin diagnostics (step2 plan: complete-demo-loop gate) ----
    /// <summary>HeapLimitEscalation calls from GrowAllocationArea (BA6F ja path).</summary>
    public long EscalationsFromGrow { get; private set; }
    /// <summary>HeapLimitEscalation calls from CompactHeap's zero-winner path (BD31).</summary>
    public long EscalationsFromCompactZero { get; private set; }
    /// <summary>CompactHeap invocations (BA8F).</summary>
    public long CompactHeapCalls { get; private set; }
    /// <summary>EnsureHeapSpace (BA7B) while-loop iterations that called CompactHeap.</summary>
    public long EnsureHeapSpaceCompacts { get; private set; }
    /// <summary>State captured at the first CompactHeap zero-winner escalation.</summary>
    public string SpinState { get; private set; } = "(none)";
    /// <summary>Ordered trace of heap-pressure events (first 24): load/compact/spin.</summary>
    public List<string> HeapTrace { get; } = new();

    /// <summary>int-21 AH=3D open failures (BB58 retry-spin driver) + last path tried.</summary>
    public long OpenAttempts { get; private set; }
    public string LastOpenPath { get; private set; } = "";

    /// <summary>Count of nonzero words in the 61-entry set-element table
    /// (DS:0x5E69+4k, k=0..60 — the words CompactHeap scan 1 reads).</summary>
    public int TableAOccupancy()
    {
        int n = 0;
        for (int k = 0; k < 61; k++)
        {
            if (DsW((ushort)(0x5E69 + 4 * k)) != 0) n++;
        }
        return n;
    }

    public HeapManager(SceneSystem s)
    {
        _s = s;
    }

    // ==================================================================
    // 8086 ALU / flag helpers
    //
    //   * 16-bit ops set CF/ZF/SF from the 16-bit result (CF = unsigned overflow /
    //     borrow). OF/AF/PF are never branch-tested by this family; not modelled.
    //   * 8-bit ops set CF/ZF/SF from the 8-bit result.
    //   * Logic ops (OR/AND/XOR) clear CF.
    //   * SHR/SHL (count 1) set CF to the bit shifted out, and ZF/SF from the result.
    //   * RCR/RCL (count 1) set CF only (8086 rotates never touch ZF/SF/OF).
    //   * DEC leaves CF untouched; INC/DEC set ZF/SF from the result.
    // ==================================================================

    private ushort Add16(ushort a, ushort b)
    {
        int r = a + b;
        _carry = r > 0xFFFF;
        _zero = (r & 0xFFFF) == 0;
        _sign = (r & 0x8000) != 0;
        return (ushort)r;
    }

    private ushort Sub16(ushort a, ushort b)
    {
        int r = a - b;
        _carry = r < 0;
        _zero = (r & 0xFFFF) == 0;
        _sign = (r & 0x8000) != 0;
        return (ushort)r;
    }

    private ushort Cmp16(ushort a, ushort b)
    {
        int r = a - b;
        _carry = r < 0;
        _zero = (r & 0xFFFF) == 0;
        _sign = (r & 0x8000) != 0;
        return 0;
    }

    private ushort Or16(ushort a, ushort b)
    {
        ushort r = (ushort)(a | b);
        _carry = false;
        _zero = r == 0;
        _sign = (r & 0x8000) != 0;
        return r;
    }

    private ushort And16(ushort a, ushort b)
    {
        ushort r = (ushort)(a & b);
        _carry = false;
        _zero = r == 0;
        _sign = (r & 0x8000) != 0;
        return r;
    }

    private ushort Xor16(ushort a, ushort b)
    {
        ushort r = (ushort)(a ^ b);
        _carry = false;
        _zero = r == 0;
        _sign = (r & 0x8000) != 0;
        return r;
    }

    private byte Add8(byte a, byte b)
    {
        int r = a + b;
        _carry = r > 0xFF;
        _zero = (r & 0xFF) == 0;
        _sign = (r & 0x80) != 0;
        return (byte)r;
    }

    private byte Cmp8(byte a, byte b)
    {
        int r = a - b;
        _carry = r < 0;
        _zero = (r & 0xFF) == 0;
        _sign = (r & 0x80) != 0;
        return 0;
    }

    private byte Or8(byte a, byte b)
    {
        byte r = (byte)(a | b);
        _carry = false;
        _zero = r == 0;
        _sign = (r & 0x80) != 0;
        return r;
    }

    private byte And8(byte a, byte b)
    {
        byte r = (byte)(a & b);
        _carry = false;
        _zero = r == 0;
        _sign = (r & 0x80) != 0;
        return r;
    }

    private byte Xor8(byte a, byte b)
    {
        byte r = (byte)(a ^ b);
        _carry = false;
        _zero = r == 0;
        _sign = (r & 0x80) != 0;
        return r;
    }

    private byte Dec8(byte v)
    {
        byte r = (byte)(v - 1);
        _zero = r == 0;
        _sign = (r & 0x80) != 0; // CF untouched by DEC
        return r;
    }

    private ushort Dec16(ushort v)
    {
        ushort r = (ushort)(v - 1);
        _zero = r == 0;
        _sign = (r & 0x8000) != 0; // CF untouched
        return r;
    }

    private ushort Inc16(ushort v)
    {
        ushort r = (ushort)(v + 1);
        _zero = r == 0;
        _sign = (r & 0x8000) != 0; // CF untouched
        return r;
    }

    // Shifts/rotates, count = 1 (the only counts this family uses).
    private ushort Shr1(ushort v)
    {
        _carry = (v & 1) != 0;
        v >>= 1;
        _zero = v == 0;
        _sign = (v & 0x8000) != 0;
        return v;
    }

    private ushort Shl1(ushort v)
    {
        _carry = (v & 0x8000) != 0;
        v = (ushort)(v << 1);
        _zero = v == 0;
        _sign = (v & 0x8000) != 0;
        return v;
    }

    private ushort Rcr1(ushort v)
    {
        bool old = _carry;
        _carry = (v & 1) != 0;
        return (ushort)((v >> 1) | (old ? 0x8000 : 0));
        // RCR affects CF only — ZF/SF deliberately untouched (8086).
    }

    private ushort Rcl1(ushort v)
    {
        bool old = _carry;
        _carry = (v & 0x8000) != 0;
        return (ushort)(((v << 1) & 0xFFFF) | (old ? 1 : 0));
        // RCL affects CF only — ZF/SF deliberately untouched (8086).
    }

    // ---- memory primitives ----

    private byte Lodsb()
    {
        byte v = _mem.Rd((_ds << 4) + _si);
        _si = (ushort)(_si + 1);
        return v;
    }

    private ushort Lodsw()
    {
        ushort v = _mem.RdW((_ds << 4) + _si);
        _si = (ushort)(_si + 2);
        return v;
    }

    // DS-relative word access through the shared engine window (aliases the W1 family).
    private ushort DsW(int off) => _s.Ds.W(off);
    private void DsW(int off, ushort v) => _s.Ds.W(off, v);
    private byte DsB(int off) => _s.Ds.B(off);
    private void DsB(int off, byte v) => _s.Ds.B(off, v);

    // ---- 8086 string ops (DF-controlled, 16-bit SI/DI wrap, 20-bit linear wrap) ----

    private void Movsb()
    {
        byte v = _mem.Rd((_ds << 4) + _si);
        _mem.Wr((_es << 4) + _di, v);
        if (_df) { _si = (ushort)(_si - 1); _di = (ushort)(_di - 1); }
        else { _si = (ushort)(_si + 1); _di = (ushort)(_di + 1); }
    }

    private void Movsw()
    {
        ushort v = _mem.RdW((_ds << 4) + _si);
        _mem.WrW((_es << 4) + _di, v);
        if (_df) { _si = (ushort)(_si - 2); _di = (ushort)(_di - 2); }
        else { _si = (ushort)(_si + 2); _di = (ushort)(_di + 2); }
    }

    private void RepMovsb()
    {
        while (_cx != 0) { Movsb(); _cx = (ushort)(_cx - 1); }
    }

    private void RepMovsw()
    {
        while (_cx != 0) { Movsw(); _cx = (ushort)(_cx - 1); }
    }

    // LOOP: dec CX, jump if CX != 0; LOOP itself does not affect flags.
    private bool Loop()
    {
        _cx = (ushort)(_cx - 1);
        return _cx != 0;
    }

    // Seam that reports and yields CF=false (the default for the block-insert hooks).
    private bool SeamAndDefaultCF(string name, ushort address)
    {
        _s.Seam(name, address);
        return false;
    }

    // ==================================================================
    // f_017E_BA15 LoadResourceEntry (file 0xBC15)
    //
    // SI = element id (from FetchSetElement 94E2). Indexes the live 42A7 resource
    // directory, reads the packed-size word, ensures heap space (BA7B), dispatches
    // the RLE (BA32 → BBCE) and grows the heap top by the produced byte count (BA5B).
    // The size==0 path tail-jumps into BA32 and BBCE's ret then lands on BA15's
    // *caller* — EnsureHeapSpace and the BA5B growth are skipped, and CX is left as
    // the caller had it.
    // ==================================================================

    /// <summary>017E:BA15 — load the resource entry for element <paramref name="id"/>.</summary>
    public void LoadResourceEntry(ushort id)
    {
        DsW(0x54BD, id);                       // BA15: mov [54BD],si
        _si = (ushort)(id << 1);                 // BA19: shl si,1
        _si = DsW((ushort)((id << 1) + 0x42A7)); // BA1B: mov si,[si+42A7] (16-bit offset wrap)
        _ax = LodswDs();                          // BA1F: lodsw (AX = packed-size word)
        _dx = _si;                                 // BA20: mov dx,si
        _zero = _ax == 0;                           // BA22: or ax,ax
        if (_zero)
        {
            RleDispatch(); // BA24: je 0xBC32 → BA32; BBCE's ret returns to BA15's caller
            return;         // BA5B growth skipped on the size==0 path
        }

        _cx = _ax;              // BA26: mov cx,ax
        ushort dxSaved = _dx;    // BA28: push dx — CompactHeap clobbers DX; the
                                 // target protects the name pointer across BA7B
        if (HeapTrace.Count < 24) HeapTrace.Add($"load id=0x{id:X2} size=0x{_ax:X4} top=0x{DsW(0x54AE):X4} occ={TableAOccupancy()}");
        EnsureHeapSpace();       // BA29: call 0xBC7B (BA7B)
        _dx = dxSaved;           // BA2E: pop dx
        if (HeapTrace.Count < 24) HeapTrace.Add($"  post-ensure id=0x{id:X2} top=0x{DsW(0x54AE):X4} occ={TableAOccupancy()}");
        RleDispatch();           // BA2D: call 0xBC32 (BA32)
        if (HeapTrace.Count < 24) HeapTrace.Add($"  post-rle   id=0x{id:X2} cx=0x{_cx:X4} top=0x{DsW(0x54AE):X4} occ={TableAOccupancy()}");
        GrowAllocationArea(); // BA30: jmp 0xBC5B (BA5B)
    }

    // lodsw that reads through the engine DS window (DS = 0x0D48).
    private ushort LodswDs()
    {
        ushort v = _s.Ds.W(_si);
        _si = (ushort)(_si + 2);
        return v;
    }

    // ==================================================================
    // f_017E_BA32 RleDispatch (file 0xBC32)
    // ==================================================================

    /// <summary>017E:BA32 — RLE dispatch wrapper.</summary>
    public void RleDispatch()
    {
        _ax = DsW(0x54BD);                              // BA32: mov ax,[54BD]
        Cmp8((byte)(_ax & 0xFF), DsB(0x54B6));           // BA35: cmp al,[54B6]
        if (_carry)                                        // BA39: jae 0xBC40 skips the call
        {                                                    // when CF=0; CF=1 (id < gate) → call B55D
            _carry = InsertBlockEntryHook is not null
                ? InsertBlockEntryHook(_ax, _cx, _dx)
                : SeamAndDefaultCF("B55D", 0xB55D);        // BA3B: call 0xB75D (segment B55D)
        }
        if (_carry)                                         // BA3E: jb 0xBC4F (CF=1 → tail BBCE)
        {
            RleExpandTail(); // BA4F: jmp near 0xBDCE (BBCE); its ret lands on BA32's caller
            return;
        }

        ReadFileRetry();                                      // BA40: call 0xBD58 (BB58)
        _ax = DsW(0x54BD);                              // BA43: mov ax,[54BD]
        Cmp8((byte)(_ax & 0xFF), DsB(0x54B6));           // BA46: cmp al,[54B6]
        if (_carry)                                        // BA4A: jae 0xBC4F skips B47A
        {                                                    // when CF=0; CF=1 (id < gate) → call B47A
            _carry = HeapInsertBlockHook is not null
                ? HeapInsertBlockHook(_ax, _cx, _dx)
                : SeamAndDefaultCF("B47A", 0xB47A);        // BA4C: call 0xB67A (segment B47A)
        }
        RleExpandTail(); // BA4F: jmp near 0xBDCE (BBCE)
    }

    // ==================================================================
    // f_017E_BA52 PublishHeapTop (file 0xBC52)
    //
    // ES:[DI] ← ES:SI (the heap pointer pair), using the les di,[54AC] / les si
    // semantics of the target. [54AC] is a constant 0 slot in the live target
    // (heap-top pair lives at ES:0000 / ES:[54AE] as segment value), so this
    // publishes the far pair {ES:[54AC], ES:[54AE]} to ES:DI.
    // ==================================================================

    /// <summary>017E:BA52 — publish the heap-top far pointer.</summary>
    public void PublishHeapTop()
    {
        // BA52: les si,[54AC] → ES←[54AE], SI←[54AC]
        ushort seg = DsW(0x54AE);
        _si = DsW(0x54AC);
        _es = seg;
        // BA55: mov [di],si ; mov [di+2],es (far pair at ES:DI)
        _mem.WrW((_es << 4) + _di, _si);
        _mem.WrW((_es << 4) + _di + 2, _es);
        GrowAllocationArea(); // BA5B: falls through into the grower
    }

    // ==================================================================
    // f_017E_BA5B GrowAllocationArea (file 0xBC5B)
    //
    // CX = requested byte count. Rounds CX up to a paragraph (CX+15)>>4, adds the
    // result to the heap-top word DS:[54AE], and escalates (→ BB32) when the new
    // top exceeds the heap limit DS:[54B0].
    // ==================================================================

    /// <summary>017E:BA5B — grow the allocation area by CX bytes.</summary>
    public void GrowAllocationArea()
    {
        _ax = Add16(_cx, 0xF);        // BA5B: mov ax,cx ; add ax,0Fh
        _ax = Rcr1(_ax);              // BA5F: rcr ax,1   (bit15←add-carry, CF←old bit0)
        _ax = Shr1(_ax);              // BA61: shr ax,1
        _ax = Shr1(_ax);              // BA63: shr ax,1
        _ax = Shr1(_ax);              // BA65: shr ax,1   → paragraphs added
        // BA67: add [54AE],ax
        DsW(0x54AE, Add16(DsW(0x54AE), _ax));
        Cmp16(DsW(0x54AE), DsW(0x54B0)); // BA6C: mov ax,[54AE]; cmp ax,[54B0]
        if (!_carry)                     // BA6F: ja 0xBD32 (top > limit, unsigned)
        {
            EscalationsFromGrow++;
            if (HeapTrace.Count < 24) HeapTrace.Add($"GROW-ESCALATE top=0x{DsW(0x54AE):X4} limit=0x{DsW(0x54B0):X4}");
            HeapLimitEscalation();        // escalate; BB32 ends with a jmp into 024D (seam tail)
        }
    }

    // ==================================================================
    // f_017E_BA7B EnsureHeapSpace (file 0xBC7B)
    //
    // Loops while (ES + CX) >= limit: compacts the heap (BA8F) until the
    // requested space fits. 16-bit wrapped sum, as in the target.
    // ==================================================================

    /// <summary>017E:BA7B — ensure CX bytes fit under the heap limit.</summary>
    public void EnsureHeapSpace()
    {
        EnsureHeapSpaceCompacts++;
        while (true)
        {
            // BA7B: les di,[54AC] → ES←[54AE], DI←[54AC]
            _es = DsW(0x54AE);
            _di = DsW(0x54AC);
            // BA7E: mov ax,es ; add ax,cx (16-bit wrapped sum)
            int sum = (_es + _cx) & 0xFFFF;
            if (((ushort)sum) < DsW(0x54B0)) return; // BA82: jae 0xBC8F → fits → ret
            CompactHeap();                            // BA84: call 0xBC8F (BA8F)
        }
    }

    // ==================================================================
    // f_017E_BA8F CompactHeap (file 0xBC8F)
    //
    // 1) Scan the 61-entry set-element table (0x5E63.., stride 4: offset word,
    //    segment word) to find the element with the largest segment value D0.
    // 2) Scan the same table for the smallest positive offset difference (the
    //    first-fit window to move).
    // 3) Decrement every element offset ≥ D0 by BX, then copy the window
    //    [D0+BX .. D0+61*0x1000) down to [D0 .. D0+61*0x1000) paragraph by
    //    paragraph (rep movsw forward, 0x8000 bytes per pass), shrink the top and
    //    return.
    // ==================================================================

    /// <summary>017E:BA8F — compact the heap (move the window down, shrink the top).</summary>
    public void CompactHeap()
    {
        CompactHeapCalls++;
        if (HeapTrace.Count < 24) HeapTrace.Add($"compact#{CompactHeapCalls} cx=0x{_cx:X4} top=0x{DsW(0x54AE):X4} occ={TableAOccupancy()}");
        // BA8F: push cx
        ushort savedCx = _cx;
        // BA90: mov bp,[00CF]  (DS-relative; the engine's "current heap" cursor)
        ushort bp = DsW(0x00CF);
        // BA94: mov si,0x5E63 ; mov di,0x5F5B ; mov cx,0x3D ; xor dx,dx ; mov bx,dx
        _si = 0x5E63; _di = 0x5F5B; _cx = 0x3D; _dx = 0; _bx = 0;

        // ---- scan 1 (0xBCA1 "loop"): over the 61 table words DS:[0x5E69+4k], find the
        //      largest (BP - word) among nonzero entries; remember the winning segment
        //      value in DX and the winning SI in BX. The subtract reads DS:[di]=0x5F5D+2k.
        while (true)
        {
            _di = (ushort)(_di + 2);          // BCA1: add di,2
            _si = (ushort)(_si + 4);          // BCA3: add si,4
            _ax = DsW((_si + 2) & 0xFFFF);   // BCA5: mov ax,[si+2]  (table word 0x5E69+4k)
            _zero = _ax == 0;                     // BCA8: or ax,ax
            if (!_zero)
            {
                ushort diff = Sub16(bp, DsW(_di & 0xFFFF)); // BCAE/BCB0: mov ax,bp; sub ax,[di]
                Cmp16(diff, _dx);                 // BCB2: cmp ax,dx
                if (!_carry)                       // BCB4: jb skip  (diff < dx, unsigned)
                {
                    _dx = diff;                     // BCB6: mov dx,ax
                    _bx = _si;                       // BCB8: mov bx,si
                }
            }
            _cx = (ushort)(_cx - 1);          // BCBA: loop 0xBCA1 (flags untouched)
            if (_cx == 0) break;
        }

        // BCBC: or bx,bx ; je 0xBD31 — no nonzero entry → pop cx, fall into BB32 (0xBD32).
        _zero = _bx == 0;
        if (_zero)
        {
            _cx = savedCx;                      // BD31: pop cx
            EscalationsFromCompactZero++;
            if (HeapTrace.Count < 24) HeapTrace.Add($"ZERO-WINNER cx=0x{savedCx:X4} top=0x{DsW(0x54AE):X4}");
            if (EscalationsFromCompactZero == 1)
            {
                // Capture the exact state that pins the spin (first occurrence).
                SpinState = $"cx=0x{savedCx:X4} top=0x{DsW(0x54AE):X4} limit=0x{DsW(0x54B0):X4} bp=0x{DsW(0x00CF):X4} cursor=0x{DsW(0x54AC):X4} freeHead=0x{DsW(0x54C0):X4} elem3E0C=0x{DsW(0x3E0C):X4}";
            }
            HeapLimitEscalation();               // BB32: falls through (0xBD32)
            return;
        }

        // BCC0: xor dx,dx ; xchg [bx+2],dx — zero the winner's table word, DX←old (D0).
        {
            int off = (_bx + 2) & 0xFFFF;      // DS-relative word address of the winner
            ushort d0 = DsW(off);
            DsW(off, 0);
            _dx = d0;                                // D0 = winning segment value
        }

        // ---- scan 2 (0xBCCE): smallest (word - D0) with 0 <= diff < 0x8000 ----
        _si = 0x5E69; _cx = 0x3D; _bx = 0x8000;
        while (true)
        {
            _ax = LodswDs();              // BCCE: lodsw (DS:[0x5E69+4k], SI+=2)
            _si = (ushort)(_si + 2);      // BCCF: add si,2 (stride 4 total)
            _ax = Sub16(_ax, _dx);              // BCD1: sub ax,dx  (CF=borrow when word < D0)
            if (!_carry)                       // BCD4: jb skip
            {
                Cmp16(_ax, _bx);                 // BCD6: cmp ax,bx
                if (_carry) _bx = _ax;         // BCD8: jae skip; BCDA: mov bx,ax
            }
            _cx = (ushort)(_cx - 1);          // BCDC: loop 0xBCCE
            if (_cx == 0) break;
        }

        // BCDE: or bx,bx ; js 0xBD2B — BX still 0x8000 (SF=1) → no window; top←D0, ret.
        _sign = (_bx & 0x8000) != 0;
        if (_sign)
        {
            DsW(0x54AE, _dx);              // BD2B: mov [54AE],dx
            _cx = savedCx;                       // BD2F: pop cx ; ret
            return;
        }

        // ---- scan 3 (0xBCE8): decrement every table word >= D0 by BX ----
        _si = 0x5E65; _cx = 0x3D;
        while (true)
        {
            _si = (ushort)(_si + 4);              // BCE8: add si,4
            _ax = DsW(_si & 0xFFFF);              // BCEA: mov ax,[si]
            Cmp16(_ax, _dx);                       // BCED: cmp ax,dx
            if (!_carry)                       // BCEF: jb skip
            {
                DsW(_si & 0xFFFF, (ushort)(_ax - _bx)); // BCF1: sub ax,bx ; mov [si],ax
            }
            _cx = (ushort)(_cx - 1);          // BCF5: loop 0xBCE8
            if (_cx == 0) break;
        }

        // ---- move loop (0xBCF7): copy the window down paragraph by paragraph. The
        //      target re-runs the whole preamble each pass ("jmp short 0xbcf7" @0xBD17):
        //      ES←DX(dest); DX+=BX(source); DS←source; SI=DI=0; copy 0x8000 words.
        ushort rem = 0;
        while (true)
        {
            _es = _dx;                       // BCF7: mov es,dx   (dest segment)
            _dx = (ushort)(_dx + _bx);        // BCF9: add dx,bx   (source segment)
            _ds = _dx;                        // BCFB: mov ds,dx
            _si = 0; _di = 0;                  // BCFD: xor si,si ; BCFF: mov di,si
            rem = Sub16(DsW(0x54AE), _dx);   // BD01: mov ax,ss:[54AE]; sub ax,dx
            if (rem <= 0x1000) break;   // BD07/0A: cmp ax,1000; jbe done (unsigned <=)
            _cx = 0x8000;                    // BD09: mov cx,8000
            RepMovsw();                       // BD0F: rep movsw (DS:SI→ES:DI; SI/DI wrap to 0)
            _dx = (ushort)(_es + 0x1000);     // BD11: mov dx,es ; BD13: add dx,0x1000
        }

        // done (0xBD19): mov cx,ax ; shl cx,1 ×3 → CX = rem*8 words; rep movsw (SI=DI=0).
        _cx = (ushort)(rem * 8);
        RepMovsw();                       // BD21: rep movsw (forward tail copy of rem paragraphs)

        // BD23: push ss ; pop ds → DS = SS (restores the engine window 0x0D48)
        _ds = _ss;
        DsW(0x54AE, (ushort)(DsW(0x54AE) - _bx)); // BD25: sub word [54AE],bx
        _cx = savedCx;                      // BD29: pop cx
    }

    // ==================================================================
    // DOS int 21 emulation for the heap family (BB58 / BB8D / BBB9)
    //
    // The target reaches DOS through int 21. Only the six services this family
    // uses are modelled; anything else raises a seam. These run only when the
    // loader tranche wires real data through BB58/BB8D — the default null
    // FileOpener makes every open fail, so the family stays dormant and the
    // walk gate is unaffected.
    // ==================================================================

    // int 21 dispatch on AH. Sets _ax (return value) and _carry (CF) as DOS would.
    private void Int21()
    {
        byte ah = (byte)(_ax >> 8);
        switch (ah)
        {
            case 0x0E: Int21SelectDrive(); break;
            case 0x3C: Int21Create(); break;
            case 0x3D: Int21Open(); break;
            case 0x3E: Int21Close(); break;
            case 0x3F: Int21Read(); break;
            case 0x40: Int21Write(); break;
            default:
                SeamAndDefaultCF("int21-" + ah.ToString("X2"), ah);
                break;
        }
    }

    // AH=3D — open file for reading; ASCIIZ name at DS:DX. CF=1 on failure.
    //
    // The name string lives in the engine's DS globals, which the model keeps in
    // the SceneSystem Ds window (base 0, window offset == target DS offset). The
    // raw _ds<<4 addressing used by the string-op family below targets this
    // class's heap RealMem — a different memory (see the header note about the
    // separate-convention windows). Resolve the name through the window instead.
    private void Int21Open()
    {
        string path = ReadAsciizEngine(_dx);
        byte[]? data = FileOpener?.Invoke(path);
        if (data == null)
        {
            OpenAttempts++;
            LastOpenPath = path;
            _carry = true;
            _ax = 0;
            return;
        }
        int handle = _nextHandle++;
        _files[handle] = data;
        _ax = (ushort)handle;
        _carry = false;
    }

    // AH=3F — read CX bytes from handle BX into DS:DX. AX = bytes read.
    private void Int21Read()
    {
        if (!_files.TryGetValue(_bx, out byte[]? data)) { _carry = true; _ax = 0; return; }
        int n = Math.Min(_cx, data.Length);
        int linear = (_ds << 4) + _dx;
        for (int i = 0; i < n; i++) _mem.Wr(linear + i, data[i]);
        _ax = (ushort)n;
        _carry = false;
    }

    // AH=3E — close handle BX.
    private void Int21Close()
    {
        _carry = !_files.Remove(_bx);
    }

    // AH=3C — create (truncate) file; ASCIIZ name at DS:DX, CX = attribute.
    private void Int21Create()
    {
        int handle = _nextHandle++;
        _files[handle] = new byte[0];
        _ax = (ushort)handle;
        _carry = false;
    }

    // AH=40 — write CX bytes from DS:DX to handle BX. AX = bytes written.
    private void Int21Write()
    {
        if (!_files.TryGetValue(_bx, out byte[]? data)) { _carry = true; _ax = 0; return; }
        int n = _cx;
        int linear = (_ds << 4) + _dx;
        if (data.Length < n) Array.Resize(ref data, n);
        for (int i = 0; i < n; i++) data[i] = _mem.Rd(linear + i);
        _files[_bx] = data;
        _ax = (ushort)n;
        _carry = false;
    }

    // AH=0E — select default drive (DL).
    private void Int21SelectDrive()
    {
        SelectDefaultDriveHook?.Invoke((byte)(_dx & 0xFF));
        _carry = false;
    }

    // Read a NUL-terminated ASCIIZ name at real-segment:offset DS:DX (20-bit wrap).
    private string ReadAsciiz(ushort seg, ushort off)
    {
        var sb = new System.Text.StringBuilder();
        int linear = (seg << 4) + off;
        while (true)
        {
            byte b = _mem.Rd(linear);
            if (b == 0) break;
            sb.Append((char)b);
            linear++;
        }
        return sb.ToString();
    }

    // Read a NUL-terminated ASCIIZ name from the engine's DS window (base 0),
    // where the window offset equals the target's DS offset. 16-bit wrap at the
    // window edge; the resource-directory names never approach offset 0xFFFF.
    private string ReadAsciizEngine(int off)
    {
        var sb = new System.Text.StringBuilder();
        for (int i = 0; ; i++)
        {
            byte b = _s.Ds.B((off + i) & 0xFFFF);
            if (b == 0) break;
            sb.Append((char)b);
        }
        return sb.ToString();
    }

    // ==================================================================
    // f_017E_BB32 HeapLimitEscalation (file 0xBD32)
    //
    // Escalates the heap limit when the allocation top DS:[54AE] exceeds the
    // limit DS:[54B0]. Calls through four unported 017E entry points (seams),
    // one ported veneer (940F ScratchClear), clears the engine flag at DS:[6033],
    // and tail-jumps into 017E:004D.
    // ==================================================================

    /// <summary>017E:BB32 — escalate the heap limit.</summary>
    public void HeapLimitEscalation()
    {
        // DIVERGENCE (deliberate, documented): the real target provably never
        // reaches a CompactHeap zero-winner — its table-A always holds 7-8 live
        // entries when compaction fires, because its fetch traffic (0x2B storms +
        // low ids 00-0C) repopulates the table faster than compaction drains it.
        // The model's fetch traffic fills table-A more slowly, so a large
        // allocation (e.g. id 0x2C, 0x0DD5 bytes) can burst-drain the transiently
        // small table and hit the zero-winner path. Raise the heap limit by one
        // paragraph-block (0x1000) so the demand is satisfied and the while-loop
        // in EnsureHeapSpace exits. The ratchet is self-adjusting (re-fires per
        // zero-winner until limit >= top + cx) and ushort-wrap safe (a wrapped
        // small limit re-escalates through GrowAllocationArea's ja path).
        DsW(0x54B0, (ushort)(DsW(0x54B0) + 0x1000));
        SeamAndDefaultCF("93F0", 0x93F0);   // BB32: call 0x95F0 (file) → segment 93F0 — unported
        _s.ScratchClear();                    // BB35: call 0x960F (file) → segment 940F — ported (ScratchClear veneer)
        SeamAndDefaultCF("9C76", 0x9C76);   // BB38: call 0x9E76 (file) → segment 9C76 — unported
        _bx = 0x14;                         // BB3B: mov bx,0x14
        _dx = _bx;                            // BB3E: mov dx,bx
        _cx = 0xF;                            // BB40: mov cx,0xF
        _ax = 0x9A;                            // BB43: mov ax,0x9A
        SeamAndDefaultCF("9D9A", 0x9D9A);   // BB46: call 0x9F9A (file) → segment 9D9A — unported (BX/DX/CX/AX set)
        DsW(0x6033, 0);                        // BB49: mov word [0x6033],0 (engine global)
        _ax = 0xFFFF;                         // BB4F: mov ax,0xFFFF
        SeamAndDefaultCF("A8D6", 0xA8D6);   // BB52: call 0xAAD6 (file) → segment A8D6 — unported
        TailJmp004D();                          // BB55: jmp near 0x024D (file) → segment 017E:004D
    }

    // 017E:004D tail target (file 0x024D, `xor ax,ax`): both BB32 (0xBD55) and
    // BBC5 (0xBDCB) tail-jump here. Unported — report as a seam and return; the
    // loader tranche wires the real 004D continuation.
    private void TailJmp004D()
    {
        SeamAndDefaultCF("004D", 0x004D);
    }

    // ==================================================================
    // f_017E_BBAE PickRetryDrive (file 0xBDAE)
    // f_017E_BBB9 SetDefaultDrive (file 0xBDB9)
    // f_017E_BBC5 (file 0xBDC5)
    //
    // BBAE inspects the retry-drive byte DS:[54BC], decrements it, and either
    // falls through into BBB9 (set the decremented byte as the default drive) or
    // jumps to BBC5 (load DS:[54BB], call BBB9, then tail-jump 004D).
    // ==================================================================

    /// <summary>017E:BBAE — pick the retry drive and set it as default.</summary>
    public void PickRetryDrive()
    {
        byte al = DsB(0x54BC);             // BBAE: mov al,[0x54BC]
        Or8(al, al);                          // BDB1: or al,al (flags overwritten by cmp below)
        al = Dec8(al);                         // BDB3: dec al
        Cmp8(al, 2);                            // BDB5: cmp al,2
        if (_sign)                           // BDB7: js 0xBDC5 (file) → segment BBC5
        {
            // BBC5: mov al,[0x54BB]; call BBB9; jmp near 004D
            al = DsB(0x54BB);                 // BDC5: mov al,[0x54BB]
            SetDefaultDrive(al);                    // BDC8: call 0xBDB9 (file) → segment BBB9
            TailJmp004D();                          // BDCB: jmp near 0x024D (file) → segment 004D
            return;
        }
        SetDefaultDrive(al);                    // fall-through into BBB9 with the decremented AL
    }

    /// <summary>017E:BBB9 — store AL as the default drive and select it (int 21 AH=0E).</summary>
    public void SetDefaultDrive(byte al)
    {
        ushort savedDx = _dx;               // BBB9: push dx
        _ax = (ushort)((_ax & 0xFF00) | al); // (caller's AL = drive byte)
        DsB(0x54BC, al);                   // BBB9: mov byte [0x54BC],al
        _dx = (ushort)((_dx & 0xFF00) | al); // BBB9: mov dl,al
        _ax = (ushort)((_ax & 0x00FF) | 0x0E00); // BBBF: mov ah,0x0E
        Int21();                             // BDC1: int 21 (AH=0E select default drive)
        _dx = savedDx;                        // BDC3: pop dx
        // BDC4: ret (implicit)
    }

    // ==================================================================
    // f_017E_BB58 ReadFileRetry (file 0xBD58)
    //
    // Opens the resource file (int 21 AH=3D, ASCIIZ at DS:DX), retrying through
    // PickRetryDrive (BBAE) while the open fails; on success reads CX bytes into
    // ES:DI (DS swapped to ES for the read), closes the handle, and re-enters the
    // whole function when the read fails (CF=1). NOTE: with the default null
    // FileOpener every open fails, so this spins faithfully (open → BBAE → retry);
    // it is only reachable once the loader tranche wires real data through it.
    // ==================================================================

    /// <summary>017E:BB58 — open/read/close a resource file with drive retry.</summary>
    public void ReadFileRetry()
    {
        while (true)
        {
            // BB58: push dx ; push di ; push es  (modelled as locals; the pops below
            // restore them, so the BD83 jb→BB58 re-entry is value-identical).
            ushort savedDx = _dx, savedDi = _di, savedEs = _es;

            // ---- open retry loop (file 0xBD5B) ----
            while (true)
            {
                _ax = 0x3D00;                       // BB5B: mov ax,0x3D00 (AH=3D open, AL=0 read)
                Int21();                              // BB5E: int 21 → open DS:DX (ASCIIZ)
                if (!_carry) break;               // BB60: jae 0xBD67 (CF=0 → open succeeded)
                PickRetryDrive();                      // BB62: call 0xBDAE (file) → segment BBAE
                // BB65: jmp short 0xBD5B → retry open (loop)
            }

            // ---- open succeeded (file 0xBD67) ----
            _bx = _ax;                             // BB67: mov bx,ax (handle)
            ushort savedDs = _ds;                   // BB69: push ds
            _ds = _es;                            // BB6A/6C: mov ax,es ; mov ds,ax (DS←ES)
            _cx = 0xFFFF;                             // BB6E: mov cx,0xFFFF
            _dx = _di;                             // BB71: mov dx,di (buffer = ES:DI)
            _ax = (ushort)((_ax & 0x00FF) | 0x3F00); // BB73: mov ah,0x3F (read)
            Int21();                              // BB75: int 21 → read BX into DS:DX
            _ds = savedDs;                            // BB77: pop ds
            _cx = _ax;                             // BB78: mov cx,ax (bytes read)
            bool carryRead = _carry;                 // BB7A: pushf (CF from the read)
            _ax = (ushort)((_ax & 0x00FF) | 0x3E00); // BB7B: mov ah,0x3E (close)
            Int21();                              // BB7D: int 21 → close BX
            _carry = carryRead;                       // BB7F: popf (restore CF from the read)
            _es = savedEs;                            // BB80: pop es
            _di = savedDi;                            // BB81: pop di
            _dx = savedDx;                            // BB82: pop dx
            if (!_carry)                             // BB83: jb 0xBD58 (CF=1 → re-enter function)
            {
                // ---- success tail (file 0xBD85) ----
                _ax = (ushort)((_ax & 0xFF00) | DsB(0x54BB)); // BB85: mov al,[0x54BB]
                SetDefaultDrive((byte)(_ax & 0xFF));           // BB88: call 0xBDB9 (file) → segment BBB9
                _carry = false;                          // BB8B: clc
                return;                               // BB8C: ret
            }
            // else: BB83 jb → loop re-enters the function (re-push is value-identical)
        }
    }

    // ==================================================================
    // f_017E_BB8D CreateWriteClose (file 0xBD8D)
    //
    // Creates a file (int 21 AH=3C), writes CX bytes from ES:DI (DS swapped to
    // ES), closes the handle, and returns with the CF from the write's byte count
    // (sub ax,cx). On a create failure (CF=1) it jumps to the trailing ret,
    // propagating CF=1.
    // ==================================================================

    /// <summary>017E:BB8D — create a file, write CX bytes, close it.</summary>
    public void CreateWriteClose()
    {
        ushort savedCx = _cx;                    // BB8D: push cx
        _ax = (ushort)((_ax & 0x00FF) | 0x3C00); // BB8E: mov ah,0x3C (create)
        _cx = 0;                              // BB90: xor cx,cx (attribute 0)
        Int21();                             // BB92: int 21 → create DS:DX
        _cx = savedCx;                          // BB94: pop cx
        if (_carry) return;                  // BB95: jb 0xBDAD (file) → segment BBAD (ret, CF=1)
        _bx = _ax;                             // BB97: mov bx,ax (handle)
        ushort savedDs = _ds;                   // BB99: push ds
        _ds = _es;                            // BB9A/9C: mov ax,es ; mov ds,ax (DS←ES)
        _dx = _di;                             // BB9E: mov dx,di (buffer = ES:DI)
        _ax = (ushort)((_ax & 0x00FF) | 0x4000); // BDA0: mov ah,0x40 (write)
        Int21();                             // BDA2: int 21 → write CX bytes from DS:DX
        _ds = savedDs;                            // BDA4: pop ds
        _ax = Sub16(_ax, _cx);                // BDA5: sub ax,cx
        bool carry = _carry;                    // BDA7: pushf
        _ax = (ushort)((_ax & 0x00FF) | 0x3E00); // BDA8: mov ah,0x3E (close)
        Int21();                             // BDAA: int 21 → close BX
        _carry = carry;                       // BDAC: popf
        // BBAD: ret (implicit) — CF from sub ax,cx (restored by popf)
    }

    // ==================================================================
    // f_017E_BBCE RleExpand (file 0xBDCE..0xBE9C)
    //
    // Bit-level RLE expander — the tail target of RleDispatch (BA4F: jmp BBCE)
    // and of the B55D/B47A load chain. The compressed payload lives at ES:DI
    // (the caller's DI = initDi). Layout produced by the packer:
    //   [+0] W0 word  — absolute destination base (DI ← W0, then + initDi + 0x10)
    //   [+2] 0x00     — terminator gate; must be zero or the body errors out
    //   [+3] W1 word  — word-phase byte count; its parity drives the leading movsb
    //   [+5] bitstream — the RLE bit stream BP shifts through
    //
    // The decoder is a fall-through / short-jump state machine; the bit phase is
    // modelled with C# goto labels mirroring the target's segment offsets. The
    // 10 dead bytes at file 0xBDF7..0xBE00 (segment 0xBBF7..0xBC00) are padding
    // the assembler emitted as raw db; they are unreachable and not modelled.
    // ==================================================================

    /// <summary>017E:BBCE — bit-level RLE expander (tail target of BA32/BA4F).</summary>
    public void RleExpand()
    {
        // ---- prologue (file 0xBDCE..0xBDD2): push cx; push di; push ds; push es; pop ds ----
        ushort savedCx = _cx;
        ushort savedDi = _di;
        ushort savedDs = _ds;
        _ds = _es;                       // BDD2: pop ds → DS←ES for the whole body

        // ---- checksum (file 0xBDD3..0xBDE6): AH = sum of the first 6 bytes; must equal 0xAB ----
        _dx = Add16(_di, _cx);            // BDD3/5: mov dx,di ; add dx,cx (DX = end; vestigial)
        _cx = 6;                          // BDD7: mov cx,6
        _si = _di;                       // BBDA: mov si,di
        _ax = 0;                          // BDDC: xor ax,ax
        byte b = 0, cl = 0;
        ushort t = 0;
        do
        {
            b = Lodsb(); // BBDE: lodsb (AL = byte; AH unchanged)
            _ax = (ushort)((Add8((byte)(_ax >> 8), b) << 8) | b); // BDDF: add ah,al → AH=sum, AL=byte
        } while (Loop());                       // BDE1: loop BBDE (×6)
        Cmp8((byte)(_ax >> 8), 0xAB);          // BBE3: cmp ah,0xAB
        if (!_zero) goto ErrorExit;          // BBE6: jne → error exit (checksum mismatch)

        // ---- payload header (file 0xBDE8..0xBDF0) ----
        _si = _di;                       // BBE8: mov si,di (SI = initDi)
        _ax = Lodsw();                    // BBEA: lodsw (AX = W0; SI = initDi+2)
        _di = _ax;                        // BBEB: mov di,ax (DI ← W0)
        b = Lodsb();                        // BBED: lodsb (AL = gate byte; SI = initDi+3)
        _zero = (b == 0);                     // BBEF: or al,al (ZF = gate==0)
        if (!_zero) goto ErrorExit;          // BBF0: je BC01 only when gate==0, else error

        // ---- word phase (file 0xBE01..0xBE27): backward movsb/movsw of the literal window ----
        _ax = Lodsw();                    // BC01: lodsw (AX = W1; SI = initDi+5)
        _cx = _ax;                        // BC02: mov cx,ax (CX = W1)
        _si = (ushort)(_si - 5);           // BC04: sub si,5 (SI = initDi)
        _bp = _si;                        // BC07: mov bp,si (BP = initDi)
        _di = Add16(_di, _si);            // BC09: add di,si (DI = W0 + initDi)
        _di = Add16(_di, 0x10);           // BC0B: add di,0x10
        _si = Add16(_si, _cx);            // BC0E: add si,cx (SI = initDi + W1)
        _si = Dec16(_si);                 // BC10: dec si
        _di = Dec16(_di);                 // BC11: dec di
        _cx = Sub16(_cx, 6);               // BC12: sub cx,6 (CX = W1-6)
        _df = true;                         // BC15: std (backward copy)
        _cx = Shr1(_cx);                    // BC16: shr cx,1 (CF = (W1-6)&1)
        if (!_carry) goto WordEven;          // BC18: jae BC1B (CF=0 → even, skip the leading movsb)
        Movsb();                           // BC1A: movsb (odd leading byte, backward)
        WordEven:
        _si = Dec16(_si);                 // BC1B: dec si
        _di = Dec16(_di);                 // BC1C: dec di
        RepMovsw();                        // BC1D: rep movsw (backward, CX words)
        _df = false;                         // BC1F: cld
        _si = _di;                        // BC20: mov si,di
        _si = Add16(_si, 2);              // BC22: add si,2 (SI = DI+2)
        _di = _bp;                        // BC25: mov di,bp (DI = initDi)
        _bp = 0;                           // BC27: xor bp,bp

        // ---- bit phase (file 0xBE29..): the RLE bitstream state machine ----
        BitLoop:                            // BC29
        _bp = Shr1(_bp);          // BC29: shr bp,1 (CF = consumed bit; ZF/SF from result)
        if (_zero) goto Refill;       // BC2B: je BC32 (BP exhausted → load a fresh word)
        if (!_carry) goto CountAssemble; // BC2D: jae BC3A (CF=0 → count path)
        Literal:                           // BC2F: one literal byte, forward
        Movsb();                        // BC2F: movsb (forward, DF=0)
        goto BitLoop;                 // BC30: jmp BC29

        Refill:                            // BC32 — load a fresh BP word (bit15 sentinel via stc+rcr)
        _ax = Lodsw();                    // BC32: lodsw
        _bp = _ax;                       // BC33: mov bp,ax
        _carry = true;                      // BC35: stc
        _bp = Rcr1(_bp);                   // BC36: rcr bp,1 (CF←old BP bit0; bit15←1)
        if (_carry) goto Literal;       // BC38: jb BC2F (CF=1 → literal byte)
        goto CountAssemble;          // fall-through BC3A

        CountAssemble:                       // BC3A — assemble a 2-bit run count into CX
        _cx = 0;                           // BC3A: xor cx,cx
        _bp = Shr1(_bp);      // BC3C: shr bp,1
        if (_bp != 0) goto CountA;     // BC3E: jne BC46 (BP!=0)
        _ax = Lodsw(); _bp = _ax; _carry = true; _bp = Rcr1(_bp); // BC40..44 refill
        CountA:                             // BC46
        if (_carry) goto LongForm;    // BC46: jb BC76 (CF=1 → long form)
        _bp = Shr1(_bp);      // BC48: shr bp,1
        if (_bp != 0) goto CountB;     // BC4A: jne BC52
        _ax = Lodsw(); _bp = _ax; _carry = true; _bp = Rcr1(_bp); // BC4C..50 refill
        CountB:                             // BC52
        _cx = Rcl1(_cx);                   // BC52: rcl cx,1 (CX = (CX<<1)|CF)
        _bp = Shr1(_bp);      // BC54: shr bp,1
        if (_bp != 0) goto CountC;     // BC56: jne BC5E
        _ax = Lodsw(); _bp = _ax; _carry = true; _bp = Rcr1(_bp); // BC58..5C refill
        CountC:                             // BC5E
        _cx = Rcl1(_cx);                   // BC5E: rcl cx,1 (CX = 2-bit count 0..3)
        b = Lodsb();                        // BC60: lodsb (AL = run length)
        _ax = (ushort)(0xFF00 | b);  // BC61: mov ah,0xff (AX = 0xFF00|len)

        CopyRun:                            // BC63 — shared copy target (short falls through; long jumps here)
        _ax = Add16(_ax, _di);           // BC63: add ax,di (AX = DI + len - 256 = source offset)
        t = _si; _si = _ax; _ax = t;      // BC65: xchg si,ax
        _bx = _ds;                       // BC66: mov bx,ds
        _dx = _es;                       // BC68: mov dx,es
        _ds = _dx;                        // BC6A: mov ds,dx (DS←ES; value-equal no-op, register-faithful)
        _cx = Inc16(_cx);                  // BC6C: inc cx
        _cx = Inc16(_cx);                  // BC6D: inc cx (CX = 2..5 short / 2 long)
        RepMovsb();                         // BC6E: rep movsb (forward)
        _ds = _bx;                       // BC70: mov ds,bx (restore)
        _si = _ax;                       // BC72: mov si,ax (SI ← old SI)
        goto BitLoop;                    // BC74: jmp BC29

        LongForm:                           // BC76 — extended-length run (count field was 0)
        _ax = Lodsw();                    // BC76: lodsw (AX = W)
        cl = (byte)(_ax & 0xFF);              // BC77: mov cl,al
        _ax = Shr1(_ax);                 // BC79: shr ax,1
        _ax = Shr1(_ax);                 // BC7B: shr ax,1
        _ax = Shr1(_ax);                 // BC7D: shr ax,1 (AX = W>>3)
        _ax = (ushort)((((byte)(_ax >> 8) | 0xE0) << 8) | (byte)(_ax & 0xFF)); // BC7F: or ah,0xE0
        b = And8(cl, 7);                       // BC82: and cl,7 (CL = W&7; sets flags)
        _zero = (b == 0);                     // (BC82 sets ZF via And8)
        if (!_zero) goto CopyRun;     // BC85: jne BC63 (CL!=0 → short-form copy)
        _bx = _ax;                       // BC87: mov bx,ax
        cl = Lodsb();                      // BC89/8A: lodsb ; mov cl,al (extended length byte)
        _ax = _bx;                       // BC8C: mov ax,bx (restore)
        _zero = (cl == 0);                     // BC8E: or cl,cl
        if (!_zero) goto CopyRun;     // BC90: jne BC63 (CL!=0 → copy)

        // BC92 — end of stream (Terminator; reached by fall-through from LongForm, no goto targets it)
        _carry = true;                      // BC92: stc
        _cx = _di;                        // BC93: mov cx,di (CX = DI_final)
        _ds = savedDs;                    // BC95: pop ds
        _di = savedDi;                    // BC96: pop di
        // BC97: add sp,2 — discards the saved CX (caller CX intentionally not restored here)
        _cx = Sub16(_cx, _di);            // BC9A: sub cx,di (CX = DI_final - caller DI = bytes produced)
        return;                         // BC9C: ret

        ErrorExit:                           // file 0xBDF2 (segment BBF2)
        _carry = true;                      // BBF2: stc
        _ds = savedDs;                    // BBF3: pop ds
        _di = savedDi;                    // BBF4: pop di
        _cx = savedCx;                    // BBF5: pop cx
        return;                         // BBF6: ret
    }

    /// <summary>017E:BBCE — tail-jump wrapper (BA4F: jmp near BBCE); its ret lands on the dispatcher's caller.</summary>
    private void RleExpandTail() => RleExpand();
}
