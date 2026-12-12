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
    /// <summary>Inputs: ECX, ES, FS, GS. Outputs: none. Changes: all.</summary>
    public virtual Action entry_0D50_000E_0D50E() {
        ushort count = 0;
        ushort index = 0;
        ushort index2 = 0;
        CheckExternalEvents(cs3, 0x000E);
        Stack.Push16(ES);
        Stack.Push16(CS);
        DS = Stack.Pop16();
        count = DsGlobals.Word000C;
        index = (ushort)(count - 1);
        index2 = index;
        BX = DS;
        BX = Alu16.Add(BX, DsGlobals.Word000A);
        ES = BX;
        DirectionFlag = true;
        while (count != 0) {
            UInt8[ES, index2] = UInt8[DS, index];
            index--;
            index2--;
            count--;
        }
        Stack.Push16(BX);
        AX = 0x002B;
        Stack.Push16(0x002B);
        CX = count;
        SI = index;
        DI = index2;
        return FarRet();
    }

}
