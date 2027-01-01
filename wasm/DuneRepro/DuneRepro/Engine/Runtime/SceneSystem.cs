// Faithful port of the 017E scene/set-element system (the "W1 family").
//
// Ground truth (all read from asm-re this tranche; addresses are segment
// offsets, file offset = segment + 0x200 for the 017E segment):
//
//   93E7  scene-DS juggle:      mov [5FF0],[5FEC]
//   93F9  W1 dispatch wrapper:  call 93E7; push [5FEE]; push [5FEC];
//                               pop [5FEE]; call BP; pop [5FEE]; ret
//   94A7  FetchSetElement:      swap Word3E0C, free-list push, table lookup
//                               at 5E63 (stride 4), heap alloc via BA15
//   950F  ExpandSetEntries:     low-byte dedupe guard on 5FDB, then the
//                               per-entry far-call scan (seamed below)
//   9580  WalkWordListToDriver: LODSW loop over a DS word list, 0xFFFF
//                               sentinel rets; triples (id, W2, W3) -> 9594
//   9594  DispatchWordListPair: ES=[5FF0]; DS:SI=set block; 512-entry
//                               pointer table; RLE header words; far 4418
//                               (1CFC:010F) or the local 95D2 div path
//   940F  ScratchClear veneer:  ES=[5FF0]; call far [4424] (1CFC:1630)
//
// The W1 thunks (081B..09DF) are 1-5 instruction sequences; each is a method
// here with the target address in its comment. Callees that are not ported
// yet go through Seam(name, address) — the c-re stub philosophy in C#: every
// unported callee reports its address instead of silently doing nothing.
//
// DS-relative state, the heap, and the ES/DS-swapped windows share one
// real-mode memory image. Unported callees still report through Seam.
using System;
using System.Collections.Generic;

namespace DuneRepro.Engine.Runtime;

/// <summary>
/// The 017E scene system: set-element fetch/expand, word-list walking,
/// W1 dispatch, and the 8086 register file the thunks mutate.
/// </summary>
public sealed partial class SceneSystem
{
    /// <summary>DS = SS = 0xD48 (oracle-verified via read_cpu_state).</summary>
    public readonly DsPage Ds;

    /// <summary>The ES-swapped data page: scene "set" blocks and the heap.</summary>
    public readonly DsPage EsPage;

    /// <summary>The 9594 BLOCK page: the target's 9594 does
    /// `lds SI,[5FD7]` — DS←[5FD9] — so every DS-relative read in the 9594
    /// subtree (95A4 pointer table, 95AA/95B2 RLE header lodsw, 9624 [SI-2]
    /// run count, 962C/9647 lods source) resolves through the block segment
    /// staged at [5FD9] by 94A7, NOT through ES=[5FF0] (oracle disasm: the
    /// [5FF0]=0x30D4 region is all zeros even live; the block directory at
    /// [5FD9]=0x91F6 holds the real monotonic offset table).</summary>
    public readonly DsPage BlockPage;

    /// <summary>The load-time 017E code-segment image used by CS-relative reads.</summary>
    public readonly DsPage CsPage;

    /// <summary>The source heap window selected by the far pointer at [60C7].</summary>
    public readonly DsPage BufferPage;

    /// <summary>The 017E heap/RLE loader family (017E:BA15 .. 017E:BBCE), ported in
    /// <see cref="HeapManager"/> and wired to the demo's asset store.</summary>
    public HeapManager Heap { get; }

    /// <summary>Live stall probe: last scene/driver entry point the loop thread entered.</summary>
    public static string HotSpot = "";
    /// <summary>Last LocalPath95D2 intermediate state (stall diagnosis).</summary>
    public static string LastLocalPath95D2 = "";

    // ---- 8086 register file (model) ----
    public ushort Ax, Bx, Cx, Dx, Si, Di, Bp;
    public ushort EsSeg;
    public bool Carry;

    /// <summary>CS:0x957F — a data byte embedded in the code segment that
    /// 9594 reads (cmp byte cs:[957F],0 / mov ch,[957F]). Modelled as a
    /// field; the target's value is whatever the loader leaves there.</summary>
    public byte FlagByte957F;

    // ---- seam: unported callees report (name, segment offset) ----
    /// <summary>Raised for every unported callee invocation. Default wiring
    /// counts per address; DemoRuntime surfaces the histogram.</summary>
    public event Action<string, ushort>? SeamCalled;

    private readonly Dictionary<string, int> _seamCounts = new();
    private readonly object _seamLock = new();

    /// <summary>Seam invocation counts (name/address -> occurrences).</summary>
    public IReadOnlyDictionary<string, int> SeamCounts
    {
        get { lock (_seamLock) { return new Dictionary<string, int>(_seamCounts); } }
    }

    internal void Seam(string name, ushort address)
    {

        SceneSystem.HotSpot = "Seam";
        lock (_seamLock)
        {
            string key = name + "@" + address.ToString("X4");
            _seamCounts[key] = _seamCounts.TryGetValue(key, out int n) ? n + 1 : 1;
            // One-shot diagnostic: dump the calling stack when a seam spins hot.
            if (_seamCounts[key] == 1_000_000)
            {
                Console.Error.WriteLine($"SEAM-HOT {key} stack:");
                foreach (var fr in new System.Diagnostics.StackTrace(1, false).GetFrames())
                {
                    Console.Error.WriteLine("  " + fr);
                }
            }
        }
        SeamCalled?.Invoke(name, address);
    }

    // ---- W3 family entry counters (diagnostics for the loop probe) ----
    public readonly Dictionary<string, long> FamilyCalls = new(StringComparer.Ordinal);
    public void CountFamily(string name)
    {
        SceneSystem.HotSpot = "CountFamily";
        lock (_seamLock)
        {
            FamilyCalls[name] = FamilyCalls.TryGetValue(name, out long n) ? n + 1 : 1;
        }
    }

    // ---- W1 word histogram (every word reaching DispatchSceneHandler) ----
    public readonly SortedDictionary<ushort, long> W1WordHistogram = new();
    public void CountW1Word(ushort w1)
    {
        SceneSystem.HotSpot = "CountW1Word";
        lock (_seamLock)
        {
            W1WordHistogram[w1] = W1WordHistogram.TryGetValue(w1, out long n) ? n + 1 : 1;
        }
    }

    // ---- stats (loop-thread only; no locking needed) ----
    public long FetchSetElementCalls;
    public long FetchEarlyRet;
    public long FetchSwapPath;
    public long TableAWrites;
    public readonly List<(ushort Si, ushort Di, ushort Es)> LastTableAWrites = new();
    public readonly List<ushort> SwapOldIds = new();
    public long WalkWordListCalls;
    public long DispatchPairCalls;
    public long ExpandSetEntriesCalls;
    public long DecodeRleToScratchCalls;
    public long CountdownTicks;
    public readonly SortedSet<ushort> SeenElementIds = new();

    // ---- far-table dispatch (SS:[0x44xx]) ----
    private readonly Dictionary<int, Action> _farHandlers = new();
    private readonly Dictionary<int, long> _farCallCounts = new();

    /// <summary>Per-slot far-call counts (registered slots included).</summary>
    public IReadOnlyDictionary<int, long> FarCallCounts
    {
        get { lock (_seamLock) { return new Dictionary<int, long>(_farCallCounts); } }
    }

    /// <summary>Register a delegate for a SS:[0x44xx] far-table slot.</summary>
    public void RegisterFarHandler(int ssOffset, Action handler) => _farHandlers[ssOffset] = handler;

    /// <summary>call far ss:[off] — registered delegates run; unknown slots seam.</summary>
    public void FarCall(int ssOffset)
    {
        SceneSystem.HotSpot = "FarCall";
        lock (_seamLock)
        {
            _farCallCounts[ssOffset] = _farCallCounts.TryGetValue(ssOffset, out long n) ? n + 1 : 1;
        }
        if (_farHandlers.TryGetValue(ssOffset, out Action? h))
        {
            h();
        }
        else
        {
            Seam("far", (ushort)ssOffset);
        }
    }

    public SceneSystem()
    {
        Heap = new HeapManager(this);
        // The engine DS window and loader heap share the target's real-mode
        // memory; DS-relative reads must observe bytes DOS just loaded at DS:DX.
        Ds = new DsPage(Heap.Mem, 0x0D48);
        // The EsPage window shares the heap family's RealMem and tracks the
        // live ES register emulation: every ES:off access resolves at
        // (EsSeg<<4)+(off&0xFFFF) with 20-bit wrap, exactly as the 8086 would,
        // so decoded set blocks written by the heap family at their real ES
        // segments are visible here from the first staging onwards. Real-mode
        // segments need NOT be 64 KiB-aligned (the target's heap ES is e.g.
        // 0x9746); the old fixed base-0 window made every ES read see zeros,
        // which is what starved the whole video path (CX=0 RLE swallows).
        EsPage = new DsPage(Heap.Mem, 0, () => EsSeg);
        // The 9594 subtree swaps DS to the block segment [5FD9]; BlockPage
        // tracks that word live so all block reads land in the heap image.
        BlockPage = new DsPage(Heap.Mem, 0, () => Ds.W(0x5FD9));
        CsPage = new DsPage();
        for (int i = 0; i < CodeSegImageData.Length; i++)
        {
            CsPage.B(i, CodeSegImageData.Bytes[i]);
        }
        // 8BB8's LDS SI,[60C7] selects this source window. Oracle sampling
        // confirmed this live far pointer at the scene entry used by the port.
        BufferPage = new DsPage(Heap.Mem, 0, () => Ds.W(0x60C9));
        Ds.W(0x60C7, 0x62FC);
        Ds.W(0x60C9, 0x4124);
        // Load-time image seed: the target's EXE loader copies DS:0x0000..0x44C3
        // (file 0xBEA0..EOF of the byte-exact build) into DS before the program
        // runs. Seeding the whole image gives the walk word lists (DS 0x14A0..
        // 0x1580, 0x3A84..), the B3xx pair table, the ASCIIZ name pool and the
        // 42A7 directory their real load-time values, replacing the old 0xFFFF
        // stopgap that made every walk ret on the first word.
        for (int i = 0; i < DsInitImageData.Length; i++)
        {
            Ds.B(i, DsInitImageData.Bytes[i]);
        }

        // Resource directory: the full embedded DS region (B3xx pair table,
        // ASCIIZ name pool, 62 {size,name} records, 92-entry word table, and the
        // trailing zero-size records), extracted verbatim from the target by
        // wasm\tools\gen_resource_directory.py (see ResourceDirectoryData).
        // Static; seeded so the loader family (017E:BA15) and the music-event
        // path (event+0x44 -> 42A7 table) can resolve names once activated.
        byte[] directory = ResourceDirectoryData.Bytes;
        for (int i = 0; i < directory.Length; i++)
        {
            Ds.B(ResourceDirectoryData.DsBase + i, directory[i]);
        }

        // Heap-state seed (resource-loading tranche, phase 2): mirror the live
        // target's engine window (MCP oracle, port 3777, DS=0xD48, no-EMS
        // config per DUNE.BAT minus "EMS 386"):
        //   [54AC] heap cursor      = 0x0000
        //   [54AE] heap-top word    = 0x4074 (fresh-boot oracle trace: the
        //          entry stub path leaves the DOS-loaded top here at 0F51
        //          entry; the earlier 0x9746 came from a mid-run capture)
        //   [54B0] heap limit       = 0x9FFF
        //   [54B6] RleDispatch gate = 0x00 — write-breakpoint recon on the
        //          live target shows [54B6] held constant at 0x00 while the
        //          demo loops; the adjacent [54B7] is PitTimerChain's loop
        //          countdown byte (cycles 10→0, observed 0x02..0x04). With
        //          the gate at 0x00, cmp AL,[54B6] always yields CF=0, so
        //          RleDispatch skips BOTH the B55D and B47A seams for every
        //          id and takes the BB58 file-open path — matching the oracle
        //          capture's strict 1:1 BB58↔BA15 alternation (exec-BP recon,
        //          session-state\recon_execbp.ps1). The seam hooks stay wired
        //          for fidelity should the gate ever be non-zero.
        Ds.W(0x54AC, 0x0000);
        Ds.W(0x54AE, 0x4074);
        Ds.W(0x54B0, 0x9FFF);
        Ds.W(0x54B6, 0x0000);

        // Divisor table at SS:0x3DFC (oracle-verified 2026-12-28: read_memory
        // SS=0x0D48 shows 256,288,320,352,384,448,512,640). The 95D8
        // `mov BP,[BP+3DFC]` encoding (8B AE) is SS-default — SS never swaps
        // (the 9598 `lds SI,[5FD7]` only swaps DS) — so this table lives in
        // the engine window, NOT the ES-swapped block page. Index BP is
        // ((id & 0x1C00) byte-swapped) >> 1 ∈ {2..14}; entry 0 (256) is
        // unreachable from the 95C6 jne path but seeded for fidelity.
        ReadOnlySpan<ushort> divTable = stackalloc ushort[] { 256, 288, 320, 352, 384, 448, 512, 640 };
        for (int i = 0; i < divTable.Length; i++)
        {
            Ds.W(0x3DFC + 2 * i, divTable[i]);
        }

        // Scene-DS juggle words — oracle snapshot (MCP, port 3777, live demo,
        // no-EMS config): [5FEC]=0x30D4, [5FEE]=0xA000, [5FF0]=0x30D4,
        // [5FF4]=0x2134. These words drive the 9439 gate ([5FEC]!=[5FEE] →
        // far [4484] scan output), the 966D lds SI,[5FD7] walk staging, and
        // the 944D/9418 ES=[5FEE] staging. Seeding the live snapshot lets the
        // W3 driver family see meaningful non-zero state from t=0 instead of an
        // all-zero Ds page (where the 9439 gate could never open). The target
        // rewrites these as scenes rotate; the model tracks them the same way.
        Ds.W(0x5FEC, 0x30D4);
        Ds.W(0x5FEE, 0xA000);
        Ds.W(0x5FF0, 0x30D4);
        Ds.W(0x5FF4, 0x2134);

        // The managed runtime starts at the 017E:0749 main loop, after the
        // target's 017E:B1FF setup path has initialized these scene globals.
        // Values are from the first 017E:0749 entry on a clean --Debug oracle
        // run (port 3778); the omitted words in this range are zero there.
        Ds.W(0x5FFF, 0x00ED);
        Ds.W(0x6001, 0x00AB);
        Ds.W(0x6005, 0x013F);
        Ds.W(0x6009, 0x00C7);
        Ds.B(0x600F, 0xFF);
        Ds.W(0x6011, 0x3DAC);

        // T1 script-stream image seed: the target's EXE loader copies the
        // DS:0xE97C..0xFFFF tail (the choreography script bytes) into DS at
        // load time, exactly like the 0x0000.. image above. Seeding it here
        // lets RunScript (017E:2D51) resolve real choreography from the first
        // call instead of reading the zero-fill stopgap.
        for (int i = 0; i < DsScriptStreamImageData.Bytes.Length; i++)
        {
            Ds.B(0xE97C + i, DsScriptStreamImageData.Bytes[i]);
        }

        // [541F] is the RunScript stack pointer (target: mov [541F],SP at 2D54);
        // 0x47A8 is the live SS:SP at the 2D51 entry (oracle-verified). Seeded
        // at t=0 so slot telemetry matches the paused oracle before the first
        // RunScript call; the ENTRY rewrites the same constant on every call.
        Ds.W(0x541F, 0x47A8);
    }

