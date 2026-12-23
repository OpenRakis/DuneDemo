// Native model of the demo's INT 09 keyboard service: the handler at
// 017E:B959 and its keyboard-state clear routine at 017E:BA03.
//
// What the handler is, from the cfg graph (the only source of truth):
//   * The demo hooks INT 09 (live IVT[9] = 017E:B959) with the same
//     self-patching slot trick as INT 8; the displaced original handler
//     lives in the slot that is the operand of the `jmp far` at 017E:B9D5
//     (EXE image pre-fills it with the handler's own address 0000:B959).
//     Every chain to the original handler collapses in the port — there is
//     no IVT and no displaced handler to chain to.
//   * Per scancode read from port 60h:
//       - 0xFF ("no data"): the handler calls 017E:BA03, which clears the
//         whole 0x67-byte scancode-state table (DS:0x54C4) and the
//         last-key slot (DS:0x552B), then falls through to the handler
//         entry and re-reads port 60h. The port has no port to re-read,
//         so the clear is the only observable effect.
//       - masked scancode (raw & 0x7F) >= 0x5A (017E:B96F): skipped
//         entirely — no table write, no dispatch. The tail at 017E:B9B9
//         (port-61 gate toggle, EOI, IRET — or, for raw >= 0x70, the
//         chain to the displaced original INT 9) collapses in the port.
//       - table store (017E:B973): the cbw / not AH / xchg AL,AH
//         sequence stores 0xFF for make codes (raw < 0x80) and 0x00 for
//         break codes (raw >= 0x80) into DS:0x54C4+masked. The following
//         `or AL,AL; je 017E:B9B9` sends break codes straight to the
//         collapsing tail — dispatch below runs for make codes only.
//       - dispatch (017E:B982 onward), make codes only:
//           - DS:0x552B (last-key slot) <- raw scancode.
//           - scancode 0x53 while Left Ctrl AND Left Alt are both held
//             (017E:B98B: DS:0x54FC + DS:0x54E1 == 0xFE) chains to
//             F000:FFF0 — the machine's reset vector, a warm boot on real
//             hardware. Collapses in the port.
//           - scancode 0x1F ('S') while Left Ctrl is held (017E:B99C:
//             DS:0x54E1 == 0xFF) xors the NOS option bit (0x1000 of the
//             options word at DS:0x3EBF — the target xors the high byte
//             DS:0x3EC0 with 0x10) and makes `call far DS:[44B4]`, a
//             far pointer into the music player segment (209E:0103 stub
//             -> 209E:02BA). Modelled as SoundEffectsToggleHook.
//           - scancode 0x2E ('C') while Left Ctrl is held (017E:B9B2)
//             increments the pause gate (017E:B9E6) — but only while the
//             gate is still zero (017E:B9DF: `cmp byte [54BA],0; jne`),
//             so the first Ctrl+C pins it at 1 forever and the engine
//             clock freezes (see PitTimerChain.IncrementPauseGate). The
//             port-61 gate manipulation (note the 0x7C mask here versus
//             0x7F in the B9BD tail), the EOI, and the
//             `jmp 017E:004D` / `xor AX,AX` / `int 0x33` trampoline all
//             collapse in the port.
//   * The DS:0x54E1 ("Ctrl held") and DS:0x54FC ("Alt held") slots are
//     not separate variables: they are scancode-table entries 0x1D and
//     0x38 of the same table at DS:0x54C4, written by the table store
//     itself. LeftCtrlHeld / LeftAltHeld expose them.
//   * Esc (017E:01 in the table) gets no special treatment here — the
//     event loop head (017E:0749) polls the table; that is a separate
//     tranche.
using System;

namespace DuneRepro.Engine.Core;

/// <summary>
/// The demo's INT 09 keyboard service (017E:B959): maintains the
/// scancode-state table the event loop polls, the last-key slot, and the
/// two secret Ctrl combinations (Ctrl+S toggles the NOS option, Ctrl+C
/// pauses the engine clock).
/// </summary>
public sealed class KeyboardHandler
{
    private readonly PitTimerChain _chain;

    // DS:0x54C4 — scancode-state table: 0xFF while a make code is held,
    // 0x00 once the break code arrives. The target's table is exactly
    // 0x67 bytes (017E:BA03 clears that many); the port allocates 0x80
    // so any masked index (0x00..0x7F) is in range without exceptions.
    // Indices 0x5A..0x7F are never written — the 017E:B96F gate skips
    // them, exactly as in the target.
    private readonly byte[] _keyState = new byte[0x80];

    // DS:0x552B — last-key slot: the raw scancode of the most recent
    // make code with masked index < 0x5A. Break codes and masked >= 0x5A
    // never update it.
    private byte _lastKeyScancode;

    public KeyboardHandler(PitTimerChain chain)
    {
        _chain = chain;
    }

    /// <summary>
    /// Replaces `call far DS:[0x44B4]` (017E:B9A9) — a far pointer into
    /// the music player segment (209E:0103 stub -> 209E:02BA) made when
    /// Ctrl+S toggles the NOS option. Null performs no call, exactly as a
    /// null far pointer would fault... the music tranche defines what
    /// 209E:02BA does and may rename or re-shape this hook.
    /// </summary>
    public Action? SoundEffectsToggleHook { get; set; }

    /// <summary>Last-key slot (DS:0x552B): raw scancode of the most
    /// recent make code with masked index &lt; 0x5A.</summary>
    public byte LastKeyScancode => _lastKeyScancode;

