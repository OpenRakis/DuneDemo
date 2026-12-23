// Boundary shims for the audio assembly.
//
// Scope rule for this project: the ONLY imported (as-is) sources are the OPL
// device code (Spice86 Emulator\Devices\Sound subset) and the Spice86.Audio
// project - see ..\tools\copy_audio_sources.py. CPU State, the I/O port
// dispatcher infrastructure, the emulated clock, the pause handler and the CLI
// runtime options are OUT of scope (this project does no CPU / PIC / PIT / VM
// emulation). The copied device code still references those types by name, so
// this file provides the minimal contract-only shims, in the same namespaces,
// that let the copied files compile UNMODIFIED. Nothing here emulates anything:
// the shims are inert signatures / inert routing.
//
// The Spice86 cfgcpu port attributes (PortWrapperAttribute and its BitWidth /
// PortDirection enums) are NOT shimmed: they exist only for the cfgcpu stack,
// which this project does not import. Their only consumer here, Opl3Ports.cs,
// is therefore excluded from the copy set as well.
//
// Each shim states which copied file(s) require it.

using Microsoft.Extensions.Logging;

namespace Spice86.Core.Emulator.CPU {
    /// <summary>
    /// Marker shim. Required by the copied Opl3Fm.cs constructor signature
    /// (<c>State state</c> parameter, forwarded to the port-handler base).
    /// The OPL device code never reads it; no CPU state exists in this project.
    /// </summary>
    public sealed class State {
    }
}

namespace Spice86.Shared.Interfaces {
    /// <summary>
    /// Namespace marker shim. The copied Opl3Fm.cs carries a
    /// <c>using Spice86.Shared.Interfaces;</c> directive but uses no type from
    /// that namespace; the directive still must resolve. The real Spice86.Shared
    /// assembly is out of scope for this project.
    /// </summary>
    public static class SharedInterfacesMarker {
    }
}

namespace Spice86.Core.Emulator.IOPorts {
    using Spice86.Core.Emulator.CPU;

    /// <summary>
    /// Shim of the port-handler contract. Required by the copied Opl3Fm.cs,
    /// which derives from DefaultIOPortHandler and is registered as an
    /// IIOPortHandler. Member shape matches the real interface; the base
    /// implementations are inert (this project throws no exceptions).
    /// </summary>
    public interface IIOPortHandler {
        byte ReadByte(ushort port);
        ushort ReadWord(ushort port);
        uint ReadDWord(ushort port);
        void WriteByte(ushort port, byte value);
        void WriteWord(ushort port, ushort value);
        void WriteDWord(ushort port, uint value);
        void UpdateLastPortRead(ushort port);
        void UpdateLastPortWrite(ushort port, uint value);
    }

    /// <summary>
    /// Shim base class for port handlers. Required by the copied Opl3Fm.cs
    /// (<c>: base(state, failOnUnhandledPort, loggerService)</c> plus the
    /// ReadByte/WriteByte/ReadWord/WriteWord overrides). The real base throws
    /// on unhandled ports when configured to; the shim stays inert so the demo
    /// never sees an exception.
    /// </summary>
    public class DefaultIOPortHandler : IIOPortHandler {
        public DefaultIOPortHandler(State? state, bool failOnUnhandledPort, ILogger? loggerService) {
            // Parameters accepted for signature fidelity only; nothing is emulated.
        }

        public virtual byte ReadByte(ushort port) => 0;
        public virtual ushort ReadWord(ushort port) => 0;
        public virtual uint ReadDWord(ushort port) => 0;
        public virtual void WriteByte(ushort port, byte value) { }
        public virtual void WriteWord(ushort port, ushort value) { }
        public virtual void WriteDWord(ushort port, uint value) { }
        public virtual void UpdateLastPortRead(ushort port) { }
        public virtual void UpdateLastPortWrite(ushort port, uint value) { }
    }

    /// <summary>
    /// Shim port router. Required by the copied Opl3Fm.cs
    /// (AddIOPortHandler registrations). Routes to the handler registered for
    /// a port; unregistered ports fall through to the inert base. The real
    /// dispatcher also monitors breakpoints - out of scope here.
    /// </summary>
    public class IOPortDispatcher : DefaultIOPortHandler {
        private readonly Dictionary<int, IIOPortHandler> _ioPortHandlers = new();

        public IOPortDispatcher(State? state = null, ILogger? loggerService = null, bool failOnUnhandledPort = false)
            : base(state, failOnUnhandledPort, loggerService) {
        }

        public void AddIOPortHandler(int port, IIOPortHandler ioPortHandler) =>
            _ioPortHandlers[port] = ioPortHandler;

        public void ReplaceIOPortHandler(int port, IIOPortHandler ioPortHandler) =>
            _ioPortHandlers[port] = ioPortHandler;

        public override byte ReadByte(ushort port) =>
            _ioPortHandlers.TryGetValue(port, out var handler) ? handler.ReadByte(port) : base.ReadByte(port);

        public override ushort ReadWord(ushort port) =>
            _ioPortHandlers.TryGetValue(port, out var handler) ? handler.ReadWord(port) : base.ReadWord(port);

        public override uint ReadDWord(ushort port) =>
            _ioPortHandlers.TryGetValue(port, out var handler) ? handler.ReadDWord(port) : base.ReadDWord(port);

        public override void WriteByte(ushort port, byte value) {
            if (_ioPortHandlers.TryGetValue(port, out var handler)) {
                handler.UpdateLastPortWrite(port, value);
                handler.WriteByte(port, value);
            } else {
                base.WriteByte(port, value);
            }
        }

        public override void WriteWord(ushort port, ushort value) {
            if (_ioPortHandlers.TryGetValue(port, out var handler)) {
                handler.UpdateLastPortWrite(port, value);
                handler.WriteWord(port, value);
            } else {
                base.WriteWord(port, value);
            }
        }

        public override void WriteDWord(ushort port, uint value) {
            if (_ioPortHandlers.TryGetValue(port, out var handler)) {
                handler.UpdateLastPortWrite(port, value);
                handler.WriteDWord(port, value);
            } else {
                base.WriteDWord(port, value);
            }
        }
    }
}

namespace Spice86.Core.Emulator.VM {
    /// <summary>
    /// Shim pause-handler contract. Required by the copied SoftwareMixer.cs,
    /// which subscribes to the Pausing/Resumed events only. The real interface
    /// has more members; the demo never pauses, so the wiring supplies a no-op.
    /// </summary>
    public interface IPauseHandler {
        event Action? Pausing;
        event Action? Resumed;
    }
}

namespace Spice86.Core.Emulator.VM.Clock {
    /// <summary>
    /// Shim emulated-clock contract. Required by the copied Opl3Fm.cs, which
    /// reads ElapsedTimeMs / ElapsedTimeMsWithoutJitter to pace OPL rendering.
    /// The demo wiring implements this over the real clock source.
    /// </summary>
    public interface IEmulatedClock {
        double ElapsedTimeMs { get; }
        double ElapsedTimeMsWithoutJitter { get; }
    }
}

namespace Spice86.Core.CLI.RuntimeOptions {
    using Spice86.Core.Emulator.Devices.Sound;

    /// <summary>
    /// Shim runtime-options record. Required by the copied Opl3Fm.cs, which
    /// reads OplMode, SbBase and SbMixer. The demo wiring constructs it.
    /// </summary>
    public sealed class AudioRuntimeOptions {
        public OplMode OplMode { get; init; }
        public ushort SbBase { get; init; }
        public bool SbMixer { get; init; }
    }
}