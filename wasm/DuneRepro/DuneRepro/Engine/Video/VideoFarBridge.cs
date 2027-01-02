// Bridge between the SceneSystem's 8086 register file and the native 1CFC
// video ports, keyed by the SS far-table slot (0x44xx) the scene code calls
// through.
//
// The target's far table lives at SS:0x4400 (43 x 4-byte far pointers; slot
// 0x4404+4n points at the 1CFC veneer 0x100+3n, oracle-decoded from the live
// instance). The model replaces the table with SceneSystem.RegisterFarHandler
// delegates; this bridge owns the VgaScreen/CsGlobals the native ports mutate
// and translates register-file state into their value arguments at call time.
//
// Slot map (oracle-decoded; veneer -> real function -> native port):
//   0x440C -> 1CFC:0106  CompareAndCopyRow          -> 1CFC:09A8 -> Blitter.CompareAndCopyRow
//                        (the ONLY Scratch content producer: engine Block2BAB pairs
//                        it with 0x449C; without it the DAC palette stays zero
//                        and every presented frame is black)
//   0x4418 -> 1CFC:010F  RleDispatch front end -> 1CFC:0DC9
//                        -> RleDecoder.Dispatch0D99 (12BC/0D21/0BC7/0C52)
//   0x4424 -> 1CFC:0118  ScratchClear              -> 1CFC:16DE -> Blitter.ScratchClear
//   0x442C -> 1CFC:011E  FillScratchBufferWithColor -> 1CFC:1662 -> BlockOps.FillPatternBuffer
//   0x4428 -> 1CFC:011B  FillPatternBuffer (AX=0)   -> 1CFC:1660 -> BlockOps.FillPatternBuffer
//                        (the native is `xor AX,AX` falling into 1662's body —
//                        same descriptor contract, fill word always 0)
//   0x4430/0x4438/0x4440 -> 1CFC:0121/0127/012D  CopyFullFrame (rep movs
//                        ES:[0]<-DS:[0], CX=0x7D00 words = one 64000-byte
//                        Mode-13h frame) -> 1CFC:1807
//   0x443C/0x4434/0x4444 -> 1CFC:012A/0124/0130  CopyStridedRowsCall
//                        -> 1CFC:1817 -> BlockOps.CopyStridedRows
//   0x449C -> 1CFC:0172  CopyRowToDisplayCall       -> 1CFC:0A06 -> Blitter.CopyRowToDisplay
//   0x4450 -> 1CFC:0139  ScaledLine run (16EE wrapper -> 1782/171C/174A)
//                        -> ScaledLine.SetupScaledRasterAndDraw (ES=[5FF0] heap)
//   0x4494 -> 1CFC:0165? -> 1CFC:39AE LFSR textured fill run
//                        -> LfsrFill.Run (ES=[5FF0] heap; DF=1 on LOOP4 passes)
//   0x4454 -> 1CFC:013C  EmptyStub (no-op)
//   0x4490 -> 1CFC:0169  DecodeRleLineThunk         -> 1CFC:0D21 -> RleDecoder.Rle0CF7
//                        (the model's "0CF7" labels in RleDecoder/CsGlobals are a
//                        stale numbering scheme; the live entry is 0D21 — first
//                        instruction mov CS:[0193],CH matches the port verbatim)
//   0x4498 -> 1CFC:016F  ScaleImage dispatcher -> 1CFC:39D9
//                        [SEAMED — jump-table @398C port unconfirmed; cold: x2/walk]
//   0x44A0 -> 1CFC:0175  ContrastBlend           -> 1CFC:0A6F
//   0x44A4 -> 1CFC:0178  BlitScratchRowToDisplay -> 1CFC:0A3C
//   0x44A8 -> 1CFC:017B  CopyScratchToDisplay wrapper -> 1CFC:0A2E
//                        [SEAMED — callers 0755/077B/9447; the 768-byte
//                        Scratch->Display copy runs via MainLoop hook instead]
//   0x4470 -> 1CFC:0151  SceneEffectDispatcher; effects 0x04 and 0x3A are ported.
//   0x44AC -> 1CFC:017E  -> 1CFC:209D (music-player veneer)
//                        [SEAMED — caller 4F15]
//   0x4410 -> 1CFC:0109  Scroll-window clamp       -> 1CFC:156F
//                        [PORTED — ScrollWindow.ScrollWindowClamp156F, decoded
//                        instruction-for-instruction from the live oracle
//                        (logs\captures\disasm_156F_e.txt). Called by
//                        ScrollFamily.GuardedDispatchA738 with DX=Ds.W(5FFF),
//                        BX=Ds.W(6001), SI = scroll descriptor (DS:[3C12]).
//                        The routine leaves ES=0xA000 on return; the handler
//                        mirrors that into EsSeg (GPRs are caller-restored).]
//   0x4414 -> 1CFC:010C  Strided FB row blit      -> 1CFC:1627
//                        [PORTED — ScrollWindow.StridedRowBlit1627: copies
//                        CS:[0181] dest, CS:[0183] bytes/row, CS:[0185]
//                        rows out of the A000:FA00 video tail with a 0x140
//                        row stride. GPR/segment-neutral at the boundary
//                        (the target pushes/pops everything). Called by
//                        HelperA720's rate limiter.]
//
// Register contracts (what the real function reads out of the register file;
// the native ports take value args, so the bridge snapshots them per call):
//   0x4424: none — clears the scratch/framebuffer region.
//   0x442C: AX=fill byte (AL), DS:SI=word list [y, x, height, width].
//   0x443C: BX=x, DX=y, AX=rows, BP=bytes/row.
//   0x4490: AX=pixels/row, CX=rows, SI=source, DI/BX/DX/BP per the 0D21
//           prologue (DI=dest offset, may be negative -> 95F9 jns path).
//   0x440C/0x449C: DX=source offset (DS:DX), BX=dest row offset, CX=count —
//           oracle-decoded from the live 09A8/0A06 prologues (mov SI,DX;
//           mov DI,05B4+BX / 02B4+BX). Both are GPR-neutral at the boundary.
//
// Source arrays: the real functions read their data through DS:SI (DS=SS=0xD48
// on the target). The model uses a MemSource over shared RealMem so each
// 16-bit offset resolves through the live DS segment. Nothing is written back
// to the register file — the ports model the real functions' clobbers as net no-ops
// (verified empirically: the walk gate stays green with the bridge attached).
//
// Deferred (video tranche, later commits):
//   * 0x4498 native port (ScaleImage dispatcher).
//   * The 64000-byte scratch->framebuffer present (the target's hot
//     `rep movsd` at 1CFC:1763, CopyFullScratchBuffer) needs a dedicated
//     scratch region separate from the engine globals — the model's Ds window
//     doubles as both, so the present lands with the memory-model
//     reconciliation tranche. MainLoop.CopyScratchToDisplayHook is wired to
//     the 768-byte CsGlobals Scratch->Display copy meanwhile.
using System;
using System.Collections.Generic;
using DuneRepro.Engine.Runtime;

