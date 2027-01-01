using Spice86.Core.Emulator.CPU.Registers;
using Spice86.Core.Emulator.Memory;
using Spice86.Core.Emulator.ReverseEngineer.DataStructure;

namespace Spice86.Generated;

public sealed class Segment0D48Globals : MemoryBasedDataStructure {
    private readonly IMemory _memory;
    private readonly ushort Segment;

    public Segment0D48Globals(IMemory memory, ushort programStartSegment) : base(memory, 0xD480) {
        _memory = memory;
        Segment = 0x0D48;
    }

    public ushort Word00CF { get => _memory.UInt16[Segment, 0x00CF]; set => _memory.UInt16[Segment, 0x00CF] = value; }

    public byte Byte00D3 { get => _memory.UInt8[Segment, 0x00D3]; set => _memory.UInt8[Segment, 0x00D3] = value; }

    public ushort Word143E { get => _memory.UInt16[Segment, 0x143E]; set => _memory.UInt16[Segment, 0x143E] = value; }

    public ushort Word3EBF { get => _memory.UInt16[Segment, 0x3EBF]; set => _memory.UInt16[Segment, 0x3EBF] = value; }

    public byte Byte3EC0 { get => _memory.UInt8[Segment, 0x3EC0]; set => _memory.UInt8[Segment, 0x3EC0] = value; }

    public ushort Word51E4 { get => _memory.UInt16[Segment, 0x51E4]; set => _memory.UInt16[Segment, 0x51E4] = value; }

    public byte Byte51E6 { get => _memory.UInt8[Segment, 0x51E6]; set => _memory.UInt8[Segment, 0x51E6] = value; }

    public byte Byte53BA { get => _memory.UInt8[Segment, 0x53BA]; set => _memory.UInt8[Segment, 0x53BA] = value; }

    public byte Byte54BA { get => _memory.UInt8[Segment, 0x54BA]; set => _memory.UInt8[Segment, 0x54BA] = value; }

    public ushort Word54BF { get => _memory.UInt16[Segment, 0x54BF]; set => _memory.UInt16[Segment, 0x54BF] = value; }

    public ushort Word54C1 { get => _memory.UInt16[Segment, 0x54C1]; set => _memory.UInt16[Segment, 0x54C1] = value; }

    public byte Byte54E1 { get => _memory.UInt8[Segment, 0x54E1]; set => _memory.UInt8[Segment, 0x54E1] = value; }

    public byte Byte54FC { get => _memory.UInt8[Segment, 0x54FC]; set => _memory.UInt8[Segment, 0x54FC] = value; }

    public byte Byte552B { get => _memory.UInt8[Segment, 0x552B]; set => _memory.UInt8[Segment, 0x552B] = value; }
}