    /// <summary>Left Ctrl held (DS:0x54E1 — scancode-table entry 0x1D).
    /// Gates both secret combinations.</summary>
    public bool LeftCtrlHeld => _keyState[0x1D] != 0;

    /// <summary>Left Alt held (DS:0x54FC — scancode-table entry 0x38).
    /// Half of the 0x53-key combination.</summary>
    public bool LeftAltHeld => _keyState[0x38] != 0;

    /// <summary>
    /// Scancode-state table lookup (DS:0x54C4 + (scancode &amp; 0x7F)):
    /// true while the key's make code is held and its break code has not
    /// arrived. The target's table is indexed the same way; reads of
    /// entries the handler never writes return 0, as in the target.
    /// </summary>
    public bool IsKeyDown(byte scancode) => _keyState[scancode & 0x7F] != 0;

    /// <summary>
    /// One scancode from port 60h — the whole of 017E:B959.
    /// </summary>
    public void HandleScancode(byte raw)
    {
        // 017E:B965: cmp AL,0xFF; je 017E:B953 — controller reports "no
        // data": the target clears the whole keyboard state (017E:BA03)
        // and falls through to the handler entry, re-reading port 60h.
        // The port has no port to re-read; the clear is the whole effect.
        if (raw == 0xFF)
        {
            ClearKeyboardState();
            return;
        }

        int masked = raw & 0x7F;

        // 017E:B96F: cmp DI,0x5A; jae 017E:B9B9 — masked scancode >=
        // 0x5A skips the state table and dispatch entirely; the tail
        // collapses in the port (see file header).
        if (masked >= 0x5A)
        {
            return;
        }

        bool isBreak = raw >= 0x80;

        // 017E:B973: add DI,0x54C4; cbw; not AH; xchg AL,AH; mov
        // [DI],AL — stores 0xFF for make codes, 0x00 for break codes.
        // 017E:B97D: or AL,AL; je 017E:B9B9 — break codes (stored 0x00)
        // skip dispatch.
        _keyState[masked] = isBreak ? (byte)0x00 : (byte)0xFF;
        if (isBreak)
        {
            return;
        }

        // --- make-code dispatch, 017E:B982 onward -----------------------

        // 017E:B982: mov AL,AH; mov [552B],AL — last-key slot <- raw.
        _lastKeyScancode = raw;

        // 017E:B98B: mov AL,[54FC]; add AL,[54E1]; cmp AL,0xFE; je
        // 017E:B9DA — scancode 0x53 while Left Ctrl AND Left Alt are
        // both held chains to F000:FFF0 (the reset vector — a warm boot
        // on real hardware). Collapses in the port; the fall-through
        // path (combination not held) is observably identical here, so
        // both collapse to a return.
        if (raw == 0x53)
        {
            return;
        }

        // 017E:B998: cmp AL,0x1F; jne 017E:B9AE — the 'S' key.
        // 017E:B99C: cmp byte [54E1],0xFF; jne 017E:B9AE — gated on
        // Left Ctrl held.
        if (raw == 0x1F && LeftCtrlHeld)
        {
            // 017E:B9A3: xor byte [3EC0],0x10 — toggles bit 0x1000 of
            // the options word (DS:0x3EBF; 0x3EC0 is its high byte).
            _chain.Options ^= DemoOptions.NoSoundEffects;

            // 017E:B9A9: call far DS:[44B4] — into the music player
            // segment (209E:0103 stub -> 209E:02BA). Collapses to the
            // hook.
            SoundEffectsToggleHook?.Invoke();
        }

        // 017E:B9AE: cmp AL,0x2E; jne 017E:B9B9 — the 'C' key.
        // 017E:B9B2: cmp byte [54E1],0xFF; je 017E:B9DF — gated on
        // Left Ctrl held. 017E:B9DF: cmp byte [54BA],0; jne 017E:B9B9
        // — only while the pause gate is still zero, so the first Ctrl+C
        // pins it forever.
        if (raw == 0x2E && LeftCtrlHeld && _chain.PauseGate == 0)
        {
            // 017E:B9E6: inc byte [54BA] — see
            // PitTimerChain.IncrementPauseGate. The port-61 gate
            // manipulation, EOI, and the int 0x33 trampoline collapse.
            _chain.IncrementPauseGate();
        }
    }

    /// <summary>
    /// 017E:BA03 — `xor AX,AX; mov [552B],AL; mov DI,54C4; mov CX,67h;
    /// rep stosb`: clears the 0x67-byte scancode-state table and the
    /// last-key slot. The target's only caller is the 0xFF-scancode path
    /// at 017E:B953; the port clears the full 0x80-byte array (entries
    /// 0x5A..0x7F are never written anyway, so the extra clear is
    /// unobservable).
    /// </summary>
    public void ClearKeyboardState()
    {
        Array.Clear(_keyState, 0, _keyState.Length);
        _lastKeyScancode = 0;
    }

    /// <summary>
    /// 017E:A983 — `mov byte [552B],0; ret`. Clears only the last-key
    /// slot, leaving the scancode-state table intact. The target calls it
    /// from the timing core (A977/A90D paths and ConsumeEsc's Esc branch)
    /// to forget the pending key without wiping the held-key table.
    /// </summary>
    public void ClearLastKeyScancode()
    {
        // 017E:A983: mov byte [552B],0
        _lastKeyScancode = 0;
    }
}