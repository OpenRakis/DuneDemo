using System;
using System.Collections.Generic;

namespace DuneRepro.Engine.Core;

/// <summary>
/// One record of the demo's periodic-callback wheel — the target keeps these
/// as a stride-6 array at DS:0x6035 (count word at DS:0x6033, max 20):
///   w0 @ +0  period          (fire period, in engine-clock ticks)
///   w1 @ +2  accumulator     (elapsed-time accumulator)
///   w2 @ +4  callback routine offset (a near code address in CS=0x0D48:
///             0x9418 scene/blitter pump, 0x0896, 0x09F1, 0x7D37 …).
/// The managed port stores the invoked delegate alongside the identity word.
/// </summary>
public sealed class ScheduledCallbackRecord
{
    /// <summary>w2 @ +4 — identity of the callback: its near code offset in the target (0x9418 etc.).</summary>
    public ushort CallbackId { get; set; }

    /// <summary>w0 @ +0 — fire period in engine-clock ticks (the `div BP` divisor at 017E:A576).</summary>
    public ushort PeriodTicks { get; set; }

    /// <summary>w1 @ +2 — elapsed-time accumulator; updated every pump pass.</summary>
    public ushort Accumulator { get; set; }

    /// <summary>Managed stand-in for `call near word ptr DS:[SI+4]` (017E:A583).</summary>
    public Action<SchedulerFireContext>? Handler { get; set; }
}

/// <summary>
/// The register state a wheel callback observes in the target when the pump
/// fires it (017E:A573-A583): AX = sum/period quotient, BX = elapsed ticks
/// since the last pump, CX = the pump's loop counter at fire time, SI =
/// &record. The port passes the same four values.
/// </summary>
public readonly record struct SchedulerFireContext(
    ushort PeriodQuotient,
    ushort ElapsedTicks,
    ushort LoopCounter,
    ScheduledCallbackRecord Record);

/// <summary>
/// The demo's periodic-callback scheduler: 017E:A53F (pump), 017E:A590
/// (add), 017E:A5CA (remove-by-key), 017E:A5BE (clear), plus the scene
/// wrappers 017E:2BEB (remove 0x9418) and 017E:2C7E/2C81 (remove, then
/// conditionally re-add {period 12, routine 0x9418}).
///
/// Faithfulness notes (all byte-verified against the cfg graph):
///  * The pump walks the wheel exactly `count` times per pass (the x86
///    `loop` instruction's CX), firing record k when elapsed+accumulator
///    >= period, and storing the 16-bit remainder back as the new
///    accumulator.
///  * While a fire callback runs, the target saves the loop state on the
///    stack (push BX/CX/SI + DS:0x602F = SP) and lets the callback mutate
///    it: A590 patches `inc word SS:[BP+2]` (one extra loop iteration, so
///    a record added from a callback is visited by the same pump pass) and
///    A5CA patches `dec word SS:[BP+2]` or `sub word SS:[BP],6` depending
///    on whether the removed record sits after or at/below the pump's
///    current position. The port models the saved registers as
///    <see cref="_patchedLoopCount"/> / <see cref="_patchedRecordIndex"/>
///    and <see cref="_pumping"/> models DS:0x602F != 0.
///  * The target's stack patches can, on paper, drive the loop counter or
///    record pointer out of range; no reachable call site does (the patch
///    invariant "total visits == record count" is preserved by every patch).
///    The port clamps instead of trapping — a documented deviation for
///    edges the target would fault on.
/// </summary>
public sealed class Scheduler
{
    /// <summary>Wheel capacity: A590 refuses when count+1 > 0x14.</summary>
    public const int MaxRecords = 20;

    /// <summary>Callback routine 0x9418 — the scene/blitter pump veneer (mov AL,0x0C; … call far SS:[447C]).</summary>
    public const ushort ScenePumpRoutine = 0x9418;

    /// <summary>Callback routine 0x0896 — removed by the 017E:07E7 main-loop teardown; purpose unproven.</summary>
    public const ushort TeardownRoutine = 0x0896;

    /// <summary>Callback routine 0x09F1 — added by the 017E:0A22 scene handler; purpose unproven.</summary>
    public const ushort ScriptRoutine = 0x09F1;

