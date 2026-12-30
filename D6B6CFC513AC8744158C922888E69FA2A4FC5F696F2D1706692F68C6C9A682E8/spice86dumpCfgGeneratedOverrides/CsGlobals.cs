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

    /// CS:0x0100, whatever CS holds at the access.
    public ushort Word0100 { get => _memory.UInt16[Segment, 0x0100]; set => _memory.UInt16[Segment, 0x0100] = value; }

    /// CS:0x0102, whatever CS holds at the access.
    public ushort Word0102 { get => _memory.UInt16[Segment, 0x0102]; set => _memory.UInt16[Segment, 0x0102] = value; }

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

    /// CS:0x0BD8, whatever CS holds at the access.
    public ushort Word0BD8 { get => _memory.UInt16[Segment, 0x0BD8]; set => _memory.UInt16[Segment, 0x0BD8] = value; }

    /// CS:0x0BDF, whatever CS holds at the access.
    public byte Byte0BDF { get => _memory.UInt8[Segment, 0x0BDF]; set => _memory.UInt8[Segment, 0x0BDF] = value; }

    /// CS:0x0C72, whatever CS holds at the access.
    public ushort Word0C72 { get => _memory.UInt16[Segment, 0x0C72]; set => _memory.UInt16[Segment, 0x0C72] = value; }

    /// CS:0x0C79, whatever CS holds at the access.
    public byte Byte0C79 { get => _memory.UInt8[Segment, 0x0C79]; set => _memory.UInt8[Segment, 0x0C79] = value; }

    /// CS:0x0D1D, whatever CS holds at the access.
    public ushort Word0D1D { get => _memory.UInt16[Segment, 0x0D1D]; set => _memory.UInt16[Segment, 0x0D1D] = value; }

    /// CS:0x0D1F, whatever CS holds at the access.
    public ushort Word0D1F { get => _memory.UInt16[Segment, 0x0D1F]; set => _memory.UInt16[Segment, 0x0D1F] = value; }

    /// CS:0x0D7A, whatever CS holds at the access.
    public ushort Word0D7A { get => _memory.UInt16[Segment, 0x0D7A]; set => _memory.UInt16[Segment, 0x0D7A] = value; }

    /// CS:0x0DAF, whatever CS holds at the access.
    public byte Byte0DAF { get => _memory.UInt8[Segment, 0x0DAF]; set => _memory.UInt8[Segment, 0x0DAF] = value; }

    /// CS:0x0DC2, whatever CS holds at the access.
    public byte Byte0DC2 { get => _memory.UInt8[Segment, 0x0DC2]; set => _memory.UInt8[Segment, 0x0DC2] = value; }

    /// CS:0x0E6B, whatever CS holds at the access.
    public ushort Word0E6B { get => _memory.UInt16[Segment, 0x0E6B]; set => _memory.UInt16[Segment, 0x0E6B] = value; }

    /// CS:0x0E6D, whatever CS holds at the access.
    public ushort Word0E6D { get => _memory.UInt16[Segment, 0x0E6D]; set => _memory.UInt16[Segment, 0x0E6D] = value; }

    /// CS:0x0E6F, whatever CS holds at the access.
    public ushort Word0E6F { get => _memory.UInt16[Segment, 0x0E6F]; set => _memory.UInt16[Segment, 0x0E6F] = value; }

    /// CS:0x1312, whatever CS holds at the access.
    public ushort Word1312 { get => _memory.UInt16[Segment, 0x1312]; set => _memory.UInt16[Segment, 0x1312] = value; }

    /// CS:0x13C3, whatever CS holds at the access.
    public byte Byte13C3 { get => _memory.UInt8[Segment, 0x13C3]; set => _memory.UInt8[Segment, 0x13C3] = value; }

    /// CS:0x1430, whatever CS holds at the access.
    public byte Byte1430 { get => _memory.UInt8[Segment, 0x1430]; set => _memory.UInt8[Segment, 0x1430] = value; }

    /// CS:0x1432, whatever CS holds at the access.
    public ushort Word1432 { get => _memory.UInt16[Segment, 0x1432]; set => _memory.UInt16[Segment, 0x1432] = value; }

    /// CS:0x14FF, whatever CS holds at the access.
    public byte Byte14FF { get => _memory.UInt8[Segment, 0x14FF]; set => _memory.UInt8[Segment, 0x14FF] = value; }

    /// CS:0x20EF, whatever CS holds at the access.
    public ushort Word20EF { get => _memory.UInt16[Segment, 0x20EF]; set => _memory.UInt16[Segment, 0x20EF] = value; }

    /// CS:0x20F1, whatever CS holds at the access.
    public ushort Word20F1 { get => _memory.UInt16[Segment, 0x20F1]; set => _memory.UInt16[Segment, 0x20F1] = value; }

    /// CS:0x20F3, whatever CS holds at the access.
    public ushort Word20F3 { get => _memory.UInt16[Segment, 0x20F3]; set => _memory.UInt16[Segment, 0x20F3] = value; }

    /// CS:0x20F5, whatever CS holds at the access.
    public ushort Word20F5 { get => _memory.UInt16[Segment, 0x20F5]; set => _memory.UInt16[Segment, 0x20F5] = value; }

    /// CS:0x21D5, whatever CS holds at the access.
    public ushort Word21D5 { get => _memory.UInt16[Segment, 0x21D5]; set => _memory.UInt16[Segment, 0x21D5] = value; }

    /// CS:0x2366, whatever CS holds at the access.
    public ushort Word2366 { get => _memory.UInt16[Segment, 0x2366]; set => _memory.UInt16[Segment, 0x2366] = value; }

    /// CS:0x2368, whatever CS holds at the access.
    public ushort Word2368 { get => _memory.UInt16[Segment, 0x2368]; set => _memory.UInt16[Segment, 0x2368] = value; }

    /// CS:0x23E2, whatever CS holds at the access.
    public ushort Word23E2 { get => _memory.UInt16[Segment, 0x23E2]; set => _memory.UInt16[Segment, 0x23E2] = value; }

    /// CS:0x257C, whatever CS holds at the access.
    public byte Byte257C { get => _memory.UInt8[Segment, 0x257C]; set => _memory.UInt8[Segment, 0x257C] = value; }

    /// CS:0x30F8, whatever CS holds at the access.
    public ushort Word30F8 { get => _memory.UInt16[Segment, 0x30F8]; set => _memory.UInt16[Segment, 0x30F8] = value; }

    /// CS:0x30FC, whatever CS holds at the access.
    public ushort Word30FC { get => _memory.UInt16[Segment, 0x30FC]; set => _memory.UInt16[Segment, 0x30FC] = value; }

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

    /// CS:0xB94B, whatever CS holds at the access.
    public byte ByteB94B { get => _memory.UInt8[Segment, 0xB94B]; set => _memory.UInt8[Segment, 0xB94B] = value; }
}
