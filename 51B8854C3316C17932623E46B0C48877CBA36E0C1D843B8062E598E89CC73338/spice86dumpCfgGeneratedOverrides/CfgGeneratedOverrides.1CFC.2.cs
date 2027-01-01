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
                    CarryFlag = AluFlags.AddCarry16(BX, CX);
                    BX += CX;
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

    /// <summary>Inputs: AH, ECX, EDX, BX, BP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_1CFC_0BC7_1DB87() {
        bool flag1;
        while (true) {
            CheckExternalEvents(cs2, 0x0BC7);
            AL = UInt8[DS, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            flag1 = (sbyte)AL < 0;
            if (flag1) {
                goto L_0C02;
            }
            CX = AX;
            CH = 0;
            CX++;
            BP = Alu16.Sub(BP, CX);
            while (true) {
                CheckExternalEvents(cs2, 0x0BD3);
                AL = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                AX = (ushort)((byte)(AL & DL) | AL << 8);
                if (AL == 0) {
                    goto L_0BF7;
                }
                AL += DH;
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                CarryFlag = (AH & 8) != 0;
                AH >>= 4;
                if (AH == 0) {
                    goto L_0BFD;
                }
                else {
                    goto L_0BE2;
                }
            L_0BF7:
                DI++;
                CarryFlag = (AH & 8) != 0;
                AH >>= 4;
                if (AH != 0) {
                    goto L_0BE2;
                }
            L_0BFD:
                DI = Alu16.Inc(DI);
                CX--;
                if (CX != 0) {
                    continue;
                }
                else {
                    break;
                }
            L_0BE2:
                AL = AH;
                AL = Alu8.Add(AL, DH);
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                CX--;
                if (CX == 0) {
                    goto L_0BE9;
                }
            }
        L_0BE9:
            BP = Alu16.Or(BP, BP);
            if (BP != 0) {
                continue;
            }
            BX = Alu16.Dec(BX);
            if (BX != 0) {
                goto L_0BBC;
            }
            else {
                goto L_0BF0;
            }
        L_0C02:
            AH = 0;
            CX = (ushort)(0x0101 - AX);
            BP -= CX;
            AL = UInt8[DS, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            AX <<= 4;
            if (AX == 0) {
                goto L_0C29;
            }
            AL >>= 4;
            if (AL == 0) {
                goto L_0C33;
            }
            AL += DH;
            AH = Alu8.Or(AH, AH);
            if (AH == 0) {
                goto L_0C41;
            }
            AH += DH;
            while (CX != 0) {
                UInt16[ES, DI] = AX;
                DI += (ushort)(DirectionFlag ? -2 : 2);
                CX--;
            }
            goto L_0C20;
        L_0C41:
            do {
                CheckExternalEvents(cs2, 0x0C41);
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                DI = Alu16.Inc(DI);
                CX--;
            } while (CX != 0);
        L_0C20:
            BP = Alu16.Or(BP, BP);
            if (BP != 0) {
                continue;
            }
            else {
                goto L_0C24;
            }
        L_0C33:
            AL = AH;
            AL = Alu8.Add(AL, DH);
            do {
                CheckExternalEvents(cs2, 0x0C37);
                DI = Alu16.Inc(DI);
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                CX--;
            } while (CX != 0);
            BP = Alu16.Or(BP, BP);
            if (BP == 0) {
                goto L_0C24;
            }
            continue;
        L_0C29:
            CX <<= 1;
            DI += CX;
            BP = Alu16.Or(BP, BP);
            if (BP != 0) {
                continue;
            }
        L_0C24:
            BX = Alu16.Dec(BX);
            if (BX == 0) {
                break;
            }
        L_0BBC:
            BP = UInt16[0x0001DB7D];
            DI = (ushort)(DI - BP - BP);
            if (SelectorSignatureMatches(cs2, 0x0BC3, Signature_0BC3_add)) {
                goto L_0BC3_5118;
            }
            if (!SelectorSignatureMatches(cs2, 0x0BC3, Signature_0BC3_sub)) {
                throw FailAsUntested("Untested code variant at 1CFC:0BC3");
            }
            DI = Alu16.Sub(DI, 0x0140);
            continue;
        L_0BC3_5118:
            DI = Alu16.Add(DI, 0x0140);
        }
    L_0BF0:
        CsGlobals.Byte0BC4 = 0xC7;
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0BC7_1DB87_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_0BC7_1DB87();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, BX, EBP, ESI, DI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, flags, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12, bool result13, bool result14, bool result15, bool result16, bool result17) unknown_1CFC_0CF7_1DCB7() {
        ushort word1 = 0;
        byte index;
        bool flag1;
        CheckExternalEvents(cs2, 0x0CF7);
        CsGlobals.Byte0193 = CH;
        CH = 0;
        AX &= 0x03FF;
        CsGlobals.Word0CF3 = AX;
        word1 = DI;
        DI = (ushort)((ushort)((DI & 0x01FF) + 3) >> 2);
        DI <<= 1;
        CsGlobals.Word0D4F = DI;
        CsGlobals.Byte0D7F = 0xC7;
        if ((word1 & 0x2000) != 0) {
            CsGlobals.Byte0D7F = 0xEF;
            BX = (ushort)(BX + CX - 1);
        }
        CsGlobals.Byte0D92 = 0x47;
        Alu16.And(word1, 0x4000);
        if ((word1 & 0x4000) != 0) {
            CsGlobals.Byte0D92 = 0x4F;
            DX = Alu16.Add(DX, CsGlobals.Word0CF3);
            DX = Alu16.Dec(DX);
            DirectionFlag = true;
        }
        AX = word1;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x0D47, () => unknown_1CFC_0B99_1DB59());
        BX = Alu16.Xor(BX, BX);
        CsGlobals.Word0CF5 = 0;
        do {
            CheckExternalEvents(cs2, 0x0D4E);
            AX = UInt16[0x0001DD0F];
            Stack.Push16(SI);
            AX = (ushort)((ushort)AL * (ushort)BH);
            SI += AX;
            Stack.Push16(DI);
            Stack.Push16(CX);
            DX = Alu16.Xor(DX, DX);
            BX = SI;
            CX = CsGlobals.Word0CF3;
            AH = CsGlobals.Byte0193;
            while (true) {
                CheckExternalEvents(cs2, 0x0D66);
                index = DH;
                flag1 = (index & 1) != 0;
                AL = UInt8[DS, BX + (ushort)(index >> 1)];
                if (flag1) {
                    AL >>= 4;
                }
                AL &= 0x0F;
                if (AL == 0) {
                    goto L_0D92_14699;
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
                    goto L_0D7B;
                }
            L_0D92_14699:
                if (SelectorSignatureMatches(cs2, 0x0D92, Signature_0D92_inc)) {
                    DI++;
                }
                else {
                    if (!SelectorSignatureMatches(cs2, 0x0D92, Signature_0D92_dec)) {
                        throw FailAsUntested("Untested code variant at 1CFC:0D92");
                    }
                    DI--;
                }
                DX = Alu16.Add(DX, BP);
                CX--;
                if (CX == 0) {
                    break;
                }
            }
        L_0D7B:
            CX = Stack.Pop16();
            DI = Stack.Pop16();
            SI = Stack.Pop16();
            if (SelectorSignatureMatches(cs2, 0x0D7E, Signature_0D7E_add)) {
                DI += 0x0140;
            }
            else {
                if (!SelectorSignatureMatches(cs2, 0x0D7E, Signature_0D7E_sub)) {
                    throw FailAsUntested("Untested code variant at 1CFC:0D7E");
                }
                DI -= 0x0140;
            }
            BX = CsGlobals.Word0CF5;
            BX = Alu16.Add(BX, BP);
            CsGlobals.Word0CF5 = BX;
            CX--;
        } while (CX != 0);
        DirectionFlag = false;
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0CF7_1DCB7_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = unknown_1CFC_0CF7_1DCB7();
        return Returned;
    }

    /// <summary>Inputs: CX, EDX, EBX, SI, DI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_1CFC_12BC_1E27C() {
        while (true) {
            CheckExternalEvents(cs2, 0x12BC);
            BP = UInt16[0x0001E27D];
            Stack.Push16(DI);
            while (true) {
                CheckExternalEvents(cs2, 0x12C0);
                AX = UInt16[DS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                BL = AL;
                AL &= DL;
                if (AL == 0) {
                    goto L_12F2;
                }
                AL += DH;
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                BL >>= 4;
                if (BL == 0) {
                    goto L_12FC;
                }
                AL = BL;
                goto L_12D1;
            L_12F2:
                DI++;
                AL |= BL;
                if (AL == 0) {
                    goto L_12FC;
                }
                AL >>= 4;
            L_12D1:
                AL += DH;
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                AL = AH;
                goto L_12D6;
            L_12FC:
                DI++;
                AL = AH;
                if (AL == 0) {
                    goto L_1303;
                }
            L_12D6:
                AL &= DL;
                if (AL == 0) {
                    CarryFlag = (AH & 8) != 0;
                    AH >>= 4;
                    if (AH == 0) {
                        goto L_1303;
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
                    goto L_1319;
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
            L_1319:
                DI++;
                BP = Alu16.Dec(BP);
                if (BP != 0) {
                    continue;
                }
                else {
                    goto L_131D;
                }
            L_1303:
                CarryFlag = AluFlags.AddCarry16(DI, 2);
                DI += 2;
                BP = Alu16.Dec(BP);
                if (BP == 0) {
                    goto L_1309;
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
        L_131D:
        L_1309:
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

    public virtual Action unknown_1CFC_12BC_1E27C_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_12BC_1E27C();
        return Returned;
    }

    /// <summary>Inputs: AL, ECX, EDX, EBP, SI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14, bool result15, bool result16, bool result17, bool result18) unknown_1CFC_15B4_1E574() {
        ushort word1;
        ushort index;
        ushort word2 = 0;
        ushort index2 = 0;
        ushort index3 = 0;
        CheckExternalEvents(cs2, 0x15B4);
        AH = AL;
        Stack.Push16(AX);
        word1 = UInt16[DS, SI];
        index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
        DX = word1;
        AX = UInt16[DS, index];
        SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
        BX = AX;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x15C0, () => unknown_1CFC_0B99_1DB59());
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
                    VerifySpeculativeEntryOrFail(cs2, 0x15E5, Signature_15E5_je);
                    if (BP == 0) {
                        goto L_15F6;
                    }
                    do {
                        CheckExternalEvents(cs2, 0x15E7);
                        VerifySpeculativeRunOrFail(cs2, 0x15E7, SpeculativeRun_15E7);
                        index3 = SI;
                        CX = BP;
                        while (CX != 0) {
                            UInt16[ES, index3] = AX;
                            index3 += (ushort)(DirectionFlag ? -2 : 2);
                            CX--;
                        }
                        VerifySpeculativeEntryOrFail(cs2, 0x15ED, Signature_15ED_stos);
                        UInt8[ES, index3] = AL;
                        DI = (ushort)(index3 + (ushort)(DirectionFlag ? -1 : 1));
                        VerifySpeculativeRunOrFail(cs2, 0x15EE, SpeculativeRun_15EE);
                        CarryFlag = AluFlags.AddCarry16(SI, 0x0140);
                        SI += 0x0140;
                        BX = Alu16.Dec(BX);
                    } while (BX != 0);
                    VerifySpeculativeEntryOrFail(cs2, 0x15F5, Signature_15F5_ret);
                    FarReturn();
                    return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
                L_15F6:
                    VerifySpeculativeEntryOrFail(cs2, 0x15F6, Signature_15F6_mov);
                    CX = BX;
                    do {
                        CheckExternalEvents(cs2, 0x15F8);
                        VerifySpeculativeEntryOrFail(cs2, 0x15F8, Signature_15F8_stos);
                        UInt8[ES, DI] = AL;
                        DI += (ushort)(DirectionFlag ? -1 : 1);
                        VerifySpeculativeRunOrFail(cs2, 0x15F9, SpeculativeRun_15F9);
                        DI = Alu16.Add(DI, 0x013F);
                        CX--;
                    } while (CX != 0);
                }
                else {
                    if (BP == 0) {
                        VerifySpeculativeEntryOrFail(cs2, 0x15FF, Signature_15FF_ret);
                        FarReturn();
                        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
                    }
                    do {
                        CheckExternalEvents(cs2, 0x15D7);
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
                VerifySpeculativeEntryOrFail(cs2, 0x15FF, Signature_15FF_ret);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
            }
        }
        VerifySpeculativeRunOrFail(cs2, 0x1600, SpeculativeRun_1600);
        AX = Stack.Pop16();
        SI = index2;
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_15B4_1E574_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = unknown_1CFC_15B4_1E574();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, BX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11, bool result12, bool result13) unknown_1CFC_176A_1E72A() {
        ushort index = 0;
        ushort index2 = 0;
        ushort index7;
        ushort index3 = 0;
        ushort index4 = 0;
        ushort index5 = 0;
        ushort index6 = 0;
        ushort index8;
        CheckExternalEvents(cs2, 0x176A);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x176D, () => unknown_1CFC_0B99_1DB59());
        BP = Alu16.Shr(BP, 1);
        if (CarryFlag) {
            if (BP == 0) {
                CX = AX;
                do {
                    CheckExternalEvents(cs2, 0x17E1);
                    index7 = DI;
                    UInt8[ES, DI] = UInt8[DS, index7];
                    SI = (ushort)(index7 + (ushort)(DirectionFlag ? -1 : 1));
                    DI += (ushort)(DirectionFlag ? -1 : 1);
                    DI = Alu16.Add(DI, 0x013F);
                    CX--;
                } while (CX != 0);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
            }
            BP = Alu16.Shr(BP, 1);
            if (CarryFlag) {
                if (BP == 0) {
                    CX = AX;
                    do {
                        CheckExternalEvents(cs2, 0x17F9);
                        index7 = DI;
                        UInt16[ES, DI] = UInt16[DS, index7];
                        SI = (ushort)(index7 + (ushort)(DirectionFlag ? -2 : 2));
                        index8 = (ushort)(DI + (ushort)(DirectionFlag ? -2 : 2));
                        UInt8[ES, index8] = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        DI = (ushort)(index8 + (ushort)(DirectionFlag ? -1 : 1));
                        DI = Alu16.Add(DI, 0x013D);
                        CX--;
                    } while (CX != 0);
                    FarReturn();
                    return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
                }
                DX = DI;
                do {
                    CheckExternalEvents(cs2, 0x17CC);
                    index5 = DX;
                    index6 = index5;
                    CX = BP;
                    while (CX != 0) {
                        UInt32[ES, index6] = UInt32[DS, index5];
                        index5 += (ushort)(DirectionFlag ? -4 : 4);
                        index6 += (ushort)(DirectionFlag ? -4 : 4);
                        CX--;
                    }
                    UInt16[ES, index6] = UInt16[DS, index5];
                    index7 = (ushort)(index5 + (ushort)(DirectionFlag ? -2 : 2));
                    index8 = (ushort)(index6 + (ushort)(DirectionFlag ? -2 : 2));
                    UInt8[ES, index8] = UInt8[DS, index7];
                    SI = (ushort)(index7 + (ushort)(DirectionFlag ? -1 : 1));
                    DI = (ushort)(index8 + (ushort)(DirectionFlag ? -1 : 1));
                    CarryFlag = AluFlags.AddCarry16(DX, 0x0140);
                    DX += 0x0140;
                    AX = Alu16.Dec(AX);
                } while (AX != 0);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
            }
            DX = DI;
            do {
                CheckExternalEvents(cs2, 0x17B4);
                index3 = DX;
                index4 = index3;
                CX = BP;
                while (CX != 0) {
                    UInt32[ES, index4] = UInt32[DS, index3];
                    index3 += (ushort)(DirectionFlag ? -4 : 4);
                    index4 += (ushort)(DirectionFlag ? -4 : 4);
                    CX--;
                }
                UInt8[ES, index4] = UInt8[DS, index3];
                SI = (ushort)(index3 + (ushort)(DirectionFlag ? -1 : 1));
                DI = (ushort)(index4 + (ushort)(DirectionFlag ? -1 : 1));
                CarryFlag = AluFlags.AddCarry16(DX, 0x0140);
                DX += 0x0140;
                AX = Alu16.Dec(AX);
            } while (AX != 0);
            FarReturn();
            return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
        }
        BP = Alu16.Shr(BP, 1);
        if (CarryFlag) {
            if (BP == 0) {
                CX = AX;
                do {
                    CheckExternalEvents(cs2, 0x17ED);
                    index7 = DI;
                    UInt16[ES, DI] = UInt16[DS, index7];
                    SI = (ushort)(index7 + (ushort)(DirectionFlag ? -2 : 2));
                    DI += (ushort)(DirectionFlag ? -2 : 2);
                    DI = Alu16.Add(DI, 0x013E);
                    CX--;
                } while (CX != 0);
                FarReturn();
                return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
            }
            DX = DI;
            do {
                CheckExternalEvents(cs2, 0x1796);
                index = DX;
                index2 = index;
                CX = BP;
                while (CX != 0) {
                    UInt32[ES, index2] = UInt32[DS, index];
                    index += (ushort)(DirectionFlag ? -4 : 4);
                    index2 += (ushort)(DirectionFlag ? -4 : 4);
                    CX--;
                }
                UInt16[ES, index2] = UInt16[DS, index];
                SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
                DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
                CarryFlag = AluFlags.AddCarry16(DX, 0x0140);
                DX += 0x0140;
                AX = Alu16.Dec(AX);
            } while (AX != 0);
        }
        else {
            if (BP != 0) {
                DX = DI;
                do {
                    CheckExternalEvents(cs2, 0x177F);
                    SI = DX;
                    DI = SI;
                    CX = BP;
                    while (CX != 0) {
                        UInt32[ES, DI] = UInt32[DS, SI];
                        SI += (ushort)(DirectionFlag ? -4 : 4);
                        DI += (ushort)(DirectionFlag ? -4 : 4);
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

    public virtual Action unknown_1CFC_176A_1E72A_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_176A_1E72A();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, DX, EBP, ESI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_1CFC_1804_1E7C4() {
        ushort index = 0;
        ushort count = 0;
        CheckExternalEvents(cs2, 0x1804);
        BX = 0x0040;
        DX = Alu16.Xor(DX, DX);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x180C, () => unknown_1CFC_0B99_1DB59());
        index = DI;
        for (count = 0x1AE0; count != 0; count--) {
            UInt32[ES, DI] = UInt32[DS, index];
            index += (ushort)(DirectionFlag ? -4 : 4);
            DI += (ushort)(DirectionFlag ? -4 : 4);
        }
        SI = index;
        CX = count;
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_1804_1E7C4_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, FS, GS, DirectionFlag) = unknown_1CFC_1804_1E7C4();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_1CFC_20B1_1F071() {
        byte flagOperand_20BA = 0;
        CheckExternalEvents(cs2, 0x20B1);
        Stack.Push16(DX);
        DX = CsGlobals.Word0194;
        do {
            CheckExternalEvents(cs2, 0x20B7);
            AL = In8(DX);
            AL &= 8;
            flagOperand_20BA = CsGlobals.Byte0197;
            Alu8.Sub(AL, flagOperand_20BA);
        } while (AL != flagOperand_20BA);
        DX = Stack.Pop16();
        BX = SsUInt16[BP];
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_20B1_1F071_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_20B1_1F071();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_1CFC_240D_1F3CD() {
        CheckExternalEvents(cs2, 0x240D);
        BX = Stack.Pop16();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_1CFC_240D_1F3CD_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_1CFC_240D_1F3CD();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, CF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, ushort result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13) unknown_1CFC_2E84_1FE44() {
        CheckExternalEvents(cs2, 0x2E84);
        AX = SsUInt16[BP];
        AX -= BX;
        Alu16.Sub(AX, 0x0024);
        CX = Stack.Pop16();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_2E84_1FE44_Asm() {
        (EAX, ECX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, CarryFlag, DirectionFlag) = unknown_1CFC_2E84_1FE44();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, CF, ZF, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_1CFC_0AE5_1DAA5() {
        CheckExternalEvents(cs2, 0x0AE5);
        ES = Stack.Pop16();
        Stack.PopAll16();
        return unknown_1CFC_0AE7_1DAA7_Asm();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_1CFC_0AE7_1DAA7() {
        CheckExternalEvents(cs2, 0x0AE7);
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_1CFC_0AE7_1DAA7_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_1CFC_0AE7_1DAA7();
        return Returned;
    }

}