    // ------------------------------------------------------------------
    // Core: 94A7 FetchSetElement (file 0x96A7)
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:94A7 — swap the current set element (Word3E0C), maintain the
    /// free list, resolve the element's table entry at 5E63 (stride 4), and
    /// stage Word5FD7/Word5FD9 with the resolved block offset/segment.
    /// Returns AX as the target does (the new element id).
    /// </summary>
    public ushort FetchSetElement(ushort id)
    {
        FetchSetElementCalls++;
        SeenElementIds.Add(id);

        // The target preserves BX/CX/DX/BP/SI/DI across the whole body (MCP
        // live-verified: push BX @94A7; push SI/DI @94B2-B3; the alloc path
        // pushes CX/DX/BP/SI @94DC-DF with balanced pops; the tail @950B-950D
        // pops them; only AX/ES are truly clobbered). The model never writes
        // Bx/Dx/Bp here, but the swap path writes Si/Di/Cx — preserve those so
        // callers that rely on them stay faithful (Block2C53's loop count
        // CX=[52F4]; Block2B94's lea DX,[SI+6]).
        ushort entrySi = Si, entryDi = Di, entryCx = Cx;

        ushort old = Ds.W(0x3E0C);      // 94AA: xchg word [3E0C],bx — BX←old, [3E0C]←id; AX stays =id
        Ds.W(0x3E0C, id);
        Hi($"fetch id={id:X4} old={old:X4}"); // exp-2: element swap sequence
        Ax = id;                        // 94AE: cmp ax,bx / 94B0: je ret (AX never mutated by 94A7)
        if (Ax == old)
        {
            FetchEarlyRet++;
            return Ax;                     // same element: 94B0 -> 970D pop bx; ret
        }
        FetchSwapPath++;
        SwapOldIds.Add(old);

        if ((old & 0x4000) == 0)       // 94B4: shl bx,1; 94B6: js — BX=old, skips when old >= 0x4000
        {
            Si = Ds.W(0x54C0);               // 94B8: mov si,[54C0] (free head)
            Ds.W(0x5F5B + ((old << 1) & 0xFFFF), Si); // 94BC: mov [bx+5F5B],si — free-list push for OLD
        }

        // 94C0: mov si,ax; shl si,1; shl si,1; add si,5E63; les di,[si]
        // AX = the NEW id here (the xchg loaded old into BX, not AX), so the
        // table entry resolved is entry[new] — not entry[old].
        Si = (ushort)(((id << 1) << 1) + 0x5E63); // 16-bit wrap, as the 8086
        Di = Ds.W(Si & 0xFFFF);
        EsSeg = Ds.W((Si + 2) & 0xFFFF);

        if (EsSeg != 0)                  // 94CC: mov bx,es; or bx,bx; je 94DC
        {
            if (Di > 2)                   // 94D2: cmp di,2; jbe 9503
            {
                ExpandSetEntries();        // 94D7: call 950F
            }
        }
        else
        {
            // 94DC alloc path: push cx/dx/bp/si; mov si,ax; call BA15;
            // cmp word es:[di],2; jbe; call 950F; pop si; mov di,[es:di];
            // sub cx,di; mov [si],di; mov [si+2],es; mov ax,[3E0C];
            // call far [4454]; pop bp/dx/cx.
            // NOTE: 94DF pushes SI (=entry[new] address) and 94EE pops it back,
            // so the 94F4/94F6 writes land in table entry[new], NOT in DS:[old].
            // A/B 2026-12-28 (bisect E2..F2): the WIP EsPage.Rebase(EsSeg)
            // calls around the 94E5/94EF ES:[DI] reads made the demo CRAWL —
            // root cause found 2026-12-29: DsPage masked its linear base with
            // & 0xFFFF0, so Rebase(0x9746) anchored at 0x7460 (top segment
            // nibble dropped) instead of 0x97460. The mask is gone and EsPage
            // now tracks the EsSeg register live; real-mode segments need no
            // 64 KiB alignment.

            Si = id;                      // 94E0: mov si,ax — AX=id (the target passes the NEW id to BA15)
            (Di, EsSeg) = HeapAllocate(id); // 94E2: call 0xBC15 (BA15) — seamed
            if (EsPage.W(Di & 0xFFFF) > 2) // 94E5: cmp word es:[di],2; jbe 94EE
            {
                ExpandSetEntries();        // 94EB: call 950F
            }
            Si = (ushort)(((id << 1) << 1) + 0x5E63); // 94EE: pop si — restores the entry[new] address
            Di = EsPage.W(Di & 0xFFFF);   // 94EF: mov di,word es:[di]
            Cx = (ushort)(Cx - Di);       // 94F2: sub cx,di
            Ds.W(Si & 0xFFFF, Di);        // 94F4: mov word [si],di — SI = entry[new] address
            Ds.W((Si + 2) & 0xFFFF, EsSeg); // 94F6: mov word [si+2],es
            TableAWrites++;
            LastTableAWrites.Add((Si, Di, EsSeg));
            Ax = Ds.W(0x3E0C);             // 94F9: mov ax,[3E0C]
            FarCall(0x4454);                // 94FC: call far [4454]
        }

        // 9503 tail: mov [5FD7],di; mov [5FD9],es; pop di; pop si; pop bx; ret
        Ds.W(0x5FD7, Di);
        Ds.W(0x5FD9, EsSeg);
        Si = entrySi; Di = entryDi; Cx = entryCx; // the target's pops preserve the caller's registers
        return Ax;
    }

    /// <summary>
    /// BA15 (017E:BA15) — the heap/event interpreter entry the 94A7 alloc
    /// path calls with SI=swapped-out element id. Real BA15 indexes the
    /// 42A7 word table (the same dispatcher music events use), ensures heap
    /// capacity (BA7B) and dispatches (BA32 -> B75D/BD58/B67A -> BDCE).
    /// The hookless fallback bumps 0x10 bytes; DemoRuntime wires the real loader.
    /// </summary>
    public Func<ushort, (ushort Offset, ushort Segment)>? HeapAllocateHook { get; set; }

    private (ushort, ushort) HeapAllocate(ushort id)
    {
        if (HeapAllocateHook is not null)
        {
            return HeapAllocateHook(id);
        }

        Seam("BA15", 0xBA15);
        // Bump-model stopgap: cursor offset at 54AC, segment handle at 54AE.
        ushort offset = Ds.W(0x54AC);
        ushort segment = Ds.W(0x54AE);
        if (segment == 0)
        {
            segment = 0x9902; // a plausible non-zero handle (target live: 0x9902)
        }
        Ds.W(0x54AC, (ushort)(offset + 0x10));
        return (offset, segment);
    }

    // ------------------------------------------------------------------
    // Core: 950F ExpandSetEntries (file 0x970F)
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:950F — low-byte dedupe guard (XCHG byte [5FDB],AL; CMP/JE ret),
    /// then the per-entry expansion scan: the ES LODSW word-list walk with the
    /// misaligned 0x100 skip, the id>>8 count (0 -> 0x100 special case), the
    /// 0xFFFF terminator and the per-entry far 440C (1CFC:09A8
    /// CompareAndCopyRow) calls. Scan bytes oracle-verified via MCP
    /// (read_memory, segment 0x017E) — the port below is byte-exact.
    /// </summary>
    public void ExpandSetEntries()
    {
        SceneSystem.HotSpot = "ExpandSetEntries";
        ExpandSetEntriesCalls++;
        // 950F: mov ax,[3E0C]; mov ah,al; xchg byte [5FDB],al; cmp al,ah; je ret
        byte al = (byte)(Ds.W(0x3E0C) & 0xFF);
        byte prev = Ds.B(0x5FDB);
        Ds.B(0x5FDB, al);
        if (al == prev)
        {
            return; // 951A: je — element low byte unchanged, nothing to expand
        }
        ScanExpandSetEntries();
    }

    /// <summary>
    /// The 951C..9558 scan body: push cx/dx/di; mov si,2; then the ES lodsw
    /// loop. The target clobbers SI across 950F (never pushes it) and restores
    /// CX/DX/DI with the 9555 terminator pops — mirrored here.
    /// </summary>
    public static string LastScanDiag = "";

