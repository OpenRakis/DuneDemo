// Native model of the demo's periodic timer wheel (017E:A542 dispatcher plus
// the 017E:A590 add / 017E:A5CA remove / 017E:A5BE reset managers).
//
// The target keeps its wheel in the DS workspace:
//   DS:0x6031 — last accumulator clock word seen by the dispatcher
//   DS:0x6033 — entry count (capped at 20 by 017E:A590)
//   DS:0x6035+6k — entry k: { period word, carry word, handler word }
//   DS:0x602F — dispatch-frame descriptor: while the dispatcher runs it
//                stores its own SP there, so handlers that add/remove timers
//                mid-dispatch can patch the in-progress loop (017E:A590 does
//                `inc word [BP+2]`, 017E:A5CA does `dec word [BP+2]` or
//                `sub word [BP],6`).
//
// The dispatcher (017E:A542) computes delta = now - last (16-bit wrap), then
// for each entry: sum = delta + carry; if sum >= period the entry fires
// (carry becomes sum mod period, handler is called), otherwise the entry just
// stores sum back as its new carry. The handler call happens with the frame
// descriptor exposed at DS:0x602F — the native model reproduces that with an
// explicit <see cref="DispatchFrame"/> object instead of stack surgery; every
// patch rule from the graph is applied identically.
using System;

namespace DuneRepro.Engine.Core;

/// <summary>
/// The demo's periodic timer wheel: DS:0x6031 last-clock word, DS:0x6033
/// count, DS:0x6035+6k entries {period, carry, handler}.
/// </summary>
public sealed class TimerWheel
{
    // Maximum entry count enforced by 017E:A590 (`cmp AX,0x14; ja reject`):
    // the wheel holds at most 20 timers. Storage is sized with slack so the
    // dispatcher's loop can never throw even if an untraced removal path
    // shrank the wheel mid-loop (the target would read adjacent DS memory;
    // the demo never exercises that, and the port must not throw).
    private const int MaxEntries = 20;
    private readonly ushort[] _entries = new ushort[(MaxEntries + 1) * 3];

    private ushort _count;          // DS:0x6033
    private ushort _lastClockWord;  // DS:0x6031
    private DispatchFrame? _activeFrame; // DS:0x602F (null outside dispatch)

    /// <summary>Current entry count (DS:0x6033).</summary>
    public ushort Count => _count;

    /// <summary>
    /// The dispatch-frame descriptor exposed at DS:0x602F during a dispatch
    /// pass. Handlers that call Add/Remove mid-dispatch see this object and
    /// patch it exactly as the target patches its stack frame.
    /// </summary>
    private sealed class DispatchFrame
    {
        public int CursorEntry;    // the frame's SI: index of the entry being examined
        public int EntriesRemaining; // the frame's CX: loop iterations left
    }

    /// <summary>
    /// 017E:A542 — advance the wheel to <paramref name="nowClock"/> (the
    /// demo's accumulator clock, DS:0x54BF) and fire every due entry.
    /// </summary>
    public void Dispatch(ushort nowClock)
    {
        // 017E:A542: AX = Word[54BF]; CX = AX; BX = AX; SI = 0x6031.
        // 017E:A54A: xchg CX,[SI] — CX = old last-clock word, DS:0x6031 = now.
        ushort oldLast = _lastClockWord;
        _lastClockWord = nowClock;
        // 017E:A54C: sub BX,CX — delta = now - old (16-bit wrap).
        ushort delta = (ushort)(nowClock - oldLast);
        // 017E:A54E: je 017E:A572 — no time passed, nothing to do.
        if (delta == 0)
        {
            return;
        }

        // 017E:A552: CX = Word[SI+2] (DS:0x6033 count); jcxz 017E:A572.
        int remaining = _count;
        if (remaining == 0)
        {
            return;
        }

        // 017E:A573 region: the dispatcher exposes its own loop state at
        // DS:0x602F for the whole pass (`mov word [602F],SP` inside the fire
        // path; cleared at 017E:A56C when the loop ends).
        var frame = new DispatchFrame { CursorEntry = 0, EntriesRemaining = remaining };
        _activeFrame = frame;

        // The target loop: `loop 017E:A55A` decrements CX and repeats while
        // CX != 0. Handlers run inside the loop and may patch frameCX /
        // frameSI through DS:0x602F (see Add/Remove); the rules below mirror
        // 017E:A590's `inc word [BP+2]` and 017E:A5CA's patch exactly.
        while (frame.EntriesRemaining > 0)
        {
            frame.EntriesRemaining--; // the `loop` decrement happens per entry

            int index = frame.CursorEntry;
            // Entry k words: _entries[3k] = period, [3k+1] = carry, [3k+2] = handler.
            // (017E:A55A `lods AX` reads the period, `add AX,[SI]` the carry.)
            int periodSlot = index * 3;
            ushort period = _entries[periodSlot];
            // 017E:A55E: AX = BX (delta); add AX,[SI] — sum, 16-bit wrap.
            ushort sum = (ushort)(delta + _entries[periodSlot + 1]);
            // 017E:A560: cmp AX,BP; jae 017E:A573 — fires when sum >= period.
            if (sum >= period)
            {
                // 017E:A573: xor DX,DX; div BP — carry = sum mod period.
                _entries[periodSlot + 1] = period == 0 ? (ushort)0 : (ushort)(sum % period);

                // 017E:A573: sub SI,2; push BX/CX/SI; mov [602F],SP — the
                // frame descriptor is live for the handler call. _activeFrame
                // already holds it; the handler sees the same object.
                Action? handler = GetHandler(index);
                handler?.Invoke();

                // 017E:A586: pop SI/CX/BX; add SI,6 — advance to the next
                // entry. If the handler removed an entry at or before the
                // cursor, 017E:A5CA already moved frameSI back one slot; the
                // +6 here lands on the entry that shifted into the cursor's
                // place — identical to the target.
                frame.CursorEntry++;
            }
            else
            {
                // 017E:A565: mov [SI],AX — non-firing entry stores the sum
                // back as its carry; add SI,4; loop.
                _entries[periodSlot + 1] = sum;
                frame.CursorEntry++;
            }
        }

        // 017E:A56C: mov word [602F],0 — dispatch over.
        _activeFrame = null;
    }

