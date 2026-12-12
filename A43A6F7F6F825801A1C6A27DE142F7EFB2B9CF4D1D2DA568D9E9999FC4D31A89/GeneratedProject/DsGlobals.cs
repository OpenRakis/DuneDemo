using Spice86.Core.Emulator.CPU.Registers;
using Spice86.Core.Emulator.Memory;
using Spice86.Core.Emulator.ReverseEngineer.DataStructure;

namespace Spice86.Generated;

public sealed class DsGlobals : MemoryBasedDataStructureWithDsBaseAddress {
    private readonly IMemory _memory;
    private readonly SegmentRegisters _segmentRegisters;

    private ushort Segment => _segmentRegisters.UInt16[(uint)SegmentRegisterIndex.DsIndex];

    public DsGlobals(IMemory memory, SegmentRegisters segmentRegisters) : base(memory, segmentRegisters) {
        _memory = memory;
        _segmentRegisters = segmentRegisters;
    }

    /// DS:0x0000, whatever DS holds at the access.
    public ushort Word0000 { get => _memory.UInt16[Segment, 0x0000]; set => _memory.UInt16[Segment, 0x0000] = value; }

    /// DS:0x0002, whatever DS holds at the access.
    public byte Byte0002 { get => _memory.UInt8[Segment, 0x0002]; set => _memory.UInt8[Segment, 0x0002] = value; }

    /// DS:0x0002, whatever DS holds at the access.
    public ushort Word0002 { get => _memory.UInt16[Segment, 0x0002]; set => _memory.UInt16[Segment, 0x0002] = value; }

    /// DS:0x0003, whatever DS holds at the access.
    public byte Byte0003 { get => _memory.UInt8[Segment, 0x0003]; set => _memory.UInt8[Segment, 0x0003] = value; }

    /// DS:0x0004, whatever DS holds at the access.
    public ushort Word0004 { get => _memory.UInt16[Segment, 0x0004]; set => _memory.UInt16[Segment, 0x0004] = value; }

    /// DS:0x0006, whatever DS holds at the access.
    public byte Byte0006 { get => _memory.UInt8[Segment, 0x0006]; set => _memory.UInt8[Segment, 0x0006] = value; }

    /// DS:0x0006, whatever DS holds at the access.
    public ushort Word0006 { get => _memory.UInt16[Segment, 0x0006]; set => _memory.UInt16[Segment, 0x0006] = value; }

    /// DS:0x000A, whatever DS holds at the access.
    public ushort Word000A { get => _memory.UInt16[Segment, 0x000A]; set => _memory.UInt16[Segment, 0x000A] = value; }

    /// DS:0x000C, whatever DS holds at the access.
    public ushort Word000C { get => _memory.UInt16[Segment, 0x000C]; set => _memory.UInt16[Segment, 0x000C] = value; }

    /// DS:0x000E, whatever DS holds at the access.
    public ushort Word000E { get => _memory.UInt16[Segment, 0x000E]; set => _memory.UInt16[Segment, 0x000E] = value; }

    /// DS:0x0010, whatever DS holds at the access.
    public ushort Word0010 { get => _memory.UInt16[Segment, 0x0010]; set => _memory.UInt16[Segment, 0x0010] = value; }

    /// DS:0x0014, whatever DS holds at the access.
    public byte Byte0014 { get => _memory.UInt8[Segment, 0x0014]; set => _memory.UInt8[Segment, 0x0014] = value; }

    /// DS:0x0015, whatever DS holds at the access.
    public byte Byte0015 { get => _memory.UInt8[Segment, 0x0015]; set => _memory.UInt8[Segment, 0x0015] = value; }

    /// DS:0x0026, whatever DS holds at the access.
    public byte Byte0026 { get => _memory.UInt8[Segment, 0x0026]; set => _memory.UInt8[Segment, 0x0026] = value; }

    /// DS:0x0080, whatever DS holds at the access.
    public byte Byte0080 { get => _memory.UInt8[Segment, 0x0080]; set => _memory.UInt8[Segment, 0x0080] = value; }

    /// DS:0x0094, whatever DS holds at the access.
    public byte Byte0094 { get => _memory.UInt8[Segment, 0x0094]; set => _memory.UInt8[Segment, 0x0094] = value; }

    /// DS:0x00B3, whatever DS holds at the access.
    public byte Byte00B3 { get => _memory.UInt8[Segment, 0x00B3]; set => _memory.UInt8[Segment, 0x00B3] = value; }

    /// DS:0x00B6, whatever DS holds at the access.
    public byte Byte00B6 { get => _memory.UInt8[Segment, 0x00B6]; set => _memory.UInt8[Segment, 0x00B6] = value; }

    /// DS:0x00CF, whatever DS holds at the access.
    public ushort Word00CF { get => _memory.UInt16[Segment, 0x00CF]; set => _memory.UInt16[Segment, 0x00CF] = value; }

    /// DS:0x0112, whatever DS holds at the access.
    public ushort Word0112 { get => _memory.UInt16[Segment, 0x0112]; set => _memory.UInt16[Segment, 0x0112] = value; }

    /// DS:0x0114, whatever DS holds at the access.
    public ushort Word0114 { get => _memory.UInt16[Segment, 0x0114]; set => _memory.UInt16[Segment, 0x0114] = value; }

    /// DS:0x0116, whatever DS holds at the access.
    public ushort Word0116 { get => _memory.UInt16[Segment, 0x0116]; set => _memory.UInt16[Segment, 0x0116] = value; }

    /// DS:0x0118, whatever DS holds at the access.
    public ushort Word0118 { get => _memory.UInt16[Segment, 0x0118]; set => _memory.UInt16[Segment, 0x0118] = value; }

    /// DS:0x011A, whatever DS holds at the access.
    public ushort Word011A { get => _memory.UInt16[Segment, 0x011A]; set => _memory.UInt16[Segment, 0x011A] = value; }

    /// DS:0x011B, whatever DS holds at the access.
    public byte Byte011B { get => _memory.UInt8[Segment, 0x011B]; set => _memory.UInt8[Segment, 0x011B] = value; }

    /// DS:0x011C, whatever DS holds at the access.
    public ushort Word011C { get => _memory.UInt16[Segment, 0x011C]; set => _memory.UInt16[Segment, 0x011C] = value; }

    /// DS:0x011E, whatever DS holds at the access.
    public byte Byte011E { get => _memory.UInt8[Segment, 0x011E]; set => _memory.UInt8[Segment, 0x011E] = value; }

    /// DS:0x011E, whatever DS holds at the access.
    public ushort Word011E { get => _memory.UInt16[Segment, 0x011E]; set => _memory.UInt16[Segment, 0x011E] = value; }