    private void ScanExpandSetEntries()
    {
        ushort savedCx = Cx, savedDx = Dx, savedDi = Di;
        {
            // Block fingerprint: compare the block's first 512 bytes against every
            // decoded asset (AssetStore.Decoded == SqzDecoder == python ground
            // truth). best=<name>(<leading-match>/<asset-len>) says whether the
            // runtime heap block IS the decoded payload, and where it diverges.
            var blk = new byte[512];
            for (int i = 0; i < 512; i++) blk[i] = EsPage.B(i);
            string bestName = "-"; int bestMatch = -1; int bestLen = 0;
            foreach (var kv in DuneRepro.Engine.Resources.AssetStore.Decoded)
            {
                var d = kv.Value; int m = 0; int lim = Math.Min(512, d.Length);
                while (m < lim && blk[m] == d[m]) m++;
                if (m > bestMatch) { bestMatch = m; bestName = kv.Key; bestLen = d.Length; }
            }
            LastScanDiag = $"es={Heap.EsSegment:X4} cur=[54AC]{Ds.W(0x54AC):X4} top=[54AE]{Ds.W(0x54AE):X4} lim=[54B0]{Ds.W(0x54B0):X4} " +
                $"bbce={Heap.BbceOk}/{Heap.BbceErr} blk={Convert.ToHexString(blk)} best={bestName}({bestMatch}/{bestLen})";
        }
        // EsPage tracks EsSeg live (base provider), so the scan's `es lodsw`
        // reads the set block at ES=EsSeg without an explicit re-anchor.
        Si = 2;               // 951F: mov si,2
        const int StartSi = 2;
        long iterations = 0;
        var trace = new string[12]; int tN = 0;
        while (true)
        {
            if (++iterations > 0x20000)
            {
                // Degenerate-data backstop (see the SI-wrap guard below): a
                // deterministic walk over 64 KiB of state cannot take more than
                // two full state-space passes before cycling.
                LastScanDiag += $" FLOOD it={iterations} trace=[{string.Join(",", trace)}]";
                break;
            }
            ushort w = EsPage.W(Si & 0xFFFF);   // 9522: es lodsw
            if (tN < 12) trace[tN++] = $"{Si:X4}:{w:X4}";
            Si = (ushort)((Si + 2) & 0xFFFF);
            if (w == 0x100)
            {
                // 9524: cmp ax,0x100 / 9527: jne / 9529: add si,3 / 952C: jmp —
                // the misaligned +3-stride skip over the 0x0100 marker words
                Si = (ushort)((Si + 3) & 0xFFFF);
                continue;
            }
            Bx = w;                     // 952E: mov bx,ax — the entry id
            Ax = (ushort)(w + 1);        // 9530: inc ax — ZF only when w==0xFFFF
            if (Ax == 0)
            {
                break;                   // 9531: je 9555 — terminator: pop di/dx/cx; ret
            }
            // 9533: mov cl,bh; xor bh,bh; and cx,0xFF; jne 953F; inc bh —
            // count = the id's HIGH byte; the 0 -> 0x100 special case. The
            // `xor bh,bh` also shrinks BX to its LOW byte before the x3
            // multiply: the scaled offset is (w & 0xFF)*3, NOT 3*w. MCP ground
            // truth (BP 1CFC:09A8, 2026-12-28): real list words 0x2C50,
            // 0x2FD0, 0x3020, 0x5080 produced (BX,CX) = (240,132),(624,141),
            // (96,144),(384,240) — always BX=3*(w&0xFF), CX=3*(w>>8), and
            // BX+CX never exceeded 765, so the real Scratch never overran.
            ushort count = (ushort)(w >> 8);
            if (count == 0)
            {
                count = 0x100;
            }
            Bx = (ushort)((w & 0xFF) * 3);       // 953F: mov ax,bx; add bx,bx; add bx,ax
            Cx = (ushort)((count * 3) & 0xFFFF); // 9545: mov ax,cx; add cx,cx; add cx,ax
            Dx = Si;                    // 954B: mov dx,si — source offset in the block
            Si = (ushort)((Si + Cx) & 0xFFFF);   // 954D: add si,cx — skip the row bytes
            FarCall(0x440C);             // 954F: call far [440C] — CompareAndCopyRow
            // Degenerate-data guard: a real block always ends with the 0xFFFF
            // terminator word; the model's stopgap heap blocks are zero-filled,
            // where w=0 -> id=0 -> count 0x100 -> CX=0x300 would advance SI by
            // a fixed stride forever. Bail when SI returns to its start offset —
            // the walk has cycled the window without a terminator. Lands with
            // real block content in the B55D block-manager tranche.
            if ((Si & 0xFFFF) == StartSi)
            {
                break;
            }
        }
        // 9555: pop di; pop dx; pop cx — the terminator's pops restore the
        // caller's registers; SI stays clobbered, exactly as on the target.
        Cx = savedCx; Dx = savedDx; Di = savedDi;
    }

    // ------------------------------------------------------------------
    // Core: 9580 WalkWordListToDriver (file 0x9780) / 9594 (file 0x9794)
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:9580 — LODSW loop over the DS word list at DS:SI: each element
    /// is a triple (id, W2, W3); 9594 is called with AX=id, BX=W3, DX=W2;
    /// the 0xFFFF sentinel word rets out (95D1: ret).
    /// </summary>
    public void WalkWordListToDriver()
    {
        SceneSystem.HotSpot = "WalkWordListToDriver";
        WalkWordListCalls++;
        while (true)
        {
            Ax = Ds.W(Si & 0xFFFF);                       // 9580: lodsw
            Si = (ushort)((Si + 2) & 0xFFFF);
            if (Ax == 0xFFFF)
            {
                return;                                       // 9581: cmp/je 95D1 (ret)
            }
            Bx = Ax;                                           // 9586: mov bx,ax
            Ax = Ds.W(Si & 0xFFFF);                       // 9588: lodsw
            Si = (ushort)((Si + 2) & 0xFFFF);
            Dx = Ax;                                           // 9589: mov dx,ax
            Ax = Ds.W(Si & 0xFFFF);                       // 958B: lodsw
            Si = (ushort)((Si + 2) & 0xFFFF);
            (Bx, Ax) = (Ax, Bx);                             // 958C: xchg bx,ax
            ushort cursor = Si;              // 958E: push si
            DispatchWordListPair();                             // 958E: call 9594
            Si = cursor;                   // 9590: pop si — 9594 clobbers Si
        }
    }

    /// <summary>
    /// 017E:9594 — dispatch one word-list element: ES=[5FF0]; DS:SI = the
    /// current set block (far pair 5FD7/5FD9); the 512-entry pointer table
    /// at the block base resolves the element to its RLE resource; the header
    /// words feed the far 4418 (1CFC:010F) path or the local 95D2 div path.
    /// Caller sets AX=id, BX/DX per the 9580 triple.
    /// </summary>
    public void DispatchWordListPair()
    {
        SceneSystem.HotSpot = "DispatchWordListPair";
        DispatchPairCalls++;
        EsSeg = Ds.W(0x5FF0);                 // 9594: mov es,[5FF0]
        Si = Ds.W(0x5FD7);                     // 9598: lds si,[5FD7] (DS:=[5FD9])
        Bp = (ushort)(Ax & 0x1FF);            // 959C: mov bp,ax; and bp,0x1FF
        Bp = (ushort)(Bp << 1);               // 95A2: shl bp,1
        ushort blockBase = Si;                  // exp-2: staged block base ([5FD7])
        ushort ent = BlockPage.W((Si + Bp) & 0xFFFF); // 95A4: word ds:[bp+si] = table entry for this id
        Si = (ushort)((Si + ent) & 0xFFFF);   // 95A4: add si,word ds:[bp+si] (DS=[5FD9])

        ushort elementId = Ax;                   // 95A7: mov cx,ax; 95A9: push ax
        Cx = Ax;
        Ax = BlockPageLodsw();                      // 95AA: lodsw (RLE header word 0)
        byte ch = (byte)((Cx >> 8) & 0x60);        // 95AB: and ch,0x60
        Ax = (ushort)((Ax & 0x00FF) | ((((Ax >> 8) | ch) & 0xFF) << 8)); // 95AE: or ah,ch
        Di = Ax;                                     // 95B0: mov di,ax
        Ax = BlockPageLodsw();                      // 95B2: lodsw (RLE header word 1)
        Cx = Ax;                                     // 95B3: mov cx,ax
        Hi($"hdr id={(Bp >> 1):X3} si={Si:X4} cx={Cx:X4} di={Di:X4} es={EsSeg:X4} base={blockBase:X4} ent={ent:X4}");
        if (FlagByte957F != 0)                 // 95B5: cmp byte cs:[957F],0; je; mov ch,[957F]
        {
            Cx = (ushort)((Cx & 0x00FF) | (FlagByte957F << 8));
        }

        Ax = elementId;                         // 95C2: pop ax
        Ax &= 0x1C00;                           // 95C3: and ax,0x1C00
        if (Ax != 0)                             // 95C6: jne 95D2
        {
            Dbg("9594 -> local95D2");
            LocalPath95D2(); Dbg("9594 local95D2 done");
        }
        else
        {
            Dbg("9594 -> far4418");
            FarCall(0x4418);                       // 95C8: call far ss:[4418] -> 1CFC:010F
            Dbg("9594 far4418 done");
        }
        // 95CD: mov ax,ss; mov ds,ax — DS restore; the model's DS page never
        // left, so this is a no-op here.
    }

    private ushort BlockPageLodsw()
    {
        ushort v = BlockPage.W(Si & 0xFFFF);
        Si = (ushort)((Si + 2) & 0xFFFF);
        return v;
    }

    /// <summary>
    /// 017E:95D2 (file 0x97D2) — the local path 9594 takes when the element
    /// id has bits 10-12 set: byte-swap the id, index the div table at
    /// SS:0x3DFC (engine window — SS-default encoding, oracle-verified), two
    /// 16-bit divides, then conditionally
    /// 960A (DecodeRleToScratch) and far 4490 (1CFC:0169).
    /// </summary>
    private void LocalPath95D2()
    {
        SceneSystem.HotSpot = "LocalPath95D2";
        Ax = (ushort)(((Ax & 0x00FF) << 8) | ((Ax >> 8) & 0x00FF)); // 95D2: xchg al,ah
        Bp = Ax;                              // 95D4: mov bp,ax
        Bp >>= 1;                             // 95D6: shr bp,1
        if (Bp == 0)
        {
            LastLocalPath95D2 = $"in-ax-swapped={Ax:X4} bp=0 (div guard)";
            return; // div-by-zero guard; the target would #DIV — model proceeds
        }
        Bp = Ds.W((Bp + 0x3DFC) & 0xFFFF); // 95D8: mov bp,[bp+3DFC] — SS-default (8B AE); SS never swaps
        LastLocalPath95D2 = $"swapped={Ax:X4} bp={Bp:X4} blockSeg={BlockPage.BaseSegment:X4}";

        Ax = (ushort)(Di & 0x1FF); // 95DC: mov ax,di; and ax,0x1FF
        ushort dxSaved = Dx;        // 95E1: push dx
        Ax = (ushort)((Ax & 0x00FF) << 8); // 95E2: xchg al,ah (AH was 0)
        // 95E4: xor dx,dx; 95E6: div bp -> AX=q1, DX=r1
        Div16();
        Dx = dxSaved;              // 95E8: pop dx
        ushort q1 = Ax;               // 95E9: push ax (q1 rides in a local)
        // 95EA: mov ax,cx; xor ah,ah — CX is READ ONLY here (target keeps
        // FD33; clobbering it fed Rle0CF7 cx=0 → 65535-row loop, 116 s stall).
        ushort cxLow = (ushort)(Cx & 0x00FF);
        Ax = (ushort)(cxLow << 8);   // 95EF: xchg al,ah (AH=0) -> (CX&0xFF)<<8
        // 95F1: xor dx,dx; 95F3: div bp -> AX=q2, DX=r2
        Div16();
        Dx = dxSaved;              // 95F5: pop dx
        byte cl = (byte)(Ax & 0xFF); // 95F6: mov cl,al
        int q2Saved = Ax & 0xFF;
        Cx = (ushort)((Cx & 0xFF00) | cl);
        Ax = q1;                    // 95F8: pop ax — q1 back in AX

        Dbg($"95D2 pre: q1={q1:X4} q2={q2Saved:X2} cx={Cx:X4} di={Di:X4} dx={Dx:X4} bp={Bp:X4}");
        if (((short)Di) < 0)       // 95F9: or di,di; 95FB: jns 9800
        {
            Dbg("95D2 rle>");
            DecodeRleToScratch();   // 95FD: call 960A
            Dbg("95D2 rle<");
        }
        LastLocalPath95D2 += $" -> q1={q1:X4} q2={q2Saved:X2} cx={Cx:X4} di={Di:X4} dx={Dx:X4}";
        Dbg("95D2 far4490>");
        FarCall(0x4490);           // 9800: call far ss:[4490] -> 1CFC:0169
        Dbg("95D2 far4490<");
        // 9805: mov ax,ss; mov ds,ax — DS restore (no-op in the model).
    }

    /// <summary>8086 DIV bp semantics on the register file: AX:DX / BP...
    /// the target does xor dx,dx first, so this is AX/BP -> AX=q, DX=r.</summary>
    private void Div16()
    {
        SceneSystem.HotSpot = "Div16";
        if (Bp == 0)
        {
            return; // guard; target would trap
        }
        ushort q = (ushort)(Ax / Bp);
        Dx = (ushort)(Ax % Bp);
        Ax = q;
    }

