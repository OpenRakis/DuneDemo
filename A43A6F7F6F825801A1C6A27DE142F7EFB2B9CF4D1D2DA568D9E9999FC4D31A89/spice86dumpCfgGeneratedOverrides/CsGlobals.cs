using Spice86.Core.Emulator.CPU.Registers;
using Spice86.Core.Emulator.Memory;
using Spice86.Core.Emulator.ReverseEngineer.DataStructure;

namespace Spice86.Generated;

public sealed class CsGlobals : MemoryBasedDataStructureWithCsBaseAddress {
    private readonly IMemory _memory;
    private readonly SegmentRegisters _segmentRegisters;

    private ushort Segment => _segmentRegisters.UInt16[(uint)SegmentRegisterIndex.CsIndex];

    public CsGlobals(IMemory memory, SegmentRegisters segmentRegisters) : base(memory, segmentRegisters) {
        _memory = memory;
        _segmentRegisters = segmentRegisters;
    }

    /// CS:0x0008, whatever CS holds at the access.
    public ushort Word0008 { get => _memory.UInt16[Segment, 0x0008]; set => _memory.UInt16[Segment, 0x0008] = value; }

    /// CS:0x006D, whatever CS holds at the access.
    public ushort Word006D { get => _memory.UInt16[Segment, 0x006D]; set => _memory.UInt16[Segment, 0x006D] = value; }

    /// CS:0x006F, whatever CS holds at the access.
    public ushort Word006F { get => _memory.UInt16[Segment, 0x006F]; set => _memory.UInt16[Segment, 0x006F] = value; }

    /// CS:0x0079, whatever CS holds at the access.
    public ushort Word0079 { get => _memory.UInt16[Segment, 0x0079]; set => _memory.UInt16[Segment, 0x0079] = value; }

    /// CS:0x007B, whatever CS holds at the access.
    public ushort Word007B { get => _memory.UInt16[Segment, 0x007B]; set => _memory.UInt16[Segment, 0x007B] = value; }

    /// CS:0x0099, whatever CS holds at the access.
    public byte Byte0099 { get => _memory.UInt8[Segment, 0x0099]; set => _memory.UInt8[Segment, 0x0099] = value; }

    /// CS:0x00FB, whatever CS holds at the access.
    public ushort Word00FB { get => _memory.UInt16[Segment, 0x00FB]; set => _memory.UInt16[Segment, 0x00FB] = value; }

    /// CS:0x00FD, whatever CS holds at the access.
    public ushort Word00FD { get => _memory.UInt16[Segment, 0x00FD]; set => _memory.UInt16[Segment, 0x00FD] = value; }

    /// CS:0x018B, whatever CS holds at the access.
    public ushort Word018B { get => _memory.UInt16[Segment, 0x018B]; set => _memory.UInt16[Segment, 0x018B] = value; }

    /// CS:0x018D, whatever CS holds at the access.
    public ushort Word018D { get => _memory.UInt16[Segment, 0x018D]; set => _memory.UInt16[Segment, 0x018D] = value; }

    /// CS:0x018F, whatever CS holds at the access.
    public ushort Word018F { get => _memory.UInt16[Segment, 0x018F]; set => _memory.UInt16[Segment, 0x018F] = value; }

    /// CS:0x0191, whatever CS holds at the access.
    public byte Byte0191 { get => _memory.UInt8[Segment, 0x0191]; set => _memory.UInt8[Segment, 0x0191] = value; }

    /// CS:0x0192, whatever CS holds at the access.
    public ushort Word0192 { get => _memory.UInt16[Segment, 0x0192]; set => _memory.UInt16[Segment, 0x0192] = value; }

    /// CS:0x0193, whatever CS holds at the access.
    public byte Byte0193 { get => _memory.UInt8[Segment, 0x0193]; set => _memory.UInt8[Segment, 0x0193] = value; }

    /// CS:0x0194, whatever CS holds at the access.
    public ushort Word0194 { get => _memory.UInt16[Segment, 0x0194]; set => _memory.UInt16[Segment, 0x0194] = value; }

    /// CS:0x0196, whatever CS holds at the access.
    public byte Byte0196 { get => _memory.UInt8[Segment, 0x0196]; set => _memory.UInt8[Segment, 0x0196] = value; }

    /// CS:0x0197, whatever CS holds at the access.
    public byte Byte0197 { get => _memory.UInt8[Segment, 0x0197]; set => _memory.UInt8[Segment, 0x0197] = value; }

    /// CS:0x0198, whatever CS holds at the access.
    public ushort Word0198 { get => _memory.UInt16[Segment, 0x0198]; set => _memory.UInt16[Segment, 0x0198] = value; }

    /// CS:0x01B2, whatever CS holds at the access.
    public byte Byte01B2 { get => _memory.UInt8[Segment, 0x01B2]; set => _memory.UInt8[Segment, 0x01B2] = value; }

