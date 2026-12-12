using Spice86.Core.Emulator.CPU.Registers;
using Spice86.Core.Emulator.Memory;
using Spice86.Core.Emulator.ReverseEngineer.DataStructure;

namespace Spice86.Generated;

public sealed class EsGlobals : MemoryBasedDataStructureWithEsBaseAddress {
    private readonly IMemory _memory;
    private readonly SegmentRegisters _segmentRegisters;

    private ushort Segment => _segmentRegisters.UInt16[(uint)SegmentRegisterIndex.EsIndex];

    public EsGlobals(IMemory memory, SegmentRegisters segmentRegisters) : base(memory, segmentRegisters) {
        _memory = memory;
        _segmentRegisters = segmentRegisters;
    }

    /// ES:0x0063, whatever ES holds at the access.
    public ushort Word0063 { get => _memory.UInt16[Segment, 0x0063]; set => _memory.UInt16[Segment, 0x0063] = value; }

    /// ES:0x01B3, whatever ES holds at the access.
    public byte Byte01B3 { get => _memory.UInt8[Segment, 0x01B3]; set => _memory.UInt8[Segment, 0x01B3] = value; }

    /// ES:0x33E9, whatever ES holds at the access.
    public ushort Word33E9 { get => _memory.UInt16[Segment, 0x33E9]; set => _memory.UInt16[Segment, 0x33E9] = value; }

    /// ES:0x5E53, whatever ES holds at the access.
    public ushort Word5E53 { get => _memory.UInt16[Segment, 0x5E53]; set => _memory.UInt16[Segment, 0x5E53] = value; }

    /// ES:0x6033, whatever ES holds at the access.
    public ushort Word6033 { get => _memory.UInt16[Segment, 0x6033]; set => _memory.UInt16[Segment, 0x6033] = value; }
}
