using Spice86.Core.CLI;
using Spice86.Core.Emulator.CPU;
using Spice86.Core.Emulator.CPU.Exceptions;
using Spice86.Core.Emulator.Function;
using Spice86.Core.Emulator.ReverseEngineer;
using Spice86.Core.Emulator.VM;
using Spice86.Core.Emulator.CPU.Registers;
using Spice86.Core.Emulator.Memory;
using Microsoft.Extensions.Logging;
using Spice86.Shared.Emulator.Memory;
using System;
using System.Collections.Generic;

namespace Spice86.Generated;

public partial class CfgGeneratedOverrides {
    /// <summary>Inputs: ECX, EDX, EBX, ESI, EDI, DS, FS, GS, DF. Does not return.</summary>
    public virtual Action entry_017E_0000_017E0() {
        CheckExternalEvents(cs1, 0x0000);
        AX = 0xFC3C;
        (ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = NearCall(cs1, 0x0006, () => unknown_017E_B0A5_0C885());
        CX = DS;
        CsGlobals.Word0079 = CX;
        BP = DsGlobals.Word0002;
        AX = 0x0D48;
        DS = 0x0D48;
        Segment0D48Globals.Word3EBF = BX;
        Stack.Push16(FlagRegister16);
        InterruptFlag = false;
        DX = Stack.Pop16();
        SS = 0x0D48;
        SP = 0x47C4;
        Stack.Push16(DX);
        FlagRegister16 = Stack.Pop16();
        CheckExternalEvents(cs1, 0x0024);
        NearCall(cs1, 0x0027, unknown_017E_B15F_0C93FEntry);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x002A, () => unknown_017E_ACFD_0C4DD());
        NearCall(cs1, 0x002D, unknown_017E_0F51_02731Entry);
        SP = 0x47C4;
        InterruptFlag = true;
        CheckExternalEvents(cs1, 0x0031);
        NearCall(cs1, 0x0034, unknown_017E_0749_01F29Entry);
        throw FailAsUntested("Untested return from call at 017E:0031");
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_04E3_01CC3() {
        CheckExternalEvents(cs1, 0x04E3);
        AL = 0;
        DsGlobals.Byte53E6 = 0;
        DsGlobals.Byte11D7 = 0;
        DsGlobals.Word0002 = DX;
        DsGlobals.Word0004 = BX;
        DsGlobals.Byte0006 = DH;
        AX = (ushort)(0x001D * (ushort)BH);
        AX = Alu16.Add(AX, 0x00B8);
        DsGlobals.Word10BE = AX;
        NearCall(cs1, 0x0506, unknown_017E_20D3_038B3Entry);
        return NearRet();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Does not return.</summary>
    public virtual Action unknown_017E_0749_01F29() {
        byte flagOperand_076A = 0;
        while (true) {
            CheckExternalEvents(cs1, 0x0749);
            AX = 0x0018;
            ushort targetSegment_074C = DsGlobals.Word448A;
            ushort targetOffset_074C = DsGlobals.Word4488;
            if (targetSegment_074C != cs2 || targetOffset_074C != 0x0163) {
                throw FailAsUntested($"Untested far call target {targetSegment_074C:X4}:{targetOffset_074C:X4} at 017E:074C");
            }
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = FarCall(cs1, 0x0750, cs2, () => unknown_1CFC_0163_1D123());
            NearCall(cs1, 0x0753, unknown_017E_A989_0C169Entry);
            if (ZeroFlag) {
                goto L_07CD;
            }
            ushort targetSegment_0755 = DsGlobals.Word44AA;
            ushort targetOffset_0755 = DsGlobals.Word44A8;
            if (targetSegment_0755 != cs2 || targetOffset_0755 != 0x017B) {
                throw FailAsUntested($"Untested far call target {targetSegment_0755:X4}:{targetOffset_0755:X4} at 017E:0755");
            }
            (EAX, ECX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = FarCall(cs1, 0x0759, cs2, () => unknown_1CFC_017B_1D13B());
            NearCall(cs1, 0x075C, unknown_017E_8499_09C79Entry);
            SI = 0x0567;
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x0762, () => unknown_017E_0810_01FF0());
            while (true) {
                CheckExternalEvents(cs1, 0x0762);
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, _, DirectionFlag) = NearCall(cs1, 0x0765, () => unknown_017E_080A_01FEA());
                BX = AX;
                AX = Alu16.Inc(AX);
                if (AX == 0) {
                    goto L_076A;
                }
                NearCall(cs1, 0x0776, unknown_017E_A92D_0C10DEntry);
                if (CarryFlag) {
                    break;
                }
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x077B, () => unknown_017E_07E7_01FC7());
                ushort targetSegment_077B = DsGlobals.Word44AA;
                ushort targetOffset_077B = DsGlobals.Word44A8;
                if (targetSegment_077B != cs2 || targetOffset_077B != 0x017B) {
                    throw FailAsUntested($"Untested far call target {targetSegment_077B:X4}:{targetOffset_077B:X4} at 017E:077B");
                }
                (EAX, ECX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = FarCall(cs1, 0x077F, cs2, () => unknown_1CFC_017B_1D13B());
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x0782, () => unknown_017E_080A_01FEA());
                BP = AX;
                NearCall(cs1, 0x0787, unknown_017E_93F9_0ABD9Entry);
                DsGlobals.Byte5410 = Alu8.And(DsGlobals.Byte5410, 0x7F);
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x078F, () => unknown_017E_2BEB_043CB());
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x0792, () => unknown_017E_080A_01FEA());
                BX = AX;
                NearCall(cs1, 0x0797, unknown_017E_A92D_0C10DEntry);
                if (CarryFlag) {
                    break;
                }
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs1, 0x079C, () => unknown_017E_080A_01FEA());
                AX = Alu16.Or(AX, AX);
                if ((short)AX >= 0) {
                    BP = 0x121C;
                    NearCall(cs1, 0x07A6, unknown_017E_944D_0AC2DEntry);
                    NearCall(cs1, 0x07A9, unknown_017E_9439_0AC19Entry);
                    NearCall(cs1, 0x07AC, unknown_017E_2C7E_0445EEntry);
                }
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs1, 0x07AF, () => unknown_017E_93E7_0ABC7());
                DsGlobals.Byte5410 = Alu8.Or(DsGlobals.Byte5410, 0x80);
                NearCall(cs1, 0x07B7, unknown_017E_A989_0C169Entry);
                if (ZeroFlag) {
                    break;
                }
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x07BC, () => unknown_017E_080A_01FEA());
                CarryFlag = false;
                switch (AX) {
                    case 0x08AC:
                        NearCall(cs1, 0x07BF, unknown_017E_08AC_0208CEntry);
                        break;
                    case 0x08D3:
                        NearCall(cs1, 0x07BF, unknown_017E_08D3_020B3Entry);
                        break;
                    case 0x0A22:
                        NearCall(cs1, 0x07BF, unknown_017E_0A22_02202_AsmEntry);
                        break;
                    case 0x0A59:
                        NearCall(cs1, 0x07BF, unknown_017E_0A59_02239Entry);
                        break;
                    case 0x0B37:
                        NearCall(cs1, 0x07BF, unknown_017E_0B37_02317_AsmEntry);
                        break;
                    case 0x0B8C:
                        NearCall(cs1, 0x07BF, unknown_017E_0B8C_0236CEntry);
                        break;
                    case 0x0C21:
                        NearCall(cs1, 0x07BF, unknown_017E_0C21_02401Entry);
                        break;
                    case 0x121C:
                        NearCall(cs1, 0x07BF, unknown_017E_121C_029FC_AsmEntry);
                        break;
                    case 0x405A:
                        NearCall(cs1, 0x07BF, unknown_017E_405A_0583AEntry);
                        break;
                    default:
                        throw FailAsUntested($"Untested near call target 0x{AX:X4} at 017E:07BD");
                }
                if (CarryFlag) {
                    break;
                }
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs1, 0x07C4, () => unknown_017E_080A_01FEA());
                AX = Alu16.Or(AX, AX);
                if (AX == 0) {
                    continue;
                }
                NearCall(cs1, 0x07CB, unknown_017E_A924_0C104Entry);
                if (CarryFlag) {
                    break;
                }
            }
        L_07CD:
            ES = DsGlobals.Word5FEE;
            ushort targetSegment_07D1 = DsGlobals.Word4426;
            ushort targetOffset_07D1 = DsGlobals.Word4424;
            if (targetSegment_07D1 != cs2 || targetOffset_07D1 != 0x0118) {
                throw FailAsUntested($"Untested far call target {targetSegment_07D1:X4}:{targetOffset_07D1:X4} at 017E:07D1");
            }
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = FarCall(cs1, 0x07D5, cs2, () => unknown_1CFC_0118_1D0D8());
            continue;
        L_076A:
            flagOperand_076A = DsGlobals.Byte3EBF;
            Alu8.And(flagOperand_076A, 0x40);
            if ((flagOperand_076A & 0x40) != 0) {
                goto L_07CD;
            }
        }
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_07E7_01FC7() {
        CheckExternalEvents(cs1, 0x07E7);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x07EA, () => unknown_017E_2BEB_043CB());
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x07ED, () => unknown_017E_8D11_0A4F1());
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x07F0, () => unknown_017E_0D47_02527());
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x07F3, () => unknown_017E_7C9B_0947B());
        DsGlobals.Byte51E1 = 0;
        SI = 0x0896;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x07FE, () => unknown_017E_A5CA_0BDAA());
        SI = 0x0C4F;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x0804, () => unknown_017E_A5CA_0BDAA());
        SI = 0x09F1;
        return unknown_017E_A5CA_0BDAA();
    }

    public virtual Action unknown_017E_07E7_01FC7_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_07E7_01FC7();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_080A_01FEA() {
        ushort index;
        CheckExternalEvents(cs1, 0x080A);
        index = DsGlobals.Word547D;
        AX = UInt16[CS, index];
        SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
        return unknown_017E_0810_01FF0();
    }

    public virtual Action unknown_017E_080A_01FEA_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_080A_01FEA();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_0810_01FF0() {
        CheckExternalEvents(cs1, 0x0810);
        DsGlobals.Word547D = SI;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_0810_01FF0_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_0810_01FF0();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_081B_01FFB() {
        CheckExternalEvents(cs1, 0x081B);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x081E, () => unknown_017E_940F_0ABEF());
        AX = 0x0036;
        NearCall(cs1, 0x0824, unknown_017E_94A7_0AC87Entry);
        SI = 0x1572;
        return unknown_017E_9580_0AD60();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_082A_0200A() {
        CheckExternalEvents(cs1, 0x082A);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x082D, () => unknown_017E_940F_0ABEF());
        AX = 0x0036;
        NearCall(cs1, 0x0833, unknown_017E_94A7_0AC87Entry);
        AX = Alu16.Xor(AX, AX);
        do {
            CheckExternalEvents(cs1, 0x0835);
            BX = 2;
            DX = 0x006C;
            Stack.Push16(AX);
            NearCall(cs1, 0x083F, unknown_017E_9594_0AD74Entry);
            AX = Stack.Pop16();
            AX++;
            Alu16.Sub(AX, 0x000A);
        } while (AX < 0x000A);
        return NearRet();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0847_02027() {
        CheckExternalEvents(cs1, 0x0847);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x084A, () => unknown_017E_940F_0ABEF());
        SI = 0x14B4;
        return unknown_017E_0858_02038();
    }

    /// <summary>Inputs: AX, DS. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_084F_0202F() {
        CheckExternalEvents(cs1, 0x084F);
        NearCall(cs1, 0x0852, unknown_017E_83C7_09BA7Entry);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x0855, () => unknown_017E_940F_0ABEF());
        SI = 0x14C2;
        return unknown_017E_0858_02038();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0861_02041() {
        CheckExternalEvents(cs1, 0x0861);
        AX = 0x002D;
        NearCall(cs1, 0x0867, unknown_017E_94A7_0AC87Entry);
        SI = 0x14A0;
        return unknown_017E_9580_0AD60();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_086D_0204D() {
        CheckExternalEvents(cs1, 0x086D);
        AX = 0x002D;
        NearCall(cs1, 0x0873, unknown_017E_94A7_0AC87Entry);
        BX = 0x02A6;
        CX = 0x000C;
        ushort targetSegment_0879 = DsGlobals.Word44A6;
        ushort targetOffset_0879 = DsGlobals.Word44A4;
        if (targetSegment_0879 != cs2 || targetOffset_0879 != 0x0178) {
            throw FailAsUntested($"Untested far call target {targetSegment_0879:X4}:{targetOffset_0879:X4} at 017E:0879");
        }
        FarCall(cs1, 0x087D, cs2, unknown_1CFC_0178_1D138Entry);
        SI = 0x0896;
        BP = 0x000C;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs1, 0x0886, () => unknown_017E_A590_0BD70());
        DsGlobals.Byte51E1 = 0x1E;
        DX = Alu16.Xor(DX, DX);
        BX = 0x0032;
        AX = 5;
        return unknown_017E_9594_0AD74();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0896_02076() {
        CheckExternalEvents(cs1, 0x0896);
        BX = 0x02A6;
        CX = 0x000C;
        AL = DsGlobals.Byte51E1;
        AL = Alu8.Or(AL, AL);
        if ((sbyte)AL <= 0) {
            return unknown_017E_08AB_0208B_Asm();
        }
        ushort targetSegment_08A3 = DsGlobals.Word44A2;
        ushort targetOffset_08A3 = DsGlobals.Word44A0;
        if (targetSegment_08A3 != cs2 || targetOffset_08A3 != 0x0175) {
            throw FailAsUntested($"Untested far call target {targetSegment_08A3:X4}:{targetOffset_08A3:X4} at 017E:08A3");
        }
        FarCall(cs1, 0x08A7, cs2, unknown_1CFC_0175_1D135Entry);
        DsGlobals.Byte51E1 = Alu8.Dec(DsGlobals.Byte51E1);
        return unknown_017E_08AB_0208B_Asm();
    }

    /// <summary>Inputs: none. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_08AC_0208C() {
        ushort word1 = 0;
        ushort index = 0;
        ushort count = 0;
        ushort index2 = 0;
        byte flagOperand_08B4 = 0;
        do {
            CheckExternalEvents(cs1, 0x08AC);
            AX = 0x000C;
            NearCall(cs1, 0x08B2, unknown_017E_A8D6_0C0B6Entry);
            if (CarryFlag) {
                return unknown_017E_08AB_0208B_Asm();
            }
            flagOperand_08B4 = DsGlobals.Byte51E1;
            Alu8.Sub(flagOperand_08B4, 0);
        } while ((sbyte)flagOperand_08B4 > 0);
        DsGlobals.Byte54A7 = 0;
        NearCall(cs1, 0x4016, unknown_017E_2AA3_04283Entry);
        AX = 0x0037;
        NearCall(cs1, 0x401C, unknown_017E_94A7_0AC87Entry);
        AL = DsGlobals.Byte54A8;
        DsGlobals.Byte54A8 = 1;
        AL = Alu8.Or(AL, AL);
        if (AL == 0) {
            DI = DsGlobals.Word53EE;
            ES = DsGlobals.Word53F0;
            SI = 0x0040;
            NearCall(cs1, 0x4030, unknown_017E_BA15_0D1F5Entry);
        }
        AX = 0x002D;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x4036, () => unknown_017E_9559_0AD39());
        SI += 2;
        word1 = UInt16[ES, SI];
        index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        count = word1;
        index2 = 0x66F6;
        DsGlobals.Word54A9 = 0x66F6;
        Stack.Push16(DS);
        Stack.Push16(DS);
        Stack.Push16(ES);
        DS = Stack.Pop16();
        ES = Stack.Pop16();
        while (count != 0) {
            UInt8[ES, index2] = UInt8[DS, index];
            index += (ushort)(DirectionFlag ? -1 : 1);
            index2 += (ushort)(DirectionFlag ? -1 : 1);
            count--;
        }
        DS = Stack.Pop16();
        AX = 0x002C;
        DX = Alu16.Xor(DX, DX);
        BX = 0x004A;
        SI = index;
        CX = count;
        DI = index2;
        NearCall(cs1, 0x4057, unknown_017E_9594_0AD74Entry);
        return unknown_017E_9776_0AF56();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_08BE_0209E() {
        CheckExternalEvents(cs1, 0x08BE);
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x08C1, () => unknown_017E_9C83_0B463());
        AX = 0x0112;
        BX = 0x00AA;
        DX = 0x00DC;
        CX = 8;
        NearCall(cs1, 0x08D0, unknown_017E_099E_0217EEntry);
        return unknown_017E_0913_020F3();
    }

    /// <summary>Inputs: CX. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_08D3_020B3() {
        CheckExternalEvents(cs1, 0x08D3);
        CX = Alu16.Xor(CX, CX);
        do {
            CheckExternalEvents(cs1, 0x08D5);
            Stack.Push16(CX);
            BP = 0x0915;
            AX = 0x0010;
            NearCall(cs1, 0x08DF, unknown_017E_AFA0_0C780Entry);
            CX = Stack.Pop16();
            if (CarryFlag) {
                return NearRet();
            }
            CX++;
            Alu8.Sub(CL, 0x21);
        } while (CL < 0x21);
        AX = 0x0010;
        NearCall(cs1, 0x08EE, unknown_017E_A8D6_0C0B6Entry);
        if (!CarryFlag) {
            DsGlobals.Byte5FFC = 0x10;
            BP = 1;
            DX = 0x00A0;
            BX = 0x004F;
            do {
                CheckExternalEvents(cs1, 0x08FE);
                Stack.Push16(BP);
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, DirectionFlag) = NearCall(cs1, 0x0902, () => unknown_017E_9BDC_0B3BC());
                BP = Stack.Pop16();
                BP++;
                Alu16.Sub(BP, 7);
            } while (BP < 7);
            DsGlobals.Byte5FFC = 1;
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x0911, () => unknown_017E_9BDC_0B3BC());
            CarryFlag = false;
        }
        return NearRet();
    }

    /// <summary>Inputs: EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_0913_020F3() {
        CheckExternalEvents(cs1, 0x0913);
        CX = Alu16.Xor(CX, CX);
        return unknown_017E_0915_020F5();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_0915_020F5() {
        ushort word1 = 0;
        ushort word2;
        CheckExternalEvents(cs1, 0x0915);
        AX = 0x002C;
        NearCall(cs1, 0x091B, unknown_017E_94A7_0AC87Entry);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x091E, () => unknown_017E_509A_0687A());
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x0921, () => unknown_017E_93E7_0ABC7());
        Stack.Push16(CX);
        NearCall(cs1, 0x0925, unknown_017E_9796_0AF76Entry);
        AX = Stack.Pop16();
        Stack.Push16(AX);
        AX = (ushort)((ushort)((ushort)AL * (ushort)AL) >> 1);
        DX = (ushort)-AX;
        Stack.Push16(DX);
        BX = 0;
        AX = Alu16.Xor(AX, AX);
        NearCall(cs1, 0x0937, unknown_017E_9665_0AE45Entry);
        AX = 1;
        DX = Alu16.Add(DX, 0x0130);
        NearCall(cs1, 0x0941, unknown_017E_9665_0AE45Entry);
        AX = 2;
        DX = Alu16.Add(DX, 0x0130);
        NearCall(cs1, 0x094B, unknown_017E_966D_0AE4DEntry);
        DX = Stack.Pop16();
        Stack.Push16(DX);
        DX <<= 1;
        Stack.Push16(DX);
        DX <<= 1;
        DX = Alu16.Add(DX, 0x0045);
        AX = 0x0024;
        BX = 0x004E;
        (EAX, DS) = NearCall(cs1, 0x095E, () => unknown_017E_96A5_0AE85());
        DX = Stack.Pop16();
        CX = Stack.Pop16();
        word1 = Stack.Pop16();
        Stack.Push16(word1);
        Stack.Push16(CX);
        DX += 0x03E2;
        if (word1 <= 0x0014) {
            DX = (ushort)((ushort)(word1 * 4) + 0x00F2);
        }
        AX = (ushort)(word1 >> 2);
        AX = Alu16.Add(AX, 0x0025);
        BX = 0x0067;
        (EAX, DS) = NearCall(cs1, 0x0983, () => unknown_017E_96A5_0AE85());
        word2 = Stack.Pop16();
        AX = Stack.Pop16();
        DX = (ushort)((ushort)-word2 >> 4);
        DX += 0x0080;
        AL = Alu8.Add(AL, 3);
        BX = 0x004F;
        (EAX, DS) = NearCall(cs1, 0x099B, () => unknown_017E_96A5_0AE85());
        return unknown_017E_9836_0B016();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_099E_0217E() {
        CheckExternalEvents(cs1, 0x099E);
        DsGlobals.Word00CF = 2;
        NearCall(cs1, 0x09A7, unknown_017E_2AA3_04283Entry);
        AX = 0x002D;
        NearCall(cs1, 0x09AD, unknown_017E_94A7_0AC87Entry);
        AX = 0;
        DX = Alu16.Xor(DX, DX);
        BX = 0x0038;
        NearCall(cs1, 0x09B7, unknown_017E_9594_0AD74Entry);
        SI = 0x1440;
        return unknown_017E_97D0_0AFB0();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_09BA_0219A() {
        CheckExternalEvents(cs1, 0x09BA);
        AX = 0x0030;
        NearCall(cs1, 0x09C0, unknown_017E_94A7_0AC87Entry);
        SI = 0x1516;
        NearCall(cs1, 0x09C6, unknown_017E_9580_0AD60Entry);
        return unknown_017E_09C6_021A6();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_09D2_021B2() {
        CheckExternalEvents(cs1, 0x09D2);
        BL = 8;
        return unknown_017E_09D4_021B4();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_09D4_021B4() {
        CheckExternalEvents(cs1, 0x09D4);
        NearCall(cs1, 0x09D7, unknown_017E_09EB_021CBEntry);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x09DA, () => unknown_017E_2BAB_0438B());
        DsGlobals.Byte51E1 = 0;
        return unknown_017E_09DF_021BF();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_09DF_021BF() {
        CheckExternalEvents(cs1, 0x09DF);
        AX = 0x002E;
        NearCall(cs1, 0x09E5, unknown_017E_94A7_0AC87Entry);
        SI = 0x14F0;
        return unknown_017E_9580_0AD60();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_09EB_021CB() {
        CheckExternalEvents(cs1, 0x09EB);
        AX = 0x002E;
        return unknown_017E_2B97_04377();
    }

    /// <summary>Inputs: AH, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBP, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_09F1_021D1() {
        byte flagOperand_09F1 = 0;
        CheckExternalEvents(cs1, 0x09F1);
        flagOperand_09F1 = DsGlobals.Byte51E1;
        Alu8.Sub(flagOperand_09F1, 0);
        if (flagOperand_09F1 == 0) {
            AL = DsGlobals.Byte51E0;
            AX++;
            Alu8.Sub(AL, 0x0B);
            if (AL == 0x0B) {
                AX = 9;
                return unknown_017E_94A7_0AC87();
            }
            Alu8.Sub(AL, 0x0E);
            if (AL == 0x0E) {
                return NearRet();
            }
            AH = 0x0A;
            Alu8.Sub(AL, 0x0D);
            if (AL != 0x0D) {
                AH = 0x1E;
            }
            DsGlobals.Byte51E1 = AH;
            BL = AL;
            NearCall(cs1, 0x0A15, unknown_017E_09EB_021CBEntry);
            (AH, EDX, EBX, EBP, SI, DI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x0A18, () => unknown_017E_2BCB_043AB());
        }
        NearCall(cs1, 0x0A1B, unknown_017E_2B48_04328Entry);
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_0A22_02202() {
        CheckExternalEvents(cs1, 0x0A22);
        SI = 0x09F1;
        BP = 0x000D;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x0A2B, () => unknown_017E_A590_0BD70());
        CarryFlag = false;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_0A22_02202_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_0A22_02202();
        return Returned;
    }

    /// <summary>Inputs: AH, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0A2D_0220D() {
        ushort word1 = 0;
        ushort flagOperand_0A3F = 0;
        CheckExternalEvents(cs1, 0x0A2D);
        Stack.Push16(DX);
        AH = Alu8.Xor(AH, AH);
        DsGlobals.Word53E2 = AX;
        NearCall(cs1, 0x0A36, unknown_017E_76FB_08EDBEntry);
        DsGlobals.Byte53CA = 0x1E;
        DI = 0x33E9;
        word1 = Stack.Pop16();
        flagOperand_0A3F = DsGlobals.Word33E9;
        Alu16.Sub(flagOperand_0A3F, word1);
        if (flagOperand_0A3F < word1) {
            DsGlobals.Word33E9 += word1;
            DsGlobals.Word33ED = Alu16.Add(DsGlobals.Word33ED, word1);
        }
        AX = word1;
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0A49_02229() {
        CheckExternalEvents(cs1, 0x0A49);
        NearCall(cs1, 0x0A4C, unknown_017E_09DF_021BFEntry);
        return unknown_017E_0A4C_0222C();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_0A4C_0222C() {
        CheckExternalEvents(cs1, 0x0A4C);
        NearCall(cs1, 0x0A4F, unknown_017E_9776_0AF56Entry);
        AL = 7;
        DX = Alu16.Xor(DX, DX);
        NearCall(cs1, 0x0A56, unknown_017E_0A2D_0220DEntry);
        return unknown_017E_7B9E_0937E();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0A59_02239() {
        CheckExternalEvents(cs1, 0x0A59);
        NearCall(cs1, 0x0A5C, unknown_017E_9439_0AC19Entry);
        DsGlobals.Byte5FFC = 6;
        NearCall(cs1, 0x0A64, unknown_017E_9B88_0B368Entry);
        CarryFlag = false;
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0A66_02246() {
        CheckExternalEvents(cs1, 0x0A66);
        AX = 0x002E;
        NearCall(cs1, 0x0A6C, unknown_017E_94A7_0AC87Entry);
        SI = 0x14F0;
        NearCall(cs1, 0x0A72, unknown_017E_9580_0AD60Entry);
        AX = 1;
        DX = 0x0054;
        BX = 0x000B;
        NearCall(cs1, 0x0A7E, unknown_017E_9594_0AD74Entry);
        NearCall(cs1, 0x0A81, unknown_017E_9776_0AF56Entry);
        AL = 6;
        DX = Alu16.Xor(DX, DX);
        NearCall(cs1, 0x0A88, unknown_017E_0A2D_0220DEntry);
        return unknown_017E_7B9E_0937E();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0A8B_0226B() {
        CheckExternalEvents(cs1, 0x0A8B);
        NearCall(cs1, 0x0A8E, unknown_017E_2AA3_04283Entry);
        AX = 0x002D;
        NearCall(cs1, 0x0A94, unknown_017E_94A7_0AC87Entry);
        AX = 1;
        DX = Alu16.Xor(DX, DX);
        BX = 0x002B;
        return unknown_017E_9594_0AD74();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0A9F_0227F() {
        CheckExternalEvents(cs1, 0x0A9F);
        NearCall(cs1, 0x0AA2, unknown_017E_0A8B_0226BEntry);
        return unknown_017E_09C6_021A6();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0AA5_02285() {
        CheckExternalEvents(cs1, 0x0AA5);
        DsGlobals.Byte0094 = 5;
        DsGlobals.Word0010 = 0x0120;
        DX = 0x0802;
        BX = 0x0F80;
        return unknown_017E_0AB6_02296();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_0AB6_02296() {
        CheckExternalEvents(cs1, 0x0AB6);
        NearCall(cs1, 0x0AB9, unknown_017E_04E3_01CC3Entry);
        NearCall(cs1, 0x0ABC, unknown_017E_29F9_041D9Entry);
        return unknown_017E_9776_0AF56();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0ABF_0229F() {
        CheckExternalEvents(cs1, 0x0ABF);
        DX = 0x0804;
        BX = 0x0F80;
        return unknown_017E_0AB6_02296();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0AC7_022A7() {
        CheckExternalEvents(cs1, 0x0AC7);
        NearCall(cs1, 0x0ACA, unknown_017E_0ABF_0229FEntry);
        AL = 5;
        DX = Alu16.Xor(DX, DX);
        NearCall(cs1, 0x0AD1, unknown_017E_0A2D_0220DEntry);
        return unknown_017E_7B9E_0937E();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0AD4_022B4() {
        CheckExternalEvents(cs1, 0x0AD4);
        DsGlobals.Word0002 = 0x1915;
        DsGlobals.Word0004 = 0x01FC;
        DsGlobals.Byte0006 = 0xFF;
        return unknown_017E_29F9_041D9();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0AE8_022C8() {
        CheckExternalEvents(cs1, 0x0AE8);
        DsGlobals.Word0010 = 0;
        DX = 0x2001;
        return unknown_017E_0AF1_022D1();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0AF6_022D6() {
        CheckExternalEvents(cs1, 0x0AF6);
        AX = 0x001F;
        DsGlobals.Word0010 = 0x001F;
        AH = 0;
        DsGlobals.Byte0094 = 0;
        DX = 0x2005;
        return unknown_017E_0AF1_022D1();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0B07_022E7() {
        CheckExternalEvents(cs1, 0x0B07);
        NearCall(cs1, 0x0B0A, unknown_017E_0AF6_022D6Entry);
        AX = 1;
        return unknown_017E_0B16_022F6();
    }

    /// <summary>Inputs: AX, ECX, DX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0B0F_022EF() {
        CheckExternalEvents(cs1, 0x0B0F);
        DsGlobals.Word5423 -= 0x0026;
        AX = Alu16.Xor(AX, AX);
        return unknown_017E_0B16_022F6();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0B24_02304() {
        CheckExternalEvents(cs1, 0x0B24);
        BL = 0x0B;
        NearCall(cs1, 0x0B29, unknown_017E_09D4_021B4Entry);
        AX = 7;
        DX = 0x0013;
        BX = 0x004A;
        NearCall(cs1, 0x0B35, unknown_017E_9594_0AD74Entry);
        CarryFlag = false;
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_0B37_02317() {
        CheckExternalEvents(cs1, 0x0B37);
        SI = 0x09F1;
        BP = 0x0010;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x0B40, () => unknown_017E_A590_0BD70());
        CarryFlag = false;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_0B37_02317_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_0B37_02317();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0B42_02322() {
        CheckExternalEvents(cs1, 0x0B42);
        AX = 0x0030;
        NearCall(cs1, 0x0B48, unknown_017E_94A7_0AC87Entry);
        SI = 0x152A;
        NearCall(cs1, 0x0B4E, unknown_017E_9580_0AD60Entry);
        NearCall(cs1, 0x0B51, unknown_017E_9776_0AF56Entry);
        AL = 9;
        DX = 0x0052;
        NearCall(cs1, 0x0B59, unknown_017E_0A2D_0220DEntry);
        return unknown_017E_7B9E_0937E();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0B5C_0233C() {
        CheckExternalEvents(cs1, 0x0B5C);
        AX = 0x0030;
        NearCall(cs1, 0x0B62, unknown_017E_94A7_0AC87Entry);
        SI = 0x1440;
        AL = 0xDE;
        ES = DsGlobals.Word5FF0;
        ushort targetSegment_0B6B = DsGlobals.Word442E;
        ushort targetOffset_0B6B = DsGlobals.Word442C;
        if (targetSegment_0B6B != cs2 || targetOffset_0B6B != 0x011E) {
            throw FailAsUntested($"Untested far call target {targetSegment_0B6B:X4}:{targetOffset_0B6B:X4} at 017E:0B6B");
        }
        FarCall(cs1, 0x0B6F, cs2, unknown_1CFC_011E_1D0DEEntry);
        SI = 0x153E;
        NearCall(cs1, 0x0B75, unknown_017E_9580_0AD60Entry);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x0B78, () => unknown_017E_509A_0687A());
        SI = 0x154C;
        NearCall(cs1, 0x0B7E, unknown_017E_9691_0AE71Entry);
        NearCall(cs1, 0x0B81, unknown_017E_9776_0AF56Entry);
        AL = 0x0A;
        DX = 0x003A;
        NearCall(cs1, 0x0B89, unknown_017E_0A2D_0220DEntry);
        return unknown_017E_7B9E_0937E();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0B8C_0236C() {
        CheckExternalEvents(cs1, 0x0B8C);
        AX = 0x0030;
        NearCall(cs1, 0x0B92, unknown_017E_94A7_0AC87Entry);
        NearCall(cs1, 0x0B95, unknown_017E_9776_0AF56Entry);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x0B98, () => unknown_017E_509A_0687A());
        DX = 0xFFA0;
        do {
            CheckExternalEvents(cs1, 0x0B9B);
            Stack.Push16(DX);
            NearCall(cs1, 0x0B9F, unknown_017E_97A2_0AF82Entry);
            DX = Stack.Pop16();
            BX = 0x000D;
            AX = 5;
            NearCall(cs1, 0x0BA9, unknown_017E_9665_0AE45Entry);
            AX = 6;
            NearCall(cs1, 0x0BAF, unknown_017E_9665_0AE45Entry);
            Stack.Push16(DX);
            NearCall(cs1, 0x0BB3, unknown_017E_9836_0B016Entry);
            DX = Stack.Pop16();
            DX = Alu16.Add(DX, 0x0020);
        } while (ZeroFlag || SignFlag != OverflowFlag);
        CarryFlag = false;
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0BBB_0239B() {
        CheckExternalEvents(cs1, 0x0BBB);
        DsGlobals.Word0002 = 0x1914;
        DsGlobals.Word0004 = 0x03FC;
        DsGlobals.Byte0006 = 0xFF;
        DsGlobals.Word00CF = 0x000D;
        NearCall(cs1, 0x0BD5, unknown_017E_29F9_041D9Entry);
        NearCall(cs1, 0x0BD8, unknown_017E_9776_0AF56Entry);
        SI = 0x3A84;
        AX = 0x0027;
        NearCall(cs1, 0x0BE1, unknown_017E_94A7_0AC87Entry);
        return unknown_017E_9580_0AD60();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0BE4_023C4() {
        CheckExternalEvents(cs1, 0x0BE4);
        DsGlobals.Word0010 = 0;
        DX = 1;
        BX = 0x0D80;
        NearCall(cs1, 0x0BF3, unknown_017E_0AB6_02296Entry);
        DsGlobals.Byte537B = 0;
        CX = 1;
        return unknown_017E_2C53_04433();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0BFE_023DE() {
        CheckExternalEvents(cs1, 0x0BFE);
        DsGlobals.Byte11D2 = 3;
        DsGlobals.Byte0006 = 0xFF;
        DsGlobals.Byte1FC1 = 0x48;
        DsGlobals.Word10BE = 0;
        DsGlobals.Byte5310 = 0;
        NearCall(cs1, 0x0C1B, unknown_017E_29F9_041D9Entry);
        DsGlobals.Byte11D2 = 0;
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0C21_02401() {
        ushort index;
        CheckExternalEvents(cs1, 0x0C21);
        NearCall(cs1, 0x0C24, unknown_017E_3F8B_0576BEntry);
        DsGlobals.Byte11D0 = 0xE2;
        index = DsGlobals.Word10BE;
        DX = UInt16[DS, index + 2];
        BX = UInt16[DS, index + 4];
        SI = index;
        NearCall(cs1, 0x0C36, unknown_017E_4B66_06346Entry);
        DsGlobals.Word0002 = DX;
        DsGlobals.Word0004 = BX;
        NearCall(cs1, 0x0C41, unknown_017E_0BFE_023DEEntry);
        NearCall(cs1, 0x0C44, unknown_017E_9836_0B016Entry);
        BP = 0x0010;
        SI = 0x0C4F;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x0C4D, () => unknown_017E_A590_0BD70());
        CarryFlag = false;
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBP, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0C4F_0242F() {
        CheckExternalEvents(cs1, 0x0C4F);
        DsGlobals.WordC416 = 1;
        AX = 0x0024;
        NearCall(cs1, 0x0C5B, unknown_017E_94A7_0AC87Entry);
        AX = DsGlobals.Word1FB7;
        (EAX, ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x0C61, () => unknown_017E_463D_05E1D());
        NearCall(cs1, 0x0C64, unknown_017E_4530_05D10Entry);
        NearCall(cs1, 0x0C67, unknown_017E_4733_05F13Entry);
        NearCall(cs1, 0x0C6A, unknown_017E_4553_05D33Entry);
        DsGlobals.Byte5310 = Alu8.Dec(DsGlobals.Byte5310);
        if (SignFlag) {
            DsGlobals.Byte5310 = 7;
            (AX, ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x0C78, () => unknown_017E_321E_049FE());
            NearCall(cs1, 0x0C7B, unknown_017E_4B66_06346Entry);
            DsGlobals.Word0002 = DX;
            DsGlobals.Word0004 = BX;
        }
        CarryFlag = false;
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0CF2_024D2() {
        ushort index = 0;
        ushort count = 0;
        CheckExternalEvents(cs1, 0x0CF2);
        DsGlobals.Word3E0E = 0x9B47;
        CsGlobals.Byte94A5 = 0x2B;
        NearCall(cs1, 0x0D01, unknown_017E_94A4_0AC84Entry);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, _, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x0D04, () => unknown_017E_93E7_0ABC7());
        SI = 0x1580;
        ES = DsGlobals.Word5FF0;
        AX = 2;
        NearCall(cs1, 0x0D11, unknown_017E_96D4_0AEB4Entry);
        SI = 0x1588;
        AX = 3;
        NearCall(cs1, 0x0D1A, unknown_017E_96D4_0AEB4Entry);
        SI = 0x1590;
        NearCall(cs1, 0x0D20, unknown_017E_9580_0AD60Entry);
        NearCall(cs1, 0x0D23, unknown_017E_5092_06872Entry);
        index = 0x547F;
        AX = Alu16.Xor(AX, AX);
        Stack.Push16(DS);
        ES = Stack.Pop16();
        for (count = 8; count != 0; count--) {
            UInt8[ES, index] = AL;
            index += (ushort)(DirectionFlag ? -1 : 1);
        }
        SI = 0x0D5A;
        BP = 3;
        DI = index;
        CX = count;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x0D38, () => unknown_017E_A590_0BD70());
        return unknown_017E_9776_0AF56();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_0D47_02527() {
        CheckExternalEvents(cs1, 0x0D47);
        CsGlobals.Byte94A5 = 0x25;
        DsGlobals.Word47C8 = 0;
        SI = 0x0D5A;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x0D59, () => unknown_017E_A5CA_0BDAA());
        NearReturn();
        return (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_0D47_02527_Asm() {
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_0D47_02527();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBP, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0D5A_0253A() {
        ushort word1;
        ushort flagOperand_0E29 = 0;
        ushort flagOperand_0E31 = 0;
        ushort flagOperand_0E36 = 0;
        CheckExternalEvents(cs1, 0x0D5A);
        SI = 0x547F;
        DsGlobals.Byte5486 -= 1;
        BL = DsGlobals.Byte5486;
        Alu8.Sub(BL, 0x10);
        if (BL <= 0x10) {
            Stack.Push16(0x547F);
            NearCall(cs1, 0x0D6C, unknown_017E_0F27_02707Entry);
            SI = Stack.Pop16();
        }
        UInt16[DS, SI + 4] = Alu16.Dec(UInt16[DS, SI + 4]);
        if (SignFlag) {
            UInt8[DS, SI + 6] = Alu8.Dec(UInt8[DS, SI + 6]);
            if (!SignFlag) {
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x0D8B, () => unknown_017E_AFF2_0C7D2());
                DX = AX;
                BX = (ushort)(AX & 0x007F);
                CarryFlag = BL < 0x60;
                if (BL < 0x60) {
                    CarryFlag = BL < 0x30;
                    if (BL >= 0x30) {
                        (DL, DH) = (DH, DL);
                        DH = (byte)(DH << 1 | DH >> 7);
                        DX &= 0x01FF;
                        CarryFlag = DX < 0x0140;
                        if (DX >= 0x0140) {
                            goto L_0DB9;
                        }
                        AX = (ushort)((BX & 7) + 0x001C);
                        Stack.Push16(SI);
                        SI = Alu16.Xor(SI, SI);
                        NearCall(cs1, 0x0DB8, unknown_017E_9959_0B139Entry);
                        SI = Stack.Pop16();
                    }
                }
            }
            else {
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x0D7A, () => unknown_017E_AFF2_0C7D2());
                AL &= 0x7F;
                UInt8[DS, SI + 6] = AL;
                AL = AH;
                CarryFlag = false;
                AH = 0;
                UInt16[DS, SI + 4] = AX;
            }
        }
    L_0DB9:
        UInt8[DS, SI] = Alu8.Dec(UInt8[DS, SI]);
        if (SignFlag) {
            NearCall(cs1, 0x0DC0, unknown_017E_0E47_02627Entry);
        }
        DI = 0x47CA;
        CX = DsGlobals.Word47C8;
        if (CX == 0) {
            return NearRet();
        }
        do {
            CheckExternalEvents(cs1, 0x0DC8);
            AX = UInt16[DS, DI + 8];
            DX = UInt16[DS, DI + 0x0A];
            Stack.Push16(CX);
            AuxiliaryFlag = AluFlags.SubAuxiliary8(AL, 0x14);
            if (AL < 0x14) {
                AX >>= 1;
                AX = Alu16.Shr(AX, 1);
                DsGlobals.Word0000 = Alu16.Rol(DsGlobals.Word0000, 1);
                AX = (ushort)(AX << 1 | (CarryFlag ? 1 : 0));
                DsGlobals.Word0000 = Alu16.Rol(DsGlobals.Word0000, 1);
                AX = Alu16.Rcl(AX, 1);
            }
            else {
                Alu8.Sub(AL, 0x1C);
                if (AL < 0x1C) {
                    BX = UInt16[DS, DI + 0x0D];
                    (ECX, DX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x0DE4, () => unknown_017E_0EED_026CD());
                    (BL, BH) = (BH, BL);
                    (DL, DH) = (DH, DL);
                    (ECX, DX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x0DEB, () => unknown_017E_0EED_026CD());
                    (BL, BH) = (BH, BL);
                    (DL, DH) = (DH, DL);
                    UInt16[DS, DI + 0x0D] = BX;
                    AX = DsGlobals.Word0000;
                    AX = (ushort)(AX << 1 | AX >> 15);
                    AX = (ushort)(AX << 1 | AX >> 15);
                    AX = (ushort)(AX << 1 | AX >> 15);
                    DsGlobals.Word0000 = AX;
                    AX &= 7;
                    AL = Alu8.Add(AL, 0x14);
                }
                else {
                    AX++;
                    Alu8.Sub(AL, 0x2D);
                    if (AL <= 0x2D) {
                        goto L_0E15;
                    }
                    goto L_0E3B;
                }
            }
        L_0E15:
            UInt16[DS, DI + 8] = AX;
            BL = DH;
            AX = BX;
            word1 = (ushort)(short)(sbyte)AL;
            BX = word1;
            AX = DX;
            AX = (ushort)(short)(sbyte)AL;
            DX = AX;
            Stack.Push16(DI);
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x0E28, () => unknown_017E_99AF_0B18F());
            DI = Stack.Pop16();
            flagOperand_0E29 = UInt16[DS, DI];
            Alu16.Sub(flagOperand_0E29, 0x0140);
            if (flagOperand_0E29 < 0x0140) {
                AX = 0;
                flagOperand_0E31 = UInt16[DS, DI + 4];
                Alu16.Sub(flagOperand_0E31, 0);
                if ((short)flagOperand_0E31 >= 0) {
                    flagOperand_0E36 = UInt16[DS, DI + 6];
                    Alu16.Sub(flagOperand_0E36, 0);
                    if ((short)flagOperand_0E36 >= 0) {
                        goto L_0E40;
                    }
                }
            }
        L_0E3B:
            Stack.Push16(DI);
            NearCall(cs1, 0x0E3F, unknown_017E_98D8_0B0B8Entry);
            DI = Stack.Pop16();
        L_0E40:
            CX = Stack.Pop16();
            DI = Alu16.Add(DI, 0x0011);
            CX--;
        } while (CX != 0);
        return NearRet();
    }

    /// <summary>Inputs: AH, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0E47_02627() {
        ushort flagOperand_0E4C = 0;
        ushort flagOperand_0E58 = 0;
        CheckExternalEvents(cs1, 0x0E47);
        UInt8[DS, SI + 1] = Alu8.Dec(UInt8[DS, SI + 1]);
        if (SignFlag) {
            flagOperand_0E4C = DsGlobals.Word0000;
            Alu16.And(flagOperand_0E4C, 3);
            if ((flagOperand_0E4C & 3) == 0) {
                UInt8[DS, SI + 7] = 0x0B;
                flagOperand_0E58 = DsGlobals.Word0000;
                Alu16.And(flagOperand_0E58, 0x000C);
                if ((flagOperand_0E58 & 0x000C) == 0) {
                    UInt8[DS, SI + 7] = 0x11;
                }
            }
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x0E67, () => unknown_017E_AFF2_0C7D2());
            CX = AX;
            BX = 7;
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x0E6F, () => unknown_017E_AFDD_0C7BD());
            UInt8[DS, SI + 1] = AL;
            if (AL >= 4) {
                CH |= 0x40;
            }
            UInt16[DS, SI + 2] = CX;
        }
        UInt8[DS, SI] = 8;
        AL = UInt8[DS, SI + 2];
        DI = AX;
        BL = UInt8[DS, SI + 3];
        AX &= 0x0010;
        if (AX != 0) {
            AL = UInt8[DS, SI + 3];
            AH = AL;
            AX &= 0xC03F;
            if ((AH & 0x40) != 0) {
                DsGlobals.Word0000 = Alu16.Rol(DsGlobals.Word0000, 1);
                if (CarryFlag) {
                    CL = 0x0A;
                    if ((sbyte)AH < 0) {
                        CL = 0xF6;
                    }
                    AL += CL;
                    if ((sbyte)AL < 0) {
                        AH ^= 0x80;
                        AL = 0;
                    }
                    if (AL >= 0x40) {
                        AX = (ushort)(0x3F | (byte)((byte)(AX >> 8) ^ 0x80) << 8);
                    }
                    AH |= AL;
                    UInt8[DS, SI + 3] = AH;
                }
            }
            AL = Alu8.Add(AL, 0xE0);
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x0ED2, () => unknown_017E_4AF8_062D8());
            DH = BL;
            SI = DX;
            AX = 0x0014;
        }
        else {
            BX &= 6;
            SI = UInt16[DS, BX + 0x15A8];
            BX += BX;
            AX += BX;
            AL += 4;
        }
        DI = Alu16.And(DI, 0x000C);
        BX = UInt16[DS, DI + 0x159A];
        DX = UInt16[DS, DI + 0x1598];
        NearCall(cs1, 0x0EE7, unknown_017E_9959_0B139Entry);
        UInt16[DS, DI + 0x0D] = 0;
        return NearRet();
    }

    /// <summary>Inputs: ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: ECX, DX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, ushort result2, ushort result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_0EED_026CD() {
        CheckExternalEvents(cs1, 0x0EED);
        AX = 0;
        AL = DL;
        if ((sbyte)AL < 0) {
            AL = (byte)(-AL + BL);
            AX = (ushort)(AX >> 1 | AX << 15);
            AX = (ushort)(AX >> 1 | AX << 15);
            AX = (ushort)(AX >> 1 | AX << 15);
            AX = (ushort)(AX >> 1 | AX << 15);
            AX = (ushort)(AX >> 1 | AX << 15);
            AH >>= 3;
            BL = AH;
            AL = Alu8.Sub(0, AL);
            CarryFlag = AL != 0;
            DL = AL;
            NearReturn();
            return (ECX, DX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
        }
        AuxiliaryFlag = AluFlags.AddAuxiliary8(AL, BL);
        AL += BL;
        AX = (ushort)(AX >> 1 | AX << 15);
        AX = (ushort)(AX >> 1 | AX << 15);
        AX = (ushort)(AX >> 1 | AX << 15);
        AX = (ushort)(AX >> 1 | AX << 15);
        AX = (ushort)(AX >> 1 | AX << 15);
        AH >>= 2;
        AH = Alu8.Shr(AH, 1);
        BL = AH;
        DL = AL;
        NearReturn();
        return (ECX, DX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_0EED_026CD_Asm() {
        (ECX, DX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_0EED_026CD();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0F27_02707() {
        CheckExternalEvents(cs1, 0x0F27);
        AL = BL;
        BX = 0x0180;
        CX = 0x0054;
        DX = 0x3A30;
        if (!ZeroFlag) {
            DX = 0x39DC;
            Alu8.Sub(AL, 0x0A);
            if (AL == 0x0A) {
                goto L_0F40;
            }
            ushort targetSegment_0F3B = DsGlobals.Word44A2;
            ushort targetOffset_0F3B = DsGlobals.Word44A0;
            if (targetSegment_0F3B != cs2 || targetOffset_0F3B != 0x0175) {
                throw FailAsUntested($"Untested far call target {targetSegment_0F3B:X4}:{targetOffset_0F3B:X4} at 017E:0F3B");
            }
            FarCall(cs1, 0x0F3F, cs2, unknown_1CFC_0175_1D135Entry);
            return NearRet();
        }
    L_0F40:
        Stack.Push16(DS);
        ES = Stack.Pop16();
        ushort targetSegment_0F42 = DsGlobals.Word440E;
        ushort targetOffset_0F42 = DsGlobals.Word440C;
        if (targetSegment_0F42 != cs2 || targetOffset_0F42 != 0x0106) {
            throw FailAsUntested($"Untested far call target {targetSegment_0F42:X4}:{targetOffset_0F42:X4} at 017E:0F42");
        }
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = FarCall(cs1, 0x0F46, cs2, () => unknown_1CFC_0106_1D0C6());
        NearCall(cs1, 0x0F49, unknown_017E_9439_0AC19Entry);
        DX = 0x3988;
        ushort targetSegment_0F4C = DsGlobals.Word449E;
        ushort targetOffset_0F4C = DsGlobals.Word449C;
        if (targetSegment_0F4C != cs2 || targetOffset_0F4C != 0x0172) {
            throw FailAsUntested($"Untested far call target {targetSegment_0F4C:X4}:{targetOffset_0F4C:X4} at 017E:0F4C");
        }
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = FarCall(cs1, 0x0F50, cs2, () => unknown_1CFC_0172_1D132());
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0F51_02731() {
        byte flagOperand_0F63 = 0;
        CheckExternalEvents(cs1, 0x0F51);
        NearCall(cs1, 0x0F54, unknown_017E_0F8E_0276EEntry);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x0F57, () => unknown_017E_10E2_028C2());
        NearCall(cs1, 0x0F5A, unknown_017E_102B_0280BEntry);
        (AH, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x0F5D, () => unknown_017E_A5BE_0BD9E());
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x0F60, () => unknown_017E_86BB_09E9B());
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x0F63, () => unknown_017E_86BB_09E9B());
        flagOperand_0F63 = DsGlobals.Byte3EBF;
        Alu8.And(flagOperand_0F63, 0x60);
        if ((flagOperand_0F63 & 0x60) == 0) {
            AX = Alu16.Xor(AX, AX);
            ES = 0;
            AX = Segment0000Globals.Word046C;
            DsGlobals.Word5E43 = AX;
            DsGlobals.Word5E45 = AX;
            DsGlobals.Word5E47 = AX;
        }
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBX, EBP, ESI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_0F8E_0276E() {
        ushort index = 0;
        ushort index2 = 0;
        ushort count = 0;
        CheckExternalEvents(cs1, 0x0F8E);
        NearCall(cs1, 0x0F91, unknown_017E_845D_09C3DEntry);
        Stack.Push16(CS);
        ES = Stack.Pop16();
        DI = 0x3418;
        SI = 0x0052;
        NearCall(cs1, 0x0F9C, unknown_017E_BA15_0D1F5Entry);
        index = 0x3418;
        index2 = 0xC40C;
        Stack.Push16(DS);
        ES = Stack.Pop16();
        for (count = 4; count != 0; count--) {
            UInt16[ES, index2] = UInt16[CS, index];
            index += (ushort)(DirectionFlag ? -2 : 2);
            index2 += (ushort)(DirectionFlag ? -2 : 2);
        }
        UInt16[CS, index] = Alu16.Add(UInt16[CS, index], 0x3420);
        DI = 0x63DE;
        SI = 0x004E;
        CX = count;
        NearCall(cs1, 0x0FB8, unknown_017E_BA15_0D1F5Entry);
        CX = 0x018C;
        SI = DI;
        do {
            CheckExternalEvents(cs1, 0x0FBD);
            AX = UInt16[DS, SI];
            SI += (ushort)(DirectionFlag ? -2 : 2);
            (AH, AL) = (AL, AH);
            UInt16[ES, DI] = AX;
            DI += (ushort)(DirectionFlag ? -2 : 2);
            CX--;
        } while (CX != 0);
        DI = 0x6316;
        CX = 0x0063;
        SI = 0x63E0;
        do {
            CheckExternalEvents(cs1, 0x0FCC);
            BX = (ushort)(UInt16[DS, SI] << 1);
            (AX, DX) = Div16(divisor: BX, dividend: 0x00010000);
            AX = (ushort)(AX + (UInt16[DS, SI] < DX ? 1 : 0));
            UInt16[ES, DI] = AX;
            DI += (ushort)(DirectionFlag ? -2 : 2);
            SI = Alu16.Add(SI, 8);
            CX--;
        } while (CX != 0);
        SI = 0x0053;
        NearCall(cs1, 0x0FE8, unknown_017E_BA15_0D1F5Entry);
        AX = DI;
        AX = Alu16.Add(AX, 0x62FC);
        DsGlobals.Word60C7 = AX;
        DsGlobals.Word60C9 = ES;
        Stack.Push16(DS);
        ES = Stack.Pop16();
        DI = 0x552D;
        SI = 0x004F;
        NearCall(cs1, 0x0FFF, unknown_017E_BA15_0D1F5Entry);
        DI = 0xC418;
        SI = 0x0050;
        NearCall(cs1, 0x1008, unknown_017E_BA15_0D1F5Entry);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x100B, () => unknown_017E_10D2_028B2());
        DI = 0xDD7C;
        SI = 0x0051;
        NearCall(cs1, 0x1014, unknown_017E_BA15_0D1F5Entry);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x1017, () => unknown_017E_10D2_028B2());
        SI = 0x003F;
        NearCall(cs1, 0x101D, unknown_017E_BA15_0D1F5Entry);
        DsGlobals.Word53EE = DI;
        DsGlobals.Word53F0 = ES;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x1028, () => unknown_017E_10D2_028B2());
        return unknown_017E_94A0_0AC80();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: AH, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_102B_0280B() {
        ushort index = 0;
        ushort count = 0;
        byte byte1;
        byte flagOperand_1089 = 0;
        byte flagOperand_10A0 = 0;
        CheckExternalEvents(cs1, 0x102B);
        AX = 0x003A;
        NearCall(cs1, 0x1031, unknown_017E_94A7_0AC87Entry);
        ES = DS;
        index = 0x66F6;
        Stack.Push16(0x66F6);
        AX = 7;
        for (count = 0x0100; count != 0; count--) {
            UInt16[ES, index] = AX;
            index += (ushort)(DirectionFlag ? -2 : 2);
        }
        DI = Stack.Pop16();
        SI = DsGlobals.Word5FD7;
        ES = DsGlobals.Word5FD9;
        CX = 0xC5F9;
        do {
            CheckExternalEvents(cs1, 0x1047);
            AL = UInt8[ES, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            BX = AX;
            CarryFlag = (BX & 0x8000) != 0;
            BX <<= 1;
            UInt16[DS, BX + DI] = Alu16.Inc(UInt16[DS, BX + DI]);
            CX--;
        } while (CX != 0);
        SI = 0x00D5;
        do {
            CheckExternalEvents(cs1, 0x1054);
            DX = UInt16[DS, SI + 2];
            BX = UInt16[DS, SI + 4];
            (ECX, EDX, EBP, SI, DI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x105D, () => unknown_017E_8997_0A177());
            UInt16[DS, SI + 2] = DX;
            UInt16[DS, SI + 6] = DI;
            UInt8[ES, DI] |= 0x40;
            ES = DsGlobals.Word5FD9;
            byte1 = UInt8[ES, DI];
            UInt8[DS, SI + 0x11] = byte1;
            BX = 0;
            BL = byte1;
            BX <<= 1;
            AX = (ushort)(UInt16[DS, BX + 0x66F6] >> 4);
            UInt8[DS, SI + 0x12] = AL;
            SI += 0x001D;
            flagOperand_1089 = UInt8[DS, SI];
            Alu8.Sub(flagOperand_1089, 0xFF);
        } while (flagOperand_1089 != 0xFF);
        DI = 0x00D5;
        do {
            CheckExternalEvents(cs1, 0x1091);
            BP = 0x10A6;
            DX = UInt16[DS, DI + 2];
            BX = UInt16[DS, DI + 4];
            (AH, ECX, EDX, EBX, EBP, ESI, DI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x109D, () => unknown_017E_58F7_070D7());
            DI += 0x001D;
            flagOperand_10A0 = UInt8[DS, DI];
            Alu8.Sub(flagOperand_10A0, 0xFF);
        } while (flagOperand_10A0 != 0xFF);
        return NearRet();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, DI, ES, DS, FS, GS, DF. Outputs: DS. Changes: all.</summary>
    public virtual ushort unknown_017E_10A6_02886() {
        CheckExternalEvents(cs1, 0x10A6);
        UInt16[DS, SI + 4] = DI;
        UInt16[DS, SI + 6] = DX;
        UInt16[DS, SI + 8] = BX;
        AL = UInt8[DS, DI];
        AH = UInt8[DS, SI + 0x13];
        AX &= 0x700F;
        if (AL > 3) {
            AH ^= 0x80;
            if (AL > 5) {
                AH ^= 0x80;
                if (AL > 9) {
                    AH ^= 0x80;
                }
            }
        }
        AL = Alu8.Or(AL, AH);
        UInt8[DS, SI + 0x13] = AL;
        NearReturn();
        return DS;
    }

    public virtual Action unknown_017E_10A6_02886_Asm() {
        DS = unknown_017E_10A6_02886();
        return Returned;
    }

    /// <summary>Inputs: EDX, EBX, EBP, ESI, DI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_10D2_028B2() {
        CheckExternalEvents(cs1, 0x10D2);
        CX = UInt16[ES, DI];
        CX = Alu16.Shr(CX, 1);
        BX = DI;
        do {
            CheckExternalEvents(cs1, 0x10D9);
            AX = UInt16[ES, DI];
            AX = Alu16.Add(AX, BX);
            UInt16[ES, DI] = AX;
            DI += (ushort)(DirectionFlag ? -2 : 2);
            CX--;
        } while (CX != 0);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_10D2_028B2_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_10D2_028B2();
        return Returned;
    }

    /// <summary>Inputs: EAX, EDX, EBX, EBP, ESI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_10E2_028C2() {
        CheckExternalEvents(cs1, 0x10E2);
        Stack.Push16(DS);
        ES = Stack.Pop16();
        SI = 0x2038;
        DI = 0x60DA;
        CX = 0x011E;
        while (true) {
            CheckExternalEvents(cs1, 0x10F4);
            AX = SI;
            UInt16[ES, DI] = AX;
            DI += (ushort)(DirectionFlag ? -2 : 2);
            CX--;
            if (CX == 0) {
                break;
            }
            do {
                CheckExternalEvents(cs1, 0x10EF);
                AL = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                Alu8.Sub(AL, 0xFF);
            } while (AL != 0xFF);
        }
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_10E2_028C2_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_10E2_028C2();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_121C_029FC() {
        CheckExternalEvents(cs1, 0x121C);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_121C_029FC_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_121C_029FC();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13) unknown_017E_129B_02A7B() {
        byte flagOperand_129F = 0;
        CheckExternalEvents(cs1, 0x129B);
        Alu8.Sub(AL, 4);
        if (AL == 4) {
            flagOperand_129F = DsGlobals.Byte0026;
            Alu8.Sub(flagOperand_129F, 0x15);
            if (flagOperand_129F >= 0x15) {
                VerifySpeculativeRunOrFail(cs1, 0x12A6, SpeculativeRun_12A6);
                Alu8.Sub(DsGlobals.Byte0026, 0x20);
                NearReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag);
            }
        }
        CarryFlag = false;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_129B_02A7B_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag) = unknown_017E_129B_02A7B();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_13C4_02BA4() {
        CheckExternalEvents(cs1, 0x13C4);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x13C7, () => unknown_017E_7C9B_0947B());
        NearCall(cs1, 0x13CA, unknown_017E_29F9_041D9Entry);
        ES = DsGlobals.Word5FF4;
        Stack.Push16(DS);
        DS = DsGlobals.Word5FF0;
        DX = Alu16.Xor(DX, DX);
        BX = 0x0032;
        BP = 3;
        ushort targetSegment_13DB = SsUInt16[0x449A];
        ushort targetOffset_13DB = SsUInt16[0x4498];
        if (targetSegment_13DB != cs2 || targetOffset_13DB != 0x016F) {
            throw FailAsUntested($"Untested far call target {targetSegment_13DB:X4}:{targetOffset_13DB:X4} at 017E:13DB");
        }
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag) = FarCall(cs1, 0x13E0, cs2, () => unknown_1CFC_016F_1D12F());
        DS = Stack.Pop16();
        NearCall(cs1, 0x13E4, unknown_017E_97A2_0AF82Entry);
        SI = 0x3A8C;
        AX = 0x0027;
        NearCall(cs1, 0x13ED, unknown_017E_94A7_0AC87Entry);
        NearCall(cs1, 0x13F0, unknown_017E_9580_0AD60Entry);
        NearCall(cs1, 0x13F3, unknown_017E_9439_0AC19Entry);
        return unknown_017E_9836_0B016();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Does not return.</summary>
    public virtual Action unknown_017E_146D_02C4D() {
        CheckExternalEvents(cs1, 0x146D);
        VerifySpeculativeEntryOrFail(cs1, 0x146D, Signature_146D_push);
        Stack.Push16(DsGlobals.Word3E0C);
        VerifySpeculativeEntryOrFail(cs1, 0x1471, Signature_1471_call);
        NearCall(cs1, 0x1474, unknown_017E_94A0_0AC80Entry);
        throw FailAsUntested("Untested return from call at 017E:1471");
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_20D3_038B3() {
        byte flagOperand_20EA = 0;
        CheckExternalEvents(cs1, 0x20D3);
        SI = DsGlobals.Word10BE;
        Alu16.Sub(SI, 0x00D5);
        if (SI >= 0x00D5) {
            AX = Alu16.Xor(AX, AX);
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x20E2, () => unknown_017E_52AF_06A8F());
            Alu16.Sub(AX, 4);
            if (AX <= 4) {
                if (AX == 4) {
                    VerifySpeculativeEntryOrFail(cs1, 0x20E9, Signature_20E9_dec);
                    AX--;
                }
                flagOperand_20EA = DsGlobals.Byte141C;
                Alu8.Sub(flagOperand_20EA, AL);
                if (flagOperand_20EA != AL) {
                    DsGlobals.Byte141C = AL;
                    AX = Alu16.Add(AX, 0x0041);
                    Stack.Push16(DS);
                    ES = Stack.Pop16();
                    DI = 0xE97C;
                    SI = AX;
                    NearCall(cs1, 0x2100, unknown_017E_BA15_0D1F5Entry);
                    (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x2103, () => unknown_017E_10D2_028B2());
                }
            }
        }
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_29F9_041D9() {
        ushort result6 = 0;
        byte byte1 = 0;
        byte flagOperand_2A0B = 0;
        byte flagOperand_2C2A = 0;
        byte flagOperand_2C31 = 0;
        byte flagOperand_2C38 = 0;
        byte flagOperand_2C4C = 0;
        byte flagOperand_2A25 = 0;
        byte flagOperand_2A67 = 0;
        CheckExternalEvents(cs1, 0x29F9);
        NearCall(cs1, 0x29FC, unknown_017E_4465_05C45Entry);
        DsGlobals.Word5377 = 0;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x2A05, () => unknown_017E_509A_0687A());
        NearCall(cs1, 0x2A08, unknown_017E_9796_0AF76Entry);
        AX = 0xFFFF;
        flagOperand_2A0B = DsGlobals.Byte0006;
        Alu8.Sub(flagOperand_2A0B, 0xFF);
        if (flagOperand_2A0B != 0xFF) {
            DX = DsGlobals.Word0002;
            (AH, ECX, EDX, EBX, EBP, result6, EDI, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x2A18, () => unknown_017E_30E8_048C8());
            AL = UInt8[DS, result6];
            SI = (ushort)(result6 + (ushort)(DirectionFlag ? -1 : 1));
        }
        AX = Alu16.Or(AX, AX);
        if ((short)AX < 0) {
            goto L_2A20;
        }
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x2BF4, () => unknown_017E_2CEB_044CB());
        BX = DsGlobals.Word0002;
        Alu16.Sub(BX, 0x2005);
        if (BX != 0x2005) {
            BL = Alu8.Dec(BL);
        }
        if (ZeroFlag) {
            Stack.Push16(AX);
            byte1 = DsGlobals.Byte0006;
            Alu8.Sub(byte1, 0x20);
            if (byte1 != 0x20) {
                Alu8.Sub(byte1, 0x21);
                if (byte1 != 0x21) {
                    Alu8.Sub(byte1, 0x30);
                    if (byte1 == 0x30) {
                        goto L_2C17;
                    }
                    AL = byte1;
                    NearCall(cs1, 0x2C15, unknown_017E_2A2C_0420CEntry);
                    goto L_2C1A;
                }
            }
        L_2C17:
            AL = byte1;
            NearCall(cs1, 0x2C1A, unknown_017E_2AA3_04283Entry);
        L_2C1A:
            AX = Stack.Pop16();
            Alu8.Sub(AL, 0x81);
            if (AL == 0x81) {
                VerifySpeculativeRunOrFail(cs1, 0x2C1F, SpeculativeRun_2C1F);
                DI = DsGlobals.Word10BE;
                AL = UInt8[DS, DI];
                AL = Alu8.Or(AL, 0x80);
            }
        }
        NearCall(cs1, 0x2C2A, unknown_017E_2D51_04531Entry);
        flagOperand_2C2A = DsGlobals.Byte11D7;
        Alu8.Sub(flagOperand_2C2A, 0);
        if (flagOperand_2C2A == 0) {
            return unknown_017E_2C7E_0445E();
        }
        flagOperand_2C31 = DsGlobals.Byte0002;
        Alu8.Sub(flagOperand_2C31, 1);
        if (flagOperand_2C31 != 1) {
            return unknown_017E_2C7D_0445D_Asm();
        }
        flagOperand_2C38 = DsGlobals.Byte537B;
        Alu8.Sub(flagOperand_2C38, 0xFF);
        if (flagOperand_2C38 == 0xFF) {
            return unknown_017E_2C7D_0445D_Asm();
        }
        CL = DsGlobals.Byte52F4;
        CH = Alu8.Xor(CH, CH);
        if (CX == 0) {
            return unknown_017E_2C7D_0445D_Asm();
        }
        VerifySpeculativeEntryOrFail(cs1, 0x2C47, Signature_2C47_mov);
        DsGlobals.Byte537B = 0;
        VerifySpeculativeRunOrFail(cs1, 0x2C4C, SpeculativeRun_2C4C);
        flagOperand_2C4C = DsGlobals.Byte53E6;
        Alu8.And(flagOperand_2C4C, 0x81);
        if ((flagOperand_2C4C & 0x81) != 0) {
            return unknown_017E_2C7D_0445D_Asm();
        }
        else {
            return unknown_017E_2C53_04433();
        }
    L_2A20:
        DsGlobals.Byte53E6 |= 1;
        flagOperand_2A25 = DsGlobals.Byte11D2;
        Alu8.And(flagOperand_2A25, 3);
        if ((flagOperand_2A25 & 3) == 0) {
            return unknown_017E_2A2C_0420C();
        }
        NearCall(cs1, 0x2A61, unknown_017E_2A74_04254Entry);
        NearCall(cs1, 0x2A64, unknown_017E_9776_0AF56Entry);
        NearCall(cs1, 0x2A67, unknown_017E_2A48_04228Entry);
        flagOperand_2A67 = DsGlobals.Byte3977;
        Alu8.Sub(flagOperand_2A67, 0);
        if (flagOperand_2A67 != 0) {
            return unknown_017E_2AA2_04282_Asm();
        }
        VerifySpeculativeEntryOrFail(cs1, 0x2A6E, Signature_2A6E_call);
        NearCall(cs1, 0x2A71, unknown_017E_411E_058FEEntry);
        throw FailAsUntested("Untested return from call at 017E:2A6E");
    }

    /// <summary>Inputs: AX, EBX, EBP, ESI, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_2A2C_0420C() {
        ushort index = 0;
        ushort count = 0;
        CheckExternalEvents(cs1, 0x2A2C);
        Stack.Push16(DS);
        ES = Stack.Pop16();
        index = 0x185B;
        count = 0x0384;
        AX = Alu16.Xor(AX, AX);
        while (count != 0) {
            UInt16[ES, index] = AX;
            index += (ushort)(DirectionFlag ? -2 : 2);
            count--;
        }
        DsGlobals.Byte1FC1 = 0x14;
        DsGlobals.Byte11D0 = 0;
        DI = index;
        CX = count;
        NearCall(cs1, 0x2A45, unknown_017E_2A74_04254Entry);
        (AX, ECX, EDX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x2A48, () => unknown_017E_446B_05C4B());
        return unknown_017E_2A48_04228();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBP, ESI, EDI, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_2A48_04228() {
        CheckExternalEvents(cs1, 0x2A48);
        NearCall(cs1, 0x2A4B, unknown_017E_4563_05D43Entry);
        AX = 0x0024;
        NearCall(cs1, 0x2A51, unknown_017E_94A7_0AC87Entry);
        DsGlobals.WordC416 = 0;
        ES = DsGlobals.Word5FEC;
        return unknown_017E_4733_05F13();
    }

    /// <summary>Inputs: EBX, EBP, ESI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_2A74_04254() {
        CheckExternalEvents(cs1, 0x2A74);
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x2A77, () => unknown_017E_4706_05EE6());
        NearCall(cs1, 0x2A7A, unknown_017E_2AA3_04283Entry);
        ES = DsGlobals.Word5FEC;
        SI = 0x66F6;
        DsGlobals.Word66F6 = 0;
        AX = DsGlobals.Word1FBD;
        DsGlobals.Word66F8 = AX;
        DsGlobals.Word66FA = 0x0140;
        DsGlobals.Word66FC = 0x0098;
        AL = 0xBF;
        ushort targetSegment_2A97 = DsGlobals.Word442E;
        ushort targetOffset_2A97 = DsGlobals.Word442C;
        if (targetSegment_2A97 != cs2 || targetOffset_2A97 != 0x011E) {
            throw FailAsUntested($"Untested far call target {targetSegment_2A97:X4}:{targetOffset_2A97:X4} at 017E:2A97");
        }
        FarCall(cs1, 0x2A9B, cs2, unknown_1CFC_011E_1D0DEEntry);
        DI = 0x185B;
        DsGlobals.Word1FC2 = 0x185B;
        return unknown_017E_2AA2_04282_Asm();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_2AA3_04283() {
        ushort word1 = 0;
        byte flagOperand_2AAB = 0;
        byte flagOperand_2AB2 = 0;
        CheckExternalEvents(cs1, 0x2AA3);
        DsGlobals.Byte11D7 = 1;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x2AAB, () => unknown_017E_2B7F_0435F());
        flagOperand_2AAB = DsGlobals.Byte51E1;
        Alu8.Sub(flagOperand_2AAB, 0);
        if (flagOperand_2AAB == 0) {
            NearCall(cs1, 0x2AC8, unknown_017E_2B94_04374Entry);
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x2ACB, () => unknown_017E_2BAB_0438B());
        }
        else {
            VerifySpeculativeRunOrFail(cs1, 0x2AB2, SpeculativeRun_2AB2);
            flagOperand_2AB2 = DsGlobals.Byte51E0;
            Alu8.Sub(flagOperand_2AB2, BL);
            if (flagOperand_2AB2 != BL) {
                VerifySpeculativeEntryOrFail(cs1, 0x2AB8, Signature_2AB8_mov);
                DsGlobals.Byte51E1 = 0x30;
                VerifySpeculativeEntryOrFail(cs1, 0x2ABD, Signature_2ABD_call);
                NearCall(cs1, 0x2AC0, unknown_017E_2B94_04374Entry);
                throw FailAsUntested("Untested return from call at 017E:2ABD");
            }
        }
        AX = 0x0028;
        NearCall(cs1, 0x2AD1, unknown_017E_94A7_0AC87Entry);
        DX = DsGlobals.Word0002;
        AX = 4;
        word1 = 0x001E;
        if (DX != 0x2001 && DX != 0x3001) {
            AX = 0;
            word1 = 0x0014;
        }
        BX = Alu16.Xor(BX, BX);
        CX = 4;
        do {
            CheckExternalEvents(cs1, 0x2AF1);
            BP = word1;
            DX = Alu16.Xor(DX, DX);
            Stack.Push16(CX);
            Stack.Push16(BP);
            do {
                CheckExternalEvents(cs1, 0x2AF5);
                Stack.Push16(AX);
                NearCall(cs1, 0x2AF9, unknown_017E_965D_0AE3DEntry);
                AX = Stack.Pop16();
                DX += 0x0028;
                Alu16.Sub(DX, 0x0140);
            } while (DX < 0x0140);
            word1 = Stack.Pop16();
            CX = Stack.Pop16();
            AX++;
            BX = Alu16.Add(BX, word1);
            CX--;
        } while (CX != 0);
        BP = word1;
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: none. Changes: all.</summary>
    public virtual Action unknown_017E_2B41_04321() {
        byte flagOperand_2B41 = 0;
        CheckExternalEvents(cs1, 0x2B41);
        VerifySpeculativeRunOrFail(cs1, 0x2B41, SpeculativeRun_2B41);
        flagOperand_2B41 = DsGlobals.Byte11D7;
        Alu8.Sub(flagOperand_2B41, 0);
        if (flagOperand_2B41 == 0) {
            return unknown_017E_2B73_04353();
        }
        else {
            return unknown_017E_2B48_04328();
        }
    }

    /// <summary>Inputs: AH, EDX, EBX, EBP, SI, DI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_2B48_04328() {
        byte flagOperand_2B55 = 0;
        CheckExternalEvents(cs1, 0x2B48);
        CX = 0x00F0;
        BX = 0x0180;
        AL = DsGlobals.Byte51E1;
        ushort targetSegment_2B51 = DsGlobals.Word44A2;
        ushort targetOffset_2B51 = DsGlobals.Word44A0;
        if (targetSegment_2B51 != cs2 || targetOffset_2B51 != 0x0175) {
            throw FailAsUntested($"Untested far call target {targetSegment_2B51:X4}:{targetOffset_2B51:X4} at 017E:2B51");
        }
        FarCall(cs1, 0x2B55, cs2, unknown_1CFC_0175_1D135Entry);
        flagOperand_2B55 = DsGlobals.Byte3977;
        Alu8.Sub(flagOperand_2B55, 0);
        if (flagOperand_2B55 == 0) {
            VerifySpeculativeRunOrFail(cs1, 0x2B5C, SpeculativeRun_2B5C);
            DX += 0x00F0;
            CX = 0x002D;
            BX = 0x02D0;
            AL = DsGlobals.Byte51E1;
            throw FailAsUntested("Untested indirect far call at 017E:2B69");
        }
        DsGlobals.Byte51E1 = Alu8.Dec(DsGlobals.Byte51E1);
        if (ZeroFlag) {
            return unknown_017E_2B73_04353();
        }
        return NearRet();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_2B7F_0435F() {
        CheckExternalEvents(cs1, 0x2B7F);
        AX = DsGlobals.Word00CF;
        AH = (byte)(AL >> 2);
        AX &= 0x1C0F;
        BX = 0x3978;
        AL = UInt8[DS, 0x3978 + (ushort)AL];
        AL = Alu8.Add(AL, AH);
        BL = AL;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_2B7F_0435F_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_2B7F_0435F();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_2B94_04374() {
        CheckExternalEvents(cs1, 0x2B94);
        AX = 0x0028;
        return unknown_017E_2B97_04377();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_2BAB_0438B() {
        byte flagOperand_2BB5 = 0;
        CheckExternalEvents(cs1, 0x2BAB);
        CX = 0x00F0;
        BX = 0x0180;
        ushort targetSegment_2BB1 = DsGlobals.Word440E;
        ushort targetOffset_2BB1 = DsGlobals.Word440C;
        if (targetSegment_2BB1 != cs2 || targetOffset_2BB1 != 0x0106) {
            throw FailAsUntested($"Untested far call target {targetSegment_2BB1:X4}:{targetOffset_2BB1:X4} at 017E:2BB1");
        }
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = FarCall(cs1, 0x2BB5, cs2, () => unknown_1CFC_0106_1D0C6());
        flagOperand_2BB5 = DsGlobals.Byte3977;
        Alu8.Sub(flagOperand_2BB5, 0);
        if (flagOperand_2BB5 != 0) {
            NearReturn();
            return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
        }
        VerifySpeculativeRunOrFail(cs1, 0x2BBC, SpeculativeRun_2BBC);
        DX += 0x00F0;
        CX = 0x002D;
        BX = 0x02D0;
        throw FailAsUntested("Untested indirect far call at 017E:2BC6");
    }

    public virtual Action unknown_017E_2BAB_0438B_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_2BAB_0438B();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: AH, EDX, EBX, EBP, SI, DI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (byte result, uint result2, uint result3, uint result4, ushort result5, ushort result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_2BCB_043AB() {
        byte flagOperand_2BD5 = 0;
        CheckExternalEvents(cs1, 0x2BCB);
        CX = 0x00F0;
        BX = 0x0180;
        ushort targetSegment_2BD1 = DsGlobals.Word449E;
        ushort targetOffset_2BD1 = DsGlobals.Word449C;
        if (targetSegment_2BD1 != cs2 || targetOffset_2BD1 != 0x0172) {
            throw FailAsUntested($"Untested far call target {targetSegment_2BD1:X4}:{targetOffset_2BD1:X4} at 017E:2BD1");
        }
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = FarCall(cs1, 0x2BD5, cs2, () => unknown_1CFC_0172_1D132());
        flagOperand_2BD5 = DsGlobals.Byte3977;
        Alu8.Sub(flagOperand_2BD5, 0);
        if (flagOperand_2BD5 != 0) {
            NearReturn();
            return (AH, EDX, EBX, EBP, SI, DI, ES, DS, FS, GS, DirectionFlag);
        }
        VerifySpeculativeRunOrFail(cs1, 0x2BDC, SpeculativeRun_2BDC);
        DX += 0x00F0;
        CX = 0x002D;
        BX = 0x02D0;
        throw FailAsUntested("Untested indirect far call at 017E:2BE6");
    }

    public virtual Action unknown_017E_2BCB_043AB_Asm() {
        (AH, EDX, EBX, EBP, SI, DI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_2BCB_043AB();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_2BEB_043CB() {
        CheckExternalEvents(cs1, 0x2BEB);
        SI = 0x9418;
        return unknown_017E_A5CA_0BDAA();
    }

    public virtual Action unknown_017E_2BEB_043CB_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_2BEB_043CB();
        return Returned;
    }

    /// <summary>Inputs: EAX, CX, DX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_2C75_04455() {
    entrydispatcher:
        CheckExternalEvents(cs1, 0x2C75);
        DX += 0x0046;
        BX = Alu16.Add(BX, 0x000A);
        CX--;
        if (CX != 0) {
            if (JumpDispatcher.Jump(unknown_017E_2C6C_0444CEntry, 0x0000)) {
                goto entrydispatcher;
            }
            return JumpDispatcher.RequiredJumpAsmReturn;
        }
        else {
            return unknown_017E_2C7D_0445D_Asm();
        }
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_2C7E_0445E() {
        CheckExternalEvents(cs1, 0x2C7E);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs1, 0x2C81, () => unknown_017E_2BEB_043CB());
        AX = DsGlobals.Word0002;
        Alu8.Sub(AL, 4);
        if (AL == 4) {
            Alu8.Sub(AH, 0x20);
            if (AH < 0x20) {
                SI = 0x9418;
                BP = 0x000C;
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x2C96, () => unknown_017E_A590_0BD70());
            }
        }
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_2C97_04477() {
        byte flagOperand_2C9D = 0;
        CheckExternalEvents(cs1, 0x2C97);
        DX = 0x0095;
        BX = 0x0039;
        flagOperand_2C9D = DsGlobals.Byte0003;
        Alu8.Sub(flagOperand_2C9D, 0x20);
        if (flagOperand_2C9D >= 0x20) {
            VerifySpeculativeRunOrFail(cs1, 0x2CA4, SpeculativeRun_2CA4);
            DX = 0x00B5;
            BX = 0x0049;
        }
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_2C97_04477_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_2C97_04477();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_2CAB_0448B() {
        CheckExternalEvents(cs1, 0x2CAB);
        AX = Alu16.Xor(AX, AX);
        NearCall(cs1, 0x2CB0, unknown_017E_9665_0AE45Entry);
        DX += 6;
        BX = Alu16.Add(BX, 0x001E);
        AX = 1;
        NearCall(cs1, 0x2CBC, unknown_017E_9665_0AE45Entry);
        DX -= 2;
        BX += 0x0014;
        AL = DsGlobals.Byte537B;
        AH = 0;
        Stack.Push16(AX);
        AL -= 0x0F;
        if ((byte)(AL + 0x0F) < 0x0F) {
            AX = 0;
        }
        if (AL > 5) {
            AL = 5;
        }
        AL = Alu8.Add(AL, 2);
        NearCall(cs1, 0x2CD9, unknown_017E_9665_0AE45Entry);
        DX -= 0x0055;
        BX -= 0x0035;
        AX = Stack.Pop16();
        if (AL >= 0x0E) {
            AL = 0x0E;
        }
        AL = Alu8.Add(AL, 8);
        return unknown_017E_966D_0AE4D();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Outputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_2CEB_044CB() {
        ushort count = 0;
        ushort word1 = 0;
        ushort index = 0;
        CheckExternalEvents(cs1, 0x2CEB);
        Stack.Push16(AX);
        Stack.Push16(DS);
        ES = Stack.Pop16();
        count = 0x002E;
        word1 = 0xFFFF;
        index = 0x5421;
        while (count != 0) {
            UInt16[ES, index] = word1;
            index += (ushort)(DirectionFlag ? -2 : 2);
            count--;
        }
        AX = Stack.Pop16();
        CX = count;
        DI = index;
        NearReturn();
        return (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_2CEB_044CB_Asm() {
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_2CEB_044CB();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_2CFB_044DB() {
        ushort word1 = 0;
        ushort word2 = 0;
        byte flagOperand_2CFB = 0;
        CheckExternalEvents(cs1, 0x2CFB);
        flagOperand_2CFB = DsGlobals.Byte53E6;
        Alu8.Sub(flagOperand_2CFB, 0);
        if ((sbyte)flagOperand_2CFB >= 0) {
            AX = DsGlobals.Word53E2;
            if (AL == 0x0F) {
                VerifySpeculativeEntryOrFail(cs1, 0x2D09, Signature_2D09_add);
                AL += DsGlobals.Byte53B2;
            }
            DI = (ushort)(AX << 2);
            DX = UInt16[DS, DI + 0x5421];
            DX = Alu16.Or(DX, DX);
            if ((short)DX < 0) {
                VerifySpeculativeEntryOrFail(cs1, 0x2D50, Signature_2D50_ret);
                return NearRet();
            }
            Stack.Push16(UInt16[DS, DI + 0x5423]);
            Stack.Push16(DX);
            DsGlobals.Byte53E6 = Alu8.Or(DsGlobals.Byte53E6, 0x80);
            NearCall(cs1, 0x2D28, unknown_017E_29F9_041D9Entry);
            word1 = Stack.Pop16();
            word2 = Stack.Pop16();
            if (word1 >= 0x00F0) {
                VerifySpeculativeEntryOrFail(cs1, 0x2D30, Signature_2D30_mov);
                word1 = 0x00F0;
            }
            Alu16.Sub(word2, 0x0071);
            if (word2 >= 0x0071) {
                VerifySpeculativeEntryOrFail(cs1, 0x2D38, Signature_2D38_mov);
                word2 = 0x0071;
            }
            ES = DsGlobals.Word5FF4;
            Stack.Push16(DS);
            DS = DsGlobals.Word5FF0;
            BP = 6;
            ushort targetSegment_2D47 = SsUInt16[0x449A];
            ushort targetOffset_2D47 = SsUInt16[0x4498];
            if (targetSegment_2D47 != cs2 || targetOffset_2D47 != 0x016F) {
                throw FailAsUntested($"Untested far call target {targetSegment_2D47:X4}:{targetOffset_2D47:X4} at 017E:2D47");
            }
            DX = word1;
            BX = word2;
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag) = FarCall(cs1, 0x2D4C, cs2, () => unknown_1CFC_016F_1D12F());
            DS = Stack.Pop16();
            return unknown_017E_97A2_0AF82();
        }
        VerifySpeculativeEntryOrFail(cs1, 0x2D50, Signature_2D50_ret);
        return NearRet();
    }

    /// <summary>Inputs: AL, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_2D51_04531() {
        ushort word1;
        ushort index;
        ushort index2 = 0;
        byte byte1;
        byte flagOperand_2F09 = 0;
        byte flagOperand_2F18 = 0;
        CheckExternalEvents(cs1, 0x2D51);
        SP -= 0x0018;
        DsGlobals.Word541F = SP;
        AH = 0;
        AX--;
        Stack.Push16(AX);
        AX >>= 4;
        AX = Alu16.Add(AX, 0x0013);
        NearCall(cs1, 0x2D6A, unknown_017E_94A7_0AC87Entry);
        word1 = Stack.Pop16();
        AX = (ushort)((word1 & 0x000F) << 1);
        index = Alu16.Add(0xE97C, AX);
        SI = UInt16[DS, index];
        (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x2D7A, () => unknown_017E_2F6D_0474D());
        while (true) {
            CheckExternalEvents(cs1, 0x2D7A);
            AX = UInt16[DS, SI];
            index2 = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
            if (AX == 0xFFFF) {
                break;
            }
            if ((short)(AX - 0xFFFF) < 0) {
                goto L_2DB9;
            }
            DI = AX;
            AH = (byte)(AH >> 1 & 1);
            AL = UInt8[DS, index2];
            index = (ushort)(index2 + (ushort)(DirectionFlag ? -1 : 1));
            DX = AX;
            AL = UInt8[DS, index];
            SI = (ushort)(index + (ushort)(DirectionFlag ? -1 : 1));
            AH = 0;
            BX = AX;
            byte1 = UInt8[DS, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            Stack.Push16(SI);
            CsGlobals.Byte957F = byte1;
            AX = (ushort)((DI & 0xFDFF) - 1);
            DI &= 0x01FF;
            Alu16.Sub(DI, 1);
            if (DI != 1) {
                goto L_2DA9;
            }
            flagOperand_2F09 = DsGlobals.Byte53E6;
            Alu8.And(flagOperand_2F09, 0x81);
            if ((flagOperand_2F09 & 0x81) == 0) {
                DI = DsGlobals.Word541F;
                DsGlobals.Word541F -= 1;
                flagOperand_2F18 = UInt8[DS, DI];
                Alu8.Sub(flagOperand_2F18, 0xFF);
                if (flagOperand_2F18 != 0xFF) {
                    AL = UInt8[DS, DI];
                    NearCall(cs1, 0x2F22, unknown_017E_2F26_04706Entry);
                }
            }
            SI = Stack.Pop16();
            continue;
        L_2DA9:
            NearCall(cs1, 0x2DAC, unknown_017E_9594_0AD74Entry);
            SI = Stack.Pop16();
            continue;
        L_2DB9:
            Alu8.Sub(AH, 0xC0);
            if (AH == 0xC0) {
                goto L_2DC3;
            }
            SI = index2;
            (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x2DC1, () => unknown_017E_2DE0_045C0());
            continue;
        L_2DC3:
            Stack.Push16(AX);
            ES = DsGlobals.Word5FF0;
            word1 = UInt16[DS, index2];
            index = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
            DX = word1;
            AX = UInt16[DS, index];
            SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
            BX = AX;
            word1 = UInt16[DS, SI];
            index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
            DI = word1;
            AX = UInt16[DS, index];
            SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
            CX = AX;
            AX = Stack.Pop16();
            Stack.Push16(SI);
            BP = 0xFFFF;
            ushort targetSegment_2DD9 = DsGlobals.Word4452;
            ushort targetOffset_2DD9 = DsGlobals.Word4450;
            if (targetSegment_2DD9 != cs2 || targetOffset_2DD9 != 0x0139) {
                throw FailAsUntested($"Untested far call target {targetSegment_2DD9:X4}:{targetOffset_2DD9:X4} at 017E:2DD9");
            }
            ES = FarCall(cs1, 0x2DDD, cs2, () => unknown_1CFC_0139_1D0F9());
            SI = Stack.Pop16();
        }
        CsGlobals.Byte957F = 0;
        SP = Alu16.Add(SP, 0x0018);
        SI = index2;
        return NearRet();
    }

    /// <summary>Inputs: EBP, SI, EDI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, ushort result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_2DE0_045C0() {
        byte byte1;
        ushort index;
        ushort word1;
        ushort word2 = 0;
        ushort word3 = 0;
        ushort result5 = 0;
        ushort word4;
        ushort word5 = 0;
        byte flagOperand_2EA2 = 0;
        CheckExternalEvents(cs1, 0x2DE0);
        DsGlobals.Word3ACB = 0x66F6;
        Stack.Push16(DS);
        ES = Stack.Pop16();
        byte1 = UInt8[DS, SI - 2];
        DsGlobals.Byte5416 = byte1;
        AL = UInt8[DS, SI - 1];
        DsGlobals.Byte5415 = AL;
        byte1 = UInt8[DS, SI];
        index = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
        AX = (ushort)((ushort)(short)(sbyte)byte1 << 4);
        DsGlobals.Word3ACD = AX;
        byte1 = UInt8[DS, index];
        SI = (ushort)(index + (ushort)(DirectionFlag ? -1 : 1));
        AX = (ushort)((ushort)(short)(sbyte)byte1 << 3);
        AX = Alu16.Shl(AX, 1);
        DsGlobals.Word3ACF = AX;
        word1 = UInt16[DS, SI];
        index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        word2 = word1;
        AX = UInt16[DS, index];
        SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
        word3 = AX;
        DsGlobals.Word5417 = word2;
        DsGlobals.Word5419 = word3;
        do {
            CheckExternalEvents(cs1, 0x2E1C);
            DX = word2;
            BX = word3;
            AX = UInt16[DS, SI];
            index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
            Stack.Push16(AX);
            AX = Alu16.And(AX, 0x3FFF);
            DI = AX;
            AX = UInt16[DS, index];
            SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
            CX = AX;
            (EAX, CX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x2E29, () => unknown_017E_2FFD_047DD());
            word2 = DI;
            word3 = CX;
            AX = Stack.Pop16();
            Alu16.And(AX, 0x4000);
        } while ((AX & 0x4000) == 0);
        DsGlobals.Word541B = DI;
        DsGlobals.Word541D = CX;
        DX = DsGlobals.Word5417;
        BX = DsGlobals.Word5419;
        DsGlobals.Word3ACB = 0x66F8;
        Alu16.And(AX, 0x8000);
        if ((AX & 0x8000) != 0) {
            goto L_2E68;
        }
        do {
            CheckExternalEvents(cs1, 0x2E4E);
            AX = UInt16[DS, SI];
            index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
            Stack.Push16(AX);
            AX = Alu16.And(AX, 0x3FFF);
            DI = AX;
            AX = UInt16[DS, index];
            SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
            CX = AX;
            (EAX, CX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x2E5B, () => unknown_017E_2FFD_047DD());
            DX = DI;
            BX = CX;
            AX = Stack.Pop16();
            AX = Alu16.Or(AX, AX);
        } while ((short)AX >= 0);
        DX = DI;
        BX = CX;
    L_2E68:
        DI = DsGlobals.Word541B;
        CX = DsGlobals.Word541D;
        (EAX, CX, EDX, EBP, result5, EDI, _, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x2E73, () => unknown_017E_2FFD_047DD());
        ES = DsGlobals.Word5FF0;
        Stack.Push16(result5);
        BX = DsGlobals.Word5419;
        word4 = (ushort)(DsGlobals.Word541D - BX);
        word5 = 0x66F6;
        CX = word4;
        BP = 0;
        AH = (byte)(DsGlobals.Byte5415 & 0x3E);
        if (AH != 0) {
            BP = 1;
        }
        AL = 2;
        DsGlobals.Word3AD1 = AX;
        AH = DsGlobals.Byte5416;
        AL = 0;
        flagOperand_2EA2 = DsGlobals.Byte5415;
        Alu8.And(flagOperand_2EA2, 1);
        if ((flagOperand_2EA2 & 1) != 0) {
            goto L_2ED7;
        }
        do {
            CheckExternalEvents(cs1, 0x2EA9);
            SI = word5;
            Stack.Push16(CX);
            Stack.Push16(AX);
            word1 = UInt16[DS, SI];
            index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
            DX = word1;
            AX = UInt16[DS, index];
            word5 = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
            CX = AX;
            AX = Stack.Pop16();
            if (DX >= CX) {
                (DX, CX) = (CX, DX);
            }
            CX++;
            CX = Alu16.Sub(CX, DX);
            if (CX != 0) {
                Stack.Push16(word5);
                Stack.Push16(BX);
                SI = DsGlobals.Word3AD1;
                DI = DsGlobals.Word3ACD;
                ushort targetSegment_2EC7 = DsGlobals.Word4496;
                ushort targetOffset_2EC7 = DsGlobals.Word4494;
                if (targetSegment_2EC7 != cs2 || targetOffset_2EC7 != 0x016C) {
                    throw FailAsUntested($"Untested far call target {targetSegment_2EC7:X4}:{targetOffset_2EC7:X4} at 017E:2EC7");
                }
                (AX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = FarCall(cs1, 0x2ECB, cs2, () => unknown_1CFC_016C_1D12C());
                (BX, word5) = Stack.Restore2();
            }
            AX = Alu16.Add(AX, DsGlobals.Word3ACF);
            BX = Alu16.Inc(BX);
            CX = Stack.Pop16();
            CX--;
        } while (CX != 0);
        SI = Stack.Pop16();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag);
    L_2ED7:
        do {
            CheckExternalEvents(cs1, 0x2ED7);
            SI = word5;
            Stack.Push16(CX);
            Stack.Push16(AX);
            word1 = UInt16[DS, SI];
            index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
            DX = word1;
            AX = UInt16[DS, index];
            word5 = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
            CX = AX;
            AX = Stack.Pop16();
            if (DX < CX) {
                VerifySpeculativeEntryOrFail(cs1, 0x2EE4, Signature_2EE4_xchg);
                (DX, CX) = (CX, DX);
            }
            CX = (ushort)(CX - 1 - DX);
            if (CX != 0) {
                CX = Alu16.Sub(0, CX);
                CarryFlag = CX != 0;
                Stack.Push16(word5);
                Stack.Push16(BX);
                SI = DsGlobals.Word3AD1;
                DI = DsGlobals.Word3ACD;
                DirectionFlag = true;
                ushort targetSegment_2EF8 = DsGlobals.Word4496;
                ushort targetOffset_2EF8 = DsGlobals.Word4494;
                if (targetSegment_2EF8 != cs2 || targetOffset_2EF8 != 0x016C) {
                    throw FailAsUntested($"Untested far call target {targetSegment_2EF8:X4}:{targetOffset_2EF8:X4} at 017E:2EF8");
                }
                (AX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, _) = FarCall(cs1, 0x2EFC, cs2, () => unknown_1CFC_016C_1D12C());
                BX = Stack.Pop16();
                word5 = Stack.Pop16();
                DirectionFlag = false;
            }
            AX = Alu16.Add(AX, DsGlobals.Word3ACF);
            BX = Alu16.Inc(BX);
            CX = Stack.Pop16();
            CX--;
        } while (CX != 0);
        SI = Stack.Pop16();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_2DE0_045C0_Asm() {
        (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_2DE0_045C0();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, EDI. Changes: all.</summary>
    public virtual Action unknown_017E_2F26_04706() {
        bool result12 = false;
        CheckExternalEvents(cs1, 0x2F26);
        Stack.Push16(DsGlobals.Word3E0C);
        Stack.Push16(AX);
        AuxiliaryFlag = false;
        AH = 0;
        DI = (ushort)(AX << 1);
        DI = Alu16.Shl(DI, 1);
        UInt16[DS, DI + 0x5421] = DX;
        UInt16[DS, DI + 0x5423] = BX;
        AX = 0x0026;
        NearCall(cs1, 0x2F41, unknown_017E_94A7_0AC87Entry);
        AX = Stack.Pop16();
        CH = AH;
        Alu8.Sub(AL, 0x0F);
        if (AL >= 0x0F) {
            VerifySpeculativeRunOrFail(cs1, 0x2F48, SpeculativeRun_2F48);
            AL = Alu8.Sub(AL, 0x0F);
            DsGlobals.Byte53B2 = AL;
            VerifySpeculativeEntryOrFail(cs1, 0x2F4D, Signature_2F4D_mov);
            AL = 0x0F;
        }
        NearCall(cs1, 0x2F52, unknown_017E_76AC_08E8CEntry);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, result12, DirectionFlag) = NearCall(cs1, 0x2F55, () => unknown_017E_129B_02A7B());
        if (result12) {
            VerifySpeculativeRunOrFail(cs1, 0x2F57, SpeculativeRun_2F57);
            AL = 0x11;
            AuxiliaryFlag = AluFlags.AddAuxiliary16(BX, 0x0035);
            BX += 0x0035;
        }
        AH = CH;
        AL = Alu8.Shl(AL, 1);
        Stack.Push16(AX);
        NearCall(cs1, 0x2F64, unknown_017E_965D_0AE3DEntry);
        AX = Stack.Pop16();
        AX = Alu16.Inc(AX);
        NearCall(cs1, 0x2F69, unknown_017E_9594_0AD74Entry);
        AX = Stack.Pop16();
        return unknown_017E_94A7_0AC87();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, SI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, ushort result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_2F6D_0474D() {
        ushort count = 0;
        ushort index = 0;
        ushort index2;
        ushort index3 = 0;
        CheckExternalEvents(cs1, 0x2F6D);
        Stack.Push16(DS);
        ES = Stack.Pop16();
        AX = 0xFFFF;
        count = 0x0017;
        index = DsGlobals.Word541F;
        while (count != 0) {
            UInt8[ES, index] = AL;
            index += (ushort)(DirectionFlag ? -1 : 1);
            count--;
        }
        DI = DsGlobals.Word541F;
        if (DsGlobals.Byte53BA != 0) {
            VerifySpeculativeRunOrFail(cs1, 0x2F86, SpeculativeRun_2F86);
            AX = DsGlobals.Word53BE;
            if (AX == 0) {
                goto L_2F9A;
            }
            VerifySpeculativeEntryOrFail(cs1, 0x2F8D, Signature_2F8D_push);
            Stack.Push16(SI);
            VerifySpeculativeRunOrFail(cs1, 0x2F8E, SpeculativeRun_2F8E);
            index2 = AX;
            AL = UInt8[CS, index2];
            index3 = (ushort)(index2 + (ushort)(DirectionFlag ? -1 : 1));
            CX = count;
            CL = AL;
            while (CX != 0) {
                UInt8[ES, DI] = UInt8[CS, index3];
                index3 += (ushort)(DirectionFlag ? -1 : 1);
                DI += (ushort)(DirectionFlag ? -1 : 1);
                CX--;
            }
            VerifySpeculativeRunOrFail(cs1, 0x2F97, SpeculativeRun_2F97);
            SI = Stack.Pop16();
            goto L_2FCF;
        }
    L_2F9A:
        DX = (ushort)(DsGlobals.Word0010 ^ DsGlobals.Word000E);
        CX = count;
        CL = UInt8[DS, SI];
        if (CL != 0) {
            CH = DsGlobals.Byte0094;
            CH = Alu8.And(CH, 0x0F);
            AX = 0xFFFF;
            do {
                CheckExternalEvents(cs1, 0x2FB2);
                AuxiliaryFlag = AluFlags.AddAuxiliary16(AX, 1);
                AX++;
                DX = Alu16.Shr(DX, 1);
                if (CarryFlag) {
                    (AX, ECX, DX, EBX, EBP, SI, DI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x2FBA, () => unknown_017E_2FDE_047BE());
                }
                DX = Alu16.Or(DX, DX);
            } while (DX != 0);
            DL = DsGlobals.Byte53B1;
            DX = Alu16.Dec(DX);
            if (!ZeroFlag && SignFlag == OverflowFlag) {
                VerifySpeculativeRunOrFail(cs1, 0x2FC5, SpeculativeRun_2FC5);
                AX = 0x000F;
                AX = 0x0010;
                ParityFlag = false;
                AuxiliaryFlag = true;
                ZeroFlag = false;
                SignFlag = false;
                OverflowFlag = false;
                NearCall(cs1, 0x2FCC, unknown_017E_2FDE_047BE_AsmEntry);
                throw FailAsUntested("Untested return from call at 017E:2FC9");
            }
        }
    L_2FCF:
        AL = UInt8[DS, SI];
        SI += (ushort)(DirectionFlag ? -1 : 1);
        AH = 0;
        DI = DsGlobals.Word541F;
        AX--;
        DI = Alu16.Add(DI, AX);
        DsGlobals.Word541F = DI;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_2F6D_0474D_Asm() {
        (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_2F6D_0474D();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, DX, EBP, SI, DI, ES, DS, FS, GS, DF. Outputs: AX, ECX, DX, EBX, EBP, SI, DI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, ushort result3, uint result4, uint result5, ushort result6, ushort result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_2FDE_047BE() {
        byte flagOperand_2FE8 = 0;
        byte flagOperand_2FF5 = 0;
        CheckExternalEvents(cs1, 0x2FDE);
        BX = AX;
        BL = Alu8.Add(BL, CH);
        do {
            CheckExternalEvents(cs1, 0x2FE2);
            BL = Alu8.Sub(BL, CL);
        } while ((byte)(BL + CL) >= CL);
        BL += CL;
        flagOperand_2FE8 = UInt8[DS, BX + DI];
        Alu8.Sub(flagOperand_2FE8, 0xFF);
        if (flagOperand_2FE8 != 0xFF) {
            VerifySpeculativeEntryOrFail(cs1, 0x2FED, Signature_2FED_mov);
            BX = 0xFFFF;
            do {
                CheckExternalEvents(cs1, 0x2FF0);
                VerifySpeculativeRunOrFail(cs1, 0x2FF0, SpeculativeRun_2FF0);
                BX++;
                Alu8.Sub(BL, CL);
                if (BL >= CL) {
                    NearReturn();
                    return (AX, ECX, DX, EBX, EBP, SI, DI, ES, DS, FS, GS, DirectionFlag);
                }
                VerifySpeculativeRunOrFail(cs1, 0x2FF5, SpeculativeRun_2FF5);
                flagOperand_2FF5 = UInt8[DS, BX + DI];
                Alu8.Sub(flagOperand_2FF5, 0xFF);
            } while (flagOperand_2FF5 != 0xFF);
        }
        UInt8[DS, BX + DI] = AL;
        NearReturn();
        return (AX, ECX, DX, EBX, EBP, SI, DI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_2FDE_047BE_Asm() {
        (AX, ECX, DX, EBX, EBP, SI, DI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_2FDE_047BE();
        return Returned;
    }

    /// <summary>Inputs: EAX, CX, DX, BX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, CX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, ushort result2, uint result3, uint result4, ushort result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_2FFD_047DD() {
        CheckExternalEvents(cs1, 0x2FFD);
        Stack.Save(BX, CX, DX, DI);
        DsGlobals.Word5411 = DX;
        DsGlobals.Word5413 = BX;
        DX -= DI;
        BX = (ushort)-(BX - CX);
        DX = Alu16.Sub(0, DX);
        CarryFlag = DX != 0;
        (EAX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x3014, () => unknown_017E_306A_0484A());
        (DI, DX, CX, BX) = Stack.Restore4();
        NearReturn();
        return (EAX, CX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_2FFD_047DD_Asm() {
        (EAX, CX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_2FFD_047DD();
        return Returned;
    }

    /// <summary>Inputs: EAX, EDX, BX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, ushort result4, uint result5, ushort result6, ushort result7, ushort result8, ushort result9, bool result10) unknown_017E_306A_0484A() {
        ushort word4 = 0;
        ushort index;
        ushort word5;
        ushort word3 = 0;
        ushort word1 = 0;
        ushort word2 = 0;
        unknown_017E_306A_0484AFrame frame = new(Memory, State.SegmentRegisters, SP);
        CheckExternalEvents(cs1, 0x306A);
        Stack.Save(DI, SI);
        if (BX == 0) {
            BX = DsGlobals.Word5413;
            word1 = DX;
            word2 = DsGlobals.Word5411;
            DsGlobals.Word5411 = Alu16.Add(DsGlobals.Word5411, word1);
            if (CarryFlag) {
                word2 += word1;
            }
            index = DsGlobals.Word3ACB;
            AX = word2;
            UInt16[ES, index] = AX;
            DI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
            DI = Alu16.Add(DI, 2);
            DsGlobals.Word3ACB = DI;
            (SI, DI) = Stack.Restore2();
            CX = word1;
            DX = word2;
            NearReturn();
            return (EAX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag);
        }
        word4 = 1;
        if ((short)BX < 0) {
            VerifySpeculativeRunOrFail(cs1, 0x3075, SpeculativeRun_3075);
            BX = (ushort)-BX;
            word4 = 0xFFFF;
        }
        if (DX == 0) {
            word3 = BX;
            BX = DsGlobals.Word5413;
            DX = DsGlobals.Word5411;
            if ((short)word4 >= 0) {
                DsGlobals.Word5413 = Alu16.Add(DsGlobals.Word5413, word3);
            }
            else {
                VerifySpeculativeEntryOrFail(cs1, 0x304A, Signature_304A_sub);
                DsGlobals.Word5413 -= word3;
                VerifySpeculativeRunOrFail(cs1, 0x304E, SpeculativeRun_304E);
                CarryFlag = BX < word3;
                BX -= word3;
            }
            CX = word3;
            CX = Alu16.Inc(CX);
            DI = DsGlobals.Word3ACB;
            AX = DX;
            do {
                CheckExternalEvents(cs1, 0x305D);
                UInt16[ES, DI] = AX;
                DI += (ushort)(DirectionFlag ? -2 : 2);
                DI = Alu16.Add(DI, 2);
                CX--;
            } while (CX != 0);
            DsGlobals.Word3ACB = DI;
            (SI, DI) = Stack.Restore2();
            NearReturn();
            return (EAX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag);
        }
        CX = 1;
        if ((short)DX < 0) {
            CX = 0xFFFF;
            DX = (ushort)-DX;
        }
        Stack.Push16(word4);
        Stack.Push16(CX);
        Stack.Push16(word4);
        Stack.Push16(CX);
        BP = SP;
        SI = BX;
        DI = DX;
        AX = 0;
        AuxiliaryFlag = AluFlags.SubAuxiliary16(DX, BX);
        if (DX <= BX) {
            AuxiliaryFlag = false;
            if (BX == 0) {
                goto L_30E2;
            }
            (DI, SI) = (SI, DI);
            frame.Local12 = 0;
        }
        else {
            frame.Local10 = 0;
        }
        AX = DI;
        CX = DI;
        AX = Alu16.Shr(AX, 1);
        do {
            CheckExternalEvents(cs1, 0x30AA);
            AX += SI;
            if (AX < DI) {
                DX = SsUInt16[BP];
                BX = SsUInt16[BP + 2];
            }
            else {
                AX -= DI;
                DX = SsUInt16[BP + 4];
                BX = SsUInt16[BP + 6];
            }
            DX += DsGlobals.Word5411;
            Alu16.Sub(BX, 1);
            if (BX == 1) {
                Stack.Push16(DI);
                Stack.Push16(AX);
                index = DsGlobals.Word3ACB;
                word5 = DsGlobals.Word5411;
                UInt16[ES, index] = word5;
                DI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
                DI = Alu16.Add(DI, 2);
                DsGlobals.Word3ACB = DI;
                (AX, DI) = Stack.Restore2();
            }
            DsGlobals.Word5411 = DX;
            CX--;
        } while (CX != 0);
    L_30E2:
        SP = Alu16.Add(SP, 8);
        (SI, DI) = Stack.Restore2();
        NearReturn();
        return (EAX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_306A_0484A_Asm() {
        (EAX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_306A_0484A();
        return Returned;
    }

    public readonly struct unknown_017E_306A_0484AFrame(IMemory memory, SegmentRegisters segmentRegisters, ushort entrySp) {
        private readonly GeneratedStackFrame _slots = new(memory, segmentRegisters, entrySp);

        /// <summary>Word at SS:[entry SP - 0x000C].</summary>
        public ushort Local12 { get => _slots.GetWord(-0x000C); set => _slots.SetWord(-0x000C, value); }

        /// <summary>Word at SS:[entry SP - 0x000A].</summary>
        public ushort Local10 { get => _slots.GetWord(-0x000A); set => _slots.SetWord(-0x000A, value); }
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, EDI, DS, FS, GS, DF. Outputs: AH, ECX, EDX, EBX, EBP, SI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (byte result, uint result2, uint result3, uint result4, uint result5, ushort result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_30E8_048C8() {
        CheckExternalEvents(cs1, 0x30E8);
        AX = (ushort)(((byte)(DX >> 8) | 0) << 1);
        SI = UInt16[DS, AX + 0x1396];
        AL = (byte)(DL - 1);
        AH = 5;
        AX = (ushort)((ushort)AL * 5);
        SI = Alu16.Add(SI, AX);
        NearReturn();
        return (AH, ECX, EDX, EBX, EBP, SI, EDI, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_30E8_048C8_Asm() {
        (AH, ECX, EDX, EBX, EBP, SI, EDI, DS, FS, GS, DirectionFlag) = unknown_017E_30E8_048C8();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: AX, ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, ushort result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_321E_049FE() {
        ushort index;
        CheckExternalEvents(cs1, 0x321E);
        DX = DsGlobals.Word0002;
        BX = DsGlobals.Word0004;
        Alu8.Sub(BL, 0x80);
        if (BL != 0x80) {
            (BX, AX) = (AX, BX);
            AX = (ushort)(short)(sbyte)AL;
            (BX, AX) = (AX, BX);
            NearReturn();
            return (AX, ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
        }
        index = DsGlobals.Word10BE;
        DX = UInt16[DS, index + 2];
        SI = index;
        NearReturn();
        return (AX, ECX, EDX, UInt16[DS, index + 4], EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_321E_049FE_Asm() {
        (AX, ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_321E_049FE();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12) unknown_017E_323A_04A1A() {
        ushort flagOperand_3245 = 0;
        CheckExternalEvents(cs1, 0x323A);
        SI = 0x00B8;
        do {
            CheckExternalEvents(cs1, 0x323D);
            SI += 0x001D;
            if (UInt16[DS, SI] == 0xFFFF) {
                goto L_324B;
            }
            flagOperand_3245 = UInt16[DS, SI + 6];
            Alu16.Sub(DI, flagOperand_3245);
        } while (DI != flagOperand_3245);
        NearReturn();
        return (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZeroFlag, DirectionFlag);
    L_324B:
        VerifySpeculativeRunOrFail(cs1, 0x324B, SpeculativeRun_324B);
        SI = Alu16.Or(SI, SI);
        NearReturn();
        return (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_323A_04A1A_Asm() {
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZeroFlag, DirectionFlag) = unknown_017E_323A_04A1A();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, BX, EBP, ESI, DS, FS, GS, DF. Outputs: EDX, BX, EBP, ESI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, ushort result2, uint result3, uint result4, ushort result5, ushort result6, ushort result7, bool result8) unknown_017E_3369_04B49() {
        byte byte1;
        CheckExternalEvents(cs1, 0x3369);
        if (DsGlobals.Byte1FC8 != 0) {
            VerifySpeculativeEntryOrFail(cs1, 0x3363, Signature_3363_dec);
            DsGlobals.Byte1FC8 = Alu8.Dec(DsGlobals.Byte1FC8);
            VerifySpeculativeRunOrFail(cs1, 0x3367, SpeculativeRun_3367);
            CarryFlag = false;
            NearReturn();
            return (EDX, BX, EBP, ESI, DS, FS, GS, DirectionFlag);
        }
        byte1 = (byte)(DsGlobals.Byte11D0 + 0x20);
        Alu8.And(byte1, 0x40);
        CX = 1;
        AX = 8;
        if (!ZeroFlag) {
            VerifySpeculativeEntryOrFail(cs1, 0x337F, Signature_337F_xchg);
            (CX, AX) = (AX, CX);
        }
        (ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x3383, () => unknown_017E_893E_0A11E());
        CX = 8;
        do {
            CheckExternalEvents(cs1, 0x3386);
            AL = UInt8[DS, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            Alu8.And(AL, 0x40);
            if ((AL & 0x40) != 0) {
                goto L_3392;
            }
            SI = Alu16.Add(SI, 2);
            CX--;
        } while (CX != 0);
        CarryFlag = false;
        NearReturn();
        return (EDX, BX, EBP, ESI, DS, FS, GS, DirectionFlag);
    L_3392:
        VerifySpeculativeRunOrFail(cs1, 0x3392, SpeculativeRun_3392);
        DI = UInt16[DS, SI];
        Stack.Push16(CX);
        VerifySpeculativeEntryOrFail(cs1, 0x3395, Signature_3395_push);
        Stack.Push16(SI);
        VerifySpeculativeEntryOrFail(cs1, 0x3396, Signature_3396_call);
        NearCall(cs1, 0x3399, unknown_017E_323A_04A1A_AsmEntry);
        throw FailAsUntested("Untested return from call at 017E:3396");
    }

    public virtual Action unknown_017E_3369_04B49_Asm() {
        (EDX, BX, EBP, ESI, DS, FS, GS, DirectionFlag) = unknown_017E_3369_04B49();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, DS, FS, GS, CF, ZF, DF. Outputs: AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_3F8B_0576B() {
        byte flagOperand_3FEA = 0;
        byte flagOperand_3FFA = 0;
        CheckExternalEvents(cs1, 0x3F8B);
        NearCall(cs1, 0x3F8E, unknown_017E_5092_06872Entry);
        DsGlobals.Byte537B = 0;
        CL = 1;
        while (true) {
            CheckExternalEvents(cs1, 0x3F95);
            Stack.Push16(DsGlobals.Word54BF);
            Stack.Push16(CX);
            NearCall(cs1, 0x3F9D, unknown_017E_97A2_0AF82Entry);
            AX = 0x002A;
            NearCall(cs1, 0x3FA3, unknown_017E_94A7_0AC87Entry);
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x3FA6, () => unknown_017E_93E7_0ABC7());
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x3FA9, () => unknown_017E_2C97_04477());
            AL = DsGlobals.Byte537B;
            AL = Alu8.Sub(AL, 0x0E);
            if (!CarryFlag && !ZeroFlag) {
                CX = Stack.Pop16();
                Stack.Push16(CX);
                CL = Alu8.Or(CL, CL);
                CX = 5;
                if (SignFlag) {
                    VerifySpeculativeEntryOrFail(cs1, 0x3FB9, Signature_3FB9_neg);
                    CX = 0xFFFB;
                    SetStatusFlags(carry: true, parity: false, auxiliary: true, zero: false, sign: true, overflow: false);
                }
                AH = AL;
                do {
                    CheckExternalEvents(cs1, 0x3FBD);
                    CarryFlag = DX < CX;
                    DX -= CX;
                    AH = Alu8.Dec(AH);
                } while (AH != 0);
                AX = (ushort)((short)((ushort)AL * (ushort)AL) >> 1);
                BX = Alu16.Sub(BX, AX);
            }
            NearCall(cs1, 0x3FCC, unknown_017E_2CAB_0448BEntry);
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x3FCF, () => unknown_017E_2C97_04477());
            CL = DsGlobals.Byte52F4;
            CH = Alu8.Xor(CH, CH);
            if (CX != 0) {
                break;
            }
            NearCall(cs1, 0x3FEA, unknown_017E_9836_0B016Entry);
            flagOperand_3FEA = DsGlobals.Byte51E1;
            Alu8.Sub(flagOperand_3FEA, 0);
            if (flagOperand_3FEA != 0) {
                VerifySpeculativeEntryOrFail(cs1, 0x3FF1, Signature_3FF1_call);
                NearCall(cs1, 0x3FF4, unknown_017E_2B41_04321Entry);
                throw FailAsUntested("Untested return from call at 017E:3FF1");
            }
            CX = Stack.Pop16();
            BX = Stack.Pop16();
            DsGlobals.Byte537B += CL;
            flagOperand_3FFA = DsGlobals.Byte537B;
            Alu8.Sub(flagOperand_3FFA, 0x20);
            if (flagOperand_3FFA >= 0x20) {
                return NearRet();
            }
            do {
                CheckExternalEvents(cs1, 0x4001);
                AX = (ushort)(DsGlobals.Word54BF - BX);
                Alu16.Sub(AX, 0x0014);
            } while (AX < 0x0014);
        }
        VerifySpeculativeRunOrFail(cs1, 0x3FD7, SpeculativeRun_3FD7);
        AL = DsGlobals.Byte537B;
        Stack.Push16(AX);
        VerifySpeculativeEntryOrFail(cs1, 0x3FDB, Signature_3FDB_mov);
        DsGlobals.Byte537B = 0;
        VerifySpeculativeEntryOrFail(cs1, 0x3FE0, Signature_3FE0_call);
        NearCall(cs1, 0x3FE3, unknown_017E_2C75_04455Entry);
        throw FailAsUntested("Untested return from call at 017E:3FE0");
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_405A_0583A() {
        byte flagOperand_406D = 0;
        CheckExternalEvents(cs1, 0x405A);
        AX = 0x0037;
        NearCall(cs1, 0x4060, unknown_017E_94A7_0AC87Entry);
        do {
            CheckExternalEvents(cs1, 0x4060);
            BP = 0x4075;
            AX = 0x0021;
            NearCall(cs1, 0x4069, unknown_017E_AFA0_0C780Entry);
            DsGlobals.Byte54A7 += 1;
            flagOperand_406D = DsGlobals.Byte54A7;
            Alu8.Sub(flagOperand_406D, 0x2C);
        } while (flagOperand_406D < 0x2C);
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_4075_05855() {
        CheckExternalEvents(cs1, 0x4075);
        SI = DsGlobals.Word54A9;
        DsGlobals.Word54A9 = Alu16.Add(DsGlobals.Word54A9, 8);
        Stack.Push16(SI);
        NearCall(cs1, 0x4082, unknown_017E_97AA_0AF8AEntry);
        NearCall(cs1, 0x4085, unknown_017E_409E_0587EEntry);
        AL = DsGlobals.Byte54A7;
        Alu8.Sub(AL, 0x16);
        if (AL >= 0x16) {
            Alu8.Sub(AL, 0x18);
            if (AL >= 0x18) {
                Alu8.Sub(AL, 0x25);
                if (AL < 0x25) {
                    NearCall(cs1, 0x4097, unknown_017E_409E_0587EEntry);
                }
            }
            NearCall(cs1, 0x409A, unknown_017E_409E_0587EEntry);
        }
        SI = Stack.Pop16();
        return unknown_017E_9849_0B029();
    }

    /// <summary>Inputs: EDX, EBP, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_409E_0587E() {
        ushort index;
        ushort index2 = 0;
        ushort word1;
        CheckExternalEvents(cs1, 0x409E);
        Stack.Push16(DsGlobals.Word5FD7);
        Stack.Push16(DsGlobals.Word5FD9);
        index = DsGlobals.Word54A9;
        AX = UInt16[DS, index];
        index2 = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
        Alu16.Sub(AX, 0x002C);
        if (AX >= 0x002C) {
            Stack.Push16(AX);
            word1 = (ushort)(DsGlobals.Word53EE + 2);
            DsGlobals.Word5FD7 = word1;
            AX = DsGlobals.Word53F0;
            DsGlobals.Word5FD9 = AX;
            AX = Stack.Pop16();
            AL = Alu8.Sub(AL, 0x2D);
        }
        BX = AX;
        word1 = UInt16[DS, index2];
        index = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
        DX = word1;
        AX = UInt16[DS, index];
        SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
        (BX, AX) = (AX, BX);
        DsGlobals.Word54A9 = SI;
        NearCall(cs1, 0x40D1, unknown_017E_9594_0AD74Entry);
        ushort popStackCheck_40D1 = Stack.Peek16(0);
        ushort popDestinationCheck_40D1 = DsGlobals.Word5FD9;
        ushort poppedValue_40D1 = Stack.Pop16();
        DsGlobals.Word5FD9 = poppedValue_40D1;
        ushort popStackCheck_40D5 = Stack.Peek16(0);
        ushort popDestinationCheck_40D5 = DsGlobals.Word5FD7;
        ushort poppedValue_40D5 = Stack.Pop16();
        DsGlobals.Word5FD7 = poppedValue_40D5;
        return NearRet();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Does not return.</summary>
    public virtual Action unknown_017E_411E_058FE() {
        CheckExternalEvents(cs1, 0x411E);
        VerifySpeculativeEntryOrFail(cs1, 0x411E, Signature_411E_mov);
        DsGlobals.Word52F1 = 0;
        VerifySpeculativeEntryOrFail(cs1, 0x4124, Signature_4124_call);
        NearCall(cs1, 0x4127, unknown_017E_503F_0681FEntry);
        throw FailAsUntested("Untested return from call at 017E:4124");
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_4232_05A12() {
        CheckExternalEvents(cs1, 0x4232);
        DsGlobals.Byte11D3 = 1;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_4232_05A12_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_4232_05A12();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_4465_05C45() {
        CheckExternalEvents(cs1, 0x4465);
        SI = 0x4326;
        return unknown_017E_A5CA_0BDAA_Asm();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBP, ESI, EDI, DS, FS, GS, DF. Outputs: AX, ECX, EDX, EBP, ESI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, bool result10) unknown_017E_446B_05C4B() {
        CheckExternalEvents(cs1, 0x446B);
        NearReturn();
        return (AX, ECX, EDX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_446B_05C4B_Asm() {
        (AX, ECX, EDX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag) = unknown_017E_446B_05C4B();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, DX, EBP, ESI, DS, FS, GS, DF. Outputs: DS. Changes: all.</summary>
    public virtual Action unknown_017E_4530_05D10() {
        CheckExternalEvents(cs1, 0x4530);
        Stack.Push16(DS);
        ES = DsGlobals.Word5FEC;
        DS = DsGlobals.Word5FF4;
        ushort targetSegment_4539 = SsUInt16[0x444A];
        ushort targetOffset_4539 = SsUInt16[0x4448];
        if (targetSegment_4539 != cs2 || targetOffset_4539 != 0x0133) {
            throw FailAsUntested($"Untested far call target {targetSegment_4539:X4}:{targetOffset_4539:X4} at 017E:4539");
        }
        FarCall(cs1, 0x453E, cs2, unknown_1CFC_0133_1D0F3Entry);
        DS = Stack.Pop16();
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, DX, EBP, ESI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_4553_05D33() {
        CheckExternalEvents(cs1, 0x4553);
        Stack.Push16(DS);
        ES = DsGlobals.Word5FEE;
        DS = DsGlobals.Word5FEC;
        ushort targetSegment_455C = SsUInt16[0x444E];
        ushort targetOffset_455C = SsUInt16[0x444C];
        if (targetSegment_455C != cs2 || targetOffset_455C != 0x0136) {
            throw FailAsUntested($"Untested far call target {targetSegment_455C:X4}:{targetOffset_455C:X4} at 017E:455C");
        }
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag) = FarCall(cs1, 0x4561, cs2, () => unknown_1CFC_0136_1D0F6());
        DS = Stack.Pop16();
        return NearRet();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBP, ESI, EDI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_4563_05D43() {
        ushort index = 0;
        ushort count = 0;
        byte flagOperand_457F = 0;
        CheckExternalEvents(cs1, 0x4563);
        index = 0x185B;
        DsGlobals.Word1FC2 = 0x185B;
        count = 0x0384;
        Stack.Push16(DS);
        ES = Stack.Pop16();
        AX = Alu16.Xor(AX, AX);
        while (count != 0) {
            UInt16[ES, index] = AX;
            index += (ushort)(DirectionFlag ? -2 : 2);
            count--;
        }
        DsGlobals.Byte1FC8 = 0;
        DsGlobals.Word1FC6 = 0;
        DsGlobals.Word1FC4 = 0;
        DI = index;
        CX = count;
        (AX, ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x457F, () => unknown_017E_321E_049FE());
        flagOperand_457F = DsGlobals.Byte1FC1;
        Alu8.Sub(flagOperand_457F, 0x14);
        if (flagOperand_457F == 0x14) {
            AX = DsGlobals.Word0004;
            AX = Alu16.Xor(AX, DX);
            DsGlobals.Word1FB9 = AX;
            (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x45B4, () => unknown_017E_8904_0A0E4());
            Stack.Push16(AX);
            (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x45B8, () => unknown_017E_48AB_0608B());
            BP = 0;
            AX = Stack.Pop16();
            Alu8.And(AL, 0x40);
            if ((AL & 0x40) != 0) {
                (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x45C2, () => unknown_017E_323A_04A1A());
                if (ZeroFlag) {
                    AX = (ushort)(UInt16[DS, SI + 2] - DX + 4);
                    if (AX < 8) {
                        (AL, AH) = (AH, AL);
                        AH -= 4;
                        AX <<= 1;
                        DsGlobals.Word1FC6 = AX;
                        AX = Alu16.Xor(AX, AX);
                        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x45E0, () => unknown_017E_52AF_06A8F());
                        BX = 0x2009;
                        AL = UInt8[DS, 0x2009 + (ushort)AL];
                        BP = AX;
                        DsGlobals.Word202E = 0x48BA;
                    }
                }
            }
            AX = 1;
            BX = DsGlobals.Word0004;
            Alu8.Sub(BL, 0x80);
            if (BL == 0x80) {
                BP = Alu16.Xor(BP, BP);
            }
            do {
                CheckExternalEvents(cs1, 0x45FA);
                Stack.Push16(BX);
                Stack.Push16(BP);
                BX ^= DsGlobals.Word0002;
                BX = Alu16.Add(BX, 0x0301);
                DsGlobals.Word1FB9 = BX;
                (EAX, ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x460B, () => unknown_017E_463D_05E1D());
                BP = Stack.Pop16();
                BX = Stack.Pop16();
                AX++;
                BH--;
                if (BH == 0) {
                    DsGlobals.Word1FC4 = BP;
                    BP = 0;
                }
                Alu16.Sub(AX, 0x001E);
            } while (AX < 0x001E);
            return NearRet();
        }
        CX = 1;
        AX = 5;
        Stack.Push16(DsGlobals.Word11D5);
        do {
            CheckExternalEvents(cs1, 0x4590);
            Stack.Push16(AX);
            Stack.Push16(CX);
            Stack.Push16(DX);
            Stack.Push16(BX);
            (AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x4597, () => unknown_017E_461E_05DFE());
            BX = Stack.Pop16();
            DX = Stack.Pop16();
            NearCall(cs1, 0x459C, unknown_017E_4B66_06346Entry);
            CX = Stack.Pop16();
            AX = Stack.Pop16();
            CarryFlag = AluFlags.AddCarry16(CX, 8);
            CX += 8;
            AX = Alu16.Dec(AX);
        } while (AX != 0);
        ushort popStackCheck_45A4 = Stack.Peek16(0);
        ushort popDestinationCheck_45A4 = DsGlobals.Word11D5;
        ushort poppedValue_45A4 = Stack.Pop16();
        DsGlobals.Word11D5 = poppedValue_45A4;
        return NearRet();
    }

    /// <summary>Inputs: ECX, DX, BX, ESI, DS, FS, GS, DF. Outputs: AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_461E_05DFE() {
        CheckExternalEvents(cs1, 0x461E);
        AX = BX;
        AX = Alu16.Xor(AX, DX);
        DsGlobals.Word1FB9 = AX;
        Stack.Push16(CX);
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x4629, () => unknown_017E_8904_0A0E4());
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x462C, () => unknown_017E_48AB_0608B());
        (EDX, BX, EBP, ESI, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x462F, () => unknown_017E_3369_04B49());
        CX = Stack.Pop16();
        AX = CX;
        DX = 8;
        do {
            CheckExternalEvents(cs1, 0x4635);
            (EAX, ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x4638, () => unknown_017E_463D_05E1D());
            AX++;
            DX = Alu16.Dec(DX);
        } while (DX != 0);
        NearReturn();
        return (AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_461E_05DFE_Asm() {
        (AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_461E_05DFE();
        return Returned;
    }

    /// <summary>Inputs: AX, EDX, BX, EBP, ESI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, ushort result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_463D_05E1D() {
        ushort index;
        ushort word1;
        CheckExternalEvents(cs1, 0x463D);
        CX = 4;
        Stack.Push16(DS);
        ES = Stack.Pop16();
        DI = DsGlobals.Word1FC2;
        Stack.Push16(AX);
        (EAX, CX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x464A, () => unknown_017E_48BA_0609A());
        AX = DsGlobals.Word1FB9;
        AL = AH;
        AX &= 0x0038;
        SI = Alu16.Add(0x1FC9, AX);
        AX = Stack.Pop16();
        do {
            CheckExternalEvents(cs1, 0x4658);
            Stack.Push16(AX);
            UInt16[ES, DI] = AX;
            index = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
            UInt16[ES, index] = UInt16[DS, SI];
            SI += (ushort)(DirectionFlag ? -2 : 2);
            DI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
            Alu16.Sub(CX, 2);
            if (CX == 2) {
                AX = DsGlobals.Word1FC4;
                AX = Alu16.Or(AX, AX);
                if (AX == 0) {
                    goto L_4678;
                }
                DsGlobals.Word1FC4 = 0;
                Stack.Push16(AX);
                word1 = DsGlobals.Word1FC6;
                UInt16[ES, DI - 2] = word1;
                AX = Stack.Pop16();
                goto L_467C;
            }
        L_4678:
            switch (DsGlobals.Word202E) {
                case 0x48BA:
                    NearCall(cs1, 0x467C, unknown_017E_48BA_0609A_AsmEntry);
                    break;
                case 0x48E2:
                    NearCall(cs1, 0x467C, unknown_017E_48E2_060C2_AsmEntry);
                    break;
                default:
                    throw FailAsUntested($"Untested near call target 0x{DsGlobals.Word202E:X4} at 017E:4678");
            }
        L_467C:
            UInt16[ES, DI] = AX;
            DI += (ushort)(DirectionFlag ? -2 : 2);
            Alu16.Sub(DI, 0x1F63);
            if (DI == 0x1F63) {
                DI = 0x185B;
            }
            AX = Stack.Pop16();
            CX--;
        } while (CX != 0);
        DsGlobals.Word1FC2 = DI;
        NearReturn();
        return (EAX, ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_463D_05E1D_Asm() {
        (EAX, ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_463D_05E1D();
        return Returned;
    }

    /// <summary>Inputs: EBX, EBP, ESI, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_4706_05EE6() {
        ushort word1;
        ushort word2;
        ushort word3;
        CheckExternalEvents(cs1, 0x4706);
        DI = 0x1F65;
        Stack.Push16(DS);
        ES = Stack.Pop16();
        CX = 1;
        do {
            CheckExternalEvents(cs1, 0x470E);
            word1 = CX;
            word2 = DsGlobals.Word1FBB;
            (AX, word3) = Mul16(word1, word2);
            BX = AX;
            word1 = DsGlobals.Word1FBF;
            (AX, DX) = Div16(divisor: BX, dividend: (uint)word3 << 16 | (uint)word1);
            BP = AX;
            (AX, DX) = Div16(divisor: BX, dividend: (uint)DX << 16);
            DL = AH;
            AX = BP;
            DH = AL;
            AX = DX;
            UInt16[ES, DI] = AX;
            DI += (ushort)(DirectionFlag ? -2 : 2);
            CX++;
            Alu16.Sub(CX, 0x0029);
        } while (CX != 0x0029);
        NearReturn();
        return (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_4706_05EE6_Asm() {
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_4706_05EE6();
        return Returned;
    }

    /// <summary>Inputs: DS. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_4733_05F13() {
        ushort index;
        ushort word1;
        ushort word2;
        ushort word3;
        CheckExternalEvents(cs1, 0x4733);
        SI = DsGlobals.Word1FC2;
        SI -= 6;
        Alu16.Sub(SI, 0x185B);
        if (SI < 0x185B) {
            SI = 0x1F5D;
        }
        CX = 0x012C;
        do {
            CheckExternalEvents(cs1, 0x4746);
            AX = UInt16[DS, SI];
            if (AX != 0) {
                AX <<= 1;
                index = (ushort)(0x1F63 + AX);
                word1 = UInt16[DS, index];
                AH = DsGlobals.Byte1FC1;
                AL = 0;
                (AX, DX) = Mul16(AX, word1);
                DX += DsGlobals.Word1FBD;
                Stack.Push16(DX);
                word2 = UInt16[DS, SI + 2];
                (AX, word3) = IMul16((short)word2, (short)word1);
                (AX, DX) = IDiv16(divisor: 0x0100, dividend: (int)((uint)word3 << 16 | (uint)AX));
                AX += 0x00A0;
                Stack.Push16(AX);
                AX = Alu16.Xor(AX, AX);
                (word2, DX) = Div16(divisor: word1, dividend: 0x00010000);
                BP = word2;
                DX = Stack.Pop16();
                BX = Stack.Pop16();
                AX = UInt16[DS, SI + 4];
                Stack.Push16(CX);
                Stack.Push16(SI);
                NearCall(cs1, 0x4783, unknown_017E_479D_05F7DEntry);
                SI = Stack.Pop16();
                CX = Stack.Pop16();
                AX = SsUInt16[0xC416];
                UInt16[DS, SI] -= AX;
            }
            SI -= 6;
            Alu16.Sub(SI, 0x185B);
            if (SI < 0x185B) {
                SI = 0x1F5D;
            }
            CX--;
        } while (CX != 0);
        return NearRet();
    }

    /// <summary>Inputs: AX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_479D_05F7D() {
        ushort index;
        ushort word1 = 0;
        ushort word2;
        ushort index2 = 0;
        ushort word3 = 0;
        ushort word4 = 0;
        ushort word5 = 0;
        ushort index3;
        ushort word6 = 0;
        byte byte1;
        CheckExternalEvents(cs1, 0x479D);
        if (AX >= 0x0010 && (SsUInt8[0x1FC1] == 0x14 && BP > 0x0100)) {
            BP -= 0x0100;
        }
        Stack.Push16(DS);
        CX = AX;
        Stack.Push16(BP);
        SI = DsGlobals.Word5FD7;
        DS = DsGlobals.Word5FD9;
        index = (ushort)((AX & 0x01FF) << 1);
        SI += UInt16[DS, index + SI];
        word1 = Stack.Pop16();
        word2 = UInt16[DS, SI];
        index2 = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        AX = (ushort)(word2 + 3 & 0x01FC);
        Stack.Push16(DX);
        (AH, AL) = (AL, AH);
        (word3, DX) = Div16(divisor: word1, dividend: (uint)AX);
        SsUInt16[0x1857] = word3;
        word4 = Stack.Pop16();
        word5 = 0;
        if ((short)word4 < 0) {
            word5 = word4;
            word4 = Alu16.Add(word4, word3);
            if (ZeroFlag || SignFlag != OverflowFlag) {
                goto L_479A;
            }
            SsUInt16[0x1857] = word4;
            AX = (ushort)-word5;
            (AH, AL) = (AL, AH);
            (AX, DX) = Mul16(AX, word1);
            DX >>= 1;
            word5 = DX;
            word4 = 0;
            word3 = SsUInt16[0x1857];
        }
        Alu16.Sub(word4, 0x0140);
        if (word4 >= 0x0140) {
            goto L_479A;
        }
        AX = word3;
        AX += word4;
        if (AX >= 0x0140) {
            AX = (ushort)(0x0140 - word4);
            SsUInt16[0x1857] = AX;
        }
        AX = UInt16[DS, index2];
        index3 = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
        Stack.Push16(word4);
        AH = 0;
        (AH, AL) = (AL, AH);
        (word2, DX) = Div16(divisor: word1, dividend: (uint)AX);
        SsUInt16[0x1859] = word2;
        AX = UInt16[DS, index3];
        SI = (ushort)(index3 + (ushort)(DirectionFlag ? -2 : 2));
        (AH, AL) = (AL, AH);
        (word6, DX) = Div16(divisor: word1, dividend: (uint)AX);
        DX = Stack.Pop16();
        BX -= word6;
        if ((short)BX < 0) {
            VerifySpeculativeEntryOrFail(cs1, 0x482E, Signature_482E_mov);
            BX = 0;
        }
        Alu16.Sub(BX, 0x0096);
        if (BX < 0x0096) {
            word6 = (ushort)(SsUInt16[0x1859] + BX);
            if (word6 >= 0x0096) {
                word6 = Alu16.Sub(0x0096, BX);
                if (word6 == 0) {
                    goto L_487A;
                }
                SsUInt16[0x1859] = word6;
            }
            CX &= 0x61FF;
            SI -= 6;
            AX = UInt16[DS, SI];
            SI += (ushort)(DirectionFlag ? -2 : 2);
            AX &= 0x01FF;
            SI++;
            Stack.Push16(AX);
            byte1 = UInt8[DS, SI];
            index3 = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
            CH = byte1;
            word2 = Stack.Pop16();
            SI = (ushort)(index3 + 2 + word5);
            word5 = word2;
            word6 = SsUInt16[0x1857];
            CL = SsUInt8[0x1859];
            CL = Alu8.Or(CL, CL);
            if (CL == 0) {
                goto L_487A;
            }
            ushort targetSegment_4872 = SsUInt16[0x4492];
            ushort targetOffset_4872 = SsUInt16[0x4490];
            if (targetSegment_4872 != cs2 || targetOffset_4872 != 0x0169) {
                throw FailAsUntested($"Untested far call target {targetSegment_4872:X4}:{targetOffset_4872:X4} at 017E:4872");
            }
            BP = word1;
            DI = word5;
            AX = word6;
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, _, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = FarCall(cs1, 0x4877, cs2, () => unknown_1CFC_0169_1D129());
            DS = Stack.Pop16();
            CarryFlag = false;
            return NearRet();
        }
    L_487A:
        DS = Stack.Pop16();
        CarryFlag = true;
        BP = word1;
        DI = word5;
        AX = word6;
        return NearRet();
    L_479A:
        DS = Stack.Pop16();
        CarryFlag = true;
        BP = word1;
        SI = index2;
        AX = word3;
        DX = word4;
        DI = word5;
        return NearRet();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_48AB_0608B() {
        CheckExternalEvents(cs1, 0x48AB);
        AuxiliaryFlag = false;
        AX &= 0x000F;
        AX = Alu16.Shl(AX, 1);
        BX = AX;
        AX = UInt16[DS, BX + 0x200E];
        DsGlobals.Word202E = AX;
        NearReturn();
        return (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_48AB_0608B_Asm() {
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_48AB_0608B();
        return Returned;
    }

    /// <summary>Inputs: CX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DF. Outputs: EAX, CX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, ushort result2, uint result3, ushort result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_48BA_0609A() {
        CheckExternalEvents(cs1, 0x48BA);
        Stack.Push16(DX);
        (AX, DX) = Mul16(0xE56D, DsGlobals.Word1FB9);
        AX++;
        DsGlobals.Word1FB9 = AX;
        AL = AH;
        AX = Alu16.And(AX, 7);
        DX = Stack.Pop16();
        NearReturn();
        return (EAX, CX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_48BA_0609A_Asm() {
        (EAX, CX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_48BA_0609A();
        return Returned;
    }

    /// <summary>Inputs: CX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DF. Outputs: EAX, CX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, ushort result2, uint result3, ushort result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_48E2_060C2() {
        CheckExternalEvents(cs1, 0x48E2);
        Stack.Push16(DX);
        do {
            CheckExternalEvents(cs1, 0x48E3);
            (AX, DX) = Mul16(0xE56D, DsGlobals.Word1FB9);
            AX++;
            DsGlobals.Word1FB9 = AX;
            AL = AH;
            AX &= 0x000F;
            Alu8.Sub(AL, 0x0B);
        } while (AL > 0x0B);
        DX = Stack.Pop16();
        NearReturn();
        return (EAX, CX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_48E2_060C2_Asm() {
        (EAX, CX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_48E2_060C2();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, CF, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12) unknown_017E_4A84_06264() {
        CheckExternalEvents(cs1, 0x4A84);
        Stack.Push16(DI);
        (AX, ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x4A88, () => unknown_017E_321E_049FE());
        CX = UInt16[DS, DI + 4];
        DI = UInt16[DS, DI + 2];
        (AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag) = NearCall(cs1, 0x4A91, () => unknown_017E_4A93_06273());
        DI = Stack.Pop16();
        NearReturn();
        return (AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_4A84_06264_Asm() {
        (AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag) = unknown_017E_4A84_06264();
        return Returned;
    }

    /// <summary>Inputs: ECX, DX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, CF, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12) unknown_017E_4A93_06273() {
        ushort word1 = 0;
        ushort word2 = 0;
        ushort word3 = 0;
        ushort word4;
        ushort word5;
        CheckExternalEvents(cs1, 0x4A93);
        BX -= CX;
        BX = (ushort)-BX;
        word1 = (ushort)-(DX - DI);
        if ((short)BX is < -0x0080 or >= 0x0080) {
            BX = (ushort)((short)BX >> 1);
            word1 = (ushort)((short)word1 >> 1);
        }
        word2 = (ushort)(BL << 8);
        AX = word2;
        if ((short)word2 < 0) {
            AX = (ushort)-AX;
        }
        DI = word1;
        word3 = word1;
        if ((short)word1 < 0) {
            word3 = (ushort)-word3;
        }
        if (word3 < AX) {
            Alu16.Sub(AX, 1);
            if (AX != 0) {
                (word4, word5) = IMul16((short)0x0020, (short)word1);
                (AX, DX) = IDiv16(divisor: (short)word2, dividend: (int)((uint)word5 << 16 | (uint)word4));
                DX = DI;
                if ((short)word2 >= 0) {
                    VerifySpeculativeEntryOrFail(cs1, 0x4AF2, Signature_4AF2_sub);
                    AL -= 0x80;
                }
                AL = Alu8.Sub(0, AL);
                CarryFlag = false;
                BX = word2;
                CX = word3;
                NearReturn();
                return (AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag);
            }
        }
        else {
            Alu16.Sub(word3, 1);
            if (word3 != 0) {
                VerifySpeculativeRunOrFail(cs1, 0x4AC9, SpeculativeRun_4AC9);
                word3 = word1;
                (word4, word5) = IMul16((short)0x0020, (short)word2);
                (AX, DX) = IDiv16(divisor: (short)word3, dividend: (int)((uint)word5 << 16 | (uint)word4));
                word1 = DI;
                if ((short)word3 >= 0) {
                    VerifySpeculativeRunOrFail(cs1, 0x4AD8, SpeculativeRun_4AD8);
                    AL = Alu8.Add(AL, 0x40);
                    CarryFlag = false;
                    DX = word1;
                    BX = word2;
                    CX = word3;
                    NearReturn();
                    return (AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag);
                }
                VerifySpeculativeRunOrFail(cs1, 0x4ADC, SpeculativeRun_4ADC);
                AL = Alu8.Add(AL, 0xC0);
                CarryFlag = false;
            }
        }
        DX = word1;
        BX = word2;
        CX = word3;
        NearReturn();
        return (AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_4A93_06273_Asm() {
        (AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag) = unknown_017E_4A93_06273();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_4AF8_062D8() {
        CheckExternalEvents(cs1, 0x4AF8);
        BX = AX;
        BL += 0x20;
        BH = (byte)(BL & 0x7F);
        if (BH < 0x40) {
            BL = Alu8.Or(BL, BL);
            BX = 0xFFE0;
            if (SignFlag) {
                VerifySpeculativeRunOrFail(cs1, 0x4B21, SpeculativeRun_4B21);
                AL -= 0x80;
                AL = (byte)-AL;
                BX = 0x0020;
                SetStatusFlags(carry: true, parity: false, auxiliary: false, zero: false, sign: false, overflow: false);
            }
            AX = (ushort)(short)(sbyte)AL;
            DX = AX;
            NearReturn();
            return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
        }
        VerifySpeculativeRunOrFail(cs1, 0x4B07, SpeculativeRun_4B07);
        DX = 0x0020;
        AL -= 0x40;
        BL = Alu8.Or(BL, BL);
        if ((sbyte)BL < 0) {
            VerifySpeculativeRunOrFail(cs1, 0x4B10, SpeculativeRun_4B10);
            DX = 0xFFE0;
            AL -= 0x80;
            AL = Alu8.Sub(0, AL);
            CarryFlag = AL != 0;
        }
        VerifySpeculativeRunOrFail(cs1, 0x4B16, SpeculativeRun_4B16);
        AX = (ushort)(short)(sbyte)AL;
        BX = AX;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_4AF8_062D8_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_4AF8_062D8();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: AH, ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_4B2B_0630B() {
        byte flagOperand_4B32 = 0;
        CheckExternalEvents(cs1, 0x4B2B);
        if (DsGlobals.Byte11D4 == 0) {
            flagOperand_4B32 = DsGlobals.Byte11D1;
            Alu8.Sub(flagOperand_4B32, 0);
            if (flagOperand_4B32 != 0) {
                goto L_4B39;
            }
            DI = DsGlobals.Word11CE;
            Stack.Push16(BX);
            Stack.Push16(DX);
            (AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag) = NearCall(cs1, 0x4B5E, () => unknown_017E_4A84_06264());
            DX = Stack.Pop16();
            BX = Stack.Pop16();
            if (CarryFlag) {
                return NearRet();
            }
            else {
                goto L_4B62;
            }
        }
    L_4B39:
        VerifySpeculativeRunOrFail(cs1, 0x4B39, SpeculativeRun_4B39);
        if ((short)BX >= -0x004D) {
            VerifySpeculativeRunOrFail(cs1, 0x4B3E, SpeculativeRun_4B3E);
            Alu16.Sub(BX, 0x004D);
            if ((short)BX <= 0x004D) {
                return NearRet();
            }
        }
        VerifySpeculativeRunOrFail(cs1, 0x4B43, SpeculativeRun_4B43);
        AL = DsGlobals.Byte11D0;
        AH = AL;
        AH -= 0x40;
        AH = Alu8.Xor(AH, BH);
        if ((sbyte)AH < 0) {
            return NearRet();
        }
        VerifySpeculativeRunOrFail(cs1, 0x4B4F, SpeculativeRun_4B4F);
        AL &= 0x80;
        AL = Alu8.Or(AL, 0x40);
    L_4B62:
        DsGlobals.Byte11D0 = AL;
        return NearRet();
    }

    /// <summary>Inputs: AX, ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_4B66_06346() {
        ushort word1 = 0;
        ushort word2;
        ushort word3;
        ushort word4 = 0;
        ushort word5 = 0;
        ushort word6 = 0;
        ushort word7 = 0;
        ushort word8 = 0;
        CheckExternalEvents(cs1, 0x4B66);
        NearCall(cs1, 0x4B69, unknown_017E_4B2B_0630BEntry);
        AL = DsGlobals.Byte11D0;
        Stack.Push16(DX);
        Stack.Push16(BX);
        BX = Alu16.Shl(BX, 1);
        if ((short)BX < 0) {
            BX = Alu16.Sub(0, BX);
            CarryFlag = BX != 0;
        }
        BP = UInt16[DS, BX + 0x6316];
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x4B7B, () => unknown_017E_4AF8_062D8());
        word1 = 0x0020;
        word2 = BP;
        (AX, word3) = IMul16((short)word2, (short)DX);
        (AX, DX) = IDiv16(divisor: 0x0020, dividend: (int)((uint)word3 << 16 | (uint)AX));
        (BX, AX) = (AX, BX);
        (word2, word3) = IMul16((short)AX, (short)BP);
        (word4, DX) = IDiv16(divisor: 0x0020, dividend: (int)((uint)word3 << 16 | (uint)word2));
        word5 = BX;
        word6 = word4;
        if ((short)word4 < 0) {
            word4 = (ushort)-word4;
        }
        AX = word4;
        AX += DsGlobals.Word11D5;
        if (AH > 1) {
            VerifySpeculativeRunOrFail(cs1, 0x4B9C, SpeculativeRun_4B9C);
            word1 = AX;
            AX = word5;
            DX = (ushort)((short)AX >> 15);
            DL = AH;
            AH = AL;
            AL = 0;
            (word2, DX) = IDiv16(divisor: (short)word1, dividend: (int)((uint)DX << 16 | (uint)AX));
            word5 = word2;
            AX = 0x0100;
        }
        DsGlobals.Byte11D5 = AL;
        word7 = (ushort)(short)(sbyte)AH;
        if ((short)word6 < 0) {
            word7 = (ushort)-word7;
        }
        BX = Stack.Pop16();
        BX += word7;
        word2 = Stack.Pop16();
        DX = word5;
        DX += word2;
        word8 = (ushort)(BX + 0x0060);
        Alu16.Sub(word8, 0x00C0);
        if (word8 >= 0x00C0) {
            VerifySpeculativeEntryOrFail(cs1, 0x4BCA, Signature_4BCA_add);
            DsGlobals.Byte11D0 += 0x80;
            VerifySpeculativeEntryOrFail(cs1, 0x4BCF, Signature_4BCF_add);
            DX = Alu16.Add(DX, 0x8000);
        }
        CX = word1;
        AX = word8;
        return NearRet();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Does not return.</summary>
    public virtual Action unknown_017E_503F_0681F() {
        CheckExternalEvents(cs1, 0x503F);
        VerifySpeculativeEntryOrFail(cs1, 0x503F, Signature_503F_call);
        NearCall(cs1, 0x5042, unknown_017E_321E_049FE_AsmEntry);
        throw FailAsUntested("Untested return from call at 017E:503F");
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_5092_06872() {
        CheckExternalEvents(cs1, 0x5092);
        SI = 0x1440;
        DI = 0x5E5B;
        return unknown_017E_508B_0686B_Asm();
    }

}