namespace DuneRepro.Engine.Video;

public sealed class VideoFarBridge
{
    /// <summary>The native mode-13h screen the far handlers write through.</summary>
    public readonly VgaScreen Screen = new();

    /// <summary>The native 1CFC code-segment global slots.</summary>
    public readonly CsGlobals Globals = new();

    private readonly SceneSystem _scenes;
    private readonly MemSource _source;
    /// <summary>The RLE decoder's DS-relative source view: HeapManager's memory
    /// read through the live staged set-block segment ([5FD9]), i.e. the DS the
    /// target actually holds at the far 4418/4490 decoder entries (the 9594
    /// `lds si,[5FD7]` loads DS=[5FD9]; restored to SS=0xD48 only after the
    /// decoder returns). The compressed .SQZ streams live in the heap, so the
    /// decoder's `source[x &amp; 0xFFFF]` reads must resolve through THIS view —
    /// not the engine globals window <c>_source</c> (which is the correct
    /// convention only for the 442C FillPatternBuffer path, where DS is still
    /// 0xD48 at the call).</summary>
    private readonly MemSource _rleSource;
    /// <summary>The heap-family image (real-segment addressed). The 440C/449C
    /// blitters read their source through the CALLER's ES (1CFC:09A8 does
    /// `push ES; pop DS`), i.e. the set-block segment EsSeg — whose bytes live
    /// in HeapManager's memory, not the Ds globals window. EsLinear() indexes
    /// THIS array.</summary>
    private readonly byte[] _heapSource;
    /// <summary>The pixel-RLE decoder's ES:[DI] write window. The engine stages
    /// ES to the A/B frame-buffer windows (segments 0x30D4 / 0x2134 — oracle-
    /// verified: decoded rows land in HeapManager's Raw image at those segments)
    /// before calling the 1CFC decoder, and the presenter later stages ES=0xA000
    /// for the framebuffer plane. EsStore resolves each store against the live
    /// ES exactly like the 8086's segment:offset math.</summary>
    private readonly EsStore _esStore;
    // 1CFC:30D4 table indexed by CL; CL=9 branches to the midpoint handler.
    private static readonly ushort[] Effect4StepWords =
    {
        0xB0EB, 0x0111, 0x0107, 0x0104, 0x0102, 0x0203,
        0x0504, 0x0201, 0x0501, 0x0000, 0x0501, 0x0201,
        0x0504, 0x0203, 0x0102, 0x0104, 0x0107, 0x0111
    };

    /// <summary>
    /// Linear 20-bit address of an offset into the caller's ES segment — the
    /// source window for the 440C/449C blitters. The oracle proves these read
    /// through the CALLER's ES (1CFC:09A8 does `push ES; pop DS`), i.e. the
    /// heap set-block segment EsSeg set by the scan driver, NOT the DS globals
    /// window. _heapSource is the full 1 MiB RealMem image, so
    /// ((EsSeg &lt;&lt; 4) + off) &amp; 0xFFFFF addresses it exactly as the 8086
    /// segment:offset math would (rep movsb wraps per access).
    /// </summary>
    private int EsLinear(int off) => (((_scenes.EsSeg << 4) + off) & 0xFFFFF);

    /// <summary>Total wired-handler invocations (walk-gate telemetry).</summary>
    public long HandlerCalls;

    /// <summary>OnRleDispatch0D99 degenerate-CX guard swallows.</summary>
    public long RleDispatchGuardSwallows;