    /// CS:0x01B3, whatever CS holds at the access.
    public byte Byte01B3 { get => _memory.UInt8[Segment, 0x01B3]; set => _memory.UInt8[Segment, 0x01B3] = value; }

    /// CS:0x0BBD, whatever CS holds at the access.
    public ushort Word0BBD { get => _memory.UInt16[Segment, 0x0BBD]; set => _memory.UInt16[Segment, 0x0BBD] = value; }

    /// CS:0x0BC4, whatever CS holds at the access.
    public byte Byte0BC4 { get => _memory.UInt8[Segment, 0x0BC4]; set => _memory.UInt8[Segment, 0x0BC4] = value; }

    /// CS:0x0C48, whatever CS holds at the access.
    public ushort Word0C48 { get => _memory.UInt16[Segment, 0x0C48]; set => _memory.UInt16[Segment, 0x0C48] = value; }

    /// CS:0x0C4F, whatever CS holds at the access.
    public byte Byte0C4F { get => _memory.UInt8[Segment, 0x0C4F]; set => _memory.UInt8[Segment, 0x0C4F] = value; }

    /// CS:0x0CF3, whatever CS holds at the access.
    public ushort Word0CF3 { get => _memory.UInt16[Segment, 0x0CF3]; set => _memory.UInt16[Segment, 0x0CF3] = value; }

    /// CS:0x0CF5, whatever CS holds at the access.
    public ushort Word0CF5 { get => _memory.UInt16[Segment, 0x0CF5]; set => _memory.UInt16[Segment, 0x0CF5] = value; }

    /// CS:0x0D4F, whatever CS holds at the access.
    public ushort Word0D4F { get => _memory.UInt16[Segment, 0x0D4F]; set => _memory.UInt16[Segment, 0x0D4F] = value; }

    /// CS:0x0D7F, whatever CS holds at the access.
    public byte Byte0D7F { get => _memory.UInt8[Segment, 0x0D7F]; set => _memory.UInt8[Segment, 0x0D7F] = value; }

    /// CS:0x0D92, whatever CS holds at the access.
    public byte Byte0D92 { get => _memory.UInt8[Segment, 0x0D92]; set => _memory.UInt8[Segment, 0x0D92] = value; }

    /// CS:0x0E39, whatever CS holds at the access.
    public ushort Word0E39 { get => _memory.UInt16[Segment, 0x0E39]; set => _memory.UInt16[Segment, 0x0E39] = value; }

    /// CS:0x0E3B, whatever CS holds at the access.
    public ushort Word0E3B { get => _memory.UInt16[Segment, 0x0E3B]; set => _memory.UInt16[Segment, 0x0E3B] = value; }

    /// CS:0x0E3D, whatever CS holds at the access.
    public ushort Word0E3D { get => _memory.UInt16[Segment, 0x0E3D]; set => _memory.UInt16[Segment, 0x0E3D] = value; }

    /// CS:0x12BD, whatever CS holds at the access.
    public ushort Word12BD { get => _memory.UInt16[Segment, 0x12BD]; set => _memory.UInt16[Segment, 0x12BD] = value; }

    /// CS:0x1356, whatever CS holds at the access.
    public byte Byte1356 { get => _memory.UInt8[Segment, 0x1356]; set => _memory.UInt8[Segment, 0x1356] = value; }

    /// CS:0x13B4, whatever CS holds at the access.
    public byte Byte13B4 { get => _memory.UInt8[Segment, 0x13B4]; set => _memory.UInt8[Segment, 0x13B4] = value; }

    /// CS:0x13B6, whatever CS holds at the access.
    public ushort Word13B6 { get => _memory.UInt16[Segment, 0x13B6]; set => _memory.UInt16[Segment, 0x13B6] = value; }

    /// CS:0x146B, whatever CS holds at the access.
    public byte Byte146B { get => _memory.UInt8[Segment, 0x146B]; set => _memory.UInt8[Segment, 0x146B] = value; }

    /// CS:0x2097, whatever CS holds at the access.
    public ushort Word2097 { get => _memory.UInt16[Segment, 0x2097]; set => _memory.UInt16[Segment, 0x2097] = value; }

    /// CS:0x2099, whatever CS holds at the access.
    public ushort Word2099 { get => _memory.UInt16[Segment, 0x2099]; set => _memory.UInt16[Segment, 0x2099] = value; }

    /// CS:0x209B, whatever CS holds at the access.
    public ushort Word209B { get => _memory.UInt16[Segment, 0x209B]; set => _memory.UInt16[Segment, 0x209B] = value; }

    /// CS:0x209D, whatever CS holds at the access.
    public ushort Word209D { get => _memory.UInt16[Segment, 0x209D]; set => _memory.UInt16[Segment, 0x209D] = value; }