    /// <summary>
    /// 017E:960A — DecodeRleToScratch (oracle-verified via MCP
    /// read_disassembly, segment 0x017E). An RLE *record* decoder:
    ///   in:  SI = cursor in the set-block window (DS after 9594's
    ///        `lds SI,[5FD7]` — the model's EsPage); the word at SI-2 has
    ///        its low byte = number of runs to decode;
    ///        DI = source pointer (only feeds the dead BP/BX length
    ///        accumulator — never a loop condition on the target).
    ///   out: decoded bytes land at SS:66F6 (the engine window = Ds here);
    ///        SI = 0x66F6 on exit; AX/BX/CX/DI/ES/BP restored by the pops.
    /// Per run one signed control byte: 0x00..0x7F → literal run of (v+1)
    /// bytes copied from the source (rep movs); 0x80..0xFF → fill run of
    /// (1-v) copies of the NEXT byte (lods + rep stos). The outer loop runs
    /// exactly [SI-2]&0xFF times (push cx / pop cx / loop pair at 9629/964C).
    /// </summary>
    private void DecodeRleToScratch()
    {
        SceneSystem.HotSpot = "DecodeRleToScratch";
        DecodeRleToScratchCalls++;
        // 9617..9622: BP=((DI&0x1FF)+3)>>2<<1 rides in the dead BX counter —
        // BX is subtracted but never tested, so the arithmetic is skipped.
        ushort runCount = BlockPage.B((Si - 2) & 0xFFFF); // 9624: mov cx,[si-2] (DS=[5FD9]); 9627: xor ch,ch
        int dest = 0x66F6;                           // 9614: mov di,66F6 (SS:scratch)
        for (int run = 0; run < runCount; run++)
        {
            byte ctl = BlockPage.B(Si & 0xFFFF);   // 962C: lods al (DS=[5FD9]:SI on target)
            Si = (ushort)((Si + 1) & 0xFFFF);
            if ((ctl & 0x80) != 0)
            {
                int n = 1 - (sbyte)ctl;             // 963F..9643: CL = 1-ctl (2..129)
                byte val = BlockPage.B(Si & 0xFFFF); // 9647: lods al — fill value
                Si = (ushort)((Si + 1) & 0xFFFF);
                for (int i = 0; i < n; i++)
                {
                    Ds.B((dest + i) & 0xFFFF, val); // 9648: rep stosb
                }
                dest += n;
            }
            else
            {
                int n = ctl + 1;                     // 9631..9635: CL = ctl+1 (1..128)
                for (int i = 0; i < n; i++)
                {
                    Ds.B((dest + i) & 0xFFFF, BlockPage.B((Si + i) & 0xFFFF)); // 9639: rep movsb (src DS=[5FD9], dst ES=SS engine window)
                }
                Si = (ushort)((Si + n) & 0xFFFF);
                dest += n;
            }
        }
        Si = 0x66F6;               // 964F: mov si,66F6 — decoded data is now at DS:SI
        // 9652 mov ax,ss; mov ds,ax — DS restore; model's Ds window never left.
        // 9656..965B pops restore BP/ES/DI/CX/BX/AX; only SI stays clobbered.
    }

    // ------------------------------------------------------------------
    // 940F ScratchClear veneer / 93E7 / 93F9
    // ------------------------------------------------------------------

    /// <summary>017E:940F — mov es,[5FF0]; call far [4424] (1CFC:1630).</summary>
    public void ScratchClear()
    {
        SceneSystem.HotSpot = "ScratchClear";
        EsSeg = Ds.W(0x5FF0); // 940F: mov es,[5FF0]
        FarCall(0x4424);      // 9413: call far [4424]
    }

    /// <summary>MainLoop's 07CD ScratchClear variant — same far target but the
    /// ES base comes from the staged word [5FEE] instead of the juggled
    /// [5FF0]. Wired to MainLoop.ScratchClearHook in DemoRuntime.</summary>
    public void ScratchClearStaged()
    {
        SceneSystem.HotSpot = "ScratchClearStaged";
        EsSeg = Ds.W(0x5FEE); // 07CD: mov es,[5FEE]
        FarCall(0x4424);      // 07D1: call far [4424]
    }

    /// <summary>017E:93E7 — scene-DS juggle: mov [5FF0],[5FEC].</summary>
    public void SceneDsJuggle()
    {
        SceneSystem.HotSpot = "SceneDsJuggle";
        Ds.W(0x5FF0, Ds.W(0x5FEC)); // 93E7: push [5FEC]; pop [5FF0]
    }

    /// <summary>
    /// 017E:93F9 — the W1 dispatch wrapper: call 93E7; push [5FEE];
    /// push [5FEC]; pop [5FEE]; call BP (BP=W1); pop [5FEE]; ret.
    /// </summary>
    private static int _w1Trace;
    private static int _dbgTrace;
    internal static void Dbg(string msg)
    {
        if (_dbgTrace++ < 2000) Console.Error.WriteLine($"[dbg] {_dbgTrace} [+{Engine.Core.TraceClock.Ms}ms] {msg}");
    }

    // exp-2 sequence channel: high-cap trace for the dispatch/fetch/load
    // sequence comparison against the oracle. Distinct from Dbg's 2000-line
    // budget so a long capture is never truncated by unrelated traces.
    private static int _hiTrace;
    internal static void Hi(string msg)
    {
        if (_hiTrace++ < 200000) Console.Error.WriteLine($"[hi] {_hiTrace} [+{Engine.Core.TraceClock.Ms}ms] {msg}");
    }
    public void Dispatch93F9(ushort w1)
    {
        SceneSystem.HotSpot = "Dispatch93F9";
        if (_w1Trace++ < 500) Console.Error.WriteLine($"[w1] 0x{w1:X4}");
        SceneDsJuggle();                       // 93F9: call 93E7
        ushort staged = Ds.W(0x5FEE);        // push [5FEE]
        Ds.W(0x5FEE, Ds.W(0x5FEC));        // push [5FEC]; pop [5FEE]
        DispatchSceneHandler(w1);              // call BP
        Ds.W(0x5FEE, staged);                // pop [5FEE]
    }

    // ------------------------------------------------------------------
    // W1 dispatch: the scene-handler family (segment offsets)
    // ------------------------------------------------------------------

