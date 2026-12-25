using Spice86.Core.Emulator.CPU.Registers;
using Spice86.Core.Emulator.Memory;
using Spice86.Core.Emulator.ReverseEngineer.DataStructure;

namespace Spice86.Generated;

public sealed class Segment0000Globals : MemoryBasedDataStructure {
    private readonly IMemory _memory;
    private readonly ushort Segment;

    public Segment0000Globals(IMemory memory, ushort programStartSegment) : base(memory, 0x0) {
        _memory = memory;
        Segment = 0x0000;
    }

    public ushort Word0020 { get => _memory.UInt16[Segment, 0x0020]; set => _memory.UInt16[Segment, 0x0020] = value; }

    public ushort Word046C { get => _memory.UInt16[Segment, 0x046C]; set => _memory.UInt16[Segment, 0x046C] = value; }
}