    /// CS:0x217D, whatever CS holds at the access.
    public ushort Word217D { get => _memory.UInt16[Segment, 0x217D]; set => _memory.UInt16[Segment, 0x217D] = value; }

    /// CS:0x230F, whatever CS holds at the access.
    public ushort Word230F { get => _memory.UInt16[Segment, 0x230F]; set => _memory.UInt16[Segment, 0x230F] = value; }

    /// CS:0x2311, whatever CS holds at the access.
    public ushort Word2311 { get => _memory.UInt16[Segment, 0x2311]; set => _memory.UInt16[Segment, 0x2311] = value; }

    /// CS:0x238B, whatever CS holds at the access.
    public ushort Word238B { get => _memory.UInt16[Segment, 0x238B]; set => _memory.UInt16[Segment, 0x238B] = value; }

    /// CS:0x252D, whatever CS holds at the access.
    public byte Byte252D { get => _memory.UInt8[Segment, 0x252D]; set => _memory.UInt8[Segment, 0x252D] = value; }

    /// CS:0x30BC, whatever CS holds at the access.
    public ushort Word30BC { get => _memory.UInt16[Segment, 0x30BC]; set => _memory.UInt16[Segment, 0x30BC] = value; }

    /// CS:0x30C0, whatever CS holds at the access.
    public ushort Word30C0 { get => _memory.UInt16[Segment, 0x30C0]; set => _memory.UInt16[Segment, 0x30C0] = value; }

    /// CS:0x94A5, whatever CS holds at the access.
    public byte Byte94A5 { get => _memory.UInt8[Segment, 0x94A5]; set => _memory.UInt8[Segment, 0x94A5] = value; }

    /// CS:0x957F, whatever CS holds at the access.
    public byte Byte957F { get => _memory.UInt8[Segment, 0x957F]; set => _memory.UInt8[Segment, 0x957F] = value; }

    /// CS:0xACF1, whatever CS holds at the access.
    public ushort WordACF1 { get => _memory.UInt16[Segment, 0xACF1]; set => _memory.UInt16[Segment, 0xACF1] = value; }

    /// CS:0xACF3, whatever CS holds at the access.
    public ushort WordACF3 { get => _memory.UInt16[Segment, 0xACF3]; set => _memory.UInt16[Segment, 0xACF3] = value; }

    /// CS:0xB29F, whatever CS holds at the access.
    public ushort WordB29F { get => _memory.UInt16[Segment, 0xB29F]; set => _memory.UInt16[Segment, 0xB29F] = value; }

    /// CS:0xB2A1, whatever CS holds at the access.
    public byte ByteB2A1 { get => _memory.UInt8[Segment, 0xB2A1]; set => _memory.UInt8[Segment, 0xB2A1] = value; }

    /// CS:0xB435, whatever CS holds at the access.
    public ushort WordB435 { get => _memory.UInt16[Segment, 0xB435]; set => _memory.UInt16[Segment, 0xB435] = value; }

    /// CS:0xB437, whatever CS holds at the access.
    public ushort WordB437 { get => _memory.UInt16[Segment, 0xB437]; set => _memory.UInt16[Segment, 0xB437] = value; }

    /// CS:0xB439, whatever CS holds at the access.
    public ushort WordB439 { get => _memory.UInt16[Segment, 0xB439]; set => _memory.UInt16[Segment, 0xB439] = value; }

    /// CS:0xB43B, whatever CS holds at the access.
    public ushort WordB43B { get => _memory.UInt16[Segment, 0xB43B]; set => _memory.UInt16[Segment, 0xB43B] = value; }

    /// CS:0xB6B5, whatever CS holds at the access.
    public ushort WordB6B5 { get => _memory.UInt16[Segment, 0xB6B5]; set => _memory.UInt16[Segment, 0xB6B5] = value; }

    /// CS:0xB6B7, whatever CS holds at the access.
    public ushort WordB6B7 { get => _memory.UInt16[Segment, 0xB6B7]; set => _memory.UInt16[Segment, 0xB6B7] = value; }

    /// CS:0xB6B9, whatever CS holds at the access.
    public ushort WordB6B9 { get => _memory.UInt16[Segment, 0xB6B9]; set => _memory.UInt16[Segment, 0xB6B9] = value; }

    /// CS:0xB7FE, whatever CS holds at the access.
    public ushort WordB7FE { get => _memory.UInt16[Segment, 0xB7FE]; set => _memory.UInt16[Segment, 0xB7FE] = value; }

    /// CS:0xB94B, whatever CS holds at the access.
    public byte ByteB94B { get => _memory.UInt8[Segment, 0xB94B]; set => _memory.UInt8[Segment, 0xB94B] = value; }
}