    /// DS:0x0120, whatever DS holds at the access.
    public ushort Word0120 { get => _memory.UInt16[Segment, 0x0120]; set => _memory.UInt16[Segment, 0x0120] = value; }

    /// DS:0x0194, whatever DS holds at the access.
    public ushort Word0194 { get => _memory.UInt16[Segment, 0x0194]; set => _memory.UInt16[Segment, 0x0194] = value; }

    /// DS:0x0196, whatever DS holds at the access.
    public byte Byte0196 { get => _memory.UInt8[Segment, 0x0196]; set => _memory.UInt8[Segment, 0x0196] = value; }

    /// DS:0x0197, whatever DS holds at the access.
    public byte Byte0197 { get => _memory.UInt8[Segment, 0x0197]; set => _memory.UInt8[Segment, 0x0197] = value; }

    /// DS:0x0198, whatever DS holds at the access.
    public byte Byte0198 { get => _memory.UInt8[Segment, 0x0198]; set => _memory.UInt8[Segment, 0x0198] = value; }

    /// DS:0x1017, whatever DS holds at the access.
    public byte Byte1017 { get => _memory.UInt8[Segment, 0x1017]; set => _memory.UInt8[Segment, 0x1017] = value; }

    /// DS:0x10BE, whatever DS holds at the access.
    public ushort Word10BE { get => _memory.UInt16[Segment, 0x10BE]; set => _memory.UInt16[Segment, 0x10BE] = value; }

    /// DS:0x11CE, whatever DS holds at the access.
    public ushort Word11CE { get => _memory.UInt16[Segment, 0x11CE]; set => _memory.UInt16[Segment, 0x11CE] = value; }

    /// DS:0x11D0, whatever DS holds at the access.
    public byte Byte11D0 { get => _memory.UInt8[Segment, 0x11D0]; set => _memory.UInt8[Segment, 0x11D0] = value; }

    /// DS:0x11D1, whatever DS holds at the access.
    public byte Byte11D1 { get => _memory.UInt8[Segment, 0x11D1]; set => _memory.UInt8[Segment, 0x11D1] = value; }

    /// DS:0x11D2, whatever DS holds at the access.
    public byte Byte11D2 { get => _memory.UInt8[Segment, 0x11D2]; set => _memory.UInt8[Segment, 0x11D2] = value; }

    /// DS:0x11D3, whatever DS holds at the access.
    public byte Byte11D3 { get => _memory.UInt8[Segment, 0x11D3]; set => _memory.UInt8[Segment, 0x11D3] = value; }

    /// DS:0x11D4, whatever DS holds at the access.
    public byte Byte11D4 { get => _memory.UInt8[Segment, 0x11D4]; set => _memory.UInt8[Segment, 0x11D4] = value; }

    /// DS:0x11D5, whatever DS holds at the access.
    public byte Byte11D5 { get => _memory.UInt8[Segment, 0x11D5]; set => _memory.UInt8[Segment, 0x11D5] = value; }

    /// DS:0x11D5, whatever DS holds at the access.
    public ushort Word11D5 { get => _memory.UInt16[Segment, 0x11D5]; set => _memory.UInt16[Segment, 0x11D5] = value; }

    /// DS:0x11D7, whatever DS holds at the access.
    public byte Byte11D7 { get => _memory.UInt8[Segment, 0x11D7]; set => _memory.UInt8[Segment, 0x11D7] = value; }

    /// DS:0x141C, whatever DS holds at the access.
    public byte Byte141C { get => _memory.UInt8[Segment, 0x141C]; set => _memory.UInt8[Segment, 0x141C] = value; }

    /// DS:0x1FB7, whatever DS holds at the access.
    public ushort Word1FB7 { get => _memory.UInt16[Segment, 0x1FB7]; set => _memory.UInt16[Segment, 0x1FB7] = value; }

    /// DS:0x1FB9, whatever DS holds at the access.
    public ushort Word1FB9 { get => _memory.UInt16[Segment, 0x1FB9]; set => _memory.UInt16[Segment, 0x1FB9] = value; }

    /// DS:0x1FBB, whatever DS holds at the access.
    public ushort Word1FBB { get => _memory.UInt16[Segment, 0x1FBB]; set => _memory.UInt16[Segment, 0x1FBB] = value; }

    /// DS:0x1FBD, whatever DS holds at the access.
    public ushort Word1FBD { get => _memory.UInt16[Segment, 0x1FBD]; set => _memory.UInt16[Segment, 0x1FBD] = value; }

    /// DS:0x1FBF, whatever DS holds at the access.
    public ushort Word1FBF { get => _memory.UInt16[Segment, 0x1FBF]; set => _memory.UInt16[Segment, 0x1FBF] = value; }

    /// DS:0x1FC1, whatever DS holds at the access.
    public byte Byte1FC1 { get => _memory.UInt8[Segment, 0x1FC1]; set => _memory.UInt8[Segment, 0x1FC1] = value; }

    /// DS:0x1FC2, whatever DS holds at the access.
    public ushort Word1FC2 { get => _memory.UInt16[Segment, 0x1FC2]; set => _memory.UInt16[Segment, 0x1FC2] = value; }

    /// DS:0x1FC4, whatever DS holds at the access.
    public ushort Word1FC4 { get => _memory.UInt16[Segment, 0x1FC4]; set => _memory.UInt16[Segment, 0x1FC4] = value; }

    /// DS:0x1FC6, whatever DS holds at the access.
    public ushort Word1FC6 { get => _memory.UInt16[Segment, 0x1FC6]; set => _memory.UInt16[Segment, 0x1FC6] = value; }

    /// DS:0x1FC8, whatever DS holds at the access.
    public byte Byte1FC8 { get => _memory.UInt8[Segment, 0x1FC8]; set => _memory.UInt8[Segment, 0x1FC8] = value; }

    /// DS:0x202E, whatever DS holds at the access.
    public ushort Word202E { get => _memory.UInt16[Segment, 0x202E]; set => _memory.UInt16[Segment, 0x202E] = value; }

    /// DS:0x33E3, whatever DS holds at the access.
    public ushort Word33E3 { get => _memory.UInt16[Segment, 0x33E3]; set => _memory.UInt16[Segment, 0x33E3] = value; }

    /// DS:0x33E9, whatever DS holds at the access.
    public ushort Word33E9 { get => _memory.UInt16[Segment, 0x33E9]; set => _memory.UInt16[Segment, 0x33E9] = value; }

    /// DS:0x33EB, whatever DS holds at the access.
    public ushort Word33EB { get => _memory.UInt16[Segment, 0x33EB]; set => _memory.UInt16[Segment, 0x33EB] = value; }

    /// DS:0x33ED, whatever DS holds at the access.
    public ushort Word33ED { get => _memory.UInt16[Segment, 0x33ED]; set => _memory.UInt16[Segment, 0x33ED] = value; }

