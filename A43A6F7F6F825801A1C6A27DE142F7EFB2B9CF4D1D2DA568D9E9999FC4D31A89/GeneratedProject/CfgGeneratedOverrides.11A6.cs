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
    /// <summary>Inputs: ECX, BX, DS, FS, GS, DF. Does not return.</summary>
    public virtual Action unknown_11A6_002B_11A8B() {
        ushort word1 = 0;
        bool flag1 = false;
        bool flag2 = false;
        ushort word2;
        ushort index = 0;
        CheckExternalEvents(cs4, 0x002B);
        BP = CsGlobals.Word0008;
        DX = DS;
        do {
            CheckExternalEvents(cs4, 0x0032);
            word1 = BP;
            if (word1 > 0x1000) {
                VerifySpeculativeEntryOrFail(cs4, 0x0039, Signature_0039_mov);
                word1 = 0x1000;
            }
            BP -= word1;
            DX -= word1;
            BX -= word1;
            DS = DX;
            ES = BX;
            CL = 3;
            AX = word1;
            AX <<= 3;
            CX = AX;
            AX = (ushort)((AX << 1) - 2);
            SI = AX;
            DI = AX;
            while (CX != 0) {
                UInt16[ES, DI] = UInt16[DS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                DI += (ushort)(DirectionFlag ? -2 : 2);
                CX--;
            }
            BP = Alu16.Or(BP, BP);
        } while (BP != 0);
        DirectionFlag = false;
        ES = DX;
        DS = BX;
        SI = 0;
        DI = Alu16.Xor(DI, DI);
        DX = 0x0010;
        AX = DsGlobals.Word0000;
        SI = 2;
        BP = AX;
        while (true) {
            CheckExternalEvents(cs4, 0x0069);
            CarryFlag = (BP & 1) != 0;
            BP >>= 1;
            DX = Alu16.Dec(DX);
            if (DX == 0) {
                AX = UInt16[DS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                BP = AX;
                DL = 0x10;
            }
            if (!CarryFlag) {
                goto L_0078;
            }
            UInt8[ES, DI] = UInt8[DS, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            DI += (ushort)(DirectionFlag ? -1 : 1);
            continue;
        L_0078:
            CX = 0;
            flag1 = (BP & 1) != 0;
            BP >>= 1;
            DX--;
            if (DX == 0) {
                AX = UInt16[DS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                BP = AX;
                DL = 0x10;
            }
            if (flag1) {
                goto L_00A8;
            }
            flag2 = (BP & 1) != 0;
            BP >>= 1;
            DX--;
            if (DX == 0) {
                AX = UInt16[DS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                BP = AX;
                DL = 0x10;
            }
            CX = (ushort)(flag2 ? 1 : 0);
            CarryFlag = (BP & 1) != 0;
            BP >>= 1;
            DX--;
            if (DX == 0) {
                AX = UInt16[DS, SI];
                SI += (ushort)(DirectionFlag ? -2 : 2);
                BP = AX;
                DL = 0x10;
            }
            CX = Alu16.Rcl(CX, 1);
            CX++;
            CX = Alu16.Inc(CX);
            AL = UInt8[DS, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            BX = (ushort)(AL | 0xFF00);
            goto L_00BB;
        L_00A8:
            AX = UInt16[DS, SI];
            SI += (ushort)(DirectionFlag ? -2 : 2);
            BX = AX;
            CL = 3;
            BH = (byte)(BH >> 3 | 0xE0);
            CarryFlag = false;
            AH &= 7;
            if (AH == 0) {
                goto L_00C3;
            }
            CL = AH;
            CX++;
            CX = Alu16.Inc(CX);
            goto L_00BB;
        L_00C3:
            AL = UInt8[DS, SI];
            SI += (ushort)(DirectionFlag ? -1 : 1);
            if (AL == 0) {
                break;
            }
            Alu8.Sub(AL, 1);
            if (AL == 1) {
                goto L_00D1;
            }
            CL = AL;
            CX = Alu16.Inc(CX);
        L_00BB:
            do {
                CheckExternalEvents(cs4, 0x00BB);
                AL = UInt8[ES, BX + DI];
                UInt8[ES, DI] = AL;
                DI += (ushort)(DirectionFlag ? -1 : 1);
                CX--;
            } while (CX != 0);
            continue;
        L_00D1:
            BX = DI;
            DI = (ushort)((DI & 0x000F) + 0x2000);
            CL = 4;
            BX >>= 4;
            word2 = (ushort)(ES + BX - 0x0200);
            ES = word2;
            BX = SI;
            SI &= 0x000F;
            BX >>= 4;
            AX = DS;
            AX = Alu16.Add(AX, BX);
            DS = AX;
        }
        Stack.Push16(CS);
        DS = Stack.Pop16();
        index = 0x0158;
        BX = Stack.Pop16();
        BX += 0x0010;
        DX = BX;
        DI = Alu16.Xor(DI, DI);
        while (true) {
            CheckExternalEvents(cs4, 0x0109);
            SI = index;
            AL = UInt8[DS, SI];
            index = (ushort)(SI + (ushort)(DirectionFlag ? -1 : 1));
            if (AL == 0) {
                goto L_0124;
            }
            AH = 0;
            goto L_0110;
        L_0124:
            AX = UInt16[DS, index];
            index += (ushort)(DirectionFlag ? -2 : 2);
            if (AX != 0) {
                goto L_0131;
            }
            VerifySpeculativeRunOrFail(cs4, 0x0129, SpeculativeRun_0129);
            DX = Alu16.Add(DX, 0x0FFF);
            ES = DX;
            continue;
        L_0131:
            if (AX == 1) {
                break;
            }
        L_0110:
            DI += AX;
            AX = DI;
            DI &= 0x000F;
            CL = 4;
            AX >>= 4;
            DX += AX;
            ES = DX;
            UInt16[ES, DI] = Alu16.Add(UInt16[ES, DI], BX);
        }
        word2 = BX;
        DI = DsGlobals.Word0004;
        SI = (ushort)(DsGlobals.Word0006 + word2);
        DsGlobals.Word0002 += word2;
        AX = word2;
        AX -= 0x0010;
        DS = AX;
        ES = AX;
        BX = Alu16.Xor(BX, BX);
        InterruptFlag = false;
        SS = SI;
        SP = DI;
        InterruptFlag = true;
        CheckExternalEvents(cs4, 0x0155);
        ushort targetSegment_0155 = UInt16[CS, BX + 2];
        ushort targetOffset_0155 = UInt16[CS, BX];
        if (targetSegment_0155 != cs2 || targetOffset_0155 != 0x0000) {
            throw FailAsUntested($"Untested far jump target {targetSegment_0155:X4}:{targetOffset_0155:X4} at 11A6:0155");
        }
        CS = cs2;
        AX = 0xFC3C;
        (ECX, EDX, EBX, EBP, ESI, EDI, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = NearCall(cs2, 0x0006, () => unknown_017E_B0A5_0C885());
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
        CheckExternalEvents(cs2, 0x0024);
        NearCall(cs2, 0x0027, unknown_017E_B15F_0C93FEntry);
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DirectionFlag) = NearCall(cs2, 0x002A, () => unknown_017E_ACFD_0C4DD());
        NearCall(cs2, 0x002D, unknown_017E_0F51_02731Entry);
        SP = 0x47C4;
        InterruptFlag = true;
        CheckExternalEvents(cs2, 0x0031);
        NearCall(cs2, 0x0034, unknown_017E_0749_01F29Entry);
        throw FailAsUntested("Untested return from call at 017E:0031");
    }

}
