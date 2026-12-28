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
//   0x443C -> 1CFC:012A  CopyStridedRowsCall        -> 1CFC:1817 -> BlockOps.CopyStridedRows
//   0x449C -> 1CFC:0172  CopyRowToDisplayCall       -> 1CFC:0A06 -> Blitter.CopyRowToDisplay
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
//   0x44AC -> 1CFC:017E  -> 1CFC:209D (music-player veneer)
//                        [SEAMED — caller 4F15]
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
// on the target). The model's Ds window is base-0, so DsPage.Image is the
// window itself: Image[offset] == B(offset). Nothing is written back to the
// register file — the ports model the real functions' clobbers as net no-ops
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
    private readonly byte[] _source;
    /// <summary>The heap-family image (real-segment addressed). The 440C/449C
    /// blitters read their source through the CALLER's ES (1CFC:09A8 does
    /// `push ES; pop DS`), i.e. the set-block segment EsSeg — whose bytes live
    /// in HeapManager's memory, not the Ds globals window. EsLinear() indexes
    /// THIS array.</summary>
    private readonly byte[] _heapSource;

    /// <summary>
    /// Linear 20-bit address of an offset into the caller's ES segment — the
    /// source window for the 440C/449C blitters. The oracle proves these read
    /// through the CALLER's ES (1CFC:09A8 does `push ES; pop DS`), i.e. the
    /// heap set-block segment EsSeg set by the scan driver, NOT the DS globals
    /// window. _source is the full 1 MiB RealMem image, so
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
        _source = scenes.Ds.Image; // DS:SI window (base 0): Image[off] == B(off)
        _heapSource = scenes.Heap.Mem.Raw; // real-segment-addressed heap image for EsLinear()
        scenes.RegisterFarHandler(0x440C, OnCompareAndCopyRow);
        scenes.RegisterFarHandler(0x449C, OnCopyRowToDisplay);
        scenes.RegisterFarHandler(0x4418, OnRleDispatch0D99);
        scenes.RegisterFarHandler(0x4424, OnScratchClear);
        scenes.RegisterFarHandler(0x4454, OnEmptyStub);
        scenes.RegisterFarHandler(0x442C, OnFillPatternBuffer);
        scenes.RegisterFarHandler(0x443C, OnCopyStridedRows);
        scenes.RegisterFarHandler(0x4490, OnRle0CF7);
        scenes.RegisterFarHandler(0x4484, OnScanRunsAndOutputDac);
        scenes.RegisterFarHandler(0x44A0, OnContrastBlend);
        scenes.RegisterFarHandler(0x44A4, OnBlitScratchRowToDisplay);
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
        RleDecoder.Dispatch0D99(Screen, Globals, _source, _scenes.Si, _scenes.Di,
            _scenes.Bx, _scenes.Cx, _scenes.Dx);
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
        for (int i = 0; i < 8; i++) n8[i] = _source[(s + i) & 0xFFFF];
        string win = Classify(n8, "win");
        int hbase = (_scenes.Heap.DsSegment << 4) & 0xFFFFF;
        byte[] h8 = new byte[8];
        for (int i = 0; i < 8; i++) h8[i] = _heapSource[(hbase + s + i) & 0xFFFFF];
        string heap = Classify(h8, $"heap ds={_scenes.Heap.DsSegment:X4}");
        RleSrcDiag.Add($"si={s:X4} di={_scenes.Di:X4} cx={_scenes.Cx:X4} {win} | {heap}");
    }

    private static string Classify(byte[] n8, string where)
    {
        int pr = 0;
        foreach (byte b in n8) if (b >= 32 && b < 127) pr++;
        string asset = AssetHeadIndex(n8);
        return $"{where} pr={pr}/8 asset={asset}";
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
        Blitter.ScratchClear(Screen);
    }

    // 0x4454 -> 1CFC:013C — the target's empty stub.
    private void OnEmptyStub()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnEmptyStub";
        HandlerCalls++;
    }

    // 0x442C -> 1CFC:1662 — fill the scratch buffer with a color pattern.
    private void OnFillPatternBuffer()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnFillPatternBuffer";
        HandlerCalls++;
        BlockOps.FillPatternBuffer(Screen, Globals, _source, _scenes.Si, _scenes.Ax);
    }

    // 0x443C -> 1CFC:176A — copy BX/DX-anchored strided rows into the screen.
    private void OnCopyStridedRows()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnCopyStridedRows";
        HandlerCalls++;
        BlockOps.CopyStridedRows(Screen, Globals, _source, _scenes.Bx, _scenes.Dx, _scenes.Ax, _scenes.Bp);
    }

    // 0x4490 -> 1CFC:0D21 — 4bpp nibble unpacker (RLE row decoder).
    private void OnRle0CF7()
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "OnRle0CF7";
        HandlerCalls++;
        LastRle0CF7Args = $"si={_scenes.Si:X4} ax={_scenes.Ax:X4} di={_scenes.Di:X4} bx={_scenes.Bx:X4} cx={_scenes.Cx:X4} dx={_scenes.Dx:X4} bp={_scenes.Bp:X4} cf3={Globals.Word0CF3:X4}";
        RleDecoder.Rle0CF7(Screen, Globals, _source, _scenes.Si, _scenes.Ax, _scenes.Di,
            _scenes.Bx, _scenes.Cx, _scenes.Dx, _scenes.Bp);
    }

    /// <summary>Args of the most recent Rle0CF7 entry (stall diagnosis).</summary>
    public static string LastRle0CF7Args = "";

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