    /// DS:0x33F1, whatever DS holds at the access.
    public ushort Word33F1 { get => _memory.UInt16[Segment, 0x33F1]; set => _memory.UInt16[Segment, 0x33F1] = value; }

    /// DS:0x33FF, whatever DS holds at the access.
    public ushort Word33FF { get => _memory.UInt16[Segment, 0x33FF]; set => _memory.UInt16[Segment, 0x33FF] = value; }

    /// DS:0x38E5, whatever DS holds at the access.
    public ushort Word38E5 { get => _memory.UInt16[Segment, 0x38E5]; set => _memory.UInt16[Segment, 0x38E5] = value; }

    /// DS:0x391D, whatever DS holds at the access.
    public ushort Word391D { get => _memory.UInt16[Segment, 0x391D]; set => _memory.UInt16[Segment, 0x391D] = value; }

    /// DS:0x3925, whatever DS holds at the access.
    public ushort Word3925 { get => _memory.UInt16[Segment, 0x3925]; set => _memory.UInt16[Segment, 0x3925] = value; }

    /// DS:0x392D, whatever DS holds at the access.
    public ushort Word392D { get => _memory.UInt16[Segment, 0x392D]; set => _memory.UInt16[Segment, 0x392D] = value; }

    /// DS:0x3977, whatever DS holds at the access.
    public byte Byte3977 { get => _memory.UInt8[Segment, 0x3977]; set => _memory.UInt8[Segment, 0x3977] = value; }

    /// DS:0x3A98, whatever DS holds at the access.
    public ushort Word3A98 { get => _memory.UInt16[Segment, 0x3A98]; set => _memory.UInt16[Segment, 0x3A98] = value; }

    /// DS:0x3ACB, whatever DS holds at the access.
    public ushort Word3ACB { get => _memory.UInt16[Segment, 0x3ACB]; set => _memory.UInt16[Segment, 0x3ACB] = value; }

    /// DS:0x3ACD, whatever DS holds at the access.
    public ushort Word3ACD { get => _memory.UInt16[Segment, 0x3ACD]; set => _memory.UInt16[Segment, 0x3ACD] = value; }

    /// DS:0x3ACF, whatever DS holds at the access.
    public ushort Word3ACF { get => _memory.UInt16[Segment, 0x3ACF]; set => _memory.UInt16[Segment, 0x3ACF] = value; }

    /// DS:0x3AD1, whatever DS holds at the access.
    public ushort Word3AD1 { get => _memory.UInt16[Segment, 0x3AD1]; set => _memory.UInt16[Segment, 0x3AD1] = value; }

    /// DS:0x3BF0, whatever DS holds at the access.
    public ushort Word3BF0 { get => _memory.UInt16[Segment, 0x3BF0]; set => _memory.UInt16[Segment, 0x3BF0] = value; }

    /// DS:0x3C10, whatever DS holds at the access.
    public byte Byte3C10 { get => _memory.UInt8[Segment, 0x3C10]; set => _memory.UInt8[Segment, 0x3C10] = value; }

    /// DS:0x3C10, whatever DS holds at the access.
    public ushort Word3C10 { get => _memory.UInt16[Segment, 0x3C10]; set => _memory.UInt16[Segment, 0x3C10] = value; }

    /// DS:0x3C11, whatever DS holds at the access.
    public byte Byte3C11 { get => _memory.UInt8[Segment, 0x3C11]; set => _memory.UInt8[Segment, 0x3C11] = value; }

    /// DS:0x3C12, whatever DS holds at the access.
    public ushort Word3C12 { get => _memory.UInt16[Segment, 0x3C12]; set => _memory.UInt16[Segment, 0x3C12] = value; }

    /// DS:0x3E0C, whatever DS holds at the access.
    public ushort Word3E0C { get => _memory.UInt16[Segment, 0x3E0C]; set => _memory.UInt16[Segment, 0x3E0C] = value; }

    /// DS:0x3E0E, whatever DS holds at the access.
    public ushort Word3E0E { get => _memory.UInt16[Segment, 0x3E0E]; set => _memory.UInt16[Segment, 0x3E0E] = value; }

    /// DS:0x3E81, whatever DS holds at the access.
    public ushort Word3E81 { get => _memory.UInt16[Segment, 0x3E81]; set => _memory.UInt16[Segment, 0x3E81] = value; }

    /// DS:0x3EBF, whatever DS holds at the access.
    public byte Byte3EBF { get => _memory.UInt8[Segment, 0x3EBF]; set => _memory.UInt8[Segment, 0x3EBF] = value; }

    /// DS:0x3EC0, whatever DS holds at the access.
    public byte Byte3EC0 { get => _memory.UInt8[Segment, 0x3EC0]; set => _memory.UInt8[Segment, 0x3EC0] = value; }

    /// DS:0x43DC, whatever DS holds at the access.
    public byte Byte43DC { get => _memory.UInt8[Segment, 0x43DC]; set => _memory.UInt8[Segment, 0x43DC] = value; }

    /// DS:0x43F0, whatever DS holds at the access.
    public ushort Word43F0 { get => _memory.UInt16[Segment, 0x43F0]; set => _memory.UInt16[Segment, 0x43F0] = value; }

    /// DS:0x4404, whatever DS holds at the access.
    public ushort Word4404 { get => _memory.UInt16[Segment, 0x4404]; set => _memory.UInt16[Segment, 0x4404] = value; }

    /// DS:0x4406, whatever DS holds at the access.
    public ushort Word4406 { get => _memory.UInt16[Segment, 0x4406]; set => _memory.UInt16[Segment, 0x4406] = value; }

    /// DS:0x4408, whatever DS holds at the access.
    public ushort Word4408 { get => _memory.UInt16[Segment, 0x4408]; set => _memory.UInt16[Segment, 0x4408] = value; }

    /// DS:0x440A, whatever DS holds at the access.
    public ushort Word440A { get => _memory.UInt16[Segment, 0x440A]; set => _memory.UInt16[Segment, 0x440A] = value; }

    /// DS:0x440C, whatever DS holds at the access.
    public ushort Word440C { get => _memory.UInt16[Segment, 0x440C]; set => _memory.UInt16[Segment, 0x440C] = value; }

    /// DS:0x440E, whatever DS holds at the access.
    public ushort Word440E { get => _memory.UInt16[Segment, 0x440E]; set => _memory.UInt16[Segment, 0x440E] = value; }

    /// DS:0x4424, whatever DS holds at the access.
    public ushort Word4424 { get => _memory.UInt16[Segment, 0x4424]; set => _memory.UInt16[Segment, 0x4424] = value; }

    /// DS:0x4426, whatever DS holds at the access.
    public ushort Word4426 { get => _memory.UInt16[Segment, 0x4426]; set => _memory.UInt16[Segment, 0x4426] = value; }

