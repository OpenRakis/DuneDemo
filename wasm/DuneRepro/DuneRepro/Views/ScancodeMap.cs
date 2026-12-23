using System.Collections.Generic;
using Avalonia.Input;

namespace DuneRepro.Views;

/// <summary>
/// PS/2 Set-1 scancode mapping for the desktop host's key events.
///
/// The demo's INT 09 handler (017E:B959, modelled by
/// <see cref="Engine.Core.KeyboardHandler"/>) indexes a scancode-state table
/// by <c>scancode &amp; 0x7F</c> and only dispatches make codes with a masked
/// index below 0x5A. The table it maintains is the same one the target keeps at
/// DS:0x54C4, so the host must present the same Set-1 make/break codes the real
/// keyboard would: a make code is the raw Set-1 value (bit 7 clear) and a break
/// code is that value ORed with 0x80.
///
/// Only keys whose make code is below 0x5A can affect the demo's behaviour; the
/// combinations the handler recognises are Esc (0x01, resets the loop via
/// TimingCore.ConsumeEsc), Ctrl+C (0x2E with Left Ctrl, pauses the engine clock)
/// and Ctrl+S (0x1F with Left Ctrl, toggles the NOS option). The rest of the
/// table is present so the held-key state the event loop polls stays faithful for
/// the ordinary typing keys; extended keys (arrows, F-keys, numpad, which arrive
/// with an E0/E1 prefix on real hardware) are out of scope for a non-interactive
/// demo and are deliberately absent.
/// </summary>
public static class ScancodeMap
{
    private static readonly Dictionary<Key, byte> Map = new()
    {
        // Control / editing keys the demo or the state table cares about.
        [Key.Escape] = 0x01,
        [Key.Back] = 0x0E, // Avalonia names the backspace key "Back"
        [Key.Tab] = 0x0F,
        [Key.Enter] = 0x1C,
        [Key.LeftCtrl] = 0x1D,
        [Key.RightCtrl] = 0x1D,
        [Key.LeftAlt] = 0x38,
        [Key.RightAlt] = 0x38,
        [Key.LeftShift] = 0x2A,
        [Key.RightShift] = 0x36,
        [Key.Space] = 0x39,

        // Digits across the top row: 1..9 then 0.
        [Key.D1] = 0x02, [Key.D2] = 0x03, [Key.D3] = 0x04, [Key.D4] = 0x05,
        [Key.D5] = 0x06, [Key.D6] = 0x07, [Key.D7] = 0x08, [Key.D8] = 0x09,
        [Key.D9] = 0x0A, [Key.D0] = 0x0B,

        // QWERTY letter block (Set-1 make codes).
        [Key.Q] = 0x10, [Key.W] = 0x11, [Key.E] = 0x12, [Key.R] = 0x13,
        [Key.T] = 0x14, [Key.Y] = 0x15, [Key.U] = 0x16, [Key.I] = 0x17,
        [Key.O] = 0x18, [Key.P] = 0x19,
        [Key.A] = 0x1E, [Key.S] = 0x1F, [Key.D] = 0x20, [Key.F] = 0x21,
        [Key.G] = 0x22, [Key.H] = 0x23, [Key.J] = 0x24, [Key.K] = 0x25,
        [Key.L] = 0x26,
        [Key.Z] = 0x2C, [Key.X] = 0x2D, [Key.C] = 0x2E, [Key.V] = 0x2F,
        [Key.B] = 0x30, [Key.N] = 0x31, [Key.M] = 0x32,
    };

    /// <summary>
    /// Maps an Avalonia key to its PS/2 Set-1 make code. Returns false for keys
    /// with no mapping (extended keys, unmapped OEM keys) — the host simply does
    /// not present those to the INT 09 model, exactly as a keyboard that never
    /// emits them would.
    /// </summary>
    public static bool TryMakeCode(Key key, out byte scancode) => Map.TryGetValue(key, out scancode);

    /// <summary>The Set-1 break code for a make code (make | 0x80), presented
    /// on key release so the handler's held-key table clears that entry.</summary>
    public static byte BreakCode(byte makeCode) => (byte)(makeCode | 0x80);
}