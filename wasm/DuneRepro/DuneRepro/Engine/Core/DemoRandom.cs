// Native model of the demo's two random number generators. Both are the same
// 16-bit-state linear congruential generator observed in the cfg graph:
//
//   product = state * 0xCBD1          (32-bit, `mul DX`)
//   state'  = (product & 0xFFFF) + 1  (`inc AX`, stored back)
//   output  = (product >> 8) & 0xFFFF (the `mov AL,AH` / `mov AH,DL` pair
//                                       moves bits 8..23 of the product into
//                                       AX — verified at 017E:B005 and
//                                       017E:AFF2)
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
    /// One step of the shared LCG. Returns the new state word and writes the
    /// generator's output word (bits 8..23 of the 32-bit product) to
    /// <paramref name="output"/>.
    /// </summary>
    private static ushort LcgStep(ushort state, out ushort output)
    {
        // `mul DX`: AX = product bits 0..15, DX = product bits 16..31.
        uint product = (uint)state * Multiplier;
        // `inc AX` then store: the new state is the low word plus one, with
        // 16-bit wrap (the demo keeps only the word).
        ushort newState = (ushort)((product & 0xFFFF) + 1);
        // `mov AL,AH` / `mov AH,DL`: AX = DL:AH = product bits 8..23.
        output = (ushort)((product >> 8) & 0xFFFF);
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
}