    /// DS:0x4428, whatever DS holds at the access.
    public ushort Word4428 { get => _memory.UInt16[Segment, 0x4428]; set => _memory.UInt16[Segment, 0x4428] = value; }

    /// DS:0x442A, whatever DS holds at the access.
    public ushort Word442A { get => _memory.UInt16[Segment, 0x442A]; set => _memory.UInt16[Segment, 0x442A] = value; }

    /// DS:0x442C, whatever DS holds at the access.
    public ushort Word442C { get => _memory.UInt16[Segment, 0x442C]; set => _memory.UInt16[Segment, 0x442C] = value; }

    /// DS:0x442E, whatever DS holds at the access.
    public ushort Word442E { get => _memory.UInt16[Segment, 0x442E]; set => _memory.UInt16[Segment, 0x442E] = value; }

    /// DS:0x4450, whatever DS holds at the access.
    public ushort Word4450 { get => _memory.UInt16[Segment, 0x4450]; set => _memory.UInt16[Segment, 0x4450] = value; }

    /// DS:0x4452, whatever DS holds at the access.
    public ushort Word4452 { get => _memory.UInt16[Segment, 0x4452]; set => _memory.UInt16[Segment, 0x4452] = value; }

    /// DS:0x4454, whatever DS holds at the access.
    public ushort Word4454 { get => _memory.UInt16[Segment, 0x4454]; set => _memory.UInt16[Segment, 0x4454] = value; }

    /// DS:0x4456, whatever DS holds at the access.
    public ushort Word4456 { get => _memory.UInt16[Segment, 0x4456]; set => _memory.UInt16[Segment, 0x4456] = value; }

    /// DS:0x4474, whatever DS holds at the access.
    public ushort Word4474 { get => _memory.UInt16[Segment, 0x4474]; set => _memory.UInt16[Segment, 0x4474] = value; }

    /// DS:0x4476, whatever DS holds at the access.
    public ushort Word4476 { get => _memory.UInt16[Segment, 0x4476]; set => _memory.UInt16[Segment, 0x4476] = value; }

    /// DS:0x4484, whatever DS holds at the access.
    public ushort Word4484 { get => _memory.UInt16[Segment, 0x4484]; set => _memory.UInt16[Segment, 0x4484] = value; }

    /// DS:0x4486, whatever DS holds at the access.
    public ushort Word4486 { get => _memory.UInt16[Segment, 0x4486]; set => _memory.UInt16[Segment, 0x4486] = value; }

    /// DS:0x4488, whatever DS holds at the access.
    public ushort Word4488 { get => _memory.UInt16[Segment, 0x4488]; set => _memory.UInt16[Segment, 0x4488] = value; }

    /// DS:0x448A, whatever DS holds at the access.
    public ushort Word448A { get => _memory.UInt16[Segment, 0x448A]; set => _memory.UInt16[Segment, 0x448A] = value; }

    /// DS:0x4494, whatever DS holds at the access.
    public ushort Word4494 { get => _memory.UInt16[Segment, 0x4494]; set => _memory.UInt16[Segment, 0x4494] = value; }

    /// DS:0x4496, whatever DS holds at the access.
    public ushort Word4496 { get => _memory.UInt16[Segment, 0x4496]; set => _memory.UInt16[Segment, 0x4496] = value; }

    /// DS:0x449C, whatever DS holds at the access.
    public ushort Word449C { get => _memory.UInt16[Segment, 0x449C]; set => _memory.UInt16[Segment, 0x449C] = value; }

    /// DS:0x449E, whatever DS holds at the access.
    public ushort Word449E { get => _memory.UInt16[Segment, 0x449E]; set => _memory.UInt16[Segment, 0x449E] = value; }

    /// DS:0x44A0, whatever DS holds at the access.
    public ushort Word44A0 { get => _memory.UInt16[Segment, 0x44A0]; set => _memory.UInt16[Segment, 0x44A0] = value; }

    /// DS:0x44A2, whatever DS holds at the access.
    public ushort Word44A2 { get => _memory.UInt16[Segment, 0x44A2]; set => _memory.UInt16[Segment, 0x44A2] = value; }

    /// DS:0x44A4, whatever DS holds at the access.
    public ushort Word44A4 { get => _memory.UInt16[Segment, 0x44A4]; set => _memory.UInt16[Segment, 0x44A4] = value; }

    /// DS:0x44A6, whatever DS holds at the access.
    public ushort Word44A6 { get => _memory.UInt16[Segment, 0x44A6]; set => _memory.UInt16[Segment, 0x44A6] = value; }

    /// DS:0x44A8, whatever DS holds at the access.
    public ushort Word44A8 { get => _memory.UInt16[Segment, 0x44A8]; set => _memory.UInt16[Segment, 0x44A8] = value; }

    /// DS:0x44AA, whatever DS holds at the access.
    public ushort Word44AA { get => _memory.UInt16[Segment, 0x44AA]; set => _memory.UInt16[Segment, 0x44AA] = value; }

    /// DS:0x44B0, whatever DS holds at the access.
    public ushort Word44B0 { get => _memory.UInt16[Segment, 0x44B0]; set => _memory.UInt16[Segment, 0x44B0] = value; }

    /// DS:0x44B2, whatever DS holds at the access.
    public ushort Word44B2 { get => _memory.UInt16[Segment, 0x44B2]; set => _memory.UInt16[Segment, 0x44B2] = value; }

    /// DS:0x44B4, whatever DS holds at the access.
    public ushort Word44B4 { get => _memory.UInt16[Segment, 0x44B4]; set => _memory.UInt16[Segment, 0x44B4] = value; }

    /// DS:0x44B6, whatever DS holds at the access.
    public ushort Word44B6 { get => _memory.UInt16[Segment, 0x44B6]; set => _memory.UInt16[Segment, 0x44B6] = value; }

    /// DS:0x44B8, whatever DS holds at the access.
    public ushort Word44B8 { get => _memory.UInt16[Segment, 0x44B8]; set => _memory.UInt16[Segment, 0x44B8] = value; }

    /// DS:0x44BA, whatever DS holds at the access.
    public ushort Word44BA { get => _memory.UInt16[Segment, 0x44BA]; set => _memory.UInt16[Segment, 0x44BA] = value; }

    /// DS:0x44BC, whatever DS holds at the access.
    public ushort Word44BC { get => _memory.UInt16[Segment, 0x44BC]; set => _memory.UInt16[Segment, 0x44BC] = value; }

    /// DS:0x44BE, whatever DS holds at the access.
    public ushort Word44BE { get => _memory.UInt16[Segment, 0x44BE]; set => _memory.UInt16[Segment, 0x44BE] = value; }