    /// <summary>
    /// Dispatch one W1 script word (the target does `mov BP,AX; call 93F9`
    /// from the 0782 script walk; Dispatch93F9 wraps this with the DS juggle
    /// and 5FEE staging). Ported thunks run; unknown words seam + count.
    /// </summary>
    public void DispatchSceneHandler(ushort w1)
    {
        SceneSystem.HotSpot = "DispatchSceneHandler";
        CountW1Word(w1);
        switch (w1)
        {
            // 017E:081B — call 940F; AX=0x36; call 94A7; SI=0x1572; jmp 9580
            case 0x081B:
                ScratchClear();
                FetchSetElement(0x36);
                Si = 0x1572;
                WalkWordListToDriver();
                break;

            // 017E:082A — call 940F; AX=0x36; call 94A7; BX=2; DX=0x6C;
            // 10x loop: push AX; call 9594; pop AX; inc AX; cmp 0xA; jb.
            case 0x082A:
                ScratchClear(); Dbg("082a clear");
                FetchSetElement(0x36); Dbg("082a fetch36");
                Bx = 2;
                Dx = 0x6C;
                // 0833..0840 keeps the loop counter in AX across 9594's push/pop.
                // Stage the local counter before each call because the model mutates AX.
                for (ushort counter = 0; counter != 0x0A; counter++)
                {
                    Ax = counter;
                    DispatchWordListPair(); Dbg($"082a pair{counter}");
                }
                Ax = 0x0A; // 00A41: the loop exits with AX = 0x0A
                break;

            // 017E:0847 — call 940F; SI=0x14B4; jmp 0858 (tail).
            case 0x0847:
                ScratchClear();
                Si = 0x14B4;
                Tail0858();
                break;

            // 017E:084F — call 83C7 (PumpEvent4); call 940F; SI=0x14C2;
            // fallthrough 0858.
            case 0x084F:
                PumpEvent4();
                ScratchClear();
                Si = 0x14C2;
                Tail0858();
                break;

            // 017E:0858 — AX=0x2D; call 94A7; SI set by caller; jmp 9580.
            case 0x0858:
                Tail0858();
                break;

            // 017E:0861 — AX=0x2D; call 94A7; SI=0x14A0; jmp 9580.
            case 0x0861:
                FetchSetElement(0x2D);
                Si = 0x14A0;
                WalkWordListToDriver();
                break;

            // 017E:086D — AX=0x2D; call 94A7; BX=0x2A6; CX=0xC;
            // call far [44A4]; SI=0x896; BP=0xC; call A590; [51E1]=0x1E;
            // DX=0; BX=0x32; AX=5; jmp 9594.
            case 0x086D:
                FetchSetElement(0x2D);
                Bx = 0x2A6;
                Cx = 0xC;
                FarCall(0x44A4);
                Si = 0x896;
                Bp = 0xC;
                SchedulerRegisterHook?.Invoke(Si, Bp); // call A590 — countdown callback register
                Ds.B(0x51E1, 0x1E);
                Dx = 0;
                Bx = 0x32;
                Ax = 5;
                DispatchWordListPair();
                break;

            // 017E:0896 (countdownTick) — BX=0x2A6; CX=0xC; AL=[51E1];
            // or al,al; jle ret; call far [44A0]; dec [51E1].
            case 0x0896:
                CountdownTicks++;
                Bx = 0x2A6;
                Cx = 0xC;
                Ax = Ds.B(0x51E1);
                if ((sbyte)Ax <= 0) // or al,al; jle — signed test
                {
                    break;
                }
                FarCall(0x44A0);
                Ds.B(0x51E1, (byte)(Ds.B(0x51E1) - 1));
                break;

            // 017E:08AC (waitFor_key) — AX=0xC; call AAD6; jb ret;
            // cmp byte [51E1],0; jg loop; jmp 420E... err, 400E.
            case 0x08AC:
                WaitForKeystore();
                break;

            // 017E:08BE — call 9C83; AX=0x112; BX=0xAA; DX=0xDC; CX=8;
            // call 099E; jmp 0913 (projectionEntry).
            case 0x08BE:
                SceneSetup9C83();
                Ax = 0x112;
                Bx = 0xAA;
                Dx = 0xDC;
                Cx = 8;
                SceneHelper099E();
                ProjectionEntry();
                break;

            // 017E:08D3 (projectionHelper) — CX loop calling AFA0 (B1A0);
            // AAD6 probe; 9BDC (9DDC) x7; [5FFC] writes; clc; ret.
            case 0x08D3:
                ProjectionHelper08D3();
                break;

            // 017E:0913 (projectionEntry) — xor cx,cx; fallthrough 0915.
            case 0x0913:
                Cx = 0;
                goto case 0x0915;

            // 017E:0915 (projectionMath) — AX=0x2C; call 94A7; call 509A;
            // call 93E7; push cx; call 9796; pop ax; push ax; mul al;
            // shr ax,1; mov dx,ax; neg dx; push dx; xor bx,bx; xor ax,ax;
            // call 9665; mov ax,1; add dx,0x130; ... (tail unported).
            case 0x0915:
                ProjectionMath0915();
                break;

            // 017E:099E — [DS:0CF]=2; call 2AA3; AX=0x2D; call 94A7;
            // xor ax,ax; xor dx,dx; BX=0x38; call 9594; jmp 97CD.
            case 0x099E:
                SceneHelper099E();
                break;

            // 017E:09BA — AX=0x30; call 94A7; SI=0x1516; call 9580;
            // AX=0x2F; call 94A7; SI=0x14D6; jmp 9580 (09C6 tail).
            case 0x09BA:
                FetchSetElement(0x30);
                Si = 0x1516;
                WalkWordListToDriver();
                Tail09C6();
                break;

            // 017E:09F1 — pattern tick (scheduler period 0x0D; registered by case 0x0A22).
            case 0x09F1:
                Tick09F1();
                break;

            // 017E:0C4F — scenery tick (scheduler period 0x10; registered by case 0x0C21).
            case 0x0C4F:
                Tick0C4F();
                break;

            // 017E:0D5A — walk tick (scheduler period 3; registered by case 0x0CF2).
            case 0x0D5A:
                Walk0D5A();
                break;

            // 017E:09D2 — BL=8; fallthrough 09D4.
            case 0x09D2:
                Bx = (ushort)((Bx & 0x00FF) | 8); // mov bl,8
                goto case 0x09D4;

            // 017E:09D4 — call 09EB (tailJump2B97); call 2BAB;
            // [51E1]=0; fallthrough 09DF.
            case 0x09D4:
                TailJump2B97();
                Block2BAB();
                Ds.B(0x51E1, 0);
                goto case 0x09DF;

            // 017E:09DF — AX=0x2E; call 94A7; SI=0x14F0; jmp 9580.
            case 0x09DF:
                FetchSetElement(0x2E);
                Si = 0x14F0;
                WalkWordListToDriver();
                break;

            // ---- script-interpreter tranche: W1 0A22..97A2 + W4 0A22..405A ----
            // All bodies below were verified byte-exact against the live target
            // (MCP oracle, segment 017E). W4 words reach this switch through
            // DispatchW4Handler (target 07BC `clc; call near AX` — a direct
            // near call, no 93F9 DS juggle and no 5FEE staging).

            // 017E:0A22 (W4) — SI=0x09F1; BP=0x000D; call A590; clc; ret.
            case 0x0A22:
                Si = 0x09F1; // 0A22: mov si,0x09F1
                Bp = 0x000D; // mov bp,0x000D
                SchedulerRegisterHook?.Invoke(Si, Bp); // call A590 — register 0x09F1 (period 0x0D)
                Carry = false;          // clc; ret
                break;

            // 017E:0A49 — call 09DF; call 9776; AL=7; DX=0; call 0A2D;
            // jmp 7B9E.
            case 0x0A49:
                DispatchSceneHandler(0x09DF); // call 09DF (fetch 0x2E + walk)
                DriverCall9776();
                Ax = (ushort)((Ax & 0xFF00) | 7); // mov AL,7 — partial write
                Dx = 0;                    // xor DX,DX
                AddScoreAndScroll0A2D();   // call 0A2D
                RefreshSceneContent7B9E();
                break;

            // 017E:0A4C — call 9776; AL=7; DX=0; call 0A2D; jmp 7B9E.
            // Same shape as 0A49 but WITHOUT the 09DF fetch (verified in the
            // target: E8 27 8D follows the 0A49 jmp directly).
            case 0x0A4C:
                DriverCall9776();
                Ax = (ushort)((Ax & 0xFF00) | 7);
                Dx = 0;
                AddScoreAndScroll0A2D();
                RefreshSceneContent7B9E();
                break;

            // 017E:0A59 (W4) — call 9439; byte[5FFC]=6; call 9B88; clc; ret.
            case 0x0A59:
                DriverCall9439();
                Ds.B(0x5FFC, 6);          // mov byte [5FFC],6
                StringDrawDispatcher9B88(); // call 9B88 — ported (SetManagerTails.cs)
                Carry = false;             // clc; ret
                break;

            // 017E:0A66 — AX=0x2E; call 94A7; SI=0x14F0; call 9580; AX=1;
            // DX=0x54; BX=0xB; call 9594; call 9776; AL=6; DX=0; call 0A2D;
            // jmp 7B9E.
            case 0x0A66:
                FetchSetElement(0x2E); // 0A66: mov ax,0x2E; call 94A7
                Si = 0x14F0;           // mov SI,0x14F0
                WalkWordListToDriver(); // call 9580
                Ax = 1;                // mov AX,1
                Dx = 0x54;             // mov DX,0x54
                Bx = 0x0B;             // mov BX,0xB
                DispatchWordListPair(); // call 9594
                DriverCall9776();
                Ax = (ushort)((Ax & 0xFF00) | 6); // mov AL,6
                Dx = 0;
                AddScoreAndScroll0A2D();
                RefreshSceneContent7B9E();
                break;

            // 017E:0A9F — call 0A8B; jmp 09C6 (the 09BA tail).
            case 0x0A9F:
                ResetViewFlag0A8B(); // call 0A8B
                Tail09C6();          // jmp 09C6
                break;

            // 017E:0AA5 — byte[0094]=5; word[0010]=0x120; DX=0x802;
            // BX=0xF80; fallthrough 0AB6.
            case 0x0AA5:
                Ds.B(0x0094, 5);   // 0AA5: mov byte [0094],5
                Ds.W(0x0010, 0x120); // mov word [0010],0x120
                Dx = 0x802;          // mov DX,0x802
                Bx = 0xF80;          // mov BX,0xF80
                CameraRefresh0AB6(); // jmp short 0AB6
                break;

            // 017E:0ABF — DX=0x804; BX=0xF80; jmp 0AB6.
            case 0x0ABF:
                Dx = 0x804;
                Bx = 0xF80;
                CameraRefresh0AB6();
                break;

            // 017E:0AC7 — call 0ABF; AL=5; DX=0; call 0A2D; jmp 7B9E.
            case 0x0AC7:
                DispatchSceneHandler(0x0ABF); // call 0ABF
                Ax = (ushort)((Ax & 0xFF00) | 5); // mov AL,5
                Dx = 0;
                AddScoreAndScroll0A2D();
                RefreshSceneContent7B9E();
                break;

            // 017E:0AD4 — word[2]=0x1915; word[4]=0x1FC; byte[6]=0xFF;
            // jmp 29F9 (true 3-byte E9 tail, verified).
            case 0x0AD4:
                Ds.W(0x0002, 0x1915); // 0AD4: mov word [2],0x1915
                Ds.W(0x0004, 0x1FC);  // mov word [4],0x1FC
                Ds.B(0x0006, 0xFF);   // mov byte [6],0xFF
                ProcessSceneChange29F9();
                break;

            // 017E:0AE8 — word[0010]=0; DX=0x2001; BX=0x180; jmp short 0AB6.
            // (Docs previously claimed an "external 0AF1 tail" — wrong: 0AE8's
            // tail is the mid-instruction 0xAF1 entry inside 0AE8's own bytes.)
            case 0x0AE8:
                Ds.W(0x0010, 0); // 0AE8: mov word [0010],0
                Dx = 0x2001;      // mov DX,0x2001
                Bx = 0x180;       // 0AF1: mov BX,0x180 (mid-instruction entry)
                CameraRefresh0AB6(); // 0AF4: jmp short 0AB6
                break;

            // 017E:0AF6 — AX=0x1F; word[0010]=AX; AH=0; byte[0094]=AH;
            // DX=0x2005; jmp short 0xAF1 (mid-instruction into 0AE8's tail:
            // mov BX,0x180; jmp short 0AB6).
            case 0x0AF6:
                Ax = 0x1F;            // 0AF6: mov AX,0x1F
                Ds.W(0x0010, Ax);     // mov word [0010],AX
                Ax = (ushort)(Ax & 0x00FF); // mov AH,0 — partial write
                Ds.B(0x0094, (byte)(Ax & 0xFF)); // mov byte [0094],AH
                Dx = 0x2005;          // mov DX,0x2005
                Bx = 0x180;           // 0xAF1: mov BX,0x180
                CameraRefresh0AB6();  // 0xAF4: jmp short 0AB6
                break;

            // 017E:0B07 — call 0AF6; 0B0A: mov AX,1 (LIVE — 0AF6's tail chain
            // returns here); 0B16: xor DX,DX; call 0A2D; call 2CFB; jmp 7B9E.
            // (Docs previously claimed the 0B0A/0B16 bytes were dead — wrong.)
            case 0x0B07:
                DispatchSceneHandler(0x0AF6); // call 0AF6
                Ax = 1;              // 0B0A: mov AX,1
                Dx = 0;              // 0B16: xor DX,DX
                AddScoreAndScroll0A2D(); // call 0A2D
                SceneChangeDispatch2CFB(); // call 2CFB — ported (SceneCascade.cs)
                RefreshSceneContent7B9E();
                break;

            // 017E:0B0F — sub word[5423],0x26; xor AX,AX; xor DX,DX;
            // call 0A2D; call 2CFB; jmp 7B9E. (A complete body — docs previously
            // claimed an "external 0B16 tail".)
            case 0x0B0F:
                Ds.W(0x5423, (ushort)(Ds.W(0x5423) - 0x26)); // sub word [5423],0x26
                Ax = 0;              // xor AX,AX
                Dx = 0;              // xor DX,DX
                AddScoreAndScroll0A2D(); // call 0A2D
                SceneChangeDispatch2CFB(); // call 2CFB — ported (SceneCascade.cs)
                RefreshSceneContent7B9E();
                break;

            // 017E:0B24 — BL=0x0B (partial; docs previously said 8); call 09D4;
            // AX=7; DX=0x13; BX=0x4A; call 9594; clc; ret.
            case 0x0B24:
                Bx = (ushort)((Bx & 0x00FF) | 0x0B); // mov BL,0x0B
                DispatchSceneHandler(0x09D4);         // call 09D4
                Ax = 7;                // mov AX,7
                Dx = 0x13;             // mov DX,0x13
                Bx = 0x4A;             // mov BX,0x4A
                DispatchWordListPair(); // call 9594
                Carry = false;          // clc; ret
                break;

            // 017E:0B37 (W4) — SI=0x09F1; BP=0x0010; call A590; clc; ret.
            case 0x0B37:
                Si = 0x09F1;
                Bp = 0x0010;
                SchedulerRegisterHook?.Invoke(Si, Bp); // call A590 — register 0x09F1 (period 0x10)
                Carry = false;
                break;

            // 017E:0B42 — AX=0x30; call 94A7; SI=0x152A; call 9580; call 9776;
            // AL=9; DX=0x52; call 0A2D; jmp 7B9E.
            case 0x0B42:
                FetchSetElement(0x30); // 0B42: mov ax,0x30; call 94A7
                Si = 0x152A;           // mov SI,0x152A
                WalkWordListToDriver(); // call 9580
                DriverCall9776();
                Ax = (ushort)((Ax & 0xFF00) | 9); // mov AL,9
                Dx = 0x52;
                AddScoreAndScroll0A2D();
                RefreshSceneContent7B9E();
                break;

            // 017E:0B5C — AX=0x30; call 94A7; SI=0x1440; AL=0xDE (partial);
            // ES=[5FF0]; call far SS:[442C]; SI=0x153E; call 9580; call 509A;
            // SI=0x154C; call 9691; call 9776; AL=0xA (partial); DX=0x3A;
            // call 0A2D; jmp 7B9E.
            case 0x0B5C:
                FetchSetElement(0x30); // 0B5C: mov ax,0x30; call 94A7
                Si = 0x1440;            // mov SI,0x1440
                Ax = (ushort)((Ax & 0xFF00) | 0xDE); // mov AL,0xDE
                EsSeg = Ds.W(0x5FF0);  // mov ES,[5FF0]
                FarCall(0x442C);        // call far SS:[442C] (1CFC:010F area)
                Si = 0x153E;            // mov SI,0x153E
                WalkWordListToDriver(); // call 9580
                ProjectionCopy509A();
                Si = 0x154C;            // mov SI,0x154C
                WordListIterate9691(); // call 9691 — ported (SetManagerTails.cs)
                DriverCall9776();
                Ax = (ushort)((Ax & 0xFF00) | 0x0A); // mov AL,0x0A
                Dx = 0x3A;
                AddScoreAndScroll0A2D();
                RefreshSceneContent7B9E();
                break;

            // 017E:0B8C (W4) — AX=0x30; call 94A7; call 9776; call 509A;
            // DX=0xFFA0; 4x { push DX; call 97A2; pop DX; BX=0xD; AX=5;
            // call 9665; AX=6; call 9665; push DX; call 9836; pop DX;
            // add DX,0x20; jle loop }; clc; ret. Bodies run DX=-96,-64,-32,0.
            case 0x0B8C:
                FetchSetElement(0x30);
                DriverCall9776();
                ProjectionCopy509A();
                Dx = 0xFFA0; // mov DX,0xFFA0 (-96 signed)
                while (true)
                {
                    ushort savedDx = Dx; // push DX
                    BoxTest97A2();       // call 97A2 (clobbers DX)
                    Dx = savedDx;        // pop DX
                    Bx = 0x0D;           // mov BX,0xD
                    Ax = 5;              // mov AX,5
                    Dispatch9665();
                    Ax = 6;              // mov AX,6
                    Dispatch9665();
                    ushort savedDx9836 = Dx; // 00DAF: push DX — the target preserves DX across 9836
                    DriverCall9836();         // 00DB0: call 0x9a36(file) = segment 9836
                    Dx = savedDx9836;         // 00DB3: pop DX
                    Dx = (ushort)(Dx + 0x20); // add DX,0x20
                    if ((short)Dx > 0)
                    {
                        break; // jle loop — exits when DX > 0 (signed)
                    }
                }
                Carry = false; // clc; ret
                break;

            // 017E:0BBB — word[2]=0x1914; word[4]=0x3FC; byte[6]=0xFF;
            // word[00CF]=0xD; call 29F9; call 9776; SI=0x3A84; AX=0x27;
            // call 94A7; jmp 9580.
            case 0x0BBB:
                Ds.W(0x0002, 0x1914); // 0BBB: mov word [2],0x1914
                Ds.W(0x0004, 0x3FC);  // mov word [4],0x3FC
                Ds.B(0x0006, 0xFF);   // mov byte [6],0xFF
                Ds.W(0x00CF, 0x000D); // mov word [00CF],0xD
                ProcessSceneChange29F9();
                DriverCall9776();
                Si = 0x3A84;           // mov SI,0x3A84
                FetchSetElement(0x27); // mov AX,0x27; call 94A7
                WalkWordListToDriver(); // jmp 9580
                break;

            // 017E:0BE4 — word[0010]=0; DX=1; BX=0xD80; call 0AB6;
            // byte[537B]=0; CX=1; jmp 2C53.
            case 0x0BE4:
                Ds.W(0x0010, 0); // 0BE4: mov word [0010],0
                Dx = 1;          // mov DX,1
                Bx = 0xD80;      // mov BX,0xD80
                CameraRefresh0AB6(); // call 0AB6
                Ds.B(0x537B, 0); // mov byte [537B],0
                Cx = 1;          // mov CX,1
                Block2C53();
                break;

            // 017E:0C21 (W4) — call 3F8B; byte[11D0]=0xE2; SI=word[10BE];
            // DX=[SI+2]; BX=[SI+4]; call 4B66; word[2]=DX; word[4]=BX;
            // call 0BFE; call 9836; BP=0x10; SI=0x0C4F; call A590; clc; ret.
            case 0x0C21:
                ScenePumpDispatch3F8B(); // call 3F8B — ported (SceneCascade.cs)
                Ds.B(0x11D0, 0xE2);       // mov byte [11D0],0xE2
                Si = Ds.W(0x10BE);         // mov SI,[10BE]
                Dx = Ds.W((Si + 2) & 0xFFFF); // mov DX,[SI+2]
                Bx = Ds.W((Si + 4) & 0xFFFF); // mov BX,[SI+4]
                Accum4B66();                // call 4B66 — accumulates into DX/BX
                Ds.W(0x0002, Dx);          // mov word [2],DX
                Ds.W(0x0004, Bx);          // mov word [4],BX
                SceneChangeState3_0BFE(); // call 0BFE
                DriverCall9836(); // 00E41: call 0x9a36(file) = segment 9836
                Bp = 0x10;                 // mov BP,0x10
                Si = 0x0C4F;               // mov SI,0x0C4F
                SchedulerRegisterHook?.Invoke(Si, Bp); // call A590 — register 0x0C4F (period 0x10)
                Carry = false;              // clc; ret
                break;

            // 017E:0CF2 — word[3E0E]=0x9B47; mov byte CS:[94A5],0x2B (genuine
            // self-modifying code — the model has no runtime code page, so this
            // is a documented no-op); call 94A4; call 93E7; SI=0x1580;
            // ES=[5FF0]; AX=2; call 96D4; SI=0x1588; AX=3; call 96D4;
            // SI=0x1590; call 9580; call 5092; DI=0x547F; AX=0; push DS;
            // pop ES; CX=8; rep stosb; SI=0x0D5A; BP=3; call A590; jmp 9776.
            case 0x0CF2:
                Ds.W(0x3E0E, 0x9B47); // 0CF2: mov word [3E0E],0x9B47
                // 0CF6: 2E C6 06 A5 94 2B — mov byte CS:[94A5],0x2B.
                // Self-modifying code in the target; no-op in the model.
                // The SMC above patches the immediate at 94A5 to 0x2B; the
                // target's 94A4 loads that immediate into AX. Model directly.
                _fetchSetElementForcedId = 0x2B;
                FetchSetElement(_fetchSetElementForcedId); // call 94A4
                SceneDsJuggle();       // call 93E7: mov [5FF0],[5FEC]
                Si = 0x1580;           // mov SI,0x1580
                EsSeg = Ds.W(0x5FF0); // mov ES,[5FF0]
                Ax = 2;                // mov AX,2
                BoxBlitDriver96D4(); // call 96D4 — ported (SetManagerTails.cs)
                Si = 0x1588;           // mov SI,0x1588
                Ax = 3;                // mov AX,3
                BoxBlitDriver96D4(); // call 96D4 — ported (SetManagerTails.cs)
                Si = 0x1590;           // mov SI,0x1590
                WalkWordListToDriver(); // call 9580
                ProjectionCopy5092(); // call 5092 — ported (SceneCursor.cs)
                Di = 0x547F;           // mov DI,0x547F
                Ax = 0;                // xor AX,AX (AL=0 for stosb)
                // push DS; pop ES — ES=DS here, so the stosb below writes the
                // Ds window; the model's EsSeg handle is untouched.
                for (int i = 0; i < 8; i++)
                {
                    Ds.B(0x547F + i, 0); // rep stosb: CX=8, AL=0
                }
                Si = 0x0D5A;           // mov SI,0x0D5A
                Bp = 3;                // mov BP,3
                SchedulerRegisterHook?.Invoke(Si, Bp); // call A590 — register 0x0D5A (period 3)
                DriverCall9776();
                break;

            // 017E:121C — ret (no-op). Appears as both a W1 (pass 31) and
            // the dominant W4 word; a bare ret touches no state and passes CF
            // through (the W4 site's `clc` guarantees CF=0 on that path).
            case 0x121C:
                break;

            // 017E:13C4 — call 7C9B; call 29F9; ES=[5FF4]; push DS; DS=[5FF0];
            // DX=0; BX=0x32; BP=3; call far SS:[4498]; pop DS; call 97A2;
            // SI=0x3A8C; AX=0x27; call 94A7; call 9580; call 9439; jmp 9836.
            case 0x13C4:
                Teardown7C9B(); // call 7C9B — ported (SceneCursor.cs)
                ProcessSceneChange29F9();
                EsSeg = Ds.W(0x5FF4); // mov ES,[5FF4]
                // push DS; mov DS,[5FF0] ... pop DS — the model's DS page never
                // leaves, so the juggle is a no-op.
                Dx = 0;              // xor DX,DX
                Bx = 0x32;           // mov BX,0x32
                Bp = 3;              // mov BP,3
                FarCall(0x4498);     // call far SS:[4498]
                BoxTest97A2();       // call 97A2 (sets SI=0x1440 itself)
                Si = 0x3A8C;         // mov SI,0x3A8C
                FetchSetElement(0x27); // mov AX,0x27; call 94A7
                WalkWordListToDriver(); // call 9580
                DriverCall9439();
                DriverCall9836(); // 7BD0: jmp 0x9836 — tail of RefreshSceneContent7B9E
                break;

            // 017E:405A (W4) — AX=0x37; call 94A7; loop: BP=0x4075; AX=0x21;
            // call AFA0; inc byte[54A7]; cmp byte[54A7],0x2C; jb loop; ret.
            // 44 iterations (byte 54A7 counts 1..0x2C).
            case 0x405A:
                FetchSetElement(0x37); // 405A: mov ax,0x37; call 94A7
                while (true)
                {
                    Bp = 0x4075;      // 4060: mov BP,0x4075
                    Ax = 0x21;        // mov AX,0x21
                    TickWaitAFA0(); // call AFA0 — ported (SetManagerTails.cs)
                    Ds.B(0x54A7, (byte)(Ds.B(0x54A7) + 1)); // inc byte [54A7]
                    if (Ds.B(0x54A7) >= 0x2C)
                    {
                        break; // cmp/jb loop — exits with CF=0
                    }
                }
                Carry = false; // ret with CF=0
                break;

            // 017E:7D37 — cursor score renderer, registered as the scheduler
            // countdown routine (id 0x7D37, period 0x10) by CursorRefresh7CB9;
            // fires through DispatchSceneHandler every 16 ticks.
            case 0x7D37:
                SceneRender7D37();
                break;

            // 017E:940F — ScratchClear veneer: ES=[5FF0]; call far SS:[4424]
            // (1CFC:1630). Reached as a W1 word in passes 4/37/39.
            case 0x940F:
                ScratchClear();
                break;

            // 017E:97A2 — SI=0x1440; jmp 97AA (box test). Reached as a W1
            // word in passes 7/10.
            case 0x97A2:
                BoxTest97A2();
                break;

            default:
                Seam("W1", w1);
                break;
        }
    }

