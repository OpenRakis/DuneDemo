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
    public bool SignFlag, OverflowFlag, AuxiliaryFlag, ParityFlag;

    /// <summary>The complete flags register as the CFG dump models it
    /// (Stack.Push16(FlagRegister16) / restore). Bit layout matches the 8086:
    /// CF=0, PF=2, AF=4, ZF=6, SF=7, IF=9, DF=10, OF=11 (bits 1/3 reserved).</summary>
    public ushort FlagRegister16
    {
        get => (ushort)((CarryFlag ? 1 : 0) | (ParityFlag ? 4 : 0) |
                        (AuxiliaryFlag ? 0x10 : 0) | (ZeroFlag ? 0x40 : 0) |
                        (SignFlag ? 0x80 : 0) | (InterruptFlag ? 0x200 : 0) |
                        (DirectionFlag ? 0x400 : 0) | (OverflowFlag ? 0x800 : 0));
        set
        {
            CarryFlag = (value & 0x001) != 0;
            ParityFlag = (value & 0x004) != 0;
            AuxiliaryFlag = (value & 0x010) != 0;
            ZeroFlag = (value & 0x040) != 0;
            SignFlag = (value & 0x080) != 0;
            InterruptFlag = (value & 0x200) != 0;
            DirectionFlag = (value & 0x400) != 0;
            OverflowFlag = (value & 0x800) != 0;
        }
    }

    private static bool Parity(byte v)
    {
        // Even parity of the low byte (bits 0-7), as the 8086 PF flag.
        v = (byte)(v ^ (v >> 4));
        v = (byte)(v ^ (v >> 2));
        v = (byte)(v ^ (v >> 1));
        return (v & 1) == 0;
    }

    /// <summary>Port I/O bus. In/Out take a port number; unhandled ports are
    /// the demo's "unknown device" cases the original tolerated.</summary>
    public Func<ushort, byte>? PortIn;
    public Action<ushort, byte>? PortOut;

    /// <summary>Software-interrupt seam. The demo's blitter issues `int 10h`
    /// (video: AX=0x13 set mode 13h), `int 16h` (keyboard poll) and `int 33h`
    /// (mouse). Ported code calls <see cref="Int"/>; the host installs a handler
    /// that dispatches on the vector and reads register state (AX etc.) for the
    /// function code. Null handler = the interrupt is a no-op (matches an
    /// unimplemented BIOS vector on a bare board).</summary>
    public Action<byte>? SoftwareInterrupt;

    /// <summary>Raises a software interrupt (guest `int vector`). The handler
    /// observes/updates register state the same way a real INT would from the
    /// guest's perspective (AX, flags, etc. are already set by the caller).</summary>
    public void Int(byte vector) => SoftwareInterrupt?.Invoke(vector);

    /// <summary>Optional physical-address hooks for window aliasing (e.g.
    /// mapping the VGA framebuffer at physical 0xA0000 into managed state).
    /// phys is always in [0, 0xFFFFF). Null hooks mean plain Mem.</summary>
    public Func<int, byte>? PhysReadHook;
    public Action<int, byte>? PhysWriteHook;

    private byte PhysRead(int phys)
    {
        var h = PhysReadHook;
        return h != null ? h(phys) : Mem[phys];
    }

    private void PhysWrite(int phys, byte value)
    {
        var h = PhysWriteHook;
        if (h != null) h(phys, value);
        else Mem[phys] = value;
    }

    private int Linear(ushort segment, int offset) => ((segment << 4) + (offset & 0xFFFF)) & 0xFFFFF;

    public byte Rd8(ushort segment, int offset) => PhysRead(Linear(segment, offset));

    public void Wr8(ushort segment, int offset, byte value) => PhysWrite(Linear(segment, offset), value);

    public ushort Rd16(ushort segment, int offset)
    {
        int l = Linear(segment, offset);
        return (ushort)(PhysRead(l) | (PhysRead(l + 1) << 8));
    }

    public void Wr16(ushort segment, int offset, ushort value)
    {
        int l = Linear(segment, offset);
        PhysWrite(l, (byte)value);
        PhysWrite(l + 1, (byte)(value >> 8));
    }

    public uint Rd32(ushort segment, int offset)
    {
        int l = Linear(segment, offset);
        return (uint)(PhysRead(l) | (PhysRead(l + 1) << 8) | (PhysRead(l + 2) << 16) | (PhysRead(l + 3) << 24));
    }

    public void Wr32(ushort segment, int offset, uint value)
    {
        int l = Linear(segment, offset);
        PhysWrite(l, (byte)value);
        PhysWrite(l + 1, (byte)(value >> 8));
        PhysWrite(l + 2, (byte)(value >> 16));
        PhysWrite(l + 3, (byte)(value >> 24));
    }

    /// <summary>SS:BP-based stack access used by frame locals (SsUInt16[BP]).</summary>
    public ushort SsRd16(int bpOffset) => Rd16(SS, bpOffset);
    public void SsWr16(int bpOffset, ushort value) => Wr16(SS, bpOffset, value);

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

    // --- absolute (linear physical address) accessors: the CFG dump emits
    // these for code/data the assembler resolved to fixed linear addresses
    // (e.g. UInt16[0x0001E376]); they bypass segment registers. ---

    public byte LinRd8(int phys) => PhysRead(phys);

    public void LinWr8(int phys, byte value) => PhysWrite(phys, value);

    public ushort LinRd16(int phys) => (ushort)(PhysRead(phys) | (PhysRead(phys + 1) << 8));

    public void LinWr16(int phys, ushort value)
    {
        PhysWrite(phys, (byte)value);
        PhysWrite(phys + 1, (byte)(value >> 8));
    }

    public sbyte LinRd8S(int phys) => unchecked((sbyte)PhysRead(phys));

    public short LinRd16S(int phys) => unchecked((short)LinRd16(phys));

    // --- flag-setting ALU helpers, mirroring the Alu8/Alu16 helpers the CFG
    // overrides call (they set CF/ZF/SF/OF/AF exactly as the 8086 would). ---

    private void FlagsAdd(uint a, uint b)
    {
        uint sum = a + b;
        CarryFlag = sum > 0xFFFF;
        AuxiliaryFlag = ((a & 0xF) + (b & 0xF)) > 0xF;
        OverflowFlag = (((a ^ sum) & (b ^ sum)) & 0x8000) != 0;
        SignFlag = ((ushort)sum & 0x8000) != 0;
        ZeroFlag = (ushort)sum == 0;
        ParityFlag = Parity((byte)sum);
    }

    private void FlagsSub(uint a, uint b)
    {
        uint diff = a - b;
        CarryFlag = a < b;
        AuxiliaryFlag = (a & 0xF) < (b & 0xF);
        OverflowFlag = (((a ^ b) & (diff ^ a)) & 0x8000) != 0;
        SignFlag = ((ushort)diff & 0x8000) != 0;
        ZeroFlag = (ushort)diff == 0;
        ParityFlag = Parity((byte)diff);
    }

    private void FlagsLogic(int result)
    {
        // AND/OR/XOR clear CF/OF; set ZF/SF/PF.
        CarryFlag = false;
        OverflowFlag = false;
        SignFlag = ((ushort)result & 0x8000) != 0;
        ZeroFlag = (ushort)result == 0;
        ParityFlag = Parity((byte)result);
    }

    /// <summary>SUB b1, b2: full 8086 flags (CF borrow, ZF, SF, OF, AF, PF).</summary>
    public byte Sub8(byte a, byte b)
    {
        byte r = (byte)(a - b);
        CarryFlag = a < b;
        AuxiliaryFlag = (a & 0xF) < (b & 0xF);
        OverflowFlag = (((a ^ b) & (r ^ a)) & 0x80) != 0;
        SignFlag = (r & 0x80) != 0;
        ZeroFlag = r == 0;
        ParityFlag = Parity(r);
        return r;
    }

    /// <summary>SUB word: full 8086 flags.</summary>
    public ushort Sub16(ushort a, ushort b)
    {
        FlagsSub(a, b);
        return (ushort)(a - b);
    }

    /// <summary>ADD word: full 8086 flags.</summary>
    public ushort Add16(ushort a, ushort b)
    {
        FlagsAdd(a, b);
        return (ushort)(a + b);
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

    /// <summary>ADC word: `adc BX, DX`-style add-with-carry; full 8086 flags.</summary>
    public ushort Adc16(ushort a, ushort b)
    {
        int carry = CarryFlag ? 1 : 0;
        int r = a + b + carry;
        CarryFlag = r > 0xFFFF;
        ZeroFlag = (ushort)r == 0;
        SignFlag = (ushort)r >= 0x8000;
        OverflowFlag = (((a ^ r) & (b ^ r)) & 0x8000) != 0;
        return (ushort)r;
    }

    /// <summary>PUSH A — pushes AX, CX, DX, BX, SP, BP, SI, DI (8086 order).</summary>
    public void PushA()
    {
        // Real 8086 PUSH A order: AX, CX, DX, BX, SP, BP, SI, DI.
        // The SP slot stores the SP value as of just before that slot's push
        // (8086 pushes the pre-push SP; unobservable here — nothing reads it).
        Push16(R.AX); Push16(R.CX); Push16(R.DX); Push16(R.BX);
        Push16(R.SP); Push16(R.BP); Push16(R.SI); Push16(R.DI);
    }

    /// <summary>POPa — 8086: DI, SI, BP, (SP slot popped and DISCARDED —
    /// 8086 POPA does not load SP), BX, DX, CX, AX.</summary>
    public void PopA()
    {
        R.DI = Pop16(); R.SI = Pop16(); R.BP = Pop16();
        Pop16(); // SP slot: discarded on 8086 (SP round-trips via PushA)
        R.BX = Pop16(); R.DX = Pop16(); R.CX = Pop16(); R.AX = Pop16();
    }

    /// <summary>AND word: ZF/SF/PF set, CF/OF cleared.</summary>
    public ushort And16(ushort a, ushort b)
    {
        FlagsLogic(a & b);
        return (ushort)(a & b);
    }

    /// <summary>OR word: ZF/SF/PF set, CF/OF cleared.</summary>
    public ushort Or16(ushort a, ushort b)
    {
        FlagsLogic(a | b);
        return (ushort)(a | b);
    }

    /// <summary>XOR word: ZF/SF/PF set, CF/OF cleared.</summary>
    public ushort Xor16(ushort a, ushort b)
    {
        FlagsLogic(a ^ b);
        return (ushort)(a ^ b);
    }

    /// <summary>Logical SHR word by an immediate count; CF = last bit out,
    /// ZF/SF from result, OF cleared (matches the dump's Alu16.Shr usage).</summary>
    public ushort Shr16(ushort a, int count)
    {
        ushort r = count <= 0 ? a : (ushort)(a >> count);
        CarryFlag = count > 0 && count <= 16 ? ((a >> (count - 1)) & 1) != 0 : false;
        OverflowFlag = false;
        SignFlag = (r & 0x8000) != 0;
        ZeroFlag = r == 0;
        ParityFlag = Parity((byte)r);
        return r;
    }

    /// <summary>Logical SHL word by an immediate count; CF = last bit out,
    /// ZF/SF from result, OF cleared.</summary>
    public ushort Shl16(ushort a, int count)
    {
        ushort r = count <= 0 ? a : (ushort)(a << count);
        CarryFlag = count > 0 && count <= 16 ? ((a << (count - 1)) & 0x8000) != 0 : false;
        OverflowFlag = false;
        SignFlag = (r & 0x8000) != 0;
        ZeroFlag = r == 0;
        ParityFlag = Parity((byte)r);
        return r;
    }

    /// <summary>ROL word: CF = last bit rotated out (bit 16-count of a);
    /// for count==1, OF = CF xor new MSB (8086 sign-change definition);
    /// for other counts OF is undefined on real hardware — left unchanged.
    /// SF/ZF/PF unaffected (rotates never touch them).</summary>
    public ushort Rol16(ushort a, int count)
    {
        int c = count & 15;
        if (c == 0) return a;
        ushort r = (ushort)(((uint)a << c) | (a >> (16 - c)));
        CarryFlag = ((a >> (16 - c)) & 1) != 0;
        if (c == 1) OverflowFlag = CarryFlag != ((r & 0x8000) != 0);
        return r;
    }

    /// <summary>INC word: ZF/SF/OF/AF set, CF preserved (8086 semantics).</summary>
    public ushort Inc16(ushort a)
    {
        ushort r = (ushort)(a + 1);
        AuxiliaryFlag = ((a & 0xFFF) + 1) > 0xFFF;
        OverflowFlag = a == 0x7FFF; // 8086 INC OF: operand was +32767
        SignFlag = (r & 0x8000) != 0;
        ZeroFlag = r == 0;
        ParityFlag = Parity((byte)r);
        return r;
    }

    /// <summary>DEC word: ZF/SF/OF/AF set, CF preserved (8086 semantics).</summary>
    public ushort Dec16(ushort a)
    {
        ushort r = (ushort)(a - 1);
        AuxiliaryFlag = (a & 0xFFF) == 0;
        OverflowFlag = a == 0x8000; // 8086 DEC OF: operand was -32768
        SignFlag = (r & 0x8000) != 0;
        ZeroFlag = r == 0;
        ParityFlag = Parity((byte)r);
        return r;
    }

    /// <summary>DEC byte: ZF/SF/OF/AF/PF set, CF preserved (8086 semantics).</summary>
    public byte Dec8(byte a)
    {
        byte r = (byte)(a - 1);
        AuxiliaryFlag = (a & 0x0F) == 0;
        OverflowFlag = a == 0x80; // 8086 DEC OF: operand was -128
        SignFlag = (r & 0x80) != 0;
        ZeroFlag = r == 0;
        ParityFlag = Parity(r);
        return r;
    }

    /// <summary>ADD byte: full flags (used as Alu8.Add in the decoders).</summary>
    public byte Add8(byte a, byte b)
    {
        byte r = (byte)(a + b);
        CarryFlag = r < a;
        AuxiliaryFlag = ((a & 0xF) + (b & 0xF)) > 0xF;
        OverflowFlag = (((a ^ r) & (b ^ r)) & 0x80) != 0;
        SignFlag = (r & 0x80) != 0;
        ZeroFlag = r == 0;
        ParityFlag = Parity(r);
        return r;
    }

    /// <summary>OR byte: ZF/SF/PF set, CF/OF cleared.</summary>
    public byte Or8(byte a, byte b)
    {
        byte r = (byte)(a | b);
        CarryFlag = false;
        OverflowFlag = false;
        SignFlag = (r & 0x80) != 0;
        ZeroFlag = r == 0;
        ParityFlag = Parity(r);
        return r;
    }

    /// <summary>XOR byte: ZF/SF/PF set, CF/OF cleared.</summary>
    public byte Xor8(byte a, byte b)
    {
        byte r = (byte)(a ^ b);
        CarryFlag = false;
        OverflowFlag = false;
        SignFlag = (r & 0x80) != 0;
        ZeroFlag = r == 0;
        ParityFlag = Parity(r);
        return r;
    }

    /// <summary>AND byte: ZF/SF/PF set, CF/OF cleared.</summary>
    public byte And8(byte a, byte b)
    {
        byte r = (byte)(a & b);
        CarryFlag = false;
        OverflowFlag = false;
        SignFlag = (r & 0x80) != 0;
        ZeroFlag = r == 0;
        ParityFlag = Parity(r);
        return r;
    }

    /// <summary>Logical SHR byte by an immediate count; CF = last bit out,
    /// ZF/SF from result, OF cleared (matches the dump's Alu8.Shr usage).</summary>
    public byte Shr8(byte a, int count)
    {
        byte r = count <= 0 ? a : (count >= 8 ? (byte)0 : (byte)(a >> count));
        CarryFlag = count > 0 && count <= 8 ? ((a >> (count - 1)) & 1) != 0 : false;
        OverflowFlag = false;
        SignFlag = (r & 0x80) != 0;
        ZeroFlag = r == 0;
        ParityFlag = Parity(r);
        return r;
    }

    /// <summary>Logical SHL byte by an immediate count; CF = last bit out,
    /// ZF/SF from result, OF cleared.</summary>
    public byte Shl8(byte a, int count)
    {
        byte r = count <= 0 ? a : (count >= 8 ? (byte)0 : (byte)(a << count));
        CarryFlag = count > 0 && count <= 8 ? ((a << (count - 1)) & 0x80) != 0 : false;
        OverflowFlag = false;
        SignFlag = (r & 0x80) != 0;
        ZeroFlag = r == 0;
        ParityFlag = Parity(r);
        return r;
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

    /// <summary>Signed 16/8 division — the 8086 `cbw`+`idiv DL` pair used by the
    /// 1CFC:0A69 contrast blend. AX (signed, after cbw) is divided by the signed
    /// 8-bit divisor; returns (quotient→AL, remainder→AH). On the real 8086 a
    /// zero divisor or an overflowing quotient raises #DE (INT 0); the demo never
    /// triggers it, so we mirror the in-range result and let a zero divisor throw
    /// so a mis-port surfaces loudly rather than silently corrupting pixels.</summary>
    public static (byte quotient, byte remainder) Idiv8(ushort dividend, byte divisor)
    {
        if (divisor == 0)
            throw new DivideByZeroException("1CFC idiv by zero (#DE would fire on real hardware)");
        short ax = (short)dividend;          // cbw sign-extended AL
        sbyte d = (sbyte)divisor;            // signed DL
        short q = (short)(ax / d);
        short r = (short)(ax % d);
        return ((byte)(sbyte)q, (byte)(sbyte)r);
    }

    // ---- String operations (8086 semantics: DF selects the SI/DI step; the
    //      op itself never modifies DF). CX counts elements; the 8086 repeats
    //      while CX != 0 (and, for repe/repne, while the comparison flags hold).

    /// <summary>+1 when DF=0 (auto-increment), -1 when DF=1 (auto-decrement).</summary>
    private int DirStep => DirectionFlag ? -1 : 1;

    /// <summary>LODSB: AL = DS:[SI]; SI += step. Flags unaffected.</summary>
    public byte Lodsb()
    {
        byte v = Rd8(DS, (ushort)R.SI);
        R.SI = (ushort)(R.SI + (ushort)DirStep);
        return v;
    }

    /// <summary>LODSW: AX = DS:[SI]; SI += 2*step. Flags unaffected.</summary>
    public ushort Lodsw()
    {
        ushort v = Rd16(DS, (ushort)R.SI);
        R.SI = (ushort)(R.SI + (ushort)(2 * DirStep));
        return v;
    }

    /// <summary>XLAT: AL = DS:[BX+AL]. Flags unaffected.</summary>
    public void Xlat()
    {
        R.AL = Rd8(DS, (ushort)(R.BX + R.AL));
    }

    /// <summary>STOSB: ES:[DI] = AL; DI += step. Flags unaffected.</summary>
    public void Stosb()
    {
        Wr8(ES, (ushort)R.DI, R.AL);
        R.DI = (ushort)(R.DI + (ushort)DirStep);
    }

    /// <summary>STOSW: ES:[DI] = AX; DI += 2*step. Flags unaffected.</summary>
    public void Stosw()
    {
        Wr16(ES, (ushort)R.DI, R.AX);
        R.DI = (ushort)(R.DI + (ushort)(2 * DirStep));
    }

    /// <summary>REP STOSB: store AL to CX bytes ES:[DI..DI+CX); DI += step*CX.
    /// Flags unaffected.</summary>
    public void RepStosb()
    {
        int step = DirStep;
        for (int i = 0; i < R.CX; i++)
            Wr8(ES, (ushort)(R.DI + step * i), R.AL);
        R.DI = (ushort)(R.DI + step * R.CX);
    }

    /// <summary>REP STOSW: store AX to CX words ES:[DI..]; DI += 2*step*CX.
    /// Flags unaffected.</summary>
    public void RepStosw()
    {
        int step = DirStep;
        for (int i = 0; i < R.CX; i++)
            Wr16(ES, (ushort)(R.DI + 2 * step * i), R.AX);
        R.DI = (ushort)(R.DI + 2 * step * R.CX);
    }

    /// <summary>REP MOVSB: move CX bytes DS:[SI] -> ES:[DI]; SI/DI += step*CX.
    /// Byte-at-a-time in DF direction, so overlapping regions behave like hardware.
    /// Flags unaffected.</summary>
    public void RepMovsb()
    {
        int step = DirStep;
        for (int i = 0; i < R.CX; i++)
            Wr8(ES, (ushort)(R.DI + step * i), Rd8(DS, (ushort)(R.SI + step * i)));
        R.SI = (ushort)(R.SI + step * R.CX);
        R.DI = (ushort)(R.DI + step * R.CX);
    }

    /// <summary>REP MOVSW: move CX words DS:[SI] -> ES:[DI]; SI/DI += 2*step*CX.
    /// Flags unaffected.</summary>
    public void RepMovsw()
    {
        int step = DirStep;
        for (int i = 0; i < R.CX; i++)
            Wr16(ES, (ushort)(R.DI + 2 * step * i), Rd16(DS, (ushort)(R.SI + 2 * step * i)));
        R.SI = (ushort)(R.SI + 2 * step * R.CX);
        R.DI = (ushort)(R.DI + 2 * step * R.CX);
    }

    /// <summary>REPE CMPSB: compare CX bytes DS:[SI] vs ES:[DI], flags set by each
    /// comparison (Sub8 semantics); stops at first mismatch (ZF=0) or CX=0.</summary>
    public void RepCmpsb()
    {
        int step = DirStep;
        while (R.CX != 0)
        {
            Sub8(Rd8(DS, (ushort)R.SI), Rd8(ES, (ushort)R.DI));
            R.SI = (ushort)(R.SI + step);
            R.DI = (ushort)(R.DI + step);
            R.CX = (ushort)(R.CX - 1);
            if (!ZeroFlag) break;
        }
    }

    /// <summary>REPE SCASB: scan ES:[DI] for the first byte NOT equal to AL;
    /// continues while equal (ZF=1), stops at first unequal byte or CX=0.</summary>
    public void RepScasb()
    {
        int step = DirStep;
        while (R.CX != 0)
        {
            Sub8(R.AL, Rd8(ES, (ushort)R.DI));
            R.DI = (ushort)(R.DI + step);
            R.CX = (ushort)(R.CX - 1);
            if (!ZeroFlag) break;
        }
    }

    /// <summary>REPNE SCASB: scan ES:[DI] for the first byte EQUAL to AL;
    /// continues while unequal (ZF=0), stops at first equal byte or CX=0.</summary>
    public void RepneScasb()
    {
        int step = DirStep;
        while (R.CX != 0)
        {
            Sub8(R.AL, Rd8(ES, (ushort)R.DI));
            R.DI = (ushort)(R.DI + step);
            R.CX = (ushort)(R.CX - 1);
            if (ZeroFlag) break;
        }
    }

    /// <summary>REP OUTSB: output CX bytes DS:[SI] to port DX; SI += step each.
    /// Flags unaffected.</summary>
    public void RepOutsb()
    {
        int step = DirStep;
        while (R.CX != 0)
        {
            Out8(R.DX, Rd8(DS, (ushort)R.SI));
            R.SI = (ushort)(R.SI + step);
            R.CX = (ushort)(R.CX - 1);
        }
    }
}