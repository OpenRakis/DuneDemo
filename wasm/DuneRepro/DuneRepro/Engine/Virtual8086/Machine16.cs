// Minimal real-mode 8086 machine state for the faithful engine port.
//
// The demo runs as real-mode 8086 code in three segments (017E engine, 1CFC
// blitter, 209E music). Rather than re-deriving addressing per function, we
// model exactly what the Spice86 CFG-generated overrides (the porting
// ground truth, A43A6F7F…\spice86dumpCfgGeneratedOverrides\) operate on:
// a flat 1 MB memory addressed as segment:offset, 16-bit registers, the
// status flags the ported code reads/writes, and an I/O port bus.
//
// Ported routines transcribe the CFG override bodies operation-for-operation
// (see docs\re\1CFC.md and the override files); every method cites its
// target address, per repo convention.
namespace DuneRepro.Engine.Virtual8086;

using System;

/// <summary>16-bit general-purpose register set with byte-halves.</summary>
public sealed class Regs16
{
    public ushort AX, BX, CX, DX, SI, DI, BP, SP;

    public byte AL { get => (byte)(AX & 0xFF); set => AX = (ushort)((AX & 0xFF00) | value); }
    public byte AH { get => (byte)(AX >> 8); set => AX = (ushort)((AX & 0x00FF) | (value << 8)); }
    public byte BL { get => (byte)(BX & 0xFF); set => BX = (ushort)((BX & 0xFF00) | value); }
    public byte BH { get => (byte)(BX >> 8); set => BX = (ushort)((BX & 0x00FF) | (value << 8)); }
    public byte CL { get => (byte)(CX & 0xFF); set => CX = (ushort)((CX & 0xFF00) | value); }
    public byte CH { get => (byte)(CX >> 8); set => CX = (ushort)((CX & 0x00FF) | (value << 8)); }
    public byte DL { get => (byte)(DX & 0xFF); set => DX = (ushort)((DX & 0xFF00) | value); }
    public byte DH { get => (byte)(DX >> 8); set => DX = (ushort)((DX & 0x00FF) | (value << 8)); }
}

/// <summary>Flat real-mode machine: 1 MB memory, segment registers, flags,
/// port bus. Memory is the single source of truth — the demo's "globals"
/// (CsGlobals.Word0194 etc.) are simply data at segment offsets.</summary>
public sealed class Machine16
{
    public readonly byte[] Mem = new byte[1_000_000];
    public readonly Regs16 R = new();

    public ushort CS, DS, ES, SS;

    public bool CarryFlag, ZeroFlag, DirectionFlag, InterruptFlag = true;

    /// <summary>Port I/O bus. In/Out take a port number; unhandled ports are
    /// the demo's "unknown device" cases the original tolerated.</summary>
    public Func<ushort, byte>? PortIn;
    public Action<ushort, byte>? PortOut;

    private int Linear(ushort segment, int offset) => ((segment << 4) + offset) & 0xFFFFF;

    public byte Rd8(ushort segment, int offset) => Mem[Linear(segment, offset)];

    public void Wr8(ushort segment, int offset, byte value) => Mem[Linear(segment, offset)] = value;

    public ushort Rd16(ushort segment, int offset)
    {
        int l = Linear(segment, offset);
        return (ushort)(Mem[l] | (Mem[l + 1] << 8));
    }

    public void Wr16(ushort segment, int offset, ushort value)
    {
        int l = Linear(segment, offset);
        Mem[l] = (byte)value;
        Mem[l + 1] = (byte)(value >> 8);
    }

    public uint Rd32(ushort segment, int offset)
    {
        int l = Linear(segment, offset);
        return (uint)(Mem[l] | (Mem[l + 1] << 8) | (Mem[l + 2] << 16) | (Mem[l + 3] << 24));
    }

    public void Wr32(ushort segment, int offset, uint value)
    {
        int l = Linear(segment, offset);
        Mem[l] = (byte)value;
        Mem[l + 1] = (byte)(value >> 8);
        Mem[l + 2] = (byte)(value >> 16);
        Mem[l + 3] = (byte)(value >> 24);
    }

    /// <summary>SS:BP-based stack access used by frame locals (SsUInt16[BP]).</summary>
    public ushort SsRd16(int bpOffset) => Rd16(SS, bpOffset);

    public void Push16(ushort value)
    {
        R.SP = (ushort)(R.SP - 2);
        Wr16(SS, R.SP, value);
    }

    public ushort Pop16()
    {
        ushort value = Rd16(SS, R.SP);
        R.SP = (ushort)(R.SP + 2);
        return value;
    }

    public byte In8(ushort port) => PortIn?.Invoke(port) ?? 0;

    public void Out8(ushort port, byte value) => PortOut?.Invoke(port, value);

    // --- flag-setting ALU helpers, mirroring the Alu8/Alu16 helpers the CFG
    // overrides call (they set CF/ZF exactly as the 8086 would). ---

    /// <summary>SUB b1, b2: sets CF (borrow) and ZF.</summary>
    public byte Sub8(byte a, byte b)
    {
        byte r = (byte)(a - b);
        CarryFlag = a < b;
        ZeroFlag = r == 0;
        return r;
    }

    /// <summary>SUB word: sets CF (borrow) and ZF.</summary>
    public ushort Sub16(ushort a, ushort b)
    {
        ushort r = (ushort)(a - b);
        CarryFlag = a < b;
        ZeroFlag = r == 0;
        return r;
    }

    public ushort Add16(ushort a, ushort b)
    {
        uint r = (uint)a + b;
        CarryFlag = r > 0xFFFF;
        ZeroFlag = (ushort)r == 0;
        return (ushort)r;
    }

    /// <summary>ADC b1, b2 — adds with carry (used as `adc bl, 0`, i.e. +CF).</summary>
    public byte Adc8(byte a, byte b)
    {
        int carry = CarryFlag ? 1 : 0;
        int r = a + b + carry;
        CarryFlag = r > 0xFF;
        ZeroFlag = (byte)r == 0;
        return (byte)r;
    }

    /// <summary>16x16 multiply; returns (low, high).</summary>
    public static (ushort lo, ushort hi) Mul16(ushort a, ushort b)
    {
        uint p = (uint)a * b;
        return ((ushort)p, (ushort)(p >> 16));
    }

    /// <summary>Unsigned 16/8 division; returns (quotient, remainder).</summary>
    public static (ushort quotient, ushort remainder) Div8(ushort dividend, ushort divisor)
        => ((ushort)(dividend / divisor), (ushort)(dividend % divisor));
}