    // ---- W1 helper bodies ----

    /// <summary>017E:0858 tail — AX=0x2D; call 94A7; jmp 9580 (SI from caller).</summary>
    private void Tail0858()
    {
        SceneSystem.HotSpot = "Tail0858";
        FetchSetElement(0x2D); // 0858: mov ax,0x2D; call 94A7
        WalkWordListToDriver(); // jmp near 9580
    }

    /// <summary>017E:08AC — waitFor_key: AX=0xC; call AAD6; jb ret;
    /// cmp byte [51E1],0; jg loop; jmp 400E.</summary>
    private void WaitForKeystore()
    {
        SceneSystem.HotSpot = "WaitForKeystore";
        // AAD6 (key probe) is unported: default CF=0 (no key) -> the [51E1]
        // countdown gate paces the loop. Bounded to avoid a hard hang while
        // the countdown wiring (scheduler callback 0896) is not yet live.
        for (int spins = 0; ; spins++)
        {
            Ax = 0xC;                       // 08AC: mov ax,0xC
            Carry = Timing.WaitForInputActivity(Ax); // call AAD6 — CF = Esc-seen
            if (Carry)
            {
                return; // 08B2: jb -> ret (key available)
            }
            if (Ds.B(0x51E1) > 0) // 08B4: cmp byte [51E1],0; jg loop
            {
                if (spins > 64)
                {
                    break; // documented deviation: countdown pacing not wired
                }
                continue;
            }
            break;
        }
        RegisterSceneHandlers400E(); // 08BB: jmp near 400E — ported (SceneCascade.cs, tail)
    }

    /// <summary>017E:08D3 — projectionHelper: CX 0..0x20 loop calling
    /// AFA0; AAD6 probe; [5FFC]=0x10; 9BDC x7 with BP=1..7; [5FFC]=1;
    /// 9BDC; clc; ret.</summary>
    private void ProjectionHelper08D3()
    {
        SceneSystem.HotSpot = "ProjectionHelper08D3";
        Cx = 0;                              // 08D3: xor cx,cx
        while (true)
        {
            // 08D5: push cx; 08D6: mov bp,0x915; 08D9: mov ax,0x10;
            // 08DC: call AFA0; 08DF: pop cx; 08E0: jb 0B12 (ret)
            Bp = 0x915;
            Ax = 0x10;
            TickWaitAFA0(); // call B1A0(file) = segment AFA0 — ported (SetManagerTails.cs)
            if (Carry)
            {
                return; // 08E0: jb -> ret
            }
            Cx++;                     // 08E2: inc cx
            if ((Cx & 0xFF) >= 0x21) // 08E3: cmp cl,0x21; jb 08D5
            {
                break;
            }
        }
        Ax = 0x10;                   // 08E8: mov ax,0x10
        Carry = Timing.WaitForInputActivity(Ax); // call AAD6; 08EE: jb -> ret
        if (Carry)
        {
            return;
        }
        Ds.B(0x5FFC, 0x10);          // 08F0: mov byte [5FFC],0x10
        Bp = 1;                      // 08F5: mov bp,1
        Dx = 0xA0;                   // 08F8: mov dx,0xA0
        Bx = 0x4F;                   // 08FB: mov bx,0x4F
        while (true)
        {
            CharCellRenderer9BDC(); // call 9DDC(file) = segment 9BDC — ported (SetManagerTails.cs)
            Bp++;                     // 0903: inc bp
            if (Bp < 7)            // 0904: cmp bp,7; jb 08FE
            {
                continue;
            }
            break;
        }
        Ds.B(0x5FFC, 1);             // 0909: mov byte [5FFC],1
        CharCellRenderer9BDC(); // call 9DDC — ported (SetManagerTails.cs)
        Carry = false;             // 0911: clc
    }