    private Action? GetHandler(int index)
    {
        // Handler words are registered by Add; the flat word array keeps the
        // target's 6-byte entry layout {period, carry, handler} so the
        // dispatch arithmetic matches instruction-for-instruction.
        return _handlers[index];
    }

    private readonly Action?[] _handlers = new Action?[MaxEntries + 1];

    /// <summary>
    /// 017E:A590 — add a timer entry {period, carry=0, handler}. Rejects
    /// when the wheel is already full (count+1 > 20). If a dispatch pass is
    /// in progress, patches the live frame's remaining count up by one so the
    /// new entry is processed in the current pass (`inc word [BP+2]`).
    /// </summary>
    public void Add(ushort period, Action handler)
    {
        // 017E:A590: AX = Word[6033]; inc AX; cmp AX,0x14; ja reject.
        if (_count + 1 > MaxEntries)
        {
            return;
        }

        int index = _count;
        _count++;
        // 017E:A59D: stos stores {period, 0, handler} at 0x6035+6*index.
        _entries[index * 3] = period;
        _entries[index * 3 + 1] = 0;
        _entries[index * 3 + 2] = 0; // handler word slot (address in target)
        _handlers[index] = handler;

        // 017E:A5BA: inc word [BP+2] when the dispatch frame is live.
        if (_activeFrame is { } frame)
        {
            frame.EntriesRemaining++;
        }
    }

    /// <summary>
    /// 017E:A5CA — remove the first entry whose handler matches
    /// <paramref name="handler"/>. Decrements the count, shifts later entries
    /// down one slot (`rep movs` at 017E:A5FE moves 3 words per entry), and
    /// patches a live dispatch frame: removed-after-cursor decrements its
    /// remaining count; removed-at-or-before-cursor moves its SI back one
    /// slot (017E:A5ED/017E:A5F2).
    /// </summary>
    public void Remove(Action handler)
    {
        // 017E:A5CA: CX = Word[6033]; jcxz ret — nothing to scan when empty.
        if (_count == 0)
        {
            return;
        }

        // 017E:A5D4: cmp word [DI],SI — scan the handler words
        // (0x6039+6k = entry k's handler field) for the first match.
        int match = -1;
        for (int i = 0; i < _count; i++)
        {
            if (_handlers[i] == handler)
            {
                match = i;
                break;
            }
        }

        if (match < 0)
        {
            return; // 017E:A5DD: ret — no entry matched.
        }

        // 017E:A5DE: sub DI,4 — the removed entry's base; dec Word[6033].
        _count--;

        // 017E:A5ED/017E:A5F2/017E:A5F8: patch a live dispatch frame.
        if (_activeFrame is { } frame)
        {
            if (match > frame.CursorEntry)
            {
                // 017E:A5F8: dec word [BP+2] — one fewer entry remains.
                frame.EntriesRemaining--;
            }
            else
            {
                // 017E:A5F2: sub word [BP],6 — the shift-down moves the
                // cursor's entry one slot earlier; step SI back to stay aligned.
                frame.CursorEntry--;
            }
        }

        // 017E:A5FE: rep movs — shift entries after the removed one down a
        // slot (3 words each).
        for (int i = match; i < _count; i++)
        {
            _entries[i * 3] = _entries[(i + 1) * 3];
            _entries[i * 3 + 1] = _entries[(i + 1) * 3 + 1];
            _entries[i * 3 + 2] = _entries[(i + 1) * 3 + 2];
            _handlers[i] = _handlers[i + 1];
        }
        _handlers[_count] = null;
    }

    /// <summary>
    /// 017E:A5BE — reset: clear the entry count and DS:0x51E1.
    /// </summary>
    public void Reset()
    {
        // 017E:A5BE: mov word [6033],0; mov byte [51E1],0.
        _count = 0;
        // DS:0x51E1 lives in the engine's runtime state; the caller clears it
        // alongside (see DemoRuntimeState.TickerResetFlag).
    }
}