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
    /// <summary>Inputs: all. Outputs: none. Changes: all.</summary>
    public virtual Action provided_interrupt_handler_10_F000_0000_F0000() {
        CheckExternalEvents(biosSegment, 0x0000);
        // INT 10h: Video services selected by AH
        Callback(biosSegment, 0x0000, 0x0010);
        return InterruptRet();
    }

    /// <summary>Inputs: all. Outputs: all. Changes: all.</summary>
    public virtual Action provided_interrupt_handler_1C_F000_0005_F0005() {
        CheckExternalEvents(biosSegment, 0x0005);
        return InterruptRet();
    }

    /// <summary>Inputs: all. Outputs: all. Changes: all.</summary>
    public virtual Action provided_interrupt_handler_8_F000_0006_F0006() {
        CheckExternalEvents(biosSegment, 0x0006);
        // Spice86 callback: TimerInt8Handler.IncTickCounterValue
        Callback(biosSegment, 0x0006, 8);
        Stack.Push16(DS);
        Stack.Push16(AX);
        Stack.Push16(DX);
        InterruptCall(biosSegment, 0x000F, 0x1C);
        // Spice86 callback: TimerInt8Handler.AfterInt8Execution
        Callback(biosSegment, 0x000F, 0x0101);
        DX = Stack.Pop16();
        AX = Stack.Pop16();
        DS = Stack.Pop16();
        return InterruptRet();
    }

    /// <summary>Inputs: none. Outputs: all. Changes: all.</summary>
    public virtual Action provided_interrupt_handler_9_F000_0017_F0017() {
        CheckExternalEvents(biosSegment, 0x0017);
        VerifySpeculativeEntryOrFail(biosSegment, 0x0017, Signature_0017_callback);
        // INT 09h: BiosKeyboardInt9Handler
        Callback(biosSegment, 0x0017, 9);
        VerifySpeculativeEntryOrFail(biosSegment, 0x001B, Signature_001B_iret);
        return InterruptRet();
    }

    /// <summary>Inputs: none. Outputs: all. Changes: all.</summary>
    public virtual Action provided_interrupt_handler_70_F000_005D_F005D() {
        CheckExternalEvents(biosSegment, 0x005D);
        VerifySpeculativeEntryOrFail(biosSegment, 0x005D, Signature_005D_callback);
        // INT 70h: Rtc.HandleInterrupt
        Callback(biosSegment, 0x005D, 0x0070);
        VerifySpeculativeEntryOrFail(biosSegment, 0x0061, Signature_0061_iret);
        return InterruptRet();
    }

    /// <summary>Inputs: all. Outputs: all. Changes: all.</summary>
    public virtual Action provided_interrupt_handler_74_F000_0063_F0063() {
        CheckExternalEvents(biosSegment, 0x0063);
        VerifySpeculativeEntryOrFail(biosSegment, 0x0063, Signature_0063_call);
        ushort targetSegment_0063 = CsGlobals.Word006F;
        ushort targetOffset_0063 = CsGlobals.Word006D;
        if (targetSegment_0063 != biosSegment || targetOffset_0063 != 0x00ED) {
            throw FailAsUntested($"Untested far call target {targetSegment_0063:X4}:{targetOffset_0063:X4} at F000:0063");
        }
        FarCall(biosSegment, 0x0068, biosSegment, provided_mouse_driver_F000_00ED_F00EDEntry);
        VerifySpeculativeEntryOrFail(biosSegment, 0x0068, Signature_0068_callback);
        // Spice86 callback: BiosMouseInt74Handler.AfterMouseDriverExecution
        Callback(biosSegment, 0x0068, 0x0074);
        VerifySpeculativeEntryOrFail(biosSegment, 0x006C, Signature_006C_iret);
        return InterruptRet();
    }

    /// <summary>Inputs: none. Outputs: all. Changes: all.</summary>
    public virtual Action provided_interrupt_handler_B_F000_0071_F0071() {
        CheckExternalEvents(biosSegment, 0x0071);
        VerifySpeculativeEntryOrFail(biosSegment, 0x0071, Signature_0071_callback);
        // Spice86 callback: DefaultIrqHandler.HandleIrq
        Callback(biosSegment, 0x0071, 0x0104);
        VerifySpeculativeEntryOrFail(biosSegment, 0x0075, Signature_0075_iret);
        return InterruptRet();
    }

    /// <summary>Inputs: none. Outputs: all. Changes: all.</summary>
    public virtual Action provided_interrupt_handler_C_F000_0076_F0076() {
        CheckExternalEvents(biosSegment, 0x0076);
        VerifySpeculativeEntryOrFail(biosSegment, 0x0076, Signature_0076_callback);
        // Spice86 callback: DefaultIrqHandler.HandleIrq
        Callback(biosSegment, 0x0076, 0x0105);
        VerifySpeculativeEntryOrFail(biosSegment, 0x007A, Signature_007A_iret);
        return InterruptRet();
    }

    /// <summary>Inputs: none. Outputs: all. Changes: all.</summary>
    public virtual Action provided_interrupt_handler_D_F000_007B_F007B() {
        CheckExternalEvents(biosSegment, 0x007B);
        VerifySpeculativeEntryOrFail(biosSegment, 0x007B, Signature_007B_callback);
        // Spice86 callback: DefaultIrqHandler.HandleIrq
        Callback(biosSegment, 0x007B, 0x0106);
        VerifySpeculativeEntryOrFail(biosSegment, 0x007F, Signature_007F_iret);
        return InterruptRet();
    }

    /// <summary>Inputs: none. Outputs: all. Changes: all.</summary>
    public virtual Action provided_interrupt_handler_F_F000_0080_F0080() {
        CheckExternalEvents(biosSegment, 0x0080);
        VerifySpeculativeEntryOrFail(biosSegment, 0x0080, Signature_0080_callback);
        // Spice86 callback: DefaultIrqHandler.HandleIrq
        Callback(biosSegment, 0x0080, 0x0107);
        VerifySpeculativeEntryOrFail(biosSegment, 0x0084, Signature_0084_iret);
        return InterruptRet();
    }

    /// <summary>Inputs: none. Outputs: all. Changes: all.</summary>
    public virtual Action provided_interrupt_handler_72_F000_0085_F0085() {
        CheckExternalEvents(biosSegment, 0x0085);
        VerifySpeculativeEntryOrFail(biosSegment, 0x0085, Signature_0085_callback);
        // Spice86 callback: DefaultIrqHandler.HandleIrq
        Callback(biosSegment, 0x0085, 0x0108);
        VerifySpeculativeEntryOrFail(biosSegment, 0x0089, Signature_0089_iret);
        return InterruptRet();
    }

    /// <summary>Inputs: none. Outputs: all. Changes: all.</summary>
    public virtual Action provided_interrupt_handler_73_F000_008A_F008A() {
        CheckExternalEvents(biosSegment, 0x008A);
        VerifySpeculativeEntryOrFail(biosSegment, 0x008A, Signature_008A_callback);
        // Spice86 callback: DefaultIrqHandler.HandleIrq
        Callback(biosSegment, 0x008A, 0x0109);
        VerifySpeculativeEntryOrFail(biosSegment, 0x008E, Signature_008E_iret);
        return InterruptRet();
    }

    /// <summary>Inputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Outputs: none. Changes: all.</summary>
    public virtual Action provided_interrupt_handler_21_F000_009A_F009A() {
        byte flagOperand_00B3 = 0;
        CheckExternalEvents(biosSegment, 0x009A);
        Alu8.Sub(AH, 7);
        if (AH != 7) {
            Alu8.Sub(AH, 8);
            if (AH != 8) {
                Alu8.Sub(AH, 0x0A);
                if (AH != 0x0A) {
                    // INT 21h: Dos services selected by AH
                    Callback(biosSegment, 0x00A9, 0x0021);
                    return InterruptRet();
                }
            }
        }
        VerifySpeculativeEntryOrFail(biosSegment, 0x00AE, Signature_00AE_sti);
        InterruptFlag = true;
        CheckExternalEvents(biosSegment, 0x00AF);
        VerifySpeculativeEntryOrFail(biosSegment, 0x00AF, Signature_00AF_callback);
        // Spice86 callback: DosInt21Handler.CallbackCheckStdinReady
        Callback(biosSegment, 0x00AF, 0x010A);
        VerifySpeculativeRunOrFail(biosSegment, 0x00B3, SpeculativeRun_00B3);
        flagOperand_00B3 = CsGlobals.Byte0099;
        Alu8.Sub(flagOperand_00B3, 0);
        if (flagOperand_00B3 != 0) {
            VerifySpeculativeEntryOrFail(biosSegment, 0x00BF, Signature_00BF_callback);
            // Spice86 callback: DosInt21Handler.DispatchStdinInput
            Callback(biosSegment, 0x00BF, 0x010B);
            VerifySpeculativeEntryOrFail(biosSegment, 0x00C3, Signature_00C3_iret);
            return InterruptRet();
        }
        VerifySpeculativeEntryOrFail(biosSegment, 0x00BB, Signature_00BB_int);
        throw FailAsUntested("Untested interrupt at F000:00BB");
    }

    /// <summary>Inputs: all. Outputs: none. Changes: all.</summary>
    public virtual Action provided_interrupt_handler_33_F000_00E7_F00E7() {
        CheckExternalEvents(biosSegment, 0x00E7);
        // INT 33h: Mouse services selected by AX
        Callback(biosSegment, 0x00E7, 0x0033);
        return InterruptRet();
    }

    /// <summary>Inputs: all. Outputs: all. Changes: all.</summary>
    public virtual (uint result, uint result2, uint result3, uint result4, uint result5, uint result6, uint result7, ushort result8, ushort result9, ushort result10, ushort result11, bool result12, bool result13, bool result14, bool result15, bool result16, bool result17, bool result18) unknown_F000_00EC_F00EC() {
        CheckExternalEvents(biosSegment, 0x00EC);
        VerifySpeculativeEntryOrFail(biosSegment, 0x00EC, Signature_00EC_ret);
        FarReturn();
        return (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag);
    }

    public virtual Action unknown_F000_00EC_F00EC_Asm() {
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = unknown_F000_00EC_F00EC();
        return Returned;
    }

    /// <summary>Inputs: all. Outputs: all. Changes: all.</summary>
    public virtual Action provided_mouse_driver_F000_00ED_F00ED() {
        CheckExternalEvents(biosSegment, 0x00ED);
        VerifySpeculativeEntryOrFail(biosSegment, 0x00ED, Signature_00ED_callback);
        // Spice86 callback: MouseDriver.BeforeUserHandlerExecution
        Callback(biosSegment, 0x00ED, 0x010C);
        VerifySpeculativeEntryOrFail(biosSegment, 0x00F1, Signature_00F1_call);
        ushort targetSegment_00F1 = CsGlobals.Word00FD;
        ushort targetOffset_00F1 = CsGlobals.Word00FB;
        if (targetSegment_00F1 != biosSegment || targetOffset_00F1 != 0x00EC) {
            throw FailAsUntested($"Untested far call target {targetSegment_00F1:X4}:{targetOffset_00F1:X4} at F000:00F1");
        }
        (EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, CarryFlag, ParityFlag, AuxiliaryFlag, ZeroFlag, SignFlag, OverflowFlag, DirectionFlag) = FarCall(biosSegment, 0x00F6, biosSegment, () => unknown_F000_00EC_F00EC());
        VerifySpeculativeEntryOrFail(biosSegment, 0x00F6, Signature_00F6_callback);
        // Spice86 callback: MouseDriver.AfterUserHandlerExecution
        Callback(biosSegment, 0x00F6, 0x010D);
        VerifySpeculativeEntryOrFail(biosSegment, 0x00FA, Signature_00FA_ret);
        return FarRet();
    }

    /// <summary>Inputs: all. Outputs: EAX, ECX, EDX, EBX, EBP, ESI, EDI, ES, DS, FS, GS, DF. Changes: all.</summary>
    public virtual Action provided_interrupt_handler_67_F100_0000_F1000() {
        CheckExternalEvents(cs4, 0x0000);
        // INT 67h: Ems services selected by AH
        Callback(cs4, 0x0000, 0x0067);
        return InterruptRet();
    }

}
