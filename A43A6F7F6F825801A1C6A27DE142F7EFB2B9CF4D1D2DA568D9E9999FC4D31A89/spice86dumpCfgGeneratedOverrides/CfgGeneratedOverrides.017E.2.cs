using Spice86.Core.CLI;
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
    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_509A_0687A() {
        CheckExternalEvents(cs1, 0x509A);
        SI = 0x1440;
        DI = 0x5E53;
        return unknown_017E_508B_0686B();
    }

    public virtual Action unknown_017E_509A_0687A_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_509A_0687A();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_52AF_06A8F() {
        byte byte1 = 0;
        CheckExternalEvents(cs1, 0x52AF);
        byte1 = UInt8[DS, SI + 8];
        Alu8.Sub(byte1, 0x20);
        if (byte1 >= 0x20) {
            AX++;
            Alu8.Sub(byte1, 0x21);
            if (byte1 >= 0x21) {
                VerifySpeculativeRunOrFail(cs1, 0x52BD, SpeculativeRun_52BD);
                AX++;
                Alu8.Sub(byte1, 0x28);
                if (byte1 >= 0x28) {
                    VerifySpeculativeRunOrFail(cs1, 0x52C3, SpeculativeRun_52C3);
                    AX++;
                    Alu8.Sub(byte1, 0x30);
                    if (byte1 >= 0x30) {
                        VerifySpeculativeEntryOrFail(cs1, 0x52C9, Signature_52C9_inc);
                        AX = Alu16.Inc(AX);
                    }
                }
            }
        }
        CL = byte1;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_52AF_06A8F_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_52AF_06A8F();
        return Returned;
    }

    /// <summary>Inputs: SI, DI, DS. Outputs: AH, ECX, EDX, EBX, EBP, ESI, DI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (byte result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_58F7_070D7() {
        CheckExternalEvents(cs1, 0x58F7);
        Stack.Push16(SI);
        AL = UInt8[DS, DI + 9];
        while (true) {
            CheckExternalEvents(cs1, 0x58FB);
            AL = Alu8.Or(AL, AL);
            if (AL == 0) {
                break;
            }
            (ECX, EDX, EBX, EBP, ESI, DI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x5902, () => unknown_017E_5B88_07368());
            Stack.Push16(SI);
            Stack.Push16(DI);
            Stack.Push16(BP);
            if (BP != 0x10A6) {
                throw FailAsUntested($"Untested near call target 0x{BP:X4} at 017E:5905");
            }
            NearCall(cs1, 0x5907, unknown_017E_10A6_02886_AsmEntry);
            BP = Stack.Pop16();
            DI = Stack.Pop16();
            SI = Stack.Pop16();
            AL = UInt8[DS, SI + 1];
        }
        SI = Stack.Pop16();
        NearReturn();
        return (AH, ECX, EDX, EBX, EBP, ESI, DI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_58F7_070D7_Asm() {
        (AH, ECX, EDX, EBX, EBP, ESI, DI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_58F7_070D7();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, DI, ES, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, DI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, ushort result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_5B88_07368() {
        CheckExternalEvents(cs1, 0x5B88);
        SI = AX;
        AL--;
        AH = 0x1B;
        AX = (ushort)((ushort)AL * 0x001B + 0x0834);
        (SI, AX) = (AX, SI);
        Alu8.Sub(UInt8[DS, SI + 3], 0x80);
        NearReturn();
        return (ECX, EDX, EBX, EBP, ESI, DI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_5B88_07368_Asm() {
        (ECX, EDX, EBX, EBP, ESI, DI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_5B88_07368();
        return Returned;
    }

    /// <summary>Inputs: AX. Outputs: none. Changes: all.</summary>
    public virtual void unknown_017E_6FC7_087A7() {
        CheckExternalEvents(cs1, 0x6FC7);
        VerifySpeculativeRunOrFail(cs1, 0x6FC7, SpeculativeRun_6FC7);
        AX = Alu16.Or(AX, AX);
        if (AX == 0) {
            VerifySpeculativeEntryOrFail(cs1, 0x6FC6, Signature_6FC6_ret);
            NearReturn();
            return;
        }
        VerifySpeculativeRunOrFail(cs1, 0x6FCB, SpeculativeRun_6FCB);
        SI = AX;
        NearCall(cs1, 0x6FD0, unknown_017E_9C16_0B3F6_AsmEntry);
        throw FailAsUntested("Untested return from call at 017E:6FCD");
    }

    public virtual Action unknown_017E_6FC7_087A7_Asm() {
        unknown_017E_6FC7_087A7();
        return Returned;
    }

    /// <summary>Inputs: AL, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_76AC_08E8C() {
        ushort index;
        CheckExternalEvents(cs1, 0x76AC);
        AH = 0;
        if (AL >= 0x0D) {
            VerifySpeculativeEntryOrFail(cs1, 0x76B2, Signature_76B2_jne);
            if (AL != 0x0D) {
                VerifySpeculativeRunOrFail(cs1, 0x76C0, SpeculativeRun_76C0);
                SI = DsGlobals.Word539D;
                if (AL != 0x0E) {
                    VerifySpeculativeRunOrFail(cs1, 0x76C8, SpeculativeRun_76C8);
                    AL = DsGlobals.Byte53B2;
                    AX <<= 1;
                    index = AX;
                    SI = UInt16[DS, index + 0x539F];
                }
                VerifySpeculativeRunOrFail(cs1, 0x76D3, SpeculativeRun_76D3);
                AL = UInt8[DS, SI];
                Stack.Push16(DX);
                VerifySpeculativeRunOrFail(cs1, 0x76D6, SpeculativeRun_76D6);
                (AL, AH) = Div8(divisor: 3, dividend: AX);
                DL = 0x0F;
                AH = Alu8.Or(AH, AH);
                if (AH != 0) {
                    VerifySpeculativeEntryOrFail(cs1, 0x76E0, Signature_76E0_mov);
                    DL = 0x11;
                }
                while (true) {
                    CheckExternalEvents(cs1, 0x76E2);
                    VerifySpeculativeRunOrFail(cs1, 0x76E2, SpeculativeRun_76E2);
                    if (AL < DL) {
                        break;
                    }
                    VerifySpeculativeRunOrFail(cs1, 0x76E6, SpeculativeRun_76E6);
                    AL = Alu8.Sub(AL, DL);
                }
                VerifySpeculativeRunOrFail(cs1, 0x76EA, SpeculativeRun_76EA);
                DX = Stack.Pop16();
                (AL, AH) = (AH, AL);
                AL += 0x0E;
                AH++;
            }
            else {
                VerifySpeculativeRunOrFail(cs1, 0x76B4, SpeculativeRun_76B4);
                DI = DsGlobals.Word10BE;
                AH = UInt8[DS, DI];
                AH >>= 1;
                AH++;
            }
        }
        DsGlobals.Byte540F = AH;
        AH = Alu8.Xor(AH, AH);
        return NearRet();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_76F8_08ED8() {
        CheckExternalEvents(cs1, 0x76F8);
        AX = DsGlobals.Word53E2;
        return unknown_017E_76FB_08EDB();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_76FB_08EDB() {
        ushort word1;
        ushort index;
        ushort index2;
        byte flagOperand_7706 = 0;
        ushort flagOperand_7716 = 0;
        CheckExternalEvents(cs1, 0x76FB);
        DsGlobals.Word53E4 = 0;
        Alu16.Sub(AX, 0x000C);
        if (AX == 0x000C) {
            VerifySpeculativeRunOrFail(cs1, 0x7706, SpeculativeRun_7706);
            flagOperand_7706 = DsGlobals.Byte1017;
            Alu8.And(flagOperand_7706, 0x10);
            if ((flagOperand_7706 & 0x10) != 0) {
                VerifySpeculativeEntryOrFail(cs1, 0x770D, Signature_770D_mov);
                DsGlobals.Word53E4 = 0x000A;
            }
        }
        NearCall(cs1, 0x7716, unknown_017E_76AC_08E8CEntry);
        flagOperand_7716 = DsGlobals.Word3A98;
        Alu16.Sub(AX, flagOperand_7716);
        if (AX == flagOperand_7716) {
            return unknown_017E_7760_08F40();
        }
        Stack.Push16(AX);
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x7720, () => unknown_017E_7C6E_0944E());
        word1 = Stack.Pop16();
        DsGlobals.Word3A98 = word1;
        SI = word1;
        AX = word1;
        NearCall(cs1, 0x7729, unknown_017E_7760_08F40Entry);
        AL = UInt8[DS, SI + 0x3A9A];
        AH = 0;
        DsGlobals.Word391D = AX;
        DsGlobals.Word3925 = AX;
        DsGlobals.Word392D = AX;
        Stack.Push16(DS);
        Stack.Push16(DS);
        ES = Stack.Pop16();
        index = DsGlobals.Word5FD7;
        DS = DsGlobals.Word5FD9;
        BX = UInt16[DS, index];
        SI = (ushort)(index + UInt16[DS, BX + index - 2] + 4);
        EsGlobals.Word33E9 = UInt16[DS, SI];
        index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        index2 = (ushort)(0x33E9 + (ushort)(DirectionFlag ? -2 : 2));
        UInt16[ES, index2] = UInt16[DS, index];
        SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
        DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
        UInt16[ES, DI] = UInt16[DS, SI];
        index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
        UInt16[ES, index2] = UInt16[DS, index];
        SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
        DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
        AX = (ushort)(SI + 2);
        SsUInt16[0x540B] = AX;
        SI = Alu16.Add(SI, UInt16[DS, SI]);
        SsUInt16[0x5409] = SI;
        DS = Stack.Pop16();
        return NearRet();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_7760_08F40() {
        CheckExternalEvents(cs1, 0x7760);
        AX = Alu16.Add(AX, 2);
        return unknown_017E_94A7_0AC87();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_79B9_09199() {
        ushort index;
        ushort flagOperand_79B9 = 0;
        CheckExternalEvents(cs1, 0x79B9);
        flagOperand_79B9 = DsGlobals.Word53E2;
        Alu16.Sub(flagOperand_79B9, 0x0010);
        if (flagOperand_79B9 < 0x0010) {
            VerifySpeculativeEntryOrFail(cs1, 0x79C0, Signature_79C0_push);
            Stack.Push16(SI);
            VerifySpeculativeRunOrFail(cs1, 0x79C1, SpeculativeRun_79C1);
            index = DsGlobals.Word53E0;
            AL = UInt8[DS, index + 0x0F];
            DsGlobals.Byte0014 = AL;
            VerifySpeculativeEntryOrFail(cs1, 0x79CB, Signature_79CB_pop);
            SI = Stack.Pop16();
        }
        NearReturn();
        return (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_79B9_09199_Asm() {
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_79B9_09199();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_7AD2_092B2() {
        CheckExternalEvents(cs1, 0x7AD2);
        Stack.Push16(DsGlobals.Word53E2);
        Stack.Push16(DsGlobals.Word5402);
        DsGlobals.Word53E2 = 0x0010;
        DsGlobals.Byte5402 = 0x80;
        SI = DsGlobals.WordDE8A;
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x7AEC, () => unknown_017E_805A_0983A());
        ushort popStackCheck_7AEC = Stack.Peek16(0);
        ushort popDestinationCheck_7AEC = DsGlobals.Word5402;
        ushort poppedValue_7AEC = Stack.Pop16();
        DsGlobals.Word5402 = poppedValue_7AEC;
        ushort popStackCheck_7AF0 = Stack.Peek16(0);
        ushort popDestinationCheck_7AF0 = DsGlobals.Word53E2;
        ushort poppedValue_7AF0 = Stack.Pop16();
        DsGlobals.Word53E2 = poppedValue_7AF0;
        NearReturn();
        return (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_7AD2_092B2_Asm() {
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_7AD2_092B2();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_7B9E_0937E() {
        ushort flagOperand_7BAF = 0;
        CheckExternalEvents(cs1, 0x7B9E);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x7BA1, () => unknown_017E_4232_05A12());
        AX = DsGlobals.Word53E2;
        Alu16.Sub(AX, 0xFFFF);
        if (AX == 0xFFFF) {
            VerifySpeculativeEntryOrFail(cs1, 0x7BD3, Signature_7BD3_ret);
            return NearRet();
        }
        NearCall(cs1, 0x7BAC, unknown_017E_76FB_08EDBEntry);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x7BAF, () => unknown_017E_7CB9_09499());
        flagOperand_7BAF = DsGlobals.Word53DC;
        Alu16.Sub(flagOperand_7BAF, 0);
        if (flagOperand_7BAF == 0) {
            SI = DsGlobals.Word5407;
            SI = Alu16.Or(SI, SI);
            if (SI != 0) {
                DsGlobals.Word504A = 0;
                NearCall(cs1, 0x7BCD, unknown_017E_7E0B_095EBEntry);
            }
            NearCall(cs1, 0x7BD0, unknown_017E_9439_0AC19Entry);
            return unknown_017E_9836_0B016();
        }
        VerifySpeculativeRunOrFail(cs1, 0x7BB6, SpeculativeRun_7BB6);
        SI = 0x33DB;
        NearCall(cs1, 0x7BBC, unknown_017E_97D0_0AFB0Entry);
        throw FailAsUntested("Untested return from call at 017E:7BB9");
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_7C6E_0944E() {
        CheckExternalEvents(cs1, 0x7C6E);
        AX = 0;
        DsGlobals.Word504A = 0;
        DsGlobals.Byte5410 &= 0x3F;
        AX = DsGlobals.Word5407;
        DsGlobals.Word5407 = 0;
        AX = Alu16.Or(AX, AX);
        if (AX == 0) {
            NearReturn();
            return (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
        }
        VerifySpeculativeRunOrFail(cs1, 0x7C80, SpeculativeRun_7C80);
        SI = 0x33E9;
        DsGlobals.Word33F1 = 0;
        VerifySpeculativeEntryOrFail(cs1, 0x7C88, Signature_7C88_mov);
        DsGlobals.Word33FF = 0;
        VerifySpeculativeEntryOrFail(cs1, 0x7C8E, Signature_7C8E_call);
        NearCall(cs1, 0x7C91, unknown_017E_97AA_0AF8AEntry);
        throw FailAsUntested("Untested return from call at 017E:7C8E");
    }

    public virtual Action unknown_017E_7C6E_0944E_Asm() {
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_7C6E_0944E();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_7C9B_0947B() {
        CheckExternalEvents(cs1, 0x7C9B);
        AX = 0;
        DsGlobals.Word5407 = 0;
        DsGlobals.Word53EC = 0;
        DsGlobals.Word33F1 = 0;
        DsGlobals.Word33FF = 0;
        DsGlobals.Word33E3 = 0;
        DsGlobals.Word53DC = 0;
        DsGlobals.Word540D = 0;
        DsGlobals.Byte5410 &= 0x7F;
        AX = DsGlobals.Word5405;
        DsGlobals.Word5405 = 0;
        AX = Alu16.Or(AX, AX);
        if (AX == 0) {
            NearReturn();
            return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
        }
        SI = 0x7D37;
        return unknown_017E_A5CA_0BDAA();
    }

    public virtual Action unknown_017E_7C9B_0947B_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_7C9B_0947B();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_7CB9_09499() {
        byte flagOperand_7CE7 = 0;
        CheckExternalEvents(cs1, 0x7CB9);
        SI = DsGlobals.Word5409;
        ES = DsGlobals.Word5FD9;
        (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x7CC4, () => unknown_017E_7D00_094E0());
        DsGlobals.Byte5410 = 0xC0;
        AL = DsGlobals.Byte53CA;
        AH = 0;
        AX <<= 2;
        DsGlobals.Word540D = AX;
        SI = Alu16.Add(SI, UInt16[ES, BP + SI]);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x7CDB, () => unknown_017E_7D1D_094FD());
        DsGlobals.Word5407 = SI;
        ushort temp_7CDF = SI;
        SI = DsGlobals.Word5405;
        DsGlobals.Word5405 = temp_7CDF;
        SI = Alu16.Or(SI, SI);
        if (SI == 0) {
            flagOperand_7CE7 = DsGlobals.Byte00B6;
            Alu8.Sub(flagOperand_7CE7, 0);
            if ((sbyte)flagOperand_7CE7 <= 0) {
                AX = DsGlobals.Word53E2;
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag) = NearCall(cs1, 0x7CF4, () => unknown_017E_129B_02A7B());
                if (!CarryFlag) {
                    SI = 0x7D37;
                    BP = 0x0010;
                    (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x7CFF, () => unknown_017E_A590_0BD70());
                }
            }
        }
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_7CB9_09499_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_7CB9_09499();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, ushort result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_7D00_094E0() {
        CheckExternalEvents(cs1, 0x7D00);
        AL = DsGlobals.Byte540F;
        AL = Alu8.Or(AL, AL);
        if (AL != 0) {
            VerifySpeculativeRunOrFail(cs1, 0x7D14, SpeculativeRun_7D14);
            AL--;
            AuxiliaryFlag = false;
            AH = 0;
            AX = Alu16.Shl(AX, 1);
            BP = AX;
            NearReturn();
            return (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag);
        }
        BX = 6;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x7D0D, () => unknown_017E_AFDD_0C7BD());
        BP = AX;
        BP = Alu16.Add(BP, DsGlobals.Word53E4);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_7D00_094E0_Asm() {
        (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_7D00_094E0();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_7D1D_094FD() {
        byte flagOperand_7D1D = 0;
        CheckExternalEvents(cs1, 0x7D1D);
        flagOperand_7D1D = DsGlobals.Byte540F;
        Alu8.Sub(flagOperand_7D1D, 0);
        if (flagOperand_7D1D != 0) {
            VerifySpeculativeRunOrFail(cs1, 0x7D24, SpeculativeRun_7D24);
            CX = 0x0020;
            AX = ES;
            DS = AX;
            while (true) {
                CheckExternalEvents(cs1, 0x7D2B);
                VerifySpeculativeRunOrFail(cs1, 0x7D2B, SpeculativeRun_7D2B);
                AL = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                AL = Alu8.Or(AL, AL);
                if (AL != 0) {
                    continue;
                }
                VerifySpeculativeEntryOrFail(cs1, 0x7D30, Signature_7D30_loop);
                CX--;
                if (CX == 0) {
                    break;
                }
            }
            VerifySpeculativeRunOrFail(cs1, 0x7D32, SpeculativeRun_7D32);
            AX = SS;
            DS = AX;
        }
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_7D1D_094FD_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_7D1D_094FD();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBP, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_7D37_09517() {
        byte byte1 = 0;
        byte flagOperand_7D4D = 0;
        ushort flagOperand_7D77 = 0;
        ushort flagOperand_7DA2 = 0;
        ushort flagOperand_7D62 = 0;
        byte flagOperand_A6D5 = 0;
        CheckExternalEvents(cs1, 0x7D37);
        NearCall(cs1, 0x7D3A, unknown_017E_76F8_08ED8Entry);
        AL = DsGlobals.Byte5410;
        AL = Alu8.Or(AL, AL);
        if ((sbyte)AL < 0) {
            Alu8.And(AL, 0x10);
            if ((AL & 0x10) == 0) {
                SI = DsGlobals.Word5405;
                ES = DsGlobals.Word5FD9;
                while (true) {
                    CheckExternalEvents(cs1, 0x7D4D);
                    flagOperand_7D4D = UInt8[ES, SI];
                    Alu8.Sub(flagOperand_7D4D, 0xFF);
                    if (flagOperand_7D4D != 0xFF) {
                        goto L_7D53;
                    }
                    flagOperand_7D77 = DsGlobals.Word540D;
                    Alu16.Sub(flagOperand_7D77, 0);
                    if ((short)flagOperand_7D77 < 0) {
                        break;
                    }
                    SI = DsGlobals.Word5409;
                    ES = DsGlobals.Word5FD9;
                    (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x7D89, () => unknown_017E_7D00_094E0());
                    SI = Alu16.Add(SI, UInt16[ES, BP + SI]);
                    (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x7D8F, () => unknown_017E_7D1D_094FD());
                    DsGlobals.Word5405 = SI;
                }
                VerifySpeculativeEntryOrFail(cs1, 0x7D95, Signature_7D95_or);
                DsGlobals.Byte5410 |= 0x10;
            }
            VerifySpeculativeRunOrFail(cs1, 0x7D9A, SpeculativeRun_7D9A);
            SI = DsGlobals.Word5405;
            ES = DsGlobals.Word5FD9;
            flagOperand_7DA2 = DsGlobals.Word540D;
            Alu16.Sub(flagOperand_7DA2, 0);
            if ((short)flagOperand_7DA2 <= 0) {
                VerifySpeculativeRunOrFail(cs1, 0x7DA9, SpeculativeRun_7DA9);
                byte1 = DsGlobals.Byte540F;
                BX = 0x0F18;
                if (byte1 == 0) {
                    VerifySpeculativeRunOrFail(cs1, 0x7DB3, SpeculativeRun_7DB3);
                    byte1 = 5;
                    BX = 0x0F38;
                }
                VerifySpeculativeRunOrFail(cs1, 0x7DB8, SpeculativeRun_7DB8);
                AL = byte1;
                AL--;
                AH = 0;
                AX <<= 1;
                BP = AX;
                BP += DsGlobals.Word53E4;
                SI = DsGlobals.Word5409;
                ES = DsGlobals.Word5FD9;
                SI = Alu16.Add(SI, UInt16[ES, BP + SI]);
                NearCall(cs1, 0x7DD2, unknown_017E_AFDD_0C7BD_AsmEntry);
                throw FailAsUntested("Untested return from call at 017E:7DCF");
            }
        L_7D53:
            DsGlobals.Word540D = Alu16.Dec(DsGlobals.Word540D);
            DsGlobals.Word5407 = SI;
            NearCall(cs1, 0x7D5E, unknown_017E_7E10_095F0Entry);
            DsGlobals.Word5405 = SI;
            flagOperand_7D62 = DsGlobals.Word5E53;
            Alu16.Sub(flagOperand_7D62, 0x013F);
            if (flagOperand_7D62 == 0x013F) {
                return NearRet();
            }
            SI = 0x5E53;
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x7D70, () => unknown_017E_A6E2_0BEC2());
            NearCall(cs1, 0x7D73, unknown_017E_9849_0B029Entry);
            flagOperand_A6D5 = DsGlobals.Byte6010;
            Alu8.Sub(flagOperand_A6D5, 0);
            if ((sbyte)flagOperand_A6D5 >= 0) {
                return unknown_017E_A719_0BEF9_Asm();
            }
            VerifySpeculativeEntryOrFail(cs1, 0xA6DC, Signature_A6DC_inc);
            DsGlobals.Byte6010 = Alu8.Inc(DsGlobals.Byte6010);
            VerifySpeculativeEntryOrFail(cs1, 0xA6E0, Signature_A6E0_jmp);
            return unknown_017E_A738_0BF18_Asm();
        }
        return NearRet();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_7E0B_095EB() {
        CheckExternalEvents(cs1, 0x7E0B);
        Stack.Push16(SI);
        NearCall(cs1, 0x7E0F, unknown_017E_76F8_08ED8Entry);
        SI = Stack.Pop16();
        return unknown_017E_7E10_095F0();
    }

    /// <summary>Inputs: CX, EDX, EBX, SI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_7E10_095F0() {
        ushort index;
        ushort index2;
        ushort flagOperand_7E14 = 0;
        ushort flagOperand_7E2F = 0;
        ushort flagOperand_7E3A = 0;
        CheckExternalEvents(cs1, 0x7E10);
        (EAX, ECX, EDX, EBX, SI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x7E13, () => unknown_017E_7E4E_0962E());
        Stack.Push16(SI);
        flagOperand_7E14 = DsGlobals.Word504A;
        Alu16.Sub(flagOperand_7E14, 0);
        if (flagOperand_7E14 != 0) {
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x7E2F, () => unknown_017E_7E91_09671());
            flagOperand_7E2F = DsGlobals.Word5E53;
            Alu16.Sub(flagOperand_7E2F, 0x013F);
            if (flagOperand_7E2F == 0x013F) {
                goto L_7E4C;
            }
        }
        else {
            EsGlobals.Word5E53 = DsGlobals.Word33E9;
            index = (ushort)(0x33E9 + (ushort)(DirectionFlag ? -2 : 2));
            index2 = (ushort)(0x5E53 + (ushort)(DirectionFlag ? -2 : 2));
            UInt16[ES, index2] = UInt16[DS, index];
            SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
            DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
            UInt16[ES, DI] = UInt16[DS, SI];
            index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
            index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
            UInt16[ES, index2] = UInt16[DS, index];
            SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
            DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
            UInt16[DS, SI] = 0x0080;
        }
        SI = 0x5E53;
        flagOperand_7E3A = DsGlobals.Word5E59;
        Alu16.Sub(flagOperand_7E3A, 0x0098);
        if (flagOperand_7E3A >= 0x0098) {
            DsGlobals.Word5E59 = 0x0098;
        }
        NearCall(cs1, 0x7E49, unknown_017E_97AA_0AF8AEntry);
        (EAX, ECX, ESI, DS) = NearCall(cs1, 0x7E4C, () => unknown_017E_7F32_09712());
    L_7E4C:
        SI = Stack.Pop16();
        return NearRet();
    }

    /// <summary>Inputs: CX, EDX, EBX, SI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, SI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, ushort result5, ushort result6, ushort result7, ushort result8, ushort result9, bool result10) unknown_017E_7E4E_0962E() {
        ushort index = 0;
        ushort index2 = 0;
        ushort index3;
        CheckExternalEvents(cs1, 0x7E4E);
        CX = Alu16.Xor(CX, CX);
        AX = DS;
        ES = AX;
        DS = SsUInt16[0x5FD9];
        DI = 0x5114;
        while (true) {
            CheckExternalEvents(cs1, 0x7E5C);
            AL = UInt8[DS, SI];
            index = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
            AH = 0;
            AL = Alu8.Or(AL, AL);
            if (AL == 0) {
                break;
            }
            if (AL == 1) {
                VerifySpeculativeRunOrFail(cs1, 0x7E67, SpeculativeRun_7E67);
                AH = AL;
                AL = UInt8[DS, index];
                index += (ushort)(DirectionFlag ? -1 : 1);
            }
            Stack.Push16(index);
            AX = (ushort)(AX - 2 << 1);
            BP = AX;
            SI = SsUInt16[0x540B];
            SI = Alu16.Add(SI, UInt16[DS, BP + SI]);
            while (true) {
                CheckExternalEvents(cs1, 0x7E7A);
                AL = UInt8[DS, SI];
                index2 = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
                AL = Alu8.Or(AL, AL);
                if (AL == 0) {
                    break;
                }
                UInt8[ES, DI] = AL;
                index3 = (ushort)(DI + (ushort)(DirectionFlag ? -1 : 1));
                UInt16[ES, index3] = UInt16[DS, index2];
                SI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
                DI = (ushort)(index3 + (ushort)(DirectionFlag ? -2 : 2));
                CX = Alu16.Inc(CX);
            }
            SI = Stack.Pop16();
        }
        SsUInt16[0x5112] = CX;
        AX = SS;
        DS = AX;
        NearReturn();
        return (EAX, ECX, EDX, EBX, index, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_7E4E_0962E_Asm() {
        (EAX, ECX, EDX, EBX, SI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_7E4E_0962E();
        return Returned;
    }

    /// <summary>Inputs: DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_7E91_09671() {
        CheckExternalEvents(cs1, 0x7E91);
        DsGlobals.Word5E53 = 0x013F;
        DsGlobals.Word5E55 = 0x00C7;
        DsGlobals.Word5E57 = 0;
        DsGlobals.Word5E59 = 0;
        AX = DS;
        ES = AX;
        SI = 0x504A;
        DI = 0x5112;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x7EB6, () => unknown_017E_7EBC_0969C());
        SI = 0x5112;
        DI = 0x504A;
        return unknown_017E_7EBC_0969C();
    }

    public virtual Action unknown_017E_7E91_09671_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_7E91_09671();
        return Returned;
    }

    /// <summary>Inputs: SI, DI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_7EBC_0969C() {
        ushort index;
        ushort index2;
        CheckExternalEvents(cs1, 0x7EBC);
        AX = UInt16[DS, SI];
        SI += (ushort)(DirectionFlag ? -2 : 2);
        CX = AX;
        do {
            CheckExternalEvents(cs1, 0x7EBF);
            Stack.Push16(CX);
            Stack.Push16(DI);
            CX = UInt16[DS, DI];
            DI = Alu16.Add(DI, 2);
            do {
                CheckExternalEvents(cs1, 0x7EC6);
                Alu16.Sub(UInt16[DS, SI], UInt16[ES, DI]);
                index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
                index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                AH = (byte)FlagRegister16;
                Alu8.Sub(UInt8[DS, index], UInt8[ES, index2]);
                SI = (ushort)(index + (ushort)(DirectionFlag ? -1 : 1));
                DI = (ushort)(index2 + (ushort)(DirectionFlag ? -1 : 1));
                AX = (ushort)((byte)(AX >> 8) | (byte)FlagRegister16 << 8);
                AL &= AH;
                Alu8.And(AL, 0x40);
                if ((AL & 0x40) != 0) {
                    goto L_7EDD;
                }
                SI = Alu16.Sub(SI, 3);
                CX--;
            } while (CX != 0);
            (EAX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x7EDA, () => unknown_017E_7EE2_096C2());
            SI = Alu16.Add(SI, 3);
        L_7EDD:
            DI = Stack.Pop16();
            CX = Stack.Pop16();
            CX--;
        } while (CX != 0);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_7EBC_0969C_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_7EBC_0969C();
        return Returned;
    }

    /// <summary>Inputs: CX, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, ushort result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_7EE2_096C2() {
        ushort index;
        ushort word1 = 0;
        ushort word2 = 0;
        ushort flagOperand_7F27 = 0;
        CheckExternalEvents(cs1, 0x7EE2);
        Stack.Push16(SI);
        Stack.Push16(DS);
        AH = 0;
        AL = UInt8[DS, SI];
        index = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
        BP = (ushort)(AX - 1);
        AL = UInt8[DS, index];
        SI = (ushort)(index + (ushort)(DirectionFlag ? -1 : 1));
        word1 = (ushort)(AX + DsGlobals.Word33E9);
        AL = UInt8[DS, SI];
        SI += (ushort)(DirectionFlag ? -1 : 1);
        word2 = (ushort)(AX + DsGlobals.Word33EB);
        SI = DsGlobals.Word5FD7;
        DS = DsGlobals.Word5FD9;
        BP <<= 1;
        SI += UInt16[DS, BP + SI];
        BP = 0x5E53;
        if (SsUInt16[0x5E53] >= word1) {
            SsUInt16[0x5E53] = word1;
        }
        if (SsUInt16[0x5E55] >= word2) {
            SsUInt16[0x5E55] = word2;
        }
        AX = UInt16[DS, SI];
        index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        AX &= 0x01FF;
        DX = word1;
        DX += AX;
        AX = UInt16[DS, index];
        SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
        AH = 0;
        BX = word2;
        BX += AX;
        if (SsUInt16[0x5E57] < DX) {
            SsUInt16[0x5E57] = DX;
        }
        flagOperand_7F27 = SsUInt16[0x5E59];
        Alu16.Sub(flagOperand_7F27, BX);
        if (flagOperand_7F27 < BX) {
            SsUInt16[0x5E59] = BX;
        }
        DS = Stack.Pop16();
        SI = Stack.Pop16();
        NearReturn();
        return (EAX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_7EE2_096C2_Asm() {
        (EAX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_7EE2_096C2();
        return Returned;
    }

    /// <summary>Inputs: EBX, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, ushort result4) unknown_017E_7F32_09712() {
        ushort word1;
        ushort index = 0;
        ushort word2;
        ushort word3 = 0;
        ushort index2;
        ushort word4 = 0;
        ushort word5;
        CheckExternalEvents(cs1, 0x7F32);
        word1 = DS;
        ES = word1;
        DI = 0x504A;
        index = 0x5112;
        word2 = DsGlobals.Word5112;
        Stack.Push16(0x5112);
        word3 = word2;
        CX = (ushort)(word3 * 3);
        CX = Alu16.Add(CX, 2);
        while (CX != 0) {
            UInt8[ES, DI] = UInt8[DS, index];
            index += (ushort)(DirectionFlag ? -1 : 1);
            DI += (ushort)(DirectionFlag ? -1 : 1);
            CX--;
        }
        index2 = Stack.Pop16();
        word4 = UInt16[DS, index2];
        SI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
        CX = word4;
        do {
            CheckExternalEvents(cs1, 0x7F4E);
            AX = word4;
            Stack.Push16(CX);
            AL = UInt8[DS, SI];
            index2 = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
            AH = 0;
            word5 = AX;
            AL = UInt8[DS, index2];
            SI = (ushort)(index2 + (ushort)(DirectionFlag ? -1 : 1));
            DX = AX;
            AL = UInt8[DS, SI];
            index2 = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
            DX += DsGlobals.Word33E9;
            BX = (ushort)(AX + DsGlobals.Word33EB);
            Stack.Push16(index2);
            ES = DsGlobals.Word5FF0;
            SI = DsGlobals.Word5FD7;
            DS = DsGlobals.Word5FD9;
            BP = (ushort)(word5 - 1 << 1);
            SI += UInt16[DS, BP + SI];
            word1 = UInt16[DS, SI];
            index2 = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
            DI = word1;
            AX = UInt16[DS, index2];
            SI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
            AH = Alu8.Xor(AH, AH);
            CX = AX;
            BP = 0x5E53;
            ushort targetSegment_7F7C = SsUInt16[0x441E];
            ushort targetOffset_7F7C = SsUInt16[0x441C];
            if (targetSegment_7F7C != cs2 || targetOffset_7F7C != 0x0112) {
                throw FailAsUntested($"Untested far call target {targetSegment_7F7C:X4}:{targetOffset_7F7C:X4} at 017E:7F7C");
            }
            FarCall(cs1, 0x7F81, cs2, unknown_1CFC_0112_1D0D2Entry);
            word4 = SS;
            DS = word4;
            SI = Stack.Pop16();
            CX = Stack.Pop16();
            CX--;
        } while (CX != 0);
        AX = word4;
        NearReturn();
        return (EAX, ECX, ESI, DS);
    }

    public virtual Action unknown_017E_7F32_09712_Asm() {
        (EAX, ECX, ESI, DS) = unknown_017E_7F32_09712();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_805A_0983A() {
        byte flagOperand_80B5 = 0;
        byte flagOperand_8107 = 0;
        byte flagOperand_8176 = 0;
        ushort flagOperand_817D = 0;
        CheckExternalEvents(cs1, 0x805A);
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x805D, () => unknown_017E_79B9_09199());
        DsGlobals.Word53FE = 0xC056;
        while (true) {
            CheckExternalEvents(cs1, 0x8063);
            AX = UInt16[DS, SI];
            Alu16.Sub(AX, 0xFFFF);
            if (AX == 0xFFFF) {
                goto L_8058;
            }
            if ((AL & 0x80) != 0 && (AL & 0x40) == 0) {
                AL &= DsGlobals.Byte5402;
                if (AL != 0) {
                    goto L_808B;
                }
            }
            Stack.Push16(SI);
            AL = AH;
            AH = UInt8[DS, SI + 2];
            AH = (byte)(AH << 1 | AH >> 7);
            AH = (byte)(AH << 1 | AH >> 7);
            AH = Alu8.And(AH, 3);
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x8088, () => unknown_017E_82B6_09A96());
            SI = Stack.Pop16();
            if (!ZeroFlag) {
                break;
            }
        L_808B:
            SI = Alu16.Add(SI, 4);
        }
        if (DsGlobals.Byte51F2 == 0) {
            AX = DsGlobals.Word53E2;
            Alu16.Sub(AX, 0x0010);
            if (AX < 0x0010) {
                VerifySpeculativeEntryOrFail(cs1, 0x809F, Signature_809F_push);
                Stack.Push16(SI);
                VerifySpeculativeEntryOrFail(cs1, 0x80A0, Signature_80A0_push);
                Stack.Push16(AX);
                VerifySpeculativeEntryOrFail(cs1, 0x80A1, Signature_80A1_call);
                NearCall(cs1, 0x80A4, unknown_017E_2CFB_044DBEntry);
                throw FailAsUntested("Untested return from call at 017E:80A1");
            }
        }
        Stack.Push16(SI);
        AX = UInt16[DS, SI + 2];
        (AH, AL) = (AL, AH);
        AX = (ushort)(AX & 0x03FF | 0x0800);
        flagOperand_80B5 = UInt8[DS, SI];
        Alu8.And(flagOperand_80B5, 0x10);
        if ((flagOperand_80B5 & 0x10) == 0) {
            DI = DsGlobals.Word53FE;
            Alu16.Sub(DI, 0xC056);
            if (DI == 0xC056) {
                flagOperand_8107 = DsGlobals.Byte00B3;
                Alu8.Sub(flagOperand_8107, 0);
                if (flagOperand_8107 != 0) {
                    SI = Stack.Pop16();
                    (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x8115, () => unknown_017E_9B7B_0B35B());
                    if (DsGlobals.Word53F8 == 0) {
                        AL = (byte)(UInt8[DS, SI] & 0x0F);
                        if (AL != 0) {
                            VerifySpeculativeRunOrFail(cs1, 0x8122, SpeculativeRun_8122);
                            AH = 0;
                            Stack.Push16(SI);
                            VerifySpeculativeRunOrFail(cs1, 0x8125, SpeculativeRun_8125);
                            AX--;
                            AX <<= 1;
                            BX = 0x8197;
                            BX = (ushort)(0x8197 + AX);
                            throw FailAsUntested("Untested indirect call at 017E:812D");
                        }
                        AL = (byte)(UInt8[DS, SI + 2] & 0x1C);
                        if (AL == 0 || (UInt8[DS, SI] & 0x80) != 0) {
                            goto L_815F;
                        }
                        AX = (ushort)((ushort)(SI - 0xDD7E) >> 2);
                        BL = (byte)(DsGlobals.Byte53E2 << 2);
                        AH |= BL;
                        BP = CsGlobals.Word007B;
                        UInt16[CS, BP] = AX;
                        CsGlobals.Word007B += 2;
                    L_815F:
                        DsGlobals.Byte0015 = 0xFF;
                        UInt8[DS, SI] |= 0x80;
                        SI += 4;
                        AL = DsGlobals.Byte53EA;
                        DsGlobals.Byte53EA = 0;
                        if (AL == 0) {
                            goto L_8176;
                        }
                        VerifySpeculativeEntryOrFail(cs1, 0x8174, Signature_8174_xor);
                        SI = 0;
                    }
                L_8176:
                    flagOperand_8176 = DsGlobals.Byte51F2;
                    Alu8.Sub(flagOperand_8176, 0);
                    if (flagOperand_8176 == 0) {
                        flagOperand_817D = DsGlobals.Word53E2;
                        Alu16.Sub(flagOperand_817D, 0x0010);
                        if (flagOperand_817D < 0x0010) {
                            VerifySpeculativeEntryOrFail(cs1, 0x8184, Signature_8184_push);
                            Stack.Push16(SI);
                            VerifySpeculativeEntryOrFail(cs1, 0x8185, Signature_8185_call);
                            NearCall(cs1, 0x8188, unknown_017E_7B9E_0937EEntry);
                            throw FailAsUntested("Untested return from call at 017E:8185");
                        }
                    }
                    CarryFlag = false;
                    NearReturn();
                    return (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
                }
                VerifySpeculativeEntryOrFail(cs1, 0x810E, Signature_810E_call);
                NearCall(cs1, 0x8111, unknown_017E_6FC7_087A7_AsmEntry);
                throw FailAsUntested("Untested return from call at 017E:810E");
            }
            VerifySpeculativeRunOrFail(cs1, 0x80DE, SpeculativeRun_80DE);
            SI = AX;
            NearCall(cs1, 0x80E3, unknown_017E_9C16_0B3F6_AsmEntry);
            throw FailAsUntested("Untested return from call at 017E:80E0");
        }
        VerifySpeculativeRunOrFail(cs1, 0x80BA, SpeculativeRun_80BA);
        SI = AX;
        Stack.Push16(DS);
        VerifySpeculativeEntryOrFail(cs1, 0x80BD, Signature_80BD_call);
        NearCall(cs1, 0x80C0, unknown_017E_9C16_0B3F6_AsmEntry);
        throw FailAsUntested("Untested return from call at 017E:80BD");
    L_8058:
        VerifySpeculativeRunOrFail(cs1, 0x8058, SpeculativeRun_8058);
        CarryFlag = true;
        NearReturn();
        return (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_805A_0983A_Asm() {
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_805A_0983A();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, ushort result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_823B_09A1B() {
        byte byte1 = 0;
        ushort index = 0;
        CheckExternalEvents(cs1, 0x823B);
        byte1 = UInt8[DS, SI];
        index = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
        Alu8.Sub(byte1, 0x80);
        if (byte1 >= 0x80) {
            VerifySpeculativeEntryOrFail(cs1, 0x8258, Signature_8258_jne);
            if (byte1 != 0x80) {
                VerifySpeculativeRunOrFail(cs1, 0x825E, SpeculativeRun_825E);
                AX = UInt16[DS, index];
                SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
                NearReturn();
                return (EAX, ECX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag);
            }
            VerifySpeculativeRunOrFail(cs1, 0x825A, SpeculativeRun_825A);
            AL = UInt8[DS, index];
            SI = (ushort)(index + (ushort)(DirectionFlag ? -1 : 1));
            AH = Alu8.Xor(AH, AH);
            NearReturn();
            return (EAX, ECX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag);
        }
        Stack.Push16(BX);
        BL = UInt8[DS, index];
        SI = index;
        SI++;
        BH = 0;
        Alu8.Sub(byte1, 1);
        if (byte1 == 1) {
            AL = UInt8[DS, BX];
            AH = Alu8.Xor(AH, AH);
            BX = Stack.Pop16();
            NearReturn();
            return (EAX, ECX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag);
        }
        VerifySpeculativeRunOrFail(cs1, 0x824A, SpeculativeRun_824A);
        AX = UInt16[DS, BX];
        BX = Stack.Pop16();
        NearReturn();
        return (EAX, ECX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_823B_09A1B_Asm() {
        (EAX, ECX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_823B_09A1B();
        return Returned;
    }

    /// <summary>Inputs: BX. Does not return.</summary>
    public virtual Action unknown_017E_8260_09A40() {
        CheckExternalEvents(cs1, 0x8260);
        VerifySpeculativeRunOrFail(cs1, 0x8260, SpeculativeRun_8260);
        BX &= 0x001F;
        throw FailAsUntested("Untested indirect jump at 017E:8263");
    }

    /// <summary>Inputs: AX, EBP, DS. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13) unknown_017E_82B6_09A96() {
        ushort result5 = 0;
        ushort index = 0;
        ushort word1;
        ushort index2;
        CheckExternalEvents(cs1, 0x82B6);
        SP = Alu16.Sub(SP, 0x0032);
        BP = SP;
        AX = Alu16.Shl(AX, 1);
        SI = UInt16[DS, AX - 0x3BEA];
        while (true) {
            CheckExternalEvents(cs1, 0x82C3);
            (EAX, ECX, EBX, EBP, result5, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x82C6, () => unknown_017E_823B_09A1B());
            DX = AX;
            AL = UInt8[DS, result5];
            SI = (ushort)(result5 + (ushort)(DirectionFlag ? -1 : 1));
            if (AL == 0xFF) {
                goto L_82E6;
            }
            VerifySpeculativeRunOrFail(cs1, 0x82CD, SpeculativeRun_82CD);
            Alu8.And(AL, 0x80);
            if ((AL & 0x80) == 0) {
                break;
            }
            VerifySpeculativeEntryOrFail(cs1, 0x82DB, Signature_82DB_mov);
            SsUInt16[BP] = DX;
            VerifySpeculativeEntryOrFail(cs1, 0x82DE, Signature_82DE_mov);
            SsUInt16[BP + 2] = AX;
            VerifySpeculativeRunOrFail(cs1, 0x82E1, SpeculativeRun_82E1);
            BP = Alu16.Add(BP, 4);
        }
        VerifySpeculativeRunOrFail(cs1, 0x82D1, SpeculativeRun_82D1);
        BL = AL;
        NearCall(cs1, 0x82D6, unknown_017E_823B_09A1B_AsmEntry);
        throw FailAsUntested("Untested return from call at 017E:82D3");
    L_82E6:
        index = SP;
        Alu16.Sub(index, BP);
        if (index == BP) {
            SP += 0x0032;
            DX = Alu16.Or(DX, DX);
            SI = index;
            NearReturn();
            return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZeroFlag, DirectionFlag);
        }
        VerifySpeculativeEntryOrFail(cs1, 0x82EC, Signature_82EC_mov);
        SsUInt16[BP] = DX;
        VerifySpeculativeRunOrFail(cs1, 0x82EF, SpeculativeRun_82EF);
        word1 = UInt16[DS, index];
        index2 = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
        DX = word1;
        AX = UInt16[DS, index2];
        SI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
        BX = AX;
        AX = UInt16[DS, SI];
        SI += (ushort)(DirectionFlag ? -2 : 2);
        NearCall(cs1, 0x82F9, unknown_017E_8260_09A40Entry);
        throw FailAsUntested("Untested return from call at 017E:82F6");
    }

    public virtual Action unknown_017E_82B6_09A96_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZeroFlag, DirectionFlag) = unknown_017E_82B6_09A96();
        return Returned;
    }

    /// <summary>Inputs: DX, DS. Does not return.</summary>
    public virtual Action unknown_017E_835B_09B3B() {
        CheckExternalEvents(cs1, 0x835B);
        VerifySpeculativeRunOrFail(cs1, 0x835B, SpeculativeRun_835B);
        BP = 0x43DC;
        CX = 0x0012;
        BX = 8;
        NearCall(cs1, 0x8367, unknown_017E_B005_0C7E5_AsmEntry);
        throw FailAsUntested("Untested return from call at 017E:8364");
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_8382_09B62() {
        ushort word1 = 0;
        ushort index;
        byte flagOperand_8382 = 0;
        byte flagOperand_8389 = 0;
        byte flagOperand_83B5 = 0;
        CheckExternalEvents(cs1, 0x8382);
        flagOperand_8382 = DsGlobals.Byte5FE2;
        Alu8.Sub(flagOperand_8382, 0);
        if (flagOperand_8382 != 0) {
            VerifySpeculativeRunOrFail(cs1, 0x8389, SpeculativeRun_8389);
            flagOperand_8389 = DsGlobals.Byte5FE3;
            Alu8.Sub(flagOperand_8389, 0);
            if ((sbyte)flagOperand_8389 >= 0) {
                VerifySpeculativeRunOrFail(cs1, 0x8390, SpeculativeRun_8390);
                word1 = DsGlobals.Word5FE8;
                if (word1 == 0) {
                    VerifySpeculativeRunOrFail(cs1, 0x8397, SpeculativeRun_8397);
                    word1 = DsGlobals.Word54BF;
                    DsGlobals.Word5FE8 = word1;
                }
                VerifySpeculativeRunOrFail(cs1, 0x839D, SpeculativeRun_839D);
                AX = word1;
                AX -= DsGlobals.Word54BF;
                AX = (ushort)-AX;
                Alu16.Sub(AX, 0x00C8);
                if (AX >= 0x00C8) {
                    VerifySpeculativeRunOrFail(cs1, 0x83A8, SpeculativeRun_83A8);
                    index = DsGlobals.Word43F0;
                    AL = UInt8[DS, index];
                    SI = (ushort)(index + (ushort)(DirectionFlag ? -1 : 1));
                    AL = Alu8.Or(AL, AL);
                    if ((sbyte)AL < 0) {
                        VerifySpeculativeRunOrFail(cs1, 0x83B1, SpeculativeRun_83B1);
                        AL = DsGlobals.Byte43DC;
                        SI = (ushort)(0x43DC + (ushort)(DirectionFlag ? -1 : 1));
                        flagOperand_83B5 = DsGlobals.Byte5FE2;
                        Alu8.And(flagOperand_83B5, 2);
                        if ((flagOperand_83B5 & 2) != 0) {
                            VerifySpeculativeEntryOrFail(cs1, 0x83BC, Signature_83BC_call);
                            NearCall(cs1, 0x83BF, unknown_017E_835B_09B3BEntry);
                            throw FailAsUntested("Untested return from call at 017E:83BC");
                        }
                    }
                    VerifySpeculativeEntryOrFail(cs1, 0x83C0, Signature_83C0_mov);
                    DsGlobals.Word43F0 = SI;
                    VerifySpeculativeEntryOrFail(cs1, 0x83C4, Signature_83C4_jmp);
                    return unknown_017E_842D_09C0D();
                }
            }
        }
        return NearRet();
    }

    /// <summary>Inputs: AX, DS. Outputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_83C7_09BA7() {
        CheckExternalEvents(cs1, 0x83C7);
        NearCall(cs1, 0x83CA, unknown_017E_8499_09C79Entry);
        AL = 4;
        return unknown_017E_842D_09C0D();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: CX, EDX, EBX, EBP, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_845D_09C3D() {
        CheckExternalEvents(cs1, 0x845D);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = NearCall(cs1, 0x8460, () => unknown_017E_84A8_09C88());
        if (CarryFlag) {
            return unknown_017E_845C_09C3C_Asm();
        }
        DI = 0x5FDC;
        AX = DsGlobals.Word5FDC;
        AX = Alu16.Or(AX, DsGlobals.Word5FDE);
        if (AX != 0) {
            return unknown_017E_845C_09C3C_Asm();
        }
        VerifySpeculativeRunOrFail(cs1, 0x846C, SpeculativeRun_846C);
        CX = 0x9C50;
        return unknown_017E_BA52_0D232();
    }

    /// <summary>Inputs: AX, DS. Outputs: AX, EDX, EBX, EBP, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_8472_09C52() {
        CheckExternalEvents(cs1, 0x8472);
        NearCall(cs1, 0x8475, unknown_017E_8499_09C79Entry);
        Stack.Push16(AX);
        AX = Alu16.Add(AX, 0x0044);
        SI = AX;
        DI = DsGlobals.Word5FDC;
        ES = DsGlobals.Word5FDE;
        NearCall(cs1, 0x8482, unknown_017E_BA15_0D1F5Entry);
        AX = Stack.Pop16();
        DsGlobals.Byte5FE0 = AL;
        return NearRet();
    }

    /// <summary>Inputs: AX, DS. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_8499_09C79() {
        CheckExternalEvents(cs1, 0x8499);
        Stack.Push16(AX);
        DsGlobals.Byte5FE1 = 0;
        ushort targetSegment_849F = DsGlobals.Word44BE;
        ushort targetOffset_849F = DsGlobals.Word44BC;
        if (targetSegment_849F != cs3 || targetOffset_849F != 0x0109) {
            throw FailAsUntested($"Untested far call target {targetSegment_849F:X4}:{targetOffset_849F:X4} at 017E:849F");
        }
        FarCall(cs1, 0x84A3, cs3, unknown_209E_0109_20AE9Entry);
        DsGlobals.Byte5FE3 = AL;
        AX = Stack.Pop16();
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14, bool result15, bool result16, bool result17, bool result18) unknown_017E_84A8_09C88() {
        byte byte1 = 0;
        CheckExternalEvents(cs1, 0x84A8);
        byte1 = DsGlobals.Byte3EC0;
        Alu8.And(byte1, 0x10);
        if ((byte1 & 0x10) == 0) {
            Alu8.And(byte1, 3);
            if ((byte1 & 3) != 0) {
                CarryFlag = false;
                BL = byte1;
                NearReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
            }
        }
        VerifySpeculativeRunOrFail(cs1, 0x84B8, SpeculativeRun_84B8);
        CarryFlag = true;
        BL = byte1;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_84A8_09C88_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = unknown_017E_84A8_09C88();
        return Returned;
    }

    /// <summary>Inputs: AH, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_86BB_09E9B() {
        CheckExternalEvents(cs1, 0x86BB);
        AL = DsGlobals.Byte00B3;
        Stack.Push16(AX);
        AL = Alu8.Or(AL, 0x80);
        DsGlobals.Byte00B3 = AL;
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x86C7, () => unknown_017E_7AD2_092B2());
        AX = Stack.Pop16();
        DsGlobals.Byte00B3 = AL;
        NearReturn();
        return (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_86BB_09E9B_Asm() {
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_86BB_09E9B();
        return Returned;
    }

    /// <summary>Inputs: ECX, DX, BX, ESI, DS, FS, GS, DF. Outputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_8904_0A0E4() {
        CheckExternalEvents(cs1, 0x8904);
        Stack.Push16(DX);
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x8908, () => unknown_017E_895D_0A13D());
        DX = Stack.Pop16();
        AL = UInt8[ES, DI];
        NearReturn();
        return (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_8904_0A0E4_Asm() {
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_8904_0A0E4();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, DX, BX, ESI, DS, FS, GS, DF. Outputs: CX, EDX, BX, EBP, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, ushort result3, uint result4, uint result5, ushort result6, ushort result7, ushort result8, ushort result9, bool result10) unknown_017E_890D_0A0ED() {
        CheckExternalEvents(cs1, 0x890D);
        Stack.Save(BX, CX, DX, AX);
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x8914, () => unknown_017E_895D_0A13D());
        AX = Stack.Pop16();
        CX = AX;
        AX >>= 1;
        DI -= AX;
        DX = Alu16.Sub(DX, AX);
        if ((ushort)(DX + AX) < AX) {
            VerifySpeculativeRunOrFail(cs1, 0x891F, SpeculativeRun_891F);
            DX += BP;
            DI = Alu16.Add(DI, BP);
        }
        do {
            CheckExternalEvents(cs1, 0x8923);
            AL = UInt8[ES, DI];
            UInt8[DS, SI] = AL;
            UInt16[DS, SI + 1] = DI;
            SI += 3;
            DI++;
            DX++;
            Alu16.Sub(DX, BP);
            if (DX >= BP) {
                VerifySpeculativeRunOrFail(cs1, 0x8934, SpeculativeRun_8934);
                DX -= BP;
                DI = Alu16.Sub(DI, BP);
            }
            CX--;
        } while (CX != 0);
        (DX, CX, BX) = Stack.Restore3();
        NearReturn();
        return (CX, EDX, BX, EBP, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_890D_0A0ED_Asm() {
        (CX, EDX, BX, EBP, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_890D_0A0ED();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, DX, BX, ESI, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, ushort result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_893E_0A11E() {
        ushort word1 = 0;
        CheckExternalEvents(cs1, 0x893E);
        Stack.Push16(CX);
        word1 = (ushort)(CX >> 1);
        BX -= word1;
        Alu16.Sub(BX, 0xFF9E);
        if ((short)BX < -0x0062) {
            VerifySpeculativeEntryOrFail(cs1, 0x894A, Signature_894A_mov);
            BX = 0xFF9E;
        }
        SI = 0x66F6;
        do {
            CheckExternalEvents(cs1, 0x8950);
            Stack.Push16(AX);
            (CX, EDX, BX, EBP, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x8954, () => unknown_017E_890D_0A0ED());
            AX = Stack.Pop16();
            BX = Alu16.Inc(BX);
            CX--;
        } while (CX != 0);
        CX = Stack.Pop16();
        NearReturn();
        return (ECX, EDX, EBX, EBP, 0x66F6, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_893E_0A11E_Asm() {
        (ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_893E_0A11E();
        return Returned;
    }

    /// <summary>Inputs: ECX, DX, BX, ESI, DS, FS, GS, DF. Outputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_895D_0A13D() {
        ushort result = 0;
        ushort result3 = 0;
        ushort word1;
        bool flag1;
        CheckExternalEvents(cs1, 0x895D);
        (result, ECX, result3, EBX, EBP, ESI, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x8960, () => unknown_017E_8972_0A152());
        DI = DsGlobals.Word60C7;
        ES = DsGlobals.Word60C9;
        DI += result;
        word1 = BP;
        (AX, DX) = Mul16(word1, result3);
        flag1 = (AX & 0x8000) != 0;
        AX <<= 1;
        DX = (ushort)(DX + (flag1 ? 1 : 0));
        DI = Alu16.Add(DI, DX);
        NearReturn();
        return (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_895D_0A13D_Asm() {
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_895D_0A13D();
        return Returned;
    }

    /// <summary>Inputs: ECX, DX, BX, ESI, DS, FS, GS, DF. Outputs: AX, ECX, DX, EBX, EBP, ESI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, ushort result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, bool result10) unknown_017E_8972_0A152() {
        ushort index = 0;
        CheckExternalEvents(cs1, 0x8972);
        Stack.Push16(BX);
        index = (ushort)(BX * 8);
        if ((short)index >= 0) {
            AX = UInt16[DS, index + 0x63DE];
            BP = UInt16[DS, index + 0x63E0];
            BP = Alu16.Shl(BP, 1);
            BX = Stack.Pop16();
            NearReturn();
            return (AX, ECX, DX, EBX, EBP, ESI, DS, FS, GS, DirectionFlag);
        }
        BX = index;
        BX = (ushort)-BX;
        AX = UInt16[DS, BX + 0x63DE];
        AX = Alu16.Sub(0, AX);
        BP = UInt16[DS, BX + 0x63E0];
        BP = Alu16.Shl(BP, 1);
        BX = Stack.Pop16();
        NearReturn();
        return (AX, ECX, DX, EBX, EBP, ESI, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_8972_0A152_Asm() {
        (AX, ECX, DX, EBX, EBP, ESI, DS, FS, GS, DirectionFlag) = unknown_017E_8972_0A152();
        return Returned;
    }

    /// <summary>Inputs: ECX, DX, BX, ESI, DS, FS, GS, DF. Outputs: ECX, DX, SI, DI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, ushort result2, ushort result3, ushort result4, ushort result5, ushort result6, ushort result7, ushort result8, bool result9) unknown_017E_8997_0A177() {
        CheckExternalEvents(cs1, 0x8997);
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x899A, () => unknown_017E_895D_0A13D());
        AX = Alu16.Xor(AX, AX);
        (AX, DX) = Div16(divisor: BP, dividend: (uint)DX << 16);
        NearReturn();
        return (ECX, AX, SI, DI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_8997_0A177_Asm() {
        (ECX, DX, SI, DI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_8997_0A177();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_8D11_0A4F1() {
        CheckExternalEvents(cs1, 0x8D11);
        SI = 0x8D8A;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x8D17, () => unknown_017E_A5CA_0BDAA());
        SI = 0x91EE;
        return unknown_017E_A5CA_0BDAA();
    }

    public virtual Action unknown_017E_8D11_0A4F1_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_8D11_0A4F1();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_93E7_0ABC7() {
        CheckExternalEvents(cs1, 0x93E7);
        Stack.Push16(DsGlobals.Word5FEC);
        ushort popStackCheck_93EB = Stack.Peek16(0);
        ushort popDestinationCheck_93EB = DsGlobals.Word5FF0;
        ushort poppedValue_93EB = Stack.Pop16();
        DsGlobals.Word5FF0 = poppedValue_93EB;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_93E7_0ABC7_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_93E7_0ABC7();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, bool result10) unknown_017E_93F0_0ABD0() {
        CheckExternalEvents(cs1, 0x93F0);
        Stack.Push16(DsGlobals.Word5FEE);
        ushort popStackCheck_93F4 = Stack.Peek16(0);
        ushort popDestinationCheck_93F4 = DsGlobals.Word5FF0;
        ushort poppedValue_93F4 = Stack.Pop16();
        DsGlobals.Word5FF0 = poppedValue_93F4;
        NearReturn();
        return (ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_93F0_0ABD0_Asm() {
        (ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag) = unknown_017E_93F0_0ABD0();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_93F9_0ABD9() {
        CheckExternalEvents(cs1, 0x93F9);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x93FC, () => unknown_017E_93E7_0ABC7());
        Stack.Push16(DsGlobals.Word5FEE);
        Stack.Push16(DsGlobals.Word5FEC);
        ushort popStackCheck_9404 = Stack.Peek16(0);
        ushort popDestinationCheck_9404 = DsGlobals.Word5FEE;
        ushort poppedValue_9404 = Stack.Pop16();
        DsGlobals.Word5FEE = poppedValue_9404;
        switch (BP) {
            case 0x081B:
                NearCall(cs1, 0x940A, unknown_017E_081B_01FFBEntry);
                break;
            case 0x082A:
                NearCall(cs1, 0x940A, unknown_017E_082A_0200AEntry);
                break;
            case 0x0847:
                NearCall(cs1, 0x940A, unknown_017E_0847_02027Entry);
                break;
            case 0x084F:
                NearCall(cs1, 0x940A, unknown_017E_084F_0202FEntry);
                break;
            case 0x0861:
                NearCall(cs1, 0x940A, unknown_017E_0861_02041Entry);
                break;
            case 0x086D:
                NearCall(cs1, 0x940A, unknown_017E_086D_0204DEntry);
                break;
            case 0x08BE:
                NearCall(cs1, 0x940A, unknown_017E_08BE_0209EEntry);
                break;
            case 0x0913:
                NearCall(cs1, 0x940A, unknown_017E_0913_020F3Entry);
                break;
            case 0x09BA:
                NearCall(cs1, 0x940A, unknown_017E_09BA_0219AEntry);
                break;
            case 0x09D2:
                NearCall(cs1, 0x940A, unknown_017E_09D2_021B2Entry);
                break;
            case 0x0A49:
                NearCall(cs1, 0x940A, unknown_017E_0A49_02229Entry);
                break;
            case 0x0A4C:
                NearCall(cs1, 0x940A, unknown_017E_0A4C_0222CEntry);
                break;
            case 0x0A66:
                NearCall(cs1, 0x940A, unknown_017E_0A66_02246Entry);
                break;
            case 0x0A9F:
                NearCall(cs1, 0x940A, unknown_017E_0A9F_0227FEntry);
                break;
            case 0x0AA5:
                NearCall(cs1, 0x940A, unknown_017E_0AA5_02285Entry);
                break;
            case 0x0ABF:
                NearCall(cs1, 0x940A, unknown_017E_0ABF_0229FEntry);
                break;
            case 0x0AC7:
                NearCall(cs1, 0x940A, unknown_017E_0AC7_022A7Entry);
                break;
            case 0x0AD4:
                NearCall(cs1, 0x940A, unknown_017E_0AD4_022B4Entry);
                break;
            case 0x0AE8:
                NearCall(cs1, 0x940A, unknown_017E_0AE8_022C8Entry);
                break;
            case 0x0AF6:
                NearCall(cs1, 0x940A, unknown_017E_0AF6_022D6Entry);
                break;
            case 0x0B07:
                NearCall(cs1, 0x940A, unknown_017E_0B07_022E7Entry);
                break;
            case 0x0B0F:
                NearCall(cs1, 0x940A, unknown_017E_0B0F_022EFEntry);
                break;
            case 0x0B24:
                NearCall(cs1, 0x940A, unknown_017E_0B24_02304Entry);
                break;
            case 0x0B42:
                NearCall(cs1, 0x940A, unknown_017E_0B42_02322Entry);
                break;
            case 0x0B5C:
                NearCall(cs1, 0x940A, unknown_017E_0B5C_0233CEntry);
                break;
            case 0x0BBB:
                NearCall(cs1, 0x940A, unknown_017E_0BBB_0239BEntry);
                break;
            case 0x0BE4:
                NearCall(cs1, 0x940A, unknown_017E_0BE4_023C4Entry);
                break;
            case 0x0CF2:
                NearCall(cs1, 0x940A, unknown_017E_0CF2_024D2Entry);
                break;
            case 0x121C:
                NearCall(cs1, 0x940A, unknown_017E_121C_029FC_AsmEntry);
                break;
            case 0x13C4:
                NearCall(cs1, 0x940A, unknown_017E_13C4_02BA4Entry);
                break;
            case 0x940F:
                NearCall(cs1, 0x940A, unknown_017E_940F_0ABEF_AsmEntry);
                break;
            case 0x97A2:
                NearCall(cs1, 0x940A, unknown_017E_97A2_0AF82Entry);
                break;
            default:
                throw FailAsUntested($"Untested near call target 0x{BP:X4} at 017E:9408");
        }
        ushort popStackCheck_940A = Stack.Peek16(0);
        ushort popDestinationCheck_940A = DsGlobals.Word5FEE;
        ushort poppedValue_940A = Stack.Pop16();
        DsGlobals.Word5FEE = poppedValue_940A;
        return NearRet();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_940F_0ABEF() {
        CheckExternalEvents(cs1, 0x940F);
        ES = DsGlobals.Word5FF0;
        ushort targetSegment_9413 = DsGlobals.Word4426;
        ushort targetOffset_9413 = DsGlobals.Word4424;
        if (targetSegment_9413 != cs2 || targetOffset_9413 != 0x0118) {
            throw FailAsUntested($"Untested far call target {targetSegment_9413:X4}:{targetOffset_9413:X4} at 017E:9413");
        }
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = FarCall(cs1, 0x9417, cs2, () => unknown_1CFC_0118_1D0D8());
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_940F_0ABEF_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_940F_0ABEF();
        return Returned;
    }

    /// <summary>Inputs: AH, EBX, EBP, ESI, DS, FS, GS, DF. Outputs: EAX, EDX, EBP, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_9418_0ABF8() {
        CheckExternalEvents(cs1, 0x9418);
        AL = 0x0C;
        Stack.Push16(DS);
        ES = DsGlobals.Word5FEE;
        DS = DsGlobals.Word5FEC;
        BP = 0x54BF;
        ushort targetSegment_9426 = SsUInt16[0x447E];
        ushort targetOffset_9426 = SsUInt16[0x447C];
        if (targetSegment_9426 != cs2 || targetOffset_9426 != 0x015A) {
            throw FailAsUntested($"Untested far call target {targetSegment_9426:X4}:{targetOffset_9426:X4} at 017E:9426");
        }
        FarCall(cs1, 0x942B, cs2, unknown_1CFC_015A_1D11AEntry);
        DS = Stack.Pop16();
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_9439_0AC19() {
        ushort flagOperand_943C = 0;
        CheckExternalEvents(cs1, 0x9439);
        AX = DsGlobals.Word5FEC;
        flagOperand_943C = DsGlobals.Word5FEE;
        Alu16.Sub(AX, flagOperand_943C);
        if (AX != flagOperand_943C) {
            ushort targetSegment_9442 = DsGlobals.Word4486;
            ushort targetOffset_9442 = DsGlobals.Word4484;
            if (targetSegment_9442 != cs2 || targetOffset_9442 != 0x0160) {
                throw FailAsUntested($"Untested far call target {targetSegment_9442:X4}:{targetOffset_9442:X4} at 017E:9442");
            }
            FarCall(cs1, 0x9446, cs2, unknown_1CFC_0160_1D120Entry);
        }
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_944D_0AC2D() {
        CheckExternalEvents(cs1, 0x944D);
        DsGlobals.Byte60AF = 0x80;
        Stack.Push16(AX);
        Stack.Push16(DX);
        NearCall(cs1, 0x9457, unknown_017E_93F9_0ABD9Entry);
        DX = Stack.Pop16();
        AX = Stack.Pop16();
        Stack.Push16(DS);
        SI = DsGlobals.Word5FF4;
        ES = DsGlobals.Word5FEE;
        DS = DsGlobals.Word5FEC;
        BP = 0x54BF;
        ushort targetSegment_9469 = SsUInt16[0x4472];
        ushort targetOffset_9469 = SsUInt16[0x4470];
        if (targetSegment_9469 != cs2 || targetOffset_9469 != 0x0151) {
            throw FailAsUntested($"Untested far call target {targetSegment_9469:X4}:{targetOffset_9469:X4} at 017E:9469");
        }
        FarCall(cs1, 0x946E, cs2, unknown_1CFC_0151_1D111Entry);
        DS = Stack.Pop16();
        NearCall(cs1, 0x9472, unknown_017E_9826_0B006Entry);
        ushort targetSegment_9472 = DsGlobals.Word4486;
        ushort targetOffset_9472 = DsGlobals.Word4484;
        if (targetSegment_9472 != cs2 || targetOffset_9472 != 0x0160) {
            throw FailAsUntested($"Untested far call target {targetSegment_9472:X4}:{targetOffset_9472:X4} at 017E:9472");
        }
        FarCall(cs1, 0x9476, cs2, unknown_1CFC_0160_1D120Entry);
        DsGlobals.Byte60AF = 0;
        return NearRet();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_94A0_0AC80() {
        CheckExternalEvents(cs1, 0x94A0);
        AX = Alu16.Xor(AX, AX);
        return unknown_017E_94A7_0AC87();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_94A4_0AC84() {
        CheckExternalEvents(cs1, 0x94A4);
        AX = UInt16[0x0000AC85];
        return unknown_017E_94A7_0AC87();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_94A7_0AC87() {
        ushort index = 0;
        ushort index2 = 0;
        ushort flagOperand_94E5 = 0;
        CheckExternalEvents(cs1, 0x94A7);
        Stack.Push16(BX);
        BX = AX;
        ushort temp_94AA = BX;
        BX = DsGlobals.Word3E0C;
        DsGlobals.Word3E0C = temp_94AA;
        Alu16.Sub(AX, BX);
        if (AX != BX) {
            Stack.Push16(SI);
            Stack.Push16(DI);
            BX <<= 1;
            if ((short)BX >= 0) {
                SI = DsGlobals.Word54C0;
                UInt16[DS, BX + 0x5F5B] = SI;
            }
            SI = (ushort)(AX << 2);
            SI += 0x5E63;
            DI = UInt16[DS, SI];
            ES = UInt16[DS, SI + 2];
            BX = ES;
            BX = Alu16.Or(BX, BX);
            if (BX == 0) {
                Stack.Push16(CX);
                Stack.Push16(DX);
                Stack.Push16(BP);
                Stack.Push16(SI);
                SI = AX;
                NearCall(cs1, 0x94E5, unknown_017E_BA15_0D1F5Entry);
                flagOperand_94E5 = UInt16[ES, DI];
                Alu16.Sub(flagOperand_94E5, 2);
                if (flagOperand_94E5 > 2) {
                    (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs1, 0x94EE, () => unknown_017E_950F_0ACEF());
                }
                index = Stack.Pop16();
                index2 = UInt16[ES, DI];
                CX = Alu16.Sub(CX, index2);
                UInt16[DS, index] = index2;
                UInt16[DS, index + 2] = ES;
                AX = DsGlobals.Word3E0C;
                ushort targetSegment_94FC = DsGlobals.Word4456;
                ushort targetOffset_94FC = DsGlobals.Word4454;
                if (targetSegment_94FC != cs2 || targetOffset_94FC != 0x013C) {
                    throw FailAsUntested($"Untested far call target {targetSegment_94FC:X4}:{targetOffset_94FC:X4} at 017E:94FC");
                }
                SI = index;
                DI = index2;
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = FarCall(cs1, 0x9500, cs2, () => unknown_1CFC_013C_1D0FC());
                (BP, DX, CX) = Stack.Restore3();
            }
            else {
                Alu16.Sub(DI, 2);
                if (DI > 2) {
                    (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x94DA, () => unknown_017E_950F_0ACEF());
                }
            }
            DsGlobals.Word5FD7 = DI;
            DsGlobals.Word5FD9 = ES;
            (DI, SI) = Stack.Restore2();
        }
        BX = Stack.Pop16();
        return unknown_017E_950E_0ACEE_Asm();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_950F_0ACEF() {
        ushort word1;
        CheckExternalEvents(cs1, 0x950F);
        AX = DsGlobals.Word3E0C;
        AH = AL;
        byte temp_9514 = AL;
        AL = DsGlobals.Byte5FDB;
        DsGlobals.Byte5FDB = temp_9514;
        Alu8.Sub(AL, AH);
        if (AL == AH) {
            return unknown_017E_950E_0ACEE();
        }
        Stack.Push16(CX);
        Stack.Push16(DX);
        Stack.Push16(DI);
        SI = 2;
        while (true) {
            CheckExternalEvents(cs1, 0x9522);
            AX = UInt16[ES, SI];
            SI += (ushort)(DirectionFlag ? -2 : 2);
            Alu16.Sub(AX, 0x0100);
            if (AX != 0x0100) {
                goto L_952E;
            }
            SI = Alu16.Add(SI, 3);
            continue;
        L_952E:
            BX = AX;
            AX = Alu16.Inc(AX);
            if (AX == 0) {
                break;
            }
            CL = BH;
            BH = 0;
            CX &= 0x00FF;
            if (CX == 0) {
                VerifySpeculativeEntryOrFail(cs1, 0x953D, Signature_953D_inc);
                CH++;
            }
            word1 = BX;
            BX = (ushort)(word1 * 3);
            AX = CX;
            CX = (ushort)(AX * 3);
            DX = SI;
            SI = Alu16.Add(SI, CX);
            ushort targetSegment_954F = DsGlobals.Word440E;
            ushort targetOffset_954F = DsGlobals.Word440C;
            if (targetSegment_954F != cs2 || targetOffset_954F != 0x0106) {
                throw FailAsUntested($"Untested far call target {targetSegment_954F:X4}:{targetOffset_954F:X4} at 017E:954F");
            }
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = FarCall(cs1, 0x9553, cs2, () => unknown_1CFC_0106_1D0C6());
        }
        (DI, DX, CX) = Stack.Restore3();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_950F_0ACEF_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_950F_0ACEF();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, EDI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_9559_0AD39() {
        ushort index;
        CheckExternalEvents(cs1, 0x9559);
        Stack.Push16(BX);
        SI = DsGlobals.Word5FD7;
        ES = DsGlobals.Word5FD9;
        index = (ushort)(AX << 1);
        SI = Alu16.Add(SI, UInt16[ES, index + SI]);
        BX = Stack.Pop16();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_9559_0AD39_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_9559_0AD39();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, DS, FS, GS, DF. Outputs: AX, ECX, EDX, EBX, SI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, ushort result5, uint result6, ushort result7, ushort result8, ushort result9, bool result10) unknown_017E_9567_0AD47() {
        ushort index;
        byte byte1;
        ushort word1;
        CheckExternalEvents(cs1, 0x9567);
        Stack.Save(AX, SI);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x956C, () => unknown_017E_9559_0AD39());
        AX = UInt16[ES, SI];
        index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        AH &= 0x0F;
        AX >>= 1;
        DX -= AX;
        byte1 = UInt8[ES, index];
        SI = (ushort)(index + (ushort)(DirectionFlag ? -1 : 1));
        word1 = (ushort)(short)(sbyte)(byte1 >> 1);
        BX = Alu16.Sub(BX, word1);
        (SI, AX) = Stack.Restore2();
        NearReturn();
        return (AX, ECX, EDX, EBX, SI, EDI, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_9567_0AD47_Asm() {
        (AX, ECX, EDX, EBX, SI, EDI, DS, FS, GS, DirectionFlag) = unknown_017E_9567_0AD47();
        return Returned;
    }

    /// <summary>Inputs: EAX, EDX, EBX, SI. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_9580_0AD60() {
        ushort word1 = 0;
        ushort index = 0;
        ushort word2;
        ushort index2;
        while (true) {
            CheckExternalEvents(cs1, 0x9580);
            word1 = UInt16[DS, SI];
            index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
            Alu16.Sub(word1, 0xFFFF);
            AX = word1;
            SI = index;
            if (ZeroFlag) {
                return unknown_017E_95D1_0ADB1_Asm();
            }
            BX = word1;
            word2 = UInt16[DS, index];
            index2 = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
            DX = word2;
            AX = UInt16[DS, index2];
            SI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
            (BX, AX) = (AX, BX);
            Stack.Push16(SI);
            NearCall(cs1, 0x9591, unknown_017E_9594_0AD74Entry);
            SI = Stack.Pop16();
        }
    }

    /// <summary>Inputs: AX, EDX, BX, EBP, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_9594_0AD74() {
        ushort index;
        ushort word1 = 0;
        ushort word2;
        ushort word3;
        CheckExternalEvents(cs1, 0x9594);
        ES = DsGlobals.Word5FF0;
        SI = DsGlobals.Word5FD7;
        DS = DsGlobals.Word5FD9;
        BP = (ushort)((AX & 0x01FF) << 1);
        SI += UInt16[DS, BP + SI];
        CX = AX;
        Stack.Push16(AX);
        AX = UInt16[DS, SI];
        index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        CH &= 0x60;
        AH |= CH;
        DI = AX;
        word1 = UInt16[DS, index];
        SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
        CX = word1;
        if (CsGlobals.Byte957F != 0) {
            CH = CsGlobals.Byte957F;
        }
        AX = Stack.Pop16();
        AX = Alu16.And(AX, 0x1C00);
        if (AX != 0) {
            goto L_95D2;
        }
        ushort targetSegment_95C8 = SsUInt16[0x441A];
        ushort targetOffset_95C8 = SsUInt16[0x4418];
        if (targetSegment_95C8 != cs2 || targetOffset_95C8 != 0x010F) {
            throw FailAsUntested($"Untested far call target {targetSegment_95C8:X4}:{targetOffset_95C8:X4} at 017E:95C8");
        }
        FarCall(cs1, 0x95CD, cs2, unknown_1CFC_010F_1D0CFEntry);
        AX = SS;
        DS = AX;
        return unknown_017E_95D1_0ADB1_Asm();
    L_95D2:
        (AH, AL) = (AL, AH);
        BP = SsUInt16[(AX >> 1) + 0x3DFC];
        AX = (ushort)(DI & 0x01FF);
        Stack.Push16(DX);
        (AH, AL) = (AL, AH);
        (word2, DX) = Div16(divisor: BP, dividend: (uint)AX);
        word3 = Stack.Pop16();
        Stack.Push16(word2);
        AX = CX;
        AH = 0;
        Stack.Push16(word3);
        (AH, AL) = (AL, AH);
        (AX, DX) = Div16(divisor: BP, dividend: (uint)AX);
        DX = Stack.Pop16();
        CL = AL;
        AX = Stack.Pop16();
        DI = Alu16.Or(DI, DI);
        if ((short)DI < 0) {
            (AX, ECX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x9600, () => unknown_017E_960A_0ADEA());
        }
        ushort targetSegment_9600 = SsUInt16[0x4492];
        ushort targetOffset_9600 = SsUInt16[0x4490];
        if (targetSegment_9600 != cs2 || targetOffset_9600 != 0x0169) {
            throw FailAsUntested($"Untested far call target {targetSegment_9600:X4}:{targetOffset_9600:X4} at 017E:9600");
        }
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = FarCall(cs1, 0x9605, cs2, () => unknown_1CFC_0169_1D129());
        AX = SS;
        DS = AX;
        return NearRet();
    }

    /// <summary>Inputs: AX, CX, EDX, BX, BP, SI, DI, ES, DS, FS, GS, DF. Outputs: AX, ECX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, ushort result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_960A_0ADEA() {
        ushort word1;
        ushort word2;
        CheckExternalEvents(cs1, 0x960A);
        Stack.Save(AX, BX, CX, DI);
        Stack.Push16(ES);
        Stack.Push16(BP);
        Stack.Push16(SS);
        ES = Stack.Pop16();
        word1 = DI;
        DI = 0x66F6;
        BP = (ushort)((ushort)((word1 & 0x01FF) + 3) >> 2);
        BP <<= 1;
        CX = UInt16[DS, SI - 2];
        CH = Alu8.Xor(CH, CH);
        do {
            CheckExternalEvents(cs1, 0x9629);
            Stack.Push16(CX);
            BX = BP;
            while (true) {
                CheckExternalEvents(cs1, 0x962C);
                AL = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                if ((AL & 0x80) != 0) {
                    goto L_963F;
                }
                CX = (ushort)((byte)(1 + AL) | 0);
                BX = Alu16.Sub(BX, CX);
                while (CX != 0) {
                    UInt8[ES, DI] = UInt8[DS, SI];
                    SI += (ushort)(DirectionFlag ? -1 : 1);
                    DI += (ushort)(DirectionFlag ? -1 : 1);
                    CX--;
                }
                if (BX != 0) {
                    continue;
                }
                else {
                    break;
                }
            L_963F:
                CX = (ushort)((byte)(1 - AL) | 0);
                BX = Alu16.Sub(BX, CX);
                AL = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                while (CX != 0) {
                    UInt8[ES, DI] = AL;
                    DI += (ushort)(DirectionFlag ? -1 : 1);
                    CX--;
                }
                if (BX == 0) {
                    goto L_964C;
                }
            }
        L_964C:
            CX = Stack.Pop16();
            CX--;
        } while (CX != 0);
        SI = 0x66F6;
        word2 = SS;
        DS = word2;
        BP = Stack.Pop16();
        ES = Stack.Pop16();
        (DI, CX, BX, AX) = Stack.Restore4();
        NearReturn();
        return (AX, ECX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_960A_0ADEA_Asm() {
        (AX, ECX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_960A_0ADEA();
        return Returned;
    }

    /// <summary>Inputs: AX, EDX, BX, EBP, DS, FS, GS, DF. Outputs: EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_965D_0AE3D() {
        CheckExternalEvents(cs1, 0x965D);
        Stack.Save(BX, DX);
        NearCall(cs1, 0x9662, unknown_017E_9594_0AD74Entry);
        (DX, BX) = Stack.Restore2();
        return NearRet();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_9665_0AE45() {
        CheckExternalEvents(cs1, 0x9665);
        Stack.Save(BX, DX);
        NearCall(cs1, 0x966A, unknown_017E_966D_0AE4DEntry);
        (DX, BX) = Stack.Restore2();
        return NearRet();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_966D_0AE4D() {
        ushort index;
        ushort word1;
        ushort index2;
        CheckExternalEvents(cs1, 0x966D);
        ES = DsGlobals.Word5FF0;
        SI = DsGlobals.Word5FD7;
        DS = DsGlobals.Word5FD9;
        index = (ushort)(AX << 1);
        SI += UInt16[DS, index + SI];
        word1 = UInt16[DS, SI];
        index2 = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        DI = word1;
        AX = UInt16[DS, index2];
        SI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
        AH = Alu8.Xor(AH, AH);
        CX = AX;
        BP = 0x5E53;
        ushort targetSegment_9687 = SsUInt16[0x441E];
        ushort targetOffset_9687 = SsUInt16[0x441C];
        if (targetSegment_9687 != cs2 || targetOffset_9687 != 0x0112) {
            throw FailAsUntested($"Untested far call target {targetSegment_9687:X4}:{targetOffset_9687:X4} at 017E:9687");
        }
        FarCall(cs1, 0x968C, cs2, unknown_1CFC_0112_1D0D2Entry);
        AX = SS;
        DS = AX;
        return unknown_017E_9690_0AE70_Asm();
    }

    /// <summary>Inputs: EAX, EDX, EBX, SI. Outputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_9691_0AE71() {
        ushort word1 = 0;
        ushort index = 0;
        ushort word2;
        ushort index2;
        while (true) {
            CheckExternalEvents(cs1, 0x9691);
            word1 = UInt16[DS, SI];
            index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
            Alu16.Sub(word1, 0xFFFF);
            AX = word1;
            SI = index;
            if (ZeroFlag) {
                return unknown_017E_9690_0AE70_Asm();
            }
            BX = word1;
            word2 = UInt16[DS, index];
            index2 = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
            DX = word2;
            AX = UInt16[DS, index2];
            SI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
            (BX, AX) = (AX, BX);
            Stack.Push16(SI);
            NearCall(cs1, 0x96A2, unknown_017E_966D_0AE4DEntry);
            SI = Stack.Pop16();
        }
    }

    /// <summary>Inputs: AX, ECX, DX, BX, EBP, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, ushort result2) unknown_017E_96A5_0AE85() {
        ushort index;
        ushort index2;
        CheckExternalEvents(cs1, 0x96A5);
        ES = DsGlobals.Word5FF0;
        SI = DsGlobals.Word5FD7;
        DS = DsGlobals.Word5FD9;
        index = (ushort)(AX << 1);
        SI += UInt16[DS, index + SI];
        AX = UInt16[DS, SI];
        index2 = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        DI = AX;
        AH &= 0x0F;
        AX >>= 1;
        DX -= AX;
        AX = UInt16[DS, index2];
        SI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
        AH = 0;
        CX = AX;
        AX >>= 1;
        BX = Alu16.Sub(BX, AX);
        BP = 0x5E53;
        ushort targetSegment_96CA = SsUInt16[0x441E];
        ushort targetOffset_96CA = SsUInt16[0x441C];
        if (targetSegment_96CA != cs2 || targetOffset_96CA != 0x0112) {
            throw FailAsUntested($"Untested far call target {targetSegment_96CA:X4}:{targetOffset_96CA:X4} at 017E:96CA");
        }
        FarCall(cs1, 0x96CF, cs2, unknown_1CFC_0112_1D0D2Entry);
        AX = SS;
        DS = AX;
        NearReturn();
        return (EAX, DS);
    }

    public virtual Action unknown_017E_96A5_0AE85_Asm() {
        (EAX, DS) = unknown_017E_96A5_0AE85();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, EBP, SI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_96D4_0AEB4() {
        ushort index;
        ushort word1;
        ushort word2 = 0;
        ushort word3 = 0;
        ushort word4;
        ushort index2;
        ushort word5;
        ushort word6 = 0;
        CheckExternalEvents(cs1, 0x96D4);
        Stack.Push16(DS);
        Stack.Push16(DS);
        Stack.Push16(AX);
        Stack.Push16(SI);
        ushort targetSegment_96D8 = DsGlobals.Word442A;
        ushort targetOffset_96D8 = DsGlobals.Word4428;
        if (targetSegment_96D8 != cs2 || targetOffset_96D8 != 0x011B) {
            throw FailAsUntested($"Untested far call target {targetSegment_96D8:X4}:{targetOffset_96D8:X4} at 017E:96D8");
        }
        FarCall(cs1, 0x96DC, cs2, unknown_1CFC_011B_1D0DBEntry);
        index = Stack.Pop16();
        word1 = Stack.Pop16();
        DS = Stack.Pop16();
        word2 = UInt16[DS, index];
        Stack.Push16(word2);
        word3 = UInt16[DS, index + 2];
        Stack.Push16(word3);
        word4 = (ushort)(UInt16[DS, index + 4] - word2);
        Stack.Push16(word4);
        CX = (ushort)(UInt16[DS, index + 6] - word3);
        Stack.Push16(CX);
        SI = DsGlobals.Word5FD7;
        DS = DsGlobals.Word5FD9;
        BP = (ushort)(word1 << 1);
        SI += UInt16[DS, BP + SI];
        AX = UInt16[DS, SI];
        index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        DI = AX;
        AX &= 0x01FF;
        Stack.Push16(AX);
        AX = UInt16[DS, index];
        SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
        CX = AX;
        AH = Alu8.Xor(AH, AH);
        Stack.Push16(AX);
        ushort targetSegment_970A = SsUInt16[0x441A];
        ushort targetOffset_970A = SsUInt16[0x4418];
        if (targetSegment_970A != cs2 || targetOffset_970A != 0x010F) {
            throw FailAsUntested($"Untested far call target {targetSegment_970A:X4}:{targetOffset_970A:X4} at 017E:970A");
        }
        DX = word2;
        BX = word3;
        FarCall(cs1, 0x970F, cs2, unknown_1CFC_010F_1D0CFEntry);
        Stack.Push16(ES);
        DS = Stack.Pop16();
        index2 = SP;
        word5 = SsUInt16[index2 + 0x0A];
        BX = SsUInt16[index2 + 8];
        Stack.Push16(BX);
        Stack.Push16(word5);
        Stack.Push16(SsUInt16[index2]);
        Stack.Push16(SsUInt16[index2 + 2]);
        Stack.Push16(BX);
        Stack.Push16(word5);
        BP = SP;
        DX = SsUInt16[BP + 0x12];
        DX = Alu16.Sub(DX, SsUInt16[BP + 4]);
        do {
            CheckExternalEvents(cs1, 0x972B);
            word6 = SsUInt16[BP + 4];
            SsUInt16[BP + 8] += word6;
            DX = Alu16.Sub(DX, word6);
            if ((ushort)(DX + word6) < word6) {
                VerifySpeculativeEntryOrFail(cs1, 0x9735, Signature_9735_add);
                SsUInt16[BP + 4] = Alu16.Add(SsUInt16[BP + 4], DX);
            }
            Stack.Push16(DX);
            ushort targetSegment_9739 = SsUInt16[0x4482];
            ushort targetOffset_9739 = SsUInt16[0x4480];
            if (targetSegment_9739 != cs2 || targetOffset_9739 != 0x015D) {
                throw FailAsUntested($"Untested far call target {targetSegment_9739:X4}:{targetOffset_9739:X4} at 017E:9739");
            }
            AX = word6;
            (EAX, ECX, EDX, EBX, EBP, ES, FS, GS, DirectionFlag) = FarCall(cs1, 0x973E, cs2, () => unknown_1CFC_015D_1D11D());
            DX = Stack.Pop16();
            Alu16.Sub(DX, 0);
        } while ((short)DX > 0);
        word1 = SsUInt16[BP + 0x12];
        SsUInt16[BP + 4] = word1;
        AX = SsUInt16[BP];
        SsUInt16[BP + 8] = AX;
        BX = (ushort)(SsUInt16[BP + 0x10] - SsUInt16[BP + 6]);
        if (BX == 0) {
            SP = Alu16.Add(SP, 0x0018);
            DS = Stack.Pop16();
            return NearRet();
        }
        VerifySpeculativeRunOrFail(cs1, 0x9758, SpeculativeRun_9758);
        word1 = SsUInt16[BP + 6];
        SsUInt16[BP + 0x0A] += word1;
        VerifySpeculativeRunOrFail(cs1, 0x975E, SpeculativeRun_975E);
        BX -= word1;
        if ((ushort)(BX + word1) < word1) {
            VerifySpeculativeEntryOrFail(cs1, 0x9762, Signature_9762_add);
            SsUInt16[BP + 6] += BX;
        }
        VerifySpeculativeEntryOrFail(cs1, 0x9765, Signature_9765_push);
        Stack.Push16(BX);
        VerifySpeculativeEntryOrFail(cs1, 0x9766, Signature_9766_call);
        throw FailAsUntested("Untested indirect far call at 017E:9766");
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_9776_0AF56() {
        CheckExternalEvents(cs1, 0x9776);
        Stack.Push16(DS);
        ES = DsGlobals.Word5FF4;
        DS = DsGlobals.Word5FF0;
        ushort targetSegment_977F = SsUInt16[0x4432];
        ushort targetOffset_977F = SsUInt16[0x4430];
        if (targetSegment_977F != cs2 || targetOffset_977F != 0x0121) {
            throw FailAsUntested($"Untested far call target {targetSegment_977F:X4}:{targetOffset_977F:X4} at 017E:977F");
        }
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = FarCall(cs1, 0x9784, cs2, () => unknown_1CFC_0121_1D0E1());
        DS = Stack.Pop16();
        return NearRet();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBP, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_9796_0AF76() {
        CheckExternalEvents(cs1, 0x9796);
        SI = 0x1440;
        ES = DsGlobals.Word5FF0;
        ushort targetSegment_979D = DsGlobals.Word442A;
        ushort targetOffset_979D = DsGlobals.Word4428;
        if (targetSegment_979D != cs2 || targetOffset_979D != 0x011B) {
            throw FailAsUntested($"Untested far call target {targetSegment_979D:X4}:{targetOffset_979D:X4} at 017E:979D");
        }
        FarCall(cs1, 0x97A1, cs2, unknown_1CFC_011B_1D0DBEntry);
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_97A2_0AF82() {
        CheckExternalEvents(cs1, 0x97A2);
        SI = 0x1440;
        return unknown_017E_97AA_0AF8A();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_97A7_0AF87() {
        CheckExternalEvents(cs1, 0x97A7);
        SI = 0x5E53;
        return unknown_017E_97AA_0AF8A();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_97AA_0AF8A() {
        CheckExternalEvents(cs1, 0x97AA);
        DX = UInt16[DS, SI];
        BX = UInt16[DS, SI + 2];
        BP = UInt16[DS, SI + 4];
        AX = UInt16[DS, SI + 6];
        BP = Alu16.Sub(BP, DX);
        if (!CarryFlag && !ZeroFlag) {
            AX = Alu16.Sub(AX, BX);
            if (!CarryFlag && !ZeroFlag) {
                ES = DsGlobals.Word5FEC;
                Stack.Push16(DS);
                DS = DsGlobals.Word5FF4;
                ushort targetSegment_97C6 = SsUInt16[0x443E];
                ushort targetOffset_97C6 = SsUInt16[0x443C];
                if (targetSegment_97C6 != cs2 || targetOffset_97C6 != 0x012A) {
                    throw FailAsUntested($"Untested far call target {targetSegment_97C6:X4}:{targetOffset_97C6:X4} at 017E:97C6");
                }
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = FarCall(cs1, 0x97CB, cs2, () => unknown_1CFC_012A_1D0EA());
                DS = Stack.Pop16();
            }
        }
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_97D0_0AFB0() {
        CheckExternalEvents(cs1, 0x97D0);
        DX = UInt16[DS, SI];
        BX = UInt16[DS, SI + 2];
        BP = UInt16[DS, SI + 4];
        AX = UInt16[DS, SI + 6];
        BP = Alu16.Sub(BP, DX);
        if (!CarryFlag && !ZeroFlag) {
            AX = Alu16.Sub(AX, BX);
            if (!CarryFlag && !ZeroFlag) {
                ES = DsGlobals.Word5FF4;
                Stack.Push16(DS);
                DS = DsGlobals.Word5FEC;
                ushort targetSegment_97EC = SsUInt16[0x4436];
                ushort targetOffset_97EC = SsUInt16[0x4434];
                if (targetSegment_97EC != cs2 || targetOffset_97EC != 0x0124) {
                    throw FailAsUntested($"Untested far call target {targetSegment_97EC:X4}:{targetOffset_97EC:X4} at 017E:97EC");
                }
                FarCall(cs1, 0x97F1, cs2, unknown_1CFC_0124_1D0E4Entry);
                DS = Stack.Pop16();
            }
        }
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_9826_0B006() {
        CheckExternalEvents(cs1, 0x9826);
        Stack.Push16(DS);
        ES = DsGlobals.Word5FEE;
        DS = DsGlobals.Word5FEC;
        ushort targetSegment_982F = SsUInt16[0x4442];
        ushort targetOffset_982F = SsUInt16[0x4440];
        if (targetSegment_982F != cs2 || targetOffset_982F != 0x012D) {
            throw FailAsUntested($"Untested far call target {targetSegment_982F:X4}:{targetOffset_982F:X4} at 017E:982F");
        }
        FarCall(cs1, 0x9834, cs2, unknown_1CFC_012D_1D0EDEntry);
        DS = Stack.Pop16();
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_9836_0B016() {
        CheckExternalEvents(cs1, 0x9836);
        AX = DsGlobals.Word6001;
        Alu16.Sub(AX, 0x0098);
        if (AX >= 0x0098) {
            SI = 0x1440;
            return unknown_017E_9849_0B029();
        }
        VerifySpeculativeEntryOrFail(cs1, 0x983E, Signature_983E_call);
        NearCall(cs1, 0x9841, unknown_017E_A720_0BF00_AsmEntry);
        throw FailAsUntested("Untested return from call at 017E:983E");
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_9846_0B026() {
        CheckExternalEvents(cs1, 0x9846);
        SI = 0x5E53;
        return unknown_017E_9849_0B029();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_9849_0B029() {
        CheckExternalEvents(cs1, 0x9849);
        DX = UInt16[DS, SI];
        BX = UInt16[DS, SI + 2];
        BP = UInt16[DS, SI + 4];
        AX = UInt16[DS, SI + 6];
        if (DsGlobals.Byte3977 == 0) {
            VerifySpeculativeRunOrFail(cs1, 0x985B, SpeculativeRun_985B);
            if (AX >= 0x0089) {
                VerifySpeculativeRunOrFail(cs1, 0x9860, SpeculativeRun_9860);
                if (BP >= 0x007E) {
                    VerifySpeculativeRunOrFail(cs1, 0x9866, SpeculativeRun_9866);
                    Alu16.Sub(DX, 0x00C2);
                    if (DX < 0x00C2) {
                        VerifySpeculativeEntryOrFail(cs1, 0x986C, Signature_986C_push);
                        Stack.Push16(AX);
                        VerifySpeculativeEntryOrFail(cs1, 0x986D, Signature_986D_push);
                        Stack.Push16(BX);
                        VerifySpeculativeEntryOrFail(cs1, 0x986E, Signature_986E_push);
                        Stack.Push16(DX);
                        VerifySpeculativeEntryOrFail(cs1, 0x986F, Signature_986F_push);
                        Stack.Push16(BP);
                        VerifySpeculativeEntryOrFail(cs1, 0x9870, Signature_9870_call);
                        NearCall(cs1, 0x9873, unknown_017E_146D_02C4DEntry);
                        throw FailAsUntested("Untested return from call at 017E:9870");
                    }
                }
            }
        }
        BP = Alu16.Sub(BP, DX);
        if (!CarryFlag && !ZeroFlag) {
            AX = Alu16.Sub(AX, BX);
            if (!CarryFlag && !ZeroFlag) {
                Stack.Push16(DS);
                ES = DsGlobals.Word5FEE;
                DS = DsGlobals.Word5FEC;
                ushort targetSegment_9888 = SsUInt16[0x4446];
                ushort targetOffset_9888 = SsUInt16[0x4444];
                if (targetSegment_9888 != cs2 || targetOffset_9888 != 0x0130) {
                    throw FailAsUntested($"Untested far call target {targetSegment_9888:X4}:{targetOffset_9888:X4} at 017E:9888");
                }
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = FarCall(cs1, 0x988D, cs2, () => unknown_1CFC_0130_1D0F0());
                DS = Stack.Pop16();
            }
        }
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBX, EBP, ESI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_98D8_0B0B8() {
        ushort index = 0;
        ushort index2 = 0;
        ushort index3 = 0;
        CheckExternalEvents(cs1, 0x98D8);
        NearCall(cs1, 0x98DB, unknown_017E_94A4_0AC84Entry);
        AX = DsGlobals.Word47C8;
        index = (ushort)(0x47C8 + (ushort)(DirectionFlag ? -2 : 2));
        AX = Alu16.Or(AX, AX);
        if (AX != 0) {
            AH = 0x11;
            AX = (ushort)((ushort)AL * 0x0011);
            index += AX;
            Alu16.Sub(DI, index);
            if (DI < index) {
                UInt8[DS, DI + 0x0C] = Alu8.Or(UInt8[DS, DI + 0x0C], 0x80);
                Stack.Push16(index);
                Stack.Push16(DI);
                SI = DI;
                NearCall(cs1, 0x98F8, unknown_017E_99FB_0B1DBEntry);
                index2 = Stack.Pop16();
                CX = Stack.Pop16();
                Stack.Push16(index2);
                index3 = (ushort)(index2 + 0x11);
                CarryFlag = CX < index3;
                CX -= index3;
                if (CX != 0) {
                    Stack.Push16(DS);
                    ES = Stack.Pop16();
                    while (CX != 0) {
                        UInt8[ES, index2] = UInt8[DS, index3];
                        index3 += (ushort)(DirectionFlag ? -1 : 1);
                        index2 += (ushort)(DirectionFlag ? -1 : 1);
                        CX--;
                    }
                }
                DsGlobals.Word47C8 = Alu16.Dec(DsGlobals.Word47C8);
                DI = Stack.Pop16();
                index = 0x5395;
                CX = 4;
                do {
                    CheckExternalEvents(cs1, 0x9911);
                    SI = index;
                    AX = UInt16[DS, SI];
                    index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
                    Alu16.Sub(AX, DI);
                    if (AX >= DI) {
                        VerifySpeculativeEntryOrFail(cs1, 0x9916, Signature_9916_sub);
                        UInt16[DS, index - 2] = Alu16.Sub(UInt16[DS, index - 2], 0x0011);
                    }
                    CX--;
                } while (CX != 0);
            }
        }
        SI = index;
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_9959_0B139() {
        ushort result = 0;
        ushort index;
        ushort index2;
        CheckExternalEvents(cs1, 0x9959);
        Stack.Push16(AX);
        NearCall(cs1, 0x995D, unknown_017E_94A4_0AC84Entry);
        AX = Stack.Pop16();
        (result, ECX, EDX, EBX, SI, EDI, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x9961, () => unknown_017E_9567_0AD47());
        Stack.Push16(SI);
        BP = result;
        AX = DsGlobals.Word47C8;
        DsGlobals.Word47C8 = Alu16.Inc(DsGlobals.Word47C8);
        AH = 0x11;
        AX = Alu8.Mul(AL, 0x11);
        (BP, AX) = (AX, BP);
        index = (ushort)(BP + 0x47CA);
        UInt16[DS, index] = DX;
        UInt16[DS, index + 2] = BX;
        UInt16[DS, index + 8] = AX;
        UInt16[DS, index + 0x0A] = SI;
        UInt8[DS, index + 0x0C] = 0;
        DI = index;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0x9985, () => unknown_017E_9559_0AD39());
        AX = UInt16[ES, SI];
        index2 = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        AH &= 0x0F;
        DX += AX;
        BL = Alu8.Add(BL, UInt8[ES, index2]);
        BH = Alu8.Adc(BH, 0);
        UInt16[DS, DI + 4] = DX;
        UInt16[DS, DI + 6] = BX;
        SI = Stack.Pop16();
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_99AF_0B18F() {
        ushort index;
        ushort index2;
        ushort word1 = 0;
        ushort word2 = 0;
        CheckExternalEvents(cs1, 0x99AF);
        NearCall(cs1, 0x99B2, unknown_017E_94A4_0AC84Entry);
        index = DI;
        SP -= 8;
        index2 = SP;
        Stack.Push16(DS);
        ES = Stack.Pop16();
        UInt16[ES, index2] = UInt16[DS, index];
        SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
        DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
        UInt16[ES, DI] = UInt16[DS, SI];
        index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
        UInt16[ES, index2] = UInt16[DS, index];
        SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
        DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
        UInt16[ES, DI] = UInt16[DS, SI];
        SI += (ushort)(DirectionFlag ? -2 : 2);
        DI += (ushort)(DirectionFlag ? -2 : 2);
        SI -= 8;
        DI -= 8;
        UInt16[DS, SI] += DX;
        UInt16[DS, SI + 2] += BX;
        UInt16[DS, SI + 4] += DX;
        UInt16[DS, SI + 6] += BX;
        if ((short)DX < 0) {
            word1 = UInt16[DS, SI];
            UInt16[DS, DI] = word1;
        }
        else {
            word1 = UInt16[DS, SI + 4];
            UInt16[DS, DI + 4] = word1;
        }
        BX = Alu16.Or(BX, BX);
        if ((short)BX < 0) {
            word2 = UInt16[DS, SI + 2];
            UInt16[DS, DI + 2] = word2;
        }
        else {
            word2 = UInt16[DS, SI + 6];
            UInt16[DS, DI + 6] = word2;
        }
        SI = DI;
        AX = word2;
        NearCall(cs1, 0x99F7, unknown_017E_99FB_0B1DBEntry);
        SP = Alu16.Add(SP, 8);
        return unknown_017E_99FA_0B1DA();
    }

    public virtual Action unknown_017E_99AF_0B18F_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_99AF_0B18F();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_99FB_0B1DB() {
        ushort word1;
        ushort word2 = 0;
        ushort index = 0;
        ushort index2 = 0;
        ushort word3 = 0;
        ushort index3 = 0;
        ushort index4 = 0;
        ushort word4 = 0;
        ushort index5 = 0;
        ushort index6 = 0;
        ushort word5 = 0;
        ushort index7;
        ushort flagOperand_9A08 = 0;
        ushort flagOperand_9A10 = 0;
        ushort flagOperand_9A18 = 0;
        ushort flagOperand_9A53 = 0;
        ushort flagOperand_9A60 = 0;
        CheckExternalEvents(cs1, 0x99FB);
        NearCall(cs1, 0x99FE, unknown_017E_94A4_0AC84Entry);
        if ((sbyte)DsGlobals.Byte600F >= 0) {
            VerifySpeculativeRunOrFail(cs1, 0x9A05, SpeculativeRun_9A05);
            AX = DsGlobals.Word600D;
            flagOperand_9A08 = UInt16[DS, SI + 6];
            if ((short)AX < (short)flagOperand_9A08) {
                VerifySpeculativeRunOrFail(cs1, 0x9A0D, SpeculativeRun_9A0D);
                AX += 0x0010;
                flagOperand_9A10 = UInt16[DS, SI + 2];
                if ((short)AX > (short)flagOperand_9A10) {
                    VerifySpeculativeRunOrFail(cs1, 0x9A15, SpeculativeRun_9A15);
                    AX = DsGlobals.Word600B;
                    flagOperand_9A18 = UInt16[DS, SI + 4];
                    if ((short)AX < (short)flagOperand_9A18) {
                        VerifySpeculativeRunOrFail(cs1, 0x9A1D, SpeculativeRun_9A1D);
                        AX += 0x0010;
                        BX = UInt16[DS, SI];
                        BH &= 0x0F;
                        Alu16.Sub(AX, BX);
                        if ((short)AX > (short)BX) {
                            VerifySpeculativeRunOrFail(cs1, 0x9A29, SpeculativeRun_9A29);
                            AX = 0xA738;
                            Stack.Push16(0xA738);
                            VerifySpeculativeEntryOrFail(cs1, 0x9A2D, Signature_9A2D_push);
                            Stack.Push16(SI);
                            VerifySpeculativeEntryOrFail(cs1, 0x9A2E, Signature_9A2E_call);
                            NearCall(cs1, 0x9A31, unknown_017E_A720_0BF00_AsmEntry);
                            throw FailAsUntested("Untested return from call at 017E:9A2E");
                        }
                    }
                }
            }
        }
        word1 = DS;
        ES = word1;
        BX = 8;
        word2 = UInt16[DS, SI];
        index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        if ((short)word2 < (short)DsGlobals.Word5E5B) {
            word2 = DsGlobals.Word5E5B;
        }
        EsGlobals.Word5E53 = word2;
        index2 = (ushort)(0x5E53 + (ushort)(DirectionFlag ? -2 : 2));
        word3 = UInt16[DS, index];
        index3 = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
        if ((short)word3 < (short)UInt16[DS, 8 + index2]) {
            word3 = UInt16[DS, 8 + index2];
        }
        UInt16[ES, index2] = word3;
        index4 = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
        word4 = UInt16[DS, index3];
        index5 = (ushort)(index3 + (ushort)(DirectionFlag ? -2 : 2));
        if ((short)word4 > (short)UInt16[DS, 8 + index4]) {
            word4 = UInt16[DS, 8 + index4];
        }
        flagOperand_9A53 = UInt16[DS, index4 - 4];
        Alu16.Sub(word4, flagOperand_9A53);
        DI = index4;
        AX = word4;
        SI = index5;
        if ((short)word4 <= (short)flagOperand_9A53) {
            return unknown_017E_99FA_0B1DA_Asm();
        }
        UInt16[ES, index4] = word4;
        index6 = (ushort)(index4 + (ushort)(DirectionFlag ? -2 : 2));
        word5 = UInt16[DS, index5];
        SI = (ushort)(index5 + (ushort)(DirectionFlag ? -2 : 2));
        if ((short)word5 > (short)UInt16[DS, 8 + index6]) {
            VerifySpeculativeEntryOrFail(cs1, 0x9A5E, Signature_9A5E_mov);
            word5 = UInt16[DS, 8 + index6];
        }
        flagOperand_9A60 = UInt16[DS, index6 - 4];
        Alu16.Sub(word5, flagOperand_9A60);
        DI = index6;
        AX = word5;
        if ((short)word5 <= (short)flagOperand_9A60) {
            return unknown_017E_99FA_0B1DA_Asm();
        }
        UInt16[ES, index6] = word5;
        DI = (ushort)(index6 + (ushort)(DirectionFlag ? -2 : 2));
        AX = word5;
        NearCall(cs1, 0x9A69, unknown_017E_97A7_0AF87Entry);
        SP = Alu16.Sub(SP, 0x0200);
        DI = SP;
        CX = DsGlobals.Word47C8;
        if (CX != 0) {
            word1 = DsGlobals.Word5E53;
            index7 = (ushort)(0x5E53 + (ushort)(DirectionFlag ? -2 : 2));
            DX = word1;
            AX = UInt16[DS, index7];
            SI = (ushort)(index7 + (ushort)(DirectionFlag ? -2 : 2));
            BX = AX;
            word1 = UInt16[DS, SI];
            index7 = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
            BP = word1;
            AX = UInt16[DS, index7];
            SI = 0x47CA;
            do {
                CheckExternalEvents(cs1, 0x9A86);
                if ((sbyte)UInt8[DS, SI + 0x0C] >= 0 && ((short)UInt16[DS, SI] < (short)BP && (short)UInt16[DS, SI + 2] < (short)AX)) {
                    if ((short)UInt16[DS, SI + 4] <= (short)DX || (short)UInt16[DS, SI + 6] <= (short)BX) {
                        goto L_9AA4;
                    }
                    UInt16[DS, DI] = SI;
                    DI += 2;
                }
            L_9AA4:
                SI = Alu16.Add(SI, 0x0011);
                CX--;
            } while (CX != 0);
            CX = DI;
            CX = Alu16.Sub(CX, SP);
            CX = Alu16.Shr(CX, 1);
            if (CX == 0) {
                goto L_9ACE;
            }
            while (true) {
                CheckExternalEvents(cs1, 0x9AB1);
                SI = SP;
                Stack.Push16(CX);
                if (DsGlobals.Word3E0E != 0x9B47) {
                    throw FailAsUntested($"Untested near call target 0x{DsGlobals.Word3E0E:X4} at 017E:9AB4");
                }
                NearCall(cs1, 0x9AB8, unknown_017E_9B47_0B327_AsmEntry);
                if (SignFlag) {
                    break;
                }
                SI = Alu16.Xor(SI, SI);
                index7 = UInt16[DS, BX - 2];
                UInt16[DS, BX - 2] = 0;
                AX = UInt16[DS, index7 + 8];
                DX = UInt16[DS, index7];
                BX = UInt16[DS, index7 + 2];
                SI = index7;
                NearCall(cs1, 0x9ACA, unknown_017E_966D_0AE4DEntry);
                CX = Stack.Pop16();
            }
            CX = Stack.Pop16();
        }
    L_9ACE:
        SI = DsGlobals.Word5FF6;
        SI = Alu16.Or(SI, SI);
        if (SI == 0) {
            NearCall(cs1, 0x9AED, unknown_017E_9846_0B026Entry);
            SP = Alu16.Add(SP, 0x0200);
            return NearRet();
        }
        VerifySpeculativeRunOrFail(cs1, 0x9AD6, SpeculativeRun_9AD6);
        DI = 0x5E53;
        NearCall(cs1, 0x9ADC, unknown_017E_9AF2_0B2D2_AsmEntry);
        throw FailAsUntested("Untested return from call at 017E:9AD9");
    }

    /// <summary>Inputs: SI, DI, DS, DF. Outputs: none. Changes: all.</summary>
    public virtual void unknown_017E_9AF2_0B2D2() {
        ushort word1 = 0;
        ushort index = 0;
        ushort flagOperand_9AF3 = 0;
        ushort flagOperand_9AFB = 0;
        ushort flagOperand_9B03 = 0;
        ushort flagOperand_9B0A = 0;
        ushort flagOperand_9B0F = 0;
        ushort flagOperand_9B15 = 0;
        ushort flagOperand_9B1D = 0;
        ushort flagOperand_9B25 = 0;
        CheckExternalEvents(cs1, 0x9AF2);
        VerifySpeculativeRunOrFail(cs1, 0x9AF2, SpeculativeRun_9AF2);
        word1 = UInt16[DS, SI];
        index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        flagOperand_9AF3 = UInt16[DS, DI + 4];
        Alu16.Sub(word1, flagOperand_9AF3);
        if ((short)word1 < (short)flagOperand_9AF3) {
            VerifySpeculativeRunOrFail(cs1, 0x9AF8, SpeculativeRun_9AF8);
            DX = word1;
            word1 = UInt16[DS, index];
            index += (ushort)(DirectionFlag ? -2 : 2);
            flagOperand_9AFB = UInt16[DS, DI + 6];
            Alu16.Sub(word1, flagOperand_9AFB);
            if ((short)word1 < (short)flagOperand_9AFB) {
                VerifySpeculativeRunOrFail(cs1, 0x9B00, SpeculativeRun_9B00);
                BX = word1;
                word1 = UInt16[DS, index];
                index += (ushort)(DirectionFlag ? -2 : 2);
                flagOperand_9B03 = UInt16[DS, DI];
                Alu16.Sub(word1, flagOperand_9B03);
                if ((short)word1 > (short)flagOperand_9B03) {
                    VerifySpeculativeRunOrFail(cs1, 0x9B07, SpeculativeRun_9B07);
                    BP = word1;
                    word1 = UInt16[DS, index];
                    index += (ushort)(DirectionFlag ? -2 : 2);
                    flagOperand_9B0A = UInt16[DS, DI + 2];
                    Alu16.Sub(word1, flagOperand_9B0A);
                    if ((short)word1 > (short)flagOperand_9B0A) {
                        VerifySpeculativeRunOrFail(cs1, 0x9B0F, SpeculativeRun_9B0F);
                        flagOperand_9B0F = UInt16[DS, DI];
                        if (DX >= flagOperand_9B0F) {
                            goto L_9B15;
                        }
                        VerifySpeculativeEntryOrFail(cs1, 0x9B13, Signature_9B13_mov);
                        DX = UInt16[DS, DI];
                    L_9B15:
                        VerifySpeculativeRunOrFail(cs1, 0x9B15, SpeculativeRun_9B15);
                        flagOperand_9B15 = UInt16[DS, DI + 4];
                        if (BP < flagOperand_9B15) {
                            goto L_9B1D;
                        }
                        VerifySpeculativeEntryOrFail(cs1, 0x9B1A, Signature_9B1A_mov);
                        BP = UInt16[DS, DI + 4];
                    L_9B1D:
                        VerifySpeculativeRunOrFail(cs1, 0x9B1D, SpeculativeRun_9B1D);
                        flagOperand_9B1D = UInt16[DS, DI + 2];
                        if (BX >= flagOperand_9B1D) {
                            goto L_9B25;
                        }
                        VerifySpeculativeEntryOrFail(cs1, 0x9B22, Signature_9B22_mov);
                        BX = UInt16[DS, DI + 2];
                    L_9B25:
                        VerifySpeculativeRunOrFail(cs1, 0x9B25, SpeculativeRun_9B25);
                        flagOperand_9B25 = UInt16[DS, DI + 6];
                        if (word1 < flagOperand_9B25) {
                            goto L_9B2D;
                        }
                        VerifySpeculativeEntryOrFail(cs1, 0x9B2A, Signature_9B2A_mov);
                        word1 = UInt16[DS, DI + 6];
                    L_9B2D:
                        VerifySpeculativeRunOrFail(cs1, 0x9B2D, SpeculativeRun_9B2D);
                        BP = Alu16.Sub(BP, DX);
                        if (CarryFlag || ZeroFlag) {
                            VerifySpeculativeEntryOrFail(cs1, 0x9B46, Signature_9B46_ret);
                            AX = word1;
                            SI = index;
                            NearReturn();
                            return;
                        }
                        VerifySpeculativeRunOrFail(cs1, 0x9B31, SpeculativeRun_9B31);
                        word1 = Alu16.Sub(word1, BX);
                        if (!CarryFlag && !ZeroFlag) {
                            VerifySpeculativeRunOrFail(cs1, 0x9B35, SpeculativeRun_9B35);
                            ES = DsGlobals.Word5FEC;
                            DS = DsGlobals.Word5FEE;
                            throw FailAsUntested("Untested indirect far call at 017E:9B3D");
                        }
                    }
                }
            }
        }
        VerifySpeculativeEntryOrFail(cs1, 0x9B46, Signature_9B46_ret);
        AX = word1;
        SI = index;
        NearReturn();
        return;
    }

    public virtual Action unknown_017E_9AF2_0B2D2_Asm() {
        unknown_017E_9AF2_0B2D2();
        return Returned;
    }

    /// <summary>Inputs: CX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, SF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, ushort result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13) unknown_017E_9B47_0B327() {
        do {
            CheckExternalEvents(cs1, 0x9B47);
            AX = UInt16[DS, SI];
            SI += (ushort)(DirectionFlag ? -2 : 2);
            AX = Alu16.Or(AX, AX);
            CX--;
        } while (CX != 0 && ZeroFlag);
        if (!ZeroFlag) {
            BX = SI;
            AX = 1;
        }
        AX = Alu16.Dec(AX);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, SignFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_9B47_0B327_Asm() {
        (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, SignFlag, DirectionFlag) = unknown_017E_9B47_0B327();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_9B7B_0B35B() {
        CheckExternalEvents(cs1, 0x9B7B);
        AX = DsGlobals.Word54BF;
        DsGlobals.Word53B4 = AX;
        DsGlobals.Word53B8 = 0x1770;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_9B7B_0B35B_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_9B7B_0B35B();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_9B88_0B368() {
        byte flagOperand_9BA7 = 0;
        CheckExternalEvents(cs1, 0x9B88);
        SI = DsGlobals.Word3A98;
        Alu16.Sub(SI, 0x0011);
        if (SI < 0x0011) {
            SI <<= 2;
            DX = UInt16[DS, SI + 0x3E3D];
            BX = UInt16[DS, SI + 0x3E3F];
            AX = BX;
            AX = Alu16.Or(AX, DX);
            if (AX != 0) {
                SI = 0x3E19;
                flagOperand_9BA7 = DsGlobals.Byte3977;
                Alu8.Sub(flagOperand_9BA7, 0);
                if (flagOperand_9BA7 == 0) {
                    VerifySpeculativeEntryOrFail(cs1, 0x9BAE, Signature_9BAE_push);
                    Stack.Push16(BX);
                    VerifySpeculativeRunOrFail(cs1, 0x9BAF, SpeculativeRun_9BAF);
                    BX = 1;
                    NearCall(cs1, 0x9BB5, unknown_017E_AFDD_0C7BD_AsmEntry);
                    throw FailAsUntested("Untested return from call at 017E:9BB2");
                }
                while (true) {
                    CheckExternalEvents(cs1, 0x9BBE);
                    AL = UInt8[DS, SI];
                    SI += (ushort)(DirectionFlag ? -1 : 1);
                    AL = Alu8.Or(AL, AL);
                    if (AL == 0) {
                        break;
                    }
                    if ((sbyte)AL >= 0) {
                        goto L_9BCD;
                    }
                    AX = 0x012C;
                    SI = NearCall(cs1, 0x9BCB, () => unknown_017E_AFC4_0C7A4());
                    continue;
                L_9BCD:
                    Stack.Push16(SI);
                    AH = Alu8.Xor(AH, AH);
                    BP = AX;
                    (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZeroFlag, DirectionFlag) = NearCall(cs1, 0x9BD5, () => unknown_017E_9BDC_0B3BC());
                    SI = Stack.Pop16();
                }
                NearCall(cs1, 0x9BDB, unknown_017E_9836_0B016Entry);
            }
        }
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, DX, BX, EBP, ESI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13) unknown_017E_9BDC_0B3BC() {
        ushort index = 0;
        ushort flagOperand_9BE8 = 0;
        ushort flagOperand_9BF0 = 0;
        byte flagOperand_9C0D = 0;
        CheckExternalEvents(cs1, 0x9BDC);
        Stack.Save(BX, DX);
        Stack.Push16(DsGlobals.Word54BF);
        index = (ushort)(BP << 2);
        flagOperand_9BE8 = UInt16[DS, index + 0x3E1D];
        DX = Alu16.Sub(DX, flagOperand_9BE8);
        if ((ushort)(DX + flagOperand_9BE8) < flagOperand_9BE8) {
            DX = 0;
        }
        flagOperand_9BF0 = UInt16[DS, index + 0x3E1F];
        BX = Alu16.Sub(BX, flagOperand_9BF0);
        if ((ushort)(BX + flagOperand_9BF0) < flagOperand_9BF0) {
            BX = Alu16.Xor(BX, BX);
        }
        Stack.Push16(DS);
        ES = DsGlobals.Word5FEE;
        DS = DsGlobals.Word5FEC;
        ushort targetSegment_9C01 = SsUInt16[0x449A];
        ushort targetOffset_9C01 = SsUInt16[0x4498];
        if (targetSegment_9C01 != cs2 || targetOffset_9C01 != 0x016F) {
            throw FailAsUntested($"Untested far call target {targetSegment_9C01:X4}:{targetOffset_9C01:X4} at 017E:9C01");
        }
        SI = index;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag) = FarCall(cs1, 0x9C06, cs2, () => unknown_1CFC_016F_1D12F());
        DS = Stack.Pop16();
        BX = Stack.Pop16();
        do {
            CheckExternalEvents(cs1, 0x9C08);
            AX = (ushort)(DsGlobals.Word54BF - BX);
            flagOperand_9C0D = DsGlobals.Byte5FFC;
            Alu8.Sub(AL, flagOperand_9C0D);
        } while (AL < flagOperand_9C0D);
        (DX, BX) = Stack.Restore2();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_9BDC_0B3BC_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZeroFlag, DirectionFlag) = unknown_017E_9BDC_0B3BC();
        return Returned;
    }

    /// <summary>Inputs: SI. Outputs: none. Changes: all.</summary>
    public virtual void unknown_017E_9C16_0B3F6() {
        ushort index;
        CheckExternalEvents(cs1, 0x9C16);
        VerifySpeculativeRunOrFail(cs1, 0x9C16, SpeculativeRun_9C16);
        SI--;
        Alu16.And(SI, 0x0800);
        if ((SI & 0x0800) == 0) {
            VerifySpeculativeRunOrFail(cs1, 0x9C43, SpeculativeRun_9C43);
            SI = Alu16.Shl(SI, 1);
            Stack.Push16(SS);
            VerifySpeculativeRunOrFail(cs1, 0x9C46, SpeculativeRun_9C46);
            DS = Stack.Pop16();
            SI = UInt16[DS, SI + 0x60DA];
            NearReturn();
            return;
        }
        VerifySpeculativeRunOrFail(cs1, 0x9C1D, SpeculativeRun_9C1D);
        SI &= 0x07FF;
        SI <<= 1;
        SI += SsUInt16[0x53EE];
        DS = SsUInt16[0x53F0];
        index = UInt16[DS, SI];
        Stack.Push16(index);
        VerifySpeculativeRunOrFail(cs1, 0x9C30, SpeculativeRun_9C30);
        SI = SsUInt16[0x53EE];
        SI = UInt16[DS, SI];
        SI = Alu16.Sub(SI, 2);
        index = UInt16[DS, SI];
        SsUInt16[0x53F6] = index;
        VerifySpeculativeRunOrFail(cs1, 0x9C41, SpeculativeRun_9C41);
        SI = Stack.Pop16();
        NearReturn();
        return;
    }

    public virtual Action unknown_017E_9C16_0B3F6_Asm() {
        unknown_017E_9C16_0B3F6();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_9C83_0B463() {
        CheckExternalEvents(cs1, 0x9C83);
        DsGlobals.Word3BF0 = 0x9D39;
        DsGlobals.Word53DE = 0x55AD;
        NearReturn();
        return (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_9C83_0B463_Asm() {
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_9C83_0B463();
        return Returned;
    }

    /// <summary>Inputs: DS. Outputs: none. Changes: all.</summary>
    public virtual void unknown_017E_A023_0B803() {
        ushort index;
        CheckExternalEvents(cs1, 0xA023);
        VerifySpeculativeRunOrFail(cs1, 0xA023, SpeculativeRun_A023);
        index = DsGlobals.Word38E5;
        BP = SsUInt16[index];
        NearReturn();
        return;
    }

    public virtual Action unknown_017E_A023_0B803_Asm() {
        unknown_017E_A023_0B803();
        return Returned;
    }

    /// <summary>Inputs: AH, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: none. Changes: all.</summary>
    public virtual void unknown_017E_A117_0B8F7() {
        byte flagOperand_A11D = 0;
        CheckExternalEvents(cs1, 0xA117);
        VerifySpeculativeEntryOrFail(cs1, 0xA117, Signature_A117_push);
        Stack.Push16(BX);
        VerifySpeculativeEntryOrFail(cs1, 0xA118, Signature_A118_push);
        Stack.Push16(CX);
        VerifySpeculativeEntryOrFail(cs1, 0xA119, Signature_A119_push);
        Stack.Push16(DX);
        VerifySpeculativeEntryOrFail(cs1, 0xA11A, Signature_A11A_push);
        Stack.Push16(SI);
        VerifySpeculativeEntryOrFail(cs1, 0xA11B, Signature_A11B_push);
        Stack.Push16(DI);
        VerifySpeculativeEntryOrFail(cs1, 0xA11C, Signature_A11C_push);
        Stack.Push16(BP);
        VerifySpeculativeRunOrFail(cs1, 0xA11D, SpeculativeRun_A11D);
        flagOperand_A11D = DsGlobals.Byte53BA;
        Alu8.Sub(flagOperand_A11D, 0);
        if (flagOperand_A11D == 0) {
            VerifySpeculativeEntryOrFail(cs1, 0xA12B, Signature_A12B_call);
            NearCall(cs1, 0xA12E, unknown_017E_A023_0B803_AsmEntry);
            throw FailAsUntested("Untested return from call at 017E:A12B");
        }
        VerifySpeculativeRunOrFail(cs1, 0xA124, SpeculativeRun_A124);
        CL = DsGlobals.Byte53BB;
        VerifySpeculativeRunOrFail(cs1, 0xA1DA, SpeculativeRun_A1DA);
        AL = CL;
        byte temp_A1DC = CL;
        CL = DsGlobals.Byte60B0;
        DsGlobals.Byte60B0 = temp_A1DC;
        VerifySpeculativeRunOrFail(cs1, 0xA1E0, SpeculativeRun_A1E0);
        Alu8.Sub(AL, CL);
        if (AL == CL) {
            VerifySpeculativeRunOrFail(cs1, 0xA20D, SpeculativeRun_A20D);
            (BP, DI, SI, DX, CX, BX) = Stack.Restore6();
            NearReturn();
            return;
        }
        VerifySpeculativeEntryOrFail(cs1, 0xA1E4, Signature_A1E4_call);
        NearCall(cs1, 0xA1E7, unknown_017E_A720_0BF00_AsmEntry);
        throw FailAsUntested("Untested return from call at 017E:A1E4");
    }

    public virtual Action unknown_017E_A117_0B8F7_Asm() {
        unknown_017E_A117_0B8F7();
        return Returned;
    }

    /// <summary>Inputs: AH, ECX, DX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Does not return.</summary>
    public virtual Action unknown_017E_A214_0B9F4() {
        CheckExternalEvents(cs1, 0xA214);
        VerifySpeculativeEntryOrFail(cs1, 0xA214, Signature_A214_push);
        Stack.Push16(BX);
        VerifySpeculativeEntryOrFail(cs1, 0xA215, Signature_A215_push);
        Stack.Push16(DX);
        VerifySpeculativeRunOrFail(cs1, 0xA216, SpeculativeRun_A216);
        BX = 0;
        DX = Alu16.Xor(DX, DX);
        NearCall(cs1, 0xA21D, unknown_017E_A117_0B8F7_AsmEntry);
        throw FailAsUntested("Untested return from call at 017E:A21A");
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_A53F_0BD1F() {
        ushort word1;
        ushort index = 0;
        CheckExternalEvents(cs1, 0xA53F);
        NearCall(cs1, 0xA542, unknown_017E_8382_09B62Entry);
        AX = DsGlobals.Word54BF;
        CX = AX;
        BX = AX;
        SI = 0x6031;
        ushort temp_A54C = CX;
        CX = DsGlobals.Word6031;
        DsGlobals.Word6031 = temp_A54C;
        BX = Alu16.Sub(BX, CX);
        if (BX != 0) {
            CX = DsGlobals.Word6033;
            if (CX != 0) {
                SI = 0x6035;
                SetStatusFlags(carry: false, parity: true, auxiliary: false, zero: false, sign: false, overflow: false);
                while (true) {
                    CheckExternalEvents(cs1, 0xA55A);
                    word1 = UInt16[DS, SI];
                    index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
                    BP = word1;
                    AX = (ushort)(BX + UInt16[DS, index]);
                    if (AX >= BP) {
                        goto L_A573;
                    }
                    UInt16[DS, index] = AX;
                    SI = index;
                    SI = Alu16.Add(SI, 4);
                    CX--;
                    if (CX != 0) {
                        continue;
                    }
                    else {
                        goto L_A56C;
                    }
                L_A573:
                    (AX, DX) = Div16(divisor: BP, dividend: (uint)AX);
                    UInt16[DS, index] = DX;
                    SI = index;
                    SI = Alu16.Sub(SI, 2);
                    Stack.Push16(BX);
                    Stack.Push16(CX);
                    Stack.Push16(SI);
                    DsGlobals.Word602F = SP;
                    switch (UInt16[DS, SI + 4]) {
                        case 0x0896:
                            NearCall(cs1, 0xA586, unknown_017E_0896_02076Entry);
                            break;
                        case 0x09F1:
                            NearCall(cs1, 0xA586, unknown_017E_09F1_021D1Entry);
                            break;
                        case 0x0C4F:
                            NearCall(cs1, 0xA586, unknown_017E_0C4F_0242FEntry);
                            break;
                        case 0x0D5A:
                            NearCall(cs1, 0xA586, unknown_017E_0D5A_0253AEntry);
                            break;
                        case 0x7D37:
                            NearCall(cs1, 0xA586, unknown_017E_7D37_09517Entry);
                            break;
                        case 0x9418:
                            NearCall(cs1, 0xA586, unknown_017E_9418_0ABF8Entry);
                            break;
                        default:
                            throw FailAsUntested($"Untested near call target 0x{UInt16[DS, SI + 4]:X4} at 017E:A583");
                    }
                    SI = Stack.Pop16();
                    CX = Stack.Pop16();
                    BX = Stack.Pop16();
                    SI = Alu16.Add(SI, 6);
                    CX--;
                    if (CX == 0) {
                        break;
                    }
                }
            L_A56C:
                DsGlobals.Word602F = 0;
            }
        }
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_A590_0BD70() {
        ushort word1 = 0;
        ushort word2;
        ushort index;
        CheckExternalEvents(cs1, 0xA590);
        Stack.Push16(DS);
        ES = Stack.Pop16();
        DI = 0x6033;
        word1 = (ushort)(DsGlobals.Word6033 + 1);
        Alu16.Sub(word1, 0x0014);
        if (word1 <= 0x0014) {
            EsGlobals.Word6033 = word1;
            DI = (ushort)(0x6033 + (ushort)(DirectionFlag ? -2 : 2));
            AX = word1;
            AX--;
            AX += AX;
            BX = AX;
            word2 = (ushort)(BX * 3);
            DI += word2;
            AX = BP;
            UInt16[ES, DI] = AX;
            index = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
            UInt16[ES, index] = 0;
            DI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
            word1 = SI;
            UInt16[ES, DI] = word1;
            DI += (ushort)(DirectionFlag ? -2 : 2);
            BP = DsGlobals.Word602F;
            BP = Alu16.Or(BP, BP);
            if (BP != 0) {
                VerifySpeculativeEntryOrFail(cs1, 0xA5BA, Signature_A5BA_inc);
                SsUInt16[BP + 2] = Alu16.Inc(SsUInt16[BP + 2]);
            }
        }
        AX = word1;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_A590_0BD70_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_A590_0BD70();
        return Returned;
    }

    /// <summary>Inputs: AH, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: AH, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (byte result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_A5BE_0BD9E() {
        CheckExternalEvents(cs1, 0xA5BE);
        DsGlobals.Word6033 = 0;
        DsGlobals.Byte51E1 = 0;
        NearReturn();
        return (AH, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_A5BE_0BD9E_Asm() {
        (AH, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_A5BE_0BD9E();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_A5CA_0BDAA() {
        ushort count = 0;
        ushort flagOperand_A5ED = 0;
        CheckExternalEvents(cs1, 0xA5CA);
        DI = 0x6033;
        CX = DsGlobals.Word6033;
        if (CX != 0) {
            DI = 0x6039;
            SetStatusFlags(carry: false, parity: true, auxiliary: false, zero: false, sign: false, overflow: false);
            do {
                CheckExternalEvents(cs1, 0xA5D4);
                if (UInt16[DS, DI] == SI) {
                    goto L_A5DE;
                }
                DI = Alu16.Add(DI, 6);
                CX--;
            } while (CX != 0);
            NearReturn();
            return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
        L_A5DE:
            DI -= 4;
            DsGlobals.Word6033 -= 1;
            CarryFlag = false;
            BP = DsGlobals.Word602F;
            if (BP != 0) {
                VerifySpeculativeRunOrFail(cs1, 0xA5ED, SpeculativeRun_A5ED);
                flagOperand_A5ED = SsUInt16[BP];
                Alu16.Sub(DI, flagOperand_A5ED);
                if (DI > flagOperand_A5ED) {
                    VerifySpeculativeEntryOrFail(cs1, 0xA5F8, Signature_A5F8_dec);
                    SsUInt16[BP + 2] -= 1;
                }
                else {
                    VerifySpeculativeEntryOrFail(cs1, 0xA5F2, Signature_A5F2_sub);
                    SsUInt16[BP] = Alu16.Sub(SsUInt16[BP], 6);
                    VerifySpeculativeEntryOrFail(cs1, 0xA5F6, Signature_A5F6_jmp);
                }
            }
            CX = Alu16.Dec(CX);
            if (CX != 0) {
                AX = CX;
                count = (ushort)(AX * 3);
                SI = DI;
                SI = Alu16.Add(SI, 6);
                Stack.Push16(DS);
                ES = Stack.Pop16();
                while (count != 0) {
                    UInt16[ES, DI] = UInt16[DS, SI];
                    SI += (ushort)(DirectionFlag ? -2 : 2);
                    DI += (ushort)(DirectionFlag ? -2 : 2);
                    count--;
                }
                CX = count;
                NearReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
            }
        }
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_A5CA_0BDAA_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_A5CA_0BDAA();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13) unknown_017E_A64E_0BE2E() {
        byte byte1;
        byte flagOperand_A64E = 0;
        CheckExternalEvents(cs1, 0xA64E);
        flagOperand_A64E = DsGlobals.Byte3EBF;
        Alu8.And(flagOperand_A64E, 0x10);
        if ((flagOperand_A64E & 0x10) == 0) {
            AX = DsGlobals.Word5FFF;
            DX = DsGlobals.Word6001;
            CX = DsGlobals.Word3C10;
            AX = Alu16.Shl(AX, (int)CL);
            byte1 = CH;
            DX = Alu16.Shl(DX, (int)byte1);
            CX = AX;
            AX = 4;
            InterruptCall(cs1, 0xA66D, 0x33);
        }
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_A64E_0BE2E_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag) = unknown_017E_A64E_0BE2E();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_A66E_0BE4E() {
        CheckExternalEvents(cs1, 0xA66E);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0xA671, () => unknown_017E_A720_0BF00());
        DsGlobals.Word5FFF = DX;
        DsGlobals.Word6001 = BX;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag) = NearCall(cs1, 0xA67C, () => unknown_017E_A64E_0BE2E());
        return unknown_017E_A738_0BF18_Asm();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_A67F_0BE5F() {
        byte flagOperand_A68D = 0;
        CheckExternalEvents(cs1, 0xA67F);
        DI = 0x6003;
        DsGlobals.Word6003 = CX;
        DsGlobals.Word6005 = DX;
        DsGlobals.Word6007 = AX;
        DsGlobals.Word6009 = BX;
        flagOperand_A68D = DsGlobals.Byte3EBF;
        Alu8.And(flagOperand_A68D, 0x10);
        if ((flagOperand_A68D & 0x10) == 0) {
            Stack.Push16(AX);
            Stack.Push16(BX);
            AL = DsGlobals.Byte3C10;
            (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = NearCall(cs1, 0xA69C, () => unknown_017E_A6AF_0BE8F());
            AX = 7;
            InterruptCall(cs1, 0xA6A1, 0x33);
            DX = Stack.Pop16();
            CX = Stack.Pop16();
            AL = DsGlobals.Byte3C11;
            (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = NearCall(cs1, 0xA6A9, () => unknown_017E_A6AF_0BE8F());
            AX = 8;
            InterruptCall(cs1, 0xA6AE, 0x33);
        }
        NearReturn();
        return (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_A67F_0BE5F_Asm() {
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_A67F_0BE5F();
        return Returned;
    }

    /// <summary>Inputs: AX, CX, DX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, flags, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, flags, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12, bool result13, bool result14, bool result15, bool result16, bool result17) unknown_017E_A6AF_0BE8F() {
        CheckExternalEvents(cs1, 0xA6AF);
        (CX, AX) = (AX, CX);
        AX = Alu16.Shl(AX, (int)CL);
        DX = Alu16.Shl(DX, (int)CL);
        CX = AX;
        NearReturn();
        return (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_A6AF_0BE8F_Asm() {
        (ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = unknown_017E_A6AF_0BE8F();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_A6E2_0BEC2() {
        ushort index;
        byte flagOperand_A6E2 = 0;
        ushort flagOperand_A6FE = 0;
        ushort flagOperand_A703 = 0;
        ushort flagOperand_A70B = 0;
        ushort flagOperand_A712 = 0;
        CheckExternalEvents(cs1, 0xA6E2);
        flagOperand_A6E2 = DsGlobals.Byte600F;
        Alu8.Sub(flagOperand_A6E2, 0);
        if ((sbyte)flagOperand_A6E2 < 0) {
            return unknown_017E_A719_0BEF9();
        }
        VerifySpeculativeEntryOrFail(cs1, 0xA6E9, Signature_A6E9_push);
        Stack.Push16(BX);
        VerifySpeculativeEntryOrFail(cs1, 0xA6EA, Signature_A6EA_push);
        Stack.Push16(DX);
        VerifySpeculativeRunOrFail(cs1, 0xA6EB, SpeculativeRun_A6EB);
        index = DsGlobals.Word3C12;
        DX = DsGlobals.Word600B;
        DX -= UInt16[DS, index];
        BX = UInt16[DS, index + 2];
        BX = (ushort)-BX;
        BX += DsGlobals.Word600D;
        flagOperand_A6FE = UInt16[DS, SI + 4];
        Alu16.Sub(DX, flagOperand_A6FE);
        if ((short)DX < (short)flagOperand_A6FE) {
            VerifySpeculativeRunOrFail(cs1, 0xA703, SpeculativeRun_A703);
            flagOperand_A703 = UInt16[DS, SI + 6];
            Alu16.Sub(BX, flagOperand_A703);
            if ((short)BX < (short)flagOperand_A703) {
                VerifySpeculativeRunOrFail(cs1, 0xA708, SpeculativeRun_A708);
                DX += 0x0010;
                flagOperand_A70B = UInt16[DS, SI];
                Alu16.Sub(DX, flagOperand_A70B);
                if ((short)DX > (short)flagOperand_A70B) {
                    VerifySpeculativeRunOrFail(cs1, 0xA70F, SpeculativeRun_A70F);
                    BX += 0x0010;
                    flagOperand_A712 = UInt16[DS, SI + 2];
                    Alu16.Sub(BX, flagOperand_A712);
                    if ((short)BX > (short)flagOperand_A712) {
                        VerifySpeculativeRunOrFail(cs1, 0xA71A, SpeculativeRun_A71A);
                        DX = Stack.Pop16();
                        BX = Stack.Pop16();
                        DsGlobals.Byte6010 = Alu8.Dec(DsGlobals.Byte6010);
                        return unknown_017E_A720_0BF00();
                    }
                }
            }
        }
        VerifySpeculativeRunOrFail(cs1, 0xA717, SpeculativeRun_A717);
        (DX, BX) = Stack.Restore2();
        return unknown_017E_A719_0BEF9();
    }

    public virtual Action unknown_017E_A6E2_0BEC2_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_A6E2_0BEC2();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_A720_0BF00() {
        CheckExternalEvents(cs1, 0xA720);
        Stack.Push16(AX);
        AL = DsGlobals.Byte600F;
        DsGlobals.Byte600F = Alu8.Dec(DsGlobals.Byte600F);
        if (!SignFlag) {
            VerifySpeculativeEntryOrFail(cs1, 0xA72A, Signature_A72A_inc);
            DsGlobals.Byte600F += 1;
        }
        AL = Alu8.Or(AL, AL);
        if ((sbyte)AL < 0) {
            AX = Stack.Pop16();
            NearReturn();
            return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
        }
        VerifySpeculativeEntryOrFail(cs1, 0xA732, Signature_A732_call);
        throw FailAsUntested("Untested indirect far call at 017E:A732");
    }

    public virtual Action unknown_017E_A720_0BF00_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_A720_0BF00();
        return Returned;
    }

    /// <summary>Inputs: AL, BX, DS, flags, DF. Outputs: none. Changes: all.</summary>
    public virtual void unknown_017E_A806_0BFE6() {
        CheckExternalEvents(cs1, 0xA806);
        VerifySpeculativeRunOrFail(cs1, 0xA806, SpeculativeRun_A806);
        DX = 0x0201;
        Stack.Push16(FlagRegister16);
        VerifySpeculativeRunOrFail(cs1, 0xA80A, SpeculativeRun_A80A);
        InterruptFlag = false;
        JoystickPorts.WritePositionAndStatus(AL);
        VerifySpeculativeRunOrFail(cs1, 0xA80C, SpeculativeRun_A80C);
        BX = Alu16.Xor(BX, BX);
        CX = 0;
        DI = 0x0800;
        do {
            CheckExternalEvents(cs1, 0xA813);
            VerifySpeculativeEntryOrFail(cs1, 0xA813, Signature_A813_in);
            AL = In8(DX);
            VerifySpeculativeRunOrFail(cs1, 0xA814, SpeculativeRun_A814);
            AH = AL;
            AH >>= 1;
            AX &= 0x0101;
            if (AX == 0) {
                goto L_A82F;
            }
            VerifySpeculativeRunOrFail(cs1, 0xA81D, SpeculativeRun_A81D);
            CL += AL;
            CH = (byte)(CH + (CL < AL ? 1 : 0));
            BL = Alu8.Add(BL, AH);
            BH = Alu8.Adc(BH, 0);
            DI = Alu16.Dec(DI);
        } while (DI != 0);
        VerifySpeculativeEntryOrFail(cs1, 0xA82A, Signature_A82A_and);
        DsGlobals.Byte3EBF &= 0xF7;
    L_A82F:
        VerifySpeculativeEntryOrFail(cs1, 0xA82F, Signature_A82F_in);
        AL = In8(DX);
        VerifySpeculativeEntryOrFail(cs1, 0xA830, Signature_A830_popf);
        FlagRegister16 = Stack.Pop16();
        CheckExternalEvents(cs1, 0xA831);
        VerifySpeculativeRunOrFail(cs1, 0xA831, SpeculativeRun_A831);
        DX = CX;
        AL = (byte)~AL;
        NearReturn();
        return;
    }

    public virtual Action unknown_017E_A806_0BFE6_Asm() {
        unknown_017E_A806_0BFE6();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_A88D_0C06D() {
        byte flagOperand_A892 = 0;
        byte flagOperand_A899 = 0;
        byte flagOperand_A8B0 = 0;
        CheckExternalEvents(cs1, 0xA88D);
        NearCall(cs1, 0xA890, unknown_017E_A989_0C169Entry);
        if (!ZeroFlag) {
            flagOperand_A892 = DsGlobals.Byte552B;
            Alu8.Sub(flagOperand_A892, 0);
            if (flagOperand_A892 == 0) {
                flagOperand_A899 = DsGlobals.Byte3EBF;
                Alu8.And(flagOperand_A899, 0x10);
                if ((flagOperand_A899 & 0x10) == 0) {
                    AX = 3;
                    InterruptCall(cs1, 0xA8A5, 0x33);
                    (BX, SI) = (SI, BX);
                    BX = (ushort)((BX ^ SI) & SI);
                    BL = Alu8.And(BL, 7);
                    if (BL != 0) {
                        goto L_A8D4;
                    }
                }
                flagOperand_A8B0 = DsGlobals.Byte3EBF;
                Alu8.And(flagOperand_A8B0, 8);
                if ((flagOperand_A8B0 & 8) == 0) {
                    Stack.Push16(SI);
                    Stack.Push16(DI);
                    (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs1, 0xA8CA, () => unknown_017E_AFF2_0C7D2());
                    DsGlobals.Word0000 = AX;
                    NearCall(cs1, 0xA8D0, unknown_017E_A53F_0BD1FEntry);
                    DI = Stack.Pop16();
                    SI = Stack.Pop16();
                    CarryFlag = false;
                    return NearRet();
                }
                VerifySpeculativeEntryOrFail(cs1, 0xA8B7, Signature_A8B7_push);
                Stack.Push16(DI);
                VerifySpeculativeEntryOrFail(cs1, 0xA8B8, Signature_A8B8_call);
                NearCall(cs1, 0xA8BB, unknown_017E_A806_0BFE6_AsmEntry);
                throw FailAsUntested("Untested return from call at 017E:A8B8");
            }
        }
    L_A8D4:
        VerifySpeculativeRunOrFail(cs1, 0xA8D4, SpeculativeRun_A8D4);
        CarryFlag = true;
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, BP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_A8D6_0C0B6() {
        byte flagOperand_A8DF = 0;
        CheckExternalEvents(cs1, 0xA8D6);
        NearCall(cs1, 0xA8D9, unknown_017E_AE77_0C657Entry);
        Stack.Push16(AX);
        DsGlobals.Byte552B = 0;
        flagOperand_A8DF = DsGlobals.Byte3977;
        Alu8.Sub(flagOperand_A8DF, 0);
        if (flagOperand_A8DF == 0) {
            VerifySpeculativeEntryOrFail(cs1, 0xA8E6, Signature_A8E6_call);
            NearCall(cs1, 0xA8E9, unknown_017E_A214_0B9F4Entry);
            throw FailAsUntested("Untested return from call at 017E:A8E6");
        }
        SI = 0xFFFF;
        DI = 0xFFFF;
        CX = Stack.Pop16();
        while (true) {
            CheckExternalEvents(cs1, 0xA8F2);
            Stack.Push16(DsGlobals.Word54BF);
            Stack.Push16(CX);
            NearCall(cs1, 0xA8FA, unknown_017E_A88D_0C06DEntry);
            CX = Stack.Pop16();
            AX = Stack.Pop16();
            if (CarryFlag) {
                return unknown_017E_A90D_0C0ED();
            }
            BX = AX;
            do {
                CheckExternalEvents(cs1, 0xA900);
                AX = BX;
                AX = Alu16.Sub(AX, SsUInt16[0x54BF]);
            } while (AX == 0);
            CX = Alu16.Add(CX, AX);
            if (CX >= AX) {
                return unknown_017E_A90D_0C0ED();
            }
        }
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_A924_0C104() {
        byte flagOperand_A924 = 0;
        CheckExternalEvents(cs1, 0xA924);
        flagOperand_A924 = DsGlobals.Byte5FE3;
        Alu8.Sub(flagOperand_A924, 0);
        if ((sbyte)flagOperand_A924 >= 0) {
            return unknown_017E_A8D6_0C0B6();
        }
        else {
            return unknown_017E_A92B_0C10B_Asm();
        }
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_A92D_0C10D() {
        byte flagOperand_A92D = 0;
        byte flagOperand_A970 = 0;
        ushort flagOperand_A97A = 0;
        CheckExternalEvents(cs1, 0xA92D);
        flagOperand_A92D = DsGlobals.Byte5FE3;
        Alu8.Sub(flagOperand_A92D, 0);
        if ((sbyte)flagOperand_A92D >= 0) {
            return unknown_017E_A92B_0C10B_Asm();
        }
        NearCall(cs1, 0xA937, unknown_017E_AE77_0C657Entry);
        DsGlobals.Byte552B = 0;
        SI = 0xFFFF;
        DI = 0xFFFF;
        while (true) {
            CheckExternalEvents(cs1, 0xA941);
            Stack.Push16(DsGlobals.Word54BF);
            AX = (ushort)(0x0060 - DsGlobals.Word5FE6);
            AH = 0;
            (AL, AH) = Div8(divisor: 6, dividend: AX);
            AL &= 0x0F;
            DX = (ushort)(DsGlobals.Word5FE4 << 4);
            DL |= AL;
            Alu16.Sub(BX, DX);
            AX = Stack.Pop16();
            if (BX <= DX) {
                return unknown_017E_A90D_0C0ED();
            }
            Stack.Push16(AX);
            Stack.Push16(BX);
            NearCall(cs1, 0xA96C, unknown_017E_A88D_0C06DEntry);
            BX = Stack.Pop16();
            AX = Stack.Pop16();
            if (CarryFlag) {
                break;
            }
            do {
                CheckExternalEvents(cs1, 0xA97A);
                flagOperand_A97A = SsUInt16[0x54BF];
                Alu16.Sub(AX, flagOperand_A97A);
            } while (AX == flagOperand_A97A);
        }
        VerifySpeculativeRunOrFail(cs1, 0xA970, SpeculativeRun_A970);
        flagOperand_A970 = DsGlobals.Byte552C;
        Alu8.Sub(flagOperand_A970, 1);
        if (flagOperand_A970 != 0) {
            return unknown_017E_A90D_0C0ED();
        }
        VerifySpeculativeEntryOrFail(cs1, 0xA977, Signature_A977_call);
        NearCall(cs1, 0xA97A, unknown_017E_A983_0C163_AsmEntry);
        throw FailAsUntested("Untested return from call at 017E:A977");
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_A983_0C163() {
        CheckExternalEvents(cs1, 0xA983);
        DsGlobals.Byte552B = 0;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_A983_0C163_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_A983_0C163();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_A989_0C169() {
        byte flagOperand_A98E = 0;
        CheckExternalEvents(cs1, 0xA989);
        DsGlobals.Byte552C = 0;
        flagOperand_A98E = DsGlobals.Byte552B;
        Alu8.Sub(flagOperand_A98E, 1);
        if (flagOperand_A98E != 1) {
            return NearRet();
        }
        VerifySpeculativeEntryOrFail(cs1, 0xA995, Signature_A995_mov);
        DsGlobals.Byte552C = 1;
        VerifySpeculativeEntryOrFail(cs1, 0xA99A, Signature_A99A_jmp);
        return unknown_017E_A983_0C163_Asm();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_ACFD_0C4DD() {
        CheckExternalEvents(cs1, 0xACFD);
        AL = DsGlobals.Byte3EBF;
        AL <<= 1;
        AL = Alu8.Shl(AL, 1);
        if (!CarryFlag) {
            if ((sbyte)AL >= 0) {
                NearReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
            }
            VerifySpeculativeRunOrFail(cs1, 0xAD39, SpeculativeRun_AD39);
            DX = 0x43F2;
            CX = 0;
            AH = 0x3C;
            throw FailAsUntested("Untested interrupt at 017E:AD40");
        }
        VerifySpeculativeRunOrFail(cs1, 0xAD06, SpeculativeRun_AD06);
        DX = 0x43F2;
        CX = 0;
        AH = 0x3D;
        throw FailAsUntested("Untested interrupt at 017E:AD0D");
    }

    public virtual Action unknown_017E_ACFD_0C4DD_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_ACFD_0C4DD();
        return Returned;
    }

    /// <summary>Inputs: AL, DX, BX, DS. Does not return.</summary>
    public virtual Action unknown_017E_AD4D_0C52D() {
        CheckExternalEvents(cs1, 0xAD4D);
        VerifySpeculativeRunOrFail(cs1, 0xAD4D, SpeculativeRun_AD4D);
        CX = DsGlobals.Word54BF;
        Stack.Push16(DS);
        VerifySpeculativeEntryOrFail(cs1, 0xAD52, Signature_AD52_push);
        Stack.Push16(CS);
        VerifySpeculativeRunOrFail(cs1, 0xAD53, SpeculativeRun_AD53);
        DS = Stack.Pop16();
        SI = CX;
        ushort temp_AD56 = SI;
        SI = CsGlobals.WordACF3;
        CsGlobals.WordACF3 = temp_AD56;
        VerifySpeculativeRunOrFail(cs1, 0xAD5B, SpeculativeRun_AD5B);
        CX -= SI;
        if (CX >= 0x7E00) {
            VerifySpeculativeEntryOrFail(cs1, 0xAD63, Signature_AD63_mov);
            CX = 0x7E00;
        }
        VerifySpeculativeRunOrFail(cs1, 0xAD66, SpeculativeRun_AD66);
        SI = 0xACF5;
        DsGlobals.WordACF5 = CX;
        VerifySpeculativeEntryOrFail(cs1, 0xAD6B, Signature_AD6B_mov);
        DsGlobals.ByteACF7 = AL;
        VerifySpeculativeEntryOrFail(cs1, 0xAD6E, Signature_AD6E_mov);
        DsGlobals.WordACF8 = DX;
        VerifySpeculativeEntryOrFail(cs1, 0xAD71, Signature_AD71_mov);
        DsGlobals.WordACFA = BX;
        VerifySpeculativeRunOrFail(cs1, 0xAD74, SpeculativeRun_AD74);
        DX = 0xACF5;
        CX = 7;
        BX = CsGlobals.WordACF1;
        AH = 0x40;
        throw FailAsUntested("Untested interrupt at 017E:AD80");
    }

    /// <summary>Inputs: DS. Outputs: none. Changes: all.</summary>
    public virtual void unknown_017E_ADDC_0C5BC() {
        byte flagOperand_ADDC = 0;
        CheckExternalEvents(cs1, 0xADDC);
        VerifySpeculativeRunOrFail(cs1, 0xADDC, SpeculativeRun_ADDC);
        flagOperand_ADDC = DsGlobals.Byte3EBF;
        Alu8.And(flagOperand_ADDC, 0x20);
        if ((flagOperand_ADDC & 0x20) == 0) {
            VerifySpeculativeEntryOrFail(cs1, 0xADF3, Signature_ADF3_ret);
            NearReturn();
            return;
        }
        VerifySpeculativeRunOrFail(cs1, 0xADE3, SpeculativeRun_ADE3);
        AX = 0xFFFF;
        DX = 0xFFFF;
        BX = 0xFFFF;
        NearCall(cs1, 0xADED, unknown_017E_AD4D_0C52DEntry);
        throw FailAsUntested("Untested return from call at 017E:ADEA");
    }

    public virtual Action unknown_017E_ADDC_0C5BC_Asm() {
        unknown_017E_ADDC_0C5BC();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, BP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_AE77_0C657() {
        unknown_017E_AE77_0C657Frame frame = new(Memory, State.SegmentRegisters, SP);
        CheckExternalEvents(cs1, 0xAE77);
        Stack.Save(BX, CX, DX, SI, DI, BP);
        ushort temp_AE7F = AX;
        AX = frame.ReturnIp;
        frame.ReturnIp = temp_AE7F;
        Stack.Push16(AX);
        AX = frame.ReturnIp;
        BP = frame.Local12;
        return NearRet();
    }

    public readonly struct unknown_017E_AE77_0C657Frame(IMemory memory, SegmentRegisters segmentRegisters, ushort entrySp) {
        private readonly GeneratedStackFrame _slots = new(memory, segmentRegisters, entrySp);

        /// <summary>Word at SS:[entry SP - 0x000C].</summary>
        public ushort Local12 { get => _slots.GetWord(-0x000C); set => _slots.SetWord(-0x000C, value); }

        /// <summary>Word at SS:[entry SP + 0x0000].</summary>
        public ushort ReturnIp { get => _slots.GetWord(0x0000); set => _slots.SetWord(0x0000, value); }
    }

}
