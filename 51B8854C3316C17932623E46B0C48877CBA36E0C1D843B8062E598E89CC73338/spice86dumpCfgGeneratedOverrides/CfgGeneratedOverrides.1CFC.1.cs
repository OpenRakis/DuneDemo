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
    /// <summary>Inputs: ECX, EDX, EBX, EBP, DS, FS, GS, DF. Outputs: AH, ECX, EDX, EBX, EBP, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (byte result, uint result2, uint result3, uint result4, uint result5, ushort result6, ushort result7, ushort result8, bool result9) unknown_1CFC_0100_1D0C0() {
        CheckExternalEvents(cs2, 0x0100);
        AX = 0x0013;
        AL = ServiceCall(Video, () => Video.SetVideoMode(0x13));
        FarReturn();
        return (AH, ECX, EDX, EBX, EBP, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0100_1D0C0_Asm() {
        (AH, ECX, EDX, EBX, EBP, DS, FS, GS, DirectionFlag) = unknown_1CFC_0100_1D0C0();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, BP, ESI, EDI, DS, FS, GS, DF. Outputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_1CFC_0103_1D0C3() {
        CheckExternalEvents(cs2, 0x0103);
        CX = 0xFA00;
        BP = Alu16.Xor(BP, BP);
        FarReturn();
        return (0xA000, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0103_1D0C3_Asm() {
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag) = unknown_1CFC_0103_1D0C3();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_1CFC_0106_1D0C6() {
        ushort index = 0;
        ushort index2 = 0;
        ushort index3 = 0;
        ushort count = 0;
        CheckExternalEvents(cs2, 0x0106);
        Stack.Save(AX, BX, CX, SI, DI);
        Stack.Push16(DS);
        Stack.Push16(ES);
        Stack.Push16(ES);
        DS = Stack.Pop16();
        Stack.Push16(CS);
        ES = Stack.Pop16();
        index = Alu16.Add(0x05B4, BX);
        AX = CX;
        SI = DX;
        while (CX != 0) {
            Alu8.Sub(UInt8[DS, SI], UInt8[ES, index]);
            SI += (ushort)(DirectionFlag ? -1 : 1);
            index += (ushort)(DirectionFlag ? -1 : 1);
            CX--;
            if (!ZeroFlag) {
                break;
            }
        }
        if (!ZeroFlag) {
            CsGlobals.Byte01B3 = 1;
            index2 = Alu16.Add(0x05B4, BX);
            index3 = DX;
            count = AX;
            Stack.Push16(count);
            while (count != 0) {
                UInt8[ES, index2] = UInt8[DS, index3];
                index3 += (ushort)(DirectionFlag ? -1 : 1);
                index2 += (ushort)(DirectionFlag ? -1 : 1);
                count--;
            }
            CX = Stack.Pop16();
            DI = index2;
            SI = index3;
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, _, FS, GS, _, _, _, _, _, _, DirectionFlag) = NearCall(cs2, 0x09D6, () => unknown_1CFC_09E7_1D9A7());
            index = Alu16.Add(0x01B4, BX);
            AL = 1;
            while (CX != 0) {
                UInt8[ES, index] = AL;
                index += (ushort)(DirectionFlag ? -1 : 1);
                CX--;
            }
        }
        ES = Stack.Pop16();
        DS = Stack.Pop16();
        (DI, SI, CX, BX, AX) = Stack.Restore5();
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0106_1D0C6_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_0106_1D0C6();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_010F_1D0CF() {
        ushort word1;
        CheckExternalEvents(cs2, 0x010F);
        if ((short)DI >= 0) {
            AX = DI;
            BP = 0x0100;
            Alu16.And(AX, 0x6000);
            if ((AX & 0x6000) == 0) {
                AX &= 0x01FF;
                AX = Alu16.Add(AX, 3);
                AX = Alu16.Shr(AX, 2);
                CsGlobals.Word12BD = AX;
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x0DBA, () => unknown_1CFC_0B99_1DB59());
                DH = CH;
                CH = Alu8.Xor(CH, CH);
                DL = 0x0F;
                return unknown_1CFC_12BC_1E27C_Asm();
            }
            return unknown_1CFC_0CF7_1DCB7_Asm();
        }
        AX = (ushort)(DI & 0x1FFF);
        CsGlobals.Word0CF3 = AX;
        AX = Alu16.Add(AX, 3);
        AX >>= 2;
        AX = Alu16.Shl(AX, 1);
        BP = AX;
        AX = DI;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x0DDB, () => unknown_1CFC_0B99_1DB59());
        DH = CH;
        CH = 0;
        DL = 0x0F;
        BX = CX;
        if ((AX & 0x4000) == 0) {
            CsGlobals.Word0BBD = BP;
            Alu16.And(AX, 0x2000);
            if ((AX & 0x2000) != 0) {
                CsGlobals.Byte0BC4 = 0xEF;
                AH = (byte)(BL - 1);
                word1 = (ushort)((byte)(AX >> 8) << 8);
                AL = 0;
                CX = (ushort)(word1 >> 2);
                DI += AX;
                DI = Alu16.Add(DI, CX);
            }
            return unknown_1CFC_0BC7_1DB87_Asm();
        }
        CsGlobals.Word0C48 = BP;
        if ((AX & 0x2000) != 0) {
            CsGlobals.Byte0C4F = 0xEF;
            AH = (byte)(BL - 1);
            word1 = (ushort)((byte)(AX >> 8) << 8);
            AL = 0;
            CX = (ushort)(word1 >> 2);
            DI = (ushort)(DI + AX + CX);
        }
        DI = Alu16.Add(DI, CsGlobals.Word0CF3);
        DI = Alu16.Dec(DI);
        DirectionFlag = true;
        while (true) {
            CheckExternalEvents(cs2, 0x0C52);
            AL = UInt8[DS, SI];
            SI++;
            if ((sbyte)AL < 0) {
                goto L_0CC3;
            }
            CX = AX;
            CH = 0;
            CX++;
            BP = Alu16.Sub(BP, CX);
            while (true) {
                CheckExternalEvents(cs2, 0x0C60);
                AL = UInt8[DS, SI];
                SI++;
                AX = (ushort)((byte)(AL & DL) | AL << 8);
                if (AL == 0) {
                    DI--;
                    CarryFlag = (AH & 1) != 0;
                    AH >>= 1;
                    if (AH == 0) {
                        goto L_0C91;
                    }
                }
                else {
                    AL += DH;
                    UInt8[ES, DI] = AL;
                    DI += (ushort)(DirectionFlag ? -1 : 1);
                    AH >>= 1;
                }
                AH >>= 2;
                CarryFlag = (AH & 1) != 0;
                AH >>= 1;
                if (AH == 0) {
                    goto L_0C91;
                }
                AL = AH;
                AL = Alu8.Add(AL, DH);
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                CX--;
                if (CX != 0) {
                    continue;
                }
                else {
                    goto L_0C7D;
                }
            L_0C91:
                DI = Alu16.Dec(DI);
                CX--;
                if (CX == 0) {
                    break;
                }
            }
        L_0C7D:
            BP = Alu16.Or(BP, BP);
            if (BP != 0) {
                continue;
            }
            BX = Alu16.Dec(BX);
            if (BX != 0) {
                goto L_0C47;
            }
            else {
                break;
            }
        L_0CC3:
            AH = 0;
            CX = (ushort)(0x0101 - AX);
            BP -= CX;
            AL = UInt8[DS, SI];
            SI++;
            AX <<= 1;
            if (AX == 0) {
                goto L_0C96;
            }
            AX <<= 3;
            AL >>= 1;
            if (AL == 0) {
                goto L_0CA1;
            }
            AL >>= 3;
            AL += DH;
            AH = Alu8.Or(AH, AH);
            if (AH == 0) {
                goto L_0CB0;
            }
            AH += DH;
            DI--;
            (AH, AL) = (AL, AH);
            while (CX != 0) {
                UInt16[ES, DI] = AX;
                DI += (ushort)(DirectionFlag ? -2 : 2);
                CX--;
            }
            DI++;
            goto L_0CB4;
        L_0CB0:
            do {
                CheckExternalEvents(cs2, 0x0CB0);
                VerifySpeculativeEntryOrFail(cs2, 0x0CB0, Signature_0CB0_stos);
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                VerifySpeculativeRunOrFail(cs2, 0x0CB1, SpeculativeRun_0CB1);
                DI = Alu16.Dec(DI);
                CX--;
            } while (CX != 0);
        L_0CB4:
            BP = Alu16.Or(BP, BP);
            if (BP != 0) {
                continue;
            }
            else {
                goto L_0CB8;
            }
        L_0CA1:
            VerifySpeculativeRunOrFail(cs2, 0x0CA1, SpeculativeRun_0CA1);
            AL = AH;
            AL = Alu8.Add(AL, DH);
            do {
                CheckExternalEvents(cs2, 0x0CA5);
                VerifySpeculativeRunOrFail(cs2, 0x0CA5, SpeculativeRun_0CA5);
                DI = Alu16.Dec(DI);
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                VerifySpeculativeEntryOrFail(cs2, 0x0CA7, Signature_0CA7_loop);
                CX--;
            } while (CX != 0);
            VerifySpeculativeRunOrFail(cs2, 0x0CA9, SpeculativeRun_0CA9);
            BP = Alu16.Or(BP, BP);
            if (BP != 0) {
                continue;
            }
            VerifySpeculativeEntryOrFail(cs2, 0x0CAD, Signature_0CAD_jmp);
            goto L_0CB8;
        L_0C96:
            CX <<= 1;
            DI -= CX;
            BP = Alu16.Or(BP, BP);
            if (BP != 0) {
                continue;
            }
        L_0CB8:
            BX = Alu16.Dec(BX);
            if (BX == 0) {
                goto L_0CBB;
            }
        L_0C47:
            BP = UInt16[0x0001DC08];
            DI = (ushort)(DI + BP + BP);
            if (SelectorSignatureMatches(cs2, 0x0C4E, Signature_0C4E_add)) {
                goto L_0C4E_5157;
            }
            if (!SelectorSignatureMatches(cs2, 0x0C4E, Signature_0C4E_sub)) {
                throw FailAsUntested("Untested code variant at 1CFC:0C4E");
            }
            DI = Alu16.Sub(DI, 0x0140);
            continue;
        L_0C4E_5157:
            DI = Alu16.Add(DI, 0x0140);
        }
        DirectionFlag = false;
        CsGlobals.Byte0C4F = 0xC7;
        return FarRet();
    L_0CBB:
        DirectionFlag = false;
        CsGlobals.Byte0C4F = 0xC7;
        return FarRet();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, DI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_0112_1D0D2() {
        byte byte1;
        ushort index;
        ushort word1;
        ushort word2;
        ushort flagOperand_112E = 0;
        CheckExternalEvents(cs2, 0x0112);
        if ((short)DI < 0) {
            byte1 = UInt8[DS, SI - 1];
            CsGlobals.Byte0193 = byte1;
            DI &= 0x1FFF;
            CsGlobals.Word12BD = DI;
            DI = (ushort)((ushort)(DI + 3) >> 2 << 1);
            AX = SsUInt16[BP + 2];
            AX = Alu16.Sub(AX, BX);
            if (!ZeroFlag && SignFlag == OverflowFlag) {
                CX = Alu16.Sub(CX, AX);
                if (CarryFlag || ZeroFlag) {
                    return FarRet();
                }
                BX += AX;
                Stack.Push16(DX);
                Stack.Push16(CX);
                Stack.Push16(BP);
                (AX, DX) = Mul16(AX, DI);
                BP = AX;
                AH = Alu8.Xor(AH, AH);
                while (true) {
                    CheckExternalEvents(cs2, 0x10DD);
                    AL = UInt8[DS, SI];
                    SI += (ushort)(DirectionFlag ? -1 : 1);
                    if ((sbyte)AL < 0) {
                        goto L_10ED;
                    }
                    CX = (ushort)(AX + 1);
                    SI += CX;
                    BP = Alu16.Sub(BP, CX);
                    if (BP != 0) {
                        continue;
                    }
                    else {
                        break;
                    }
                L_10ED:
                    CX = (ushort)(0x0101 - AX);
                    SI++;
                    BP = Alu16.Sub(BP, CX);
                    if (BP == 0) {
                        goto L_10F7;
                    }
                }
            L_10F7:
                (BP, CX, DX) = Stack.Restore3();
            }
            AX = (ushort)(BX + CX);
            AX = Alu16.Sub(AX, SsUInt16[BP + 6]);
            if (!CarryFlag && !ZeroFlag) {
                CX = Alu16.Sub(CX, AX);
                if (CarryFlag || ZeroFlag) {
                    return FarRet();
                }
            }
            AX = (ushort)(DX + DI + DI);
            AX = Alu16.Sub(AX, SsUInt16[BP + 4]);
            if (!ZeroFlag && SignFlag == OverflowFlag) {
                DI <<= 1;
                DI = Alu16.Sub(DI, AX);
                if (!ZeroFlag && SignFlag == OverflowFlag) {
                    CsGlobals.Word0E39 = AX;
                    CsGlobals.Word0E3B = 0;
                    AX = SsUInt16[BP];
                    AX = Alu16.Sub(AX, DX);
                    if (!ZeroFlag && SignFlag == OverflowFlag) {
                        CsGlobals.Word0E3B = AX;
                        DI = Alu16.Sub(DI, AX);
                        if (ZeroFlag || SignFlag != OverflowFlag) {
                            return FarRet();
                        }
                        DX = Alu16.Add(DX, AX);
                    }
                    CsGlobals.Word0E3D = DI;
                    (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x117F, () => unknown_1CFC_0B99_1DB59());
                    DX = CsGlobals.Word0192;
                    BX = CX;
                    CX = Alu16.Xor(CX, CX);
                    do {
                        CheckExternalEvents(cs2, 0x0F3B);
                        AuxiliaryFlag = false;
                        BP = CsGlobals.Word0E3B;
                        if (BP != 0) {
                            BP = Alu16.Shr(BP, 1);
                            Stack.Push16(FlagRegister16);
                            if (CX == 0) {
                                goto L_0F59;
                            }
                            if ((sbyte)DL < 0) {
                                goto L_0F82;
                            }
                            goto L_0F65;
                        L_0F59:
                            CheckExternalEvents(cs2, 0x0F59);
                            AL = UInt8[DS, SI];
                            SI += (ushort)(DirectionFlag ? -1 : 1);
                            AH = 0;
                            DL = AL;
                            if ((sbyte)AL < 0) {
                                goto L_0F7C;
                            }
                            CX = (ushort)(AX + 1);
                        L_0F65:
                            BP -= CX;
                            if ((ushort)(BP + CX) >= CX) {
                                goto L_0F57;
                            }
                            CX += BP;
                            SI += CX;
                            CX = (ushort)-BP;
                            BP = CsGlobals.Word0E3D;
                            FlagRegister16 = Stack.Pop16();
                            CheckExternalEvents(cs2, 0x0F77);
                            if (!CarryFlag) {
                                goto L_0FAE;
                            }
                            AL = UInt8[DS, SI];
                            SI += (ushort)(DirectionFlag ? -1 : 1);
                            goto L_0F97;
                        L_0F57:
                            SI = Alu16.Add(SI, CX);
                            goto L_0F59;
                        L_0F7C:
                            CX = (ushort)(0x0101 - AX);
                            SI++;
                        L_0F82:
                            BP = Alu16.Sub(BP, CX);
                            if ((ushort)(BP + CX) >= CX) {
                                goto L_0F59;
                            }
                            AH = 0;
                            CX = (ushort)-BP;
                            BP = CsGlobals.Word0E3D;
                            FlagRegister16 = Stack.Pop16();
                            CheckExternalEvents(cs2, 0x0F92);
                            if (!CarryFlag) {
                                goto L_0FAE;
                            }
                            AL = UInt8[DS, SI - 1];
                        L_0F97:
                            AL >>= 4;
                            if (AL == 0) {
                                goto L_0FA1;
                            }
                            AL += DH;
                            UInt8[ES, DI] = AL;
                        L_0FA1:
                            DI++;
                            CX--;
                            BP = Alu16.Dec(BP);
                            if (BP != 0) {
                                goto L_0FAE;
                            }
                            BP = CsGlobals.Word0E39;
                            goto L_106A;
                        }
                        else {
                            BP = CsGlobals.Word0E3D;
                        }
                    L_0FAE:
                        BP = Alu16.Shr(BP, 1);
                        Stack.Push16(FlagRegister16);
                        if (CX == 0) {
                            goto L_0FBA;
                        }
                        if ((sbyte)DL >= 0) {
                            goto L_0FC6;
                        }
                        goto L_100C;
                    L_0FBA:
                        CheckExternalEvents(cs2, 0x0FBA);
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        AH = 0;
                        DL = AL;
                        if ((sbyte)AL < 0) {
                            goto L_1006;
                        }
                        CX = (ushort)(AX + 1);
                    L_0FC6:
                        BP = Alu16.Sub(BP, CX);
                        if ((ushort)(BP + CX) < CX) {
                            CX = Alu16.Add(CX, BP);
                            if (CX == 0) {
                                goto L_0FE6;
                            }
                        }
                        while (true) {
                            CheckExternalEvents(cs2, 0x0FCE);
                            AL = UInt8[DS, SI];
                            SI += (ushort)(DirectionFlag ? -1 : 1);
                            AX = (ushort)((byte)(AL & 0x0F) | AL << 8);
                            if (AL == 0) {
                                DI++;
                                CarryFlag = (AH & 1) != 0;
                                AH >>= 1;
                                if (AH == 0) {
                                    goto L_1001;
                                }
                            }
                            else {
                                AL += DH;
                                UInt8[ES, DI] = AL;
                                DI += (ushort)(DirectionFlag ? -1 : 1);
                                AH >>= 1;
                            }
                            CarryFlag = (AH & 4) != 0;
                            AH >>= 3;
                            if (AH == 0) {
                                goto L_1001;
                            }
                            AL = AH;
                            AL = Alu8.Add(AL, DH);
                            UInt8[ES, DI] = AL;
                            DI += (ushort)(DirectionFlag ? -1 : 1);
                            CX--;
                            if (CX != 0) {
                                continue;
                            }
                            else {
                                goto L_0FE6;
                            }
                        L_1001:
                            DI = Alu16.Inc(DI);
                            CX--;
                            if (CX == 0) {
                                break;
                            }
                        }
                    L_0FE6:
                        BP = Alu16.Or(BP, BP);
                        if ((short)BP >= 0) {
                            goto L_0FBA;
                        }
                        CX = (ushort)-BP;
                        BP = CsGlobals.Word0E39;
                        AH = 0;
                        FlagRegister16 = Stack.Pop16();
                        CheckExternalEvents(cs2, 0x0FF6);
                        if (!CarryFlag) {
                            goto L_106A;
                        }
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        goto L_105C;
                    L_1006:
                        CX = (ushort)(0x0101 - AX);
                        SI++;
                    L_100C:
                        BP -= CX;
                        if ((ushort)(BP + CX) < CX) {
                            CX += BP;
                            if (CX == 0) {
                                goto L_1045;
                            }
                        }
                        AL = UInt8[DS, SI - 1];
                        AX <<= 1;
                        if (AX == 0) {
                            CX <<= 1;
                            DI += CX;
                        }
                        else {
                            AX <<= 3;
                            AL >>= 1;
                            if (AL == 0) {
                                AL = AH;
                                AL = Alu8.Add(AL, DH);
                                do {
                                    CheckExternalEvents(cs2, 0x103B);
                                    DI = Alu16.Inc(DI);
                                    UInt8[ES, DI] = AL;
                                    DI += (ushort)(DirectionFlag ? -1 : 1);
                                    CX--;
                                } while (CX != 0);
                            }
                            else {
                                AL = (byte)((AL >> 3) + DH);
                                AH = Alu8.Or(AH, AH);
                                if (AH == 0) {
                                    goto L_1041;
                                }
                                AH += DH;
                                while (CX != 0) {
                                    UInt16[ES, DI] = AX;
                                    DI += (ushort)(DirectionFlag ? -2 : 2);
                                    CX--;
                                }
                                goto L_1045;
                            L_1041:
                                do {
                                    CheckExternalEvents(cs2, 0x1041);
                                    UInt8[ES, DI] = AL;
                                    DI += (ushort)(DirectionFlag ? -1 : 1);
                                    DI = Alu16.Inc(DI);
                                    CX--;
                                } while (CX != 0);
                            }
                        }
                    L_1045:
                        BP = Alu16.Or(BP, BP);
                        if ((short)BP >= 0) {
                            goto L_0FBA;
                        }
                        AH = 0;
                        CX = (ushort)-BP;
                        BP = CsGlobals.Word0E39;
                        FlagRegister16 = Stack.Pop16();
                        CheckExternalEvents(cs2, 0x1057);
                        if (!CarryFlag) {
                            goto L_106A;
                        }
                        AL = UInt8[DS, SI - 1];
                    L_105C:
                        AL &= 0x0F;
                        if (AL != 0) {
                            AL += DH;
                            UInt8[ES, DI] = AL;
                        }
                        DI++;
                        CX--;
                        BP = Alu16.Dec(BP);
                        if (BP == 0) {
                            goto L_10A0;
                        }
                    L_106A:
                        BP = Alu16.Shr(BP, 1);
                        if (CX == 0) {
                            goto L_1076;
                        }
                        if ((sbyte)DL < 0) {
                            goto L_1096;
                        }
                        goto L_1082;
                    L_1076:
                        CheckExternalEvents(cs2, 0x1076);
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        AH = 0;
                        DL = AL;
                        if ((sbyte)AL < 0) {
                            goto L_1090;
                        }
                        CX = (ushort)(AX + 1);
                    L_1082:
                        BP -= CX;
                        if ((ushort)(BP + CX) >= CX) {
                            goto L_1074;
                        }
                        CX += BP;
                        SI += CX;
                        CX = (ushort)-BP;
                        goto L_10A0;
                    L_1074:
                        SI = Alu16.Add(SI, CX);
                        goto L_1076;
                    L_1090:
                        CX = (ushort)(0x0101 - AX);
                        SI++;
                    L_1096:
                        BP = Alu16.Sub(BP, CX);
                        if ((ushort)(BP + CX) >= CX) {
                            goto L_1076;
                        }
                        AH = 0;
                        CX = (ushort)-BP;
                    L_10A0:
                        DI -= CsGlobals.Word0E3D;
                        DI = Alu16.Add(DI, 0x0140);
                        BX = Alu16.Dec(BX);
                    } while (BX != 0);
                    return FarRet();
                }
            }
            else {
                AX = SsUInt16[BP];
                AX = Alu16.Sub(AX, DX);
                if (ZeroFlag || SignFlag != OverflowFlag) {
                    CsGlobals.Word0BBD = DI;
                    BP = DI;
                    (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x1123, () => unknown_1CFC_0B99_1DB59());
                    BX = CX;
                    DX = CsGlobals.Word0192;
                    return unknown_1CFC_0BC7_1DB87_Asm();
                }
                flagOperand_112E = CsGlobals.Word12BD;
                Alu16.Sub(AX, flagOperand_112E);
                if (AX < flagOperand_112E) {
                    BP = (ushort)((DI << 1) - AX);
                    CsGlobals.Word0E3D = BP;
                    CsGlobals.Word0E3B = AX;
                    DX = Alu16.Add(DX, AX);
                    (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x1149, () => unknown_1CFC_0B99_1DB59());
                    DX = CsGlobals.Word0192;
                    BX = CX;
                    CX = Alu16.Xor(CX, CX);
                    do {
                        CheckExternalEvents(cs2, 0x0E3F);
                        BP = CsGlobals.Word0E3B;
                        BP = Alu16.Shr(BP, 1);
                        Stack.Push16(FlagRegister16);
                        if (CX == 0) {
                            goto L_0E51;
                        }
                        if ((sbyte)DL < 0) {
                            goto L_0E7A;
                        }
                        goto L_0E5D;
                    L_0E51:
                        CheckExternalEvents(cs2, 0x0E51);
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        AH = 0;
                        DL = AL;
                        if ((sbyte)AL < 0) {
                            goto L_0E74;
                        }
                        CX = (ushort)(AX + 1);
                    L_0E5D:
                        BP -= CX;
                        if ((ushort)(BP + CX) >= CX) {
                            goto L_0E4F;
                        }
                        CX += BP;
                        SI += CX;
                        CX = (ushort)-BP;
                        BP = CsGlobals.Word0E3D;
                        FlagRegister16 = Stack.Pop16();
                        CheckExternalEvents(cs2, 0x0E6F);
                        if (!CarryFlag) {
                            goto L_0E9E;
                        }
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        goto L_0E8F;
                    L_0E4F:
                        SI = Alu16.Add(SI, CX);
                        goto L_0E51;
                    L_0E74:
                        CX = (ushort)(0x0101 - AX);
                        SI++;
                    L_0E7A:
                        BP = Alu16.Sub(BP, CX);
                        if ((ushort)(BP + CX) >= CX) {
                            goto L_0E51;
                        }
                        AH = 0;
                        CX = (ushort)-BP;
                        BP = CsGlobals.Word0E3D;
                        FlagRegister16 = Stack.Pop16();
                        CheckExternalEvents(cs2, 0x0E8A);
                        if (!CarryFlag) {
                            goto L_0E9E;
                        }
                        AL = UInt8[DS, SI - 1];
                    L_0E8F:
                        AL >>= 4;
                        if (AL != 0) {
                            AL += DH;
                            UInt8[ES, DI] = AL;
                        }
                        DI++;
                        CX--;
                        BP = Alu16.Dec(BP);
                        if (BP == 0) {
                            goto L_0ED9;
                        }
                    L_0E9E:
                        BP = Alu16.Shr(BP, 1);
                        if (CX == 0) {
                            goto L_0EA9;
                        }
                        if ((sbyte)DL >= 0) {
                            goto L_0EB5;
                        }
                        goto L_0EFC;
                    L_0EA9:
                        CheckExternalEvents(cs2, 0x0EA9);
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        AH = 0;
                        DL = AL;
                        if ((sbyte)AL < 0) {
                            goto L_0EF6;
                        }
                        CX = (ushort)(AX + 1);
                    L_0EB5:
                        BP = Alu16.Sub(BP, CX);
                        if ((ushort)(BP + CX) < CX) {
                            CX = Alu16.Add(CX, BP);
                            if (CX == 0) {
                                goto L_0ED5;
                            }
                        }
                        while (true) {
                            CheckExternalEvents(cs2, 0x0EBD);
                            AL = UInt8[DS, SI];
                            SI += (ushort)(DirectionFlag ? -1 : 1);
                            AX = (ushort)((byte)(AL & 0x0F) | AL << 8);
                            if (AL == 0) {
                                DI++;
                                CarryFlag = (AH & 1) != 0;
                                AH >>= 1;
                                if (AH == 0) {
                                    goto L_0EF1;
                                }
                            }
                            else {
                                AL += DH;
                                UInt8[ES, DI] = AL;
                                DI += (ushort)(DirectionFlag ? -1 : 1);
                                AH >>= 1;
                            }
                            CarryFlag = (AH & 4) != 0;
                            AH >>= 3;
                            if (AH == 0) {
                                goto L_0EF1;
                            }
                            AL = AH;
                            AL = Alu8.Add(AL, DH);
                            UInt8[ES, DI] = AL;
                            DI += (ushort)(DirectionFlag ? -1 : 1);
                            CX--;
                            if (CX != 0) {
                                continue;
                            }
                            else {
                                goto L_0ED5;
                            }
                        L_0EF1:
                            DI = Alu16.Inc(DI);
                            CX--;
                            if (CX == 0) {
                                break;
                            }
                        }
                    L_0ED5:
                        BP = Alu16.Or(BP, BP);
                        if ((short)BP >= 0) {
                            goto L_0EA9;
                        }
                        else {
                            goto L_0ED9;
                        }
                    L_0EF6:
                        CX = (ushort)(0x0101 - AX);
                        SI++;
                    L_0EFC:
                        BP -= CX;
                        if ((ushort)(BP + CX) < CX) {
                            CX += BP;
                            if (CX == 0) {
                                goto L_0F1F;
                            }
                        }
                        AL = UInt8[DS, SI - 1];
                        AX <<= 1;
                        if (AX == 0) {
                            CX <<= 1;
                            DI += CX;
                        }
                        else {
                            AX <<= 3;
                            AL >>= 1;
                            if (AL == 0) {
                                AL = AH;
                                AL = Alu8.Add(AL, DH);
                                do {
                                    CheckExternalEvents(cs2, 0x0F2F);
                                    DI = Alu16.Inc(DI);
                                    UInt8[ES, DI] = AL;
                                    DI += (ushort)(DirectionFlag ? -1 : 1);
                                    CX--;
                                } while (CX != 0);
                            }
                            else {
                                AL = (byte)((AL >> 3) + DH);
                                AH = Alu8.Or(AH, AH);
                                if (AH == 0) {
                                    goto L_0F35;
                                }
                                AH += DH;
                                while (CX != 0) {
                                    UInt16[ES, DI] = AX;
                                    DI += (ushort)(DirectionFlag ? -2 : 2);
                                    CX--;
                                }
                                goto L_0F1F;
                            L_0F35:
                                do {
                                    CheckExternalEvents(cs2, 0x0F35);
                                    UInt8[ES, DI] = AL;
                                    DI += (ushort)(DirectionFlag ? -1 : 1);
                                    DI = Alu16.Inc(DI);
                                    CX--;
                                } while (CX != 0);
                            }
                        }
                    L_0F1F:
                        BP = Alu16.Or(BP, BP);
                        if ((short)BP < 0) {
                            goto L_0ED9;
                        }
                        goto L_0EA9;
                    L_0ED9:
                        CX = (ushort)-BP;
                        DI -= CsGlobals.Word0E3D;
                        DI = Alu16.Add(DI, 0x0140);
                        BX = Alu16.Dec(BX);
                    } while (BX != 0);
                    return FarRet();
                }
            }
            return FarRet();
        }
        byte1 = UInt8[DS, SI - 1];
        CsGlobals.Byte0193 = byte1;
        CsGlobals.Word12BD = DI;
        DI = (ushort)((ushort)(DI + 3) >> 2 << 1);
        AX = SsUInt16[BP + 2];
        AX = Alu16.Sub(AX, BX);
        if (!ZeroFlag && SignFlag == OverflowFlag) {
            CX = Alu16.Sub(CX, AX);
            if (CarryFlag || ZeroFlag) {
                return FarRet();
            }
            BX = Alu16.Add(BX, AX);
            do {
                CheckExternalEvents(cs2, 0x11B2);
                SI = Alu16.Add(SI, DI);
                AX = Alu16.Dec(AX);
            } while (AX != 0);
        }
        AX = (ushort)(BX + CX);
        AX = Alu16.Sub(AX, SsUInt16[BP + 6]);
        if (!CarryFlag && !ZeroFlag) {
            CX = Alu16.Sub(CX, AX);
            if (CarryFlag || ZeroFlag) {
                return FarRet();
            }
        }
        AX = (ushort)(DX + CsGlobals.Word12BD);
        AX = Alu16.Sub(AX, SsUInt16[BP + 4]);
        if (!ZeroFlag && SignFlag == OverflowFlag) {
            CsGlobals.Word12BD = Alu16.Sub(CsGlobals.Word12BD, AX);
            if (!ZeroFlag && SignFlag == OverflowFlag) {
                AX = SsUInt16[BP];
                AX = Alu16.Sub(AX, DX);
                if (ZeroFlag || SignFlag != OverflowFlag) {
                    word1 = CsGlobals.Word12BD;
                    CsGlobals.Word13B6 = word1;
                    AX = (ushort)((ushort)(word1 + 3) >> 1);
                    AL &= 0xFE;
                    DI = Alu16.Sub(DI, AX);
                    AX = DI;
                    CsGlobals.Byte13B4 = AL;
                    (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x1257, () => unknown_1CFC_0B99_1DB59());
                    DX = CsGlobals.Word0192;
                    while (true) {
                        CheckExternalEvents(cs2, 0x13B5);
                        BP = UInt16[0x0001E376];
                        Stack.Push16(DI);
                        BP = Alu16.Add(BP, DI);
                        do {
                            CheckExternalEvents(cs2, 0x13BB);
                            AX = UInt16[DS, SI];
                            SI += (ushort)(DirectionFlag ? -2 : 2);
                            BL = AL;
                            AL &= DL;
                            if (AL == 0) {
                                goto L_13FA;
                            }
                            AL += DH;
                            UInt8[ES, DI] = AL;
                            DI += (ushort)(DirectionFlag ? -1 : 1);
                            if (DI >= BP) {
                                break;
                            }
                            BL >>= 4;
                            if (BL == 0) {
                                goto L_1408;
                            }
                            AL = BL;
                            goto L_13D0;
                        L_13FA:
                            DI++;
                            if (DI >= BP) {
                                break;
                            }
                            AL |= BL;
                            if (AL == 0) {
                                goto L_1408;
                            }
                            AL >>= 4;
                        L_13D0:
                            AL += DH;
                            UInt8[ES, DI] = AL;
                            DI += (ushort)(DirectionFlag ? -1 : 1);
                            if (DI >= BP) {
                                break;
                            }
                            AL = AH;
                            goto L_13D9;
                        L_1408:
                            DI++;
                            if (DI >= BP) {
                                break;
                            }
                            AL = AH;
                            if (AL != 0) {
                                goto L_13D9;
                            }
                            DI += 2;
                            goto L_13EE;
                        L_13D9:
                            AL &= DL;
                            if (AL == 0) {
                                goto L_1418;
                            }
                            AL += DH;
                            UInt8[ES, DI] = AL;
                            DI += (ushort)(DirectionFlag ? -1 : 1);
                            if (DI >= BP) {
                                break;
                            }
                            AH >>= 4;
                            ZeroFlag = AH == 0;
                            goto L_13E7;
                        L_1418:
                            DI++;
                            if (DI >= BP) {
                                break;
                            }
                            AH >>= 4;
                            ZeroFlag = AH == 0;
                            if (AH == 0) {
                                goto L_1422;
                            }
                        L_13E7:
                            if (ZeroFlag) {
                                goto L_1422;
                            }
                            AL = (byte)(AH + DH);
                            UInt8[ES, DI] = AL;
                            DI += (ushort)(DirectionFlag ? -1 : 1);
                            goto L_13EE;
                        L_1422:
                            DI++;
                        L_13EE:
                            Alu16.Sub(DI, BP);
                        } while (DI < BP);
                        DI = Stack.Pop16();
                        DI = Alu16.Add(DI, 0x0140);
                        CX--;
                        if (CX == 0) {
                            break;
                        }
                        SI = Alu16.Add(SI, (ushort)(short)Int8[0x0001E374]);
                    }
                    return FarRet();
                }
                CsGlobals.Word12BD = Alu16.Sub(CsGlobals.Word12BD, AX);
                if (ZeroFlag || SignFlag != OverflowFlag) {
                    return FarRet();
                }
                Stack.Push16(CX);
                word2 = (ushort)(AX >> 1);
                SI += word2;
                Stack.Push16(SI);
                DX += AX;
                index = (ushort)((AX & 3) << 1);
                SI = UInt16[CS, index + 0x12B4];
                AX = (ushort)((ushort)(AX + CsGlobals.Word12BD + 3) >> 1);
                AL &= 0xFE;
                DI -= AX;
                AX = DI;
                AX = Alu16.Add(AX, word2);
                UInt8[CS, SI + 2] = AL;
                AX = CsGlobals.Word12BD;
                UInt16[CS, SI + 4] = AX;
                CX = word2;
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x129D, () => unknown_1CFC_0B99_1DB59());
                BP = SI;
                SI = Stack.Pop16();
                CX = Stack.Pop16();
                AX = (ushort)(BP - 0x146C);
                CsGlobals.Byte146B = AL;
                DX = CsGlobals.Word0192;
                BP = Alu16.Add(BP, 3);
                switch (BP) {
                    case 0x149B:
                        goto L_149B;
                    case 0x14AE:
                        goto L_14AE;
                    case 0x14BC:
                        break;
                    default:
                        throw FailAsUntested($"Untested near jump target 0x{BP:X4} at 1CFC:12B2");
                }
            L_14BC:
                CheckExternalEvents(cs2, 0x14BC);
                BP = UInt16[0x0001E47D];
                Stack.Push16(DI);
                BP += DI;
                AX = UInt16[DS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                AL = Alu8.And(AL, 0xF0);
                if (AL == 0) {
                    goto L_147B;
                }
                AL >>= 4;
                goto L_1443;
            L_147B:
                CheckExternalEvents(cs2, 0x147B);
                DI++;
                Alu16.Sub(DI, BP);
                if (DI >= BP) {
                    goto L_1465;
                }
                AL = AH;
                AL = Alu8.Or(AL, AL);
                if (AL != 0) {
                    goto L_144C;
                }
                VerifySpeculativeRunOrFail(cs2, 0x1486, SpeculativeRun_1486);
                DI += 2;
                goto L_1461;
            L_1465:
                CheckExternalEvents(cs2, 0x1465);
                DI = Stack.Pop16();
                DI = Alu16.Add(DI, 0x0140);
                if (SelectorSignatureMatches(cs2, 0x146A, Signature_146A_loop_19861)) {
                    CX--;
                    if (CX == 0) {
                        return FarRet();
                    }
                    SI += (ushort)(short)Int8[0x0001E45A];
                }
                else {
                    if (SelectorSignatureMatches(cs2, 0x146A, Signature_146A_loop_19883)) {
                        CX--;
                        if (CX == 0) {
                            return FarRet();
                        }
                        SI += 3;
                        goto L_14AE;
                    }
                    else {
                        if (!SelectorSignatureMatches(cs2, 0x146A, Signature_146A_loop_19705)) {
                            throw FailAsUntested("Untested code variant at 1CFC:146A");
                        }
                        CX--;
                        if (CX == 0) {
                            return FarRet();
                        }
                        SI = Alu16.Add(SI, 2);
                        goto L_14BC;
                    }
                }
            L_149B:
                BP = UInt16[0x0001E45C];
                Stack.Push16(DI);
                BP += DI;
                AL = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                if (AL <= DL) {
                    goto L_1495;
                }
                AL >>= 4;
                goto L_145E;
            L_14AE:
                BP = UInt16[0x0001E46F];
                Stack.Push16(DI);
                BP = Alu16.Add(BP, DI);
                AL = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                AH = AL;
            L_144C:
                CheckExternalEvents(cs2, 0x144C);
                AL &= DL;
                if (AL == 0) {
                    goto L_148B;
                }
                AL += DH;
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                Alu16.Sub(DI, BP);
                if (DI >= BP) {
                    goto L_1465;
                }
                AH >>= 4;
                ZeroFlag = AH == 0;
                goto L_145A;
            L_148B:
                DI++;
                Alu16.Sub(DI, BP);
                if (DI >= BP) {
                    goto L_1465;
                }
                AH >>= 4;
                ZeroFlag = AH == 0;
                if (AH != 0) {
                    goto L_1495;
                }
            L_145A:
                if (ZeroFlag) {
                    goto L_1495;
                }
                AL = AH;
            L_145E:
                AL += DH;
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                goto L_1461;
            L_1495:
                DI++;
            L_1461:
                Alu16.Sub(DI, BP);
                if (DI < BP) {
                    AX = UInt16[DS, SI];
                    SI += (ushort)(DirectionFlag ? -2 : 2);
                    BL = AL;
                    AL &= DL;
                    if (AL == 0) {
                        goto L_146D;
                    }
                    AL += DH;
                    UInt8[ES, DI] = AL;
                    DI += (ushort)(DirectionFlag ? -1 : 1);
                    Alu16.Sub(DI, BP);
                    if (DI >= BP) {
                        goto L_1465;
                    }
                    BL = Alu8.Shr(BL, 4);
                    if (BL == 0) {
                        goto L_147B;
                    }
                    AL = BL;
                    goto L_1443;
                L_146D:
                    DI++;
                    Alu16.Sub(DI, BP);
                    if (DI >= BP) {
                        goto L_1465;
                    }
                    AL = Alu8.Or(AL, BL);
                    if (AL == 0) {
                        goto L_147B;
                    }
                    VerifySpeculativeRunOrFail(cs2, 0x1476, SpeculativeRun_1476);
                    AL >>= 4;
                    goto L_1443;
                }
                goto L_1465;
            L_1443:
                AL += DH;
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                Alu16.Sub(DI, BP);
                if (DI >= BP) {
                    goto L_1465;
                }
                AL = AH;
                goto L_144C;
            }
        }
        else {
            AX = SsUInt16[BP];
            AX = Alu16.Sub(AX, DX);
            if (ZeroFlag || SignFlag != OverflowFlag) {
                AX = DI;
                AX = Alu16.Shr(AX, 1);
                CsGlobals.Word12BD = AX;
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x11E2, () => unknown_1CFC_0B99_1DB59());
                DX = CsGlobals.Word0192;
                return unknown_1CFC_12BC_1E27C_Asm();
            }
            CsGlobals.Word12BD = Alu16.Sub(CsGlobals.Word12BD, AX);
            if (ZeroFlag || SignFlag != OverflowFlag) {
                return FarRet();
            }
            Stack.Push16(SI);
            DX += AX;
            index = (ushort)((AX & 3) << 1);
            SI = UInt16[CS, index + 0x1227];
            DI >>= 1;
            AX >>= 1;
            UInt8[CS, SI + 2] = AL;
            AX >>= 1;
            DI = Alu16.Sub(DI, AX);
            UInt16[CS, SI + 4] = DI;
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x1214, () => unknown_1CFC_0B99_1DB59());
            BP = SI;
            SI = Stack.Pop16();
            AX = BP;
            AX = Alu16.Sub(AX, 0x1357);
            CsGlobals.Byte1356 = AL;
            DX = CsGlobals.Word0192;
            switch (BP) {
                case 0x131F:
                    goto L_131F;
                case 0x1384:
                    goto L_1384;
                case 0x1395:
                    goto L_1395;
                case 0x13A1:
                    break;
                default:
                    throw FailAsUntested($"Untested near jump target 0x{BP:X4} at 1CFC:1225");
            }
        L_13A1:
            CheckExternalEvents(cs2, 0x13A1);
            SI += (ushort)(short)Int8[0x0001E363];
            BP = UInt16[0x0001E365];
            Stack.Push16(DI);
            AX = UInt16[DS, SI];
            SI += (ushort)(DirectionFlag ? -2 : 2);
            AL = Alu8.And(AL, 0xF0);
            if (AL == 0) {
                goto L_1362;
            }
            AL >>= 4;
            goto L_1337;
        L_1362:
            CheckExternalEvents(cs2, 0x1362);
            DI++;
            AL = AH;
            AL = Alu8.Or(AL, AL);
            if (AL == 0) {
                goto L_1369;
            }
        L_133C:
            CheckExternalEvents(cs2, 0x133C);
            AL &= DL;
            if (AL == 0) {
                CarryFlag = (AH & 8) != 0;
                AH >>= 4;
                if (AH == 0) {
                    goto L_1369;
                }
                DI++;
                ZeroFlag = DI == 0;
            }
            else {
                AL += DH;
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                AH = Alu8.Shr(AH, 4);
            }
            if (ZeroFlag) {
                goto L_137E;
            }
            AL = AH;
            goto L_134A;
        L_1369:
            DI = Alu16.Add(DI, 2);
            BP = Alu16.Dec(BP);
            if (BP != 0) {
                goto L_1326;
            }
        L_136F:
            CheckExternalEvents(cs2, 0x136F);
            DI = Stack.Pop16();
            DI = Alu16.Add(DI, 0x0140);
        L_1355_18449:
            CheckExternalEvents(cs2, 0x1355);
            if (SelectorSignatureMatches(cs2, 0x1355, Signature_1355_loop_19600)) {
                CX--;
                if (CX != 0) {
                    goto L_1384;
                }
            }
            else {
                if (SelectorSignatureMatches(cs2, 0x1355, Signature_1355_loop_19628)) {
                    CX--;
                    if (CX != 0) {
                        goto L_1395;
                    }
                }
                else {
                    if (SelectorSignatureMatches(cs2, 0x1355, Signature_1355_loop_18445)) {
                        CX--;
                        if (CX != 0) {
                            goto L_13A1;
                        }
                    }
                    else {
                        if (!SelectorSignatureMatches(cs2, 0x1355, Signature_1355_loop_18360)) {
                            throw FailAsUntested("Untested code variant at 1CFC:1355");
                        }
                        CX--;
                        if (CX != 0) {
                            goto L_131F;
                        }
                    }
                }
            }
            return FarRet();
        L_131F:
            SI += (ushort)(short)Int8[0x0001E2E1];
            BP = UInt16[0x0001E2E3];
            Stack.Push16(DI);
            goto L_1326;
        L_1384:
            SI += (ushort)(short)Int8[0x0001E346];
            BP = UInt16[0x0001E348];
            Stack.Push16(DI);
            AL = UInt8[DS, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            Alu8.Sub(AL, DL);
            if (AL <= DL) {
                goto L_137E;
            }
            AL >>= 4;
        L_134A:
            AL += DH;
            UInt8[ES, DI] = AL;
            DI += (ushort)(DirectionFlag ? -1 : 1);
            BP--;
            if (BP != 0) {
                goto L_1326;
            }
            VerifySpeculativeRunOrFail(cs2, 0x1350, SpeculativeRun_1350);
            DI = Stack.Pop16();
            DI = Alu16.Add(DI, 0x0140);
            goto L_1355_18449;
        L_137E:
            DI++;
            BP = Alu16.Dec(BP);
            if (BP != 0) {
                goto L_1326;
            }
            goto L_136F;
        L_1395:
            SI = Alu16.Add(SI, (ushort)(short)Int8[0x0001E357]);
            BP = UInt16[0x0001E359];
            Stack.Push16(DI);
            AL = UInt8[DS, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            AH = AL;
            goto L_133C;
        L_1326:
            AX = UInt16[DS, SI];
            SI += (ushort)(DirectionFlag ? -2 : 2);
            BL = AL;
            AL &= DL;
            if (AL == 0) {
                goto L_1358;
            }
            AL = Alu8.Add(AL, DH);
            UInt8[ES, DI] = AL;
            DI += (ushort)(DirectionFlag ? -1 : 1);
            BL = Alu8.Shr(BL, 4);
            if (BL == 0) {
                goto L_1362;
            }
            AL = BL;
            goto L_1337;
        L_1358:
            DI++;
            AL = Alu8.Or(AL, BL);
            if (AL == 0) {
                goto L_1362;
            }
            VerifySpeculativeRunOrFail(cs2, 0x135D, SpeculativeRun_135D);
            AL >>= 4;
        L_1337:
            AL = Alu8.Add(AL, DH);
            UInt8[ES, DI] = AL;
            DI += (ushort)(DirectionFlag ? -1 : 1);
            AL = AH;
            goto L_133C;
        }
        return FarRet();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_1CFC_0118_1D0D8() {
        ushort index = 0;
        ushort count = 0;
        CheckExternalEvents(cs2, 0x0118);
        Stack.Save(AX, CX, DI);
        index = 0;
        AX = Alu16.Xor(AX, AX);
        for (count = 0x7D00; count != 0; count--) {
            UInt16[ES, index] = AX;
            index += (ushort)(DirectionFlag ? -2 : 2);
        }
        (DI, CX, AX) = Stack.Restore3();
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0118_1D0D8_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_0118_1D0D8();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, EBP, SI, ES, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_011B_1D0DB() {
        CheckExternalEvents(cs2, 0x011B);
        AX = Alu16.Xor(AX, AX);
        return unknown_1CFC_15B4_1E574_Asm();
    }

    /// <summary>Inputs: AL, ECX, EDX, EBP, SI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_011E_1D0DE() {
        CheckExternalEvents(cs2, 0x011E);
        return unknown_1CFC_15B4_1E574_Asm();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12, bool result13) unknown_1CFC_0121_1D0E1() {
        CheckExternalEvents(cs2, 0x0121);
        return unknown_1CFC_1759_1E719();
    }

    public virtual Action unknown_1CFC_0121_1D0E1_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_0121_1D0E1();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, BX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_0124_1D0E4() {
        CheckExternalEvents(cs2, 0x0124);
        return unknown_1CFC_176A_1E72A_Asm();
    }

    /// <summary>Inputs: EAX, ECX, EDX, BX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12, bool result13) unknown_1CFC_012A_1D0EA() {
        CheckExternalEvents(cs2, 0x012A);
        return unknown_1CFC_176A_1E72A();
    }

    public virtual Action unknown_1CFC_012A_1D0EA_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_012A_1D0EA();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_012D_1D0ED() {
        CheckExternalEvents(cs2, 0x012D);
        return unknown_1CFC_1759_1E719_Asm();
    }

    /// <summary>Inputs: EAX, ECX, EDX, BX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12, bool result13) unknown_1CFC_0130_1D0F0() {
        CheckExternalEvents(cs2, 0x0130);
        return unknown_1CFC_176A_1E72A();
    }

    public virtual Action unknown_1CFC_0130_1D0F0_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_0130_1D0F0();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, DX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBX, EBP, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_0133_1D0F3() {
        CheckExternalEvents(cs2, 0x0133);
        return unknown_1CFC_1804_1E7C4_Asm();
    }

    /// <summary>Inputs: EAX, ECX, DX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_1CFC_0136_1D0F6() {
        CheckExternalEvents(cs2, 0x0136);
        return unknown_1CFC_1804_1E7C4();
    }

    public virtual Action unknown_1CFC_0136_1D0F6_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag) = unknown_1CFC_0136_1D0F6();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, DX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: ES. Changes: all.</summary>
    public virtual ushort unknown_1CFC_0139_1D0F9() {
        CheckExternalEvents(cs2, 0x0139);
        CsGlobals.Word018F = BP;
        CsGlobals.Byte0191 = AL;
        Stack.Push16(AX);
        Stack.Push16(BX);
        Stack.Push16(CX);
        Stack.Push16(DX);
        Stack.Push16(DI);
        CsGlobals.Word018B = DX;
        CsGlobals.Word018D = BX;
        DX -= DI;
        BX = (ushort)-(BX - CX);
        DX = Alu16.Sub(0, DX);
        CarryFlag = DX != 0;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x1663, () => unknown_1CFC_16D4_1E694());
        BP = CsGlobals.Word018F;
        (DI, DX, CX, BX, AX) = Stack.Restore5();
        FarReturn();
        return ES;
    }

    public virtual Action unknown_1CFC_0139_1D0F9_Asm() {
        ES = unknown_1CFC_0139_1D0F9();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_1CFC_013C_1D0FC() {
        CheckExternalEvents(cs2, 0x013C);
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_013C_1D0FC_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_013C_1D0FC();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_0151_1D111() {
        ushort index = 0;
        ushort count = 0;
        ushort index2 = 0;
        ushort count2 = 0;
        ushort index3 = 0;
        ushort index4 = 0;
        ushort count3 = 0;
        ushort index5 = 0;
        ushort index6 = 0;
        ushort count4 = 0;
        ushort count5 = 0;
        ushort index7;
        ushort flagOperand_2BB1 = 0;
        CheckExternalEvents(cs2, 0x0151);
        CsGlobals.Word230F = 8;
        CsGlobals.Word2311 = 1;
        CsGlobals.Word2097 = SI;
        CsGlobals.Word2099 = DS;
        CsGlobals.Word209B = ES;
        CX = 0x0098;
        AX = Alu16.And(AX, 0x00FE);
        while (true) {
            CheckExternalEvents(cs2, 0x216C);
            Alu16.Sub(AX, 0x003E);
            if (AX < 0x003E) {
                break;
            }
            VerifySpeculativeRunOrFail(cs2, 0x2171, SpeculativeRun_2171);
            AX = Alu16.Sub(AX, 0x003E);
        }
        BX = AX;
        switch (UInt16[CS, BX + 0x210B]) {
            case 0x218A:
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs2, 0x218D, () => unknown_1CFC_0A1E_1D9DE());
                AX = 0;
                index = 0x01B3;
                for (count = 0x0101; count != 0; count--) {
                    UInt8[ES, index] = AL;
                    index += (ushort)(DirectionFlag ? -1 : 1);
                }
                index2 = 0x05B4;
                DX = 0x05B4;
                for (count2 = 0x0180; count2 != 0; count2--) {
                    UInt16[ES, index2] = AX;
                    index2 += (ushort)(DirectionFlag ? -2 : 2);
                }
                BX = Alu16.Xor(BX, BX);
                CX = 0x0100;
                DI = index2;
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, _, _, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0x21A9, () => unknown_1CFC_0AE8_1DAA8());
                CX = 0x0060;
                DX = 0x0140;
                break;
            case 0x2212:
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0x2215, () => unknown_1CFC_0A1E_1D9DE());
                DX = 0x0220;
                AX = 0x0040;
                (EAX, ECX, EDX, EBX, EBP, SI, EDI, FS, GS, DirectionFlag) = NearCall(cs2, 0x221E, () => unknown_1CFC_2245_1F205());
                DS = CsGlobals.Word2099;
                ES = CsGlobals.Word209B;
                Stack.Push16(CS);
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, _, FS, GS, _, _, DirectionFlag) = NearCall(cs2, 0x222C, () => unknown_1CFC_1759_1E719());
                Stack.Push16(CS);
                Stack.Push16(CS);
                DS = Stack.Pop16();
                ES = Stack.Pop16();
                index3 = 0x05B4;
                DX = 0x05B4;
                index4 = 0x02B4;
                for (count3 = 0x0180; count3 != 0; count3--) {
                    UInt16[ES, index3] = UInt16[DS, index4];
                    index4 += (ushort)(DirectionFlag ? -2 : 2);
                    index3 += (ushort)(DirectionFlag ? -2 : 2);
                }
                BX = Alu16.Xor(BX, BX);
                CX = 0x0060;
                DI = index3;
                SI = index4;
                return unknown_1CFC_0A98_1DA58();
            case 0x2290:
                Stack.Push16(CS);
                Stack.Push16(CS);
                DS = Stack.Pop16();
                ES = Stack.Pop16();
                SI = 0x05B4;
                DI = 0x02B4;
                CX = 0x0180;
                do {
                    CheckExternalEvents(cs2, 0x229D);
                    AX = UInt16[DS, DI];
                    ushort temp_229F = AX;
                    AX = UInt16[DS, SI];
                    UInt16[DS, SI] = temp_229F;
                    UInt16[ES, DI] = AX;
                    DI += (ushort)(DirectionFlag ? -2 : 2);
                    SI = Alu16.Add(SI, 2);
                    CX--;
                } while (CX != 0);
                AX = 0x00FF;
                DX = 0x0140;
                (EAX, ECX, EDX, EBX, EBP, SI, EDI, FS, GS, DirectionFlag) = NearCall(cs2, 0x22B0, () => unknown_1CFC_2245_1F205());
                CX = 0x02FD;
                DX = 0x0140;
                break;
            case 0x22B9:
                Stack.Push16(CS);
                NearCall(cs2, 0x22BD, unknown_1CFC_0A98_1DA58Entry);
                index5 = CsGlobals.Word0198;
                index6 = index5;
                for (count4 = 0x2F80; count4 != 0; count4--) {
                    UInt32[ES, index5] = UInt32[DS, index6];
                    index6 += (ushort)(DirectionFlag ? -4 : 4);
                    index5 += (ushort)(DirectionFlag ? -4 : 4);
                }
                DI = index5;
                SI = index6;
                CX = count4;
                return FarRet();
            case 0x2B41:
                BX = 0xFEC0;
                NearCall(cs2, 0x2B47, unknown_1CFC_20F8_1F0B8Entry);
                CsGlobals.Word209D = 0;
                Stack.Push16(BX);
                DX = Alu16.Xor(DX, DX);
                BX = CX;
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x2B56, () => unknown_1CFC_0B99_1DB59());
                BX = Stack.Pop16();
                SI = DI;
                DX = DI;
                (ECX, EDX, EBX, EBP, SI, EDI, ES, FS, GS, DirectionFlag) = NearCall(cs2, 0x2B5E, () => unknown_1CFC_20EA_1F0AA());
                CX = SsUInt16[BP];
                do {
                    CheckExternalEvents(cs2, 0x2B61);
                    Stack.Push16(CX);
                    Stack.Push16(SI);
                    DI = CsGlobals.Word0198;
                    count5 = (ushort)(DX - SI);
                    if (count5 != 0) {
                        count5 >>= 1;
                        DS = CsGlobals.Word2097;
                        while (count5 != 0) {
                            UInt16[ES, DI] = UInt16[DS, SI];
                            SI += (ushort)(DirectionFlag ? -2 : 2);
                            DI += (ushort)(DirectionFlag ? -2 : 2);
                            count5--;
                        }
                    }
                    CX = (ushort)(DX - DI);
                    if (CX != 0) {
                        DS = CsGlobals.Word2099;
                        SI = CsGlobals.Word0198;
                        CX >>= 1;
                        while (CX != 0) {
                            UInt16[ES, DI] = UInt16[DS, SI];
                            SI += (ushort)(DirectionFlag ? -2 : 2);
                            DI += (ushort)(DirectionFlag ? -2 : 2);
                            CX--;
                        }
                    }
                    SI = Stack.Pop16();
                    CX = Stack.Pop16();
                    CsGlobals.Word209D = Alu16.Inc(CsGlobals.Word209D);
                    AX = CsGlobals.Word209D;
                    AH = 6;
                    AX = Alu8.Mul(AL, 6);
                    do {
                        CheckExternalEvents(cs2, 0x2B9A);
                        BX = (ushort)(SsUInt16[BP] - CX);
                        Alu16.Sub(BX, AX);
                    } while (BX < AX);
                    BX = 0xFEC0;
                    if (!ZeroFlag) {
                        BX = 0xFD80;
                        CsGlobals.Word209D += 1;
                    }
                    SI += BX;
                    flagOperand_2BB1 = CsGlobals.Word0198;
                    Alu16.Sub(SI, flagOperand_2BB1);
                    if (SI < flagOperand_2BB1) {
                        break;
                    }
                    Alu16.Sub(SI, DX);
                } while (SI < DX);
                return FarRet();
            case 0x2BC0:
                BX = SsUInt16[BP];
                SI = 0x2DD4;
                CX >>= 1;
                CX = Alu16.Shr(CX, 1);
                while (true) {
                    CheckExternalEvents(cs2, 0x2BCA);
                    AX = UInt16[CS, SI];
                    SI += (ushort)(DirectionFlag ? -2 : 2);
                    AX = Alu16.Or(AX, AX);
                    if ((short)AX < 0) {
                        break;
                    }
                    Stack.Push16(CX);
                    Stack.Push16(SI);
                    AX += CsGlobals.Word0198;
                    DI = AX;
                    AX = Alu16.Xor(AX, AX);
                    do {
                        CheckExternalEvents(cs2, 0x2BDB);
                        Stack.Push16(DI);
                        DX = 0x0050;
                        do {
                            CheckExternalEvents(cs2, 0x2BDF);
                            UInt8[ES, DI] = AL;
                            DI += (ushort)(DirectionFlag ? -1 : 1);
                            DI = Alu16.Add(DI, 3);
                            DX = Alu16.Dec(DX);
                        } while (DX != 0);
                        DI = Stack.Pop16();
                        DI = Alu16.Add(DI, 0x0500);
                        CX--;
                    } while (CX != 0);
                    NearCall(cs2, 0x2BF0, unknown_1CFC_20D4_1F094Entry);
                    (SI, CX) = Stack.Restore2();
                }
                Stack.Push16(CS);
                NearCall(cs2, 0x2BF8, unknown_1CFC_0A98_1DA58Entry);
                BX = SsUInt16[BP];
                SI = 0x2DD4;
                while (true) {
                    CheckExternalEvents(cs2, 0x2BFE);
                    AX = UInt16[CS, SI];
                    SI += (ushort)(DirectionFlag ? -2 : 2);
                    AX = Alu16.Or(AX, AX);
                    if ((short)AX < 0) {
                        break;
                    }
                    Stack.Push16(CX);
                    Stack.Push16(SI);
                    AX = Alu16.Add(AX, CsGlobals.Word0198);
                    DI = AX;
                    do {
                        CheckExternalEvents(cs2, 0x2C0D);
                        Stack.Push16(DI);
                        DX = 0x0050;
                        do {
                            CheckExternalEvents(cs2, 0x2C11);
                            index7 = DI;
                            UInt8[ES, DI] = UInt8[DS, index7];
                            SI = (ushort)(index7 + (ushort)(DirectionFlag ? -1 : 1));
                            DI += (ushort)(DirectionFlag ? -1 : 1);
                            DI = Alu16.Add(DI, 3);
                            DX = Alu16.Dec(DX);
                        } while (DX != 0);
                        DI = Stack.Pop16();
                        DI = Alu16.Add(DI, 0x0500);
                        CX--;
                    } while (CX != 0);
                    NearCall(cs2, 0x2C24, unknown_1CFC_20D4_1F094Entry);
                    (SI, CX) = Stack.Restore2();
                }
                return FarRet();
            case 0x2D6E:
                NearCall(cs2, 0x2D71, unknown_1CFC_2E2E_1FDEEEntry);
                NearCall(cs2, 0x2D74, unknown_1CFC_2E2E_1FDEEEntry);
                NearCall(cs2, 0x2D77, unknown_1CFC_2E2E_1FDEEEntry);
                NearCall(cs2, 0x2D7A, unknown_1CFC_2DF6_1FDB6Entry);
                NearCall(cs2, 0x2D7D, unknown_1CFC_2DF6_1FDB6Entry);
                NearCall(cs2, 0x2D80, unknown_1CFC_2DBE_1FD7EEntry);
                NearCall(cs2, 0x2D83, unknown_1CFC_2DBE_1FD7EEntry);
                return FarRet();
            case 0x30D8:
                NearCall(cs2, 0x30DB, unknown_1CFC_20F8_1F0B8Entry);
                DS = CsGlobals.Word2097;
                AX = CsGlobals.Word0198;
                CsGlobals.Word30C0 = AX;
                DL = Alu8.Or(DL, DL);
                CX = 0x0101;
                if ((sbyte)DL >= 0) {
                    CX = 0xFF11;
                }
                do {
                    CheckExternalEvents(cs2, 0x30F2);
                    Stack.Push16(SsUInt16[BP]);
                    Stack.Push16(CX);
                    Stack.Push16(BP);
                    AuxiliaryFlag = false;
                    CH = 0;
                    BX = CX;
                    BX = Alu16.Shl(BX, 1);
                    AX = UInt16[CS, BX + 0x3098];
                    NearCall(cs2, 0x3105, unknown_1CFC_3115_200D5Entry);
                    BP = Stack.Pop16();
                    CX = Stack.Pop16();
                    BX = Stack.Pop16();
                    NearCall(cs2, 0x310B, unknown_1CFC_209F_1F05FEntry);
                    CL = Alu8.Add(CL, CH);
                    if (CL == 0) {
                        break;
                    }
                    Alu8.Sub(CL, 0x11);
                } while (CL < 0x11);
                return FarRet();
            default:
                throw FailAsUntested($"Untested near jump target 0x{UInt16[CS, BX + 0x210B]:X4} at 1CFC:2178");
        }
        DS = CsGlobals.Word2099;
        ES = CsGlobals.Word209B;
        Stack.Push16(CS);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, _, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0x21BD, () => unknown_1CFC_1759_1E719());
        Stack.Push16(CS);
        Stack.Push16(CS);
        DS = Stack.Pop16();
        ES = Stack.Pop16();
        do {
            CheckExternalEvents(cs2, 0x21C1);
            BX = Alu16.Xor(BX, BX);
            do {
                CheckExternalEvents(cs2, 0x21C3);
                Stack.Push16(BX);
                Stack.Push16(CX);
                Stack.Push16(DX);
                Stack.Push16(SsUInt16[BP]);
                DI = Alu16.Add(0x05B4, BX);
                SI = (ushort)(DI - 0x0300);
                Stack.Push16(BX);
                Stack.Push16(CX);
                Stack.Push16(DI);
                do {
                    CheckExternalEvents(cs2, 0x21D5);
                    AL = UInt8[DS, SI];
                    SI += (ushort)(DirectionFlag ? -1 : 1);
                    AL = Alu8.Sub(AL, UInt8[DS, DI]);
                    if (AL != 0) {
                        BL = AL;
                        AH = 0;
                        (AL, AH) = Div8(divisor: DH, dividend: AX);
                        (AL, AH) = (AH, AL);
                        AH++;
                        if (AL == 0) {
                            AH--;
                            AL = DH;
                        }
                        Alu8.Sub(AH, DL);
                        if (AH >= DL) {
                            UInt8[DS, DI] = Alu8.Add(UInt8[DS, DI], AL);
                        }
                    }
                    DI = Alu16.Inc(DI);
                    CX--;
                } while (CX != 0);
                DX = Stack.Pop16();
                CX = Stack.Pop16();
                BX = Stack.Pop16();
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = NearCall(cs2, 0x21FB, () => unknown_1CFC_09E7_1D9A7());
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0x21FE, () => unknown_1CFC_0AE8_1DAA8());
                BX = Stack.Pop16();
                (EAX, ECX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x2202, () => unknown_1CFC_217F_1F13F());
                DX = Stack.Pop16();
                CX = Stack.Pop16();
                BX = Stack.Pop16();
                BX += CX;
                Alu16.Sub(BX, 0x02FD);
            } while (BX < 0x02FD);
            DL = Alu8.Dec(DL);
        } while (DL != 0);
        return FarRet();
    }

    /// <summary>Inputs: all. Outputs: CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_0154_1D114() {
        CheckExternalEvents(cs2, 0x0154);
        Stack.Push16(AX);
        AX = 0x0013;
        AL = ServiceCall(Video, () => Video.SetVideoMode(0x13));
        AX = Stack.Pop16();
        CsGlobals.Byte01B2 = AL;
        Stack.Push16(FlagRegister16);
        Stack.Push16(CS);
        NearCall(cs2, 0x0942, unknown_1CFC_0A98_1DA58Entry);
        InterruptFlag = true;
        AX = 0x0040;
        CheckExternalEvents(cs2, 0x0946);
        ES = AX;
        DX = EsGlobals.Word0063;
        DL += 6;
        CsGlobals.Word0194 = DX;
        AL = In8(DX);
        AL = Alu8.And(AL, 8);
        (AX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag) = NearCall(cs2, 0x095B, () => unknown_1CFC_097E_1D93E());
        if (CarryFlag) {
            (AX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag) = NearCall(cs2, 0x0960, () => unknown_1CFC_097E_1D93E());
            if (CarryFlag) {
                DI = SI;
                CsGlobals.Byte0197 = AH;
                (AX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag) = NearCall(cs2, 0x096C, () => unknown_1CFC_097E_1D93E());
                if (CarryFlag) {
                    CsGlobals.Byte0196 = (byte)~CsGlobals.Byte0196;
                    if (SI < DI) {
                        VerifySpeculativeEntryOrFail(cs2, 0x0977, Signature_0977_mov);
                        CsGlobals.Byte0197 = AH;
                    }
                }
            }
        }
        FlagRegister16 = Stack.Pop16();
        CheckExternalEvents(cs2, 0x097D);
        return FarRet();
    }

    /// <summary>Inputs: AX, EBX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_015A_1D11A() {
        CheckExternalEvents(cs2, 0x015A);
        CsGlobals.Word2097 = SI;
        CsGlobals.Word2099 = DS;
        CsGlobals.Word209B = ES;
        AX = Alu16.And(AX, 0x00FE);
        while (true) {
            CheckExternalEvents(cs2, 0x31B7);
            Alu16.Sub(AX, 0x0016);
            if (AX < 0x0016) {
                break;
            }
            VerifySpeculativeRunOrFail(cs2, 0x31BC, SpeculativeRun_31BC);
            AX = Alu16.Sub(AX, 0x0016);
        }
        BX = AX;
        if (UInt16[CS, BX + 0x318F] != 0x2313) {
            throw FailAsUntested($"Untested near jump target 0x{UInt16[CS, BX + 0x318F]:X4} at 1CFC:31C3");
        }
        CX = CsGlobals.Word230F;
        SI = CsGlobals.Word2311;
        Stack.Push16(CX);
        Stack.Push16(SI);
        NearCall(cs2, 0x2322, unknown_1CFC_238D_1F34DEntry);
        SI = Stack.Pop16();
        CX = Stack.Pop16();
        CX += 8;
        SI++;
        Alu16.Sub(CX, 0x0212);
        if (CX >= 0x0212) {
            VerifySpeculativeRunOrFail(cs2, 0x2330, SpeculativeRun_2330);
            CX = 8;
            SI = 1;
        }
        CsGlobals.Word230F = CX;
        CsGlobals.Word2311 = SI;
        return FarRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ES, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, ushort result6, ushort result7, ushort result8, bool result9) unknown_1CFC_015D_1D11D() {
        CheckExternalEvents(cs2, 0x015D);
        DX = SsUInt16[BP];
        BX = SsUInt16[BP + 2];
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x160B, () => unknown_1CFC_0B99_1DB59());
        SI = DI;
        DX = SsUInt16[BP + 8];
        BX = SsUInt16[BP + 0x0A];
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x1616, () => unknown_1CFC_0B99_1DB59());
        DX = SsUInt16[BP + 4];
        BX = SsUInt16[BP + 6];
        do {
            CheckExternalEvents(cs2, 0x161C);
            CX = DX;
            while (CX != 0) {
                UInt8[ES, DI] = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                DI += (ushort)(DirectionFlag ? -1 : 1);
                CX--;
            }
            DI -= DX;
            SI = (ushort)(SI - DX + 0x0140);
            DI = Alu16.Add(DI, 0x0140);
            BX = Alu16.Dec(BX);
        } while (BX != 0);
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ES, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_015D_1D11D_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ES, FS, GS, DirectionFlag) = unknown_1CFC_015D_1D11D();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_0160_1D120() {
        CheckExternalEvents(cs2, 0x0160);
        return unknown_1CFC_0A98_1DA58();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_1CFC_0163_1D123() {
        CheckExternalEvents(cs2, 0x0163);
        (AX, DX) = Mul16(AX, 0x0140);
        CsGlobals.Word0198 = AX;
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0163_1D123_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_0163_1D123();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, flags, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12, bool result13, bool result14, bool result15, bool result16, bool result17) unknown_1CFC_0169_1D129() {
        CheckExternalEvents(cs2, 0x0169);
        return unknown_1CFC_0CF7_1DCB7();
    }

    public virtual Action unknown_1CFC_0169_1D129_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = unknown_1CFC_0169_1D129();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DF. Outputs: AX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, uint result5, ushort result6, ushort result7, ushort result8, ushort result9, bool result10) unknown_1CFC_016C_1D12C() {
        bool flag1;
        CheckExternalEvents(cs2, 0x016C);
        Stack.Save(AX, DI);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x3976, () => unknown_1CFC_0B99_1DB59());
        BX = Stack.Pop16();
        DX = AX;
        do {
            CheckExternalEvents(cs2, 0x3979);
            flag1 = (BP & 1) != 0;
            BP >>= 1;
            if (flag1) {
                BP ^= SI;
            }
            AX = (ushort)((BP & 3) - 1);
            AL += DH;
            UInt8[ES, DI] = AL;
            DI += (ushort)(DirectionFlag ? -1 : 1);
            DX = Alu16.Add(DX, BX);
            CX--;
        } while (CX != 0);
        AX = Stack.Pop16();
        FarReturn();
        return (AX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_016C_1D12C_Asm() {
        (AX, EDX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_016C_1D12C();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, BX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_1CFC_016F_1D12F() {
        ushort index;
        ushort index2;
        ushort word1;
        ushort index3 = 0;
        CheckExternalEvents(cs2, 0x016F);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x399F, () => unknown_1CFC_0B99_1DB59());
        SI = DI;
        DI = CsGlobals.Word0198;
        BP = Alu16.Shl(BP, 1);
        switch (UInt16[CS, BP + 0x398C]) {
            case 0x39AD:
                BX = 0x0013;
                do {
                    CheckExternalEvents(cs2, 0x39B0);
                    CX = 0x0028;
                    BP = 6;
                    do {
                        CheckExternalEvents(cs2, 0x39B6);
                        Stack.Push16(CX);
                        do {
                            CheckExternalEvents(cs2, 0x39B7);
                            AL = UInt8[DS, SI];
                            index = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
                            AH = AL;
                            UInt16[ES, DI] = AX;
                            index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                            UInt16[ES, index2] = UInt16[DS, index];
                            SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
                            DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
                            UInt16[ES, DI] = UInt16[DS, SI];
                            index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
                            index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                            UInt16[ES, index2] = UInt16[DS, index];
                            SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
                            DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
                            CX--;
                        } while (CX != 0);
                        CX = Stack.Pop16();
                        SI = Alu16.Add(SI, CX);
                        BP = Alu16.Dec(BP);
                    } while (BP != 0);
                    do {
                        CheckExternalEvents(cs2, 0x39C6);
                        AL = UInt8[DS, SI];
                        index = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
                        AH = AL;
                        UInt16[ES, DI + 0x0140] = AX;
                        UInt16[ES, DI] = AX;
                        index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                        word1 = UInt16[DS, index];
                        SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
                        UInt16[ES, index2 + 0x0140] = word1;
                        UInt16[ES, index2] = word1;
                        DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
                        AX = UInt16[DS, SI];
                        index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
                        UInt16[ES, DI + 0x0140] = AX;
                        UInt16[ES, DI] = AX;
                        index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                        AX = UInt16[DS, index];
                        SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
                        UInt16[ES, index2 + 0x0140] = AX;
                        UInt16[ES, index2] = AX;
                        DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
                        CX--;
                    } while (CX != 0);
                    SI += 0x0028;
                    DI = Alu16.Add(DI, 0x0140);
                    BX = Alu16.Dec(BX);
                } while (BX != 0);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag);
            case 0x39F1:
                BX = 0x0026;
                do {
                    CheckExternalEvents(cs2, 0x39F4);
                    CX = 0x0050;
                    BP = 2;
                    do {
                        CheckExternalEvents(cs2, 0x39FA);
                        Stack.Push16(CX);
                        do {
                            CheckExternalEvents(cs2, 0x39FB);
                            AL = UInt8[DS, SI];
                            index = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
                            AH = AL;
                            UInt16[ES, DI] = AX;
                            index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                            UInt16[ES, index2] = UInt16[DS, index];
                            SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
                            DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
                            CX--;
                        } while (CX != 0);
                        CX = Stack.Pop16();
                        SI = Alu16.Add(SI, CX);
                        BP = Alu16.Dec(BP);
                    } while (BP != 0);
                    do {
                        CheckExternalEvents(cs2, 0x3A08);
                        AL = UInt8[DS, SI];
                        index = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
                        AH = AL;
                        UInt16[ES, DI + 0x0140] = AX;
                        UInt16[ES, DI] = AX;
                        index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                        AX = UInt16[DS, index];
                        SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
                        UInt16[ES, index2 + 0x0140] = AX;
                        UInt16[ES, index2] = AX;
                        DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
                        CX--;
                    } while (CX != 0);
                    SI += 0x0050;
                    DI = Alu16.Add(DI, 0x0140);
                    BX = Alu16.Dec(BX);
                } while (BX != 0);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag);
            case 0x3A25:
                BX = 0x0032;
                do {
                    CheckExternalEvents(cs2, 0x3A28);
                    CX = 0x006A;
                    Stack.Push16(0x006A);
                    do {
                        CheckExternalEvents(cs2, 0x3A2C);
                        AL = UInt8[DS, SI];
                        index = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
                        AH = AL;
                        UInt16[ES, DI] = AX;
                        index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                        UInt8[ES, index2] = UInt8[DS, index];
                        SI = (ushort)(index + (ushort)(DirectionFlag ? -1 : 1));
                        DI = (ushort)(index2 + (ushort)(DirectionFlag ? -1 : 1));
                        CX--;
                    } while (CX != 0);
                    AL = UInt8[DS, SI];
                    SI += (ushort)(DirectionFlag ? -1 : 1);
                    AH = AL;
                    UInt16[ES, DI] = AX;
                    index3 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                    CX = Stack.Pop16();
                    SI = Alu16.Add(SI, CX);
                    SI = Alu16.Inc(SI);
                    do {
                        CheckExternalEvents(cs2, 0x3A3B);
                        DI = index3;
                        AL = UInt8[DS, SI];
                        index = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
                        AH = AL;
                        UInt16[ES, DI + 0x0140] = AX;
                        UInt16[ES, DI] = AX;
                        index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                        AL = UInt8[DS, index];
                        SI = (ushort)(index + (ushort)(DirectionFlag ? -1 : 1));
                        UInt8[ES, index2 + 0x0140] = AL;
                        UInt8[ES, index2] = AL;
                        index3 = (ushort)(index2 + (ushort)(DirectionFlag ? -1 : 1));
                        CX--;
                    } while (CX != 0);
                    AL = UInt8[DS, SI];
                    SI += (ushort)(DirectionFlag ? -1 : 1);
                    AH = AL;
                    UInt16[ES, index3 + 0x0140] = AX;
                    UInt16[ES, index3] = AX;
                    DI = (ushort)(index3 + (ushort)(DirectionFlag ? -2 : 2));
                    SI += 0x006B;
                    DI = Alu16.Add(DI, 0x0140);
                    BX = Alu16.Dec(BX);
                } while (BX != 0);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag);
            case 0x3A61:
                BX = 0x004C;
                do {
                    CheckExternalEvents(cs2, 0x3A64);
                    CX = 0x00A0;
                    do {
                        CheckExternalEvents(cs2, 0x3A67);
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        AH = AL;
                        UInt16[ES, DI + 0x0140] = AX;
                        UInt16[ES, DI] = AX;
                        DI += (ushort)(DirectionFlag ? -2 : 2);
                        CX--;
                    } while (CX != 0);
                    SI += 0x00A0;
                    DI = Alu16.Add(DI, 0x0140);
                    BX = Alu16.Dec(BX);
                } while (BX != 0);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag);
            case 0x3A7E:
                BX = 0x0032;
                do {
                    CheckExternalEvents(cs2, 0x3A81);
                    CX = 0x006A;
                    do {
                        CheckExternalEvents(cs2, 0x3A84);
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        AH = AL;
                        UInt16[ES, DI] = AX;
                        index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                        UInt8[ES, index2] = AL;
                        DI = (ushort)(index2 + (ushort)(DirectionFlag ? -1 : 1));
                        DI += 0x013D;
                        UInt16[ES, DI] = AX;
                        index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                        UInt8[ES, index2] = AL;
                        DI = (ushort)(index2 + (ushort)(DirectionFlag ? -1 : 1));
                        DI += 0x013D;
                        UInt16[ES, DI] = AX;
                        index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                        UInt8[ES, index2] = AL;
                        DI = (ushort)(index2 + (ushort)(DirectionFlag ? -1 : 1));
                        DI = Alu16.Sub(DI, 0x0280);
                        CX--;
                    } while (CX != 0);
                    AL = UInt8[DS, SI];
                    SI += (ushort)(DirectionFlag ? -1 : 1);
                    AH = AL;
                    UInt16[ES, DI] = AX;
                    DI += (ushort)(DirectionFlag ? -2 : 2);
                    DI += 0x013E;
                    UInt16[ES, DI] = AX;
                    DI += (ushort)(DirectionFlag ? -2 : 2);
                    DI += 0x013E;
                    UInt16[ES, DI] = AX;
                    DI += (ushort)(DirectionFlag ? -2 : 2);
                    SI = Alu16.Add(SI, 0x00D5);
                    BX = Alu16.Dec(BX);
                } while (BX != 0);
                CX = 0x006A;
                do {
                    CheckExternalEvents(cs2, 0x3AB3);
                    AL = UInt8[DS, SI];
                    SI += (ushort)(DirectionFlag ? -1 : 1);
                    AH = AL;
                    UInt16[ES, DI] = AX;
                    index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                    UInt8[ES, index2] = AL;
                    DI = (ushort)(index2 + (ushort)(DirectionFlag ? -1 : 1));
                    DI += 0x013D;
                    UInt16[ES, DI] = AX;
                    index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                    UInt8[ES, index2] = AL;
                    DI = (ushort)(index2 + (ushort)(DirectionFlag ? -1 : 1));
                    DI = Alu16.Sub(DI, 0x0140);
                    CX--;
                } while (CX != 0);
                AL = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                AH = AL;
                UInt16[ES, DI] = AX;
                DI += (ushort)(DirectionFlag ? -2 : 2);
                DI = Alu16.Add(DI, 0x013E);
                UInt16[ES, DI] = AX;
                DI += (ushort)(DirectionFlag ? -2 : 2);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag);
            case 0x3ACE:
                BX = 0x0026;
                do {
                    CheckExternalEvents(cs2, 0x3AD1);
                    CX = 0x0050;
                    do {
                        CheckExternalEvents(cs2, 0x3AD4);
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        AH = AL;
                        BP = 4;
                        do {
                            CheckExternalEvents(cs2, 0x3ADA);
                            UInt16[ES, DI] = AX;
                            index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                            UInt16[ES, index2] = AX;
                            DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
                            DI = Alu16.Add(DI, 0x013C);
                            BP = Alu16.Dec(BP);
                        } while (BP != 0);
                        DI = Alu16.Sub(DI, 0x04FC);
                        CX--;
                    } while (CX != 0);
                    SI += 0x00F0;
                    DI = Alu16.Add(DI, 0x03C0);
                    BX = Alu16.Dec(BX);
                } while (BX != 0);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag);
            case 0x3AF5:
                BX = 0x0013;
                do {
                    CheckExternalEvents(cs2, 0x3AF8);
                    CX = 0x0028;
                    do {
                        CheckExternalEvents(cs2, 0x3AFB);
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        AH = AL;
                        BP = 8;
                        do {
                            CheckExternalEvents(cs2, 0x3B01);
                            UInt16[ES, DI] = AX;
                            index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                            UInt16[ES, index2] = AX;
                            DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
                            UInt16[ES, DI] = AX;
                            index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                            UInt16[ES, index2] = AX;
                            DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
                            DI = Alu16.Add(DI, 0x0138);
                            BP = Alu16.Dec(BP);
                        } while (BP != 0);
                        DI = Alu16.Sub(DI, 0x09F8);
                        CX--;
                    } while (CX != 0);
                    SI += 0x0118;
                    DI = Alu16.Add(DI, 0x08C0);
                    BX = Alu16.Dec(BX);
                } while (BX != 0);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag);
            default:
                throw FailAsUntested($"Untested near jump target 0x{UInt16[CS, BP + 0x398C]:X4} at 1CFC:39A8");
        }
    }

    public virtual Action unknown_1CFC_016F_1D12F_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag) = unknown_1CFC_016F_1D12F();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_1CFC_0172_1D132() {
        ushort index = 0;
        ushort index2 = 0;
        CheckExternalEvents(cs2, 0x0172);
        Stack.Save(CX, SI, DI);
        Stack.Push16(DS);
        Stack.Push16(ES);
        Stack.Push16(ES);
        DS = Stack.Pop16();
        Stack.Push16(CS);
        ES = Stack.Pop16();
        index = Alu16.Add(0x02B4, BX);
        index2 = DX;
        while (CX != 0) {
            UInt8[ES, index] = UInt8[DS, index2];
            index2 += (ushort)(DirectionFlag ? -1 : 1);
            index += (ushort)(DirectionFlag ? -1 : 1);
            CX--;
        }
        ES = Stack.Pop16();
        DS = Stack.Pop16();
        (DI, SI, CX) = Stack.Restore3();
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0172_1D132_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_0172_1D132();
        return Returned;
    }

    /// <summary>Inputs: AX, CX, EDX, EBX, EBP, SI, DI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_0175_1D135() {
        ushort word1 = 0;
        byte byte1;
        short word2;
        CheckExternalEvents(cs2, 0x0175);
        Stack.PushAll16(AX, CX, DX, BX, SP, BP, SI, DI);
        Stack.Push16(ES);
        Stack.Push16(DS);
        Stack.Push16(CS);
        DS = Stack.Pop16();
        Stack.Push16(CS);
        ES = Stack.Pop16();
        DL = AL;
        if (DL == 0) {
            DX++;
        }
        word1 = Alu16.Add(0x05B4, BX);
        SI = (ushort)(word1 - 0x0300);
        Stack.Push16(word1);
        Stack.Push16(CX);
        do {
            CheckExternalEvents(cs2, 0x0A82);
            DI = word1;
            byte1 = UInt8[DS, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            word2 = (short)(sbyte)(byte1 - UInt8[DS, DI]);
            (AL, AH) = IDiv8(divisor: (sbyte)DL, dividend: word2);
            AL = Alu8.Add(AL, UInt8[DS, DI]);
            UInt8[ES, DI] = AL;
            word1 = (ushort)(DI + (ushort)(DirectionFlag ? -1 : 1));
            CX--;
        } while (CX != 0);
        CX = Stack.Pop16();
        DI = word1;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = NearCall(cs2, 0x0A91, () => unknown_1CFC_09E7_1D9A7());
        DX = Stack.Pop16();
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0x0A95, () => unknown_1CFC_0AE8_1DAA8());
        return unknown_1CFC_0A95_1DA55();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_0178_1D138() {
        ushort index = 0;
        ushort index2 = 0;
        ushort count = 0;
        ushort index3 = 0;
        CheckExternalEvents(cs2, 0x0178);
        Stack.PushAll16(AX, CX, DX, BX, SP, BP, SI, DI);
        Stack.Push16(ES);
        Stack.Push16(DS);
        Stack.Push16(CS);
        DS = Stack.Pop16();
        Stack.Push16(CS);
        ES = Stack.Pop16();
        index = (ushort)(0x05B4 + BX);
        index2 = (ushort)(index - 0x0300);
        DX = index;
        Stack.Push16(CX);
        while (CX != 0) {
            UInt8[ES, index2] = UInt8[DS, index];
            index += (ushort)(DirectionFlag ? -1 : 1);
            index2 += (ushort)(DirectionFlag ? -1 : 1);
            CX--;
        }
        count = Stack.Pop16();
        index3 = DX;
        AX = Alu16.Xor(AX, AX);
        Stack.Push16(count);
        while (count != 0) {
            UInt8[ES, index3] = AL;
            index3 += (ushort)(DirectionFlag ? -1 : 1);
            count--;
        }
        CX = Stack.Pop16();
        SI = index;
        DI = index3;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, _, _, _, _, DirectionFlag) = NearCall(cs2, 0x0A5D, () => unknown_1CFC_09E7_1D9A7());
        AL = 1;
        EsGlobals.Byte01B3 = 1;
        DI = (ushort)(0x01B3 + (ushort)(DirectionFlag ? -1 : 1));
        DI = Alu16.Add(DI, BX);
        while (CX != 0) {
            UInt8[ES, DI] = AL;
            DI += (ushort)(DirectionFlag ? -1 : 1);
            CX--;
        }
        return unknown_1CFC_0A95_1DA55();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12, bool result13) unknown_1CFC_017B_1D13B() {
        CheckExternalEvents(cs2, 0x017B);
        Stack.Save(CX, SI, DI);
        Stack.Push16(DS);
        Stack.Push16(ES);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, _, _, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0x0A36, () => unknown_1CFC_0A1E_1D9DE());
        ES = Stack.Pop16();
        DS = Stack.Pop16();
        (DI, SI, CX) = Stack.Restore3();
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_017B_1D13B_Asm() {
        (EAX, ECX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_017B_1D13B();
        return Returned;
    }

    /// <summary>Inputs: AL, CX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS. Outputs: AX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF. Changes: all.</summary>
    public virtual (ushort result, ushort result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_1CFC_097E_1D93E() {
        ushort word1;
        CheckExternalEvents(cs2, 0x097E);
        AH = AL;
        SI = Alu16.Xor(SI, SI);
        BX = SsUInt16[BP];
        do {
            CheckExternalEvents(cs2, 0x0985);
            SI++;
            if (SI == 0) {
                VerifySpeculativeEntryOrFail(cs2, 0x0988, Signature_0988_dec);
                SI--;
            }
            AL = In8(DX);
            AL &= 8;
            Alu8.Sub(AL, AH);
            if (AL != AH) {
                goto L_099D;
            }
            Stack.Push16(AX);
            word1 = (ushort)(SsUInt16[BP] - BX);
            Alu16.Sub(word1, 0x0064);
            AX = Stack.Pop16();
        } while (CarryFlag);
        VerifySpeculativeEntryOrFail(cs2, 0x099C, Signature_099C_ret);
        NearReturn();
        return (AX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag);
    L_099D:
        CarryFlag = true;
        NearReturn();
        return (AX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag);
    }

    public virtual Action unknown_1CFC_097E_1D93E_Asm() {
        (AX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag) = unknown_1CFC_097E_1D93E();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, flags, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14, bool result15, bool result16, bool result17, bool result18) unknown_1CFC_09E7_1D9A7() {
        ushort word1;
        ushort word2 = 0;
        CheckExternalEvents(cs2, 0x09E7);
        Stack.Push16(DX);
        word1 = BX;
        (AL, AH) = Div8(divisor: 3, dividend: word1);
        AH = 0;
        BX = AX;
        word2 = CX;
        Alu16.Sub(word2, 0x0300);
        if (word2 >= 0x0300) {
            VerifySpeculativeRunOrFail(cs2, 0x0A01, SpeculativeRun_0A01);
            CX = 0x0100;
            DX = Stack.Pop16();
            AX = word2;
            NearReturn();
            return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
        }
        (AL, AH) = Div8(divisor: 3, dividend: word2);
        AH = Alu8.Xor(AH, AH);
        CX = AX;
        DX = Stack.Pop16();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_09E7_1D9A7_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = unknown_1CFC_09E7_1D9A7();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_1CFC_0A1E_1D9DE() {
        ushort index = 0;
        ushort index2 = 0;
        ushort count = 0;
        CheckExternalEvents(cs2, 0x0A1E);
        Stack.Push16(CS);
        Stack.Push16(CS);
        DS = Stack.Pop16();
        ES = Stack.Pop16();
        index = 0x05B4;
        index2 = 0x02B4;
        for (count = 0x0180; count != 0; count--) {
            UInt16[ES, index2] = UInt16[DS, index];
            index += (ushort)(DirectionFlag ? -2 : 2);
            index2 += (ushort)(DirectionFlag ? -2 : 2);
        }
        SI = index;
        DI = index2;
        CX = count;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0A1E_1D9DE_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_0A1E_1D9DE();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_1CFC_0A98_1DA58() {
        ushort word1 = 0;
        ushort word2;
        ushort index = 0;
        ushort count = 0;
        byte flagOperand_0A98 = 0;
        CheckExternalEvents(cs2, 0x0A98);
        flagOperand_0A98 = CsGlobals.Byte01B3;
        Alu8.Sub(flagOperand_0A98, 0);
        if (flagOperand_0A98 == 0) {
            return unknown_1CFC_0AE7_1DAA7_Asm();
        }
        CsGlobals.Byte01B3 = 0;
        Stack.PushAll16(AX, CX, DX, BX, SP, BP, SI, DI);
        Stack.Push16(ES);
        Stack.Push16(CS);
        ES = Stack.Pop16();
        DI = 0x01B4;
        CX = 0x0100;
        do {
            CheckExternalEvents(cs2, 0x0AB0);
            AL = 0;
            ZeroFlag = true;
            while (CX != 0) {
                Alu8.Sub(AL, UInt8[ES, DI]);
                DI += (ushort)(DirectionFlag ? -1 : 1);
                CX--;
                if (!ZeroFlag) {
                    break;
                }
            }
            if (ZeroFlag) {
                break;
            }
            DI--;
            CX++;
            ZeroFlag = CX == 0;
            word1 = CX;
            while (CX != 0) {
                Alu8.Sub(AL, UInt8[ES, DI]);
                DI += (ushort)(DirectionFlag ? -1 : 1);
                CX--;
                if (ZeroFlag) {
                    break;
                }
            }
            Stack.Push16(CX);
            if (ZeroFlag) {
                CX++;
            }
            CX = (ushort)-(CX - word1);
            word2 = (ushort)(0x0100 - word1);
            BX = word2;
            DX = (ushort)(BX * 3);
            DX = Alu16.Add(DX, 0x05B4);
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs2, 0x0AD6, () => unknown_1CFC_0AE8_1DAA8());
            CX = Stack.Pop16();
            CX = Alu16.Or(CX, CX);
        } while (CX != 0);
        index = 0x01B4;
        count = 0x0080;
        AX = Alu16.Xor(AX, AX);
        while (true) {
            DI = index;
            CX = count;
            if (count == 0) {
                return unknown_1CFC_0AE5_1DAA5();
            }
            UInt16[ES, index] = AX;
            index += (ushort)(DirectionFlag ? -2 : 2);
            count--;
        }
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, flags, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_1CFC_0AE8_1DAA8() {
        byte byte1 = 0;
        ushort word1 = 0;
        ushort count = 0;
        ushort index;
        ushort word2;
        ushort word3;
        bool flag1;
        byte flagOperand_0AEF = 0;
        byte flagOperand_0AFD = 0;
        byte flagOperand_0B13 = 0;
        CheckExternalEvents(cs2, 0x0AE8);
        Stack.Push16(SI);
        Stack.Push16(DS);
        Stack.Push16(ES);
        DS = Stack.Pop16();
        SI = DX;
        Stack.Push16(FlagRegister16);
        flagOperand_0AEF = DsGlobals.Byte0196;
        Alu8.Sub(flagOperand_0AEF, 0);
        if (flagOperand_0AEF != 0) {
            DX = DsGlobals.Word0194;
            do {
                CheckExternalEvents(cs2, 0x0AFA);
                AL = In8(DX);
                AL &= 8;
                flagOperand_0AFD = DsGlobals.Byte0197;
                Alu8.Sub(AL, flagOperand_0AFD);
            } while (AL != flagOperand_0AFD);
        }
        InterruptFlag = false;
        byte1 = BL;
        VgaPorts.WriteDacWriteIndex(byte1);
        word1 = 0x03C9;
        flagOperand_0B13 = CsGlobals.Byte01B2;
        Alu8.Sub(flagOperand_0B13, 0);
        if (flagOperand_0B13 == 0) {
            AX = CX;
            for (count = (ushort)(AX * 3); count != 0; count--) {
                Out8(word1, UInt8[DS, SI]);
                SI += (ushort)(DirectionFlag ? -1 : 1);
            }
            DX = word1;
            CX = count;
            FlagRegister16 = Stack.Pop16();
            CheckExternalEvents(cs2, 0x0B24);
            DS = Stack.Pop16();
            SI = Stack.Pop16();
            NearReturn();
            return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
        }
        do {
            CheckExternalEvents(cs2, 0x0B27);
            VerifySpeculativeEntryOrFail(cs2, 0x0B27, Signature_0B27_push);
            AL = byte1;
            DX = word1;
            Stack.Push16(DX);
            VerifySpeculativeRunOrFail(cs2, 0x0B28, SpeculativeRun_0B28);
            AL = UInt8[DS, SI];
            index = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
            AX &= 0x003F;
            (AX, word2) = Mul16(AX, 0x2666);
            BP = AX;
            BX = word2;
            AL = UInt8[DS, index];
            SI = (ushort)(index + (ushort)(DirectionFlag ? -1 : 1));
            AX &= 0x003F;
            (word3, DX) = Mul16(AX, 0x4B85);
            BP += word3;
            BX = (ushort)(BX + DX + (BP < word3 ? 1 : 0));
            AX = word3;
            AL = UInt8[DS, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            AX &= 0x003F;
            (word3, word2) = Mul16(AX, 0x0E14);
            BP += word3;
            BX = (ushort)(BX + word2 + (BP < word3 ? 1 : 0));
            flag1 = (BP & 0x8000) != 0;
            BP <<= 1;
            BX = (ushort)(BX << 1 | (flag1 ? 1 : 0));
            BP = Alu16.Add(BP, 0x8000);
            BL = Alu8.Adc(BL, 0);
            AX = word3;
            byte1 = BL;
            word1 = Stack.Pop16();
            Out8(word1, byte1);
            VerifySpeculativeEntryOrFail(cs2, 0x0B5E, Signature_0B5E_out);
            Out8(word1, byte1);
            VerifySpeculativeEntryOrFail(cs2, 0x0B5F, Signature_0B5F_out);
            Out8(word1, byte1);
            VerifySpeculativeEntryOrFail(cs2, 0x0B60, Signature_0B60_loop);
            CX--;
        } while (CX != 0);
        VerifySpeculativeEntryOrFail(cs2, 0x0B62, Signature_0B62_popf);
        AL = byte1;
        DX = word1;
        FlagRegister16 = Stack.Pop16();
        CheckExternalEvents(cs2, 0x0B63);
        VerifySpeculativeRunOrFail(cs2, 0x0B63, SpeculativeRun_0B63);
        DS = Stack.Pop16();
        SI = Stack.Pop16();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0AE8_1DAA8_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_0AE8_1DAA8();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, BX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_1CFC_0B99_1DB59() {
        CheckExternalEvents(cs2, 0x0B99);
        if (BX >= 0x00C8) {
            VerifySpeculativeEntryOrFail(cs2, 0x0B9F, Signature_0B9F_mov);
            BX = 0x00C7;
        }
        (BH, BL) = (BL, BH);
        DI = (ushort)((BX >> 2) + BX);
        (BH, BL) = (BL, BH);
        DI += DX;
        DI = Alu16.Add(DI, CsGlobals.Word0198);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0B99_1DB59_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_0B99_1DB59();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_1CFC_16D4_1E694() {
        ushort word3 = 0;
        ushort word2 = 0;
        ushort word1 = 0;
        unknown_1CFC_16D4_1E694Frame frame = new(Memory, State.SegmentRegisters, SP);
        CheckExternalEvents(cs2, 0x16D4);
        Stack.Save(DI, SI);
        if (BX == 0) {
            BX = CsGlobals.Word018D;
            word1 = DX;
            DX = CsGlobals.Word018B;
            CsGlobals.Word018B = Alu16.Add(CsGlobals.Word018B, word1);
            if (CarryFlag) {
                VerifySpeculativeRunOrFail(cs2, 0x1681, SpeculativeRun_1681);
                DX += word1;
                word1 = Alu16.Sub(0, word1);
                CarryFlag = word1 != 0;
            }
            CX = word1;
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x1688, () => unknown_1CFC_0B99_1DB59());
            CX = Alu16.Inc(CX);
            AL = CsGlobals.Byte0191;
            do {
                CheckExternalEvents(cs2, 0x168D);
                CsGlobals.Word018F = Alu16.Rol(CsGlobals.Word018F, 1);
                if (CarryFlag) {
                    UInt8[ES, DI] = AL;
                    DI += (ushort)(DirectionFlag ? -1 : 1);
                    DI--;
                }
                DI = Alu16.Inc(DI);
                CX--;
            } while (CX != 0);
            (SI, DI) = Stack.Restore2();
            NearReturn();
            return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
        }
        VerifySpeculativeRunOrFail(cs2, 0x16DA, SpeculativeRun_16DA);
        word3 = 1;
        if ((short)BX < 0) {
            VerifySpeculativeRunOrFail(cs2, 0x16DF, SpeculativeRun_16DF);
            BX = (ushort)-BX;
            word3 = 0xFFFF;
        }
        VerifySpeculativeRunOrFail(cs2, 0x16E3, SpeculativeRun_16E3);
        if (DX == 0) {
            VerifySpeculativeRunOrFail(cs2, 0x169C, SpeculativeRun_169C);
            word2 = BX;
            BX = CsGlobals.Word018D;
            DX = CsGlobals.Word018B;
            if ((short)word3 >= 0) {
                VerifySpeculativeEntryOrFail(cs2, 0x16B5, Signature_16B5_add);
                CsGlobals.Word018D = Alu16.Add(CsGlobals.Word018D, word2);
            }
            else {
                VerifySpeculativeEntryOrFail(cs2, 0x16AC, Signature_16AC_sub);
                CsGlobals.Word018D -= word2;
                VerifySpeculativeRunOrFail(cs2, 0x16B1, SpeculativeRun_16B1);
                BX = Alu16.Sub(BX, word2);
            }
            VerifySpeculativeEntryOrFail(cs2, 0x16BA, Signature_16BA_call);
            AX = word3;
            CX = word2;
            NearCall(cs2, 0x16BD, unknown_1CFC_0B99_1DB59_AsmEntry);
            throw FailAsUntested("Untested return from call at 1CFC:16BA");
        }
        VerifySpeculativeRunOrFail(cs2, 0x16E7, SpeculativeRun_16E7);
        CX = 1;
        if ((short)DX < 0) {
            VerifySpeculativeRunOrFail(cs2, 0x16EC, SpeculativeRun_16EC);
            CX = 0xFFFF;
            DX = (ushort)-DX;
        }
        VerifySpeculativeEntryOrFail(cs2, 0x16F0, Signature_16F0_push);
        Stack.Push16(word3);
        VerifySpeculativeEntryOrFail(cs2, 0x16F1, Signature_16F1_push);
        Stack.Push16(CX);
        VerifySpeculativeEntryOrFail(cs2, 0x16F2, Signature_16F2_push);
        Stack.Push16(word3);
        VerifySpeculativeEntryOrFail(cs2, 0x16F3, Signature_16F3_push);
        Stack.Push16(CX);
        VerifySpeculativeRunOrFail(cs2, 0x16F4, SpeculativeRun_16F4);
        BP = SP;
        SI = BX;
        DI = DX;
        AX = 0;
        Alu16.Sub(DX, BX);
        if (DX <= BX) {
            VerifySpeculativeRunOrFail(cs2, 0x1705, SpeculativeRun_1705);
            AuxiliaryFlag = false;
            if (BX == 0) {
                goto L_1753;
            }
            VerifySpeculativeRunOrFail(cs2, 0x1709, SpeculativeRun_1709);
            (DI, SI) = (SI, DI);
            frame.Local12 = 0;
        }
        else {
            VerifySpeculativeEntryOrFail(cs2, 0x1700, Signature_1700_mov);
            frame.Local10 = 0;
            VerifySpeculativeEntryOrFail(cs2, 0x1703, Signature_1703_jmp);
        }
        VerifySpeculativeRunOrFail(cs2, 0x170E, SpeculativeRun_170E);
        AX = DI;
        CX = DI;
        AX = Alu16.Shr(AX, 1);
        do {
            CheckExternalEvents(cs2, 0x1714);
            VerifySpeculativeRunOrFail(cs2, 0x1714, SpeculativeRun_1714);
            AX += SI;
            if (AX < DI) {
                VerifySpeculativeRunOrFail(cs2, 0x1724, SpeculativeRun_1724);
                DX = SsUInt16[BP];
                BX = SsUInt16[BP + 2];
            }
            else {
                VerifySpeculativeRunOrFail(cs2, 0x171A, SpeculativeRun_171A);
                AX -= DI;
                DX = SsUInt16[BP + 4];
                BX = SsUInt16[BP + 6];
            }
            VerifySpeculativeRunOrFail(cs2, 0x172A, SpeculativeRun_172A);
            DX += CsGlobals.Word018B;
            BX = Alu16.Add(BX, CsGlobals.Word018D);
            CsGlobals.Word018B = DX;
            VerifySpeculativeEntryOrFail(cs2, 0x1739, Signature_1739_mov);
            CsGlobals.Word018D = BX;
            VerifySpeculativeEntryOrFail(cs2, 0x173E, Signature_173E_push);
            Stack.Push16(AX);
            VerifySpeculativeEntryOrFail(cs2, 0x173F, Signature_173F_push);
            Stack.Push16(DI);
            VerifySpeculativeEntryOrFail(cs2, 0x1740, Signature_1740_rol);
            CsGlobals.Word018F = Alu16.Rol(CsGlobals.Word018F, 1);
            VerifySpeculativeEntryOrFail(cs2, 0x1745, Signature_1745_jae);
            if (CarryFlag) {
                VerifySpeculativeEntryOrFail(cs2, 0x1747, Signature_1747_call);
                NearCall(cs2, 0x174A, unknown_1CFC_0B99_1DB59_AsmEntry);
                throw FailAsUntested("Untested return from call at 1CFC:1747");
            }
            VerifySpeculativeRunOrFail(cs2, 0x174F, SpeculativeRun_174F);
            DI = Stack.Pop16();
            AX = Stack.Pop16();
            CX--;
        } while (CX != 0);
    L_1753:
        VerifySpeculativeRunOrFail(cs2, 0x1753, SpeculativeRun_1753);
        SP = Alu16.Add(SP, 8);
        (SI, DI) = Stack.Restore2();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_16D4_1E694_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_16D4_1E694();
        return Returned;
    }

    public readonly struct unknown_1CFC_16D4_1E694Frame(IMemory memory, SegmentRegisters segmentRegisters, ushort entrySp) {
        private readonly GeneratedStackFrame _slots = new(memory, segmentRegisters, entrySp);

        /// <summary>Word at SS:[entry SP - 0x000C].</summary>
        public ushort Local12 { get => _slots.GetWord(-0x000C); set => _slots.SetWord(-0x000C, value); }

        /// <summary>Word at SS:[entry SP - 0x000A].</summary>
        public ushort Local10 { get => _slots.GetWord(-0x000A); set => _slots.SetWord(-0x000A, value); }
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12, bool result13) unknown_1CFC_1759_1E719() {
        ushort index = 0;
        ushort count = 0;
        CheckExternalEvents(cs2, 0x1759);
        Stack.Save(CX, SI, DI);
        SI = Alu16.Xor(SI, SI);
        index = 0;
        for (count = 0x3E80; count != 0; count--) {
            UInt32[ES, index] = UInt32[DS, SI];
            SI += (ushort)(DirectionFlag ? -4 : 4);
            index += (ushort)(DirectionFlag ? -4 : 4);
        }
        (DI, SI, CX) = Stack.Restore3();
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_1759_1E719_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_1759_1E719();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_209F_1F05F() {
        byte flagOperand_209F = 0;
        CheckExternalEvents(cs2, 0x209F);
        flagOperand_209F = CsGlobals.Byte0196;
        Alu8.Sub(flagOperand_209F, 0);
        if (flagOperand_209F == 0) {
            goto L_20C6;
        }
        while (true) {
            CheckExternalEvents(cs2, 0x20A7);
            AX = (ushort)(SsUInt16[BP] - BX);
            Alu16.Sub(AX, 5);
            if (AX >= 5) {
                return unknown_1CFC_20B1_1F071_Asm();
            }
        }
    L_20C6:
        do {
            CheckExternalEvents(cs2, 0x20C6);
            VerifySpeculativeRunOrFail(cs2, 0x20C6, SpeculativeRun_20C6);
            AX = SsUInt16[BP];
            AX -= BX;
            Alu16.Sub(AX, 6);
        } while (AX < 6);
        VerifySpeculativeRunOrFail(cs2, 0x20D0, SpeculativeRun_20D0);
        BX = SsUInt16[BP];
        return NearRet();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_20D4_1F094() {
        byte flagOperand_20D4 = 0;
        CheckExternalEvents(cs2, 0x20D4);
        flagOperand_20D4 = CsGlobals.Byte0196;
        Alu8.Sub(flagOperand_20D4, 0);
        if (flagOperand_20D4 != 0) {
            return unknown_1CFC_20B1_1F071_Asm();
        }
        do {
            CheckExternalEvents(cs2, 0x20DC);
            VerifySpeculativeRunOrFail(cs2, 0x20DC, SpeculativeRun_20DC);
            AX = SsUInt16[BP];
            AX -= BX;
            Alu16.Sub(AX, 3);
        } while (AX < 3);
        VerifySpeculativeRunOrFail(cs2, 0x20E6, SpeculativeRun_20E6);
        BX = SsUInt16[BP];
        return NearRet();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, SI, EDI, ES, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, SI, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, ushort result5, uint result6, ushort result7, ushort result8, ushort result9, bool result10) unknown_1CFC_20EA_1F0AA() {
        CheckExternalEvents(cs2, 0x20EA);
        AX = CsGlobals.Word2097;
        ushort temp_20EE = AX;
        AX = CsGlobals.Word2099;
        CsGlobals.Word2099 = temp_20EE;
        CsGlobals.Word2097 = AX;
        NearReturn();
        return (ECX, EDX, EBX, EBP, SI, EDI, ES, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_20EA_1F0AA_Asm() {
        (ECX, EDX, EBX, EBP, SI, EDI, ES, FS, GS, DirectionFlag) = unknown_1CFC_20EA_1F0AA();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, DX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_20F8_1F0B8() {
        CheckExternalEvents(cs2, 0x20F8);
        Stack.Push16(DS);
        Stack.Push16(ES);
        DS = CsGlobals.Word209B;
        ES = CsGlobals.Word2097;
        Stack.Push16(CS);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, _, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0x2108, () => unknown_1CFC_1759_1E719());
        ES = Stack.Pop16();
        DS = Stack.Pop16();
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, ushort result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_1CFC_217F_1F13F() {
        byte flagOperand_217F = 0;
        CheckExternalEvents(cs2, 0x217F);
        flagOperand_217F = DsGlobals.Byte0196;
        Alu8.Sub(flagOperand_217F, 0);
        if (flagOperand_217F != 0) {
            NearReturn();
            return (EAX, ECX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag);
        }
        VerifySpeculativeEntryOrFail(cs2, 0x2186, Signature_2186_call);
        NearCall(cs2, 0x2189, unknown_1CFC_20D4_1F094Entry);
        throw FailAsUntested("Untested return from call at 1CFC:2186");
    }

    public virtual Action unknown_1CFC_217F_1F13F_Asm() {
        (EAX, ECX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_217F_1F13F();
        return Returned;
    }

    /// <summary>Inputs: AX, EDX, BX, EBP, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, ushort result6, uint result7, ushort result8, ushort result9, bool result10) unknown_1CFC_2245_1F205() {
        CheckExternalEvents(cs2, 0x2245);
        CsGlobals.Word217D = AX;
        do {
            CheckExternalEvents(cs2, 0x2249);
            BX = Alu16.Xor(BX, BX);
            do {
                CheckExternalEvents(cs2, 0x224B);
                Stack.Push16(BX);
                Stack.Push16(DX);
                Stack.Push16(SsUInt16[BP]);
                SI = (ushort)(0x05B4 + BX + BX + BX);
                DI = SI;
                AX = CsGlobals.Word217D;
                Stack.Push16(AX);
                CX = AX;
                CX += CX;
                CX = Alu16.Add(CX, AX);
                do {
                    CheckExternalEvents(cs2, 0x2266);
                    AL = UInt8[DS, SI];
                    CarryFlag = AL < DH;
                    AL -= DH;
                    if ((sbyte)AL < 0) {
                        CarryFlag = false;
                        AL = 0;
                    }
                    UInt8[DS, SI] = AL;
                    SI = Alu16.Inc(SI);
                    CX--;
                } while (CX != 0);
                CX = Stack.Pop16();
                DX = DI;
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0x2279, () => unknown_1CFC_0AE8_1DAA8());
                BX = Stack.Pop16();
                (EAX, ECX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x227D, () => unknown_1CFC_217F_1F13F());
                DX = Stack.Pop16();
                BX = Stack.Pop16();
                AX = CsGlobals.Word217D;
                BX += AX;
                Alu16.Sub(BX, 0x00FF);
            } while (BX < 0x00FF);
            DL = Alu8.Dec(DL);
        } while (DL != 0);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, SI, EDI, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_2245_1F205_Asm() {
        (EAX, ECX, EDX, EBX, EBP, SI, EDI, FS, GS, DirectionFlag) = unknown_1CFC_2245_1F205();
        return Returned;
    }

    /// <summary>Inputs: CX, EBX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBX, EBP, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_238D_1F34D() {
        CheckExternalEvents(cs2, 0x238D);
        NearCall(cs2, 0x2390, unknown_1CFC_23A9_1F369Entry);
        CsGlobals.Word238B = 0x23CA;
        Stack.Push16(CX);
        Stack.Push16(SI);
        Stack.Push16(BX);
        Stack.Push16(BP);
        DX = 0x00B0;
        BX = 0x005B;
        NearCall(cs2, 0x23A4, unknown_1CFC_2446_1F406Entry);
        (BP, BX, SI, CX) = Stack.Restore4();
        return NearRet();
    }

    /// <summary>Inputs: CX, EBX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: CX, EBX, BP, ESI. Changes: all.</summary>
    public virtual Action unknown_1CFC_23A9_1F369() {
        CheckExternalEvents(cs2, 0x23A9);
        Stack.Save(CX, SI);
        CX = Alu16.Sub(CX, 8);
        if (CX != 0) {
            Stack.Push16(BX);
            Stack.Push16(BP);
            SI = Alu16.Sub(SI, 1);
            CsGlobals.Word238B = 0x240F;
            DX = 0x00B0;
            BX = 0x005B;
            NearCall(cs2, 0x23C5, unknown_1CFC_2446_1F406Entry);
            (BP, BX) = Stack.Restore2();
        }
        (SI, CX) = Stack.Restore2();
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_1CFC_23CA_1F38A() {
        ushort word1 = 0;
        ushort word2;
        CheckExternalEvents(cs2, 0x23CA);
        Stack.Push16(BX);
        word1 = (ushort)(0x005B - BX);
        if ((short)word1 >= 0) {
            word1 >>= 1;
            BX = (ushort)(0x005B - word1);
        }
        AX = (ushort)(BX - 0x0047);
        Alu16.Sub(AX, 0x004E);
        if (AX >= 0x004E) {
            return unknown_1CFC_240D_1F3CD();
        }
        Alu16.Sub(DX, 0x0140);
        if (DX >= 0x0140) {
            return unknown_1CFC_240D_1F3CD();
        }
        Stack.Push16(CX);
        Stack.Push16(DI);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x23EE, () => unknown_1CFC_0B99_1DB59());
        AL = UInt8[DS, DI];
        AH = AL;
        AL = Alu8.Add(AL, 0x10);
        if ((sbyte)AL < 0) {
            AL = AH;
            word2 = AX;
            EAX = Alu32.Shl(EAX, 0x10);
            AX = word2;
            CX = 4;
            do {
                CheckExternalEvents(cs2, 0x2403);
                UInt32[ES, DI] = EAX;
                DI += (ushort)(DirectionFlag ? -4 : 4);
                DI = Alu16.Add(DI, 0x013C);
                CX--;
            } while (CX != 0);
        }
        (DI, CX) = Stack.Restore2();
        return unknown_1CFC_240D_1F3CD();
    }

    public virtual Action unknown_1CFC_23CA_1F38A_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_23CA_1F38A();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_1CFC_240F_1F3CF() {
        ushort word1 = 0;
        ushort index;
        CheckExternalEvents(cs2, 0x240F);
        Stack.Push16(BX);
        word1 = (ushort)(0x005B - BX);
        if ((short)word1 >= 0) {
            word1 >>= 1;
            BX = (ushort)(0x005B - word1);
        }
        AX = (ushort)(BX - 0x0047);
        Alu16.Sub(AX, 0x004E);
        if (AX >= 0x004E) {
            return unknown_1CFC_240D_1F3CD();
        }
        Alu16.Sub(DX, 0x0140);
        if (DX >= 0x0140) {
            return unknown_1CFC_240D_1F3CD();
        }
        Stack.Push16(CX);
        Stack.Push16(SI);
        Stack.Push16(DI);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x2434, () => unknown_1CFC_0B99_1DB59());
        CX = 4;
        do {
            CheckExternalEvents(cs2, 0x2437);
            index = DI;
            UInt32[ES, DI] = UInt32[DS, index];
            SI = (ushort)(index + (ushort)(DirectionFlag ? -4 : 4));
            DI += (ushort)(DirectionFlag ? -4 : 4);
            DI = Alu16.Add(DI, 0x013C);
            CX--;
        } while (CX != 0);
        (DI, SI, CX, BX) = Stack.Restore4();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_240F_1F3CF_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_240F_1F3CF();
        return Returned;
    }

    /// <summary>Inputs: CX, DX, EBX, ESI. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_2446_1F406() {
        ushort word1;
        ushort word2;
        ushort word3 = 0;
        ushort word4 = 0;
        unknown_1CFC_2446_1F406Frame frame = new(Memory, State.SegmentRegisters, SP);
        CheckExternalEvents(cs2, 0x2446);
        SP -= 0x0014;
        BP = SP;
        CsGlobals.Byte252D = 0;
        Stack.Push16(DX);
        AX = 0;
        DX = 0;
        AH = CL;
        DL = CH;
        Stack.Push16(AX);
        Stack.Push16(DX);
        AX = Alu16.Add(AX, AX);
        DX = (ushort)(DX + DX + (CarryFlag ? 1 : 0));
        AH += 2;
        DX = (ushort)(DX + (AH < 2 ? 1 : 0));
        frame.Local20 = AX;
        frame.Local18 = DX;
        AH -= 4;
        DX = (ushort)(DX - ((byte)(AH + 4) < 4 ? 1 : 0));
        frame.Local16 = AX;
        frame.Local14 = DX;
        word1 = Stack.Pop16();
        word2 = Stack.Pop16();
        (AX, DX) = Div16(divisor: SI, dividend: (uint)word1 << 16 | (uint)word2);
        (word2, DX) = Mul16(AX, AX);
        uint dxAx_2480 = (uint)(ushort)(byte)(word2 >> 8) | (uint)(ushort)(byte)(DX >> 8) << 16 | (uint)(ushort)(DL << 8);
        AX = (ushort)dxAx_2480;
        DX = (ushort)(dxAx_2480 >> 16);
        frame.Local12 = AX;
        frame.Local10 = DX;
        AX = Alu16.Add(AX, AX);
        DX = (ushort)(DX + DX + (CarryFlag ? 1 : 0));
        frame.Local8 = AX;
        frame.Local6 = DX;
        DX = Stack.Pop16();
        DI = (ushort)(DX + CX);
        DX = Alu16.Sub(DX, CX);
        SI = BX;
        while (true) {
            CheckExternalEvents(cs2, 0x24B8);
            NearCall(cs2, 0x24BB, unknown_1CFC_252E_1F4EEEntry);
            word2 = SsUInt16[BP + 8];
            SsUInt16[BP] = Alu16.Sub(SsUInt16[BP], word2);
            word3 = SsUInt16[BP + 0x0A];
            SsUInt16[BP + 2] = Alu16.Sbb(SsUInt16[BP + 2], word3);
            if (CarryFlag) {
                DX++;
                DI--;
                word2 = SsUInt16[BP + 4];
                SsUInt16[BP] = Alu16.Add(SsUInt16[BP], word2);
                word3 = SsUInt16[BP + 6];
                SsUInt16[BP + 2] = Alu16.Adc(SsUInt16[BP + 2], word3);
                if (!CarryFlag) {
                    break;
                }
                SsUInt16[BP + 4] = Alu16.Sub(SsUInt16[BP + 4], 0x0200);
                SsUInt16[BP + 6] = (ushort)(SsUInt16[BP + 6] - (CarryFlag ? 1 : 0));
            }
            word2 = SsUInt16[BP + 0x0C];
            SsUInt16[BP + 8] = Alu16.Add(SsUInt16[BP + 8], word2);
            AX = SsUInt16[BP + 0x0E];
            SsUInt16[BP + 0x0A] = Alu16.Adc(SsUInt16[BP + 0x0A], AX);
            BX++;
            SI = Alu16.Dec(SI);
        }
        SsUInt16[BP + 4] = Alu16.Sub(SsUInt16[BP + 4], 0x0200);
        SsUInt16[BP + 6] = (ushort)(SsUInt16[BP + 6] - (CarryFlag ? 1 : 0));
        word2 = SsUInt16[BP + 0x0C];
        SsUInt16[BP + 8] = Alu16.Add(SsUInt16[BP + 8], word2);
        word4 = SsUInt16[BP + 0x0E];
        SsUInt16[BP + 0x0A] = Alu16.Adc(SsUInt16[BP + 0x0A], word4);
        do {
            CheckExternalEvents(cs2, 0x24EE);
            AX = word4;
            NearCall(cs2, 0x24F1, unknown_1CFC_252E_1F4EEEntry);
            DX++;
            DI--;
            word2 = SsUInt16[BP + 4];
            SsUInt16[BP] = Alu16.Add(SsUInt16[BP], word2);
            word4 = SsUInt16[BP + 6];
            SsUInt16[BP + 2] = Alu16.Adc(SsUInt16[BP + 2], word4);
            if (CarryFlag) {
                BX++;
                SI--;
                word2 = SsUInt16[BP + 8];
                SsUInt16[BP] = Alu16.Sub(SsUInt16[BP], word2);
                AX = SsUInt16[BP + 0x0A];
                SsUInt16[BP + 2] = (ushort)(SsUInt16[BP + 2] - AX - (CarryFlag ? 1 : 0));
                word2 = SsUInt16[BP + 0x0C];
                SsUInt16[BP + 8] = Alu16.Add(SsUInt16[BP + 8], word2);
                word4 = SsUInt16[BP + 0x0E];
                SsUInt16[BP + 0x0A] = (ushort)(SsUInt16[BP + 0x0A] + word4 + (CarryFlag ? 1 : 0));
            }
            SsUInt16[BP + 4] = Alu16.Sub(SsUInt16[BP + 4], 0x0200);
            SsUInt16[BP + 6] = Alu16.Sbb(SsUInt16[BP + 6], 0);
        } while (!SignFlag);
        AX = word4;
        NearCall(cs2, 0x2529, unknown_1CFC_252E_1F4EEEntry);
        SP = Alu16.Add(SP, 0x0014);
        return NearRet();
    }

    public readonly struct unknown_1CFC_2446_1F406Frame(IMemory memory, SegmentRegisters segmentRegisters, ushort entrySp) {
        private readonly GeneratedStackFrame _slots = new(memory, segmentRegisters, entrySp);

        /// <summary>Word at SS:[entry SP - 0x0014].</summary>
        public ushort Local20 { get => _slots.GetWord(-0x0014); set => _slots.SetWord(-0x0014, value); }

        /// <summary>Word at SS:[entry SP - 0x0012].</summary>
        public ushort Local18 { get => _slots.GetWord(-0x0012); set => _slots.SetWord(-0x0012, value); }

        /// <summary>Word at SS:[entry SP - 0x0010].</summary>
        public ushort Local16 { get => _slots.GetWord(-0x0010); set => _slots.SetWord(-0x0010, value); }

        /// <summary>Word at SS:[entry SP - 0x000E].</summary>
        public ushort Local14 { get => _slots.GetWord(-0x000E); set => _slots.SetWord(-0x000E, value); }

        /// <summary>Word at SS:[entry SP - 0x000C].</summary>
        public ushort Local12 { get => _slots.GetWord(-0x000C); set => _slots.SetWord(-0x000C, value); }

        /// <summary>Word at SS:[entry SP - 0x000A].</summary>
        public ushort Local10 { get => _slots.GetWord(-0x000A); set => _slots.SetWord(-0x000A, value); }

        /// <summary>Word at SS:[entry SP - 0x0008].</summary>
        public ushort Local8 { get => _slots.GetWord(-0x0008); set => _slots.SetWord(-0x0008, value); }

        /// <summary>Word at SS:[entry SP - 0x0006].</summary>
        public ushort Local6 { get => _slots.GetWord(-0x0006); set => _slots.SetWord(-0x0006, value); }
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_252E_1F4EE() {
        CheckExternalEvents(cs2, 0x252E);
        CsGlobals.Byte252D += 1;
        AL = CsGlobals.Byte252D;
        AL = Alu8.And(AL, 3);
        if (AL == 0) {
            goto L_254F;
        }
        Alu8.Sub(AL, 2);
        if (AL < 2) {
            goto L_2555;
        }
        if (AL == 2) {
            goto L_255F;
        }
        (DX, DI) = (DI, DX);
        (BX, SI) = (SI, BX);
        switch (CsGlobals.Word238B) {
            case 0x23CA:
                NearCall(cs2, 0x254A, unknown_1CFC_23CA_1F38A_AsmEntry);
                break;
            case 0x240F:
                NearCall(cs2, 0x254A, unknown_1CFC_240F_1F3CF_AsmEntry);
                break;
            default:
                throw FailAsUntested($"Untested near call target 0x{CsGlobals.Word238B:X4} at 1CFC:2545");
        }
        (BX, SI) = (SI, BX);
        (DX, DI) = (DI, DX);
        return NearRet();
    L_255F:
        (BX, SI) = (SI, BX);
        switch (CsGlobals.Word238B) {
            case 0x23CA:
                NearCall(cs2, 0x2566, unknown_1CFC_23CA_1F38A_AsmEntry);
                break;
            case 0x240F:
                NearCall(cs2, 0x2566, unknown_1CFC_240F_1F3CF_AsmEntry);
                break;
            default:
                throw FailAsUntested($"Untested near call target 0x{CsGlobals.Word238B:X4} at 1CFC:2561");
        }
        (BX, SI) = (SI, BX);
        return NearRet();
    L_2555:
        (DX, DI) = (DI, DX);
        switch (CsGlobals.Word238B) {
            case 0x23CA:
                NearCall(cs2, 0x255C, unknown_1CFC_23CA_1F38A_AsmEntry);
                break;
            case 0x240F:
                NearCall(cs2, 0x255C, unknown_1CFC_240F_1F3CF_AsmEntry);
                break;
            default:
                throw FailAsUntested($"Untested near call target 0x{CsGlobals.Word238B:X4} at 1CFC:2557");
        }
        (DX, DI) = (DI, DX);
        return NearRet();
    L_254F:
        switch (CsGlobals.Word238B) {
            case 0x23CA:
                NearCall(cs2, 0x2554, unknown_1CFC_23CA_1F38A_AsmEntry);
                break;
            case 0x240F:
                NearCall(cs2, 0x2554, unknown_1CFC_240F_1F3CF_AsmEntry);
                break;
            default:
                throw FailAsUntested($"Untested near call target 0x{CsGlobals.Word238B:X4} at 1CFC:254F");
        }
        return NearRet();
    }

    /// <summary>Inputs: BP. Outputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_2DBE_1FD7E() {
        CheckExternalEvents(cs2, 0x2DBE);
        BX = SsUInt16[BP];
    L_2DC1:
        while (true) {
            CheckExternalEvents(cs2, 0x2DC1);
            SI = 0x2DB4;
            do {
                CheckExternalEvents(cs2, 0x2DC4);
                AX = UInt16[CS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                AX = Alu16.Or(AX, AX);
                if ((short)AX < 0) {
                    goto L_2DC1;
                }
                Stack.Push16(SI);
                SI = AX;
                NearCall(cs2, 0x2DD0, unknown_1CFC_2EC6_1FE86Entry);
                SI = Stack.Pop16();
            } while (CarryFlag);
            break;
        }
        return NearRet();
    }

    /// <summary>Inputs: BP. Outputs: BP. Changes: all.</summary>
    public virtual Action unknown_1CFC_2DF6_1FDB6() {
        CheckExternalEvents(cs2, 0x2DF6);
        BX = SsUInt16[BP];
    L_2DF9:
        while (true) {
            CheckExternalEvents(cs2, 0x2DF9);
            SI = 0x2DD4;
            do {
                CheckExternalEvents(cs2, 0x2DFC);
                AX = UInt16[CS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                AX = Alu16.Or(AX, AX);
                if ((short)AX < 0) {
                    goto L_2DF9;
                }
                Stack.Push16(SI);
                SI = AX;
                NearCall(cs2, 0x2E08, unknown_1CFC_2E8E_1FE4EEntry);
                SI = Stack.Pop16();
            } while (CarryFlag);
            break;
        }
        return NearRet();
    }

    /// <summary>Inputs: BP. Outputs: BP. Changes: all.</summary>
    public virtual Action unknown_1CFC_2E2E_1FDEE() {
        CheckExternalEvents(cs2, 0x2E2E);
        BX = SsUInt16[BP];
    L_2E31:
        while (true) {
            CheckExternalEvents(cs2, 0x2E31);
            SI = 0x2E0C;
            do {
                CheckExternalEvents(cs2, 0x2E34);
                AX = UInt16[CS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                AX = Alu16.Or(AX, AX);
                if ((short)AX < 0) {
                    goto L_2E31;
                }
                Stack.Push16(SI);
                SI = AX;
                NearCall(cs2, 0x2E40, unknown_1CFC_2E44_1FE04Entry);
                SI = Stack.Pop16();
            } while (CarryFlag);
            break;
        }
        return NearRet();
    }

    /// <summary>Inputs: CX, EBX, EBP, SI, ES, DS, FS, GS, DF. Outputs: CX, EBX, EBP, ES, DS, FS, GS, CF, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_2E44_1FE04() {
        ushort word1;
        ushort index;
        CheckExternalEvents(cs2, 0x2E44);
        Stack.Push16(CX);
        DI = CsGlobals.Word0198;
        SI = Alu16.Add(SI, DI);
        CX = Alu16.Shr(CX, 3);
        while (true) {
            CheckExternalEvents(cs2, 0x2E4F);
            Stack.Push16(CX);
            Stack.Push16(SI);
            Stack.Push16(DI);
            CX = 0x0028;
            do {
                CheckExternalEvents(cs2, 0x2E55);
                AL = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                SI = Alu16.Add(SI, 7);
                AH = AL;
                word1 = AX;
                EAX = Alu32.Shl(EAX, 0x10);
                AX = word1;
                DX = 8;
                do {
                    CheckExternalEvents(cs2, 0x2E66);
                    UInt32[ES, DI] = EAX;
                    index = (ushort)(DI + (ushort)(DirectionFlag ? -4 : 4));
                    UInt32[ES, index] = EAX;
                    DI = (ushort)(index + (ushort)(DirectionFlag ? -4 : 4));
                    DI = Alu16.Add(DI, 0x0138);
                    DX = Alu16.Dec(DX);
                } while (DX != 0);
                DI = Alu16.Sub(DI, 0x09F8);
                CX--;
            } while (CX != 0);
            DI = Stack.Pop16();
            SI = Stack.Pop16();
            CX = Stack.Pop16();
            DI += 0x0A00;
            SI = Alu16.Add(SI, 0x0A00);
            CX--;
            if (CX == 0) {
                return unknown_1CFC_2E84_1FE44_Asm();
            }
        }
    }

    /// <summary>Inputs: CX, EBX, EBP, SI, ES, DS, FS, GS, DF. Outputs: CX, EBX, EBP, ES, DS, FS, GS, CF, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_2E8E_1FE4E() {
        ushort index;
        CheckExternalEvents(cs2, 0x2E8E);
        Stack.Push16(CX);
        CX >>= 2;
        DI = CsGlobals.Word0198;
        SI = Alu16.Add(SI, DI);
        do {
            CheckExternalEvents(cs2, 0x2E99);
            Stack.Push16(CX);
            Stack.Push16(SI);
            Stack.Push16(DI);
            CX = 0x0050;
            do {
                CheckExternalEvents(cs2, 0x2E9F);
                AL = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                SI = Alu16.Add(SI, 3);
                AH = AL;
                DX = 4;
                do {
                    CheckExternalEvents(cs2, 0x2EA8);
                    UInt16[ES, DI] = AX;
                    index = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                    UInt16[ES, index] = AX;
                    DI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
                    DI = Alu16.Add(DI, 0x013C);
                    DX = Alu16.Dec(DX);
                } while (DX != 0);
                DI = Alu16.Sub(DI, 0x04FC);
                CX--;
            } while (CX != 0);
            DI = Stack.Pop16();
            SI = Stack.Pop16();
            CX = Stack.Pop16();
            SI += 0x0500;
            DI = Alu16.Add(DI, 0x0500);
            CX--;
        } while (CX != 0);
        return unknown_1CFC_2E84_1FE44_Asm();
    }

    /// <summary>Inputs: CX, EDX, EBX, EBP, SI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, CF, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_2EC6_1FE86() {
        CheckExternalEvents(cs2, 0x2EC6);
        Stack.Push16(CX);
        DI = CsGlobals.Word0198;
        SI = Alu16.Add(SI, DI);
        CX = Alu16.Shr(CX, 1);
        do {
            CheckExternalEvents(cs2, 0x2ED0);
            Stack.Push16(CX);
            Stack.Push16(SI);
            Stack.Push16(DI);
            CX = 0x00A0;
            do {
                CheckExternalEvents(cs2, 0x2ED6);
                AL = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                SI = Alu16.Inc(SI);
                AH = AL;
                UInt16[ES, DI + 0x0140] = AX;
                UInt16[ES, DI] = AX;
                DI += (ushort)(DirectionFlag ? -2 : 2);
                CX--;
            } while (CX != 0);
            DI = Stack.Pop16();
            SI = Stack.Pop16();
            CX = Stack.Pop16();
            SI += 0x0280;
            DI = Alu16.Add(DI, 0x0280);
            CX--;
        } while (CX != 0);
        return unknown_1CFC_2E84_1FE44_Asm();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_3115_200D5() {
        ushort count2 = 0;
        ushort count3 = 0;
        ushort index = 0;
        ushort count = 0;
        CheckExternalEvents(cs2, 0x3115);
        Alu8.Sub(CL, 9);
        if (CL == 9) {
            index = CsGlobals.Word30C0;
            AX = Alu16.Xor(AX, AX);
            for (count = 0x12C0; count != 0; count--) {
                UInt16[ES, index] = AX;
                index += (ushort)(DirectionFlag ? -2 : 2);
            }
            DS = CsGlobals.Word2099;
            Stack.Push16(CS);
            DI = index;
            CX = count;
            NearCall(cs2, 0x30D7, unknown_1CFC_0A98_1DA58Entry);
            return NearRet();
        }
        CsGlobals.Word30BC = AX;
        DI = 0x7BC0;
        BP = 0x7D00;
        SI = 0x7BC0;
        BX = 0x7D00;
        DX = 0x004C;
        while (true) {
            CheckExternalEvents(cs2, 0x3135);
            DX--;
            if ((short)DX < 0) {
                goto L_3169;
            }
            for (count2 = 0x0050; count2 != 0; count2--) {
                UInt32[ES, DI] = UInt32[DS, SI];
                SI += (ushort)(DirectionFlag ? -4 : 4);
                DI += (ushort)(DirectionFlag ? -4 : 4);
            }
            (DI, BP) = (BP, DI);
            (SI, BX) = (BX, SI);
            CX = 0x0050;
            while (CX != 0) {
                UInt32[ES, DI] = UInt32[DS, SI];
                SI += (ushort)(DirectionFlag ? -4 : 4);
                DI += (ushort)(DirectionFlag ? -4 : 4);
                CX--;
            }
            (DI, BP) = (BP, DI);
            (SI, BX) = (BX, SI);
            AL--;
            if (AL == 0) {
                CX = 0x0140;
                DL = Alu8.Sub(DL, AH);
                if (CarryFlag || ZeroFlag) {
                    break;
                }
                do {
                    CheckExternalEvents(cs2, 0x3157);
                    SI -= CX;
                    BX = Alu16.Add(BX, CX);
                    AH = Alu8.Dec(AH);
                } while (AH != 0);
                AX = CsGlobals.Word30BC;
            }
            SI -= 0x0280;
            DI = Alu16.Sub(DI, 0x0280);
        }
        DI -= 0x0280;
    L_3169:
        BX = DI;
        ushort temp_316B = BX;
        BX = CsGlobals.Word30C0;
        CsGlobals.Word30C0 = temp_316B;
        EAX = Alu32.Xor(EAX, EAX);
        while (true) {
            CheckExternalEvents(cs2, 0x3173);
            Alu16.Sub(BX, DI);
            if ((short)BX > (short)DI) {
                break;
            }
            count3 = 0x0050;
            (BP, DI) = (DI, BP);
            while (count3 != 0) {
                UInt32[ES, DI] = EAX;
                DI += (ushort)(DirectionFlag ? -4 : 4);
                count3--;
            }
            (BP, DI) = (DI, BP);
            CX = count3;
            CL = 0x50;
            while (CX != 0) {
                UInt32[ES, DI] = EAX;
                DI += (ushort)(DirectionFlag ? -4 : 4);
                CX--;
            }
            DI = Alu16.Sub(DI, 0x0280);
        }
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, FS, GS, CF, ZF, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_1CFC_0A95_1DA55() {
        CheckExternalEvents(cs2, 0x0A95);
        DS = Stack.Pop16();
        return unknown_1CFC_0AE5_1DAA5();
    }

}