    /// <summary>Callback routine 0x7D37 — the 0x76F8 handler's wheel entry; purpose unproven.</summary>
    public const ushort CountdownRoutine = 0x7D37;

    private readonly List<ScheduledCallbackRecord> _records = new(MaxRecords);

    // DS:0x6031 — timestamp of the last pump pass (the `xchg CX,[SI]` slot).
    private ushort _pumpTimestamp;

    // Models DS:0x602F != 0 ("a fire callback is running"). The target
    // stores the saved SP here during the fire path and zeroes it at A56C
    // (normal pump end); Add/RemoveById test it to decide whether to patch
    // the in-flight loop state.
    private bool _pumping;

    // Models the pushed CX (SS:[BP+2]) — the pump loop counter a callback
    // may patch. Only meaningful while _pumping.
    private int _patchedLoopCount;

    // Models the pushed SI (SS:[BP]) — the pump's record pointer, in
    // record units, a callback may patch. Only meaningful while _pumping.
    private int _patchedRecordIndex;

    /// <summary>017E:8382 — the music watchdog hook; A53F calls it first, every pump.</summary>
    public Action? WatchdogHook { get; set; }

    /// <summary>DS:0x51E1 — byte cleared by A5BE alongside the wheel count; purpose unproven (address-named).</summary>
    public byte Byte51E1 { get; set; }

    /// <summary>DS:0x6033 — number of live wheel records.</summary>
    public int CallbackCount => _records.Count;

    /// <summary>DS:0x6031 — timestamp of the last pump pass.</summary>
    public ushort PumpTimestamp => _pumpTimestamp;

    /// <summary>DS:0x0002 — the scene gate word read by 2C81 (re-add gate) and 2BF4 (== 0x2005 test); live value 0x222B.</summary>
    public ushort SceneGateWord { get; set; }

    /// <summary>
    /// 017E:A53F — one pump pass. `engineClock` is the demo's engine clock
    /// (DS:0x54BF), the value the target loads into AX at A542.
    /// </summary>
    public void Pump(ushort engineClock)
    {
        // A53F: call 8382 — the music watchdog runs before anything else.
        WatchdogHook?.Invoke();

        // A542-A54C: AX/BX = engine clock; xchg CX,[6031]; BX -= CX.
        ushort previous = _pumpTimestamp;
        _pumpTimestamp = engineClock;
        ushort elapsed = (ushort)(engineClock - previous);
        if (elapsed == 0)
        {
            return; // A54E: je A572 — no time passed, nothing to do.
        }

        int loopCount = _records.Count; // A552: mov CX,[SI+2] (count @ 0x6033)
        if (loopCount == 0)
        {
            return; // A555: jcxz — empty wheel.
        }

        int recordIndex = 0; // SI walks the wheel from DS:0x6035.
        while (true)
        {
            // A55A-A563: BP = period; AX = elapsed + accumulator; fire when AX >= period.
            ScheduledCallbackRecord record = _records[recordIndex];
            ushort period = record.PeriodTicks;
            ushort sum = (ushort)(elapsed + record.Accumulator);

            if (period != 0 && sum >= period)
            {
                // --- fire path, A573 -----------------------------------
                // xor DX,DX; div BP -> AX = sum/period, DX = sum%period.
                ushort quotient = (ushort)(sum / period);
                record.Accumulator = (ushort)(sum % period);

                // A57E-A583: push BX,CX,SI; DS:0x602F = SP; call [SI+4].
                _patchedLoopCount = loopCount;
                _patchedRecordIndex = recordIndex;
                _pumping = true;
                record.Handler?.Invoke(new SchedulerFireContext(quotient, elapsed, (ushort)loopCount, record));
                _pumping = false;

                // A586-A58C: pop SI; pop CX; pop BX; add SI,6; loop A55A.
                // The +6 advance folds into the record index; a callback that
                // removed a record at/below the current position patched the
                // saved SI down by one record, so the loop revisits it.
                loopCount = _patchedLoopCount;
                recordIndex = _patchedRecordIndex + 1;
            }
            else
            {
                // A565-A56A: accumulator = sum; advance; loop.
                record.Accumulator = sum;
                recordIndex++;
            }

            // `loop A55A`: dec CX; jnz.
            loopCount--;
            if (loopCount <= 0)
            {
                break;
            }

            // Clamp guards for the documented unreachable patch edges: the
            // target would read adjacent DS memory here instead of trapping.
            if (recordIndex < 0)
            {
                recordIndex = 0;
            }
            if (recordIndex >= _records.Count)
            {
                break;
            }
        }

        // A56C: mov word [602F],0 — the pump-end clear of the saved-SP slot.
        _pumping = false;
    }

