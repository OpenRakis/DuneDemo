using Spice86.Core.CLI;
using Spice86.Core.Emulator.CPU;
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
    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_1CFC_3151_20111() {
        ushort count2 = 0;
        ushort count3 = 0;
        ushort index = 0;
        ushort count = 0;
        CheckExternalEvents(cs2, 0x3151);
        Alu8.Sub(CL, 9);
        if (CL == 9) {
            index = CsGlobals.Word30FC;
            AX = Alu16.Xor(AX, AX);
            for (count = 0x12C0; count != 0; count--) {
                UInt16[ES, index] = AX;
                index += (ushort)(DirectionFlag ? -2 : 2);
            }
            DS = CsGlobals.Word20F1;
            Stack.Push16(CS);
            DI = index;
            CX = count;
            NearCall(cs2, 0x3113, unknown_1CFC_0AA4_1DA64Entry);
            return NearRet();
        }
        CsGlobals.Word30F8 = AX;
        DI = 0x7BC0;
        BP = 0x7D00;
        SI = 0x7BC0;
        BX = 0x7D00;
        DX = 0x004C;
        while (true) {
            CheckExternalEvents(cs2, 0x3171);
            DX--;
            if ((short)DX < 0) {
                goto L_31A3;
            }
            for (count2 = 0x00A0; count2 != 0; count2--) {
                UInt16[ES, DI] = UInt16[DS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                DI += (ushort)(DirectionFlag ? -2 : 2);
            }
            (DI, BP) = (BP, DI);
            (SI, BX) = (BX, SI);
            CX = 0x00A0;
            while (CX != 0) {
                UInt16[ES, DI] = UInt16[DS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                DI += (ushort)(DirectionFlag ? -2 : 2);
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
                    CheckExternalEvents(cs2, 0x3191);
                    SI -= CX;
                    CarryFlag = AluFlags.AddCarry16(BX, CX);
                    BX += CX;
                    AH = Alu8.Dec(AH);
                } while (AH != 0);
                AX = CsGlobals.Word30F8;
            }
            SI -= 0x0280;
            DI = Alu16.Sub(DI, 0x0280);
        }
        DI -= 0x0280;
    L_31A3:
        BX = DI;
        ushort temp_31A5 = BX;
        BX = CsGlobals.Word30FC;
        CsGlobals.Word30FC = temp_31A5;
        AX = Alu16.Xor(AX, AX);
        while (true) {
            CheckExternalEvents(cs2, 0x31AC);
            Alu16.Sub(BX, DI);
            if ((short)BX > (short)DI) {
                break;
            }
            count3 = 0x00A0;
            (BP, DI) = (DI, BP);
            while (count3 != 0) {
                UInt16[ES, DI] = AX;
                DI += (ushort)(DirectionFlag ? -2 : 2);
                count3--;
            }
            (BP, DI) = (DI, BP);
            CX = count3;
            CL = 0xA0;
            while (CX != 0) {
                UInt16[ES, DI] = AX;
                DI += (ushort)(DirectionFlag ? -2 : 2);
                CX--;
            }
            DI = Alu16.Sub(DI, 0x0280);
        }
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, FS, GS, CF, ZF, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_1CFC_0AA1_1DA61() {
        CheckExternalEvents(cs2, 0x0AA1);
        DS = Stack.Pop16();
        return unknown_1CFC_0AF7_1DAB7();
    }

    /// <summary>Inputs: AH, ECX, EDX, BX, BP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_1CFC_0BE2_1DBA2() {
        bool flag1;
        while (true) {
            CheckExternalEvents(cs2, 0x0BE2);
            AL = UInt8[DS, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            flag1 = (sbyte)AL < 0;
            if (flag1) {
                goto L_0C21;
            }
            CX = AX;
            CH = 0;
            CX++;
            BP = Alu16.Sub(BP, CX);
            while (true) {
                CheckExternalEvents(cs2, 0x0BEE);
                AL = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                AX = (ushort)((byte)(AL & DL) | AL << 8);
                if (AL == 0) {
                    DI++;
                    CarryFlag = (AH & 1) != 0;
                    AH >>= 1;
                    if (AH == 0) {
                        goto L_0C1C;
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
                    goto L_0C1C;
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
                    goto L_0C09;
                }
            L_0C1C:
                DI = Alu16.Inc(DI);
                CX--;
                if (CX == 0) {
                    break;
                }
            }
        L_0C09:
            BP = Alu16.Or(BP, BP);
            if (BP != 0) {
                continue;
            }
            BX = Alu16.Dec(BX);
            if (BX != 0) {
                goto L_0BD7;
            }
            else {
                goto L_0C10;
            }
        L_0C21:
            AH = 0;
            CX = (ushort)(0x0101 - AX);
            BP -= CX;
            AL = UInt8[DS, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            AX <<= 1;
            if (AX == 0) {
                goto L_0C52;
            }
            AX <<= 3;
            AL >>= 1;
            if (AL == 0) {
                goto L_0C5C;
            }
            AL >>= 3;
            AL += DH;
            AH = Alu8.Or(AH, AH);
            if (AH == 0) {
                goto L_0C6B;
            }
            AH += DH;
            while (CX != 0) {
                UInt16[ES, DI] = AX;
                DI += (ushort)(DirectionFlag ? -2 : 2);
                CX--;
            }
            goto L_0C49;
        L_0C6B:
            do {
                CheckExternalEvents(cs2, 0x0C6B);
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                DI = Alu16.Inc(DI);
                CX--;
            } while (CX != 0);
        L_0C49:
            BP = Alu16.Or(BP, BP);
            if (BP != 0) {
                continue;
            }
            else {
                goto L_0C4D;
            }
        L_0C5C:
            AL = AH;
            AL = Alu8.Add(AL, DH);
            do {
                CheckExternalEvents(cs2, 0x0C60);
                DI = Alu16.Inc(DI);
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                CX--;
            } while (CX != 0);
            BP = Alu16.Or(BP, BP);
            if (BP == 0) {
                goto L_0C4D;
            }
            continue;
        L_0C52:
            CX <<= 1;
            DI += CX;
            BP = Alu16.Or(BP, BP);
            if (BP != 0) {
                continue;
            }
        L_0C4D:
            BX = Alu16.Dec(BX);
            if (BX == 0) {
                break;
            }
        L_0BD7:
            BP = UInt16[0x0001DB98];
            DI = (ushort)(DI - BP - BP);
            if (SelectorSignatureMatches(cs2, 0x0BDE, Signature_0BDE_add)) {
                goto L_0BDE_4592;
            }
            if (!SelectorSignatureMatches(cs2, 0x0BDE, Signature_0BDE_sub)) {
                throw FailAsUntested("Untested code variant at 1CFC:0BDE");
            }
            DI = Alu16.Sub(DI, 0x0140);
            continue;
        L_0BDE_4592:
            DI = Alu16.Add(DI, 0x0140);
        }
    L_0C10:
        CsGlobals.Byte0BDF = 0xC7;
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0BE2_1DBA2_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_0BE2_1DBA2();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, flags, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12, bool result13, bool result14, bool result15, bool result16, bool result17) unknown_1CFC_0D21_1DCE1() {
        ushort word1 = 0;
        byte index;
        bool flag1;
        byte index2 = 0;
        CheckExternalEvents(cs2, 0x0D21);
        CsGlobals.Byte0193 = CH;
        CH = 0;
        AX &= 0x03FF;
        CsGlobals.Word0D1D = AX;
        word1 = DI;
        DI = (ushort)((ushort)((DI & 0x01FF) + 3) >> 2);
        DI <<= 1;
        CsGlobals.Word0D7A = DI;
        CsGlobals.Byte0DAF = 0xC7;
        if ((word1 & 0x2000) != 0) {
            CsGlobals.Byte0DAF = 0xEF;
            BX = (ushort)(BX + CX - 1);
        }
        CsGlobals.Byte0DC2 = 0x47;
        Alu16.And(word1, 0x4000);
        if ((word1 & 0x4000) != 0) {
            CsGlobals.Byte0DC2 = 0x4F;
            DX = Alu16.Add(DX, CsGlobals.Word0D1D);
            DX = Alu16.Dec(DX);
            DirectionFlag = true;
        }
        AX = word1;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x0D72, () => unknown_1CFC_0BB3_1DB73());
        BX = Alu16.Xor(BX, BX);
        CsGlobals.Word0D1F = 0;
        do {
            CheckExternalEvents(cs2, 0x0D79);
            AX = UInt16[0x0001DD3A];
            Stack.Push16(SI);
            AX = (ushort)((ushort)AL * (ushort)BH);
            SI += AX;
            Stack.Push16(DI);
            Stack.Push16(CX);
            DX = Alu16.Xor(DX, DX);
            BX = SI;
            CX = CsGlobals.Word0D1D;
            AH = CsGlobals.Byte0193;
            while (true) {
                CheckExternalEvents(cs2, 0x0D91);
                index = DH;
                flag1 = (index & 1) != 0;
                index2 = UInt8[DS, BX + (ushort)(index >> 1)];
                if (flag1) {
                    index2 >>= 4;
                }
                AL = index2;
                AL &= 0x0F;
                if (AL == 0) {
                    goto L_0DC2_14139;
                }
                AL += AH;
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                DX = Alu16.Add(DX, BP);
                CX--;
                if (CX != 0) {
                    continue;
                }
                else {
                    goto L_0DAB;
                }
            L_0DC2_14139:
                if (SelectorSignatureMatches(cs2, 0x0DC2, Signature_0DC2_inc)) {
                    DI++;
                }
                else {
                    if (!SelectorSignatureMatches(cs2, 0x0DC2, Signature_0DC2_dec)) {
                        throw FailAsUntested("Untested code variant at 1CFC:0DC2");
                    }
                    DI--;
                }
                DX = Alu16.Add(DX, BP);
                CX--;
                if (CX == 0) {
                    break;
                }
            }
        L_0DAB:
            CX = Stack.Pop16();
            DI = Stack.Pop16();
            SI = Stack.Pop16();
            if (SelectorSignatureMatches(cs2, 0x0DAE, Signature_0DAE_add)) {
                DI += 0x0140;
            }
            else {
                if (!SelectorSignatureMatches(cs2, 0x0DAE, Signature_0DAE_sub)) {
                    throw FailAsUntested("Untested code variant at 1CFC:0DAE");
                }
                DI -= 0x0140;
            }
            BX = CsGlobals.Word0D1F;
            BX = Alu16.Add(BX, BP);
            CsGlobals.Word0D1F = BX;
            CX--;
        } while (CX != 0);
        DirectionFlag = false;
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0D21_1DCE1_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = unknown_1CFC_0D21_1DCE1();
        return Returned;
    }

    /// <summary>Inputs: CX, EDX, EBX, SI, DI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_1CFC_1311_1E2D1() {
        while (true) {
            CheckExternalEvents(cs2, 0x1311);
            BP = UInt16[0x0001E2D2];
            Stack.Push16(DI);
            while (true) {
                CheckExternalEvents(cs2, 0x1315);
                AX = UInt16[DS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                BL = AL;
                AL &= DL;
                if (AL == 0) {
                    goto L_1351;
                }
                AL += DH;
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                BL >>= 4;
                if (BL == 0) {
                    goto L_1360;
                }
                AL = BL;
                goto L_132B;
            L_1351:
                DI++;
                AL |= BL;
                if (AL == 0) {
                    goto L_1360;
                }
                AL >>= 4;
            L_132B:
                AL += DH;
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                AL = AH;
                goto L_1330;
            L_1360:
                DI++;
                AL = AH;
                if (AL == 0) {
                    goto L_1367;
                }
            L_1330:
                AL &= DL;
                if (AL == 0) {
                    AH >>= 1;
                    if (AH == 0) {
                        goto L_1367;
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
                    goto L_137C;
                }
                AL = AH;
                CarryFlag = AluFlags.AddCarry8(AL, DH);
                AL += DH;
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                BP = Alu16.Dec(BP);
                if (BP != 0) {
                    continue;
                }
                else {
                    break;
                }
            L_137C:
                DI++;
                BP = Alu16.Dec(BP);
                if (BP != 0) {
                    continue;
                }
                else {
                    goto L_1380;
                }
            L_1367:
                CarryFlag = AluFlags.AddCarry16(DI, 2);
                DI += 2;
                BP = Alu16.Dec(BP);
                if (BP == 0) {
                    goto L_136D;
                }
            }
            DI = Stack.Pop16();
            DI = Alu16.Add(DI, 0x0140);
            CX--;
            if (CX != 0) {
                continue;
            }
            else {
                break;
            }
        L_1380:
        L_136D:
            DI = Stack.Pop16();
            DI = Alu16.Add(DI, 0x0140);
            CX--;
            if (CX == 0) {
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
            }
        }
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_1311_1E2D1_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_1311_1E2D1();
        return Returned;
    }

    /// <summary>Inputs: AL, ECX, EDX, EBP, SI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14, bool result15, bool result16, bool result17, bool result18) unknown_1CFC_1662_1E622() {
        ushort word1;
        ushort index;
        ushort word2 = 0;
        ushort index2 = 0;
        ushort index3 = 0;
        CheckExternalEvents(cs2, 0x1662);
        AH = AL;
        Stack.Push16(AX);
        word1 = UInt16[DS, SI];
        index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        DX = word1;
        AX = UInt16[DS, index];
        SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
        BX = AX;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x166E, () => unknown_1CFC_0BB3_1DB73());
        word2 = UInt16[DS, SI];
        index2 = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        BP = word2;
        BP = Alu16.Sub(BP, DX);
        if (!CarryFlag && !ZeroFlag) {
            word2 = UInt16[DS, index2];
            index2 += (ushort)(DirectionFlag ? -2 : 2);
            BX = Alu16.Sub(BX, word2);
            if ((ushort)(BX + word2) < word2) {
                AuxiliaryFlag = AluFlags.SubAuxiliary16(0, BX);
                BX = (ushort)-BX;
                AX = Stack.Pop16();
                SI = DI;
                BP = Alu16.Shr(BP, 1);
                if (CarryFlag) {
                    VerifySpeculativeEntryOrFail(cs2, 0x1693, Signature_1693_je);
                    if (BP == 0) {
                        goto L_16A4;
                    }
                    do {
                        CheckExternalEvents(cs2, 0x1695);
                        VerifySpeculativeRunOrFail(cs2, 0x1695, SpeculativeRun_1695);
                        index3 = SI;
                        CX = BP;
                        while (CX != 0) {
                            UInt16[ES, index3] = AX;
                            index3 += (ushort)(DirectionFlag ? -2 : 2);
                            CX--;
                        }
                        VerifySpeculativeEntryOrFail(cs2, 0x169B, Signature_169B_stos);
                        UInt8[ES, index3] = AL;
                        DI = (ushort)(index3 + (ushort)(DirectionFlag ? -1 : 1));
                        VerifySpeculativeRunOrFail(cs2, 0x169C, SpeculativeRun_169C);
                        CarryFlag = AluFlags.AddCarry16(SI, 0x0140);
                        SI += 0x0140;
                        BX = Alu16.Dec(BX);
                    } while (BX != 0);
                    VerifySpeculativeEntryOrFail(cs2, 0x16A3, Signature_16A3_ret);
                    FarReturn();
                    return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
                L_16A4:
                    VerifySpeculativeEntryOrFail(cs2, 0x16A4, Signature_16A4_mov);
                    CX = BX;
                    do {
                        CheckExternalEvents(cs2, 0x16A6);
                        VerifySpeculativeEntryOrFail(cs2, 0x16A6, Signature_16A6_stos);
                        UInt8[ES, DI] = AL;
                        DI += (ushort)(DirectionFlag ? -1 : 1);
                        VerifySpeculativeRunOrFail(cs2, 0x16A7, SpeculativeRun_16A7);
                        DI = Alu16.Add(DI, 0x013F);
                        CX--;
                    } while (CX != 0);
                }
                else {
                    if (BP == 0) {
                        VerifySpeculativeEntryOrFail(cs2, 0x16AD, Signature_16AD_ret);
                        FarReturn();
                        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
                    }
                    do {
                        CheckExternalEvents(cs2, 0x1685);
                        DI = SI;
                        CX = BP;
                        while (CX != 0) {
                            UInt16[ES, DI] = AX;
                            DI += (ushort)(DirectionFlag ? -2 : 2);
                            CX--;
                        }
                        CarryFlag = AluFlags.AddCarry16(SI, 0x0140);
                        SI += 0x0140;
                        BX = Alu16.Dec(BX);
                    } while (BX != 0);
                    FarReturn();
                    return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
                }
                VerifySpeculativeEntryOrFail(cs2, 0x16AD, Signature_16AD_ret);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
            }
        }
        VerifySpeculativeRunOrFail(cs2, 0x16AE, SpeculativeRun_16AE);
        AX = Stack.Pop16();
        SI = index2;
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_1662_1E622_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = unknown_1CFC_1662_1E622();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, BX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12, bool result13) unknown_1CFC_1817_1E7D7() {
        ushort index = 0;
        ushort index2 = 0;
        ushort index3;
        CheckExternalEvents(cs2, 0x1817);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x181A, () => unknown_1CFC_0BB3_1DB73());
        BP = Alu16.Shr(BP, 1);
        if (CarryFlag) {
            if (BP == 0) {
                CX = AX;
                do {
                    CheckExternalEvents(cs2, 0x1849);
                    index3 = DI;
                    UInt8[ES, DI] = UInt8[DS, index3];
                    SI = (ushort)(index3 + (ushort)(DirectionFlag ? -1 : 1));
                    DI += (ushort)(DirectionFlag ? -1 : 1);
                    DI = Alu16.Add(DI, 0x013F);
                    CX--;
                } while (CX != 0);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
            }
            DX = DI;
            do {
                CheckExternalEvents(cs2, 0x1836);
                index = DX;
                index2 = index;
                CX = BP;
                while (CX != 0) {
                    UInt16[ES, index2] = UInt16[DS, index];
                    index += (ushort)(DirectionFlag ? -2 : 2);
                    index2 += (ushort)(DirectionFlag ? -2 : 2);
                    CX--;
                }
                UInt8[ES, index2] = UInt8[DS, index];
                SI = (ushort)(index + (ushort)(DirectionFlag ? -1 : 1));
                DI = (ushort)(index2 + (ushort)(DirectionFlag ? -1 : 1));
                CarryFlag = AluFlags.AddCarry16(DX, 0x0140);
                DX += 0x0140;
                AX = Alu16.Dec(AX);
            } while (AX != 0);
        }
        else {
            if (BP != 0) {
                DX = DI;
                do {
                    CheckExternalEvents(cs2, 0x1822);
                    SI = DX;
                    DI = SI;
                    CX = BP;
                    while (CX != 0) {
                        UInt16[ES, DI] = UInt16[DS, SI];
                        SI += (ushort)(DirectionFlag ? -2 : 2);
                        DI += (ushort)(DirectionFlag ? -2 : 2);
                        CX--;
                    }
                    CarryFlag = AluFlags.AddCarry16(DX, 0x0140);
                    DX += 0x0140;
                    AX = Alu16.Dec(AX);
                } while (AX != 0);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
            }
        }
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_1817_1E7D7_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_1817_1E7D7();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, DX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_1CFC_1853_1E813() {
        ushort index = 0;
        ushort count = 0;
        CheckExternalEvents(cs2, 0x1853);
        BX = 0x0040;
        DX = Alu16.Xor(DX, DX);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x185B, () => unknown_1CFC_0BB3_1DB73());
        index = DI;
        for (count = 0x35C0; count != 0; count--) {
            UInt16[ES, DI] = UInt16[DS, index];
            index += (ushort)(DirectionFlag ? -2 : 2);
            DI += (ushort)(DirectionFlag ? -2 : 2);
        }
        SI = index;
        CX = count;
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_1853_1E813_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag) = unknown_1CFC_1853_1E813();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_1CFC_2109_1F0C9() {
        byte flagOperand_2112 = 0;
        CheckExternalEvents(cs2, 0x2109);
        Stack.Push16(DX);
        DX = CsGlobals.Word0194;
        do {
            CheckExternalEvents(cs2, 0x210F);
            AL = In8(DX);
            AL &= 8;
            flagOperand_2112 = CsGlobals.Byte0197;
            Alu8.Sub(AL, flagOperand_2112);
        } while (AL != flagOperand_2112);
        DX = Stack.Pop16();
        BX = SsUInt16[BP];
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_2109_1F0C9_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_2109_1F0C9();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_1CFC_245C_1F41C() {
        CheckExternalEvents(cs2, 0x245C);
        BX = Stack.Pop16();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_245C_1F41C_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_245C_1F41C();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, CF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, ushort result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13) unknown_1CFC_2EBF_1FE7F() {
        CheckExternalEvents(cs2, 0x2EBF);
        AX = SsUInt16[BP];
        AX -= BX;
        Alu16.Sub(AX, 0x0024);
        CX = Stack.Pop16();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_2EBF_1FE7F_Asm() {
        (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag) = unknown_1CFC_2EBF_1FE7F();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, CF, ZF, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_1CFC_0AF7_1DAB7() {
        CheckExternalEvents(cs2, 0x0AF7);
        ES = Stack.Pop16();
        BP = Stack.Pop16();
        DI = Stack.Pop16();
        SI = Stack.Pop16();
        DX = Stack.Pop16();
        CX = Stack.Pop16();
        BX = Stack.Pop16();
        AX = Stack.Pop16();
        return unknown_1CFC_0AFF_1DABF_Asm();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_1CFC_0AFF_1DABF() {
        CheckExternalEvents(cs2, 0x0AFF);
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0AFF_1DABF_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_0AFF_1DABF();
        return Returned;
    }

}