    /// <summary>017E:0913 — projectionEntry: xor cx,cx; fallthrough 0915.</summary>
    private void ProjectionEntry()
    {
        SceneSystem.HotSpot = "ProjectionEntry";
        Cx = 0;                     // 0913: xor cx,cx
        ProjectionMath0915();
    }

    /// <summary>017E:0915 — projection layout, three half-draws, then 017E:9836.</summary>
    private void ProjectionMath0915()
    {
        SceneSystem.HotSpot = "ProjectionMath0915";
        CountFamily("0915");
        FetchSetElement(0x2C); // 017E:0915 mov AX,0x2C; call 017E:94A7
        ProjectionCopy509A(); // 017E:091B call 017E:509A
        SceneDsJuggle();      // 017E:091E call 017E:93E7

        // Locals model the target's push/pop slots; this runtime has no SP register.
        ushort savedCx = Cx;              // 017E:0921 push CX
        DriverCall9796();                 // 017E:0922 call 017E:9796
        Ax = savedCx;                     // 017E:0925 pop AX
        ushort savedAx = Ax;              // 017E:0926 push AX
        byte al = (byte)Ax;
        Ax = (ushort)(al * al);           // 017E:0927 mul AL
        Ax = (ushort)(Ax >> 1);           // 017E:0929 shr AX,1
        Dx = (ushort)(0 - Ax);            // 017E:092B mov DX,AX; 017E:092D neg DX
        ushort savedDx = Dx;              // 017E:092F push DX
        Bx = 0;                           // 017E:0930 xor BX,BX
        Ax = 0;                           // 017E:0932 xor AX,AX
        Dispatch9665();                   // 017E:0934 call 017E:9665
        Ax = 1;                           // 017E:0937 mov AX,1
        Dx = (ushort)(Dx + 0x0130);       // 017E:093A add DX,0x130
        Dispatch9665();                   // 017E:093E call 017E:9665
        Ax = 2;                           // 017E:0941 mov AX,2
        Dx = (ushort)(Dx + 0x0130);       // 017E:0944 add DX,0x130
        Dispatch966D();                   // 017E:0948 call 017E:966D

        Dx = savedDx;                     // 017E:094B pop DX
        ushort firstDxStackWord = Dx;     // 017E:094C push DX
        Dx = (ushort)(Dx << 1);           // 017E:094D shl DX,1
        ushort secondDxStackWord = Dx;    // 017E:094F push DX
        Dx = (ushort)(Dx << 1);           // 017E:0950 shl DX,1
        Dx = (ushort)(Dx + 0x0045);       // 017E:0952 add DX,0x45
        Ax = 0x0024;                      // 017E:0955 mov AX,0x24
        Bx = 0x004E;                      // 017E:0958 mov BX,0x4E
        Dispatch96A5();                   // 017E:095B call 017E:96A5

        Dx = secondDxStackWord;           // 017E:095E pop DX
        Cx = firstDxStackWord;            // 017E:095F pop CX
        Ax = savedAx;                     // 017E:0960 pop AX
        ushort branchAx = Ax;             // 017E:0961 push AX
        ushort branchCx = Cx;             // 017E:0963 push CX
        Dx = (ushort)(Dx + 0x03E2);       // 017E:0963 add DX,0x3E2
        if (Ax <= 0x0014)                 // 017E:0967 cmp AX,0x14; ja 017E:096A -> 017E:0976
        {
            Dx = Ax;                      // 017E:096C mov DX,AX
            Dx = (ushort)(Dx << 1);       // 017E:096E shl DX,1
            Dx = (ushort)(Dx << 1);       // 017E:0970 shl DX,1
            Dx = (ushort)(Dx + 0x00F2);   // 017E:0972 add DX,0xF2
        }
        Ax = (ushort)(Ax >> 1);           // 017E:0976 shr AX,1
        Ax = (ushort)(Ax >> 1);           // 017E:0978 shr AX,1
        Ax = (ushort)(Ax + 0x0025);       // 017E:097A add AX,0x25
        Bx = 0x0067;                      // 017E:097D mov BX,0x67
        Dispatch96A5();                   // 017E:0980 call 017E:96A5

        Dx = branchCx;                    // 017E:0983 pop DX
        Ax = branchAx;                    // 017E:0984 pop AX
        Dx = (ushort)(0 - Dx);            // 017E:0985 neg DX
        for (int i = 0; i < 4; i++)       // 017E:0987..098D shr DX,1 x4
        {
            Dx = (ushort)(Dx >> 1);
        }
        Dx = (ushort)(Dx + 0x0080);       // 017E:098F add DX,0x80
        Ax = (ushort)((Ax & 0xFF00) | (byte)(Ax + 3)); // 017E:0993 add AL,3
        Bx = 0x004F;                      // 017E:0995 mov BX,0x4F
        Dispatch96A5();                   // 017E:0998 call 017E:96A5
        DriverCall9836();                 // 017E:099B jmp 017E:9836
    }

    /// <summary>017E:099E — [DS:0CF]=2; call 2AA3; AX=0x2D; call 94A7;
    /// xor ax,ax; xor dx,dx; BX=0x38; call 9594; jmp 97CD.</summary>
    private void SceneHelper099E()
    {
        SceneSystem.HotSpot = "SceneHelper099E";
        Ds.W(0x00CF, 2);           // 099E: mov word [0CF],2
        Block2AA3();
        FetchSetElement(0x2D); // mov ax,0x2D; call 94A7
        Ax = 0;                    // 09AD: xor ax,ax
        Dx = 0;                    // 09AF: xor dx,dx
        Bx = 0x38;              // 09B1: mov bx,0x38
        DispatchWordListPair();     // call 9594
        DriverCall97CD(); // jmp near 0x99cd(file) = segment 97CD — tail of SceneHelper099E
    }

    /// <summary>017E:09EB (tailJump2B97) — AX=0x2E; jmp 2B97 (tail).</summary>
    private void TailJump2B97()
    {
        SceneSystem.HotSpot = "TailJump2B97";
        Ax = 0x2E;                              // 09EB: mov ax,0x2E
        Block2B97(Ax);                            // 09EE: jmp near 2B97 — tail
    }

    /// <summary>017E:83C7 — PumpEvent4 (music bridge; already ported in
    /// MusicControl). Wired by the driver via this hook so the W1 084F path
    /// stays inside the scene system.</summary>
    public Action? PumpEvent4Hook { get; set; }

    /// <summary>
    /// 017E:A590 (scheduler wheel append) — wired by the driver as
    /// (callbackId=SI, period=BP) → Scheduler.Add. The target appends a wheel
    /// record {period, accumulator 0, callbackId} at DS:0x6033 (max 20).
    /// </summary>
    public Action<ushort, ushort>? SchedulerRegisterHook { get; set; }

    /// <summary>017E:A5CA tail — remove-by-id bridge: SI = routine offset →
    /// Scheduler.RemoveById. Wired by the driver next to SchedulerRegisterHook.</summary>
    public Action<ushort>? SchedulerRemoveHook { get; set; }

    private void PumpEvent4()
    {

        SceneSystem.HotSpot = "PumpEvent4";
        if (PumpEvent4Hook is not null)
        {
            PumpEvent4Hook();
        }
        else
        {
            Seam("83C7", 0x83C7);
        }
    }

    // ---- script-interpreter tranche: W4 dispatch + shared thunk bodies ----

    /// <summary>
    /// W4 dispatch entry point. The target reaches W4 thunks through
    /// 017E:07BC `clc; call near AX` — a direct near call with CF cleared
    /// (no 93F9 DS juggle, no 5FEE staging that the W1 path performs). The
    /// driver wraps this with the clc/jb semantics: see DemoRuntime.
    /// </summary>
    public void DispatchW4Handler(ushort w4) => DispatchSceneHandler(w4);

    /// <summary>017E:0A2D — AddScoreAndScroll: push DX; xor AH,AH;
    /// mov [53E2],AX; call 76FB; mov byte [53CA],0x1E; mov DI,0x33E9;
    /// pop AX (← the caller's DX); cmp word [DI],AX; jae ret; add [DI],AX;
    /// add [DI+4],AX; ret. Adds the caller's DX to Word33E9/Word33ED only
    /// when Word33E9 &lt; DX (unsigned); leaves AX = the caller's DX.</summary>
    private void AddScoreAndScroll0A2D()
    {
        SceneSystem.HotSpot = "AddScoreAndScroll0A2D";
        Ax &= 0x00FF;                            // 0A2D: xor ah,ah — AX = zero-extended AL at the call
        Ds.W(0x53E2, Ax);                          // mov [53e2],ax
        CursorScoreUpdate76FB();                      // call 76FB — ported (SceneCursor.cs)
        Ds.B(0x53CA, 0x1E);                    // mov byte [53CA],0x1E
        Ax = Dx;                               // pop AX — AX ← caller's DX
        if (Ds.W(0x33E9) < Dx)                  // cmp [DI],AX; jae ret
        {
            Ds.W(0x33E9, (ushort)(Ds.W(0x33E9) + Dx)); // add [DI],AX
            Ds.W(0x33ED, (ushort)(Ds.W(0x33ED) + Dx)); // add [DI+4],AX
        }
    }

    /// <summary>017E:0AB6 — camera-refresh tail shared by 0AA5/0ABF/0AE8/
    /// 0AF6/0BE4: call 04E3; call 29F9; jmp 9776.</summary>
    private void CameraRefresh0AB6()
    {
        SceneSystem.HotSpot = "CameraRefresh0AB6";
        SceneSetup04E3(); // call 04E3 — ported (SetManagerTails.cs)
        ProcessSceneChange29F9();
        DriverCall9776();
    }

    /// <summary>017E:0A8B — call 2AA3; AX=0x2D; call 94A7; AX=1; DX=0;
    /// BX=0x2B; jmp 9594 (tail). Reached via the 0A9F W1 word.</summary>
    private void ResetViewFlag0A8B()
    {
        SceneSystem.HotSpot = "ResetViewFlag0A8B";
        Block2AA3();
        FetchSetElement(0x2D);      // mov AX,0x2D; call 94A7
        Ax = 1;                    // mov AX,1
        Dx = 0;                    // xor DX,DX
        Bx = 0x2B;                 // mov BX,0x2B
        DispatchWordListPair();     // jmp 9594
    }

    /// <summary>017E:09C6 — AX=0x2F; call 94A7; SI=0x14D6; jmp 9580.
    /// The second half of the 09BA thunk; 0A9F jumps here too.</summary>
    private void Tail09C6()
    {
        SceneSystem.HotSpot = "Tail09C6";
        FetchSetElement(0x2F); // 09C6: mov ax,0x2F; call 94A7
        Si = 0x14D6;           // mov SI,0x14D6
        WalkWordListToDriver(); // jmp 9580
    }

    /// <summary>017E:0BFE — scene-change state 3: byte[11D2]=3; byte[6]=0xFF;
    /// byte[1FC1]=0x48; word[10BE]=0; byte[5310]=0; call 29F9; byte[11D2]=0;
    /// ret. Reached via the 0C21 W4 word.</summary>
    private void SceneChangeState3_0BFE()
    {
        SceneSystem.HotSpot = "SceneChangeState3_0BFE";
        Ds.B(0x11D2, 3);       // 0BFE: mov byte [11D2],3
        Ds.B(0x0006, 0xFF);    // mov byte [6],0xFF
        Ds.B(0x1FC1, 0x48);    // mov byte [1FC1],0x48
        Ds.W(0x10BE, 0);       // mov word [10BE],0
        Ds.B(0x5310, 0);       // mov byte [5310],0
        ProcessSceneChange29F9();
        Ds.B(0x11D2, 0);       // mov byte [11D2],0
    }

    /// <summary>017E:97A2 — SI=0x1440; jmp 97AA. Thin wrapper: presets the
    /// record pointer and enters the shared 97AA box-test body.</summary>
    private void BoxTest97A2()
    {
        SceneSystem.HotSpot = "BoxTest97A2";
        Si = 0x1440;                    // 97A2: mov SI,0x1440; jmp 97AA
        BoxTest97AA();
    }