    /// DS:0x44C0, whatever DS holds at the access.
    public ushort Word44C0 { get => _memory.UInt16[Segment, 0x44C0]; set => _memory.UInt16[Segment, 0x44C0] = value; }

    /// DS:0x44C2, whatever DS holds at the access.
    public ushort Word44C2 { get => _memory.UInt16[Segment, 0x44C2]; set => _memory.UInt16[Segment, 0x44C2] = value; }

    /// DS:0x47C8, whatever DS holds at the access.
    public ushort Word47C8 { get => _memory.UInt16[Segment, 0x47C8]; set => _memory.UInt16[Segment, 0x47C8] = value; }

    /// DS:0x504A, whatever DS holds at the access.
    public ushort Word504A { get => _memory.UInt16[Segment, 0x504A]; set => _memory.UInt16[Segment, 0x504A] = value; }

    /// DS:0x5112, whatever DS holds at the access.
    public ushort Word5112 { get => _memory.UInt16[Segment, 0x5112]; set => _memory.UInt16[Segment, 0x5112] = value; }

    /// DS:0x51E0, whatever DS holds at the access.
    public byte Byte51E0 { get => _memory.UInt8[Segment, 0x51E0]; set => _memory.UInt8[Segment, 0x51E0] = value; }

    /// DS:0x51E1, whatever DS holds at the access.
    public byte Byte51E1 { get => _memory.UInt8[Segment, 0x51E1]; set => _memory.UInt8[Segment, 0x51E1] = value; }

    /// DS:0x51F2, whatever DS holds at the access.
    public byte Byte51F2 { get => _memory.UInt8[Segment, 0x51F2]; set => _memory.UInt8[Segment, 0x51F2] = value; }

    /// DS:0x52F1, whatever DS holds at the access.
    public ushort Word52F1 { get => _memory.UInt16[Segment, 0x52F1]; set => _memory.UInt16[Segment, 0x52F1] = value; }

    /// DS:0x52F4, whatever DS holds at the access.
    public byte Byte52F4 { get => _memory.UInt8[Segment, 0x52F4]; set => _memory.UInt8[Segment, 0x52F4] = value; }

    /// DS:0x5310, whatever DS holds at the access.
    public byte Byte5310 { get => _memory.UInt8[Segment, 0x5310]; set => _memory.UInt8[Segment, 0x5310] = value; }

    /// DS:0x5377, whatever DS holds at the access.
    public ushort Word5377 { get => _memory.UInt16[Segment, 0x5377]; set => _memory.UInt16[Segment, 0x5377] = value; }

    /// DS:0x5379, whatever DS holds at the access.
    public ushort Word5379 { get => _memory.UInt16[Segment, 0x5379]; set => _memory.UInt16[Segment, 0x5379] = value; }

    /// DS:0x537B, whatever DS holds at the access.
    public byte Byte537B { get => _memory.UInt8[Segment, 0x537B]; set => _memory.UInt8[Segment, 0x537B] = value; }

    /// DS:0x539D, whatever DS holds at the access.
    public ushort Word539D { get => _memory.UInt16[Segment, 0x539D]; set => _memory.UInt16[Segment, 0x539D] = value; }

    /// DS:0x53B1, whatever DS holds at the access.
    public byte Byte53B1 { get => _memory.UInt8[Segment, 0x53B1]; set => _memory.UInt8[Segment, 0x53B1] = value; }

    /// DS:0x53B2, whatever DS holds at the access.
    public byte Byte53B2 { get => _memory.UInt8[Segment, 0x53B2]; set => _memory.UInt8[Segment, 0x53B2] = value; }

    /// DS:0x53B4, whatever DS holds at the access.
    public ushort Word53B4 { get => _memory.UInt16[Segment, 0x53B4]; set => _memory.UInt16[Segment, 0x53B4] = value; }

    /// DS:0x53B8, whatever DS holds at the access.
    public ushort Word53B8 { get => _memory.UInt16[Segment, 0x53B8]; set => _memory.UInt16[Segment, 0x53B8] = value; }

    /// DS:0x53BA, whatever DS holds at the access.
    public byte Byte53BA { get => _memory.UInt8[Segment, 0x53BA]; set => _memory.UInt8[Segment, 0x53BA] = value; }

    /// DS:0x53BB, whatever DS holds at the access.
    public byte Byte53BB { get => _memory.UInt8[Segment, 0x53BB]; set => _memory.UInt8[Segment, 0x53BB] = value; }

    /// DS:0x53BE, whatever DS holds at the access.
    public ushort Word53BE { get => _memory.UInt16[Segment, 0x53BE]; set => _memory.UInt16[Segment, 0x53BE] = value; }

    /// DS:0x53CA, whatever DS holds at the access.
    public byte Byte53CA { get => _memory.UInt8[Segment, 0x53CA]; set => _memory.UInt8[Segment, 0x53CA] = value; }

    /// DS:0x53DC, whatever DS holds at the access.
    public ushort Word53DC { get => _memory.UInt16[Segment, 0x53DC]; set => _memory.UInt16[Segment, 0x53DC] = value; }

    /// DS:0x53DE, whatever DS holds at the access.
    public ushort Word53DE { get => _memory.UInt16[Segment, 0x53DE]; set => _memory.UInt16[Segment, 0x53DE] = value; }

    /// DS:0x53E0, whatever DS holds at the access.
    public ushort Word53E0 { get => _memory.UInt16[Segment, 0x53E0]; set => _memory.UInt16[Segment, 0x53E0] = value; }

    /// DS:0x53E2, whatever DS holds at the access.
    public byte Byte53E2 { get => _memory.UInt8[Segment, 0x53E2]; set => _memory.UInt8[Segment, 0x53E2] = value; }

    /// DS:0x53E2, whatever DS holds at the access.
    public ushort Word53E2 { get => _memory.UInt16[Segment, 0x53E2]; set => _memory.UInt16[Segment, 0x53E2] = value; }

    /// DS:0x53E4, whatever DS holds at the access.
    public ushort Word53E4 { get => _memory.UInt16[Segment, 0x53E4]; set => _memory.UInt16[Segment, 0x53E4] = value; }

    /// DS:0x53E6, whatever DS holds at the access.
    public byte Byte53E6 { get => _memory.UInt8[Segment, 0x53E6]; set => _memory.UInt8[Segment, 0x53E6] = value; }

    /// DS:0x53EA, whatever DS holds at the access.
    public byte Byte53EA { get => _memory.UInt8[Segment, 0x53EA]; set => _memory.UInt8[Segment, 0x53EA] = value; }

    /// DS:0x53EC, whatever DS holds at the access.
    public ushort Word53EC { get => _memory.UInt16[Segment, 0x53EC]; set => _memory.UInt16[Segment, 0x53EC] = value; }