    public VideoFarBridge(SceneSystem scenes)
    {
        _scenes = scenes;
        _source = new MemSource(scenes.Heap.Mem.Raw, () => scenes.Ds.BaseSegment);
        _heapSource = scenes.Heap.Mem.Raw; // real-segment-addressed heap image for EsLinear()
        _esStore = new EsStore(scenes.Heap.Mem.Raw, Screen, () => scenes.EsSeg);
        _rleSource = new MemSource(scenes.Heap.Mem.Raw, () => scenes.Ds.W(0x5FD9));
        // Share the 1CFC globals (notably DirectionFlag) with the 017E
        // RunScript subsystem so its LOOP4 std/cld bracket drives the LFSR.
        scenes.VideoGlobals = Globals;
        scenes.RegisterFarHandler(0x440C, OnCompareAndCopyRow);
        scenes.RegisterFarHandler(0x449C, OnCopyRowToDisplay);
        scenes.RegisterFarHandler(0x4418, OnRleDispatch0D99);
        scenes.RegisterFarHandler(0x441C, OnRle11DE);
        scenes.RegisterFarHandler(0x4424, OnScratchClear);
        scenes.RegisterFarHandler(0x4450, OnFillRun4450);
        scenes.RegisterFarHandler(0x4454, OnEmptyStub);
        scenes.RegisterFarHandler(0x4494, OnFillLfsr4494);
        scenes.RegisterFarHandler(0x442C, OnFillPatternBuffer);
        scenes.RegisterFarHandler(0x4428, OnFillPatternBufferZero);
        scenes.RegisterFarHandler(0x4430, OnCopyFullFrame);
        scenes.RegisterFarHandler(0x4438, OnCopyFullFrame);
        scenes.RegisterFarHandler(0x4440, OnCopyFullFrame);
        scenes.RegisterFarHandler(0x4470, OnSceneEffectDispatcher);
        scenes.RegisterFarHandler(0x443C, OnCopyStridedRows);
        scenes.RegisterFarHandler(0x4434, OnCopyStridedRows);
        scenes.RegisterFarHandler(0x4444, OnCopyStridedRows);
        scenes.RegisterFarHandler(0x4490, OnRle0CF7);
        scenes.RegisterFarHandler(0x4484, OnScanRunsAndOutputDac);
        scenes.RegisterFarHandler(0x44A0, OnContrastBlend);
        scenes.RegisterFarHandler(0x44A4, OnBlitScratchRowToDisplay);
        scenes.RegisterFarHandler(0x4410, OnScrollWindowClamp156F);
        scenes.RegisterFarHandler(0x4414, OnStridedRowBlit1627);

        // 017E:B1FB `call far dword ptr DS:[0x4474]` → 1CFC:0154 veneer
        // (`jmp near 0932`) → 1CFC:0932 InitVideoMode13h. The target runs this
        // exactly ONCE per boot (oracle exec-BP recon: a single 1CFC:0932 hit at
        // Cycles≈113010, none on later loop wraps), with AX = (AH<<8) |
        // (options word DS:0x3EBF & 4) — the caller loads AL from the options
        // word and masks bit 2 at 017E:B1F3/B1F6 before the far call. The live
        // options word is 0x0100 (oracle read DS:0x3EBF), so the caller's mode
        // byte is 0. The call primes the CS globals the target holds for the rest
        // of the run — Word0194=0x3DA (VGA input status port), Byte0196=0xFF
        // (vsync-poll enable, flipped by the `not` at 1CFC:0970), Byte0197=0x08
        // (sampled vsync bit), Byte01B2=0 (DAC write mode) — clears the FB through
        // the Mode 13h BIOS call, and runs the initial ScanRunsAndOutputDac pass.
        // Without it the 1CFC:20F7 pacing gate takes path B (Byte0196==0) instead
        // of the target's path A, and the status-port slots stay zero.
        VideoMode.InitVideoMode13h(Screen, Globals, _scenes.Ds.W(0x3EBF) & 4);
    }

    // 0x4418 -> 1CFC:010F -> 1CFC:0D99 — RLE dispatcher: DI's sign selects
    // the backwards (0C47/0BBC family) or forwards (12BC/0D21 family) row
    // advance; sets the decode globals ([12BD], [0CF3], [0BBD], [0BC4],
    // [0C48], [0C4F]) and tail-jumps into the matching row loop.
    //
    // Degenerate-data guard: the row loops are 8086 `loop`-driven (CX=0 would
    // spin 65536 rows x 65536 inner dec-BP iterations ~ 2^32). The real target
    // never sees CX=0 (live set-block headers); the model's stopgap-empty EsPage
    // does, so CX=0 calls are skipped here (same philosophy as the div-by-zero
    // guard in SceneSystem.LocalPath95D2). Lands for real with the loader tranche.
    /// <summary>DIAG (corruption hunt): first N dispatches' source provenance.</summary>
    public static readonly List<string> RleSrcDiag = new();
    private static int _diagN;
    // Per-dispatch source-class counters (every dispatch, unbounded): which memory
    // convention the RLE source window actually reads. zero = all-8-zero bytes
    // (stopgap-empty page), asset = head matches a decoded/raw asset, other = real
    // data that matches no asset head.
    public static long WinZero, WinAsset, WinOther, HeapZero, HeapAsset, HeapOther;