    /// <summary>
    /// 017E:A590 — append a wheel record {period, accumulator 0, callbackId}.
    /// Refuses when the wheel is full (count+1 > 20). While a fire callback
    /// is running, patches the in-flight loop counter up by one so the newly
    /// appended record is visited by the same pump pass (`inc word SS:[BP+2]`).
    /// </summary>
    public void Add(ushort periodTicks, ushort callbackId, Action<SchedulerFireContext>? handler)
    {
        // A590: AX = count+1; cmp AX,0x14; ja refuse.
        if (_records.Count + 1 > MaxRecords)
        {
            return;
        }

        _records.Add(new ScheduledCallbackRecord
        {
            PeriodTicks = periodTicks,
            Accumulator = 0,
            CallbackId = callbackId,
            Handler = handler,
        });

        // A5BA: inc word SS:[BP+2] — only when DS:0x602F != 0 (pumping).
        if (_pumping)
        {
            _patchedLoopCount++;
        }
    }

    /// <summary>
    /// 017E:A5CA — remove the FIRST record whose callback routine offset is
    /// `callbackId`; nothing happens when no record matches. While a fire
    /// callback is running, patches the in-flight loop state: a record removed
    /// after the pump's current position decrements the saved loop counter
    /// (`dec word SS:[BP+2]`); one removed at or below it decrements the
    /// saved record pointer (`sub word SS:[BP],6`), making the pump revisit
    /// the shifted slot. The rep-movs compaction that follows maps 1:1 onto
    /// <see cref="List{T}.RemoveAt"/>.
    /// </summary>
    public void RemoveById(ushort callbackId)
    {
        int index = -1;
        for (int i = 0; i < _records.Count; i++)
        {
            if (_records[i].CallbackId == callbackId)
            {
                index = i;
                break; // first match only — A5D4/A5DE.
            }
        }

        if (index < 0)
        {
            return; // A5DD: ret — not found.
        }

        _records.RemoveAt(index); // dec [6033] + rep movs compaction.

        // A5ED-A5F8: cmp DI,&removed; ja decCX else decSI — only while pumping.
        if (_pumping)
        {
            if (index > _patchedRecordIndex)
            {
                _patchedLoopCount--;
            }
            else
            {
                _patchedRecordIndex--;
            }
        }
    }

    /// <summary>017E:A5BE — empty the wheel and clear DS:0x51E1.</summary>
    public void Clear()
    {
        _records.Clear();
        Byte51E1 = 0;
    }

    /// <summary>017E:2BEB — `mov SI,0x9418; jmp A5CA`: remove the scene pump callback.</summary>
    public void RemoveScenePumpCallback()
    {
        RemoveById(ScenePumpRoutine);
    }

    /// <summary>
    /// 017E:2C7E + 2C81 — remove the scene pump callback, then re-add it as
    /// {period 12, routine 0x9418} only when the scene gate word's low byte
    /// == 4 and its high byte < 0x20 (live gate 0x222B fails both tests, so
    /// the re-add is skipped in the default demo).
    /// </summary>
    public void RescheduleScenePumpCallback(Action<SchedulerFireContext>? scenePumpHandler)
    {
        RemoveScenePumpCallback(); // 2C7E: call 2BEB.

        // 2C81: mov AX,[DS:2]; cmp AL,4; jne ret; cmp AH,0x20; jae ret.
        byte low = (byte)(SceneGateWord & 0xFF);
        byte high = (byte)((SceneGateWord >> 8) & 0xFF);
        if (low != 4 || high >= 0x20)
        {
            return;
        }

        // 2C8D: mov SI,0x9418; mov BP,0x000C; call A590.
        Add(12, ScenePumpRoutine, scenePumpHandler);
    }
}