    /// <summary>017E:97AA — shared box-test body: reads the 4-word record at
    /// the caller-set DS:SI (DX=[SI], BX=[SI+2], BP=[SI+4], AX=[SI+6]); when
    /// BP&gt;DX and AX&gt;BX (unsigned): ES=[5FEC]; push DS; DS=[5FF4];
    /// call far SS:[443C]; pop DS; ret. Reached from 97A2 (SI=0x1440), the
    /// 4075 walker (SI from the 54A9 cursor), and 7E10 (SI=0x5E53 extent
    /// record). The record is loader-built; with the stopgap zero fill BP=DX=0
    /// so the first test always fails and the body rets early — faithful to
    /// the repro's current state.</summary>
    private void BoxTest97AA()
    {
        SceneSystem.HotSpot = "BoxTest97AA";
        Dx = Ds.W(Si);                   // 97AA: mov DX,[SI]
        Bx = Ds.W((Si + 2) & 0xFFFF);   // mov BX,[SI+2]
        Bp = Ds.W((Si + 4) & 0xFFFF);   // mov BP,[SI+4]
        Ax = Ds.W((Si + 6) & 0xFFFF);   // mov AX,[SI+6]
        ushort bpOrig = Bp;
        Bp = (ushort)(bpOrig - Dx);      // sub BP,DX
        if (bpOrig <= Dx)
        {
            return; // jbe 97CC (ret) — BP <= DX unsigned
        }
        ushort axOrig = Ax;
        Ax = (ushort)(axOrig - Bx);      // sub AX,BX
        if (axOrig <= Bx)
        {
            return; // jbe 97CC (ret) — AX <= BX
        }
        EsSeg = Ds.W(0x5FEC); // mov ES,[5FEC]
        // push DS; mov DS,[5FF4]; call far SS:[443C]; pop DS — the model's DS
        // register now tracks the original's juggle (oracle: DS=[5FF4] at the
        // 1CFC:1817 rep movs), so the blitter reads the juggle-handle window.
        ushort savedDs = Heap.DsSegment;
        Heap.DsSegment = Ds.W(0x5FF4);
        FarCall(0x443C);
        Heap.DsSegment = savedDs; // pop DS
    }

    // ------------------------------------------------------------------
    // 017E:97CD/97D0, 9826, 9836/9849, A720, 0x146D — the record-copy and
    // frame-present family. The target reuses one record body through several
    // entry points (97A2/97A7/97AA, 97CD→97D0, 9836/9846→9849): each entry
    // presets SI to a 4-word parameter record in the DS window (DX=[SI],
    // BX=[SI+2], BP=[SI+4], AX=[SI+6]); the guards require BP>DX and AX>BX
    // (unsigned — the SUB sets the flags the JBE tests); then a far blitter
    // copy moves the rows. ES is never restored by these bodies (the target
    // only pops DS), so EsSeg keeps the staged value after the call.
    // ------------------------------------------------------------------

    /// <summary>017E:97CD..97CF — SI=0x1440, then falls into the 97D0 body.
    /// Reached from SceneHelper099E's tail jmp; the 97D0 entry itself is
    /// reached from RefreshSceneContent7B9E with SI=0x33DB.</summary>
    private void DriverCall97CD()
    {
        SceneSystem.HotSpot = "DriverCall97CD";
        Si = 0x1440; // 97CD: mov SI,0x1440
        RecordCopy97D0(); // 97CD: falls into the 97D0 body
    }

    /// <summary>017E:97D0..97F2 — record body with caller-set SI: DX=[SI],
    /// BX=[SI+2], BP=[SI+4], AX=[SI+6]; guards BP&gt;DX and AX&gt;BX (unsigned);
    /// then ES=[5FF4] (A-buffer destination), DS=[5FEC] (heap-window source),
    /// call far SS:[4434] → 1CFC:0124 → 1CFC:1817 strided copy; pop DS.
    /// Heap-window→A-buffer strided (the 97A2 family runs the opposite
    /// direction through [443C]).</summary>
    private void RecordCopy97D0()
    {
        SceneSystem.HotSpot = "RecordCopy97D0";
        Dx = Ds.W(Si); // 97D0: mov DX,[SI]
        Bx = Ds.W((Si + 2) & 0xFFFF); // 97D2: mov BX,[SI+2]
        Bp = Ds.W((Si + 4) & 0xFFFF); // 97D5: mov BP,[SI+4]
        Ax = Ds.W((Si + 6) & 0xFFFF); // 97D8: mov AX,[SI+6]
        ushort bpOrig = Bp;
        Bp = (ushort)(bpOrig - Dx); // 97DB: sub BP,DX
        if (bpOrig <= Dx)
        {
            return; // 97DD: jbe ret — BP <= DX unsigned
        }
        ushort axOrig = Ax;
        Ax = (ushort)(axOrig - Bx); // 97DF: sub AX,BX
        if (axOrig <= Bx)
        {
            return; // 97E1: jbe ret — AX <= BX
        }
        EsSeg = Ds.W(0x5FF4); // 97E3: mov ES,[5FF4] — A-buffer destination
        ushort savedDs = Heap.DsSegment;
        Heap.DsSegment = Ds.W(0x5FEC); // 97E8: mov DS,[5FEC] — heap-window source
        FarCall(0x4434); // 97EC: call far SS:[4434] → strided copy
        Heap.DsSegment = savedDs; // 97F1: pop DS
    }

    /// <summary>017E:9826..9835 — push DS; ES=[5FEE] (0xA000 framebuffer
    /// destination); DS=[5FEC] (0x30D4 heap-window source); call far SS:[4440]
    /// → 1CFC:0127 → 1CFC:1807 full-frame copy (`rep movs`, 64000 bytes,
    /// offset 0 both sides); pop DS. This is the per-frame heap→FB present
    /// (oracle-confirmed: the sampler sees ES=A000/DS=30D4 at 1CFC:1807).</summary>
    private void DriverCall9826()
    {
        SceneSystem.HotSpot = "DriverCall9826";
        EsSeg = Ds.W(0x5FEE); // 9827: mov ES,[5FEE] — FB destination
        ushort savedDs = Heap.DsSegment;
        Heap.DsSegment = Ds.W(0x5FEC); // 982B: mov DS,[5FEC] — heap-window source
        FarCall(0x4440); // 982F: call far SS:[4440] → full-frame copy
        Heap.DsSegment = savedDs; // 9834: pop DS
    }

    /// <summary>017E:9836..9845 — cluster head: if word[DS:6001] &lt; 0x98 then
    /// call 017E:A720 (rate limiter for far [SS:4414]); set SI=0x1440 at
    /// 017E:9841; fall into the 017E:9849 record body. (017E:9846 — SI=0x5E53 —
    /// is an alternate entry the repro flow never reaches; the near-jump sites
    /// to 017E:9849 that preset SI live in unported regions.)</summary>
    private void DriverCall9836()
    {
        SceneSystem.HotSpot = "DriverCall9836";
        // 017E:9836 mov AX,[6001]; cmp AX,0x98; jae 017E:9841
        if (Ds.W(0x6001) < 0x98)
        {
            HelperA720(); // 017E:983E call 017E:A720
        }
        Si = 0x1440; // 017E:9841 mov SI,0x1440
        RecordStridedCopy9849(); // 017E:9844 jmp 017E:9849
    }

    /// <summary>017E:9849..988E — record body with caller-set SI (same shape
    /// as 97D0): DX=[SI], BX=[SI+2], BP=[SI+4], AX=[SI+6]; gate: when
    /// byte[3977]==0 and AX&gt;=0x89, BP&gt;=0x7E, DX&lt;0xC2 the target pushes
    /// the record, runs helper 0x146D and pops it back (the record survives);
    /// then guards BP&gt;DX, AX&gt;BX; ES=[5FEE] (FB destination), DS=[5FEC]
    /// (heap-window source), call far SS:[4444] → 1CFC:0130 → 1CFC:1817
    /// strided copy; pop DS. Heap-window→FB strided.</summary>
    private void RecordStridedCopy9849()
    {
        SceneSystem.HotSpot = "RecordStridedCopy9849";
        Dx = Ds.W(Si); // 9849: mov DX,[SI]
        Bx = Ds.W((Si + 2) & 0xFFFF); // 984B: mov BX,[SI+2]
        Bp = Ds.W((Si + 4) & 0xFFFF); // 984E: mov BP,[SI+4]
        Ax = Ds.W((Si + 6) & 0xFFFF); // 9851: mov AX,[SI+6]
        if (Ds.B(0x3977) == 0 && Ax >= 0x89 && Bp >= 0x7E && Dx < 0xC2)
        {
            // 986C-9876: push AX; push BX; push DX; push BP; call 0x146D;
            // pop BP; pop DX; pop BX; pop AX — the record survives the helper.
            ushort savedAx = Ax, savedBx = Bx, savedDx = Dx, savedBp = Bp;
            Helper146D();
            Ax = savedAx;
            Bx = savedBx;
            Dx = savedDx;
            Bp = savedBp;
        }
        ushort bpOrig = Bp;
        Bp = (ushort)(bpOrig - Dx); // 9877: sub BP,DX
        if (bpOrig <= Dx)
        {
            return; // 9879: jbe ret — BP <= DX unsigned
        }
        ushort axOrig = Ax;
        Ax = (ushort)(axOrig - Bx); // 987B: sub AX,BX
        if (axOrig <= Bx)
        {
            return; // 987D: jbe ret — AX <= BX
        }
        EsSeg = Ds.W(0x5FEE); // 9880: mov ES,[5FEE] — FB destination
        ushort savedDs2 = Heap.DsSegment;
        Heap.DsSegment = Ds.W(0x5FEC); // 9884: mov DS,[5FEC] — heap-window source
        FarCall(0x4444); // 9888: call far SS:[4444] → strided copy
        Heap.DsSegment = savedDs2; // 988D: pop DS
    }

    /// <summary>Segment 0x146D (file 0x166D) — the "big box" helper the 9849
    /// gate calls: push word[3E0C]; call 0x94A0 (= FetchSetElement(0): xor
    /// AX,AX; jmp 0x94A7); DX=0x7E/BX=0x94/AX=0xF; call 0x9594 (word-list
    /// pair dispatch); AX=0x10+byte[CD]/DX=0x96/BX=0x89; call 0x9594; pop AX;
    /// jmp 0x94A7 (FetchSetElement with the saved [3E0C]).</summary>
    private void Helper146D()
    {
        SceneSystem.HotSpot = "Helper146D";
        ushort savedE0C = Ds.W(0x3E0C); // 166D: push word [3E0C]
        FetchSetElement(0); // 1671: call 0x94A0 = xor AX,AX; jmp 0x94A7
        Dx = 0x7E; // 1676: mov DX,0x7E
        Bx = 0x94; // 1679: mov BX,0x94
        Ax = 0x0F; // 167C: mov AX,0xF
        DispatchWordListPair(); // 167F: call 0x9594
        Ax = (ushort)((0x10 + Ds.B(0xCD)) & 0xFF); // 1683: mov AX,0x10; add AL,[CD]
        Dx = 0x96; // mov DX,0x96
        Bx = 0x89; // mov BX,0x89
        DispatchWordListPair(); // call 0x9594
        Ax = savedE0C; // pop AX
        FetchSetElement(Ax); // jmp 0x94A7 (tail)
    }

    /// <summary>017E:A720 — countdown rate limiter for far [SS:4414]:
    /// push AX; AL=byte[DS:600F]; dec byte[DS:600F]; the inc at 017E:A72A
    /// restores the byte only while the decrement result is non-negative, so
    /// the byte walks down and latches at 0x80 (once negative it never climbs
    /// back); OR AL,AL / JS skips the far call when the PRE-decrement byte was
    /// negative. Far [SS:4414] runs only while the old byte is 0x00..0x7F.</summary>
    private void HelperA720()
    {
        SceneSystem.HotSpot = "HelperA720";
        ushort savedAx = Ax; // 017E:A720 push AX
        byte old = Ds.B(0x600F); // 017E:A721 mov AL,[DS:600F]
        Ds.B(0x600F, (byte)(old - 1)); // 017E:A724 dec byte [DS:600F]
        // 017E:A728 JS +4 — the inc restores the byte only when the decrement
        // result is non-negative; a negative result leaves it decremented.
        if ((sbyte)(old - 1) >= 0)
        {
            Ds.B(0x600F, old); // 017E:A72A inc byte [DS:600F] — restore
        }
        // 017E:A72E OR AL,AL; 017E:A730 JS skips the far call when the old byte was
        // negative (>= 0x80).
        if ((sbyte)old >= 0)
        {
            FarCall(0x4414); // 017E:A732 call far [SS:4414]
        }
        Ax = savedAx; // 017E:A736 pop AX
    }
}