    /// DS:0x53EE, whatever DS holds at the access.
    public ushort Word53EE { get => _memory.UInt16[Segment, 0x53EE]; set => _memory.UInt16[Segment, 0x53EE] = value; }

    /// DS:0x53F0, whatever DS holds at the access.
    public ushort Word53F0 { get => _memory.UInt16[Segment, 0x53F0]; set => _memory.UInt16[Segment, 0x53F0] = value; }

    /// DS:0x53F8, whatever DS holds at the access.
    public ushort Word53F8 { get => _memory.UInt16[Segment, 0x53F8]; set => _memory.UInt16[Segment, 0x53F8] = value; }

    /// DS:0x53FE, whatever DS holds at the access.
    public ushort Word53FE { get => _memory.UInt16[Segment, 0x53FE]; set => _memory.UInt16[Segment, 0x53FE] = value; }

    /// DS:0x5402, whatever DS holds at the access.
    public byte Byte5402 { get => _memory.UInt8[Segment, 0x5402]; set => _memory.UInt8[Segment, 0x5402] = value; }

    /// DS:0x5402, whatever DS holds at the access.
    public ushort Word5402 { get => _memory.UInt16[Segment, 0x5402]; set => _memory.UInt16[Segment, 0x5402] = value; }

    /// DS:0x5405, whatever DS holds at the access.
    public ushort Word5405 { get => _memory.UInt16[Segment, 0x5405]; set => _memory.UInt16[Segment, 0x5405] = value; }

    /// DS:0x5407, whatever DS holds at the access.
    public ushort Word5407 { get => _memory.UInt16[Segment, 0x5407]; set => _memory.UInt16[Segment, 0x5407] = value; }

    /// DS:0x5409, whatever DS holds at the access.
    public ushort Word5409 { get => _memory.UInt16[Segment, 0x5409]; set => _memory.UInt16[Segment, 0x5409] = value; }

    /// DS:0x540D, whatever DS holds at the access.
    public ushort Word540D { get => _memory.UInt16[Segment, 0x540D]; set => _memory.UInt16[Segment, 0x540D] = value; }

    /// DS:0x540F, whatever DS holds at the access.
    public byte Byte540F { get => _memory.UInt8[Segment, 0x540F]; set => _memory.UInt8[Segment, 0x540F] = value; }

    /// DS:0x5410, whatever DS holds at the access.
    public byte Byte5410 { get => _memory.UInt8[Segment, 0x5410]; set => _memory.UInt8[Segment, 0x5410] = value; }

    /// DS:0x5411, whatever DS holds at the access.
    public ushort Word5411 { get => _memory.UInt16[Segment, 0x5411]; set => _memory.UInt16[Segment, 0x5411] = value; }

    /// DS:0x5413, whatever DS holds at the access.
    public ushort Word5413 { get => _memory.UInt16[Segment, 0x5413]; set => _memory.UInt16[Segment, 0x5413] = value; }

    /// DS:0x5415, whatever DS holds at the access.
    public byte Byte5415 { get => _memory.UInt8[Segment, 0x5415]; set => _memory.UInt8[Segment, 0x5415] = value; }

    /// DS:0x5416, whatever DS holds at the access.
    public byte Byte5416 { get => _memory.UInt8[Segment, 0x5416]; set => _memory.UInt8[Segment, 0x5416] = value; }

    /// DS:0x5417, whatever DS holds at the access.
    public ushort Word5417 { get => _memory.UInt16[Segment, 0x5417]; set => _memory.UInt16[Segment, 0x5417] = value; }

    /// DS:0x5419, whatever DS holds at the access.
    public ushort Word5419 { get => _memory.UInt16[Segment, 0x5419]; set => _memory.UInt16[Segment, 0x5419] = value; }

    /// DS:0x541B, whatever DS holds at the access.
    public ushort Word541B { get => _memory.UInt16[Segment, 0x541B]; set => _memory.UInt16[Segment, 0x541B] = value; }

    /// DS:0x541D, whatever DS holds at the access.
    public ushort Word541D { get => _memory.UInt16[Segment, 0x541D]; set => _memory.UInt16[Segment, 0x541D] = value; }

    /// DS:0x541F, whatever DS holds at the access.
    public ushort Word541F { get => _memory.UInt16[Segment, 0x541F]; set => _memory.UInt16[Segment, 0x541F] = value; }

    /// DS:0x5423, whatever DS holds at the access.
    public ushort Word5423 { get => _memory.UInt16[Segment, 0x5423]; set => _memory.UInt16[Segment, 0x5423] = value; }

    /// DS:0x547D, whatever DS holds at the access.
    public ushort Word547D { get => _memory.UInt16[Segment, 0x547D]; set => _memory.UInt16[Segment, 0x547D] = value; }

    /// DS:0x5486, whatever DS holds at the access.
    public byte Byte5486 { get => _memory.UInt8[Segment, 0x5486]; set => _memory.UInt8[Segment, 0x5486] = value; }

    /// DS:0x54A7, whatever DS holds at the access.
    public byte Byte54A7 { get => _memory.UInt8[Segment, 0x54A7]; set => _memory.UInt8[Segment, 0x54A7] = value; }

    /// DS:0x54A8, whatever DS holds at the access.
    public byte Byte54A8 { get => _memory.UInt8[Segment, 0x54A8]; set => _memory.UInt8[Segment, 0x54A8] = value; }

    /// DS:0x54A9, whatever DS holds at the access.
    public ushort Word54A9 { get => _memory.UInt16[Segment, 0x54A9]; set => _memory.UInt16[Segment, 0x54A9] = value; }

    /// DS:0x54AC, whatever DS holds at the access.
    public ushort Word54AC { get => _memory.UInt16[Segment, 0x54AC]; set => _memory.UInt16[Segment, 0x54AC] = value; }

    /// DS:0x54AE, whatever DS holds at the access.
    public ushort Word54AE { get => _memory.UInt16[Segment, 0x54AE]; set => _memory.UInt16[Segment, 0x54AE] = value; }

    /// DS:0x54B0, whatever DS holds at the access.
    public ushort Word54B0 { get => _memory.UInt16[Segment, 0x54B0]; set => _memory.UInt16[Segment, 0x54B0] = value; }

    /// DS:0x54B2, whatever DS holds at the access.
    public ushort Word54B2 { get => _memory.UInt16[Segment, 0x54B2]; set => _memory.UInt16[Segment, 0x54B2] = value; }

    /// DS:0x54B4, whatever DS holds at the access.
    public ushort Word54B4 { get => _memory.UInt16[Segment, 0x54B4]; set => _memory.UInt16[Segment, 0x54B4] = value; }

    /// DS:0x54B6, whatever DS holds at the access.
    public byte Byte54B6 { get => _memory.UInt8[Segment, 0x54B6]; set => _memory.UInt8[Segment, 0x54B6] = value; }

