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
//   0x4418 -> 1CFC:010F  RleDispatch front end -> 1CFC:0D99
//                        -> RleDecoder.Dispatch0D99 (12BC/0CF7/0BC7/0C52)
//   0x4424 -> 1CFC:0118  ScratchClear              -> 1CFC:1630 -> Blitter.ScratchClear
//   0x442C -> 1CFC:011E  FillScratchBufferWithColor -> 1CFC:15B4 -> BlockOps.FillPatternBuffer
//   0x443C -> 1CFC:012A  CopyStridedRowsCall        -> 1CFC:176A -> BlockOps.CopyStridedRows
//   0x4454 -> 1CFC:013C  EmptyStub (no-op)
//   0x4490 -> 1CFC:0169  DecodeRleLineThunk         -> 1CFC:0CF7 -> RleDecoder.Rle0CF7
//   0x4498 -> 1CFC:016F  ScaleImage dispatcher -> 1CFC:399C
//                        [SEAMED — jump-table @398C port unconfirmed; cold: x2/walk]
//   0x44A0 -> 1CFC:0175  QuantizePixelsDivide -> 1CFC:0A69
//                        [SEAMED — cold: x0/walk]
//   0x44A4 -> 1CFC:0178  CopyBlockAndMarkDirty -> 1CFC:0A3C
//                        [SEAMED — cold: x3/walk]
//
// Register contracts (what the real function reads out of the register file;
// the native ports take value args, so the bridge snapshots them per call):
//   0x4424: none — clears the scratch/framebuffer region.
//   0x442C: AX=fill byte (AL), DS:SI=word list [y, x, height, width].
//   0x443C: BX=x, DX=y, AX=rows, BP=bytes/row.
//   0x4490: AX=pixels/row, CX=rows, SI=source, DI/BX/DX/BP per the 0CF7
//           prologue (DI=dest offset, may be negative -> 95F9 jns path).
//
// Source arrays: the real functions read their data through DS:SI (DS=SS=0xD48
// on the target). The model's Ds window is base-0, so DsPage.Image is the
// window itself: Image[offset] == B(offset). Nothing is written back to the
// register file — the ports model the real functions' clobbers as net no-ops
// (verified empirically: the walk gate stays green with the bridge attached).
//
// Deferred (video tranche, later commits):
//   * 0x4498/0x44A0/0x44A4 native ports (ScaleImageDouble,
//     QuantizePixelsDivide, CopyBlockAndMarkDirty).
//   * The 64000-byte scratch->framebuffer present (the target's hot
//     `rep movsd` at 1CFC:1763, CopyFullScratchBuffer) needs a dedicated
//     scratch region separate from the engine globals — the model's Ds window
//     doubles as both, so the present lands with the memory-model
//     reconciliation tranche. MainLoop.CopyScratchToDisplayHook is wired to
//     the 768-byte CsGlobals Scratch->Display copy meanwhile.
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

    /// <summary>Total wired-handler invocations (walk-gate telemetry).</summary>
    public long HandlerCalls;

    public VideoFarBridge(SceneSystem scenes)
    {
        _scenes = scenes;
        _source = scenes.Ds.Image; // DS:SI window (base 0): Image[off] == B(off)
        scenes.RegisterFarHandler(0x4418, OnRleDispatch0D99);
        scenes.RegisterFarHandler(0x4424, OnScratchClear);
        scenes.RegisterFarHandler(0x4454, OnEmptyStub);
        scenes.RegisterFarHandler(0x442C, OnFillPatternBuffer);
        scenes.RegisterFarHandler(0x443C, OnCopyStridedRows);
        scenes.RegisterFarHandler(0x4490, OnRle0CF7);
        scenes.RegisterFarHandler(0x4484, OnScanRunsAndOutputDac);
    }

    // 0x4418 -> 1CFC:010F -> 1CFC:0D99 — RLE dispatcher: DI's sign selects
    // the backwards (0C47/0BBC family) or forwards (12BC/0CF7 family) row
    // advance; sets the decode globals ([12BD], [0CF3], [0BBD], [0BC4],
    // [0C48], [0C4F]) and tail-jumps into the matching row loop.
    //
    // Degenerate-data guard: the row loops are 8086 `loop`-driven (CX=0 would
    // spin 65536 rows x 65536 inner dec-BP iterations ~ 2^32). The real target
    // never sees CX=0 (live set-block headers); the model's stopgap-empty EsPage
    // does, so CX=0 calls are skipped here (same philosophy as the div-by-zero
    // guard in SceneSystem.LocalPath95D2). Lands for real with the loader tranche.
    private void OnRleDispatch0D99()
    {
        HandlerCalls++;
        if (_scenes.Cx == 0)
        {
            return; // degenerate row count from the empty stopgap scene page
        }
        RleDecoder.Dispatch0D99(Screen, Globals, _source, _scenes.Si, _scenes.Di,
            _scenes.Bx, _scenes.Cx, _scenes.Dx);
    }

    // 0x4484 → 1CFC:0160 → 1CFC:0A98 — scan the dirty map's runs and output
    // them to the DAC. The 9439 gate opens when the scene-DS juggle words
    // differ ([5FEC]!=[5FEE]); the driver family (944D/9439) reaches this
    // through the far table slot 0x4404+4k → 1CFC:(0x0100+3k), k=32.
    private void OnScanRunsAndOutputDac()
    {
        HandlerCalls++;
        Blitter.ScanRunsAndOutputDac(Screen, Globals);
    }

    // 0x4424 -> 1CFC:1630 — clear the scratch screen.
    private void OnScratchClear()
    {
        HandlerCalls++;
        Blitter.ScratchClear(Screen);
    }

    // 0x4454 -> 1CFC:013C — the target's empty stub.
    private void OnEmptyStub()
    {
        HandlerCalls++;
    }

    // 0x442C -> 1CFC:15B4 — fill the scratch buffer with a color pattern.
    private void OnFillPatternBuffer()
    {
        HandlerCalls++;
        BlockOps.FillPatternBuffer(Screen, Globals, _source, _scenes.Si, _scenes.Ax);
    }

    // 0x443C -> 1CFC:176A — copy BX/DX-anchored strided rows into the screen.
    private void OnCopyStridedRows()
    {
        HandlerCalls++;
        BlockOps.CopyStridedRows(Screen, Globals, _source, _scenes.Bx, _scenes.Dx, _scenes.Ax, _scenes.Bp);
    }

    // 0x4490 -> 1CFC:0CF7 — 4bpp nibble unpacker (RLE row decoder).
    private void OnRle0CF7()
    {
        HandlerCalls++;
        RleDecoder.Rle0CF7(Screen, Globals, _source, _scenes.Si, _scenes.Ax, _scenes.Di,
            _scenes.Bx, _scenes.Cx, _scenes.Dx, _scenes.Bp);
    }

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