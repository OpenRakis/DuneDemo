using Spice86.Core.CLI;
using Spice86.Core.Emulator.CPU.Exceptions;
using Spice86.Core.Emulator.Function;
using Spice86.Core.Emulator.ReverseEngineer;
using Spice86.Core.Emulator.VM;
using Microsoft.Extensions.Logging;
using Spice86.Shared.Emulator.Memory;
using System;
using System.Collections.Generic;

namespace Spice86.Generated;

public partial class CfgGeneratedOverrides {
    /// <summary>Inputs: CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, DF. Outputs: ECX, EDX, EBX, BP, ESI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_209E_0100_20AE0() {
        CheckExternalEvents(cs6, 0x0100);
        AX = 0x2001;
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs6, 0x02AE, () => unknown_209E_08DC_212BC());
        AX = 0x00BD;
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs6, 0x02B4, () => unknown_209E_08DC_212BC());
        AX = 0x4008;
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs6, 0x02BA, () => unknown_209E_08DC_212BC());
        return unknown_209E_02BA_20C9A();
    }

    /// <summary>Inputs: DS. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_209E_0103_20AE3() {
        CheckExternalEvents(cs6, 0x0103);
        return unknown_209E_02BA_20C9A();
    }

    /// <summary>Inputs: AL, EDX, EBX, EBP, SI, ES, DS, FS, GS, DF. Outputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_209E_0106_20AE6() {
        CheckExternalEvents(cs6, 0x0106);
        Stack.Push16(DS);
        Stack.Push16(CS);
        DS = Stack.Pop16();
        DsGlobals.Byte0198 = AL;
        SI += 2;
        DsGlobals.Word0112 = SI;
        DsGlobals.Word0114 = ES;
        SI -= 2;
        SI = Alu16.Add(SI, UInt16[ES, SI]);
        DsGlobals.Word0116 = SI;
        DsGlobals.Word0118 = ES;
        (AX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag) = NearCall(cs6, 0x02EA, () => unknown_209E_02FC_20CDC());
        AX = Alu16.Xor(AX, AX);
        DsGlobals.Word011A = 0;
        DsGlobals.Word0120 = 0;
        NearCall(cs6, 0x02F5, unknown_209E_0388_20D68Entry);
        AL = 0x80;
        DsGlobals.Byte0197 = 0x80;
        DS = Stack.Pop16();
        return FarRet();
    }

    /// <summary>Inputs: DS. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_209E_0109_20AE9() {
        CheckExternalEvents(cs6, 0x0109);
        return unknown_209E_02BA_20C9A();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, CF, DF. Changes: all.</summary>
    public virtual Action unknown_209E_010C_20AEC() {
        CheckExternalEvents(cs6, 0x010C);
        Stack.Push16(DS);
        AX = CS;
        DS = AX;
        AL = DsGlobals.Byte0197;
        AL = Alu8.Or(AL, AL);
        if ((sbyte)AL < 0) {
            DsGlobals.Byte011B = Alu8.Dec(DsGlobals.Byte011B);
            if (SignFlag) {
                Stack.Push16(DX);
                Stack.Push16(SI);
                Stack.Push16(DI);
                Stack.Push16(BP);
                Stack.Push16(ES);
                NearCall(cs6, 0x0376, unknown_209E_0388_20D68Entry);
                ES = Stack.Pop16();
                BP = Stack.Pop16();
                DI = Stack.Pop16();
                SI = Stack.Pop16();
                DX = Stack.Pop16();
                AL = DsGlobals.Byte0197;
            }
        }
        BX = DsGlobals.Word011C;
        CX = DsGlobals.Word011E;
        DS = Stack.Pop16();
        return FarRet();
    }

    /// <summary>Inputs: DS. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_209E_02BA_20C9A() {
        CheckExternalEvents(cs6, 0x02BA);
        CsGlobals.Byte0197 = 0;
        NearCall(cs6, 0x02C3, unknown_209E_07D3_211B3Entry);
        AL = CsGlobals.Byte0197;
        return FarRet();
    }

    /// <summary>Inputs: EDX, EBX, EBP, DS, FS, GS, DF. Outputs: AX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, bool result10) unknown_209E_02FC_20CDC() {
        ushort offset = 0;
        ushort index = 0;
        ushort word1 = 0;
        ushort index2 = 0;
        CheckExternalEvents(cs6, 0x02FC);
        Stack.Push16(DS);
        Stack.Push16(DS);
        ES = Stack.Pop16();
        offset = DsGlobals.Word0112;
        DS = DsGlobals.Word0114;
        BP = offset;
        DI = 0x01BE;
        CX = 9;
        do {
            CheckExternalEvents(cs6, 0x030B);
            SI = offset;
            AX = UInt16[DS, SI];
            offset = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
            AX = Alu16.Or(AX, AX);
            if (AX != 0) {
                AX = Alu16.Add(AX, BP);
            }
            UInt16[ES, DI] = AX;
            DI += (ushort)(DirectionFlag ? -2 : 2);
            CX--;
        } while (CX != 0);
        index = 0x01D0;
        CL = 9;
        word1 = 0x00FF;
        while (CX != 0) {
            UInt16[ES, index] = word1;
            index += (ushort)(DirectionFlag ? -2 : 2);
            CX--;
        }
        index2 = 0x01F4;
        CL = 9;
        AX = 0;
        SetStatusFlags(carry: false, parity: true, auxiliary: false, zero: true, sign: false, overflow: false);
        while (CX != 0) {
            UInt16[ES, index2] = AX;
            index2 += (ushort)(DirectionFlag ? -2 : 2);
            CX--;
        }
        DS = Stack.Pop16();
        DI = index2;
        SI = DsGlobals.Word0112;
        ES = DsGlobals.Word0114;
        return unknown_209E_032D_20D0D();
    }

    public virtual Action unknown_209E_02FC_20CDC_Asm() {
        (AX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag) = unknown_209E_02FC_20CDC();
        return Returned;
    }

    /// <summary>Inputs: EDX, EBX, EBP, EDI, ES, DS, FS, GS, DF. Outputs: AX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, bool result10) unknown_209E_032D_20D0D() {
        CheckExternalEvents(cs6, 0x032D);
        DsGlobals.Word011C = 1;
        DsGlobals.Word011E = 0x0060;
        CX = 9;
        DI = 0x019A;
        do {
            CheckExternalEvents(cs6, 0x033F);
            SI = UInt16[DS, DI + 0x24];
            UInt16[DS, DI + 0x12] = SI;
            UInt16[DS, DI] = 0xFFFF;
            SI = Alu16.Or(SI, SI);
            if (SI != 0) {
                AX = CX;
                (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs6, 0x0352, () => unknown_209E_0797_21177());
                UInt16[DS, DI] += 1;
                CX = AX;
            }
            DI = Alu16.Add(DI, 2);
            CX--;
        } while (CX != 0);
        NearReturn();
        return (AX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_209E_032D_20D0D_Asm() {
        (AX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag) = unknown_209E_032D_20D0D();
        return Returned;
    }

    /// <summary>Inputs: EAX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, CF, DF. Changes: all.</summary>
    public virtual Action unknown_209E_0388_20D68() {
        ushort flagOperand_03C5 = 0;
        CheckExternalEvents(cs6, 0x0388);
        BX = DsGlobals.Word0112;
        ES = DsGlobals.Word0114;
        AX = UInt16[ES, BX + 0x30];
        DsGlobals.Word011A = Alu16.Add(DsGlobals.Word011A, AX);
        DI = 0x019A;
        (EAX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs6, 0x039A, () => unknown_209E_040C_20DEC());
        CX = 9;
        while (true) {
            CheckExternalEvents(cs6, 0x039D);
            UInt16[DS, DI] = Alu16.Dec(UInt16[DS, DI]);
            if (!ZeroFlag) {
                goto L_03DF;
            }
            do {
                CheckExternalEvents(cs6, 0x03A1);
                SI = UInt16[DS, DI + 0x12];
                if (SI == 0) {
                    break;
                }
                Stack.Push16(CX);
                Stack.Push16(DI);
                AX = UInt16[ES, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                DX = (ushort)((ushort)(DI - 0x019A) >> 1);
                AuxiliaryFlag = false;
                BX = (ushort)((AX & 0x0070) >> 2);
                BX = Alu16.Shr(BX, 1);
                switch (UInt16[DS, BX + 0x0122]) {
                    case 0x0463:
                        NearCall(cs6, 0x03C3, unknown_209E_0463_20E43Entry);
                        break;
                    case 0x04E2:
                        NearCall(cs6, 0x03C3, unknown_209E_04E2_20EC2Entry);
                        break;
                    case 0x0511:
                        NearCall(cs6, 0x03C3, unknown_209E_0511_20EF1Entry);
                        break;
                    case 0x0525:
                        NearCall(cs6, 0x03C3, unknown_209E_0525_20F05_AsmEntry);
                        break;
                    case 0x055E:
                        NearCall(cs6, 0x03C3, unknown_209E_055E_20F3E_AsmEntry);
                        break;
                    case 0x06A0:
                        NearCall(cs6, 0x03C3, unknown_209E_06A0_21080Entry);
                        break;
                    default:
                        throw FailAsUntested($"Untested near call target 0x{UInt16[DS, BX + 0x0122]:X4} at 209E:03BF");
                }
                DI = Stack.Pop16();
                CX = Stack.Pop16();
                flagOperand_03C5 = UInt16[DS, DI];
                Alu16.Sub(flagOperand_03C5, 0);
            } while (flagOperand_03C5 == 0);
        L_03CA:
            DI = Alu16.Add(DI, 2);
            CX--;
            if (CX != 0) {
                continue;
            }
            else {
                goto L_03CF;
            }
        L_03DF:
            if (UInt8[DS, DI + 0x5A] == 0) {
                goto L_03CA;
            }
            SI = UInt16[DS, DI + 0x12];
            if (SI == 0) {
                goto L_03CA;
            }
            Stack.Push16(CX);
            Stack.Push16(DI);
            UInt8[DS, DI + 0x5A] -= 1;
            AX = UInt16[DS, DI + 0x6C];
            AL += AH;
            UInt8[DS, DI + 0x6C] = AL;
            DX = DI;
            DX = Alu16.Sub(DX, 0x019A);
            DX = Alu16.Shr(DX, 1);
            NearCall(cs6, 0x0404, unknown_209E_06A5_21085Entry);
            DI = Stack.Pop16();
            CX = Stack.Pop16();
            DI = Alu16.Add(DI, 2);
            CX--;
            if (CX == 0) {
                break;
            }
        }
        VerifySpeculativeEntryOrFail(cs6, 0x040B, Signature_040B_ret);
        return NearRet();
    L_03CF:
        DsGlobals.Byte011E = Alu8.Dec(DsGlobals.Byte011E);
        if (ZeroFlag) {
            DsGlobals.Byte011E = 0x60;
            DsGlobals.Word011C = Alu16.Inc(DsGlobals.Word011C);
        }
        return NearRet();
    }

    /// <summary>Inputs: EAX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_209E_040C_20DEC() {
        ushort index = 0;
        ushort count = 0;
        ushort flagOperand_0417 = 0;
        ushort flagOperand_041D = 0;
        ushort flagOperand_0442 = 0;
        CheckExternalEvents(cs6, 0x040C);
        if (DsGlobals.Word0120 != 0) {
            VerifySpeculativeRunOrFail(cs6, 0x043E, SpeculativeRun_043E);
            AX = UInt16[ES, BX + 0x2C];
            flagOperand_0442 = DsGlobals.Word011C;
            Alu16.Sub(AX, flagOperand_0442);
            if (AX == flagOperand_0442) {
                VerifySpeculativeEntryOrFail(cs6, 0x0448, Signature_0448_dec);
                DsGlobals.Word0120 = Alu16.Dec(DsGlobals.Word0120);
                VerifySpeculativeEntryOrFail(cs6, 0x044C, Signature_044C_push);
                Stack.Push16(DI);
                VerifySpeculativeEntryOrFail(cs6, 0x044D, Signature_044D_push);
                Stack.Push16(ES);
                VerifySpeculativeRunOrFail(cs6, 0x044E, SpeculativeRun_044E);
                index = (ushort)(DI + 0x00EA);
                Stack.Push16(DS);
                VerifySpeculativeRunOrFail(cs6, 0x0453, SpeculativeRun_0453);
                ES = Stack.Pop16();
                for (count = 0x0012; count != 0; count--) {
                    UInt16[ES, DI] = UInt16[DS, index];
                    index += (ushort)(DirectionFlag ? -2 : 2);
                    DI += (ushort)(DirectionFlag ? -2 : 2);
                }
                VerifySpeculativeRunOrFail(cs6, 0x0459, SpeculativeRun_0459);
                ES = Stack.Pop16();
                DI = Stack.Pop16();
                AX = UInt16[ES, BX + 0x2A];
                DsGlobals.Word011C = AX;
                VerifySpeculativeEntryOrFail(cs6, 0x0462, Signature_0462_ret);
                SI = index;
                CX = count;
                NearReturn();
                return (EAX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
            }
        }
        else {
            AX = UInt16[ES, BX + 0x2A];
            flagOperand_0417 = DsGlobals.Word011C;
            Alu16.Sub(AX, flagOperand_0417);
            if (AX == flagOperand_0417) {
                flagOperand_041D = DsGlobals.Word011E;
                Alu16.Sub(flagOperand_041D, 0x0060);
                if (flagOperand_041D == 0x0060) {
                    Stack.Push16(DI);
                    Stack.Push16(ES);
                    SI = DI;
                    DI = Alu16.Add(DI, 0x00EA);
                    Stack.Push16(DS);
                    ES = Stack.Pop16();
                    CX = 0x0012;
                    while (CX != 0) {
                        UInt16[ES, DI] = UInt16[DS, SI];
                        SI += (ushort)(DirectionFlag ? -2 : 2);
                        DI += (ushort)(DirectionFlag ? -2 : 2);
                        CX--;
                    }
                    ES = Stack.Pop16();
                    DI = Stack.Pop16();
                    AX = UInt16[ES, BX + 0x2E];
                    AX = Alu16.Dec(AX);
                    DsGlobals.Word0120 = AX;
                }
            }
        }
        NearReturn();
        return (EAX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_209E_040C_20DEC_Asm() {
        (EAX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_209E_040C_20DEC();
        return Returned;
    }

    /// <summary>Inputs: AX, CX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBX, EBP, ESI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_209E_0463_20E43() {
        ushort word1;
        byte flagOperand_0466 = 0;
        CheckExternalEvents(cs6, 0x0463);
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs6, 0x0466, () => unknown_209E_0797_21177());
        flagOperand_0466 = UInt8[DS, DI + 0x36];
        Alu8.Sub(flagOperand_0466, AH);
        if (flagOperand_0466 != AH) {
            UInt8[DS, DI + 0x36] = AH;
            AL = 0x28;
            word1 = (ushort)(0x0028 * (ushort)AH);
            SI = DsGlobals.Word0116;
            ES = DsGlobals.Word0118;
            SI += word1;
            AX = UInt16[ES, SI + 0x21];
            UInt16[DS, DI + 0x48] = AX;
            AH = UInt8[ES, SI + 2];
            AL = UInt8[ES, SI + 0x0F];
            AX &= 0x0303;
            AX = (ushort)(AX >> 1 | AX << 15);
            AX = (ushort)(AX >> 1 | AX << 15);
            AH |= UInt8[ES, SI + 0x17];
            AL |= UInt8[ES, SI + 0x0A];
            UInt16[DS, DI + 0x0090] = AX;
            word1 = UInt16[ES, SI + 0x1E];
            UInt16[DS, DI + 0x7E] = word1;
            AX = UInt16[ES, SI + 0x26];
            UInt16[DS, DI + 0x00C6] = AX;
            AL = (byte)~UInt8[ES, SI + 0x0E];
            AL = (byte)(AL >> 1 | AL << 7);
            AH = UInt8[ES, SI + 4];
            AX <<= 1;
            AL = UInt8[ES, SI + 0x20];
            UInt16[DS, DI + 0x00B4] = AX;
            AL = UInt8[ES, SI + 0x1B];
            UInt16[DS, DI + 0x00D8] = AX;
            AX = UInt16[ES, SI + 0x23];
            UInt8[DS, DI + 0x6D] = AH;
            word1 = (ushort)(AL << 8);
            UInt16[DS, DI + 0x5A] = word1;
            Stack.Push16(DS);
            AX = ES;
            DS = AX;
            SI = Alu16.Add(SI, 2);
            NearCall(cs6, 0x04E0, unknown_209E_07E5_211C5Entry);
            DS = Stack.Pop16();
        }
        return NearRet();
    }

    /// <summary>Inputs: AH, CX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBX, EBP, ESI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_209E_04E2_20EC2() {
        byte byte1 = 0;
        byte byte2;
        ushort index;
        CheckExternalEvents(cs6, 0x04E2);
        AL = UInt8[ES, SI];
        SI += (ushort)(DirectionFlag ? -1 : 1);
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs6, 0x04E7, () => unknown_209E_0797_21177());
        Stack.Push16(AX);
        (AX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs6, 0x04EB, () => unknown_209E_05F6_20FD6());
        if (UInt8[DS, DI + 0x37] != 0) {
            AX = Alu16.Xor(AX, AX);
            NearCall(cs6, 0x04F6, unknown_209E_08C9_212A9Entry);
        }
        AX = Stack.Pop16();
        AL = (byte)(AH + UInt8[DS, DI + 0x49]);
        AH = 0;
        UInt8[DS, DI + 0x37] = AL;
        AX -= 0x0048;
        byte1 = UInt8[DS, DI + 0x5B];
        UInt8[DS, DI + 0x5A] = byte1;
        UInt8[DS, DI + 0x6C] = 0x40;
        AX += 0x0030;
        if (AX >= 0x0060) {
            VerifySpeculativeEntryOrFail(cs6, 0x089A, Signature_089A_xor);
            AX = 0;
        }
        BL = 0x0C;
        (AL, AH) = Div8(divisor: 0x0C, dividend: AX);
        byte2 = AL;
        (AH, AL) = (AL, AH);
        AH = 0;
        AX += AX;
        index = AX;
        AX = UInt16[DS, index + 0x0144];
        CL = (byte)(byte2 << 2);
        AH |= CL;
        SI = DX;
        SI += SI;
        UInt16[DS, SI + 0x015C] = AX;
        AH = Alu8.Or(AH, 0x20);
        return unknown_209E_08C9_212A9();
    }

    /// <summary>Inputs: AX, CX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBX, EBP, ESI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_209E_0511_20EF1() {
        byte flagOperand_0518 = 0;
        CheckExternalEvents(cs6, 0x0511);
        SI = Alu16.Inc(SI);
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs6, 0x0515, () => unknown_209E_0797_21177());
        AH += UInt8[DS, DI + 0x49];
        flagOperand_0518 = UInt8[DS, DI + 0x37];
        Alu8.Sub(flagOperand_0518, AH);
        if (flagOperand_0518 != AH) {
            return NearRet();
        }
        UInt8[DS, DI + 0x37] = 0;
        return unknown_209E_08C1_212A1();
    }

    /// <summary>Inputs: EAX, CX, DX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBX, EBP, ESI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, ushort result6, ushort result7, ushort result8, bool result9) unknown_209E_0525_20F05() {
        ushort count = 0;
        CheckExternalEvents(cs6, 0x0525);
        UInt16[DS, DI] = 0xFFFF;
        UInt8[DS, DI + 0x12] -= 2;
        DX = Alu16.Or(DX, DX);
        if (DX != 0) {
            NearReturn();
            return (EAX, EDX, EBX, EBP, ESI, DS, FS, GS, DirectionFlag);
        }
        VerifySpeculativeEntryOrFail(cs6, 0x0531, Signature_0531_dec);
        DsGlobals.Byte0198 = Alu8.Dec(DsGlobals.Byte0198);
        VerifySpeculativeEntryOrFail(cs6, 0x0535, Signature_0535_je);
        if (ZeroFlag) {
            VerifySpeculativeRunOrFail(cs6, 0x054D, SpeculativeRun_054D);
            AX = 0xFFFF;
            Stack.Push16(ES);
            VerifySpeculativeEntryOrFail(cs6, 0x0551, Signature_0551_push);
            Stack.Push16(DS);
            VerifySpeculativeRunOrFail(cs6, 0x0552, SpeculativeRun_0552);
            ES = Stack.Pop16();
            for (count = 9; count != 0; count--) {
                UInt16[ES, DI] = AX;
                DI += (ushort)(DirectionFlag ? -2 : 2);
            }
            VerifySpeculativeRunOrFail(cs6, 0x0558, SpeculativeRun_0558);
            ES = Stack.Pop16();
            Stack.Push16(CS);
            VerifySpeculativeEntryOrFail(cs6, 0x055A, Signature_055A_call);
            CX = count;
            NearCall(cs6, 0x055D, unknown_209E_02BA_20C9AEntry);
            throw FailAsUntested("Untested return from call at 209E:055A");
        }
        VerifySpeculativeEntryOrFail(cs6, 0x0537, Signature_0537_jns);
        if (SignFlag) {
            VerifySpeculativeEntryOrFail(cs6, 0x0539, Signature_0539_inc);
            DsGlobals.Byte0198 = Alu8.Inc(DsGlobals.Byte0198);
        }
        VerifySpeculativeEntryOrFail(cs6, 0x053D, Signature_053D_call);
        NearCall(cs6, 0x0540, unknown_209E_032D_20D0D_AsmEntry);
        throw FailAsUntested("Untested return from call at 209E:053D");
    }

    public virtual Action unknown_209E_0525_20F05_Asm() {
        (EAX, EDX, EBX, EBP, ESI, DS, FS, GS, DirectionFlag) = unknown_209E_0525_20F05();
        return Returned;
    }

    /// <summary>Inputs: AX, CX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBX, EBP, ESI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, ushort result6, ushort result7, ushort result8, bool result9) unknown_209E_055E_20F3E() {
        bool flag1;
        ushort index;
        CheckExternalEvents(cs6, 0x055E);
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs6, 0x0561, () => unknown_209E_0797_21177());
        AL = 0x80;
        AL = (byte)(0x80 - AH);
        (AL, AH) = (AH, AL);
        BX = UInt16[DS, DI + 0x00A2];
        CX = UInt16[DS, DI + 0x00C6];
        if (CL != 0) {
            Stack.Push16(AX);
            if ((sbyte)CL < 0) {
                VerifySpeculativeRunOrFail(cs6, 0x0576, SpeculativeRun_0576);
                CL = (byte)-CL;
                AL = AH;
            }
            CL = (byte)-(CL - 4);
            AL >>= CL & 0x1F;
            AH = (byte)(BL & 0x3F);
            flag1 = AH < AL;
            AH -= AL;
            if (flag1) {
                AH = 0;
            }
            BL &= 0xC0;
            AH |= BL;
            index = (ushort)(0x016E + DX);
            AL = UInt8[DS, index];
            SI = (ushort)(index + (ushort)(DirectionFlag ? -1 : 1));
            AL = Alu8.Add(AL, 0x40);
            (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs6, 0x059C, () => unknown_209E_08DC_212BC());
            AX = Stack.Pop16();
        }
        if (CH == 0) {
            CX = UInt16[DS, DI + 0x00D8];
            CL = Alu8.Or(CL, CL);
            if (CL != 0) {
                VerifySpeculativeEntryOrFail(cs6, 0x05D3, Signature_05D3_jns);
                if ((sbyte)CL < 0) {
                    VerifySpeculativeRunOrFail(cs6, 0x05D5, SpeculativeRun_05D5);
                    CL = (byte)-CL;
                    AL = AH;
                }
                VerifySpeculativeRunOrFail(cs6, 0x05D9, SpeculativeRun_05D9);
                CL -= 6;
                CL = (byte)-CL;
                AL >>= CL & 0x1F;
                AL &= 0xFE;
                AL += CH;
                if (AL > 0x0F) {
                    VerifySpeculativeRunOrFail(cs6, 0x05E8, SpeculativeRun_05E8);
                    AL &= 0x0F;
                    AL |= 0x0E;
                }
                VerifySpeculativeRunOrFail(cs6, 0x05EC, SpeculativeRun_05EC);
                AH = AL;
                AL = DL;
                AL = Alu8.Add(AL, 0xC0);
                NearCall(cs6, 0x05F5, unknown_209E_08DC_212BC_AsmEntry);
                throw FailAsUntested("Untested return from call at 209E:05F2");
            }
            NearReturn();
            return (EAX, EDX, EBX, EBP, ESI, DS, FS, GS, DirectionFlag);
        }
        VerifySpeculativeEntryOrFail(cs6, 0x05A1, Signature_05A1_push);
        Stack.Push16(AX);
        VerifySpeculativeEntryOrFail(cs6, 0x05A2, Signature_05A2_jns);
        if ((sbyte)CH < 0) {
            VerifySpeculativeRunOrFail(cs6, 0x05A4, SpeculativeRun_05A4);
            CH = (byte)-CH;
            AL = AH;
        }
        VerifySpeculativeRunOrFail(cs6, 0x05A8, SpeculativeRun_05A8);
        CL = 4;
        CL = (byte)(4 - CH);
        AL >>= CL & 0x1F;
        AH = BH;
        AH &= 0x3F;
        flag1 = AH < AL;
        AH -= AL;
        if (flag1) {
            VerifySpeculativeEntryOrFail(cs6, 0x05B7, Signature_05B7_xor);
            AH = 0;
        }
        VerifySpeculativeRunOrFail(cs6, 0x05B9, SpeculativeRun_05B9);
        BH &= 0xC0;
        AH |= BH;
        SI = 0x0177;
        index = (ushort)(0x0177 + DX);
        AL = UInt8[DS, index];
        SI = (ushort)(index + (ushort)(DirectionFlag ? -1 : 1));
        AL = Alu8.Add(AL, 0x40);
        NearCall(cs6, 0x05C9, unknown_209E_08DC_212BC_AsmEntry);
        throw FailAsUntested("Untested return from call at 209E:05C6");
    }

    public virtual Action unknown_209E_055E_20F3E_Asm() {
        (EAX, EDX, EBX, EBP, ESI, DS, FS, GS, DirectionFlag) = unknown_209E_055E_20F3E();
        return Returned;
    }

    /// <summary>Inputs: AL, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: AX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_209E_05F6_20FD6() {
        byte byte1 = 0;
        ushort index;
        byte byte2 = 0;
        CheckExternalEvents(cs6, 0x05F6);
        AX = (ushort)(0x80 | AL << 8);
        AL = (byte)(0x80 - AH);
        BX = UInt16[DS, DI + 0x0090];
        CX = UInt16[DS, DI + 0x7E];
        if (CL != 0) {
            Stack.Push16(AX);
            if ((sbyte)CL < 0) {
                VerifySpeculativeRunOrFail(cs6, 0x060A, SpeculativeRun_060A);
                CL = (byte)-CL;
                AL = AH;
            }
            CL = (byte)-(CL - 4);
            AL >>= CL & 0x1F;
            byte1 = (byte)((BL & 0x3F) + AL);
            if (byte1 > 0x3F) {
                VerifySpeculativeEntryOrFail(cs6, 0x0621, Signature_0621_mov);
                byte1 = 0x3F;
            }
            BL = (byte)(BL & 0xC0 | byte1);
            AH = BL;
            index = (ushort)(0x016E + DX);
            AL = UInt8[DS, index];
            SI = (ushort)(index + (ushort)(DirectionFlag ? -1 : 1));
            AL = Alu8.Add(AL, 0x40);
            (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs6, 0x0635, () => unknown_209E_08DC_212BC());
            AX = Stack.Pop16();
        }
        if (CH != 0) {
            Stack.Push16(AX);
            if ((sbyte)CH < 0) {
                VerifySpeculativeRunOrFail(cs6, 0x063D, SpeculativeRun_063D);
                CH = (byte)-CH;
                AL = AH;
            }
            CL = 4;
            CL = (byte)(4 - CH);
            AL >>= CL & 0x1F;
            byte2 = (byte)((BH & 0x3F) + AL);
            if (byte2 > 0x3F) {
                VerifySpeculativeEntryOrFail(cs6, 0x0653, Signature_0653_mov);
                byte2 = 0x3F;
            }
            BH = (byte)(BH & 0xC0 | byte2);
            AH = BH;
            index = (ushort)(0x0177 + DX);
            AL = UInt8[DS, index];
            SI = (ushort)(index + (ushort)(DirectionFlag ? -1 : 1));
            AL = Alu8.Add(AL, 0x40);
            (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs6, 0x0667, () => unknown_209E_08DC_212BC());
            AX = Stack.Pop16();
        }
        UInt16[DS, DI + 0x00A2] = BX;
        CX = UInt16[DS, DI + 0x00B4];
        CL = Alu8.Or(CL, CL);
        if (CL != 0) {
            VerifySpeculativeEntryOrFail(cs6, 0x0679, Signature_0679_jns);
            if ((sbyte)CL < 0) {
                VerifySpeculativeRunOrFail(cs6, 0x067B, SpeculativeRun_067B);
                CL = (byte)-CL;
                AL = AH;
            }
            VerifySpeculativeRunOrFail(cs6, 0x067F, SpeculativeRun_067F);
            CL -= 6;
            CL = (byte)-CL;
            AL >>= CL & 0x1F;
            AL &= 0xFE;
            AL += CH;
            if (AL > 0x0F) {
                VerifySpeculativeRunOrFail(cs6, 0x068E, SpeculativeRun_068E);
                AL &= 0x0F;
                AL |= 0x0E;
            }
            VerifySpeculativeRunOrFail(cs6, 0x0692, SpeculativeRun_0692);
            AH = AL;
            UInt8[DS, DI + 0x00D9] = AL;
            VerifySpeculativeRunOrFail(cs6, 0x0698, SpeculativeRun_0698);
            AL = DL;
            AL = Alu8.Add(AL, 0xC0);
            NearCall(cs6, 0x069F, unknown_209E_08DC_212BC_AsmEntry);
            throw FailAsUntested("Untested return from call at 209E:069C");
        }
        UInt8[DS, DI + 0x00D9] = CH;
        NearReturn();
        return (AX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_209E_05F6_20FD6_Asm() {
        (AX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_209E_05F6_20FD6();
        return Returned;
    }

    /// <summary>Inputs: AH, CX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBX, EBP, ESI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_209E_06A0_21080() {
        CheckExternalEvents(cs6, 0x06A0);
        AL = AH;
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs6, 0x06A5, () => unknown_209E_0797_21177());
        return unknown_209E_06A5_21085();
    }

    /// <summary>Inputs: EAX, CH, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_209E_06A5_21085() {
        ushort index = 0;
        ushort index2 = 0;
        ushort word1;
        CheckExternalEvents(cs6, 0x06A5);
        CL = UInt8[DS, DI + 0x37];
        CH = Alu8.Xor(CH, CH);
        if (CX == 0) {
            return NearRet();
        }
        AH = 0;
        (CX, AX) = (AX, CX);
        AL -= 0x18;
        (AL, AH) = Div8(divisor: 0x0C, dividend: AX);
        (CX, AX) = (AX, CX);
        if (UInt8[DS, DI + 0x48] != 0) {
            goto L_071B;
        }
        AX -= 0x0040;
        if ((ushort)(AX + 0x0040) >= 0x0040) {
            goto L_06F8;
        }
        AX = (ushort)-AX;
        AX = (ushort)(AX >> 1 | AX << 15);
        AX = (ushort)(AX >> 1 | AX << 15);
        AX = (ushort)(AX >> 1 | AX << 15);
        AX = (ushort)(AX >> 1 | AX << 15);
        AX = (ushort)(AX >> 1 | AX << 15);
        CH -= AL;
        if ((byte)(CH + AL) < AL) {
            CH += 0x0C;
            CL--;
            if ((sbyte)CL < 0) {
                VerifySpeculativeEntryOrFail(cs6, 0x06D8, Signature_06D8_xor);
                CX = 0;
            }
        }
        index = 0x0180;
        AX = (ushort)((ushort)UInt8[DS, 0x0180 + (ushort)CH] * (ushort)AH);
        AL = AH;
        (AL, CH) = (CH, AL);
        AH = 0;
        AX += AX;
        index2 = AX;
        word1 = UInt16[DS, index2 + 0x0144];
        AX = (ushort)(word1 - (ushort)CH);
        goto L_0783;
    L_06F8:
        VerifySpeculativeRunOrFail(cs6, 0x06F8, SpeculativeRun_06F8);
        AX++;
        AX = (ushort)(AX >> 1 | AX << 15);
        AX = (ushort)(AX >> 1 | AX << 15);
        AX = (ushort)(AX >> 1 | AX << 15);
        AX = (ushort)(AX >> 1 | AX << 15);
        AX = (ushort)(AX >> 1 | AX << 15);
        CH += AL;
        if (CH >= 0x0C) {
            VerifySpeculativeRunOrFail(cs6, 0x070A, SpeculativeRun_070A);
            CH -= 0x0C;
            CL++;
        }
        VerifySpeculativeRunOrFail(cs6, 0x070F, SpeculativeRun_070F);
        AL = CH;
        index = 0x0181;
        AL = UInt8[DS, 0x0181 + (ushort)AL];
        AX = (ushort)((ushort)AL * (ushort)AH);
        AL = AH;
        goto L_0772;
    L_071B:
        AX -= 0x0040;
        if ((ushort)(AX + 0x0040) >= 0x0040) {
            goto L_0754;
        }
        AX = (ushort)-AX;
        (AL, AH) = Div8(divisor: 5, dividend: AX);
        CH -= AL;
        if ((byte)(CH + AL) < AL) {
            CH += 0x0C;
            CL--;
            if ((sbyte)CL < 0) {
                VerifySpeculativeEntryOrFail(cs6, 0x0731, Signature_0731_xor);
                CX = 0;
            }
        }
        AL = AH;
        index = 0x018D;
        if (CH >= 6) {
            index = 0x0192;
        }
        AL = UInt8[DS, index + (ushort)AL];
        (AL, CH) = (CH, AL);
        AH = 0;
        AX += AX;
        index2 = AX;
        word1 = UInt16[DS, index2 + 0x0144];
        AX = (ushort)(word1 - (ushort)CH);
        goto L_0783;
    L_0754:
        (AL, AH) = Div8(divisor: 5, dividend: AX);
        CH += AL;
        if (CH >= 0x0C) {
            CH -= 0x0C;
            CL++;
        }
        AL = AH;
        index = 0x018D;
        if (CH >= 6) {
            index = 0x0192;
        }
        AL = UInt8[DS, index + (ushort)AL];
    L_0772:
        (AL, CH) = (CH, AL);
        AH = 0;
        AX += AX;
        index2 = AX;
        word1 = UInt16[DS, index2 + 0x0144];
        AX = (ushort)(word1 + (ushort)CH);
    L_0783:
        CL <<= 2;
        AH |= CL;
        SI = DX;
        SI += SI;
        UInt16[DS, SI + 0x015C] = AX;
        AH = Alu8.Or(AH, 0x20);
        BX = index;
        return unknown_209E_08C9_212A9();
    }

    /// <summary>Inputs: AX, CX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, ushort result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_209E_0797_21177() {
        ushort word1;
        ushort word2;
        CheckExternalEvents(cs6, 0x0797);
        Stack.Push16(AX);
        AX = 0;
        AL = UInt8[ES, SI];
        SI += (ushort)(DirectionFlag ? -1 : 1);
        AL = Alu8.Or(AL, AL);
        if ((sbyte)AL < 0) {
            CX = Alu16.Xor(CX, CX);
            do {
                CheckExternalEvents(cs6, 0x07A2);
                CX = (ushort)((byte)(AX >> 8) | CL << 8);
                AH = AL;
                AL = UInt8[ES, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                AL = Alu8.Or(AL, AL);
            } while ((sbyte)AL < 0);
            AX &= 0x7F7F;
            CX &= 0x7F7F;
            CL <<= 1;
            CX >>= 1;
            AL <<= 1;
            AX <<= 1;
            uint cxAx_07BD = ((uint)AX | (uint)CX << 16) >> 1;
            word1 = (ushort)cxAx_07BD;
            word2 = (ushort)(cxAx_07BD >> 16);
            uint cxAx_07C1 = ((uint)word1 | (uint)word2 << 16) >> 1;
            AX = (ushort)cxAx_07C1;
            CX = (ushort)(cxAx_07C1 >> 16);
            CX = Alu16.Or(CX, CX);
            if (CX != 0) {
                VerifySpeculativeEntryOrFail(cs6, 0x07C9, Signature_07C9_mov);
                AX = 0xFFFF;
            }
        }
        UInt16[DS, DI] = AX;
        UInt16[DS, DI + 0x12] = SI;
        AX = Stack.Pop16();
        NearReturn();
        return (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_209E_0797_21177_Asm() {
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_209E_0797_21177();
        return Returned;
    }

    /// <summary>Inputs: DS. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_209E_07D3_211B3() {
        CheckExternalEvents(cs6, 0x07D3);
        Stack.Push16(DS);
        Stack.Push16(CS);
        DS = Stack.Pop16();
        CX = 9;
        do {
            CheckExternalEvents(cs6, 0x07D9);
            Stack.Push16(CX);
            DX = CX;
            DX = Alu16.Dec(DX);
            NearCall(cs6, 0x07E0, unknown_209E_08C1_212A1Entry);
            CX = Stack.Pop16();
            CX--;
        } while (CX != 0);
        DS = Stack.Pop16();
        return NearRet();
    }

    /// <summary>Inputs: AL, CX, DX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_209E_07E5_211C5() {
        CheckExternalEvents(cs6, 0x07E5);
        DX = Alu16.Add(DX, DX);
        BX = DX;
        DX = UInt16[CS, BX + 0x0132];
        BX = Alu16.Shr(BX, 1);
        NearCall(cs6, 0x07F3, unknown_209E_07FD_211DDEntry);
        (DH, DL) = (DL, DH);
        AH = UInt8[DS, SI + 0x1B];
        SI = Alu16.Add(SI, 0x000D);
        return unknown_209E_0816_211F6_Asm();
    }

    /// <summary>Inputs: AL, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: CX, DX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_209E_07FD_211DD() {
        CheckExternalEvents(cs6, 0x07FD);
        AH = UInt8[DS, SI + 0x0C];
        AX >>= 1;
        AH = UInt8[DS, SI + 2];
        AL = (byte)~AL;
        AX <<= 1;
        AH &= 0x0F;
        AL = Alu8.Add(0xC0, BL);
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs6, 0x0813, () => unknown_209E_08DC_212BC());
        AH = UInt8[DS, SI + 0x1A];
        return unknown_209E_0816_211F6_Asm();
    }

    /// <summary>Inputs: EDX, EBX, EBP, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_209E_08C1_212A1() {
        CheckExternalEvents(cs6, 0x08C1);
        SI = DX;
        SI = Alu16.Add(SI, SI);
        AX = UInt16[DS, SI + 0x015C];
        return unknown_209E_08C9_212A9();
    }

    /// <summary>Inputs: AX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_209E_08C9_212A9() {
        CheckExternalEvents(cs6, 0x08C9);
        CX = AX;
        AL = DL;
        AL = Alu8.Add(AL, 0xA0);
        AH = CL;
        SI = AX;
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs6, 0x08D6, () => unknown_209E_08DC_212BC());
        AX = SI;
        AL = Alu8.Add(AL, 0x10);
        AH = CH;
        return unknown_209E_08DC_212BC_Asm();
    }

    /// <summary>Inputs: AX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, DF. Outputs: EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, ushort result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_209E_08DC_212BC() {
        byte byte1;
        CheckExternalEvents(cs6, 0x08DC);
        Stack.Push16(DX);
        Opl3Ports.WriteAdlibAddress0(AL);
        AL = Opl3Ports.ReadAdlibAddress0();
        AL = Opl3Ports.ReadAdlibAddress0();
        AL = Opl3Ports.ReadAdlibAddress0();
        AL = Opl3Ports.ReadAdlibAddress0();
        AL = Opl3Ports.ReadAdlibAddress0();
        AL = Opl3Ports.ReadAdlibAddress0();
        AL = Opl3Ports.ReadAdlibAddress0();
        DX = 0x0389;
        ParityFlag = false;
        AuxiliaryFlag = false;
        ZeroFlag = false;
        SignFlag = false;
        OverflowFlag = false;
        byte1 = AH;
        Opl3Ports.WriteAdlibData0(byte1);
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        AL = Opl3Ports.ReadAdlibData0();
        DX = Stack.Pop16();
        NearReturn();
        return (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_209E_08DC_212BC_Asm() {
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_209E_08DC_212BC();
        return Returned;
    }

    /// <summary>Inputs: AH, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, ushort result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_209E_0816_211F6() {
        CheckExternalEvents(cs6, 0x0816);
        AH &= 3;
        AL = Alu8.Add(0xE0, DL);
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs6, 0x0820, () => unknown_209E_08DC_212BC());
        AH = UInt8[DS, SI + 8];
        AL = UInt8[DS, SI];
        AH <<= 2;
        AX = (ushort)(AX >> 1 | AX << 15);
        AX = (ushort)(AX >> 1 | AX << 15);
        AL = Alu8.Add(0x40, DL);
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs6, 0x0834, () => unknown_209E_08DC_212BC());
        AH = UInt8[DS, SI + 3];
        AL = (byte)(UInt8[DS, SI + 6] << 4);
        AX <<= 4;
        AL = Alu8.Add(0x60, DL);
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs6, 0x0851, () => unknown_209E_08DC_212BC());
        AH = UInt8[DS, SI + 4];
        AL = (byte)(UInt8[DS, SI + 7] << 4);
        AX <<= 4;
        AL = Alu8.Add(0x80, DL);
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs6, 0x086E, () => unknown_209E_08DC_212BC());
        AL = UInt8[DS, SI + 0x0B];
        AX = (ushort)(AX >> 1 | AX << 15);
        AL = UInt8[DS, SI + 5];
        AX = (ushort)(AX >> 1 | AX << 15);
        AL = UInt8[DS, SI + 0x0A];
        AX = (ushort)(AX >> 1 | AX << 15);
        AL = UInt8[DS, SI + 9];
        AX = (ushort)(AX >> 1 | AX << 15);
        AL = UInt8[DS, SI + 1];
        AX &= 0xF00F;
        AH |= AL;
        AL = Alu8.Add(0x20, DL);
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs6, 0x0891, () => unknown_209E_08DC_212BC());
        NearReturn();
        return (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_209E_0816_211F6_Asm() {
        (EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_209E_0816_211F6();
        return Returned;
    }

}