    /// DS:0x54B7, whatever DS holds at the access.
    public byte Byte54B7 { get => _memory.UInt8[Segment, 0x54B7]; set => _memory.UInt8[Segment, 0x54B7] = value; }

    /// DS:0x54B8, whatever DS holds at the access.
    public ushort Word54B8 { get => _memory.UInt16[Segment, 0x54B8]; set => _memory.UInt16[Segment, 0x54B8] = value; }

    /// DS:0x54BB, whatever DS holds at the access.
    public byte Byte54BB { get => _memory.UInt8[Segment, 0x54BB]; set => _memory.UInt8[Segment, 0x54BB] = value; }

    /// DS:0x54BC, whatever DS holds at the access.
    public byte Byte54BC { get => _memory.UInt8[Segment, 0x54BC]; set => _memory.UInt8[Segment, 0x54BC] = value; }

    /// DS:0x54BD, whatever DS holds at the access.
    public ushort Word54BD { get => _memory.UInt16[Segment, 0x54BD]; set => _memory.UInt16[Segment, 0x54BD] = value; }

    /// DS:0x54BF, whatever DS holds at the access.
    public ushort Word54BF { get => _memory.UInt16[Segment, 0x54BF]; set => _memory.UInt16[Segment, 0x54BF] = value; }

    /// DS:0x54C0, whatever DS holds at the access.
    public ushort Word54C0 { get => _memory.UInt16[Segment, 0x54C0]; set => _memory.UInt16[Segment, 0x54C0] = value; }

    /// DS:0x552B, whatever DS holds at the access.
    public byte Byte552B { get => _memory.UInt8[Segment, 0x552B]; set => _memory.UInt8[Segment, 0x552B] = value; }

    /// DS:0x552C, whatever DS holds at the access.
    public byte Byte552C { get => _memory.UInt8[Segment, 0x552C]; set => _memory.UInt8[Segment, 0x552C] = value; }

    /// DS:0x5E43, whatever DS holds at the access.
    public ushort Word5E43 { get => _memory.UInt16[Segment, 0x5E43]; set => _memory.UInt16[Segment, 0x5E43] = value; }

    /// DS:0x5E45, whatever DS holds at the access.
    public ushort Word5E45 { get => _memory.UInt16[Segment, 0x5E45]; set => _memory.UInt16[Segment, 0x5E45] = value; }

    /// DS:0x5E47, whatever DS holds at the access.
    public ushort Word5E47 { get => _memory.UInt16[Segment, 0x5E47]; set => _memory.UInt16[Segment, 0x5E47] = value; }

    /// DS:0x5E53, whatever DS holds at the access.
    public ushort Word5E53 { get => _memory.UInt16[Segment, 0x5E53]; set => _memory.UInt16[Segment, 0x5E53] = value; }

    /// DS:0x5E55, whatever DS holds at the access.
    public ushort Word5E55 { get => _memory.UInt16[Segment, 0x5E55]; set => _memory.UInt16[Segment, 0x5E55] = value; }

    /// DS:0x5E57, whatever DS holds at the access.
    public ushort Word5E57 { get => _memory.UInt16[Segment, 0x5E57]; set => _memory.UInt16[Segment, 0x5E57] = value; }

    /// DS:0x5E59, whatever DS holds at the access.
    public ushort Word5E59 { get => _memory.UInt16[Segment, 0x5E59]; set => _memory.UInt16[Segment, 0x5E59] = value; }

    /// DS:0x5E5B, whatever DS holds at the access.
    public ushort Word5E5B { get => _memory.UInt16[Segment, 0x5E5B]; set => _memory.UInt16[Segment, 0x5E5B] = value; }

    /// DS:0x5FD7, whatever DS holds at the access.
    public ushort Word5FD7 { get => _memory.UInt16[Segment, 0x5FD7]; set => _memory.UInt16[Segment, 0x5FD7] = value; }

    /// DS:0x5FD9, whatever DS holds at the access.
    public ushort Word5FD9 { get => _memory.UInt16[Segment, 0x5FD9]; set => _memory.UInt16[Segment, 0x5FD9] = value; }

    /// DS:0x5FDB, whatever DS holds at the access.
    public byte Byte5FDB { get => _memory.UInt8[Segment, 0x5FDB]; set => _memory.UInt8[Segment, 0x5FDB] = value; }

    /// DS:0x5FDC, whatever DS holds at the access.
    public ushort Word5FDC { get => _memory.UInt16[Segment, 0x5FDC]; set => _memory.UInt16[Segment, 0x5FDC] = value; }

    /// DS:0x5FDE, whatever DS holds at the access.
    public ushort Word5FDE { get => _memory.UInt16[Segment, 0x5FDE]; set => _memory.UInt16[Segment, 0x5FDE] = value; }

    /// DS:0x5FE0, whatever DS holds at the access.
    public byte Byte5FE0 { get => _memory.UInt8[Segment, 0x5FE0]; set => _memory.UInt8[Segment, 0x5FE0] = value; }

    /// DS:0x5FE1, whatever DS holds at the access.
    public byte Byte5FE1 { get => _memory.UInt8[Segment, 0x5FE1]; set => _memory.UInt8[Segment, 0x5FE1] = value; }

    /// DS:0x5FE2, whatever DS holds at the access.
    public byte Byte5FE2 { get => _memory.UInt8[Segment, 0x5FE2]; set => _memory.UInt8[Segment, 0x5FE2] = value; }

    /// DS:0x5FE3, whatever DS holds at the access.
    public byte Byte5FE3 { get => _memory.UInt8[Segment, 0x5FE3]; set => _memory.UInt8[Segment, 0x5FE3] = value; }

    /// DS:0x5FE4, whatever DS holds at the access.
    public ushort Word5FE4 { get => _memory.UInt16[Segment, 0x5FE4]; set => _memory.UInt16[Segment, 0x5FE4] = value; }

    /// DS:0x5FE6, whatever DS holds at the access.
    public ushort Word5FE6 { get => _memory.UInt16[Segment, 0x5FE6]; set => _memory.UInt16[Segment, 0x5FE6] = value; }

    /// DS:0x5FE8, whatever DS holds at the access.
    public ushort Word5FE8 { get => _memory.UInt16[Segment, 0x5FE8]; set => _memory.UInt16[Segment, 0x5FE8] = value; }

    /// DS:0x5FEC, whatever DS holds at the access.
    public ushort Word5FEC { get => _memory.UInt16[Segment, 0x5FEC]; set => _memory.UInt16[Segment, 0x5FEC] = value; }

    /// DS:0x5FEE, whatever DS holds at the access.
    public ushort Word5FEE { get => _memory.UInt16[Segment, 0x5FEE]; set => _memory.UInt16[Segment, 0x5FEE] = value; }

