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
    /// <summary>Inputs: EAX, ECX, EDX, EBX, BP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_AE77_0C657() {
        unknown_017E_AE77_0C657Frame frame = new(Memory, State.SegmentRegisters, SP);
        CheckExternalEvents(cs2, 0xAE77);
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

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_AE8A_0C66A() {
        unknown_017E_AE8A_0C66AFrame frame = new(Memory, State.SegmentRegisters, SP);
        CheckExternalEvents(cs2, 0xAE8A);
        AX = Stack.Pop16();
        ushort temp_AE8D = AX;
        AX = frame.Arg12;
        frame.Arg12 = temp_AE8D;
        (BP, DI, SI, DX, CX, BX) = Stack.Restore6();
        return NearRet();
    }

    public readonly struct unknown_017E_AE8A_0C66AFrame(IMemory memory, SegmentRegisters segmentRegisters, ushort entrySp) {
        private readonly GeneratedStackFrame _slots = new(memory, segmentRegisters, entrySp);

        /// <summary>Word at SS:[entry SP + 0x000E].</summary>
        public ushort Arg12 { get => _slots.GetWord(0x000E); set => _slots.SetWord(0x000E, value); }
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_AFA0_0C780() {
        bool result13 = false;
        byte flagOperand_AFB0 = 0;
        CheckExternalEvents(cs2, 0xAFA0);
        Stack.Push16(AX);
        Stack.Push16(DsGlobals.Word54BF);
        switch (BP) {
            case 0x0915:
                NearCall(cs2, 0xAFA7, unknown_017E_0915_020F5Entry);
                break;
            case 0x4075:
                NearCall(cs2, 0xAFA7, unknown_017E_4075_05855Entry);
                break;
            default:
                throw FailAsUntested($"Untested near call target 0x{BP:X4} at 017E:AFA5");
        }
        BX = Stack.Pop16();
        BP = Stack.Pop16();
        do {
            CheckExternalEvents(cs2, 0xAFA9);
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, result13, DirectionFlag) = NearCall(cs2, 0xAFAC, () => unknown_017E_A989_0C169());
            if (result13) {
                goto L_AFAE;
            }
            flagOperand_AFB0 = DsGlobals.Byte552B;
            Alu8.Sub(flagOperand_AFB0, 0);
            if (flagOperand_AFB0 != 0) {
                VerifySpeculativeEntryOrFail(cs2, 0xAFB7, Signature_AFB7_jmp);
                return unknown_017E_A983_0C163();
            }
            AX = (ushort)(DsGlobals.Word54BF - BX);
            Alu16.Sub(AX, BP);
        } while (AX < BP);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    L_AFAE:
        VerifySpeculativeRunOrFail(cs2, 0xAFAE, SpeculativeRun_AFAE);
        CarryFlag = true;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, result13, DirectionFlag);
    }

    public virtual Action unknown_017E_AFA0_0C780_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_AFA0_0C780();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, flags, DF. Outputs: SI. Changes: all.</summary>
    public virtual ushort unknown_017E_AFC4_0C7A4() {
        ushort flagOperand_AFD0 = 0;
        CheckExternalEvents(cs2, 0xAFC4);
        Stack.Save(AX, CX);
        CX = AX;
        if (CX != 0) {
            Stack.Push16(FlagRegister16);
            InterruptFlag = true;
            do {
                AX = SsUInt16[0x54BF];
                CheckExternalEvents(cs2, 0xAFD0);
                do {
                    CheckExternalEvents(cs2, 0xAFD0);
                    flagOperand_AFD0 = SsUInt16[0x54BF];
                    Alu16.Sub(AX, flagOperand_AFD0);
                } while (AX == flagOperand_AFD0);
                CX--;
            } while (CX != 0);
            FlagRegister16 = Stack.Pop16();
            CheckExternalEvents(cs2, 0xAFDA);
        }
        (CX, AX) = Stack.Restore2();
        NearReturn();
        return SI;
    }

    public virtual Action unknown_017E_AFC4_0C7A4_Asm() {
        SI = unknown_017E_AFC4_0C7A4();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_AFDD_0C7BD() {
        ushort word1;
        CheckExternalEvents(cs2, 0xAFDD);
        Stack.Push16(DX);
        word1 = DsGlobals.Word5E43;
        (AX, DX) = Mul16(word1, 0xE56D);
        AX++;
        DsGlobals.Word5E43 = AX;
        AX = (ushort)((byte)(AX >> 8) | DL << 8);
        AX = Alu16.And(AX, BX);
        DX = Stack.Pop16();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_AFDD_0C7BD_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_AFDD_0C7BD();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_AFF2_0C7D2() {
        ushort word1;
        CheckExternalEvents(cs2, 0xAFF2);
        Stack.Push16(DX);
        word1 = DsGlobals.Word5E45;
        (AX, DX) = Mul16(word1, 0xCBD1);
        AX = Alu16.Inc(AX);
        DsGlobals.Word5E45 = AX;
        AX = (ushort)((byte)(AX >> 8) | DL << 8);
        DX = Stack.Pop16();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_AFF2_0C7D2_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_AFF2_0C7D2();
        return Returned;
    }

    /// <summary>Inputs: CX, DX, BX, DS. Outputs: none. Changes: all.</summary>
    public virtual void unknown_017E_B005_0C7E5() {
        ushort word1;
        CheckExternalEvents(cs2, 0xB005);
        VerifySpeculativeEntryOrFail(cs2, 0xB005, Signature_B005_push);
        Stack.Push16(CX);
        VerifySpeculativeEntryOrFail(cs2, 0xB006, Signature_B006_push);
        Stack.Push16(DX);
        VerifySpeculativeRunOrFail(cs2, 0xB007, SpeculativeRun_B007);
        AX = BX;
        CX = 0xFFFF;
        do {
            CheckExternalEvents(cs2, 0xB00C);
            VerifySpeculativeRunOrFail(cs2, 0xB00C, SpeculativeRun_B00C);
            CX <<= 1;
            AX = Alu16.Shr(AX, 1);
        } while (AX != 0);
        VerifySpeculativeEntryOrFail(cs2, 0xB012, Signature_B012_not);
        CX = (ushort)~CX;
        do {
            CheckExternalEvents(cs2, 0xB014);
            VerifySpeculativeRunOrFail(cs2, 0xB014, SpeculativeRun_B014);
            word1 = DsGlobals.Word5E47;
            (AX, DX) = Mul16(word1, 0xCBD1);
            AX++;
            DsGlobals.Word5E47 = AX;
            VerifySpeculativeRunOrFail(cs2, 0xB020, SpeculativeRun_B020);
            AL = AH;
            AH = DL;
            AX &= CX;
            Alu16.Sub(AX, BX);
        } while (AX > BX);
        VerifySpeculativeRunOrFail(cs2, 0xB02A, SpeculativeRun_B02A);
        (DX, CX) = Stack.Restore2();
        NearReturn();
        return;
    }

    public virtual Action unknown_017E_B005_0C7E5_Asm() {
        unknown_017E_B005_0C7E5();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, ESI, EDI, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, flags, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, bool result10, bool result11, bool result12, bool result13, bool result14, bool result15, bool result16) unknown_017E_B0A5_0C885() {
        ushort word1;
        ushort flagOperand_B0D0 = 0;
        byte flagOperand_B0EA = 0;
        CheckExternalEvents(cs2, 0xB0A5);
        BX = 0;
        AL = DsGlobals.Byte0080;
        SI = (ushort)(0x0080 + (ushort)(DirectionFlag ? -1 : 1));
        AH = 0;
        BP = AX;
        BP = Alu16.Add(BP, SI);
        Stack.Push16(CS);
        ES = Stack.Pop16();
        while (true) {
            CheckExternalEvents(cs2, 0xB0B3);
            (AL, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = NearCall(cs2, 0xB0B6, () => unknown_017E_B136_0C916());
            if (CarryFlag) {
                NearReturn();
                return (ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
            }
            if (ZeroFlag) {
                continue;
            }
            DL = AL;
            (AL, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = NearCall(cs2, 0xB0BF, () => unknown_017E_B136_0C916());
            if (!CarryFlag && !ZeroFlag) {
                AH = AL;
                (AL, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = NearCall(cs2, 0xB0C6, () => unknown_017E_B136_0C916());
                if (!CarryFlag && !ZeroFlag) {
                    (AL, DL) = (DL, AL);
                    DI = 0xB02D;
                    CX = 0x000F;
                    do {
                        CheckExternalEvents(cs2, 0xB0D0);
                        flagOperand_B0D0 = UInt16[ES, DI];
                        DI += (ushort)(DirectionFlag ? -2 : 2);
                        if (AX == flagOperand_B0D0 && DL == UInt8[ES, DI]) {
                            goto L_B0DF;
                        }
                        DI = Alu16.Add(DI, 6);
                        CX--;
                    } while (CX != 0);
                    goto L_B0DD;
                L_B0DF:
                    word1 = UInt16[ES, DI + 1];
                    BX |= word1;
                    DI += 3;
                    AX = 0;
                    flagOperand_B0EA = UInt8[ES, DI];
                    Alu8.Sub(0, flagOperand_B0EA);
                    DI += (ushort)(DirectionFlag ? -1 : 1);
                    if (0 == flagOperand_B0EA) {
                        goto L_B12A;
                    }
                    else {
                        break;
                    }
                L_B0DD:
                    ;
                }
            }
        L_B12A:
            SI = Alu16.Dec(SI);
            do {
                CheckExternalEvents(cs2, 0xB12B);
                (AL, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = NearCall(cs2, 0xB12E, () => unknown_017E_B136_0C916());
                if (CarryFlag) {
                    NearReturn();
                    return (ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
                }
            } while (!ZeroFlag);
        }
        VerifySpeculativeEntryOrFail(cs2, 0xB0ED, Signature_B0ED_call);
        NearCall(cs2, 0xB0F0, unknown_017E_B136_0C916_AsmEntry);
        throw FailAsUntested("Untested return from call at 017E:B0ED");
    }

    public virtual Action unknown_017E_B0A5_0C885_Asm() {
        (ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = unknown_017E_B0A5_0C885();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: AL, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, flags, DF. Changes: all.</summary>
    public virtual (byte result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14, bool result15, bool result16, bool result17, bool result18) unknown_017E_B136_0C916() {
        byte byte1 = 0;
        CheckExternalEvents(cs2, 0xB136);
        byte1 = 0x0D;
        if (SI < BP) {
            byte1 = UInt8[DS, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            if (byte1 >= 0x61) {
                VerifySpeculativeEntryOrFail(cs2, 0xB141, Signature_B141_and);
                byte1 &= 0xDF;
            }
        }
        Alu8.Sub(byte1, 0x20);
        NearReturn();
        return (byte1, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_B136_0C916_Asm() {
        (AL, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = unknown_017E_B136_0C916();
        return Returned;
    }

    /// <summary>Inputs: AX, CX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: AH, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_B146_0C926() {
        CheckExternalEvents(cs2, 0xB146);
        Stack.Save(CX, SI);
        AX = Alu16.Add(AX, 0x0054);
        SI = AX;
        NearCall(cs2, 0xB150, unknown_017E_BA15_0D1F5Entry);
        SI = Stack.Pop16();
        CX = Stack.Pop16();
        AX = ES;
        AX = Alu16.Sub(AX, 0x0010);
        do {
            CheckExternalEvents(cs2, 0xB157);
            UInt16[DS, SI] = AX;
            SI = Alu16.Add(SI, 4);
            CX--;
        } while (CX != 0);
        return NearRet();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_B15F_0C93F() {
        ushort count = 0;
        ushort index = 0;
        byte byte1 = 0;
        CheckExternalEvents(cs2, 0xB15F);
        AX = 0x1194;
        count = 0x0E08;
        Stack.Push16(DS);
        ES = Stack.Pop16();
        index = 0x47C6;
        DirectionFlag = false;
        AX = 0;
        SetStatusFlags(carry: false, parity: true, auxiliary: false, zero: true, sign: false, overflow: false);
        while (count != 0) {
            UInt16[ES, index] = AX;
            index += 2;
            count--;
        }
        DsGlobals.Word54B0 = BP;
        DsGlobals.Word54AE = DS;
        CX = 0xFC3C;
        DI = index;
        NearCall(cs2, 0xB185, unknown_017E_BA5B_0D23BEntry);
        AH = 0x19;
        byte1 = ServiceCall(Dos, () => Dos.ReadCurrentDefaultDrive());
        DsGlobals.Byte54BB = byte1;
        DsGlobals.Byte54BC = byte1;
        AL = DsGlobals.Byte3EBF;
        AX = Alu16.And(AX, 3);
        SI = 0x4406;
        CX = 0x002B;
        NearCall(cs2, 0xB19E, unknown_017E_B146_0C926Entry);
        AL = DsGlobals.Byte3EC0;
        AX &= 3;
        AX = Alu16.Add(AX, 4);
        SI = 0x44B2;
        CX = 5;
        NearCall(cs2, 0xB1B0, unknown_017E_B146_0C926Entry);
        ushort targetSegment_B1B0 = DsGlobals.Word44B2;
        ushort targetOffset_B1B0 = DsGlobals.Word44B0;
        if (targetSegment_B1B0 != cs6 || targetOffset_B1B0 != 0x0100) {
            throw FailAsUntested($"Untested far call target {targetSegment_B1B0:X4}:{targetOffset_B1B0:X4} at 017E:B1B0");
        }
        FarCall(cs2, 0xB1B4, cs6, unknown_209E_0100_20AE0Entry);
        ushort targetSegment_B1B4 = DsGlobals.Word440A;
        ushort targetOffset_B1B4 = DsGlobals.Word4408;
        if (targetSegment_B1B4 != cs5 || targetOffset_B1B4 != 0x0103) {
            throw FailAsUntested($"Untested far call target {targetSegment_B1B4:X4}:{targetOffset_B1B4:X4} at 017E:B1B4");
        }
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag) = FarCall(cs2, 0xB1B8, cs5, () => unknown_1CFC_0103_1D0C3());
        DsGlobals.Word5FEE = AX;
        (ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0xB1BE, () => unknown_017E_93F0_0ABD0());
        DsGlobals.Word54B8 = CX;
        DI = 0x5FF2;
        NearCall(cs2, 0xB1C8, unknown_017E_BA52_0D232Entry);
        DsGlobals.Word5FEC = BP;
        BP = Alu16.Or(BP, BP);
        if (BP == 0) {
            DI = 0x5FEA;
            NearCall(cs2, 0xB1D6, unknown_017E_BA52_0D232Entry);
        }
        ushort targetSegment_B1D6 = DsGlobals.Word4406;
        ushort targetOffset_B1D6 = DsGlobals.Word4404;
        if (targetSegment_B1D6 != cs5 || targetOffset_B1D6 != 0x0100) {
            throw FailAsUntested($"Untested far call target {targetSegment_B1D6:X4}:{targetOffset_B1D6:X4} at 017E:B1D6");
        }
        (AH, ECX, EDX, EBX, EBP, DS, FS, GS, DirectionFlag) = FarCall(cs2, 0xB1DA, cs5, () => unknown_1CFC_0100_1D0C0());
        AL = DsGlobals.Byte3EBF;
        Alu8.And(AL, 8);
        if ((AL & 8) != 0) {
            VerifySpeculativeEntryOrFail(cs2, 0xB1E1, Signature_B1E1_push);
            Stack.Push16(AX);
            VerifySpeculativeEntryOrFail(cs2, 0xB1E2, Signature_B1E2_call);
            NearCall(cs2, 0xB1E5, unknown_017E_B3EF_0CBCF_AsmEntry);
            throw FailAsUntested("Untested return from call at 017E:B1E2");
        }
        Alu8.And(AL, 0x10);
        if ((AL & 0x10) == 0) {
            (ECX, EDX, EBX, EBP, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = NearCall(cs2, 0xB1ED, () => unknown_017E_B337_0CB17());
        }
        NearCall(cs2, 0xB1F0, unknown_017E_B229_0CA09Entry);
        NearCall(cs2, 0xB1F3, unknown_017E_B43D_0CC1DEntry);
        AL = DsGlobals.Byte3EBF;
        AL = Alu8.And(AL, 4);
        BP = 0x54BF;
        ushort targetSegment_B1FB = DsGlobals.Word4476;
        ushort targetOffset_B1FB = DsGlobals.Word4474;
        if (targetSegment_B1FB != cs5 || targetOffset_B1FB != 0x0154) {
            throw FailAsUntested($"Untested far call target {targetSegment_B1FB:X4}:{targetOffset_B1FB:X4} at 017E:B1FB");
        }
        FarCall(cs2, 0xB1FF, cs5, unknown_1CFC_0154_1D114Entry);
        DsGlobals.Word6011 = 0x3DAC;
        DsGlobals.Byte600F = 0xFF;
        AX = 0;
        BX = 0x00C7;
        CX = Alu16.Xor(CX, CX);
        DX = 0x013F;
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0xB217, () => unknown_017E_A67F_0BE5F());
        BX = 0x00AB;
        DX = 0x00ED;
        NearCall(cs2, 0xB220, unknown_017E_A66E_0BE4EEntry);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0xB223, () => unknown_017E_93E7_0ABC7());
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = NearCall(cs2, 0xB226, () => unknown_017E_940F_0ABEF());
        return unknown_017E_9776_0AF56();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, DS, FS, GS, flags, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_B229_0CA09() {
        CheckExternalEvents(cs2, 0xB229);
        InterruptFlag = false;
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0xB22D, () => unknown_017E_B2CE_0CAAE());
        AX = Alu16.Xor(AX, AX);
        ES = 0;
        DI = 0x0020;
        Segment0000Globals.Word0020 = 0xB285;
        Stack.Push16(FlagRegister16);
        InterruptFlag = true;
        do {
            Alu8.Sub(CsGlobals.ByteB2A1, 0);
            CheckExternalEvents(cs2, 0xB241);
        } while (ZeroFlag);
        UInt16[ES, DI] = 0xB8DF;
        FlagRegister16 = Stack.Pop16();
        CheckExternalEvents(cs2, 0xB249);
        AX = CsGlobals.WordB29F;
        AH = Alu8.Or(AH, AH);
        if (AH != 0) {
            AL = Alu8.Or(AL, AL);
            if (AL != 0) {
                CX = 0x1745;
                (AX, DX) = Div16(divisor: 0x1745, dividend: (uint)AX);
                DX <<= 1;
                if (DX >= 0x1745) {
                    AX++;
                }
                AX--;
                if ((short)AX < 0) {
                    VerifySpeculativeEntryOrFail(cs2, 0xB266, Signature_B266_inc);
                    AX++;
                }
                Alu16.Sub(AX, 0x000A);
                if (AX >= 0x000A) {
                    VerifySpeculativeEntryOrFail(cs2, 0xB26C, Signature_B26C_mov);
                    AL = 0x0A;
                }
                CsGlobals.ByteB94B = AL;
            }
        }
        AX = 0x1745;
        return unknown_017E_B275_0CA55_Asm();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, flags, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, flags, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14, bool result15, bool result16, bool result17, bool result18) unknown_017E_B275_0CA55() {
        CheckExternalEvents(cs2, 0xB275);
        Stack.Push16(FlagRegister16);
        Stack.Push16(AX);
        InterruptFlag = false;
        PitPorts.WriteControlWord(0x36);
        AX = Stack.Pop16();
        PitPorts.WriteChannel0Data(AL);
        AL = AH;
        PitPorts.WriteChannel0Data(AL);
        FlagRegister16 = Stack.Pop16();
        CheckExternalEvents(cs2, 0xB284);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_B275_0CA55_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = unknown_017E_B275_0CA55();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_B285_0CA65() {
        CheckExternalEvents(cs2, 0xB285);
        Stack.Push16(AX);
        PitPorts.WriteControlWord(0x36);
        AL = PitPorts.ReadChannel0Data();
        AH = AL;
        AL = PitPorts.ReadChannel0Data();
        (AH, AL) = (AL, AH);
        CsGlobals.WordB29F = AX;
        CsGlobals.ByteB2A1 = Alu8.Inc(CsGlobals.ByteB2A1);
        AX = Stack.Pop16();
        return unknown_017E_B8DF_0D0BF();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: DS. Changes: all.</summary>
    public virtual Action unknown_017E_B2A2_0CA82() {
        byte flagOperand_B2A2 = 0;
        ushort flagOperand_B2AE = 0;
        CheckExternalEvents(cs2, 0xB2A2);
        flagOperand_B2A2 = DsGlobals.Byte3EC0;
        Alu8.And(flagOperand_B2A2, 0x80);
        if ((flagOperand_B2A2 & 0x80) == 0) {
            flagOperand_B2AE = CsGlobals.WordB6B5;
            Alu16.Sub(flagOperand_B2AE, 0);
            if (flagOperand_B2AE != 0) {
                AH = 0x45;
                NearCall(cs2, 0xB2BB, unknown_017E_B6BB_0CE9BEntry);
            }
            DX = CsGlobals.WordB6B9;
            DX = Alu16.Or(DX, DX);
            if (DX != 0) {
                AH = 0x45;
                NearCall(cs2, 0xB2C9, unknown_017E_B6C0_0CEA0Entry);
            }
            AX = Alu16.Xor(AX, AX);
            (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = NearCall(cs2, 0xB2CE, () => unknown_017E_B275_0CA55());
            return unknown_017E_B2CE_0CAAE_Asm();
        }
        VerifySpeculativeRunOrFail(cs2, 0xB2A9, SpeculativeRun_B2A9);
        AH = 0x0A;
        NearCall(cs2, 0xB2AE, unknown_017E_B8A0_0D080Entry);
        throw FailAsUntested("Untested return from call at 017E:B2AB");
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, DS, FS, GS, flags, DF. Outputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_B2CE_0CAAE() {
        ushort word1;
        CheckExternalEvents(cs2, 0xB2CE);
        SI = 0x3E81;
        Stack.Push16(FlagRegister16);
        InterruptFlag = false;
        AX = DsGlobals.Word3E81;
        SI = (ushort)(0x3E81 + (ushort)(DirectionFlag ? -2 : 2));
        do {
            CheckExternalEvents(cs2, 0xB2D4);
            DI = AX;
            AX = UInt16[DS, SI];
            word1 = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
            (DI, AX) = (AX, DI);
            Stack.Push16(word1);
            SI = (ushort)(AX << 2);
            ES = 0;
            AX = UInt16[CS, DI];
            ushort temp_B2E6 = AX;
            AX = UInt16[ES, SI];
            UInt16[ES, SI] = temp_B2E6;
            UInt16[CS, DI] = AX;
            AX = UInt16[CS, DI + 2];
            ushort temp_B2F0 = AX;
            AX = UInt16[ES, SI + 2];
            UInt16[ES, SI + 2] = temp_B2F0;
            UInt16[CS, DI + 2] = AX;
            word1 = Stack.Pop16();
            AX = UInt16[DS, word1];
            SI = (ushort)(word1 + (ushort)(DirectionFlag ? -2 : 2));
            AX = Alu16.Or(AX, AX);
        } while ((short)AX >= 0);
        FlagRegister16 = Stack.Pop16();
        CheckExternalEvents(cs2, 0xB2FF);
        NearReturn();
        return (AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_B2CE_0CAAE_Asm() {
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag) = unknown_017E_B2CE_0CAAE();
        return Returned;
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action interrupt_handler_0x1C_017E_B300_0CAE0() {
        CheckExternalEvents(cs2, 0xB300);
        AX = Alu16.Xor(AX, AX);
        return InterruptRet();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, DS, FS, GS, flags, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, ushort result5, ushort result6, ushort result7, bool result8, bool result9, bool result10, bool result11, bool result12, bool result13, bool result14) unknown_017E_B337_0CB17() {
        byte byte1;
        ushort word1;
        CheckExternalEvents(cs2, 0xB337);
        AX = 0x3533;
        (BX, ES) = ServiceCall(Dos, () => Dos.ReadInterruptVector(0x33));
        AX = ES;
        AX = Alu16.Or(AX, BX);
        if (AX != 0) {
            AX = 0;
            InterruptCall(cs2, 0xB347, 0x33);
            AX = Alu16.Inc(AX);
            if (AX == 0) {
                CX = 0;
                DX = Alu16.Xor(DX, DX);
                AX = 4;
                InterruptCall(cs2, 0xB353, 0x33);
                do {
                    CheckExternalEvents(cs2, 0xB353);
                    DsGlobals.Byte3C10 = Alu8.Inc(DsGlobals.Byte3C10);
                    if (SignFlag) {
                        break;
                    }
                    byte1 = DsGlobals.Byte3C10;
                    word1 = Alu16.Shl(1, (int)byte1);
                    CX = word1;
                    AX = 4;
                    InterruptCall(cs2, 0xB369, 0x33);
                    AX = 3;
                    InterruptCall(cs2, 0xB36E, 0x33);
                } while (CX == 0);
                do {
                    CheckExternalEvents(cs2, 0xB370);
                    DsGlobals.Byte3C11 = Alu8.Inc(DsGlobals.Byte3C11);
                    if (SignFlag) {
                        break;
                    }
                    CL = DsGlobals.Byte3C11;
                    DX = Alu16.Shl(1, (int)CL);
                    AX = 4;
                    InterruptCall(cs2, 0xB384, 0x33);
                    AX = 3;
                    InterruptCall(cs2, 0xB389, 0x33);
                    DX = Alu16.Or(DX, DX);
                } while (DX == 0);
                DsGlobals.Word3C10 = Alu16.And(DsGlobals.Word3C10, 0x7F7F);
                CX = DsGlobals.Word3C10;
                word1 = Alu16.Shr(0x0010, (int)CL);
                byte1 = CH;
                DX = Alu16.Shr(0x0010, (int)byte1);
                CX = word1;
                AX = 0x000F;
                Stack.Push16(DX);
                InterruptCall(cs2, 0xB3AA, 0x33);
                DX = Stack.Pop16();
                AX = 0x0013;
                InterruptCall(cs2, 0xB3B0, 0x33);
            }
        }
        NearReturn();
        return (ECX, EDX, EBX, EBP, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_B337_0CB17_Asm() {
        (ECX, EDX, EBX, EBP, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = unknown_017E_B337_0CB17();
        return Returned;
    }

    /// <summary>Inputs: BX, DS, DF. Outputs: none. Changes: all.</summary>
    public virtual void unknown_017E_B3EF_0CBCF() {
        CheckExternalEvents(cs2, 0xB3EF);
        VerifySpeculativeRunOrFail(cs2, 0xB3EF, SpeculativeRun_B3EF);
        SI = 0xA7FE;
        BX = Alu16.Xor(BX, BX);
        CX = 4;
        do {
            CheckExternalEvents(cs2, 0xB3F7);
            VerifySpeculativeRunOrFail(cs2, 0xB3F7, SpeculativeRun_B3F7);
            AX = UInt16[CS, SI];
            SI += (ushort)(DirectionFlag ? -2 : 2);
            BX = Alu16.Or(BX, AX);
            CX--;
        } while (CX != 0);
        VerifySpeculativeRunOrFail(cs2, 0xB3FD, SpeculativeRun_B3FD);
        BX = Alu16.Or(BX, BX);
        if (BX != 0) {
            VerifySpeculativeEntryOrFail(cs2, 0xB434, Signature_B434_ret);
            NearReturn();
            return;
        }
        VerifySpeculativeEntryOrFail(cs2, 0xB401, Signature_B401_call);
        NearCall(cs2, 0xB404, unknown_017E_A806_0BFE6_AsmEntry);
        throw FailAsUntested("Untested return from call at 017E:B401");
    }

    public virtual Action unknown_017E_B3EF_0CBCF_Asm() {
        unknown_017E_B3EF_0CBCF();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_B43D_0CC1D() {
        byte flagOperand_B43D = 0;
        byte flagOperand_B447 = 0;
        byte flagOperand_B451 = 0;
        CheckExternalEvents(cs2, 0xB43D);
        flagOperand_B43D = DsGlobals.Byte3EC0;
        Alu8.And(flagOperand_B43D, 0x80);
        if ((flagOperand_B43D & 0x80) == 0) {
            flagOperand_B447 = DsGlobals.Byte3EC0;
            Alu8.And(flagOperand_B447, 0x48);
            if ((flagOperand_B447 & 0x48) != 0) {
                NearCall(cs2, 0xB451, unknown_017E_B6C7_0CEA7Entry);
            }
            flagOperand_B451 = DsGlobals.Byte3EC0;
            Alu8.And(flagOperand_B451, 0xE8);
            if ((flagOperand_B451 & 0xE8) != 0) {
                DI = 0x54B2;
                CX = CsGlobals.WordB435;
                AX = 0x004E;
                DsGlobals.Byte54B6 = 0x4E;
                CX += 0x004E;
                CX = Alu16.Add(CX, 0x004E);
                Stack.Push16(CX);
                CX = Alu16.Shl(CX, 1);
                NearCall(cs2, 0xB470, unknown_017E_BA52_0D232Entry);
                DI = DsGlobals.Word54B2;
                ES = DsGlobals.Word54B4;
                CX = Stack.Pop16();
                AX = Alu16.Xor(AX, AX);
                while (CX != 0) {
                    UInt16[ES, DI] = AX;
                    DI += (ushort)(DirectionFlag ? -2 : 2);
                    CX--;
                }
            }
            return NearRet();
        }
        VerifySpeculativeEntryOrFail(cs2, 0xB444, Signature_B444_call);
        NearCall(cs2, 0xB447, unknown_017E_B814_0CFF4Entry);
        throw FailAsUntested("Untested return from call at 017E:B444");
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, BP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: AX, CX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_B47A_0CC5A() {
        ushort index = 0;
        ushort word1;
        ushort count = 0;
        ushort index2;
        ushort flagOperand_B4DD = 0;
        ushort flagOperand_B4E2 = 0;
        ushort flagOperand_B50F = 0;
        CheckExternalEvents(cs2, 0xB47A);
        NearCall(cs2, 0xB47D, unknown_017E_AE77_0C657Entry);
        Stack.Push16(DS);
        Stack.Push16(ES);
        SP -= 6;
        BP = SP;
        Stack.Push16(DI);
        Stack.Push16(ES);
        index = DsGlobals.Word54B2;
        ES = DsGlobals.Word54B4;
        SI = AX;
        word1 = (ushort)(CsGlobals.WordB435 << 1);
        SsUInt16[BP] = word1;
        SI <<= 1;
        SI = Alu16.Add(SI, word1);
        DX = SI;
        AX = CsGlobals.WordB437;
        AX = Alu16.Inc(AX);
        UInt16[ES, SI + 0x009C] = AX;
        CsGlobals.WordB437 = AX;
        SsUInt16[BP + 2] = CX;
        DS = Stack.Pop16();
        SI = Stack.Pop16();
        do {
            CheckExternalEvents(cs2, 0xB4AE);
            DI = index;
            if (DI >= SsUInt16[BP]) {
                VerifySpeculativeEntryOrFail(cs2, 0xB4B3, Signature_B4B3_xor);
                DI = 0;
            }
            count = (ushort)((ushort)(SsUInt16[BP] - DI) >> 1);
            AX = Alu16.Xor(AX, AX);
            while (count != 0) {
                Alu16.Sub(AX, UInt16[ES, DI]);
                DI += (ushort)(DirectionFlag ? -2 : 2);
                count--;
                if (ZeroFlag) {
                    break;
                }
            }
            if (!ZeroFlag) {
                VerifySpeculativeEntryOrFail(cs2, 0xB4C2, Signature_B4C2_call);
                CX = count;
                NearCall(cs2, 0xB4C5, unknown_017E_B51F_0CCFF_AsmEntry);
                throw FailAsUntested("Untested return from call at 017E:B4C2");
            }
            DI -= 2;
            CX = 0;
            BX = DI;
            CarryFlag = (BX & 1) != 0;
            BX >>= 1;
            BX = Alu16.Inc(BX);
            SsUInt16[BP + 4] = BX;
            while (true) {
                CheckExternalEvents(cs2, 0xB4E9);
                (DI, DX) = (DX, DI);
                UInt16[ES, DI] = BX;
                AX = 0x0400;
                CX += 0x0400;
                SsUInt16[BP + 2] = Alu16.Sub(SsUInt16[BP + 2], 0x0400);
                if (CarryFlag || ZeroFlag) {
                    goto L_B4F8;
                }
                DI = (ushort)(DX + 2);
                flagOperand_B4DD = SsUInt16[BP];
                Alu16.Sub(DI, flagOperand_B4DD);
                if (DI >= flagOperand_B4DD) {
                    break;
                }
                flagOperand_B4E2 = UInt16[ES, DI];
                Alu16.Sub(flagOperand_B4E2, 0);
                if (flagOperand_B4E2 != 0) {
                    break;
                }
                BX = Alu16.Inc(BX);
            }
        L_B500:
            BX = SsUInt16[BP + 4];
            Stack.Push16(DX);
            NearCall(cs2, 0xB507, unknown_017E_B5D4_0CDB4Entry);
            DX = Stack.Pop16();
            index = DX;
            UInt16[ES, index] |= 0x8000;
            flagOperand_B50F = SsUInt16[BP + 2];
            Alu16.Sub(flagOperand_B50F, 0xFC00);
        L_B4F8:
            index2 = DX;
            AX = SsUInt16[BP + 2];
            UInt16[ES, index2] = AX;
            DI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
            CX = Alu16.Add(CX, AX);
            goto L_B500;
        } while (flagOperand_B50F <= 0xFC00);
        SP = Alu16.Add(SP, 6);
        ES = Stack.Pop16();
        DS = Stack.Pop16();
        DI = index;
        NearCall(cs2, 0xB51E, unknown_017E_AE8A_0C66AEntry);
        return NearRet();
    }

    /// <summary>Inputs: DX, BX, BP, SI, DI, ES. Outputs: none. Changes: all.</summary>
    public virtual void unknown_017E_B51F_0CCFF() {
        CheckExternalEvents(cs2, 0xB51F);
        VerifySpeculativeEntryOrFail(cs2, 0xB51F, Signature_B51F_push);
        Stack.Push16(DX);
        VerifySpeculativeEntryOrFail(cs2, 0xB520, Signature_B520_push);
        Stack.Push16(SI);
        VerifySpeculativeRunOrFail(cs2, 0xB521, SpeculativeRun_B521);
        SI = SsUInt16[BP];
        CX = 0x004E;
        DX = CsGlobals.WordB437;
        BX = Alu16.Xor(BX, BX);
        do {
            CheckExternalEvents(cs2, 0xB52E);
            VerifySpeculativeRunOrFail(cs2, 0xB52E, SpeculativeRun_B52E);
            AX = UInt16[ES, SI];
            if (AX != 0) {
                VerifySpeculativeRunOrFail(cs2, 0xB535, SpeculativeRun_B535);
                AX = DX;
                AX -= UInt16[ES, SI + 0x009C];
                if (AX >= BX) {
                    VerifySpeculativeRunOrFail(cs2, 0xB540, SpeculativeRun_B540);
                    DI = SI;
                    BX = AX;
                }
            }
            VerifySpeculativeRunOrFail(cs2, 0xB544, SpeculativeRun_B544);
            SI = Alu16.Add(SI, 2);
            CX--;
        } while (CX != 0);
        VerifySpeculativeRunOrFail(cs2, 0xB549, SpeculativeRun_B549);
        BX = Alu16.Or(BX, BX);
        if (BX == 0) {
            goto L_B55A;
        }
        do {
            CheckExternalEvents(cs2, 0xB54D);
            VerifySpeculativeRunOrFail(cs2, 0xB54D, SpeculativeRun_B54D);
            BX = UInt16[ES, DI];
            UInt16[ES, DI] = 0;
            VerifySpeculativeRunOrFail(cs2, 0xB552, SpeculativeRun_B552);
            CarryFlag = (BX & 0x8000) != 0;
            BX <<= 1;
            DI = BX;
            DI--;
            DI = Alu16.Dec(DI);
        } while (!CarryFlag);
    L_B55A:
        VerifySpeculativeRunOrFail(cs2, 0xB55A, SpeculativeRun_B55A);
        (SI, DX) = Stack.Restore2();
        NearReturn();
        return;
    }

    public virtual Action unknown_017E_B51F_0CCFF_Asm() {
        unknown_017E_B51F_0CCFF();
        return Returned;
    }

    /// <summary>Inputs: AX, CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: AX, CX, EDX, EBX, EBP, EDI, ES, DS, FS, GS, flags, DF. Changes: all.</summary>
    public virtual Action unknown_017E_B55D_0CD3D() {
        ushort word1;
        ushort word2;
        ushort word3 = 0;
        bool flag1 = false;
        CheckExternalEvents(cs2, 0xB55D);
        Stack.Push16(DX);
        Stack.Push16(DS);
        SI = DsGlobals.Word54B2;
        DS = DsGlobals.Word54B4;
        SI = (ushort)(CsGlobals.WordB435 + AX << 1);
        AX = UInt16[DS, SI];
        AX = Alu16.Or(AX, AX);
        if (AX != 0) {
            word1 = AX;
            word2 = (ushort)(CsGlobals.WordB437 + 1);
            UInt16[DS, SI + 0x009C] = word2;
            CsGlobals.WordB437 = word2;
            word3 = word1;
            Stack.Push16(DI);
            Stack.Push16(ES);
            BX = word3;
            DX = word3;
            CX = Alu16.Xor(CX, CX);
            do {
                CheckExternalEvents(cs2, 0xB58B);
                AX = word3;
                CX += 0x0400;
                flag1 = (AX & 0x8000) != 0;
                AX <<= 1;
                if (flag1) {
                    goto L_B5AE;
                }
                SI = (ushort)(AX - 2);
                DX++;
                word3 = UInt16[DS, SI];
                Alu16.Sub(word3, DX);
            } while (word3 == DX);
            AX = word3;
            flag1 = (AX & 0x8000) != 0;
            AX <<= 1;
            if (!flag1) {
                VerifySpeculativeRunOrFail(cs2, 0xB5A3, SpeculativeRun_B5A3);
                AX = Alu16.Shr(AX, 1);
                Stack.Push16(AX);
                VerifySpeculativeEntryOrFail(cs2, 0xB5A6, Signature_B5A6_call);
                NearCall(cs2, 0xB5A9, unknown_017E_B5C1_0CDA1Entry);
                throw FailAsUntested("Untested return from call at 017E:B5A6");
            }
        L_B5AE:
            AX = (ushort)((short)AX >> 1);
            CX = Alu16.Add(CX, AX);
            NearCall(cs2, 0xB5B5, unknown_017E_B5C1_0CDA1Entry);
            CX = DI;
            ES = Stack.Pop16();
            DI = Stack.Pop16();
            Stack.Push16(FlagRegister16);
            CX -= DI;
            FlagRegister16 = Stack.Pop16();
            CheckExternalEvents(cs2, 0xB5BD);
            CarryFlag = !CarryFlag;
        }
        DS = Stack.Pop16();
        DX = Stack.Pop16();
        return NearRet();
    }

    /// <summary>Inputs: ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: AX, EDX, EBX, EBP, EDI, FS, GS, flags, DF. Changes: all.</summary>
    public virtual Action unknown_017E_B5C1_0CDA1() {
        CheckExternalEvents(cs2, 0xB5C1);
        Stack.Save(CX, DI);
        Stack.Push16(DS);
        Stack.Push16(ES);
        BX = Alu16.Dec(BX);
        if (CsGlobals.WordB43B != 0xB7BA) {
            throw FailAsUntested($"Untested near call target 0x{CsGlobals.WordB43B:X4} at 017E:B5C6");
        }
        NearCall(cs2, 0xB5CB, unknown_017E_B7BA_0CF9AEntry);
        ES = Stack.Pop16();
        DS = Stack.Pop16();
        DI = Stack.Pop16();
        CX = Stack.Pop16();
        Stack.Push16(FlagRegister16);
        DI += CX;
        FlagRegister16 = Stack.Pop16();
        CheckExternalEvents(cs2, 0xB5D3);
        return NearRet();
    }

    /// <summary>Inputs: ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_B5D4_0CDB4() {
        CheckExternalEvents(cs2, 0xB5D4);
        Stack.Push16(SI);
        Stack.Push16(DS);
        Stack.Push16(ES);
        Stack.Push16(CX);
        BX = Alu16.Dec(BX);
        if (CsGlobals.WordB439 != 0xB776) {
            throw FailAsUntested($"Untested near call target 0x{CsGlobals.WordB439:X4} at 017E:B5D9");
        }
        NearCall(cs2, 0xB5DE, unknown_017E_B776_0CF56_AsmEntry);
        AX = Stack.Pop16();
        ES = Stack.Pop16();
        DS = Stack.Pop16();
        SI = Stack.Pop16();
        Stack.Push16(FlagRegister16);
        SI += AX;
        FlagRegister16 = Stack.Pop16();
        CheckExternalEvents(cs2, 0xB5E6);
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, flags, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_B6BB_0CE9B() {
        CheckExternalEvents(cs2, 0xB6BB);
        DX = CsGlobals.WordB6B5;
        return unknown_017E_B6C0_0CEA0();
    }

    /// <summary>Inputs: all. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_B6C0_0CEA0() {
        CheckExternalEvents(cs2, 0xB6C0);
        InterruptCall(cs2, 0xB6C2, 0x67);
        Alu8.Sub(AH, 0x80);
        CarryFlag = !CarryFlag;
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, flags, DF. Outputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_B6C7_0CEA7() {
        CheckExternalEvents(cs2, 0xB6C7);
        AH = 0x41;
        NearCall(cs2, 0xB6CC, unknown_017E_B6C0_0CEA0Entry);
        if (!CarryFlag) {
            CsGlobals.WordB6B7 = BX;
            AH = 0x42;
            BX = Alu16.Xor(BX, BX);
            NearCall(cs2, 0xB6DA, unknown_017E_B6C0_0CEA0Entry);
            if (!CarryFlag) {
                Alu16.Sub(BX, 3);
                if (BX >= 3) {
                    NearCall(cs2, 0xB6E4, unknown_017E_B72F_0CF0FEntry);
                    if ((DsGlobals.Byte3EC0 & 8) == 0) {
                        AH = 0x42;
                        BX = Alu16.Xor(BX, BX);
                        NearCall(cs2, 0xB6F2, unknown_017E_B6C0_0CEA0Entry);
                        if (!CarryFlag) {
                            goto L_B6F4;
                        }
                    }
                    goto L_B729;
                }
            L_B6F4:
                Alu16.Sub(BX, 0x0050);
                if (BX >= 0x0050) {
                    BX = 0x0050;
                }
                AX = (ushort)(BX << 1);
                if (AX != 0) {
                    AX <<= 2;
                    AX = Alu16.Shl(AX, 1);
                    CsGlobals.WordB435 = AX;
                    AH = 0x43;
                    NearCall(cs2, 0xB711, unknown_017E_B6C0_0CEA0Entry);
                    if (!CarryFlag) {
                        CsGlobals.WordB6B5 = DX;
                        SI = 0xB7BA;
                        DI = 0xB776;
                        CsGlobals.WordB439 = 0xB776;
                        CsGlobals.WordB43B = 0xB7BA;
                        return NearRet();
                    }
                }
            }
        }
    L_B729:
        VerifySpeculativeEntryOrFail(cs2, 0xB729, Signature_B729_and);
        DsGlobals.Byte3EC0 = Alu8.And(DsGlobals.Byte3EC0, 0xB7);
        VerifySpeculativeEntryOrFail(cs2, 0xB72E, Signature_B72E_ret);
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_B72F_0CF0F() {
        CheckExternalEvents(cs2, 0xB72F);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = NearCall(cs2, 0xB732, () => unknown_017E_84A8_09C88());
        if (!CarryFlag) {
            BX = 3;
            AH = 0x43;
            NearCall(cs2, 0xB73C, unknown_017E_B6C0_0CEA0Entry);
            if (!CarryFlag) {
                CsGlobals.WordB6B9 = DX;
                AX = 0x4401;
                BX = Alu16.Xor(BX, BX);
                NearCall(cs2, 0xB74B, unknown_017E_B6C0_0CEA0Entry);
                if (!CarryFlag) {
                    AX = 0x4402;
                    BX = 1;
                    NearCall(cs2, 0xB756, unknown_017E_B6C0_0CEA0Entry);
                    if (!CarryFlag) {
                        AX = 0x4403;
                        BX = 2;
                        NearCall(cs2, 0xB761, unknown_017E_B6C0_0CEA0Entry);
                        if (CarryFlag) {
                            goto L_B771;
                        }
                        AX = CsGlobals.WordB6B7;
                        DsGlobals.Word5FDE = AX;
                        DsGlobals.Word5FDC = 0x4000;
                        return NearRet();
                    }
                }
            L_B771:
                VerifySpeculativeRunOrFail(cs2, 0xB771, SpeculativeRun_B771);
                AH = 0x45;
                return unknown_017E_B6C0_0CEA0();
            }
        }
        return NearRet();
    }

    /// <summary>Inputs: ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, EDI, FS, GS, flags, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, bool result9, bool result10, bool result11, bool result12, bool result13, bool result14, bool result15) unknown_017E_B776_0CF56() {
        ushort word1;
        ushort word2 = 0;
        ushort word3 = 0;
        CheckExternalEvents(cs2, 0xB776);
        word1 = BX;
        AX = (ushort)(word1 << 2);
        (AL, AH) = (AH, AL);
        AuxiliaryFlag = false;
        AX &= 0x3C00;
        DI = AX;
        BX >>= 3;
        BX = Alu16.Shr(BX, 1);
        while (true) {
            CheckExternalEvents(cs2, 0xB78B);
            AX = 0x4400;
            NearCall(cs2, 0xB791, unknown_017E_B6BB_0CE9BEntry);
            if (CarryFlag) {
                return unknown_017E_B7B9_0CF99();
            }
            ES = CsGlobals.WordB6B7;
            word2 = CX;
            word3 = (ushort)(0x4000 - DI);
            if (word3 >= word2) {
                word3 = word2;
            }
            DX = word2;
            DX -= word3;
            CX = word3;
            CarryFlag = (CX & 1) != 0;
            CX >>= 1;
            while (CX != 0) {
                UInt16[ES, DI] = UInt16[DS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                DI += (ushort)(DirectionFlag ? -2 : 2);
                CX--;
            }
            CL = Alu8.Adc(CL, CL);
            while (CX != 0) {
                UInt8[ES, DI] = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                DI += (ushort)(DirectionFlag ? -1 : 1);
                CX--;
            }
            CX = DX;
            if (CX == 0) {
                break;
            }
            BX++;
            DI = Alu16.Xor(DI, DI);
        }
        CarryFlag = false;
        return unknown_017E_B7B9_0CF99();
    }

    public virtual Action unknown_017E_B776_0CF56_Asm() {
        (EAX, ECX, EDX, EBX, EBP, EDI, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = unknown_017E_B776_0CF56();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, BX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: AX, EDX, EBX, EBP, FS, GS, flags, DF. Changes: all.</summary>
    public virtual Action unknown_017E_B7BA_0CF9A() {
        ushort word1;
        ushort word2 = 0;
        ushort word3 = 0;
        CheckExternalEvents(cs2, 0xB7BA);
        word1 = BX;
        AX = (ushort)(word1 << 2);
        (AL, AH) = (AH, AL);
        AuxiliaryFlag = false;
        AX &= 0x3C00;
        SI = AX;
        BX >>= 3;
        BX = Alu16.Shr(BX, 1);
        while (true) {
            CheckExternalEvents(cs2, 0xB7CF);
            AX = 0x4400;
            NearCall(cs2, 0xB7D5, unknown_017E_B6BB_0CE9BEntry);
            if (CarryFlag) {
                return unknown_017E_B7B9_0CF99_Asm();
            }
            DS = CsGlobals.WordB6B7;
            word2 = CX;
            word3 = (ushort)(0x4000 - SI);
            if (word3 >= word2) {
                word3 = word2;
            }
            DX = word2;
            DX -= word3;
            CX = word3;
            CarryFlag = (CX & 1) != 0;
            CX >>= 1;
            while (CX != 0) {
                UInt16[ES, DI] = UInt16[DS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                DI += (ushort)(DirectionFlag ? -2 : 2);
                CX--;
            }
            CL = Alu8.Adc(CL, CL);
            while (CX != 0) {
                UInt8[ES, DI] = UInt8[DS, SI];
                SI += (ushort)(DirectionFlag ? -1 : 1);
                DI += (ushort)(DirectionFlag ? -1 : 1);
                CX--;
            }
            CX = DX;
            if (CX == 0) {
                break;
            }
            BX++;
            SI = Alu16.Xor(SI, SI);
        }
        CarryFlag = false;
        return NearRet();
    }

    /// <summary>Inputs: none. Does not return.</summary>
    public virtual Action unknown_017E_B814_0CFF4() {
        CheckExternalEvents(cs2, 0xB814);
        VerifySpeculativeRunOrFail(cs2, 0xB814, SpeculativeRun_B814);
        AX = 0x4310;
        throw FailAsUntested("Untested interrupt at 017E:B817");
    }

    /// <summary>Inputs: none. Does not return.</summary>
    public virtual Action unknown_017E_B8A0_0D080() {
        CheckExternalEvents(cs2, 0xB8A0);
        VerifySpeculativeRunOrFail(cs2, 0xB8A0, SpeculativeRun_B8A0);
        DX = CsGlobals.WordB7FE;
        VerifySpeculativeEntryOrFail(cs2, 0xB897, Signature_B897_call);
        throw FailAsUntested("Untested indirect far call at 017E:B897");
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_B8DF_0D0BF() {
        byte flagOperand_B8E8 = 0;
        byte flagOperand_B8F9 = 0;
        byte flagOperand_B900 = 0;
        CheckExternalEvents(cs2, 0xB8DF);
        Stack.Push16(AX);
        Stack.Push16(DS);
        Stack.Push16(ES);
        AX = 0x0D48;
        DS = 0x0D48;
        DirectionFlag = false;
        flagOperand_B8E8 = Segment0D48Globals.Byte54BA;
        Alu8.Sub(flagOperand_B8E8, 0);
        if ((sbyte)flagOperand_B8E8 <= 0) {
            Segment0D48Globals.Word54BF = Alu16.Inc(Segment0D48Globals.Word54BF);
            if (ZeroFlag) {
                Segment0D48Globals.Word54C1 += 1;
            }
            flagOperand_B8F9 = Segment0D48Globals.Byte00D3;
            Alu8.Sub(flagOperand_B8F9, 0);
            if ((sbyte)flagOperand_B8F9 >= 0) {
                VerifySpeculativeRunOrFail(cs2, 0xB900, SpeculativeRun_B900);
                flagOperand_B900 = Segment0D48Globals.Byte53BA;
                Alu8.Sub(flagOperand_B900, 0);
                if (flagOperand_B900 == 0) {
                    VerifySpeculativeRunOrFail(cs2, 0xB907, SpeculativeRun_B907);
                    Segment0D48Globals.Word51E4 = Alu16.Dec(Segment0D48Globals.Word51E4);
                    if (SignFlag) {
                        VerifySpeculativeRunOrFail(cs2, 0xB90D, SpeculativeRun_B90D);
                        AX = Segment0D48Globals.Word143E;
                        Segment0D48Globals.Word51E4 = AX;
                        Segment0D48Globals.Word00CF += 1;
                        Segment0D48Globals.Byte51E6 = Alu8.Inc(Segment0D48Globals.Byte51E6);
                    }
                }
            }
            NearCall(cs2, 0xB91E, unknown_017E_B92C_0D10CEntry);
        }
        ES = Stack.Pop16();
        DsGlobals.Byte54B7 = Alu8.Dec(DsGlobals.Byte54B7);
        if (SignFlag) {
            DsGlobals.Byte54B7 = UInt8[0x0000D12B];
            DS = Stack.Pop16();
            AX = Stack.Pop16();
            CS = biosSegment;
            return provided_interrupt_handler_8_F000_0006_F0006();
        }
        DS = Stack.Pop16();
        PicPorts.WritePrimaryCommand(0x20);
        AX = Stack.Pop16();
        return InterruptRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, CF, DF. Changes: all.</summary>
    /// Segment values at entry, from every call site: DS = 0x0D48.
    /// Direction flag at entry, from every call site: clear.
    public virtual Action unknown_017E_B92C_0D10C() {
        byte flagOperand_B92C = 0;
        CheckExternalEvents(cs2, 0xB92C);
        flagOperand_B92C = DsGlobals.Byte3EC0;
        Alu8.And(flagOperand_B92C, 0x10);
        if ((flagOperand_B92C & 0x10) == 0) {
            Stack.Push16(BX);
            Stack.Push16(CX);
            ushort targetSegment_B935 = DsGlobals.Word44C2;
            ushort targetOffset_B935 = DsGlobals.Word44C0;
            if (targetSegment_B935 != cs6 || targetOffset_B935 != 0x010C) {
                throw FailAsUntested($"Untested far call target {targetSegment_B935:X4}:{targetOffset_B935:X4} at 017E:B935");
            }
            FarCall(cs2, 0xB939, cs6, unknown_209E_010C_20AECEntry);
            DsGlobals.Byte5FE3 = AL;
            DsGlobals.Word5FE4 = BX;
            DsGlobals.Word5FE6 = CX;
            (CX, BX) = Stack.Restore2();
        }
        return NearRet();
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_B959_0D139() {
        ushort index = 0;
        byte flagOperand_B99C = 0;
        CheckExternalEvents(cs2, 0xB959);
        Stack.Save(AX, CX, DI);
        Stack.Push16(DS);
        AX = 0x0D48;
        DS = 0x0D48;
        DirectionFlag = false;
        AL = KeyboardControllerPorts.ReadData();
        Alu8.Sub(AL, 0xFF);
        if (AL == 0xFF) {
            VerifySpeculativeEntryOrFail(cs2, 0xB953, Signature_B953_call);
            NearCall(cs2, 0xB956, unknown_017E_BA03_0D1E3_AsmEntry);
            throw FailAsUntested("Untested return from call at 017E:B953");
        }
        index = (ushort)(AX & 0x007F);
        if (index < 0x005A) {
            index += 0x54C4;
            AX = (ushort)(short)(sbyte)AL;
            AH = (byte)~AH;
            (AL, AH) = (AH, AL);
            UInt8[DS, index] = AL;
            if (AL != 0) {
                AL = AH;
                Segment0D48Globals.Byte552B = AL;
                if (AL == 0x53) {
                    VerifySpeculativeRunOrFail(cs2, 0xB98B, SpeculativeRun_B98B);
                    AL = Segment0D48Globals.Byte54FC;
                    AL += Segment0D48Globals.Byte54E1;
                    if (AL == 0xFE) {
                        VerifySpeculativeEntryOrFail(cs2, 0xB9DA, Signature_B9DA_jmp);
                        CS = biosSegment;
                        VerifySpeculativeEntryOrFail(biosSegment, 0xFFF0, Signature_FFF0_hlt);
                        return Hlt();
                    }
                    VerifySpeculativeEntryOrFail(cs2, 0xB996, Signature_B996_mov);
                    AL = 0x53;
                }
                if (AL == 0x1F) {
                    VerifySpeculativeRunOrFail(cs2, 0xB99C, SpeculativeRun_B99C);
                    flagOperand_B99C = Segment0D48Globals.Byte54E1;
                    if (flagOperand_B99C == 0xFF) {
                        VerifySpeculativeRunOrFail(cs2, 0xB9A3, SpeculativeRun_B9A3);
                        Segment0D48Globals.Byte3EC0 ^= 0x10;
                        Stack.Push16(AX);
                        VerifySpeculativeEntryOrFail(cs2, 0xB9A9, Signature_B9A9_call);
                        throw FailAsUntested("Untested indirect far call at 017E:B9A9");
                    }
                }
                if (AL == 0x2E && Segment0D48Globals.Byte54E1 == 0xFF) {
                    if (Segment0D48Globals.Byte54BA != 0) {
                        goto L_B9B9;
                    }
                    Segment0D48Globals.Byte54BA += 1;
                    AL = PcSpeakerPorts.ReadPortB();
                    AL |= 0x80;
                    PcSpeakerPorts.WritePortB(AL);
                    AL &= 0x7C;
                    PcSpeakerPorts.WritePortB(AL);
                    AL = 0x20;
                    InterruptFlag = false;
                    PicPorts.WritePrimaryCommand(0x20);
                    Stack.Push16(BX);
                    Stack.Push16(DX);
                    Stack.Push16(SI);
                    Stack.Push16(BP);
                    Stack.Push16(ES);
                    Stack.Push16(DS);
                    ES = Stack.Pop16();
                    AX = Alu16.Xor(AX, AX);
                    InterruptCall(cs2, 0x0051, 0x33);
                    AX = 0x0D48;
                    DS = 0x0D48;
                    DI = index;
                    (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x0059, () => unknown_017E_AD84_0C564());
                    NearCall(cs2, 0x005C, unknown_017E_B2A2_0CA82Entry);
                    ushort targetSegment_005C = DsGlobals.Word44B6;
                    ushort targetOffset_005C = DsGlobals.Word44B4;
                    if (targetSegment_005C != cs6 || targetOffset_005C != 0x0103) {
                        throw FailAsUntested($"Untested far call target {targetSegment_005C:X4}:{targetOffset_005C:X4} at 017E:005C");
                    }
                    FarCall(cs2, 0x0060, cs6, unknown_209E_0103_20AE3Entry);
                    AX = 3;
                    AL = ServiceCall(Video, () => Video.SetVideoMode(3));
                    Stack.Push16(CS);
                    ES = Stack.Pop16();
                    DI = 0x007B;
                    AX = Alu16.Xor(AX, AX);
                    CX = 0x0100;
                    DL = 0xFF;
                    AX = 0x0C06;
                    InterruptCall(cs2, 0x0076, 0x21);
                    CS = cs1;
                    return TerminateCall(cs1, 0x0002, () => DosInt20.Terminate(AL));
                }
            }
        }
    L_B9B9:
        Alu8.Sub(AL, 0x70);
        if (AL >= 0x70) {
            VerifySpeculativeRunOrFail(cs2, 0xB9D1, SpeculativeRun_B9D1);
            DS = Stack.Pop16();
            DI = Stack.Pop16();
            CX = Stack.Pop16();
            AX = Stack.Pop16();
            CS = biosSegment;
            return provided_interrupt_handler_9_F000_0017_F0017();
        }
        AL = PcSpeakerPorts.ReadPortB();
        AL |= 0x80;
        PcSpeakerPorts.WritePortB(AL);
        AL = Alu8.And(AL, 0x7F);
        PcSpeakerPorts.WritePortB(AL);
        InterruptFlag = false;
        PicPorts.WritePrimaryCommand(0x20);
        DS = Stack.Pop16();
        (DI, CX, AX) = Stack.Restore3();
        return InterruptRet();
    }

    /// <summary>Inputs: AX, ES, DS, DF. Outputs: none. Changes: all.</summary>
    /// Segment values at entry, from every call site: DS = 0x0D48.
    /// Direction flag at entry, from every call site: clear.
    public virtual void unknown_017E_BA03_0D1E3() {
        ushort index = 0;
        ushort count = 0;
        CheckExternalEvents(cs2, 0xBA03);
        VerifySpeculativeEntryOrFail(cs2, 0xBA03, Signature_BA03_push);
        Stack.Push16(ES);
        VerifySpeculativeEntryOrFail(cs2, 0xBA04, Signature_BA04_push);
        Stack.Push16(DS);
        VerifySpeculativeRunOrFail(cs2, 0xBA05, SpeculativeRun_BA05);
        ES = Stack.Pop16();
        AX = Alu16.Xor(AX, AX);
        DsGlobals.Byte552B = 0;
        VerifySpeculativeRunOrFail(cs2, 0xBA0B, SpeculativeRun_BA0B);
        index = 0x54C4;
        for (count = 0x0067; count != 0; count--) {
            UInt8[ES, index] = AL;
            index += (ushort)(DirectionFlag ? -1 : 1);
        }
        VerifySpeculativeRunOrFail(cs2, 0xBA13, SpeculativeRun_BA13);
        ES = Stack.Pop16();
        DI = index;
        CX = count;
        NearReturn();
        return;
    }

    public virtual Action unknown_017E_BA03_0D1E3_Asm() {
        unknown_017E_BA03_0D1E3();
        return Returned;
    }

    /// <summary>Inputs: CX, EDX, EBX, EBP, SI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_BA15_0D1F5() {
        ushort index;
        CheckExternalEvents(cs2, 0xBA15);
        DsGlobals.Word54BD = SI;
        index = UInt16[DS, (SI << 1) + 0x42A7];
        AX = UInt16[DS, index];
        SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
        DX = SI;
        AX = Alu16.Or(AX, AX);
        if (AX == 0) {
            return unknown_017E_BA32_0D212();
        }
        CX = AX;
        Stack.Push16(DX);
        (CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0xBA2C, () => unknown_017E_BA7B_0D25B());
        DX = Stack.Pop16();
        NearCall(cs2, 0xBA30, unknown_017E_BA32_0D212Entry);
        return unknown_017E_BA5B_0D23B();
    }

    /// <summary>Inputs: CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_BA32_0D212() {
        ushort index = 0;
        ushort index2;
        ushort index3 = 0;
        bool flag1;
        ushort index4 = 0;
        byte byte1;
        byte flagOperand_BA35 = 0;
        byte flagOperand_BA46 = 0;
        CheckExternalEvents(cs2, 0xBA32);
        AX = DsGlobals.Word54BD;
        flagOperand_BA35 = DsGlobals.Byte54B6;
        Alu8.Sub(AL, flagOperand_BA35);
        if (AL < flagOperand_BA35) {
            NearCall(cs2, 0xBA3E, unknown_017E_B55D_0CD3DEntry);
            if (CarryFlag) {
                goto L_BA4F;
            }
        }
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0xBA43, () => unknown_017E_BB58_0D338());
        AX = DsGlobals.Word54BD;
        flagOperand_BA46 = DsGlobals.Byte54B6;
        Alu8.Sub(AL, flagOperand_BA46);
        if (AL < flagOperand_BA46) {
            NearCall(cs2, 0xBA4F, unknown_017E_B47A_0CC5AEntry);
        }
    L_BA4F:
        Stack.Push16(CX);
        Stack.Push16(DI);
        Stack.Push16(DS);
        Stack.Push16(ES);
        DS = Stack.Pop16();
        DX = (ushort)(DI + CX);
        CX = 6;
        index = DI;
        AX = Alu16.Xor(AX, AX);
        do {
            CheckExternalEvents(cs2, 0xBBDE);
            SI = index;
            AL = UInt8[DS, SI];
            index = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
            AH = Alu8.Add(AH, AL);
            CX--;
        } while (CX != 0);
        Alu8.Sub(AH, 0xAB);
        if (AH == 0xAB) {
            index2 = DI;
            AX = UInt16[DS, index2];
            SI = (ushort)(index2 + (ushort)(DirectionFlag ? -2 : 2));
            DI = AX;
            AL = UInt8[DS, SI];
            index = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
            AL = Alu8.Or(AL, AL);
            if (AL == 0) {
                AX = UInt16[DS, index];
                SI = (ushort)(index + (ushort)(DirectionFlag ? -2 : 2));
                CX = AX;
                SI -= 5;
                BP = SI;
                DI = (ushort)(DI + SI + 0x0010);
                index3 = (ushort)(SI + CX - 1);
                DI--;
                CX -= 6;
                DirectionFlag = true;
                flag1 = (CX & 1) != 0;
                CX >>= 1;
                if (flag1) {
                    UInt8[ES, DI] = UInt8[DS, index3];
                    index3--;
                    DI--;
                }
                SI = index3;
                SI--;
                DI--;
                while (CX != 0) {
                    UInt16[ES, DI] = UInt16[DS, SI];
                    SI -= 2;
                    DI -= 2;
                    CX--;
                }
                DirectionFlag = false;
                SI = (ushort)(DI + 2);
                DI = BP;
                BP = Alu16.Xor(BP, BP);
                while (true) {
                    CheckExternalEvents(cs2, 0xBC29);
                    BP = Alu16.Shr(BP, 1);
                    if (BP == 0) {
                        goto L_BC32;
                    }
                    if (!CarryFlag) {
                        goto L_BC3A;
                    }
                    else {
                        goto L_BC2F;
                    }
                L_BC32:
                    AX = UInt16[DS, SI];
                    SI += (ushort)(DirectionFlag ? -2 : 2);
                    BP = AX;
                    CarryFlag = true;
                    BP = Alu16.Rcr(BP, 1);
                    if (CarryFlag) {
                        goto L_BC2F;
                    }
                L_BC3A:
                    CX = 0;
                    CarryFlag = (BP & 1) != 0;
                    BP >>= 1;
                    if (BP == 0) {
                        AX = UInt16[DS, SI];
                        SI += (ushort)(DirectionFlag ? -2 : 2);
                        BP = AX;
                        CarryFlag = true;
                        BP = Alu16.Rcr(BP, 1);
                    }
                    if (CarryFlag) {
                        AX = UInt16[DS, SI];
                        index4 = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
                        CL = AL;
                        AX >>= 3;
                        AH |= 0xE0;
                        CL &= 7;
                        if (CL == 0) {
                            BX = AX;
                            byte1 = UInt8[DS, index4];
                            index4 += (ushort)(DirectionFlag ? -1 : 1);
                            CL = byte1;
                            AX = BX;
                            if (CL == 0) {
                                break;
                            }
                        }
                    }
                    else {
                        CarryFlag = (BP & 1) != 0;
                        BP >>= 1;
                        if (BP == 0) {
                            AX = UInt16[DS, SI];
                            SI += (ushort)(DirectionFlag ? -2 : 2);
                            BP = AX;
                            CarryFlag = true;
                            BP = Alu16.Rcr(BP, 1);
                        }
                        CX = (ushort)(CarryFlag ? 1 : 0);
                        CarryFlag = (BP & 1) != 0;
                        BP >>= 1;
                        if (BP == 0) {
                            AX = UInt16[DS, SI];
                            SI += (ushort)(DirectionFlag ? -2 : 2);
                            BP = AX;
                            CarryFlag = true;
                            BP = Alu16.Rcr(BP, 1);
                        }
                        CX = (ushort)(CX << 1 | (CarryFlag ? 1 : 0));
                        AL = UInt8[DS, SI];
                        index4 = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
                        AH = 0xFF;
                    }
                    AX = Alu16.Add(AX, DI);
                    SI = index4;
                    (SI, AX) = (AX, SI);
                    BX = DS;
                    DX = ES;
                    DS = DX;
                    CX++;
                    CX = Alu16.Inc(CX);
                    while (CX != 0) {
                        UInt8[ES, DI] = UInt8[DS, SI];
                        SI += (ushort)(DirectionFlag ? -1 : 1);
                        DI += (ushort)(DirectionFlag ? -1 : 1);
                        CX--;
                    }
                    DS = BX;
                    SI = AX;
                    continue;
                L_BC2F:
                    UInt8[ES, DI] = UInt8[DS, SI];
                    SI += (ushort)(DirectionFlag ? -1 : 1);
                    DI += (ushort)(DirectionFlag ? -1 : 1);
                }
                CX = DI;
                DS = Stack.Pop16();
                DI = Stack.Pop16();
                SP += 2;
                CX = Alu16.Sub(CX, DI);
                SI = index4;
                return NearRet();
            }
        }
        CarryFlag = true;
        DS = Stack.Pop16();
        (DI, CX) = Stack.Restore2();
        SI = index;
        return NearRet();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_BA52_0D232() {
        CheckExternalEvents(cs2, 0xBA52);
        SI = DsGlobals.Word54AC;
        ES = DsGlobals.Word54AE;
        UInt16[DS, DI] = SI;
        UInt16[DS, DI + 2] = ES;
        return unknown_017E_BA5B_0D23B();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_BA5B_0D23B() {
        ushort word1;
        CheckExternalEvents(cs2, 0xBA5B);
        AX = CX;
        AX += 0x000F;
        word1 = (ushort)((ushort)(AX >> 1 | (AX < 0x000F ? 1 : 0) << 15) >> 3);
        DsGlobals.Word54AE += word1;
        Stack.Push16(word1);
        AX = DsGlobals.Word54AE;
        Alu16.Sub(AX, DsGlobals.Word54B0);
        AX = Stack.Pop16();
        if (!CarryFlag && !ZeroFlag) {
            VerifySpeculativeEntryOrFail(cs2, 0xBA78, Signature_BA78_jmp);
            return unknown_017E_BB32_0D312();
        }
        return NearRet();
    }

    /// <summary>Inputs: none. Outputs: CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_BA7B_0D25B() {
        while (true) {
            CheckExternalEvents(cs2, 0xBA7B);
            DI = DsGlobals.Word54AC;
            ES = DsGlobals.Word54AE;
            AX = (ushort)(ES + CX);
            Alu16.Sub(AX, DsGlobals.Word54B0);
            if (CarryFlag) {
                break;
            }
            NearCall(cs2, 0xBA8D, unknown_017E_BA8F_0D26FEntry);
        }
        NearReturn();
        return (CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_BA7B_0D25B_Asm() {
        (CX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_BA7B_0D25B();
        return Returned;
    }

    /// <summary>Inputs: CX, DX, EBP, DS, FS, GS, DF. Outputs: none. Changes: all.</summary>
    public virtual Action unknown_017E_BA8F_0D26F() {
        ushort count = 0;
        CheckExternalEvents(cs2, 0xBA8F);
        Stack.Push16(CX);
        BP = DsGlobals.Word00CF;
        SI = 0x5E63;
        DI = 0x5F5B;
        CX = 0x003D;
        DX = Alu16.Xor(DX, DX);
        BX = 0;
        do {
            CheckExternalEvents(cs2, 0xBAA1);
            DI += 2;
            SI += 4;
            AX = UInt16[DS, SI + 2];
            AX = Alu16.Or(AX, AX);
            if (AX != 0) {
                AX = (ushort)(BP - UInt16[DS, DI]);
                Alu16.Sub(AX, DX);
                if (AX >= DX) {
                    DX = AX;
                    BX = SI;
                }
            }
            CX--;
        } while (CX != 0);
        BX = Alu16.Or(BX, BX);
        if (BX == 0) {
            VerifySpeculativeEntryOrFail(cs2, 0xBB31, Signature_BB31_pop);
            CX = Stack.Pop16();
            return unknown_017E_BB32_0D312();
        }
        DX = Alu16.Xor(DX, DX);
        DX = UInt16[DS, BX + 2];
        UInt16[DS, BX + 2] = 0;
        SI = 0x5E69;
        CX = 0x003D;
        BX = 0x8000;
        do {
            CheckExternalEvents(cs2, 0xBACE);
            AX = UInt16[DS, SI];
            SI += (ushort)(DirectionFlag ? -2 : 2);
            SI += 2;
            AX = Alu16.Sub(AX, DX);
            if ((ushort)(AX + DX) >= DX) {
                Alu16.Sub(AX, BX);
                if (AX < BX) {
                    BX = AX;
                }
            }
            CX--;
        } while (CX != 0);
        BX = Alu16.Or(BX, BX);
        if ((short)BX < 0) {
            VerifySpeculativeEntryOrFail(cs2, 0xBB2B, Signature_BB2B_mov);
            DsGlobals.Word54AE = DX;
            VerifySpeculativeRunOrFail(cs2, 0xBB2F, SpeculativeRun_BB2F);
            CX = Stack.Pop16();
            return NearRet();
        }
        SI = 0x5E65;
        CX = 0x003D;
        do {
            CheckExternalEvents(cs2, 0xBAE8);
            SI += 4;
            AX = UInt16[DS, SI];
            Alu16.Sub(AX, DX);
            if (AX >= DX) {
                AX = Alu16.Sub(AX, BX);
                UInt16[DS, SI] = AX;
            }
            CX--;
        } while (CX != 0);
        while (true) {
            CheckExternalEvents(cs2, 0xBAF7);
            ES = DX;
            DX += BX;
            DS = DX;
            SI = 0;
            DI = 0;
            AX = (ushort)(SsUInt16[0x54AE] - DX);
            if (AX <= 0x1000) {
                break;
            }
            CX = 0x8000;
            while (CX != 0) {
                UInt16[ES, DI] = UInt16[DS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                DI += (ushort)(DirectionFlag ? -2 : 2);
                CX--;
            }
            DX = ES;
            DX = Alu16.Add(DX, 0x1000);
        }
        for (count = (ushort)(AX << 3); count != 0; count--) {
            UInt16[ES, DI] = UInt16[DS, SI];
            SI += (ushort)(DirectionFlag ? -2 : 2);
            DI += (ushort)(DirectionFlag ? -2 : 2);
        }
        Stack.Push16(SS);
        DS = Stack.Pop16();
        DsGlobals.Word54AE = Alu16.Sub(DsGlobals.Word54AE, BX);
        CX = Stack.Pop16();
        return NearRet();
    }

    /// <summary>Inputs: ES, DS, PF, AF, ZF, SF, OF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_BB58_0D338() {
        ushort fileHandle = 0;
        ushort word1;
        ushort segment;
        ushort bytesReadOrErrorCode = 0;
        do {
            CheckExternalEvents(cs2, 0xBB58);
            Stack.Push16(DX);
            Stack.Push16(DI);
            Stack.Push16(ES);
            (AX, CarryFlag) = ServiceCall(Dos, () => Dos.OpenFile(0, Dos.StringDecoder.GetDosString(DS, DX, '\0')));
            if (CarryFlag) {
                VerifySpeculativeEntryOrFail(cs2, 0xBB62, Signature_BB62_call);
                NearCall(cs2, 0xBB65, unknown_017E_BBAE_0D38EEntry);
                throw FailAsUntested("Untested return from call at 017E:BB62");
            }
            fileHandle = AX;
            Stack.Push16(DS);
            word1 = ES;
            segment = word1;
            DX = DI;
            (bytesReadOrErrorCode, CarryFlag) = ServiceCall(Dos, () => Dos.ReadFile(fileHandle, 0xFFFF, segment, DX));
            DS = Stack.Pop16();
            CX = bytesReadOrErrorCode;
            Stack.Push16(FlagRegister16);
            (AX, CarryFlag) = ServiceCall(Dos, () => Dos.CloseFile(fileHandle, 0x3E));
            BX = fileHandle;
            FlagRegister16 = Stack.Pop16();
            CheckExternalEvents(cs2, 0xBB80);
            ES = Stack.Pop16();
            (DI, DX) = Stack.Restore2();
        } while (CarryFlag);
        AL = DsGlobals.Byte54BB;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0xBB8B, () => unknown_017E_BBB9_0D399());
        CarryFlag = false;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_BB58_0D338_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_BB58_0D338();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: none. Changes: all.</summary>
    public virtual Action unknown_017E_BBAE_0D38E() {
        CheckExternalEvents(cs2, 0xBBAE);
        VerifySpeculativeRunOrFail(cs2, 0xBBAE, SpeculativeRun_BBAE);
        AL = DsGlobals.Byte54BC;
        AL--;
        Alu8.Sub(AL, 2);
        if ((sbyte)(AL - 2) >= 0) {
            return unknown_017E_BBB9_0D399_Asm();
        }
        VerifySpeculativeRunOrFail(cs2, 0xBBC5, SpeculativeRun_BBC5);
        AL = DsGlobals.Byte54BB;
        NearCall(cs2, 0xBBCB, unknown_017E_BBB9_0D399_AsmEntry);
        throw FailAsUntested("Untested return from call at 017E:BBC8");
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_BBB9_0D399() {
        byte driveIndex = 0;
        CheckExternalEvents(cs2, 0xBBB9);
        Stack.Push16(DX);
        DsGlobals.Byte54BC = AL;
        driveIndex = AL;
        AH = 0x0E;
        AL = ServiceCall(Dos, () => Dos.SelectDefaultDrive(driveIndex));
        DX = Stack.Pop16();
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_BBB9_0D399_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_BBB9_0D399();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_0858_02038() {
        CheckExternalEvents(cs2, 0x0858);
        AX = 0x002D;
        NearCall(cs2, 0x085E, unknown_017E_94A7_0AC87Entry);
        return unknown_017E_9580_0AD60();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_08AB_0208B() {
        CheckExternalEvents(cs2, 0x08AB);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_08AB_0208B_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_08AB_0208B();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_09C6_021A6() {
        CheckExternalEvents(cs2, 0x09C6);
        AX = 0x002F;
        NearCall(cs2, 0x09CC, unknown_017E_94A7_0AC87Entry);
        SI = 0x14D6;
        return unknown_017E_9580_0AD60();
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_0AF1_022D1() {
        CheckExternalEvents(cs2, 0x0AF1);
        BX = 0x0180;
        return unknown_017E_0AB6_02296();
    }

    /// <summary>Inputs: AH, ECX, DX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_0B16_022F6() {
        CheckExternalEvents(cs2, 0x0B16);
        DX = Alu16.Xor(DX, DX);
        NearCall(cs2, 0x0B1B, unknown_017E_0A2D_0220DEntry);
        NearCall(cs2, 0x0B1E, unknown_017E_2CFB_044DBEntry);
        return unknown_017E_7B9E_0937E();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_2AA2_04282() {
        CheckExternalEvents(cs2, 0x2AA2);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_2AA2_04282_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_2AA2_04282();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_2B73_04353() {
        CheckExternalEvents(cs2, 0x2B73);
        DsGlobals.Byte51E1 = 0;
        SI = 0x2B41;
        return unknown_017E_A5CA_0BDAA_Asm();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action unknown_017E_2B97_04377() {
        CheckExternalEvents(cs2, 0x2B97);
        DsGlobals.Byte5FDB = AL;
        NearCall(cs2, 0x2B9D, unknown_017E_94A7_0AC87Entry);
        AL = BL;
        AH = Alu8.Xor(AH, AH);
        DsGlobals.Byte51E0 = AL;
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x2BA7, () => unknown_017E_9559_0AD39());
        DX = (ushort)(SI + 6);
        return NearRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_2C53_04433() {
        ushort word1;
        CheckExternalEvents(cs2, 0x2C53);
        AX = 0x0033;
        NearCall(cs2, 0x2C59, unknown_017E_94A7_0AC87Entry);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x2C5C, () => unknown_017E_2C97_04477());
        word1 = (ushort)(DX + 0x000C);
        DsGlobals.Word5377 = word1;
        AX = BX;
        AX = Alu16.Add(AX, 8);
        DsGlobals.Word5379 = AX;
        return unknown_017E_2C6C_0444C();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_2C7D_0445D() {
        CheckExternalEvents(cs2, 0x2C7D);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_2C7D_0445D_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_2C7D_0445D();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, SI, DI, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_508B_0686B() {
        ushort index;
        ushort index2;
        CheckExternalEvents(cs2, 0x508B);
        Stack.Push16(DS);
        ES = Stack.Pop16();
        UInt16[ES, DI] = UInt16[DS, SI];
        index = (ushort)(SI + (ushort)(DirectionFlag ? -2 : 2));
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
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_508B_0686B_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_508B_0686B();
        return Returned;
    }

    /// <summary>Inputs: AH, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_842D_09C0D() {
        byte flagOperand_8434 = 0;
        byte flagOperand_843A = 0;
        CheckExternalEvents(cs2, 0x842D);
        AH = Alu8.Xor(AH, AH);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = NearCall(cs2, 0x8432, () => unknown_017E_84A8_09C88());
        if (CarryFlag) {
            return unknown_017E_845C_09C3C_Asm();
        }
        flagOperand_8434 = DsGlobals.Byte5FE1;
        Alu8.Sub(AL, flagOperand_8434);
        if (AL == flagOperand_8434) {
            return unknown_017E_845C_09C3C_Asm();
        }
        flagOperand_843A = DsGlobals.Byte5FE0;
        Alu8.Sub(AL, flagOperand_843A);
        if (AL != flagOperand_843A) {
            NearCall(cs2, 0x8443, unknown_017E_8472_09C52Entry);
        }
        DsGlobals.Byte5FE1 = AL;
        SI = DsGlobals.Word5FDC;
        ES = DsGlobals.Word5FDE;
        AL = DsGlobals.Byte5FE2;
        AX = Alu16.And(AX, 1);
        ushort targetSegment_8450 = DsGlobals.Word44BA;
        ushort targetOffset_8450 = DsGlobals.Word44B8;
        if (targetSegment_8450 != cs6 || targetOffset_8450 != 0x0106) {
            throw FailAsUntested($"Untested far call target {targetSegment_8450:X4}:{targetOffset_8450:X4} at 017E:8450");
        }
        FarCall(cs2, 0x8454, cs6, unknown_209E_0106_20AE6Entry);
        DsGlobals.Byte5FE3 = AL;
        AX = Alu16.Xor(AX, AX);
        DsGlobals.Word5FE8 = 0;
        return unknown_017E_845C_09C3C_Asm();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_950E_0ACEE() {
        CheckExternalEvents(cs2, 0x950E);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_950E_0ACEE_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_950E_0ACEE();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_95D1_0ADB1() {
        CheckExternalEvents(cs2, 0x95D1);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_95D1_0ADB1_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_95D1_0ADB1();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13) unknown_017E_9690_0AE70() {
        CheckExternalEvents(cs2, 0x9690);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_9690_0AE70_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZeroFlag, DirectionFlag) = unknown_017E_9690_0AE70();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_99FA_0B1DA() {
        CheckExternalEvents(cs2, 0x99FA);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_99FA_0B1DA_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_99FA_0B1DA();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12) unknown_017E_A719_0BEF9() {
        CheckExternalEvents(cs2, 0xA719);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_A719_0BEF9_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = unknown_017E_A719_0BEF9();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, DF. Outputs: all. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14, bool result15, bool result16, bool result17, bool result18) unknown_017E_A738_0BF18() {
        ushort word1;
        ushort word2;
        CheckExternalEvents(cs2, 0xA738);
        DsGlobals.Byte600F = Alu8.Inc(DsGlobals.Byte600F);
        if (SignFlag) {
            NearReturn();
            return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
        }
        VerifySpeculativeEntryOrFail(cs2, 0xA73E, Signature_A73E_jne);
        if (!ZeroFlag) {
            VerifySpeculativeEntryOrFail(cs2, 0xA767, Signature_A767_dec);
            DsGlobals.Byte600F = Alu8.Dec(DsGlobals.Byte600F);
            VerifySpeculativeEntryOrFail(cs2, 0xA76B, Signature_A76B_ret);
            NearReturn();
            return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
        }
        VerifySpeculativeEntryOrFail(cs2, 0xA740, Signature_A740_push);
        Stack.Push16(AX);
        VerifySpeculativeEntryOrFail(cs2, 0xA741, Signature_A741_push);
        Stack.Push16(BX);
        VerifySpeculativeEntryOrFail(cs2, 0xA742, Signature_A742_push);
        Stack.Push16(CX);
        VerifySpeculativeEntryOrFail(cs2, 0xA743, Signature_A743_push);
        Stack.Push16(DX);
        VerifySpeculativeEntryOrFail(cs2, 0xA744, Signature_A744_push);
        Stack.Push16(SI);
        VerifySpeculativeEntryOrFail(cs2, 0xA745, Signature_A745_push);
        Stack.Push16(DI);
        VerifySpeculativeEntryOrFail(cs2, 0xA746, Signature_A746_push);
        Stack.Push16(BP);
        VerifySpeculativeRunOrFail(cs2, 0xA747, SpeculativeRun_A747);
        word1 = DsGlobals.Word5FFF;
        word2 = DsGlobals.Word6001;
        DsGlobals.Word600B = word1;
        VerifySpeculativeEntryOrFail(cs2, 0xA753, Signature_A753_mov);
        DsGlobals.Word600D = word2;
        VerifySpeculativeRunOrFail(cs2, 0xA757, SpeculativeRun_A757);
        SI = DsGlobals.Word3C12;
        throw FailAsUntested("Untested indirect far call at 017E:A75B");
    }

    public virtual Action unknown_017E_A738_0BF18_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = unknown_017E_A738_0BF18();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual Action unknown_017E_A90D_0C0ED() {
        byte flagOperand_A910 = 0;
        CheckExternalEvents(cs2, 0xA90D);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, _, _, DirectionFlag) = NearCall(cs2, 0xA910, () => unknown_017E_A983_0C163());
        flagOperand_A910 = DsGlobals.Byte3977;
        Alu8.Sub(flagOperand_A910, 0);
        if (flagOperand_A910 != 0) {
            NearCall(cs2, 0xA91D, unknown_017E_AE8A_0C66AEntry);
            Alu8.Sub(DsGlobals.Byte552C, 1);
            CarryFlag = !CarryFlag;
            return NearRet();
        }
        VerifySpeculativeEntryOrFail(cs2, 0xA917, Signature_A917_call);
        NearCall(cs2, 0xA91A, unknown_017E_ADDC_0C5BC_AsmEntry);
        throw FailAsUntested("Untested return from call at 017E:A917");
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, ZF, DF. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CF, ZF, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14) unknown_017E_A92B_0C10B() {
        CheckExternalEvents(cs2, 0xA92B);
        CarryFlag = false;
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_A92B_0C10B_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ZeroFlag, DirectionFlag) = unknown_017E_A92B_0C10B();
        return Returned;
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, EDI, FS, GS, flags, DF. Outputs: EAX, ECX, EDX, EBX, EBP, EDI, FS, GS, flags, DF. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, ushort result7, ushort result8, bool result9, bool result10, bool result11, bool result12, bool result13, bool result14, bool result15) unknown_017E_B7B9_0CF99() {
        CheckExternalEvents(cs2, 0xB7B9);
        NearReturn();
        return (EAX, ECX, EDX, EBX, EBP, EDI, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
    }

    public virtual Action unknown_017E_B7B9_0CF99_Asm() {
        (EAX, ECX, EDX, EBX, EBP, EDI, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = unknown_017E_B7B9_0CF99();
        return Returned;
    }

    /// <summary>Inputs: ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Does not return.</summary>
    public virtual Action unknown_017E_BB32_0D312() {
        CheckExternalEvents(cs2, 0xBB32);
        VerifySpeculativeEntryOrFail(cs2, 0xBB32, Signature_BB32_call);
        NearCall(cs2, 0xBB35, unknown_017E_93F0_0ABD0_AsmEntry);
        throw FailAsUntested("Untested return from call at 017E:BB32");
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, DS, FS, GS, DF. Outputs: all. Changes: all.</summary>
    public virtual Action unknown_017E_2C6C_0444C() {
    entrydispatcher:
        CheckExternalEvents(cs2, 0x2C6C);
        Stack.Save(CX, BX, DX);
        NearCall(cs2, 0x2C72, unknown_017E_2CAB_0448BEntry);
        DX = Stack.Pop16();
        BX = Stack.Pop16();
        CX = Stack.Pop16();
        if (JumpDispatcher.Jump(unknown_017E_2C75_04455Entry, 0x0000)) {
            goto entrydispatcher;
        }
        return JumpDispatcher.RequiredJumpAsmReturn;
    }

    /// <summary>Inputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Outputs: AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DF. Changes: all.</summary>
    public virtual (ushort result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, bool result11) unknown_017E_845C_09C3C() {
        CheckExternalEvents(cs2, 0x845C);
        NearReturn();
        return (AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag);
    }

    public virtual Action unknown_017E_845C_09C3C_Asm() {
        (AX, ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, DirectionFlag) = unknown_017E_845C_09C3C();
        return Returned;
    }

}
