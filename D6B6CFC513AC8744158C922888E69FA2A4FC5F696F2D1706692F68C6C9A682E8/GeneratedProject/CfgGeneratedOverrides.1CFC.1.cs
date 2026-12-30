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
        ushort word2;
        CheckExternalEvents(cs2, 0x010F);
        if ((short)DI >= 0) {
            AX = DI;
            BP = 0x0100;
            Alu16.And(AX, 0x6000);
            if ((AX & 0x6000) == 0) {
                AX &= 0x01FF;
                AuxiliaryFlag = AluFlags.AddAuxiliary16(AX, 3);
                AX = (ushort)((ushort)(AX + 3) >> 1);
                AX = Alu16.Shr(AX, 1);
                CsGlobals.Word1312 = AX;
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x0DEB, () => unknown_1CFC_0BB3_1DB73());
                DH = CH;
                CH = Alu8.Xor(CH, CH);
                DL = 0x0F;
                return unknown_1CFC_1311_1E2D1_Asm();
            }
            return unknown_1CFC_0D21_1DCE1_Asm();
        }
        word1 = (ushort)(DI & 0x1FFF);
        CsGlobals.Word0D1D = word1;
        AuxiliaryFlag = AluFlags.AddAuxiliary16(word1, 3);
        AX = (ushort)((ushort)(word1 + 3) >> 2);
        AX = Alu16.Shl(AX, 1);
        BP = AX;
        AX = DI;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x0E0D, () => unknown_1CFC_0BB3_1DB73());
        DH = CH;
        CH = 0;
        DL = 0x0F;
        BX = CX;
        if ((AX & 0x4000) == 0) {
            CsGlobals.Word0BD8 = BP;
            Alu16.And(AX, 0x2000);
            if ((AX & 0x2000) != 0) {
                CsGlobals.Byte0BDF = 0xEF;
                AH = (byte)(BL - 1);
                word2 = (ushort)((byte)(AX >> 8) << 8);
                AL = 0;
                CX = (ushort)(word2 >> 2);
                DI += AX;
                DI = Alu16.Add(DI, CX);
            }
            return unknown_1CFC_0BE2_1DBA2_Asm();
        }
        CsGlobals.Word0C72 = BP;
        if ((AX & 0x2000) != 0) {
            CsGlobals.Byte0C79 = 0xEF;
            AH = (byte)(BL - 1);
            word2 = (ushort)((byte)(AX >> 8) << 8);
            AL = 0;
            CX = (ushort)(word2 >> 2);
            DI = (ushort)(DI + AX + CX);
        }
        DI = Alu16.Add(DI, CsGlobals.Word0D1D);
        DI = Alu16.Dec(DI);
        DirectionFlag = true;
        while (true) {
            CheckExternalEvents(cs2, 0x0C7C);
            AL = UInt8[DS, SI];
            SI++;
            if ((sbyte)AL < 0) {
                goto L_0CED;
            }
            CX = AX;
            CH = 0;
            CX++;
            BP = Alu16.Sub(BP, CX);
            while (true) {
                CheckExternalEvents(cs2, 0x0C8A);
                AL = UInt8[DS, SI];
                SI++;
                AX = (ushort)((byte)(AL & DL) | AL << 8);
                if (AL == 0) {
                    DI--;
                    CarryFlag = (AH & 1) != 0;
                    AH >>= 1;
                    if (AH == 0) {
                        goto L_0CBB;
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
                    goto L_0CBB;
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
                    goto L_0CA7;
                }
            L_0CBB:
                DI = Alu16.Dec(DI);
                CX--;
                if (CX == 0) {
                    break;
                }
            }
        L_0CA7:
            BP = Alu16.Or(BP, BP);
            if (BP != 0) {
                continue;
            }
            BX = Alu16.Dec(BX);
            if (BX != 0) {
                goto L_0C71;
            }
            else {
                break;
            }
        L_0CED:
            AH = 0;
            CX = (ushort)(0x0101 - AX);
            BP -= CX;
            AL = UInt8[DS, SI];
            SI++;
            AX <<= 1;
            if (AX == 0) {
                goto L_0CC0;
            }
            AX <<= 3;
            AL >>= 1;
            if (AL == 0) {
                goto L_0CCB;
            }
            AL >>= 3;
            AL += DH;
            AH = Alu8.Or(AH, AH);
            if (AH == 0) {
                goto L_0CDA;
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
            goto L_0CDE;
        L_0CDA:
            do {
                CheckExternalEvents(cs2, 0x0CDA);
                VerifySpeculativeEntryOrFail(cs2, 0x0CDA, Signature_0CDA_stos);
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                VerifySpeculativeRunOrFail(cs2, 0x0CDB, SpeculativeRun_0CDB);
                DI = Alu16.Dec(DI);
                CX--;
            } while (CX != 0);
        L_0CDE:
            BP = Alu16.Or(BP, BP);
            if (BP != 0) {
                continue;
            }
            else {
                goto L_0CE2;
            }
        L_0CCB:
            VerifySpeculativeRunOrFail(cs2, 0x0CCB, SpeculativeRun_0CCB);
            AL = AH;
            AL = Alu8.Add(AL, DH);
            do {
                CheckExternalEvents(cs2, 0x0CCF);
                VerifySpeculativeRunOrFail(cs2, 0x0CCF, SpeculativeRun_0CCF);
                DI = Alu16.Dec(DI);
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                VerifySpeculativeEntryOrFail(cs2, 0x0CD1, Signature_0CD1_loop);
                CX--;
            } while (CX != 0);
            VerifySpeculativeRunOrFail(cs2, 0x0CD3, SpeculativeRun_0CD3);
            BP = Alu16.Or(BP, BP);
            if (BP != 0) {
                continue;
            }
            VerifySpeculativeEntryOrFail(cs2, 0x0CD7, Signature_0CD7_jmp);
            goto L_0CE2;
        L_0CC0:
            CX <<= 1;
            DI -= CX;
            BP = Alu16.Or(BP, BP);
            if (BP != 0) {
                continue;
            }
        L_0CE2:
            BX = Alu16.Dec(BX);
            if (BX == 0) {
                goto L_0CE5;
            }
        L_0C71:
            BP = UInt16[0x0001DC32];
            DI = (ushort)(DI + BP + BP);
            if (SelectorSignatureMatches(cs2, 0x0C78, Signature_0C78_add)) {
                goto L_0C78_4656;
            }
            if (!SelectorSignatureMatches(cs2, 0x0C78, Signature_0C78_sub)) {
                throw FailAsUntested("Untested code variant at 1CFC:0C78");
            }
            DI = Alu16.Sub(DI, 0x0140);
            continue;
        L_0C78_4656:
            DI = Alu16.Add(DI, 0x0140);
        }
        DirectionFlag = false;
        CsGlobals.Byte0C79 = 0xC7;
        return FarRet();
    L_0CE5:
        DirectionFlag = false;
        CsGlobals.Byte0C79 = 0xC7;
        return FarRet();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, DI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_0112_1D0D2() {
        byte byte3;
        byte byte1 = 0;
        byte byte2 = 0;
        ushort index;
        ushort word1;
        ushort word2;
        ushort flagOperand_1181 = 0;
        CheckExternalEvents(cs2, 0x0112);
        if ((short)DI < 0) {
            byte3 = UInt8[DS, SI - 1];
            CsGlobals.Byte0193 = byte3;
            DI &= 0x1FFF;
            CsGlobals.Word1312 = DI;
            DI = (ushort)((ushort)(DI + 3) >> 2);
            DI <<= 1;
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
                    CheckExternalEvents(cs2, 0x1130);
                    AL = UInt8[DS, SI];
                    SI += (ushort)(DirectionFlag ? -1 : 1);
                    if ((sbyte)AL < 0) {
                        goto L_1140;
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
                L_1140:
                    CX = (ushort)(0x0101 - AX);
                    SI++;
                    BP = Alu16.Sub(BP, CX);
                    if (BP == 0) {
                        goto L_114A;
                    }
                }
            L_114A:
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
                    CsGlobals.Word0E6B = AX;
                    CsGlobals.Word0E6D = 0;
                    AX = SsUInt16[BP];
                    AX = Alu16.Sub(AX, DX);
                    if (!ZeroFlag && SignFlag == OverflowFlag) {
                        CsGlobals.Word0E6D = AX;
                        DI = Alu16.Sub(DI, AX);
                        if (ZeroFlag || SignFlag != OverflowFlag) {
                            return FarRet();
                        }
                        DX = Alu16.Add(DX, AX);
                    }
                    CsGlobals.Word0E6F = DI;
                    (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x11D2, () => unknown_1CFC_0BB3_1DB73());
                    DX = CsGlobals.Word0192;
                    BX = CX;
                    CX = Alu16.Xor(CX, CX);
                    while (true) {
                        CheckExternalEvents(cs2, 0x0F7D);
                        AuxiliaryFlag = false;
                        BP = CsGlobals.Word0E6D;
                        if (BP != 0) {
                            BP = Alu16.Shr(BP, 1);
                            Stack.Push16(FlagRegister16);
                            if (CX == 0) {
                                goto L_0F9B;
                            }
                            if ((sbyte)DL < 0) {
                                goto L_0FC4;
                            }
                            goto L_0FA7;
                        L_0F9B:
                            CheckExternalEvents(cs2, 0x0F9B);
                            AL = UInt8[DS, SI];
                            SI += (ushort)(DirectionFlag ? -1 : 1);
                            AH = 0;
                            DL = AL;
                            if ((sbyte)AL < 0) {
                                goto L_0FBE;
                            }
                            CX = (ushort)(AX + 1);
                        L_0FA7:
                            BP -= CX;
                            if ((ushort)(BP + CX) >= CX) {
                                goto L_0F99;
                            }
                            CX += BP;
                            SI += CX;
                            CX = (ushort)-BP;
                            BP = CsGlobals.Word0E6F;
                            FlagRegister16 = Stack.Pop16();
                            CheckExternalEvents(cs2, 0x0FB9);
                            if (!CarryFlag) {
                                goto L_0FF5;
                            }
                            byte2 = UInt8[DS, SI];
                            SI += (ushort)(DirectionFlag ? -1 : 1);
                            goto L_0FD9;
                        L_0F99:
                            SI = Alu16.Add(SI, CX);
                            goto L_0F9B;
                        L_0FBE:
                            CX = (ushort)(0x0101 - AX);
                            SI++;
                        L_0FC4:
                            BP = Alu16.Sub(BP, CX);
                            if ((ushort)(BP + CX) >= CX) {
                                goto L_0F9B;
                            }
                            AH = 0;
                            CX = (ushort)-BP;
                            BP = CsGlobals.Word0E6F;
                            FlagRegister16 = Stack.Pop16();
                            CheckExternalEvents(cs2, 0x0FD4);
                            if (!CarryFlag) {
                                goto L_0FF5;
                            }
                            byte2 = UInt8[DS, SI - 1];
                        L_0FD9:
                            AL = (byte)(byte2 >> 4);
                            if (AL == 0) {
                                goto L_0FE8;
                            }
                            AL += DH;
                            UInt8[ES, DI] = AL;
                        L_0FE8:
                            DI++;
                            CX--;
                            AuxiliaryFlag = AluFlags.SubAuxiliary16(BP, 1);
                            BP--;
                            if (BP != 0) {
                                goto L_0FF5;
                            }
                            BP = CsGlobals.Word0E6B;
                            goto L_10BB;
                        }
                        else {
                            BP = CsGlobals.Word0E6F;
                        }
                    L_0FF5:
                        BP = Alu16.Shr(BP, 1);
                        Stack.Push16(FlagRegister16);
                        if (CX == 0) {
                            goto L_1001;
                        }
                        if ((sbyte)DL >= 0) {
                            goto L_100D;
                        }
                        goto L_1056;
                    L_1001:
                        CheckExternalEvents(cs2, 0x1001);
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        AH = 0;
                        DL = AL;
                        if ((sbyte)AL < 0) {
                            goto L_1050;
                        }
                        CX = (ushort)(AX + 1);
                    L_100D:
                        BP = Alu16.Sub(BP, CX);
                        if ((ushort)(BP + CX) < CX) {
                            CX = Alu16.Add(CX, BP);
                            if (CX == 0) {
                                goto L_1030;
                            }
                        }
                        while (true) {
                            CheckExternalEvents(cs2, 0x1015);
                            AL = UInt8[DS, SI];
                            SI += (ushort)(DirectionFlag ? -1 : 1);
                            AX = (ushort)((byte)(AL & 0x0F) | AL << 8);
                            if (AL == 0) {
                                DI++;
                                CarryFlag = (AH & 1) != 0;
                                AH >>= 1;
                                if (AH == 0) {
                                    goto L_104B;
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
                                goto L_104B;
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
                                goto L_1030;
                            }
                        L_104B:
                            DI = Alu16.Inc(DI);
                            CX--;
                            if (CX == 0) {
                                break;
                            }
                        }
                    L_1030:
                        BP = Alu16.Or(BP, BP);
                        if ((short)BP >= 0) {
                            goto L_1001;
                        }
                        CX = (ushort)-BP;
                        BP = CsGlobals.Word0E6B;
                        AH = 0;
                        FlagRegister16 = Stack.Pop16();
                        CheckExternalEvents(cs2, 0x1040);
                        if (!CarryFlag) {
                            goto L_10BB;
                        }
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        goto L_10AD;
                    L_1050:
                        CX = (ushort)(0x0101 - AX);
                        SI++;
                    L_1056:
                        BP -= CX;
                        if ((ushort)(BP + CX) < CX) {
                            CX += BP;
                            if (CX == 0) {
                                goto L_1095;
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
                                    CheckExternalEvents(cs2, 0x108B);
                                    DI = Alu16.Inc(DI);
                                    UInt8[ES, DI] = AL;
                                    DI += (ushort)(DirectionFlag ? -1 : 1);
                                    CX--;
                                } while (CX != 0);
                            }
                            else {
                                AL >>= 3;
                                AL += DH;
                                AH = Alu8.Or(AH, AH);
                                if (AH == 0) {
                                    goto L_1091;
                                }
                                AH += DH;
                                while (CX != 0) {
                                    UInt16[ES, DI] = AX;
                                    DI += (ushort)(DirectionFlag ? -2 : 2);
                                    CX--;
                                }
                                goto L_1095;
                            L_1091:
                                do {
                                    CheckExternalEvents(cs2, 0x1091);
                                    UInt8[ES, DI] = AL;
                                    DI += (ushort)(DirectionFlag ? -1 : 1);
                                    DI = Alu16.Inc(DI);
                                    CX--;
                                } while (CX != 0);
                            }
                        }
                    L_1095:
                        BP = Alu16.Or(BP, BP);
                        if ((short)BP < 0) {
                            goto L_109C;
                        }
                        goto L_1001;
                    L_109C:
                        AH = 0;
                        CX = (ushort)-BP;
                        BP = CsGlobals.Word0E6B;
                        FlagRegister16 = Stack.Pop16();
                        CheckExternalEvents(cs2, 0x10A8);
                        if (!CarryFlag) {
                            goto L_10BB;
                        }
                        AL = UInt8[DS, SI - 1];
                    L_10AD:
                        AL &= 0x0F;
                        if (AL != 0) {
                            AL += DH;
                            UInt8[ES, DI] = AL;
                        }
                        DI++;
                        CX--;
                        AuxiliaryFlag = AluFlags.SubAuxiliary16(BP, 1);
                        BP--;
                        if (BP == 0) {
                            goto L_10F1;
                        }
                    L_10BB:
                        BP = Alu16.Shr(BP, 1);
                        if (CX == 0) {
                            goto L_10C7;
                        }
                        if ((sbyte)DL < 0) {
                            goto L_10E7;
                        }
                        goto L_10D3;
                    L_10C7:
                        CheckExternalEvents(cs2, 0x10C7);
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        AH = 0;
                        DL = AL;
                        if ((sbyte)AL < 0) {
                            goto L_10E1;
                        }
                        CX = (ushort)(AX + 1);
                    L_10D3:
                        BP -= CX;
                        if ((ushort)(BP + CX) >= CX) {
                            goto L_10C5;
                        }
                        CX += BP;
                        SI += CX;
                        CX = (ushort)-BP;
                        goto L_10F1;
                    L_10C5:
                        SI = Alu16.Add(SI, CX);
                        goto L_10C7;
                    L_10E1:
                        CX = (ushort)(0x0101 - AX);
                        SI++;
                    L_10E7:
                        BP = Alu16.Sub(BP, CX);
                        if ((ushort)(BP + CX) >= CX) {
                            goto L_10C7;
                        }
                        AH = 0;
                        CX = (ushort)-BP;
                    L_10F1:
                        DI -= CsGlobals.Word0E6F;
                        CarryFlag = AluFlags.AddCarry16(DI, 0x0140);
                        DI += 0x0140;
                        BX = Alu16.Dec(BX);
                        if (BX == 0) {
                            break;
                        }
                    }
                    return FarRet();
                }
            }
            else {
                AX = SsUInt16[BP];
                AX = Alu16.Sub(AX, DX);
                if (ZeroFlag || SignFlag != OverflowFlag) {
                    CsGlobals.Word0BD8 = DI;
                    BP = DI;
                    (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x1176, () => unknown_1CFC_0BB3_1DB73());
                    BX = CX;
                    DX = CsGlobals.Word0192;
                    return unknown_1CFC_0BE2_1DBA2_Asm();
                }
                flagOperand_1181 = CsGlobals.Word1312;
                Alu16.Sub(AX, flagOperand_1181);
                if (AX < flagOperand_1181) {
                    BP = (ushort)((DI << 1) - AX);
                    CsGlobals.Word0E6F = BP;
                    CsGlobals.Word0E6D = AX;
                    DX = Alu16.Add(DX, AX);
                    (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x119C, () => unknown_1CFC_0BB3_1DB73());
                    DX = CsGlobals.Word0192;
                    BX = CX;
                    CX = Alu16.Xor(CX, CX);
                    while (true) {
                        CheckExternalEvents(cs2, 0x0E71);
                        BP = CsGlobals.Word0E6D;
                        BP = Alu16.Shr(BP, 1);
                        Stack.Push16(FlagRegister16);
                        if (CX == 0) {
                            goto L_0E83;
                        }
                        if ((sbyte)DL < 0) {
                            goto L_0EAC;
                        }
                        goto L_0E8F;
                    L_0E83:
                        CheckExternalEvents(cs2, 0x0E83);
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        AH = 0;
                        DL = AL;
                        if ((sbyte)AL < 0) {
                            goto L_0EA6;
                        }
                        CX = (ushort)(AX + 1);
                    L_0E8F:
                        BP -= CX;
                        if ((ushort)(BP + CX) >= CX) {
                            goto L_0E81;
                        }
                        CX += BP;
                        SI += CX;
                        CX = (ushort)-BP;
                        BP = CsGlobals.Word0E6F;
                        FlagRegister16 = Stack.Pop16();
                        CheckExternalEvents(cs2, 0x0EA1);
                        if (!CarryFlag) {
                            goto L_0ED5;
                        }
                        byte1 = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        goto L_0EC1;
                    L_0E81:
                        SI = Alu16.Add(SI, CX);
                        goto L_0E83;
                    L_0EA6:
                        CX = (ushort)(0x0101 - AX);
                        SI++;
                    L_0EAC:
                        BP = Alu16.Sub(BP, CX);
                        if ((ushort)(BP + CX) >= CX) {
                            goto L_0E83;
                        }
                        AH = 0;
                        CX = (ushort)-BP;
                        BP = CsGlobals.Word0E6F;
                        FlagRegister16 = Stack.Pop16();
                        CheckExternalEvents(cs2, 0x0EBC);
                        if (!CarryFlag) {
                            goto L_0ED5;
                        }
                        byte1 = UInt8[DS, SI - 1];
                    L_0EC1:
                        AL = (byte)(byte1 >> 4);
                        if (AL != 0) {
                            AL += DH;
                            UInt8[ES, DI] = AL;
                        }
                        DI++;
                        CX--;
                        AuxiliaryFlag = AluFlags.SubAuxiliary16(BP, 1);
                        BP--;
                        if (BP == 0) {
                            goto L_0F13;
                        }
                    L_0ED5:
                        BP = Alu16.Shr(BP, 1);
                        if (CX == 0) {
                            goto L_0EE0;
                        }
                        if ((sbyte)DL >= 0) {
                            goto L_0EEC;
                        }
                        goto L_0F37;
                    L_0EE0:
                        CheckExternalEvents(cs2, 0x0EE0);
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        AH = 0;
                        DL = AL;
                        if ((sbyte)AL < 0) {
                            goto L_0F31;
                        }
                        CX = (ushort)(AX + 1);
                    L_0EEC:
                        BP = Alu16.Sub(BP, CX);
                        if ((ushort)(BP + CX) < CX) {
                            CX = Alu16.Add(CX, BP);
                            if (CX == 0) {
                                goto L_0F0F;
                            }
                        }
                        while (true) {
                            CheckExternalEvents(cs2, 0x0EF4);
                            AL = UInt8[DS, SI];
                            SI += (ushort)(DirectionFlag ? -1 : 1);
                            AX = (ushort)((byte)(AL & 0x0F) | AL << 8);
                            if (AL == 0) {
                                DI++;
                                CarryFlag = (AH & 1) != 0;
                                AH >>= 1;
                                if (AH == 0) {
                                    goto L_0F2C;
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
                                goto L_0F2C;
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
                                goto L_0F0F;
                            }
                        L_0F2C:
                            DI = Alu16.Inc(DI);
                            CX--;
                            if (CX == 0) {
                                break;
                            }
                        }
                    L_0F0F:
                        BP = Alu16.Or(BP, BP);
                        if ((short)BP >= 0) {
                            goto L_0EE0;
                        }
                        else {
                            goto L_0F13;
                        }
                    L_0F31:
                        CX = (ushort)(0x0101 - AX);
                        SI++;
                    L_0F37:
                        BP -= CX;
                        if ((ushort)(BP + CX) < CX) {
                            CX += BP;
                            if (CX == 0) {
                                goto L_0F60;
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
                                    CheckExternalEvents(cs2, 0x0F71);
                                    DI = Alu16.Inc(DI);
                                    UInt8[ES, DI] = AL;
                                    DI += (ushort)(DirectionFlag ? -1 : 1);
                                    CX--;
                                } while (CX != 0);
                            }
                            else {
                                AL >>= 3;
                                AL += DH;
                                AH = Alu8.Or(AH, AH);
                                if (AH == 0) {
                                    goto L_0F77;
                                }
                                AH += DH;
                                while (CX != 0) {
                                    UInt16[ES, DI] = AX;
                                    DI += (ushort)(DirectionFlag ? -2 : 2);
                                    CX--;
                                }
                                goto L_0F60;
                            L_0F77:
                                do {
                                    CheckExternalEvents(cs2, 0x0F77);
                                    UInt8[ES, DI] = AL;
                                    DI += (ushort)(DirectionFlag ? -1 : 1);
                                    DI = Alu16.Inc(DI);
                                    CX--;
                                } while (CX != 0);
                            }
                        }
                    L_0F60:
                        BP = Alu16.Or(BP, BP);
                        if ((short)BP < 0) {
                            goto L_0F13;
                        }
                        goto L_0EE0;
                    L_0F13:
                        CX = (ushort)-BP;
                        DI -= CsGlobals.Word0E6F;
                        CarryFlag = AluFlags.AddCarry16(DI, 0x0140);
                        DI += 0x0140;
                        BX = Alu16.Dec(BX);
                        if (BX == 0) {
                            break;
                        }
                    }
                    return FarRet();
                }
            }
            return FarRet();
        }
        byte3 = UInt8[DS, SI - 1];
        CsGlobals.Byte0193 = byte3;
        CsGlobals.Word1312 = DI;
        DI = (ushort)((ushort)(DI + 3) >> 2);
        DI <<= 1;
        AX = SsUInt16[BP + 2];
        AX = Alu16.Sub(AX, BX);
        if (!ZeroFlag && SignFlag == OverflowFlag) {
            CX = Alu16.Sub(CX, AX);
            if (CarryFlag || ZeroFlag) {
                return FarRet();
            }
            BX = Alu16.Add(BX, AX);
            do {
                CheckExternalEvents(cs2, 0x1207);
                CarryFlag = AluFlags.AddCarry16(SI, DI);
                SI += DI;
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
        AX = (ushort)(DX + CsGlobals.Word1312);
        AX = Alu16.Sub(AX, SsUInt16[BP + 4]);
        if (!ZeroFlag && SignFlag == OverflowFlag) {
            CsGlobals.Word1312 = Alu16.Sub(CsGlobals.Word1312, AX);
            if (!ZeroFlag && SignFlag == OverflowFlag) {
                AX = SsUInt16[BP];
                AX = Alu16.Sub(AX, DX);
                if (ZeroFlag || SignFlag != OverflowFlag) {
                    word1 = CsGlobals.Word1312;
                    CsGlobals.Word1432 = word1;
                    AX = (ushort)((ushort)(word1 + 3) >> 1);
                    AL &= 0xFE;
                    DI = Alu16.Sub(DI, AX);
                    AX = DI;
                    CsGlobals.Byte1430 = AL;
                    (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x12AC, () => unknown_1CFC_0BB3_1DB73());
                    DX = CsGlobals.Word0192;
                    while (true) {
                        CheckExternalEvents(cs2, 0x1431);
                        BP = UInt16[0x0001E3F2];
                        Stack.Push16(DI);
                        BP = Alu16.Add(BP, DI);
                        do {
                            CheckExternalEvents(cs2, 0x1437);
                            AX = UInt16[DS, SI];
                            SI += (ushort)(DirectionFlag ? -2 : 2);
                            BL = AL;
                            AL &= DL;
                            if (AL == 0) {
                                goto L_1480;
                            }
                            AL += DH;
                            UInt8[ES, DI] = AL;
                            DI += (ushort)(DirectionFlag ? -1 : 1);
                            if (DI >= BP) {
                                break;
                            }
                            BL >>= 4;
                            if (BL == 0) {
                                goto L_1493;
                            }
                            AL = BL;
                            goto L_1451;
                        L_1480:
                            DI++;
                            if (DI >= BP) {
                                break;
                            }
                            AL |= BL;
                            if (AL == 0) {
                                goto L_1493;
                            }
                            AL >>= 4;
                        L_1451:
                            AL += DH;
                            UInt8[ES, DI] = AL;
                            DI += (ushort)(DirectionFlag ? -1 : 1);
                            if (DI >= BP) {
                                break;
                            }
                            AL = AH;
                            goto L_145A;
                        L_1493:
                            DI++;
                            if (DI >= BP) {
                                break;
                            }
                            AL = AH;
                            if (AL != 0) {
                                goto L_145A;
                            }
                            DI += 2;
                            goto L_1474;
                        L_145A:
                            AL &= DL;
                            if (AL == 0) {
                                goto L_14A3;
                            }
                            AL += DH;
                            UInt8[ES, DI] = AL;
                            DI += (ushort)(DirectionFlag ? -1 : 1);
                            if (DI >= BP) {
                                break;
                            }
                            AH >>= 1;
                            goto L_1467;
                        L_14A3:
                            DI++;
                            if (DI >= BP) {
                                break;
                            }
                            AH >>= 1;
                            if (AH == 0) {
                                goto L_14AC;
                            }
                        L_1467:
                            AH >>= 3;
                            if (AH == 0) {
                                goto L_14AC;
                            }
                            AL = (byte)(AH + DH);
                            UInt8[ES, DI] = AL;
                            DI += (ushort)(DirectionFlag ? -1 : 1);
                            goto L_1474;
                        L_14AC:
                            DI++;
                        L_1474:
                            Alu16.Sub(DI, BP);
                        } while (DI < BP);
                        DI = Stack.Pop16();
                        DI = Alu16.Add(DI, 0x0140);
                        CX--;
                        if (CX == 0) {
                            break;
                        }
                        SI = Alu16.Add(SI, (ushort)(short)Int8[0x0001E3F0]);
                    }
                    return FarRet();
                }
                CsGlobals.Word1312 = Alu16.Sub(CsGlobals.Word1312, AX);
                if (ZeroFlag || SignFlag != OverflowFlag) {
                    return FarRet();
                }
                Stack.Push16(CX);
                word2 = (ushort)(AX >> 1);
                SI += word2;
                Stack.Push16(SI);
                DX += AX;
                index = (ushort)((AX & 3) << 1);
                SI = UInt16[CS, index + 0x1309];
                AX = (ushort)((ushort)(AX + CsGlobals.Word1312 + 3) >> 1);
                AL &= 0xFE;
                DI -= AX;
                AX = DI;
                AX = Alu16.Add(AX, word2);
                UInt8[CS, SI + 2] = AL;
                AX = CsGlobals.Word1312;
                UInt16[CS, SI + 4] = AX;
                CX = word2;
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x12F2, () => unknown_1CFC_0BB3_1DB73());
                BP = SI;
                SI = Stack.Pop16();
                CX = Stack.Pop16();
                AX = (ushort)(BP - 0x1500);
                CsGlobals.Byte14FF = AL;
                DX = CsGlobals.Word0192;
                BP = Alu16.Add(BP, 3);
                switch (BP) {
                    case 0x14B2:
                        goto L_14B2;
                    case 0x1533:
                        goto L_1533;
                    case 0x154B:
                        goto L_154B;
                    case 0x1559:
                        break;
                    default:
                        throw FailAsUntested($"Untested near jump target 0x{BP:X4} at 1CFC:1307");
                }
            L_1559:
                CheckExternalEvents(cs2, 0x1559);
                Stack.Push16(DI);
                BP = (ushort)(9 + DI);
                AX = UInt16[DS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                AL = Alu8.And(AL, 0xF0);
                if (AL == 0) {
                    goto L_1514;
                }
                AL >>= 4;
                goto L_14D2;
            L_1514:
                CheckExternalEvents(cs2, 0x1514);
                DI++;
                Alu16.Sub(DI, BP);
                if (DI >= BP) {
                    goto L_14F9;
                }
                AL = AH;
                if (AL != 0) {
                    goto L_14DB;
                }
                VerifySpeculativeRunOrFail(cs2, 0x151F, SpeculativeRun_151F);
                DI = Alu16.Add(DI, 2);
                goto L_14F5;
            L_14F9:
                CheckExternalEvents(cs2, 0x14F9);
                DI = Stack.Pop16();
                DI = Alu16.Add(DI, 0x0140);
                if (SelectorSignatureMatches(cs2, 0x14FE, Signature_14FE_loop_19345)) {
                    CX--;
                    if (CX == 0) {
                        return FarRet();
                    }
                    SI += 3;
                    goto L_1533;
                }
                else {
                    if (SelectorSignatureMatches(cs2, 0x14FE, Signature_14FE_loop_19161)) {
                        CX--;
                        if (CX == 0) {
                            return FarRet();
                        }
                        SI += (ushort)(short)Int8[0x0001E50A];
                        goto L_154B;
                    }
                    else {
                        if (SelectorSignatureMatches(cs2, 0x14FE, Signature_14FE_loop_19382)) {
                            CX--;
                            if (CX == 0) {
                                return FarRet();
                            }
                            SI = Alu16.Add(SI, 0);
                            goto L_1559;
                        }
                        else {
                            if (!SelectorSignatureMatches(cs2, 0x14FE, Signature_14FE_loop_19307)) {
                                throw FailAsUntested("Untested code variant at 1CFC:14FE");
                            }
                            CX--;
                            if (CX == 0) {
                                return FarRet();
                            }
                            SI += 4;
                        }
                    }
                }
            L_14B2:
                BP = UInt16[0x0001E473];
                Stack.Push16(DI);
                BP += DI;
                goto L_14B8;
            L_154B:
                BP = UInt16[0x0001E50C];
                Stack.Push16(DI);
                BP += DI;
                AL = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                AH = AL;
                goto L_14DB;
            L_1533:
                Stack.Push16(DI);
                BP = (ushort)(3 + DI);
                AL = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                Alu8.Sub(AL, DL);
                if (AL <= DL) {
                    goto L_152D;
                }
                AL >>= 4;
                goto L_14F2;
            L_152D:
                CheckExternalEvents(cs2, 0x152D);
                DI = Alu16.Inc(DI);
            L_14F5:
                CheckExternalEvents(cs2, 0x14F5);
                Alu16.Sub(DI, BP);
                if (DI >= BP) {
                    goto L_14F9;
                }
            L_14B8:
                AX = UInt16[DS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                BL = AL;
                AL &= DL;
                if (AL == 0) {
                    goto L_1501;
                }
                AL += DH;
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                Alu16.Sub(DI, BP);
                if (DI >= BP) {
                    goto L_14F9;
                }
                BL >>= 3;
                BL = Alu8.Shr(BL, 1);
                if (BL == 0) {
                    goto L_1514;
                }
                AL = BL;
                goto L_14D2;
            L_1501:
                DI++;
                Alu16.Sub(DI, BP);
                if (DI >= BP) {
                    goto L_14F9;
                }
                AL = Alu8.Or(AL, BL);
                if (AL == 0) {
                    goto L_1514;
                }
                VerifySpeculativeRunOrFail(cs2, 0x150A, SpeculativeRun_150A);
                AL >>= 1;
                AL >>= 1;
                AL >>= 1;
                AL >>= 1;
            L_14D2:
                AL += DH;
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                Alu16.Sub(DI, BP);
                if (DI >= BP) {
                    goto L_14F9;
                }
                AL = AH;
            L_14DB:
                AL &= DL;
                if (AL == 0) {
                    goto L_1524;
                }
                AL += DH;
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                Alu16.Sub(DI, BP);
                if (DI >= BP) {
                    goto L_14F9;
                }
                AH >>= 1;
                goto L_14E8;
            L_1524:
                DI++;
                Alu16.Sub(DI, BP);
                if (DI >= BP) {
                    goto L_14F9;
                }
                AH = Alu8.Shr(AH, 1);
                if (AH != 0) {
                    goto L_152D;
                }
            L_14E8:
                AH >>= 2;
                AH = Alu8.Shr(AH, 1);
                if (AH == 0) {
                    goto L_152D;
                }
                AL = AH;
            L_14F2:
                AL = Alu8.Add(AL, DH);
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                goto L_14F5;
            }
        }
        else {
            AX = SsUInt16[BP];
            AX = Alu16.Sub(AX, DX);
            if (ZeroFlag || SignFlag != OverflowFlag) {
                AX = DI;
                AX = Alu16.Shr(AX, 1);
                CsGlobals.Word1312 = AX;
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x1237, () => unknown_1CFC_0BB3_1DB73());
                DX = CsGlobals.Word0192;
                return unknown_1CFC_1311_1E2D1_Asm();
            }
            CsGlobals.Word1312 = Alu16.Sub(CsGlobals.Word1312, AX);
            if (ZeroFlag || SignFlag != OverflowFlag) {
                return FarRet();
            }
            Stack.Push16(SI);
            DX += AX;
            index = (ushort)((AX & 3) << 1);
            SI = UInt16[CS, index + 0x127C];
            DI >>= 1;
            AX >>= 1;
            UInt8[CS, SI + 2] = AL;
            AX >>= 1;
            DI = Alu16.Sub(DI, AX);
            UInt16[CS, SI + 4] = DI;
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x1269, () => unknown_1CFC_0BB3_1DB73());
            BP = SI;
            SI = Stack.Pop16();
            AX = BP;
            AX = Alu16.Sub(AX, 0x13C4);
            CsGlobals.Byte13C3 = AL;
            DX = CsGlobals.Word0192;
            switch (BP) {
                case 0x1382:
                    goto L_1382;
                case 0x13F5:
                    goto L_13F5;
                case 0x140B:
                    goto L_140B;
                case 0x1417:
                    break;
                default:
                    throw FailAsUntested($"Untested near jump target 0x{BP:X4} at 1CFC:127A");
            }
        L_1417:
            CheckExternalEvents(cs2, 0x1417);
            SI += (ushort)(short)Int8[0x0001E3D9];
            BP = UInt16[0x0001E3DB];
            Stack.Push16(DI);
            AX = UInt16[DS, SI];
            SI += (ushort)(DirectionFlag ? -2 : 2);
            AL = Alu8.And(AL, 0xF0);
            if (AL == 0) {
                goto L_13D4;
            }
            AL >>= 4;
            goto L_139F;
        L_13D4:
            CheckExternalEvents(cs2, 0x13D4);
            DI++;
            AL = AH;
            AL = Alu8.Or(AL, AL);
            if (AL == 0) {
                goto L_13DB;
            }
        L_13A4:
            CheckExternalEvents(cs2, 0x13A4);
            AL &= DL;
            if (AL == 0) {
                AH >>= 1;
                if (AH == 0) {
                    goto L_13DB;
                }
                DI++;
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
                goto L_13EF;
            }
            AL = AH;
            goto L_13B7;
        L_13DB:
            CarryFlag = AluFlags.AddCarry16(DI, 2);
            DI += 2;
            BP = Alu16.Dec(BP);
            if (BP != 0) {
                goto L_1389;
            }
        L_13E1:
            CheckExternalEvents(cs2, 0x13E1);
            DI = Stack.Pop16();
            DI = Alu16.Add(DI, 0x0140);
        L_13C2_17882:
            CheckExternalEvents(cs2, 0x13C2);
            if (SelectorSignatureMatches(cs2, 0x13C2, Signature_13C2_loop_17925)) {
                CX--;
                if (CX != 0) {
                    goto L_13F5;
                }
            }
            else {
                if (SelectorSignatureMatches(cs2, 0x13C2, Signature_13C2_loop_17878)) {
                    CX--;
                    if (CX != 0) {
                        goto L_140B;
                    }
                }
                else {
                    if (SelectorSignatureMatches(cs2, 0x13C2, Signature_13C2_loop_17752)) {
                        CX--;
                        if (CX != 0) {
                            goto L_1417;
                        }
                    }
                    else {
                        if (!SelectorSignatureMatches(cs2, 0x13C2, Signature_13C2_loop_17895)) {
                            throw FailAsUntested("Untested code variant at 1CFC:13C2");
                        }
                        CX--;
                        if (CX != 0) {
                            goto L_1382;
                        }
                    }
                }
            }
            return FarRet();
        L_140B:
            SI = Alu16.Add(SI, (ushort)(short)Int8[0x0001E3CD]);
            BP = UInt16[0x0001E3CF];
            Stack.Push16(DI);
            AL = UInt8[DS, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            AH = AL;
            goto L_13A4;
        L_1382:
            SI += (ushort)(short)Int8[0x0001E344];
            BP = UInt16[0x0001E346];
            Stack.Push16(DI);
            goto L_1389;
        L_13F5:
            SI += (ushort)(short)Int8[0x0001E3B7];
            BP = UInt16[0x0001E3B9];
            Stack.Push16(DI);
            AL = UInt8[DS, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            CarryFlag = AL < DL;
            if (AL <= DL) {
                goto L_13EF;
            }
            AL >>= 4;
        L_13B7:
            AL += DH;
            UInt8[ES, DI] = AL;
            DI += (ushort)(DirectionFlag ? -1 : 1);
            BP--;
            if (BP != 0) {
                goto L_1389;
            }
            VerifySpeculativeRunOrFail(cs2, 0x13BD, SpeculativeRun_13BD);
            DI = Stack.Pop16();
            DI = Alu16.Add(DI, 0x0140);
            goto L_13C2_17882;
        L_13EF:
            DI++;
            BP = Alu16.Dec(BP);
            if (BP != 0) {
                goto L_1389;
            }
            goto L_13E1;
        L_1389:
            AX = UInt16[DS, SI];
            SI += (ushort)(DirectionFlag ? -2 : 2);
            BL = AL;
            AL &= DL;
            if (AL == 0) {
                goto L_13C5;
            }
            AuxiliaryFlag = AluFlags.AddAuxiliary8(AL, DH);
            AL += DH;
            UInt8[ES, DI] = AL;
            DI += (ushort)(DirectionFlag ? -1 : 1);
            BL >>= 3;
            BL = Alu8.Shr(BL, 1);
            if (BL == 0) {
                goto L_13D4;
            }
            AL = BL;
            goto L_139F;
        L_13C5:
            DI++;
            AL = Alu8.Or(AL, BL);
            if (AL == 0) {
                goto L_13D4;
            }
            VerifySpeculativeRunOrFail(cs2, 0x13CA, SpeculativeRun_13CA);
            AL >>= 1;
            AL >>= 1;
            AL >>= 1;
            AL >>= 1;
        L_139F:
            AL = Alu8.Add(AL, DH);
            UInt8[ES, DI] = AL;
            DI += (ushort)(DirectionFlag ? -1 : 1);
            AL = AH;
            goto L_13A4;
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
        return unknown_1CFC_1662_1E622_Asm();
    }

    /// <summary>Inputs: AL, ECX, EDX, EBP, SI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_011E_1D0DE() {
        CheckExternalEvents(cs2, 0x011E);
        return unknown_1CFC_1662_1E622_Asm();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12, bool result13) unknown_1CFC_0121_1D0E1() {
        CheckExternalEvents(cs2, 0x0121);
        return unknown_1CFC_1807_1E7C7();
    }

    public virtual Action unknown_1CFC_0121_1D0E1_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_0121_1D0E1();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, BX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_0124_1D0E4() {
        CheckExternalEvents(cs2, 0x0124);
        return unknown_1CFC_1817_1E7D7_Asm();
    }

    /// <summary>Inputs: EAX, ECX, EDX, BX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12, bool result13) unknown_1CFC_012A_1D0EA() {
        CheckExternalEvents(cs2, 0x012A);
        return unknown_1CFC_1817_1E7D7();
    }

    public virtual Action unknown_1CFC_012A_1D0EA_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_012A_1D0EA();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_012D_1D0ED() {
        CheckExternalEvents(cs2, 0x012D);
        return unknown_1CFC_1807_1E7C7_Asm();
    }

    /// <summary>Inputs: EAX, ECX, EDX, BX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12, bool result13) unknown_1CFC_0130_1D0F0() {
        CheckExternalEvents(cs2, 0x0130);
        return unknown_1CFC_1817_1E7D7();
    }

    public virtual Action unknown_1CFC_0130_1D0F0_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_0130_1D0F0();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, DX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBX, EBP, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_0133_1D0F3() {
        CheckExternalEvents(cs2, 0x0133);
        return unknown_1CFC_1853_1E813_Asm();
    }

    /// <summary>Inputs: EAX, ECX, DX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_1CFC_0136_1D0F6() {
        CheckExternalEvents(cs2, 0x0136);
        return unknown_1CFC_1853_1E813();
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
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x1711, () => unknown_1CFC_1782_1E742());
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
        ushort flagOperand_2BF1 = 0;
        CheckExternalEvents(cs2, 0x0151);
        CsGlobals.Word2366 = 8;
        CsGlobals.Word2368 = 1;
        CsGlobals.Word20EF = SI;
        CsGlobals.Word20F1 = DS;
        CsGlobals.Word20F3 = ES;
        CX = 0x0098;
        AX = Alu16.And(AX, 0x00FE);
        while (true) {
            CheckExternalEvents(cs2, 0x21C4);
            Alu16.Sub(AX, 0x003E);
            if (AX < 0x003E) {
                break;
            }
            VerifySpeculativeRunOrFail(cs2, 0x21C9, SpeculativeRun_21C9);
            AX = Alu16.Sub(AX, 0x003E);
        }
        BX = AX;
        switch (UInt16[CS, BX + 0x2163]) {
            case 0x21E2:
                (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs2, 0x21E5, () => unknown_1CFC_0A1E_1D9DE());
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
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, _, _, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0x2201, () => unknown_1CFC_0B00_1DAC0());
                CX = 0x0060;
                DX = 0x0140;
                break;
            case 0x226A:
                (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0x226D, () => unknown_1CFC_0A1E_1D9DE());
                DX = 0x0220;
                AX = 0x0040;
                (EAX, ECX, EDX, EBX, EBP, SI, EDI, FS, GS, DirectionFlag) = NearCall(cs2, 0x2276, () => unknown_1CFC_229D_1F25D());
                DS = CsGlobals.Word20F1;
                ES = CsGlobals.Word20F3;
                Stack.Push16(CS);
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, _, FS, GS, _, _, DirectionFlag) = NearCall(cs2, 0x2284, () => unknown_1CFC_1807_1E7C7());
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
                return unknown_1CFC_0AA4_1DA64();
            case 0x22E8:
                Stack.Push16(CS);
                Stack.Push16(CS);
                DS = Stack.Pop16();
                ES = Stack.Pop16();
                SI = 0x05B4;
                DI = 0x02B4;
                CX = 0x0180;
                do {
                    CheckExternalEvents(cs2, 0x22F5);
                    AX = UInt16[DS, DI];
                    ushort temp_22F7 = AX;
                    AX = UInt16[DS, SI];
                    UInt16[DS, SI] = temp_22F7;
                    UInt16[ES, DI] = AX;
                    DI += (ushort)(DirectionFlag ? -2 : 2);
                    SI = Alu16.Add(SI, 2);
                    CX--;
                } while (CX != 0);
                AX = 0x0055;
                DX = 0x0316;
                (EAX, ECX, EDX, EBX, EBP, SI, EDI, FS, GS, DirectionFlag) = NearCall(cs2, 0x2308, () => unknown_1CFC_229D_1F25D());
                CX = 0x00FF;
                DX = 0x0316;
                break;
            case 0x2311:
                Stack.Push16(CS);
                NearCall(cs2, 0x2315, unknown_1CFC_0AA4_1DA64Entry);
                index5 = CsGlobals.Word0198;
                index6 = index5;
                for (count4 = 0x5F00; count4 != 0; count4--) {
                    UInt16[ES, index5] = UInt16[DS, index6];
                    index6 += (ushort)(DirectionFlag ? -2 : 2);
                    index5 += (ushort)(DirectionFlag ? -2 : 2);
                }
                DI = index5;
                SI = index6;
                CX = count4;
                return FarRet();
            case 0x2B81:
                BX = 0xFEC0;
                NearCall(cs2, 0x2B87, unknown_1CFC_2150_1F110Entry);
                CsGlobals.Word20F5 = 0;
                Stack.Push16(BX);
                DX = Alu16.Xor(DX, DX);
                BX = CX;
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x2B96, () => unknown_1CFC_0BB3_1DB73());
                BX = Stack.Pop16();
                SI = DI;
                DX = DI;
                (ECX, EDX, EBX, EBP, SI, EDI, ES, FS, GS, DirectionFlag) = NearCall(cs2, 0x2B9E, () => unknown_1CFC_2142_1F102());
                CX = SsUInt16[BP];
                do {
                    CheckExternalEvents(cs2, 0x2BA1);
                    Stack.Push16(CX);
                    Stack.Push16(SI);
                    DI = CsGlobals.Word0198;
                    count5 = (ushort)(DX - SI);
                    if (count5 != 0) {
                        count5 >>= 1;
                        DS = CsGlobals.Word20EF;
                        while (count5 != 0) {
                            UInt16[ES, DI] = UInt16[DS, SI];
                            SI += (ushort)(DirectionFlag ? -2 : 2);
                            DI += (ushort)(DirectionFlag ? -2 : 2);
                            count5--;
                        }
                    }
                    CX = (ushort)(DX - DI);
                    if (CX != 0) {
                        DS = CsGlobals.Word20F1;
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
                    CsGlobals.Word20F5 = Alu16.Inc(CsGlobals.Word20F5);
                    AX = CsGlobals.Word20F5;
                    AH = 6;
                    AX = Alu8.Mul(AL, 6);
                    do {
                        CheckExternalEvents(cs2, 0x2BDA);
                        BX = (ushort)(SsUInt16[BP] - CX);
                        Alu16.Sub(BX, AX);
                    } while (BX < AX);
                    BX = 0xFEC0;
                    if (!ZeroFlag) {
                        VerifySpeculativeRunOrFail(cs2, 0x2BE8, SpeculativeRun_2BE8);
                        BX = 0xFD80;
                        CsGlobals.Word20F5 += 1;
                    }
                    SI += BX;
                    flagOperand_2BF1 = CsGlobals.Word0198;
                    Alu16.Sub(SI, flagOperand_2BF1);
                    if (SI < flagOperand_2BF1) {
                        break;
                    }
                    Alu16.Sub(SI, DX);
                } while (SI < DX);
                return FarRet();
            case 0x2C00:
                BX = SsUInt16[BP];
                SI = 0x2E14;
                CX >>= 1;
                CX = Alu16.Shr(CX, 1);
                while (true) {
                    CheckExternalEvents(cs2, 0x2C0A);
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
                        CheckExternalEvents(cs2, 0x2C1B);
                        Stack.Push16(DI);
                        DX = 0x0050;
                        do {
                            CheckExternalEvents(cs2, 0x2C1F);
                            UInt8[ES, DI] = AL;
                            DI += (ushort)(DirectionFlag ? -1 : 1);
                            CarryFlag = AluFlags.AddCarry16(DI, 3);
                            DI += 3;
                            DX = Alu16.Dec(DX);
                        } while (DX != 0);
                        DI = Stack.Pop16();
                        DI = Alu16.Add(DI, 0x0500);
                        CX--;
                    } while (CX != 0);
                    NearCall(cs2, 0x2C30, unknown_1CFC_212C_1F0ECEntry);
                    (SI, CX) = Stack.Restore2();
                }
                Stack.Push16(CS);
                NearCall(cs2, 0x2C38, unknown_1CFC_0AA4_1DA64Entry);
                BX = SsUInt16[BP];
                SI = 0x2E14;
                while (true) {
                    CheckExternalEvents(cs2, 0x2C3E);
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
                        CheckExternalEvents(cs2, 0x2C4D);
                        Stack.Push16(DI);
                        DX = 0x0050;
                        do {
                            CheckExternalEvents(cs2, 0x2C51);
                            index7 = DI;
                            UInt8[ES, DI] = UInt8[DS, index7];
                            SI = (ushort)(index7 + (ushort)(DirectionFlag ? -1 : 1));
                            DI += (ushort)(DirectionFlag ? -1 : 1);
                            CarryFlag = AluFlags.AddCarry16(DI, 3);
                            DI += 3;
                            DX = Alu16.Dec(DX);
                        } while (DX != 0);
                        DI = Stack.Pop16();
                        DI = Alu16.Add(DI, 0x0500);
                        CX--;
                    } while (CX != 0);
                    NearCall(cs2, 0x2C64, unknown_1CFC_212C_1F0ECEntry);
                    (SI, CX) = Stack.Restore2();
                }
                return FarRet();
            case 0x2DAE:
                NearCall(cs2, 0x2DB1, unknown_1CFC_2E6E_1FE2EEntry);
                NearCall(cs2, 0x2DB4, unknown_1CFC_2E6E_1FE2EEntry);
                NearCall(cs2, 0x2DB7, unknown_1CFC_2E6E_1FE2EEntry);
                NearCall(cs2, 0x2DBA, unknown_1CFC_2E36_1FDF6Entry);
                NearCall(cs2, 0x2DBD, unknown_1CFC_2E36_1FDF6Entry);
                NearCall(cs2, 0x2DC0, unknown_1CFC_2DFE_1FDBEEntry);
                NearCall(cs2, 0x2DC3, unknown_1CFC_2DFE_1FDBEEntry);
                return FarRet();
            case 0x3114:
                NearCall(cs2, 0x3117, unknown_1CFC_2150_1F110Entry);
                DS = CsGlobals.Word20EF;
                AX = CsGlobals.Word0198;
                CsGlobals.Word30FC = AX;
                DL = Alu8.Or(DL, DL);
                CX = 0x0101;
                if ((sbyte)DL >= 0) {
                    CX = 0xFF11;
                }
                do {
                    CheckExternalEvents(cs2, 0x312E);
                    Stack.Push16(SsUInt16[BP]);
                    Stack.Push16(CX);
                    Stack.Push16(BP);
                    AuxiliaryFlag = false;
                    CH = 0;
                    BX = CX;
                    BX = Alu16.Shl(BX, 1);
                    AX = UInt16[CS, BX + 0x30D4];
                    NearCall(cs2, 0x3141, unknown_1CFC_3151_20111Entry);
                    BP = Stack.Pop16();
                    CX = Stack.Pop16();
                    BX = Stack.Pop16();
                    NearCall(cs2, 0x3147, unknown_1CFC_20F7_1F0B7Entry);
                    CL = Alu8.Add(CL, CH);
                    if (CL == 0) {
                        break;
                    }
                    Alu8.Sub(CL, 0x11);
                } while (CL < 0x11);
                return FarRet();
            default:
                throw FailAsUntested($"Untested near jump target 0x{UInt16[CS, BX + 0x2163]:X4} at 1CFC:21D0");
        }
        DS = CsGlobals.Word20F1;
        ES = CsGlobals.Word20F3;
        Stack.Push16(CS);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, _, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0x2215, () => unknown_1CFC_1807_1E7C7());
        Stack.Push16(CS);
        Stack.Push16(CS);
        DS = Stack.Pop16();
        ES = Stack.Pop16();
        do {
            CheckExternalEvents(cs2, 0x2219);
            BX = Alu16.Xor(BX, BX);
            do {
                CheckExternalEvents(cs2, 0x221B);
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
                    CheckExternalEvents(cs2, 0x222D);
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
                        CarryFlag = AH < DL;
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
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = NearCall(cs2, 0x2253, () => unknown_1CFC_09E7_1D9A7());
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0x2256, () => unknown_1CFC_0B00_1DAC0());
                BX = Stack.Pop16();
                (EAX, ECX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x225A, () => unknown_1CFC_21D7_1F197());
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
        NearCall(cs2, 0x0942, unknown_1CFC_0AA4_1DA64Entry);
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

    /// <summary>Inputs: AX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_015A_1D11A() {
        CheckExternalEvents(cs2, 0x015A);
        CsGlobals.Word20EF = SI;
        CsGlobals.Word20F1 = DS;
        CsGlobals.Word20F3 = ES;
        AX = Alu16.And(AX, 0x00FE);
        while (true) {
            CheckExternalEvents(cs2, 0x31EC);
            Alu16.Sub(AX, 0x0016);
            if (AX < 0x0016) {
                break;
            }
            VerifySpeculativeRunOrFail(cs2, 0x31F1, SpeculativeRun_31F1);
            AX = Alu16.Sub(AX, 0x0016);
        }
        BX = AX;
        if (UInt16[CS, BX + 0x31C4] != 0x236A) {
            throw FailAsUntested($"Untested near jump target 0x{UInt16[CS, BX + 0x31C4]:X4} at 1CFC:31F8");
        }
        CX = CsGlobals.Word2366;
        SI = CsGlobals.Word2368;
        Stack.Push16(CX);
        Stack.Push16(SI);
        NearCall(cs2, 0x2379, unknown_1CFC_23E4_1F3A4Entry);
        SI = Stack.Pop16();
        CX = Stack.Pop16();
        CX += 8;
        SI++;
        Alu16.Sub(CX, 0x0212);
        if (CX >= 0x0212) {
            VerifySpeculativeRunOrFail(cs2, 0x2387, SpeculativeRun_2387);
            CX = 8;
            SI = 1;
        }
        CsGlobals.Word2366 = CX;
        CsGlobals.Word2368 = SI;
        return FarRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ES, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, ushort result6, ushort result7, ushort result8, bool result9) unknown_1CFC_015D_1D11D() {
        CheckExternalEvents(cs2, 0x015D);
        DX = SsUInt16[BP];
        BX = SsUInt16[BP + 2];
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x16B9, () => unknown_1CFC_0BB3_1DB73());
        SI = DI;
        DX = SsUInt16[BP + 8];
        BX = SsUInt16[BP + 0x0A];
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x16C4, () => unknown_1CFC_0BB3_1DB73());
        DX = SsUInt16[BP + 4];
        BX = SsUInt16[BP + 6];
        do {
            CheckExternalEvents(cs2, 0x16CA);
            CX = DX;
            while (CX != 0) {
                UInt8[ES, DI] = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                DI += (ushort)(DirectionFlag ? -1 : 1);
                CX--;
            }
            DI -= DX;
            SI = (ushort)(SI - DX + 0x0140);
            CarryFlag = AluFlags.AddCarry16(DI, 0x0140);
            DI += 0x0140;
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
        return unknown_1CFC_0AA4_1DA64();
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
        return unknown_1CFC_0D21_1DCE1();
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
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x39B3, () => unknown_1CFC_0BB3_1DB73());
        BX = Stack.Pop16();
        DX = AX;
        do {
            CheckExternalEvents(cs2, 0x39B6);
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
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x39DC, () => unknown_1CFC_0BB3_1DB73());
        SI = DI;
        DI = CsGlobals.Word0198;
        BP = Alu16.Shl(BP, 1);
        switch (UInt16[CS, BP + 0x39C9]) {
            case 0x39EA:
                BX = 0x0013;
                do {
                    CheckExternalEvents(cs2, 0x39ED);
                    CX = 0x0028;
                    BP = 6;
                    do {
                        CheckExternalEvents(cs2, 0x39F3);
                        Stack.Push16(CX);
                        do {
                            CheckExternalEvents(cs2, 0x39F4);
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
                        CarryFlag = AluFlags.AddCarry16(SI, CX);
                        SI += CX;
                        BP = Alu16.Dec(BP);
                    } while (BP != 0);
                    do {
                        CheckExternalEvents(cs2, 0x3A03);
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
                    CarryFlag = AluFlags.AddCarry16(DI, 0x0140);
                    DI += 0x0140;
                    BX = Alu16.Dec(BX);
                } while (BX != 0);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag);
            case 0x3A2E:
                BX = 0x0026;
                do {
                    CheckExternalEvents(cs2, 0x3A31);
                    CX = 0x0050;
                    BP = 2;
                    do {
                        CheckExternalEvents(cs2, 0x3A37);
                        Stack.Push16(CX);
                        do {
                            CheckExternalEvents(cs2, 0x3A38);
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
                        CarryFlag = AluFlags.AddCarry16(SI, CX);
                        SI += CX;
                        BP = Alu16.Dec(BP);
                    } while (BP != 0);
                    do {
                        CheckExternalEvents(cs2, 0x3A45);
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
                    CarryFlag = AluFlags.AddCarry16(DI, 0x0140);
                    DI += 0x0140;
                    BX = Alu16.Dec(BX);
                } while (BX != 0);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag);
            case 0x3A62:
                BX = 0x0032;
                do {
                    CheckExternalEvents(cs2, 0x3A65);
                    CX = 0x006A;
                    Stack.Push16(0x006A);
                    do {
                        CheckExternalEvents(cs2, 0x3A69);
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
                    CarryFlag = AluFlags.AddCarry16(SI, CX);
                    SI += CX;
                    SI = Alu16.Inc(SI);
                    do {
                        CheckExternalEvents(cs2, 0x3A78);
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
                    CarryFlag = AluFlags.AddCarry16(DI, 0x0140);
                    DI += 0x0140;
                    BX = Alu16.Dec(BX);
                } while (BX != 0);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag);
            case 0x3A9E:
                BX = 0x004C;
                do {
                    CheckExternalEvents(cs2, 0x3AA1);
                    CX = 0x00A0;
                    do {
                        CheckExternalEvents(cs2, 0x3AA4);
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        AH = AL;
                        UInt16[ES, DI + 0x0140] = AX;
                        UInt16[ES, DI] = AX;
                        DI += (ushort)(DirectionFlag ? -2 : 2);
                        CX--;
                    } while (CX != 0);
                    SI += 0x00A0;
                    CarryFlag = AluFlags.AddCarry16(DI, 0x0140);
                    DI += 0x0140;
                    BX = Alu16.Dec(BX);
                } while (BX != 0);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag);
            case 0x3ABB:
                BX = 0x0032;
                do {
                    CheckExternalEvents(cs2, 0x3ABE);
                    CX = 0x006A;
                    do {
                        CheckExternalEvents(cs2, 0x3AC1);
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
                    CarryFlag = AluFlags.AddCarry16(SI, 0x00D5);
                    SI += 0x00D5;
                    BX = Alu16.Dec(BX);
                } while (BX != 0);
                CX = 0x006A;
                do {
                    CheckExternalEvents(cs2, 0x3AF0);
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
            case 0x3B0B:
                BX = 0x0026;
                do {
                    CheckExternalEvents(cs2, 0x3B0E);
                    CX = 0x0050;
                    do {
                        CheckExternalEvents(cs2, 0x3B11);
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        AH = AL;
                        BP = 4;
                        do {
                            CheckExternalEvents(cs2, 0x3B17);
                            UInt16[ES, DI] = AX;
                            index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                            UInt16[ES, index2] = AX;
                            DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
                            CarryFlag = AluFlags.AddCarry16(DI, 0x013C);
                            DI += 0x013C;
                            BP = Alu16.Dec(BP);
                        } while (BP != 0);
                        DI = Alu16.Sub(DI, 0x04FC);
                        CX--;
                    } while (CX != 0);
                    SI += 0x00F0;
                    CarryFlag = AluFlags.AddCarry16(DI, 0x03C0);
                    DI += 0x03C0;
                    BX = Alu16.Dec(BX);
                } while (BX != 0);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag);
            case 0x3B32:
                BX = 0x0013;
                do {
                    CheckExternalEvents(cs2, 0x3B35);
                    CX = 0x0028;
                    do {
                        CheckExternalEvents(cs2, 0x3B38);
                        AL = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        AH = AL;
                        BP = 8;
                        do {
                            CheckExternalEvents(cs2, 0x3B3E);
                            UInt16[ES, DI] = AX;
                            index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                            UInt16[ES, index2] = AX;
                            DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
                            UInt16[ES, DI] = AX;
                            index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                            UInt16[ES, index2] = AX;
                            DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
                            CarryFlag = AluFlags.AddCarry16(DI, 0x0138);
                            DI += 0x0138;
                            BP = Alu16.Dec(BP);
                        } while (BP != 0);
                        DI = Alu16.Sub(DI, 0x09F8);
                        CX--;
                    } while (CX != 0);
                    SI += 0x0118;
                    CarryFlag = AluFlags.AddCarry16(DI, 0x08C0);
                    DI += 0x08C0;
                    BX = Alu16.Dec(BX);
                } while (BX != 0);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag);
            default:
                throw FailAsUntested($"Untested near jump target 0x{UInt16[CS, BP + 0x39C9]:X4} at 1CFC:39E5");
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
        Stack.Save(AX, BX, CX, DX, SI, DI, BP);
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
            CheckExternalEvents(cs2, 0x0A8E);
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
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = NearCall(cs2, 0x0A9D, () => unknown_1CFC_09E7_1D9A7());
        DX = Stack.Pop16();
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0x0AA1, () => unknown_1CFC_0B00_1DAC0());
        return unknown_1CFC_0AA1_1DA61();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_0178_1D138() {
        ushort index = 0;
        ushort index2 = 0;
        ushort count = 0;
        ushort index3 = 0;
        CheckExternalEvents(cs2, 0x0178);
        Stack.Save(AX, BX, CX, DX, SI, DI, BP);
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
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, _, _, _, _, DirectionFlag) = NearCall(cs2, 0x0A63, () => unknown_1CFC_09E7_1D9A7());
        AL = 1;
        EsGlobals.Byte01B3 = 1;
        DI = (ushort)(0x01B3 + (ushort)(DirectionFlag ? -1 : 1));
        DI = Alu16.Add(DI, BX);
        while (CX != 0) {
            UInt8[ES, DI] = AL;
            DI += (ushort)(DirectionFlag ? -1 : 1);
            CX--;
        }
        return unknown_1CFC_0AA1_1DA61();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12, bool result13) unknown_1CFC_017B_1D13B() {
        CheckExternalEvents(cs2, 0x017B);
        Stack.Save(CX, SI, DI);
        Stack.Push16(DS);
        Stack.Push16(ES);
        (EAX, ECX, EDX, EBX, EBP, SI, EDI, _, _, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0x0A36, () => unknown_1CFC_0A1E_1D9DE());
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

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, EDI, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, ushort result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_1CFC_0A1E_1D9DE() {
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
        DI = index2;
        CX = count;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, index, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0A1E_1D9DE_Asm() {
        (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_0A1E_1D9DE();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_1CFC_0AA4_1DA64() {
        ushort word1 = 0;
        ushort word2;
        ushort index = 0;
        ushort count = 0;
        byte flagOperand_0AA4 = 0;
        CheckExternalEvents(cs2, 0x0AA4);
        flagOperand_0AA4 = CsGlobals.Byte01B3;
        Alu8.Sub(flagOperand_0AA4, 0);
        if (flagOperand_0AA4 == 0) {
            return unknown_1CFC_0AFF_1DABF_Asm();
        }
        CsGlobals.Byte01B3 = 0;
        Stack.Push16(AX);
        Stack.Push16(BX);
        Stack.Push16(CX);
        Stack.Push16(DX);
        Stack.Push16(SI);
        Stack.Push16(DI);
        Stack.Push16(BP);
        Stack.Push16(ES);
        Stack.Push16(CS);
        ES = Stack.Pop16();
        DI = 0x01B4;
        CX = 0x0100;
        do {
            CheckExternalEvents(cs2, 0x0AC2);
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
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs2, 0x0AE8, () => unknown_1CFC_0B00_1DAC0());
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
                return unknown_1CFC_0AF7_1DAB7();
            }
            UInt16[ES, index] = AX;
            index += (ushort)(DirectionFlag ? -2 : 2);
            count--;
        }
    }

    /// <summary>Inputs: EAX, CX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, flags, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_1CFC_0B00_1DAC0() {
        byte byte1 = 0;
        ushort index;
        ushort word1;
        ushort word2;
        bool flag1;
        byte flagOperand_0B07 = 0;
        byte flagOperand_0B15 = 0;
        byte flagOperand_0B2B = 0;
        CheckExternalEvents(cs2, 0x0B00);
        Stack.Push16(SI);
        Stack.Push16(DS);
        Stack.Push16(ES);
        DS = Stack.Pop16();
        SI = DX;
        Stack.Push16(FlagRegister16);
        flagOperand_0B07 = DsGlobals.Byte0196;
        Alu8.Sub(flagOperand_0B07, 0);
        if (flagOperand_0B07 != 0) {
            DX = DsGlobals.Word0194;
            do {
                CheckExternalEvents(cs2, 0x0B12);
                AL = In8(DX);
                AL &= 8;
                flagOperand_0B15 = DsGlobals.Byte0197;
                Alu8.Sub(AL, flagOperand_0B15);
            } while (AL != flagOperand_0B15);
        }
        InterruptFlag = false;
        byte1 = BL;
        VgaPorts.WriteDacWriteIndex(byte1);
        DX = 0x03C9;
        flagOperand_0B2B = CsGlobals.Byte01B2;
        Alu8.Sub(flagOperand_0B2B, 0);
        if (flagOperand_0B2B == 0) {
            AX = CX;
            CX += CX;
            CX = Alu16.Add(CX, AX);
            do {
                CheckExternalEvents(cs2, 0x0B39);
                AL = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                Out8(DX, AL);
                CX--;
            } while (CX != 0);
            FlagRegister16 = Stack.Pop16();
            CheckExternalEvents(cs2, 0x0B3E);
            DS = Stack.Pop16();
            SI = Stack.Pop16();
            NearReturn();
            return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
        }
        do {
            CheckExternalEvents(cs2, 0x0B41);
            VerifySpeculativeEntryOrFail(cs2, 0x0B41, Signature_0B41_push);
            AL = byte1;
            Stack.Push16(DX);
            VerifySpeculativeRunOrFail(cs2, 0x0B42, SpeculativeRun_0B42);
            AL = UInt8[DS, SI];
            index = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
            AX &= 0x003F;
            (AX, word1) = Mul16(AX, 0x2666);
            BP = AX;
            BX = word1;
            AL = UInt8[DS, index];
            SI = (ushort)(index + (ushort)(DirectionFlag ? -1 : 1));
            AX &= 0x003F;
            (word2, DX) = Mul16(AX, 0x4B85);
            BP += word2;
            BX = (ushort)(BX + DX + (BP < word2 ? 1 : 0));
            AX = word2;
            AL = UInt8[DS, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            AX &= 0x003F;
            (word2, word1) = Mul16(AX, 0x0E14);
            BP += word2;
            BX = (ushort)(BX + word1 + (BP < word2 ? 1 : 0));
            flag1 = (BP & 0x8000) != 0;
            BP <<= 1;
            BX = (ushort)(BX << 1 | (flag1 ? 1 : 0));
            CarryFlag = AluFlags.AddCarry16(BP, 0x8000);
            BP += 0x8000;
            BL = Alu8.Adc(BL, 0);
            AX = word2;
            byte1 = BL;
            DX = Stack.Pop16();
            Out8(DX, byte1);
            VerifySpeculativeEntryOrFail(cs2, 0x0B78, Signature_0B78_out);
            Out8(DX, byte1);
            VerifySpeculativeEntryOrFail(cs2, 0x0B79, Signature_0B79_out);
            Out8(DX, byte1);
            VerifySpeculativeEntryOrFail(cs2, 0x0B7A, Signature_0B7A_loop);
            CX--;
        } while (CX != 0);
        VerifySpeculativeEntryOrFail(cs2, 0x0B7C, Signature_0B7C_popf);
        AL = byte1;
        FlagRegister16 = Stack.Pop16();
        CheckExternalEvents(cs2, 0x0B7D);
        VerifySpeculativeRunOrFail(cs2, 0x0B7D, SpeculativeRun_0B7D);
        DS = Stack.Pop16();
        SI = Stack.Pop16();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0B00_1DAC0_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_0B00_1DAC0();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, BX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_1CFC_0BB3_1DB73() {
        CheckExternalEvents(cs2, 0x0BB3);
        if (BX >= 0x00C8) {
            VerifySpeculativeEntryOrFail(cs2, 0x0BB9, Signature_0BB9_mov);
            BX = 0x00C7;
        }
        (BH, BL) = (BL, BH);
        DI = (ushort)(BX >> 2);
        DI += BX;
        (BH, BL) = (BL, BH);
        DI += DX;
        DI = Alu16.Add(DI, CsGlobals.Word0198);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0BB3_1DB73_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_0BB3_1DB73();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_1CFC_1782_1E742() {
        ushort word3 = 0;
        ushort word2 = 0;
        ushort word1 = 0;
        unknown_1CFC_1782_1E742Frame frame = new(Memory, State.SegmentRegisters, SP);
        CheckExternalEvents(cs2, 0x1782);
        Stack.Save(DI, SI);
        if (BX == 0) {
            BX = CsGlobals.Word018D;
            word1 = DX;
            DX = CsGlobals.Word018B;
            CsGlobals.Word018B = Alu16.Add(CsGlobals.Word018B, word1);
            if (CarryFlag) {
                VerifySpeculativeRunOrFail(cs2, 0x172F, SpeculativeRun_172F);
                DX += word1;
                word1 = Alu16.Sub(0, word1);
                CarryFlag = word1 != 0;
            }
            CX = word1;
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x1736, () => unknown_1CFC_0BB3_1DB73());
            CX = Alu16.Inc(CX);
            AL = CsGlobals.Byte0191;
            do {
                CheckExternalEvents(cs2, 0x173B);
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
        VerifySpeculativeRunOrFail(cs2, 0x1788, SpeculativeRun_1788);
        word3 = 1;
        if ((short)BX < 0) {
            VerifySpeculativeRunOrFail(cs2, 0x178D, SpeculativeRun_178D);
            BX = (ushort)-BX;
            word3 = 0xFFFF;
        }
        VerifySpeculativeRunOrFail(cs2, 0x1791, SpeculativeRun_1791);
        if (DX == 0) {
            VerifySpeculativeRunOrFail(cs2, 0x174A, SpeculativeRun_174A);
            word2 = BX;
            BX = CsGlobals.Word018D;
            DX = CsGlobals.Word018B;
            if ((short)word3 >= 0) {
                VerifySpeculativeEntryOrFail(cs2, 0x1763, Signature_1763_add);
                CsGlobals.Word018D = Alu16.Add(CsGlobals.Word018D, word2);
            }
            else {
                VerifySpeculativeEntryOrFail(cs2, 0x175A, Signature_175A_sub);
                CsGlobals.Word018D -= word2;
                VerifySpeculativeRunOrFail(cs2, 0x175F, SpeculativeRun_175F);
                BX = Alu16.Sub(BX, word2);
            }
            VerifySpeculativeEntryOrFail(cs2, 0x1768, Signature_1768_call);
            AX = word3;
            CX = word2;
            NearCall(cs2, 0x176B, unknown_1CFC_0BB3_1DB73_AsmEntry);
            throw FailAsUntested("Untested return from call at 1CFC:1768");
        }
        VerifySpeculativeRunOrFail(cs2, 0x1795, SpeculativeRun_1795);
        CX = 1;
        if ((short)DX < 0) {
            VerifySpeculativeRunOrFail(cs2, 0x179A, SpeculativeRun_179A);
            CX = 0xFFFF;
            DX = (ushort)-DX;
        }
        VerifySpeculativeEntryOrFail(cs2, 0x179E, Signature_179E_push);
        Stack.Push16(word3);
        VerifySpeculativeEntryOrFail(cs2, 0x179F, Signature_179F_push);
        Stack.Push16(CX);
        VerifySpeculativeEntryOrFail(cs2, 0x17A0, Signature_17A0_push);
        Stack.Push16(word3);
        VerifySpeculativeEntryOrFail(cs2, 0x17A1, Signature_17A1_push);
        Stack.Push16(CX);
        VerifySpeculativeRunOrFail(cs2, 0x17A2, SpeculativeRun_17A2);
        BP = SP;
        SI = BX;
        DI = DX;
        AX = 0;
        AuxiliaryFlag = AluFlags.SubAuxiliary16(DX, BX);
        if (DX <= BX) {
            VerifySpeculativeRunOrFail(cs2, 0x17B3, SpeculativeRun_17B3);
            AuxiliaryFlag = false;
            if (BX == 0) {
                goto L_1801;
            }
            VerifySpeculativeRunOrFail(cs2, 0x17B7, SpeculativeRun_17B7);
            (DI, SI) = (SI, DI);
            frame.Local12 = 0;
        }
        else {
            VerifySpeculativeEntryOrFail(cs2, 0x17AE, Signature_17AE_mov);
            frame.Local10 = 0;
            VerifySpeculativeEntryOrFail(cs2, 0x17B1, Signature_17B1_jmp);
        }
        VerifySpeculativeRunOrFail(cs2, 0x17BC, SpeculativeRun_17BC);
        AX = DI;
        CX = DI;
        AX = Alu16.Shr(AX, 1);
        do {
            CheckExternalEvents(cs2, 0x17C2);
            VerifySpeculativeRunOrFail(cs2, 0x17C2, SpeculativeRun_17C2);
            AX += SI;
            if (AX < DI) {
                VerifySpeculativeRunOrFail(cs2, 0x17D2, SpeculativeRun_17D2);
                DX = SsUInt16[BP];
                BX = SsUInt16[BP + 2];
            }
            else {
                VerifySpeculativeRunOrFail(cs2, 0x17C8, SpeculativeRun_17C8);
                AX -= DI;
                DX = SsUInt16[BP + 4];
                BX = SsUInt16[BP + 6];
            }
            VerifySpeculativeRunOrFail(cs2, 0x17D8, SpeculativeRun_17D8);
            DX += CsGlobals.Word018B;
            BX = Alu16.Add(BX, CsGlobals.Word018D);
            CsGlobals.Word018B = DX;
            VerifySpeculativeEntryOrFail(cs2, 0x17E7, Signature_17E7_mov);
            CsGlobals.Word018D = BX;
            VerifySpeculativeEntryOrFail(cs2, 0x17EC, Signature_17EC_push);
            Stack.Push16(AX);
            VerifySpeculativeEntryOrFail(cs2, 0x17ED, Signature_17ED_push);
            Stack.Push16(DI);
            VerifySpeculativeEntryOrFail(cs2, 0x17EE, Signature_17EE_rol);
            CsGlobals.Word018F = Alu16.Rol(CsGlobals.Word018F, 1);
            VerifySpeculativeEntryOrFail(cs2, 0x17F3, Signature_17F3_jae);
            if (CarryFlag) {
                VerifySpeculativeEntryOrFail(cs2, 0x17F5, Signature_17F5_call);
                NearCall(cs2, 0x17F8, unknown_1CFC_0BB3_1DB73_AsmEntry);
                throw FailAsUntested("Untested return from call at 1CFC:17F5");
            }
            VerifySpeculativeRunOrFail(cs2, 0x17FD, SpeculativeRun_17FD);
            DI = Stack.Pop16();
            AX = Stack.Pop16();
            CX--;
        } while (CX != 0);
    L_1801:
        VerifySpeculativeRunOrFail(cs2, 0x1801, SpeculativeRun_1801);
        SP = Alu16.Add(SP, 8);
        (SI, DI) = Stack.Restore2();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_1782_1E742_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_1782_1E742();
        return Returned;
    }

    public readonly struct unknown_1CFC_1782_1E742Frame(IMemory memory, SegmentRegisters segmentRegisters, ushort entrySp) {
        private readonly GeneratedStackFrame _slots = new(memory, segmentRegisters, entrySp);

        /// <summary>Word at SS:[entry SP - 0x000C].</summary>
        public ushort Local12 { get => _slots.GetWord(-0x000C); set => _slots.SetWord(-0x000C, value); }

        /// <summary>Word at SS:[entry SP - 0x000A].</summary>
        public ushort Local10 { get => _slots.GetWord(-0x000A); set => _slots.SetWord(-0x000A, value); }
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12, bool result13) unknown_1CFC_1807_1E7C7() {
        ushort index = 0;
        ushort count = 0;
        CheckExternalEvents(cs2, 0x1807);
        Stack.Save(CX, SI, DI);
        SI = Alu16.Xor(SI, SI);
        index = 0;
        for (count = 0x7D00; count != 0; count--) {
            UInt16[ES, index] = UInt16[DS, SI];
            SI += (ushort)(DirectionFlag ? -2 : 2);
            index += (ushort)(DirectionFlag ? -2 : 2);
        }
        (DI, SI, CX) = Stack.Restore3();
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_1807_1E7C7_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_1807_1E7C7();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_20F7_1F0B7() {
        byte flagOperand_20F7 = 0;
        CheckExternalEvents(cs2, 0x20F7);
        flagOperand_20F7 = CsGlobals.Byte0196;
        Alu8.Sub(flagOperand_20F7, 0);
        if (flagOperand_20F7 == 0) {
            goto L_211E;
        }
        while (true) {
            CheckExternalEvents(cs2, 0x20FF);
            AX = (ushort)(SsUInt16[BP] - BX);
            Alu16.Sub(AX, 5);
            if (AX >= 5) {
                return unknown_1CFC_2109_1F0C9_Asm();
            }
        }
    L_211E:
        do {
            CheckExternalEvents(cs2, 0x211E);
            VerifySpeculativeRunOrFail(cs2, 0x211E, SpeculativeRun_211E);
            AX = SsUInt16[BP];
            AX -= BX;
            Alu16.Sub(AX, 6);
        } while (AX < 6);
        VerifySpeculativeRunOrFail(cs2, 0x2128, SpeculativeRun_2128);
        BX = SsUInt16[BP];
        return NearRet();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_212C_1F0EC() {
        byte flagOperand_212C = 0;
        CheckExternalEvents(cs2, 0x212C);
        flagOperand_212C = CsGlobals.Byte0196;
        Alu8.Sub(flagOperand_212C, 0);
        if (flagOperand_212C != 0) {
            return unknown_1CFC_2109_1F0C9_Asm();
        }
        do {
            CheckExternalEvents(cs2, 0x2134);
            VerifySpeculativeRunOrFail(cs2, 0x2134, SpeculativeRun_2134);
            AX = SsUInt16[BP];
            AX -= BX;
            Alu16.Sub(AX, 3);
        } while (AX < 3);
        VerifySpeculativeRunOrFail(cs2, 0x213E, SpeculativeRun_213E);
        BX = SsUInt16[BP];
        return NearRet();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, SI, EDI, ES, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, SI, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, ushort result5, uint result6, ushort result7, ushort result8, ushort result9, bool result10) unknown_1CFC_2142_1F102() {
        CheckExternalEvents(cs2, 0x2142);
        AX = CsGlobals.Word20EF;
        ushort temp_2146 = AX;
        AX = CsGlobals.Word20F1;
        CsGlobals.Word20F1 = temp_2146;
        CsGlobals.Word20EF = AX;
        NearReturn();
        return (ECX, EDX, EBX, EBP, SI, EDI, ES, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_2142_1F102_Asm() {
        (ECX, EDX, EBX, EBP, SI, EDI, ES, FS, GS, DirectionFlag) = unknown_1CFC_2142_1F102();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, DX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_2150_1F110() {
        CheckExternalEvents(cs2, 0x2150);
        Stack.Push16(DS);
        Stack.Push16(ES);
        DS = CsGlobals.Word20F3;
        ES = CsGlobals.Word20EF;
        Stack.Push16(CS);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, _, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0x2160, () => unknown_1CFC_1807_1E7C7());
        ES = Stack.Pop16();
        DS = Stack.Pop16();
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, ushort result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_1CFC_21D7_1F197() {
        byte flagOperand_21D7 = 0;
        CheckExternalEvents(cs2, 0x21D7);
        flagOperand_21D7 = DsGlobals.Byte0196;
        Alu8.Sub(flagOperand_21D7, 0);
        if (flagOperand_21D7 != 0) {
            NearReturn();
            return (EAX, ECX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag);
        }
        VerifySpeculativeEntryOrFail(cs2, 0x21DE, Signature_21DE_call);
        NearCall(cs2, 0x21E1, unknown_1CFC_212C_1F0ECEntry);
        throw FailAsUntested("Untested return from call at 1CFC:21DE");
    }

    public virtual Action unknown_1CFC_21D7_1F197_Asm() {
        (EAX, ECX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_21D7_1F197();
        return Returned;
    }

    /// <summary>Inputs: AX, EDX, BX, EBP, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, ushort result6, uint result7, ushort result8, ushort result9, bool result10) unknown_1CFC_229D_1F25D() {
        CheckExternalEvents(cs2, 0x229D);
        CsGlobals.Word21D5 = AX;
        do {
            CheckExternalEvents(cs2, 0x22A1);
            BX = Alu16.Xor(BX, BX);
            do {
                CheckExternalEvents(cs2, 0x22A3);
                Stack.Push16(BX);
                Stack.Push16(DX);
                Stack.Push16(SsUInt16[BP]);
                SI = (ushort)(0x05B4 + BX + BX + BX);
                DI = SI;
                AX = CsGlobals.Word21D5;
                Stack.Push16(AX);
                CX = AX;
                CX += CX;
                CX = Alu16.Add(CX, AX);
                do {
                    CheckExternalEvents(cs2, 0x22BE);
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
                (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0x22D1, () => unknown_1CFC_0B00_1DAC0());
                BX = Stack.Pop16();
                (EAX, ECX, EDX, EBP, SI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x22D5, () => unknown_1CFC_21D7_1F197());
                DX = Stack.Pop16();
                BX = Stack.Pop16();
                AX = CsGlobals.Word21D5;
                BX += AX;
                Alu16.Sub(BX, 0x00FF);
            } while (BX < 0x00FF);
            DL = Alu8.Dec(DL);
        } while (DL != 0);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, SI, EDI, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_229D_1F25D_Asm() {
        (EAX, ECX, EDX, EBX, EBP, SI, EDI, FS, GS, DirectionFlag) = unknown_1CFC_229D_1F25D();
        return Returned;
    }

    /// <summary>Inputs: CX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, EDX, EBX, EBP, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_23E4_1F3A4() {
        CheckExternalEvents(cs2, 0x23E4);
        NearCall(cs2, 0x23E7, unknown_1CFC_2400_1F3C0Entry);
        CsGlobals.Word23E2 = 0x2421;
        Stack.Push16(CX);
        Stack.Push16(SI);
        Stack.Push16(BX);
        Stack.Push16(BP);
        DX = 0x00B0;
        BX = 0x005B;
        NearCall(cs2, 0x23FB, unknown_1CFC_2495_1F455Entry);
        (BP, BX, SI, CX) = Stack.Restore4();
        return NearRet();
    }

    /// <summary>Inputs: CX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: CX, EBX, BP, ESI. Changes: all.</summary>
    public virtual Action unknown_1CFC_2400_1F3C0() {
        CheckExternalEvents(cs2, 0x2400);
        Stack.Save(CX, SI);
        CX = Alu16.Sub(CX, 8);
        if (CX != 0) {
            Stack.Push16(BX);
            Stack.Push16(BP);
            SI = Alu16.Sub(SI, 1);
            CsGlobals.Word23E2 = 0x245E;
            DX = 0x00B0;
            BX = 0x005B;
            NearCall(cs2, 0x241C, unknown_1CFC_2495_1F455Entry);
            (BP, BX) = Stack.Restore2();
        }
        (SI, CX) = Stack.Restore2();
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_1CFC_2421_1F3E1() {
        ushort word1 = 0;
        ushort index;
        CheckExternalEvents(cs2, 0x2421);
        Stack.Push16(BX);
        word1 = (ushort)(0x005B - BX);
        if ((short)word1 >= 0) {
            word1 >>= 1;
            BX = (ushort)(0x005B - word1);
        }
        AX = (ushort)(BX - 0x0047);
        Alu16.Sub(AX, 0x004E);
        if (AX >= 0x004E) {
            return unknown_1CFC_245C_1F41C();
        }
        Alu16.Sub(DX, 0x0140);
        if (DX >= 0x0140) {
            return unknown_1CFC_245C_1F41C();
        }
        Stack.Push16(CX);
        Stack.Push16(DI);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x2445, () => unknown_1CFC_0BB3_1DB73());
        AL = UInt8[DS, DI];
        AH = AL;
        AL = Alu8.Add(AL, 0x10);
        if ((sbyte)AL < 0) {
            AL = AH;
            CX = 4;
            do {
                CheckExternalEvents(cs2, 0x2452);
                UInt16[ES, DI] = AX;
                index = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                UInt16[ES, index] = AX;
                DI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
                DI = Alu16.Add(DI, 0x013C);
                CX--;
            } while (CX != 0);
        }
        (DI, CX) = Stack.Restore2();
        return unknown_1CFC_245C_1F41C();
    }

    public virtual Action unknown_1CFC_2421_1F3E1_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_2421_1F3E1();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_1CFC_245E_1F41E() {
        ushort word1 = 0;
        ushort index;
        ushort index2;
        CheckExternalEvents(cs2, 0x245E);
        Stack.Push16(BX);
        word1 = (ushort)(0x005B - BX);
        if ((short)word1 >= 0) {
            word1 >>= 1;
            BX = (ushort)(0x005B - word1);
        }
        AX = (ushort)(BX - 0x0047);
        Alu16.Sub(AX, 0x004E);
        if (AX >= 0x004E) {
            return unknown_1CFC_245C_1F41C();
        }
        Alu16.Sub(DX, 0x0140);
        if (DX >= 0x0140) {
            return unknown_1CFC_245C_1F41C();
        }
        Stack.Push16(CX);
        Stack.Push16(SI);
        Stack.Push16(DI);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x2483, () => unknown_1CFC_0BB3_1DB73());
        CX = 4;
        do {
            CheckExternalEvents(cs2, 0x2486);
            index = DI;
            UInt16[ES, DI] = UInt16[DS, index];
            SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
            index2 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
            UInt16[ES, index2] = UInt16[DS, SI];
            SI += (ushort)(DirectionFlag ? -2 : 2);
            DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
            DI = Alu16.Add(DI, 0x013C);
            CX--;
        } while (CX != 0);
        (DI, SI, CX, BX) = Stack.Restore4();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_245E_1F41E_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_245E_1F41E();
        return Returned;
    }

    /// <summary>Inputs: CX, DX, EBX, ESI. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_2495_1F455() {
        bool flag1;
        ushort word1;
        ushort word2;
        ushort word3 = 0;
        ushort word4 = 0;
        unknown_1CFC_2495_1F455Frame frame = new(Memory, State.SegmentRegisters, SP);
        CheckExternalEvents(cs2, 0x2495);
        SP -= 0x0014;
        BP = SP;
        CsGlobals.Byte257C = 0;
        Stack.Push16(DX);
        AX = 0;
        DX = 0;
        AH = CL;
        DL = CH;
        Stack.Push16(AX);
        Stack.Push16(DX);
        flag1 = AluFlags.AddCarry16(AX, AX);
        AX += AX;
        DX = (ushort)(DX + DX + (flag1 ? 1 : 0));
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
        uint dxAx_24CF = (uint)(ushort)(byte)(word2 >> 8) | (uint)(ushort)(byte)(DX >> 8) << 16 | (uint)(ushort)(DL << 8);
        AX = (ushort)dxAx_24CF;
        DX = (ushort)(dxAx_24CF >> 16);
        frame.Local12 = AX;
        frame.Local10 = DX;
        flag1 = AluFlags.AddCarry16(AX, AX);
        AX += AX;
        DX = (ushort)(DX + DX + (flag1 ? 1 : 0));
        frame.Local8 = AX;
        frame.Local6 = DX;
        DX = Stack.Pop16();
        DI = (ushort)(DX + CX);
        DX = Alu16.Sub(DX, CX);
        SI = BX;
        while (true) {
            CheckExternalEvents(cs2, 0x2507);
            NearCall(cs2, 0x250A, unknown_1CFC_257D_1F53DEntry);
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
            CheckExternalEvents(cs2, 0x253D);
            AX = word4;
            NearCall(cs2, 0x2540, unknown_1CFC_257D_1F53DEntry);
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
        NearCall(cs2, 0x2578, unknown_1CFC_257D_1F53DEntry);
        SP = Alu16.Add(SP, 0x0014);
        return NearRet();
    }

    public readonly struct unknown_1CFC_2495_1F455Frame(IMemory memory, SegmentRegisters segmentRegisters, ushort entrySp) {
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
    public virtual Action unknown_1CFC_257D_1F53D() {
        CheckExternalEvents(cs2, 0x257D);
        CsGlobals.Byte257C += 1;
        AL = CsGlobals.Byte257C;
        AL = Alu8.And(AL, 3);
        if (AL == 0) {
            goto L_259E;
        }
        Alu8.Sub(AL, 2);
        if (AL < 2) {
            goto L_25A4;
        }
        if (AL == 2) {
            goto L_25AE;
        }
        (DX, DI) = (DI, DX);
        (BX, SI) = (SI, BX);
        switch (CsGlobals.Word23E2) {
            case 0x2421:
                NearCall(cs2, 0x2599, unknown_1CFC_2421_1F3E1_AsmEntry);
                break;
            case 0x245E:
                NearCall(cs2, 0x2599, unknown_1CFC_245E_1F41E_AsmEntry);
                break;
            default:
                throw FailAsUntested($"Untested near call target 0x{CsGlobals.Word23E2:X4} at 1CFC:2594");
        }
        (BX, SI) = (SI, BX);
        (DX, DI) = (DI, DX);
        return NearRet();
    L_25AE:
        (BX, SI) = (SI, BX);
        switch (CsGlobals.Word23E2) {
            case 0x2421:
                NearCall(cs2, 0x25B5, unknown_1CFC_2421_1F3E1_AsmEntry);
                break;
            case 0x245E:
                NearCall(cs2, 0x25B5, unknown_1CFC_245E_1F41E_AsmEntry);
                break;
            default:
                throw FailAsUntested($"Untested near call target 0x{CsGlobals.Word23E2:X4} at 1CFC:25B0");
        }
        (BX, SI) = (SI, BX);
        return NearRet();
    L_25A4:
        (DX, DI) = (DI, DX);
        switch (CsGlobals.Word23E2) {
            case 0x2421:
                NearCall(cs2, 0x25AB, unknown_1CFC_2421_1F3E1_AsmEntry);
                break;
            case 0x245E:
                NearCall(cs2, 0x25AB, unknown_1CFC_245E_1F41E_AsmEntry);
                break;
            default:
                throw FailAsUntested($"Untested near call target 0x{CsGlobals.Word23E2:X4} at 1CFC:25A6");
        }
        (DX, DI) = (DI, DX);
        return NearRet();
    L_259E:
        switch (CsGlobals.Word23E2) {
            case 0x2421:
                NearCall(cs2, 0x25A3, unknown_1CFC_2421_1F3E1_AsmEntry);
                break;
            case 0x245E:
                NearCall(cs2, 0x25A3, unknown_1CFC_245E_1F41E_AsmEntry);
                break;
            default:
                throw FailAsUntested($"Untested near call target 0x{CsGlobals.Word23E2:X4} at 1CFC:259E");
        }
        return NearRet();
    }

    /// <summary>Inputs: BP. Outputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_2DFE_1FDBE() {
        CheckExternalEvents(cs2, 0x2DFE);
        BX = SsUInt16[BP];
    L_2E01:
        while (true) {
            CheckExternalEvents(cs2, 0x2E01);
            SI = 0x2DF4;
            do {
                CheckExternalEvents(cs2, 0x2E04);
                AX = UInt16[CS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                AX = Alu16.Or(AX, AX);
                if ((short)AX < 0) {
                    goto L_2E01;
                }
                Stack.Push16(SI);
                SI = AX;
                NearCall(cs2, 0x2E10, unknown_1CFC_2F02_1FEC2Entry);
                SI = Stack.Pop16();
            } while (CarryFlag);
            break;
        }
        return NearRet();
    }

    /// <summary>Inputs: BP. Outputs: BP. Changes: all.</summary>
    public virtual Action unknown_1CFC_2E36_1FDF6() {
        CheckExternalEvents(cs2, 0x2E36);
        BX = SsUInt16[BP];
    L_2E39:
        while (true) {
            CheckExternalEvents(cs2, 0x2E39);
            SI = 0x2E14;
            do {
                CheckExternalEvents(cs2, 0x2E3C);
                AX = UInt16[CS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                AX = Alu16.Or(AX, AX);
                if ((short)AX < 0) {
                    goto L_2E39;
                }
                Stack.Push16(SI);
                SI = AX;
                NearCall(cs2, 0x2E48, unknown_1CFC_2EC9_1FE89Entry);
                SI = Stack.Pop16();
            } while (CarryFlag);
            break;
        }
        return NearRet();
    }

    /// <summary>Inputs: BP. Outputs: BP. Changes: all.</summary>
    public virtual Action unknown_1CFC_2E6E_1FE2E() {
        CheckExternalEvents(cs2, 0x2E6E);
        BX = SsUInt16[BP];
    L_2E71:
        while (true) {
            CheckExternalEvents(cs2, 0x2E71);
            SI = 0x2E4C;
            do {
                CheckExternalEvents(cs2, 0x2E74);
                AX = UInt16[CS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                AX = Alu16.Or(AX, AX);
                if ((short)AX < 0) {
                    goto L_2E71;
                }
                Stack.Push16(SI);
                SI = AX;
                NearCall(cs2, 0x2E80, unknown_1CFC_2E84_1FE44Entry);
                SI = Stack.Pop16();
            } while (CarryFlag);
            break;
        }
        return NearRet();
    }

    /// <summary>Inputs: CX, EBX, EBP, SI, ES, DS, FS, GS, DF. Outputs: CX, EBX, EBP, ES, DS, FS, GS, CF, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_2E84_1FE44() {
        ushort index;
        CheckExternalEvents(cs2, 0x2E84);
        Stack.Push16(CX);
        DI = CsGlobals.Word0198;
        AuxiliaryFlag = AluFlags.AddAuxiliary16(SI, DI);
        SI += DI;
        CX >>= 2;
        CX = Alu16.Shr(CX, 1);
        while (true) {
            CheckExternalEvents(cs2, 0x2E92);
            Stack.Push16(CX);
            Stack.Push16(SI);
            Stack.Push16(DI);
            CX = 0x0028;
            do {
                CheckExternalEvents(cs2, 0x2E98);
                AL = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                SI = Alu16.Add(SI, 7);
                AH = AL;
                DX = 8;
                do {
                    CheckExternalEvents(cs2, 0x2EA1);
                    UInt16[ES, DI] = AX;
                    index = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                    UInt16[ES, index] = AX;
                    DI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
                    UInt16[ES, DI] = AX;
                    index = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                    UInt16[ES, index] = AX;
                    DI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
                    CarryFlag = AluFlags.AddCarry16(DI, 0x0138);
                    DI += 0x0138;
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
                return unknown_1CFC_2EBF_1FE7F_Asm();
            }
        }
    }

    /// <summary>Inputs: CX, EBX, EBP, SI, ES, DS, FS, GS, DF. Outputs: CX, EBX, EBP, ES, DS, FS, GS, CF, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_2EC9_1FE89() {
        ushort index;
        CheckExternalEvents(cs2, 0x2EC9);
        Stack.Push16(CX);
        CX >>= 2;
        DI = CsGlobals.Word0198;
        SI = Alu16.Add(SI, DI);
        do {
            CheckExternalEvents(cs2, 0x2ED5);
            Stack.Push16(CX);
            Stack.Push16(SI);
            Stack.Push16(DI);
            CX = 0x0050;
            do {
                CheckExternalEvents(cs2, 0x2EDB);
                AL = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                SI = Alu16.Add(SI, 3);
                AH = AL;
                DX = 4;
                do {
                    CheckExternalEvents(cs2, 0x2EE4);
                    UInt16[ES, DI] = AX;
                    index = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                    UInt16[ES, index] = AX;
                    DI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
                    CarryFlag = AluFlags.AddCarry16(DI, 0x013C);
                    DI += 0x013C;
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
        return unknown_1CFC_2EBF_1FE7F_Asm();
    }

    /// <summary>Inputs: CX, EDX, EBX, EBP, SI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, CF, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_2F02_1FEC2() {
        CheckExternalEvents(cs2, 0x2F02);
        Stack.Push16(CX);
        DI = CsGlobals.Word0198;
        AuxiliaryFlag = AluFlags.AddAuxiliary16(SI, DI);
        SI += DI;
        CX = Alu16.Shr(CX, 1);
        do {
            CheckExternalEvents(cs2, 0x2F0C);
            Stack.Push16(CX);
            Stack.Push16(SI);
            Stack.Push16(DI);
            CX = 0x00A0;
            do {
                CheckExternalEvents(cs2, 0x2F12);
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
        return unknown_1CFC_2EBF_1FE7F_Asm();
    }

}