    /// DS:0x5FF0, whatever DS holds at the access.
    public ushort Word5FF0 { get => _memory.UInt16[Segment, 0x5FF0]; set => _memory.UInt16[Segment, 0x5FF0] = value; }

    /// DS:0x5FF4, whatever DS holds at the access.
    public ushort Word5FF4 { get => _memory.UInt16[Segment, 0x5FF4]; set => _memory.UInt16[Segment, 0x5FF4] = value; }

    /// DS:0x5FF6, whatever DS holds at the access.
    public ushort Word5FF6 { get => _memory.UInt16[Segment, 0x5FF6]; set => _memory.UInt16[Segment, 0x5FF6] = value; }

    /// DS:0x5FFC, whatever DS holds at the access.
    public byte Byte5FFC { get => _memory.UInt8[Segment, 0x5FFC]; set => _memory.UInt8[Segment, 0x5FFC] = value; }

    /// DS:0x5FFF, whatever DS holds at the access.
    public ushort Word5FFF { get => _memory.UInt16[Segment, 0x5FFF]; set => _memory.UInt16[Segment, 0x5FFF] = value; }

    /// DS:0x6001, whatever DS holds at the access.
    public ushort Word6001 { get => _memory.UInt16[Segment, 0x6001]; set => _memory.UInt16[Segment, 0x6001] = value; }

    /// DS:0x6003, whatever DS holds at the access.
    public ushort Word6003 { get => _memory.UInt16[Segment, 0x6003]; set => _memory.UInt16[Segment, 0x6003] = value; }

    /// DS:0x6005, whatever DS holds at the access.
    public ushort Word6005 { get => _memory.UInt16[Segment, 0x6005]; set => _memory.UInt16[Segment, 0x6005] = value; }

    /// DS:0x6007, whatever DS holds at the access.
    public ushort Word6007 { get => _memory.UInt16[Segment, 0x6007]; set => _memory.UInt16[Segment, 0x6007] = value; }

    /// DS:0x6009, whatever DS holds at the access.
    public ushort Word6009 { get => _memory.UInt16[Segment, 0x6009]; set => _memory.UInt16[Segment, 0x6009] = value; }

    /// DS:0x600B, whatever DS holds at the access.
    public ushort Word600B { get => _memory.UInt16[Segment, 0x600B]; set => _memory.UInt16[Segment, 0x600B] = value; }

    /// DS:0x600D, whatever DS holds at the access.
    public ushort Word600D { get => _memory.UInt16[Segment, 0x600D]; set => _memory.UInt16[Segment, 0x600D] = value; }

    /// DS:0x600F, whatever DS holds at the access.
    public byte Byte600F { get => _memory.UInt8[Segment, 0x600F]; set => _memory.UInt8[Segment, 0x600F] = value; }

    /// DS:0x6010, whatever DS holds at the access.
    public byte Byte6010 { get => _memory.UInt8[Segment, 0x6010]; set => _memory.UInt8[Segment, 0x6010] = value; }

    /// DS:0x6011, whatever DS holds at the access.
    public ushort Word6011 { get => _memory.UInt16[Segment, 0x6011]; set => _memory.UInt16[Segment, 0x6011] = value; }

    /// DS:0x602F, whatever DS holds at the access.
    public ushort Word602F { get => _memory.UInt16[Segment, 0x602F]; set => _memory.UInt16[Segment, 0x602F] = value; }

    /// DS:0x6031, whatever DS holds at the access.
    public ushort Word6031 { get => _memory.UInt16[Segment, 0x6031]; set => _memory.UInt16[Segment, 0x6031] = value; }

    /// DS:0x6033, whatever DS holds at the access.
    public ushort Word6033 { get => _memory.UInt16[Segment, 0x6033]; set => _memory.UInt16[Segment, 0x6033] = value; }

    /// DS:0x60AF, whatever DS holds at the access.
    public byte Byte60AF { get => _memory.UInt8[Segment, 0x60AF]; set => _memory.UInt8[Segment, 0x60AF] = value; }

    /// DS:0x60B0, whatever DS holds at the access.
    public byte Byte60B0 { get => _memory.UInt8[Segment, 0x60B0]; set => _memory.UInt8[Segment, 0x60B0] = value; }

    /// DS:0x60C7, whatever DS holds at the access.
    public ushort Word60C7 { get => _memory.UInt16[Segment, 0x60C7]; set => _memory.UInt16[Segment, 0x60C7] = value; }

    /// DS:0x60C9, whatever DS holds at the access.
    public ushort Word60C9 { get => _memory.UInt16[Segment, 0x60C9]; set => _memory.UInt16[Segment, 0x60C9] = value; }

    /// DS:0x66F6, whatever DS holds at the access.
    public ushort Word66F6 { get => _memory.UInt16[Segment, 0x66F6]; set => _memory.UInt16[Segment, 0x66F6] = value; }

    /// DS:0x66F8, whatever DS holds at the access.
    public ushort Word66F8 { get => _memory.UInt16[Segment, 0x66F8]; set => _memory.UInt16[Segment, 0x66F8] = value; }

    /// DS:0x66FA, whatever DS holds at the access.
    public ushort Word66FA { get => _memory.UInt16[Segment, 0x66FA]; set => _memory.UInt16[Segment, 0x66FA] = value; }

    /// DS:0x66FC, whatever DS holds at the access.
    public ushort Word66FC { get => _memory.UInt16[Segment, 0x66FC]; set => _memory.UInt16[Segment, 0x66FC] = value; }

    /// DS:0xACF5, whatever DS holds at the access.
    public ushort WordACF5 { get => _memory.UInt16[Segment, 0xACF5]; set => _memory.UInt16[Segment, 0xACF5] = value; }

    /// DS:0xACF7, whatever DS holds at the access.
    public byte ByteACF7 { get => _memory.UInt8[Segment, 0xACF7]; set => _memory.UInt8[Segment, 0xACF7] = value; }

    /// DS:0xACF8, whatever DS holds at the access.
    public ushort WordACF8 { get => _memory.UInt16[Segment, 0xACF8]; set => _memory.UInt16[Segment, 0xACF8] = value; }

    /// DS:0xACFA, whatever DS holds at the access.
    public ushort WordACFA { get => _memory.UInt16[Segment, 0xACFA]; set => _memory.UInt16[Segment, 0xACFA] = value; }

    /// DS:0xC416, whatever DS holds at the access.
    public ushort WordC416 { get => _memory.UInt16[Segment, 0xC416]; set => _memory.UInt16[Segment, 0xC416] = value; }

    /// DS:0xDE8A, whatever DS holds at the access.
    public ushort WordDE8A { get => _memory.UInt16[Segment, 0xDE8A]; set => _memory.UInt16[Segment, 0xDE8A] = value; }
}