    private void OnRleDispatch0D99()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnRleDispatch0D99";
        HandlerCalls++;
        if (_scenes.Cx == 0)
        {
            RleDispatchGuardSwallows++;
            return; // degenerate row count from the empty stopgap scene page
        }
        DiagRleSource(_scenes.Si);
        DuneRepro.Engine.Runtime.EsStore.Who = "D99";
        RleDecoder.Dispatch0D99(_esStore, Globals, _rleSource, _scenes.Si, _scenes.Di,
            _scenes.Bx, _scenes.Cx, _scenes.Dx);
        DuneRepro.Engine.Runtime.EsStore.Who = "?";
    }

    // 0x441C → 1CFC:11DE (far veneer 0112): DI-sign-split slot setter + clip
    // wrapper. Live 11DE branches on DI sign (jns → 11E5 raw-store path; negative
    // → 1101 masked &0x1FFF path); ClipWrap118B delegates internally, so one
    // registration covers both. Frame words SS:[BP+0/2/4/6] (BP=0x5E53, set by the
    // Dispatch966D chain) were observed ALL ZERO in 10 oracle samples across two
    // scene states, so the clip checks always bail right after the two slot stores
    // (Wr0193 + Word12BD, whose live address is [1312] — every 1CFC reference to
    // it is patched in lockstep, so the single CsGlobals field is faithful). Frame
    // words are passed as literal zeros; if the oracle ever shows nonzero frame
    // words here the model needs a real stack window. No CX=0 guard: with zero
    // frames ClipWrap118B bails identically to the target for any CX (including 0),
    // and a guard would skip the two slot stores the target always performs.
    private void OnRle11DE()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnRle11DE";
        HandlerCalls++;
        DuneRepro.Engine.Runtime.EsStore.Who = "11DE";
        RleDecoder.ClipWrap118B(_esStore, Globals, _rleSource, _scenes.Si, _scenes.Di,
            _scenes.Bx, _scenes.Cx, _scenes.Dx, 0, 0, 0, 0);
        DuneRepro.Engine.Runtime.EsStore.Who = "?";
    }

    // Where does the RLE source window actually point? Classify the 8 bytes at
    // SI under each candidate memory convention so the corruption hunt can tell
    // "init image / string table" (Ds window) from "compressed .SQZ" (heap
    // RealMem at the model's DS segment).
    private void DiagRleSource(int si)
    {
        if (_diagN >= 64) return;
        _diagN++;
        int s = si & 0xFFFF;
        byte[] n8 = new byte[8];
        // ACTUAL decoder convention: MemSource reads through the staged block
        // segment [5FD9] (the lds SI,[5FD7] DS-swap), i.e. Raw[[5FD9]<<4 + s].
        for (int i = 0; i < 8; i++) n8[i] = _rleSource[(s + i) & 0xFFFF];
        string win = Classify(n8, $"win ds={_scenes.Ds.W(0x5FD9):X4}");
        int hbase = (_scenes.Heap.DsSegment << 4) & 0xFFFFF;
        byte[] h8 = new byte[8];
        for (int i = 0; i < 8; i++) h8[i] = _heapSource[(hbase + s + i) & 0xFFFFF];
        string heap = Classify(h8, $"heap ds={_scenes.Heap.DsSegment:X4}");
        CountClass(n8, true);
        CountClass(h8, false);
        RleSrcDiag.Add($"si={s:X4} di={_scenes.Di:X4} cx={_scenes.Cx:X4} {win} | {heap}");
    }

    private static string Classify(byte[] n8, string where)
    {
        int pr = 0;
        foreach (byte b in n8) if (b >= 32 && b < 127) pr++;
        string asset = AssetHeadIndex(n8);
        return $"{where} pr={pr}/8 asset={asset}";
    }

    private static void CountClass(byte[] n8, bool isWin)
    {
        bool allZero = true;
        foreach (byte b in n8) if (b != 0) { allZero = false; break; }
        if (allZero)
        {
            if (isWin) WinZero++; else HeapZero++;
            return;
        }
        if (AssetHeadIndex(n8) != "-")
        {
            if (isWin) WinAsset++; else HeapAsset++;
        }
        else
        {
            if (isWin) WinOther++; else HeapOther++;
        }
    }

    private static Dictionary<string, string>? _headMap;
    private static string AssetHeadIndex(byte[] n8)
    {
        if (_headMap == null)
        {
            _headMap = new Dictionary<string, string>();
            foreach (var kv in DuneRepro.Engine.Resources.AssetStore.Raw)
                if (kv.Value.Length >= 8)
                    _headMap[Convert.ToHexString(kv.Value, 0, 8)] = "raw:" + kv.Key;
            foreach (var kv in DuneRepro.Engine.Resources.AssetStore.Decoded)
                if (kv.Value.Length >= 8 && !_headMap.ContainsKey(Convert.ToHexString(kv.Value, 0, 8)))
                    _headMap[Convert.ToHexString(kv.Value, 0, 8)] = "dec:" + kv.Key;
        }
        _headMap.TryGetValue(Convert.ToHexString(n8), out var hit);
        return hit ?? "-";
    }

    // 0x4484 → 1CFC:0160 → 1CFC:0AA4 — scan the dirty map's runs and output
    // them to the DAC. The 9439 gate opens when the scene-DS juggle words
    // differ ([5FEC]!=[5FEE]); the driver family (944D/9439) reaches this
    // through the far table slot 0x4404+4k → 1CFC:(0x0100+3k), k=32.
    private void OnScanRunsAndOutputDac()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnScanRunsAndOutputDac";
        HandlerCalls++;
        Blitter.ScanRunsAndOutputDac(Screen, Globals);
    }

    // 0x440C → 1CFC:0106 → 1CFC:09A8 — CompareAndCopyRow: compares CX
    // source bytes at ES:DX (the CALLER's segment — 09A8 does push ES/pop DS,
    // i.e. the heap set-block window at EsSeg) against the scratch row
    // Scratch[BX..]; on any mismatch sets the dirty flag, copies the row
    // source→Scratch and marks the converted dirty-map range. This is the only
    // producer of scratch content — the DAC palette (and thus every presented
    // frame) stays black until this slot is wired.
    private void OnCompareAndCopyRow()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnCompareAndCopyRow";
        HandlerCalls++;
        Blitter.CompareAndCopyRow(_heapSource, EsLinear(_scenes.Dx), Globals, _scenes.Bx, _scenes.Cx);
    }

    // 0x449C → 1CFC:0172 → 1CFC:0A06 — CopyRowToDisplay: copies CX bytes
    // from the ES:DX caller-window source into the display row Display[BX..]
    // (dest base 1CFC:02B4). Same DX/BX/CX contract as 09A8; feeds
    // ContrastBlend's display-side operand.
    private void OnCopyRowToDisplay()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnCopyRowToDisplay";
        HandlerCalls++;
        Blitter.CopyRowToDisplay(_heapSource, EsLinear(_scenes.Dx), Globals, _scenes.Bx, _scenes.Cx);
    }

    // 0x44A0 → 1CFC:0175 → 1CFC:0A6F — ContrastBlend: fades the display row
    // toward the scratch row (BX=0x2A6, CX=0xC, AL=divisor from the scene
    // register file; the scene callback 0896 drives [51E1] 30→0). The DAC
    // source window overreads Scratch into the runtime-generated code tail —
    // reproduced faithfully by Blitter.ReadSourceByte/BlitterCodeTail.
    private void OnContrastBlend()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnContrastBlend";
        HandlerCalls++;
        Blitter.ContrastBlend(Screen, Globals, _scenes.Bx, _scenes.Cx, _scenes.Ax);
    }

    // 0x44A4 → 1CFC:0178 → 1CFC:0A3C — BlitScratchRowToDisplay: the
    // scene-entry copy (case 086D: BX=0x2A6, CX=0xC) of Scratch[BX..+CX] to
    // Display[BX..+CX], clearing the source, setting the dirty flag and
    // marking the converted dirty-map range (indices 226..481 spill into
    // Display[0..226) through the flat-image MarkDirty helper).
    private void OnBlitScratchRowToDisplay()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnBlitScratchRowToDisplay";
        HandlerCalls++;
        Blitter.BlitScratchRowToDisplay(Globals, _scenes.Bx, _scenes.Cx);
    }

    // 0x4424 -> 1CFC:16DE — clear the scratch screen.
    private void OnScratchClear()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnScratchClear";
        HandlerCalls++;
        Blitter.ScratchClear(_esStore);
    }

    // 0x4454 -> 1CFC:013C — the target's empty stub.
    private void OnEmptyStub()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnEmptyStub";
        HandlerCalls++;
    }

    // 0x4450 -> 1CFC:0139 -> 1CFC:16EE — the scaled-line fill run the RunScript
    // AH==0xC0 word reaches (017E:2FD9). Entry register contract (oracle/live
    // disasm): BP=mask seed (0xFFFF), AL=fill byte, BX=x0, CX=x1, DX=y0, DI=y1.
    // The 16EE wrapper is GPR-neutral except BP <- CS:[018F] (the evolved mask).
    // ES is staged to [5FF0]=0x30D4 by the caller, so plots land in the heap
    // window through _esStore.
    private void OnFillRun4450()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnFillRun4450";
        HandlerCalls++;

        // The wrapper pushes AX/BX/CX/DX/DI and pops them verbatim; only BP is
        // replaced by the final [018F] mask. Snapshot the register file so the
        // native raster's Globals mutations cannot leak into the caller's GPRs.
        ushort saveAx = _scenes.Ax, saveBx = _scenes.Bx, saveCx = _scenes.Cx;
        ushort saveDx = _scenes.Dx, saveDi = _scenes.Di;

        DuneRepro.Engine.Runtime.EsStore.Who = "4450";
        ScaledLine.SetupScaledRasterAndDraw(_esStore, Globals,
            _scenes.Bx, _scenes.Cx, _scenes.Dx, _scenes.Di,
            _scenes.Bp, _scenes.Ax & 0x00FF);
        DuneRepro.Engine.Runtime.EsStore.Who = "?";

        _scenes.Ax = saveAx;
        _scenes.Bx = saveBx;
        _scenes.Cx = saveCx;
        _scenes.Dx = saveDx;
        _scenes.Di = saveDi;
        _scenes.Bp = Globals.Word018F; // 1711 mov bp,cs:[018F]
    }

    // 0x4494 -> 1CFC:0165-ish -> 1CFC:39AE — the LFSR textured fill the
    // FixedPointScriptStep LOOP3/LOOP4 passes call per span. Entry contract:
    // AX=seed, BX=W2+i (column), CX=span+1 (count), DX=ordered span word,
    // SI=tap mask, DI=stride, BP=mask seed. The 017E LOOP4 brackets this call
    // with std/cld, so Globals.DirectionFlag is true here only on odd passes.
    private void OnFillLfsr4494()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnFillLfsr4494";
        HandlerCalls++;

        DuneRepro.Engine.Runtime.EsStore.Who = "39AE";
        LfsrResult r = LfsrFill.Run(_esStore, Globals,
            _scenes.Ax, _scenes.Bx, _scenes.Dx, _scenes.Cx,
            _scenes.Si, _scenes.Di, _scenes.Bp);
        DuneRepro.Engine.Runtime.EsStore.Who = "?";

        // 39AE exit state (the 017E caller saves/restores BX/SI/CX itself, but
        // the register file is mirrored for oracle slot cross-checks).
        _scenes.Ax = r.Ax;
        _scenes.Bx = r.Bx;
        _scenes.Cx = r.Cx;
        _scenes.Dx = r.Dx;
        _scenes.Di = r.Di;
        _scenes.Bp = r.Bp;
    }

    // 0x442C -> 1CFC:1662 — fill the scratch buffer with a color pattern.
    private void OnFillPatternBuffer()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnFillPatternBuffer";
        HandlerCalls++;
        BlockOps.FillPatternBuffer(Screen, Globals, _source, _scenes.Si, _scenes.Ax);
    }

    // 0x4428 -> 1CFC:011B -> 1CFC:1660 — FillPatternBuffer with the fill word
    // forced to 0 (the native is `xor AX,AX` falling into 1662's body).
    private void OnFillPatternBufferZero()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnFillPatternBufferZero";
        HandlerCalls++;
        BlockOps.FillPatternBuffer(Screen, Globals, _source, _scenes.Si, 0);
    }

    // 0x4430/0x4438/0x4440 -> full-frame copy: `rep movs ES:[0] <- DS:[0]`,
    // CX=0x7D00 words (64000 bytes = one Mode 13h frame). The target's blitter
    // copies between whatever windows the caller staged in DS/ES — it never
    // picks fixed addresses — so route each window exactly like the target's
    // memory map: segment 0xA000 is the visible framebuffer; every other
    // segment resolves inside the 1MB heap image (linear = segment*16 + offset,
    // 20-bit wrapped). Callers: 9776 (ES=[5FF4] dest, DS=[5FF0] src — heap→heap)
    // and 9826 (ES=[5FEE]=0xA000 dest, DS=[5FEC] src — the heap→FB present).
    private void OnCopyFullFrame()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnCopyFullFrame";
        HandlerCalls++;
        int srcSeg = _scenes.Heap.DsSegment; // the DS the caller staged (push ds / mov ds,[5Fxx])
        int dstSeg = _scenes.EsSeg;          // the ES the caller staged (mov es,[5Fxx])
        byte[] srcArr = srcSeg == 0xA000 ? Screen.Segment : _heapSource;
        byte[] dstArr = dstSeg == 0xA000 ? Screen.Segment : _heapSource;
        int srcBase = srcSeg == 0xA000 ? 0 : (srcSeg << 4);
        int dstBase = dstSeg == 0xA000 ? 0 : (dstSeg << 4);
        bool toFb = dstArr == Screen.Segment;
        long nzInSrc = 0;
        for (int i = 0; i < 0xFA00; i++)
        {
            int v = srcArr[(srcBase + i) & 0xFFFFF];
            dstArr[(dstBase + i) & 0xFFFFF] = (byte)v;
            if (v != 0) nzInSrc++;
            if (toFb) VgaScreen.RecordFbWrite("FullFrame", v);
        }
        DuneRepro.Engine.Runtime.SpaceDiag.Present(srcSeg.ToString("X4"), srcBase, dstBase, toFb, nzInSrc);
        // DIAG: track the present source window (srcSeg, first 8 source bytes) so
        // heap forensics can correlate the 512-periodic corruption with its window.
        LastPresentSrc = $"src={srcSeg:X4} dst={dstSeg:X4} n={srcArr.Length} first8={Convert.ToHexString(srcArr, srcBase, Math.Min(8, srcArr.Length - srcBase))}";
        PresentCalls++;
    }

    // 0x4470 -> 1CFC:0151. The dispatcher normalizes AX to an even effect ID
    // modulo 0x3E. Effect 0x04 interleaves the outgoing and incoming fields;
    // effect 0x3A swaps row buffers and fades the palette through black.
    private void OnSceneEffectDispatcher()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnSceneEffectDispatcher";
        HandlerCalls++;
        int effectId = _scenes.Ax & 0x00FE;
        while (effectId >= 0x003E) effectId -= 0x003E;
        if (effectId == 0x0004)
        {
            RunEffect4();
            return;
        }
        if (effectId != 0x003A)
        {
            _scenes.Seam("SceneEffectDispatcher", (ushort)effectId);
            return;
        }

        Blitter.SwapSceneRows(Globals);
        Blitter.FadeScratchPaletteToBlack(Screen, Globals);
        OnCopyFullFrame();
        Blitter.BlendScratchPaletteTowardDisplay(Screen, Globals);
    }

    // 1CFC:3114..31C3 — the field-interleave transition copies the outgoing
    // frame to the caller's buffer, then interleaves rows from that buffer and
    // the incoming image. At CL=9 it switches source segments and scans the
    // dirty palette runs (1CFC:30FE / 0AA4).
    private void RunEffect4()
    {
        ushort outgoingSegment = _scenes.Si;
        ushort incomingSegment = _scenes.Heap.DsSegment;
        ushort displaySegment = _scenes.EsSeg;
        bool directionFlag = Globals.DirectionFlag;

        CopySegmentWords(displaySegment, 0, outgoingSegment, 0, 0x7D00, directionFlag);

        ushort clearBoundary = Globals.Word0198;
        ushort cx = (_scenes.Dx & 0x0080) != 0 ? (ushort)0x0101 : (ushort)0xFF11;
        ushort sourceSegment = outgoingSegment;
        while (true)
        {
            // 1CFC:312E push word ptr [bp] — engine-clock baseline. BP=0x54BF
            // (set by the 017E caller), SS=0x0D48, so SS:[BP] is the demo's
            // master clock low word DS:0x54BF, incremented by the demo's own
            // INT 8 handler (017E:B8EF `inc word ptr [54bf]`) and modelled by
            // PitTimerChain. The 1CFC:3144 `call 20F7` pacing gate measures
            // SS:[BP]-BX against this per-iteration baseline.
            ushort clockBaseline = _scenes.EngineClockReader!();

            byte cl = (byte)cx;
            if (cl == 9)
            {
                // 1CFC:3151 cmp cl,9 / je 30FE — the CL==9 midpoint handler
                // (clear 0x12C0 words at ES:[30FC], restore DS=[20F1], flush
                // the dirty DAC palette via 1CFC:0AA4). Never taken by
                // effect-0x04: CL is 0x11 (DL>=0) or 0x01 (DL<0) here.
                ushort clearOffset = clearBoundary;
                StoreSegmentWords(displaySegment, ref clearOffset, 0x12C0, 0, directionFlag);
                sourceSegment = incomingSegment;
                Blitter.ScanRunsAndOutputDac(Screen, Globals);
            }
            else
            {
                // 1CFC:3139 mov ax,[bx+cs:30d4] — step word Effect4StepWords[CL];
                // 1CFC:313E call 3151 — the interleave step body.
                RunEffect4InterleaveStep(sourceSegment, displaySegment,
                    Effect4StepWords[cl], ref clearBoundary, directionFlag);
            }

            // 1CFC:3144 call 20F7 — the effect pacing gate.
            WaitEffect4PacingGate(clockBaseline);

            // 1CFC:3147 add cl,ch (CH=0 via 3133 xor ch,ch → CL unchanged,
            // ZF set iff CL==0); 3149 je 3150 (ret far); 314B cmp cl,0x11;
            // 314E jb 312E. With CX=0xFF11 the first iteration falls through
            // (CL=0x11 is not < 0x11) and the effect returns; with CX=0x0101
            // CL stays 0x01 forever — the same infinite loop the target runs
            // if a caller ever passes DL<0 (never observed live).
            byte nextCl = unchecked((byte)(cl + (byte)(cx >> 8)));
            cx = (ushort)((cx & 0xFF00) | nextCl);
            if (nextCl == 0 || nextCl >= 0x11)
            {
                return;
            }
        }
    }

    // 1CFC:20F7..212B — the effect pacing gate, transcribed from the live
    // 1CFC code segment. Path select: 1CFC:20F7 `cmp byte ptr CS:[0196],0`
    // / 20FB `je 211E`. The live demo keeps Byte0196=0 (verified via MCP
    // read of 017E:0190..01AF — all zero), so path B is the only path this
    // demo ever takes. BX is the caller's clock baseline (1CFC:312E
    // `push word [bp]`).
    private void WaitEffect4PacingGate(ushort baseline)
    {
        if (Globals.Byte0196 != 0)
        {
            // Path A (1CFC:20FD..2116): busy-wait while (SS:[BP]-BX) < 5
            // (1CFC:2102 `cmp ax,5`), then poll the VGA input-status port
            // CS:[0194]=0x3DA (`in al,dx` / `and al,8`) until
            // (status & 8) == CS:[0197] (1CFC:210D..2110 `jne 210B`).
            // Dead in this demo: Byte0196 stays 0. Kept literal — if the
            // byte were ever set, the target would spin here when
            // Byte0197 != 8, and so does this.
            while ((ushort)(_scenes.EngineClockReader!() - baseline) < 5)
            {
                // The target re-reads SS:[BP] here (the 8086 busy loop makes
                // progress only when the INT 8 handler increments the clock);
                // the wait hook advances the engine clock — the native
                // equivalent.
                _scenes.EngineClockWaitHook?.Invoke(_scenes.EngineClockReader!());
            }
            const int nativeInputStatusBit3 = 8;
            while ((nativeInputStatusBit3 & 8) != Globals.Byte0197)
            {
            }
        }
        else
        {
            // Path B (1CFC:211E..212B): busy-wait while (SS:[BP]-BX) < 6
            // (1CFC:2123 `cmp ax,6`). No port poll — this is the path the
            // live demo takes every time.
            while ((ushort)(_scenes.EngineClockReader!() - baseline) < 6)
            {
                _scenes.EngineClockWaitHook?.Invoke(_scenes.EngineClockReader!());
            }
        }
    }

    // 1CFC:3151 — copy the table-selected paired rows, then clear the
    // uncovered rows back to the transition's current boundary.
    private void RunEffect4InterleaveStep(ushort sourceSegment, ushort displaySegment,
        ushort stepWord, ref ushort clearBoundary, bool directionFlag)
    {
        ushort si = 0x7BC0;
        ushort di = 0x7BC0;
        ushort bp = 0x7D00;
        ushort bx = 0x7D00;
        ushort dx = 0x004C;
        byte al = (byte)stepWord;
        byte ah = (byte)(stepWord >> 8);

        while (true)
        {
            dx = (ushort)(dx - 1);
            if ((short)dx < 0)
            {
                break;
            }

            MoveSegmentWords(sourceSegment, ref si, displaySegment, ref di, 0x00A0, directionFlag);
            (di, bp) = (bp, di);
            (si, bx) = (bx, si);
            MoveSegmentWords(sourceSegment, ref si, displaySegment, ref di, 0x00A0, directionFlag);
            (di, bp) = (bp, di);
            (si, bx) = (bx, si);

            al = unchecked((byte)(al - 1));
            if (al == 0)
            {
                byte dl = (byte)dx;
                bool carry = dl < ah;
                byte difference = unchecked((byte)(dl - ah));
                dx = (ushort)((dx & 0xFF00) | difference);
                if (carry || difference == 0)
                {
                    di = (ushort)(di - 0x0280);
                    break;
                }

                do
                {
                    si = (ushort)(si - 0x0140);
                    bx = (ushort)(bx + 0x0140);
                    ah = unchecked((byte)(ah - 1));
                } while (ah != 0);

                al = (byte)stepWord;
                ah = (byte)(stepWord >> 8);
            }

            si = (ushort)(si - 0x0280);
            di = (ushort)(di - 0x0280);
        }

        ushort oldBoundary = clearBoundary;
        clearBoundary = di;
        bx = oldBoundary;
        if ((short)bx > (short)di)
        {
            return;
        }

        while ((short)bx <= (short)di)
        {
            (bp, di) = (di, bp);
            StoreSegmentWords(displaySegment, ref di, 0x00A0, 0, directionFlag);
            (bp, di) = (di, bp);
            StoreSegmentWords(displaySegment, ref di, 0x00A0, 0, directionFlag);
            di = (ushort)(di - 0x0280);
        }
    }

    private void CopySegmentWords(ushort sourceSegment, ushort sourceOffset,
        ushort destinationSegment, ushort destinationOffset, ushort count, bool directionFlag)
    {
        MoveSegmentWords(sourceSegment, ref sourceOffset, destinationSegment,
            ref destinationOffset, count, directionFlag);
    }

    private void MoveSegmentWords(ushort sourceSegment, ref ushort sourceOffset,
        ushort destinationSegment, ref ushort destinationOffset, ushort count, bool directionFlag)
    {
        int delta = directionFlag ? -2 : 2;
        for (int i = 0; i < count; i++)
        {
            ushort value = ReadSegmentWord(sourceSegment, sourceOffset);
            WriteSegmentWord(destinationSegment, destinationOffset, value);
            sourceOffset = (ushort)(sourceOffset + delta);
            destinationOffset = (ushort)(destinationOffset + delta);
        }
    }

    private void StoreSegmentWords(ushort segment, ref ushort offset, ushort count,
        ushort value, bool directionFlag)
    {
        int delta = directionFlag ? -2 : 2;
        for (int i = 0; i < count; i++)
        {
            WriteSegmentWord(segment, offset, value);
            offset = (ushort)(offset + delta);
        }
    }

    private ushort ReadSegmentWord(ushort segment, ushort offset)
    {
        int low = ReadSegmentByte(segment, offset);
        int high = ReadSegmentByte(segment, (ushort)(offset + 1));
        return (ushort)(low | (high << 8));
    }

    private void WriteSegmentWord(ushort segment, ushort offset, ushort value)
    {
        WriteSegmentByte(segment, offset, (byte)value);
        WriteSegmentByte(segment, (ushort)(offset + 1), (byte)(value >> 8));
    }

    private byte ReadSegmentByte(ushort segment, ushort offset)
    {
        if (segment == 0xA000)
        {
            return Screen.Segment[offset];
        }
        return _heapSource[(((segment << 4) + offset) & 0xFFFFF)];
    }

    private void WriteSegmentByte(ushort segment, ushort offset, byte value)
    {
        if (segment == 0xA000)
        {
            Screen.Segment[offset] = value;
            return;
        }
        _heapSource[(((segment << 4) + offset) & 0xFFFFF)] = value;
    }

    // 0x443C -> 1CFC:012A — copy BX/DX-anchored strided rows into the screen.
    private void OnCopyStridedRows()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnCopyStridedRows";
        HandlerCalls++;
        BlockOps.CopyStridedRows(Screen, Globals, _scenes.Heap.Mem,
            _scenes.Heap.DsSegment, _scenes.EsSeg, _scenes.Bx, _scenes.Dx, _scenes.Ax, _scenes.Bp);
    }

    // 0x4410 -> 1CFC:0109 -> 1CFC:156F — scroll-window clamp. Entry contract
    // (017E:A738 GuardedDispatchA738): DX=Ds.W(0x5FFF), BX=Ds.W(0x6001),
    // SI=descriptor pointer Ds.W(0x3C12). The routine writes the CS globals
    // [0181]/[0183]/[0185]/[0187]/[0189], stages the raw scroll window into
    // the video tail (FA00+) with the per-row mask gate, and leaves ES=0xA000
    // (never restored — mirrored into EsSeg below; GuardedDispatchA738
    // restores the GPRs but not the segments).
    private void OnScrollWindowClamp156F()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnScrollWindowClamp156F";
        HandlerCalls++;
        ScrollWindow.ScrollWindowClamp156F(_scenes.Ds, Globals, Screen,
            _scenes.Dx, _scenes.Bx, _scenes.Si);
        // 158E mov ES,0xA000 is unconditional and never undone by the routine.
        _scenes.EsSeg = 0xA000;
    }

    // 0x4414 -> 1CFC:010C -> 1CFC:1627 — strided FB row blit. Copies
    // Word0185 rows x Word0183 bytes from the video tail (A000:FA00) into
    // the framebuffer at Word0181 + k*0x140. GPR/segment-neutral at the
    // boundary (the target pushes/pops all eight), so no register file
    // bookkeeping is needed here.
    private void OnStridedRowBlit1627()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnStridedRowBlit1627";
        HandlerCalls++;
        ScrollWindow.StridedRowBlit1627(Globals, Screen);
    }

    // 0x4490 -> 1CFC:0D21 — 4bpp nibble unpacker (RLE row decoder).
    private void OnRle0CF7()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnRle0CF7";
        HandlerCalls++;
        LastRle0CF7Args = $"si={_scenes.Si:X4} ax={_scenes.Ax:X4} di={_scenes.Di:X4} bx={_scenes.Bx:X4} cx={_scenes.Cx:X4} dx={_scenes.Dx:X4} bp={_scenes.Bp:X4} cf3={Globals.Word0CF3:X4}";
        DuneRepro.Engine.Runtime.EsStore.Who = "0CF7";
        RleDecoder.Rle0CF7(_esStore, Globals, _rleSource, _scenes.Si, _scenes.Ax, _scenes.Di,
            _scenes.Bx, _scenes.Cx, _scenes.Dx, _scenes.Bp);
        DuneRepro.Engine.Runtime.EsStore.Who = "?";
    }

    /// <summary>Args of the most recent Rle0CF7 entry (stall diagnosis).</summary>
    public static string LastRle0CF7Args = "";

    /// <summary>DIAG: the most recent OnCopyFullFrame present's source window.</summary>
    public static string LastPresentSrc = "";
    public static long PresentCalls;

    /// <summary>Framebuffer telemetry for the walk gate: non-zero byte count,
    /// first/last non-zero offset, and an FNV-1a hash over the 64000-byte
    /// framebuffer (torn reads are harmless for stats).</summary>
    public (long NonZero, int First, int Last, ulong Hash) FramebufferStats()
    {
        byte[] seg = Screen.Segment;
        long nonZero = 0;
        int first = -1, last = -1;
        ulong h = 14695981039346656037; // FNV-1a 64 offset basis
        for (int i = 0; i < VgaScreen.FramebufferSize; i++)
        {
            byte b = seg[i];
            if (b != 0)
            {
                nonZero++;
                if (first < 0) first = i;
                last = i;
            }
            h ^= b;
            h *= 1099511628211; // FNV-1a 64 prime
        }
        return (nonZero, first, last, h);
    }
}