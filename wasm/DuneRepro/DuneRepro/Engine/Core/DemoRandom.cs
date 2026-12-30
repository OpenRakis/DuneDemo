// Native model of the demo's two random number generators. Both are the same
// 16-bit-state linear congruential generator observed in the cfg graph:
//
//   product = state * multiplier       (32-bit, `mul DX`)
//   state'  = (product & 0xFFFF) + 1  (`inc AX`, stored back)
//   output  = ((state' >> 8) & 0xFF) | ((product >> 16) << 8)
//             (the `mov AL,AH` runs AFTER the `inc AX`, so the low output
//             byte is state'>>8, not product>>8 — verified at 017E:B005,
//             017E:AFF2 and 017E:AFDD; the two differ exactly when
//             (product & 0xFF) == 0xFF)
//
// The two generators differ only in their state slot and post-processing:
//   * 017E:B005 "ranged" generator — state DS:0x5E47, masks the output to
//     the bit-length of the requested maximum and rejection-samples until the
//     value is <= max (mask width built by the `shl CX`/`shr AX` loop at
//     017E:B00C, finalized by `not CX` at 017E:B012).
//   * 017E:AFF2 "raw" generator — state DS:0x5E45, emits the full 16-bit
//     bits-8..23 window with no mask. Call sites: 0xA8C5 (joystick path),
//     0x0D77, 0x0D88, 0x0E64 (countdown-frame region).
namespace DuneRepro.Engine.Core;

/// <summary>The demo's random number generators (DS:0x5E45 and DS:0x5E47).</summary>
public sealed class DemoRandom
{
    // LCG multiplier, immediate in both generators (`mov DX,0xCBD1`).
    private const ushort Multiplier = 0xCBD1;

    // RNG #1 state slot, DS:0x5E47 (B005). Kept as a property so the engine's
    // save/restore of the DS workspace can snapshot it exactly.
    private ushort _rangedState; // DS:0x5E47

    // RNG #2 state slot, DS:0x5E45 (AFF2). Adjacent to RNG #1's slot.
    private ushort _rawState; // DS:0x5E45

    /// <summary>Snapshot/restore of RNG #1's state word (DS:0x5E47).</summary>
    public ushort RangedState
    {
        get => _rangedState;
        set => _rangedState = value;
    }

    /// <summary>Snapshot/restore of RNG #2's state word (DS:0x5E45).</summary>
    public ushort RawState
    {
        get => _rawState;
        set => _rawState = value;
    }

    /// <summary>
    /// One step of the 0xCBD1 LCG (DS:0x5E45 / DS:0x5E47). Returns the new
    /// state word and writes the generator's output word to
    /// <paramref name="output"/>.
    /// </summary>
    private static ushort LcgStep(ushort state, out ushort output)
        => LcgStepWith(state, Multiplier, out output);

    /// <summary>
    /// One step of the shared LCG shape with an arbitrary multiplier. The
    /// target reads AH *after* the `inc AX` (017E:B005, 017E:AFF2,
    /// 017E:AFDD all run `inc AX; mov [state],AX; mov AL,AH`), so the
    /// output's low byte is state'&gt;&gt;8, not product&gt;&gt;8; the two differ
    /// exactly when (product &amp; 0xFF) == 0xFF (the inc carries into AH).
    /// </summary>
    private static ushort LcgStepWith(ushort state, ushort multiplier, out ushort output)
    {
        // `mul DX`: AX = product bits 0..15, DX = product bits 16..31.
        uint product = (uint)state * multiplier;
        // `inc AX` then store: the new state is the low word plus one, with
        // 16-bit wrap (the demo keeps only the word).
        ushort newState = (ushort)((product & 0xFFFF) + 1);
        // `mov AL,AH` / `mov AH,DL`: AX = DL:AH, with AH read post-inc.
        output = (ushort)(((newState >> 8) & 0xFF) | (((product >> 16) & 0xFF) << 8));
        return newState;
    }

    /// <summary>
    /// 017E:B005 — ranged random in [0, max]. The mask width is the bit
    /// length of <paramref name="max"/> (017E:B00C loop: shift CX left /
    /// shift AX right until AX is zero, then 017E:B012 `not CX`), and values
    /// above max are rejected and retried (017E:B0014 loop, `ja` back edge).
    /// </summary>
    public ushort NextRanged(ushort max)
    {
        // 017E:B005: push CX/DX; AX = BX (max); CX = 0xFFFF.
        // 017E:B00C: shl CX,1 / shr AX,1 / jne — k = bit length of max
        // (for max = 0 the loop still runs once, giving mask 1, matching the
        // target's behavior).
        int maskWidth = 0;
        ushort shifted = max;
        while (true)
        {
            maskWidth++;
            shifted >>= 1;
            if (shifted == 0)
            {
                break;
            }
        }

        ushort mask = (ushort)(~((0xFFFF << maskWidth) & 0xFFFF));

        // 017E:B0014: draw, mask, reject while above max.
        while (true)
        {
            _rangedState = LcgStep(_rangedState, out ushort value);
            value &= mask;
            if (value <= max)
            {
                return value;
            }
        }
    }

    /// <summary>
    /// 017E:AFF2 — raw random word (bits 8..23 of the product, no mask).
    /// The target body is `push DX; mov AX,[5E45]; mov DX,0xCBD1; mul DX;
    /// inc AX; mov [5E45],AX; mov AL,AH; mov AH,DL; pop DX; ret`.
    /// </summary>
    public ushort NextRaw()
    {
        _rawState = LcgStep(_rawState, out ushort value);
        return value;
    }

    // RNG #3 state slot, DS:0x5E43 (017E:AFDD) — adjacent to the raw slot.
    // Only AFDD steps it, and only with multiplier 0xE56D.
    private ushort _maskedState; // DS:0x5E43

    /// <summary>Snapshot/restore of RNG #3's state word (DS:0x5E43).</summary>
    public ushort MaskedState
    {
        get => _maskedState;
        set => _maskedState = value;
    }

    /// <summary>
    /// 017E:AFDD — masked random word. Steps DS:0x5E43 with multiplier
    /// 0xE56D (NOT 0xCBD1) and returns output &amp; mask: the target body is
    /// `push DX; mov AX,[5E43]; mov DX,0xE56D; mul DX; inc AX; mov [5E43],AX;
    /// mov AL,AH; mov AH,DL; and AX,BX; pop DX; ret` — the mask arrives in the
    /// caller's BX.
    /// </summary>
    public ushort NextMasked(ushort mask)
    {
        _maskedState = LcgStepWith(_maskedState, 0xE56D, out ushort value);
        return (ushort)(value & mask);
    }

    /// <summary>
    /// One step of the scene LCG — state word DS:0x1FB9, multiplier 0xE56D —
    /// as performed by 017E:48BA/48CD/48E2 (the `call near [W[202E]]`
    /// function-pointer slot family). Returns the output word;
    /// <paramref name="newState"/> receives the stepped state so callers write
    /// it back to DS:0x1FB9 themselves (the target stores it in place).
    /// </summary>
    public static ushort StepE56D(ushort state, out ushort newState)
        => LcgStepWith(state, 0xE56D, out newState);
}