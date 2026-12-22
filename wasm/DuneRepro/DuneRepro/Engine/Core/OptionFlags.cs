// Native model of the demo's command-line option parser: 017E:B0A5 (token
// scanner + keyword table search), 017E:B136 (GetUpperChar), and the
// 15-entry keyword table at CS:0xB02D.
//
// Target behaviour (verified against the live cfg graph):
//   * The PSP command line is read as: length byte at PSP:0x80, text at
//     0x81..0x80+len. The parser walks it with SI; BP marks the end
//     (len + 0x81) and GetUpperChar synthesises a 0x0D terminator once
//     SI reaches BP — the parser never reads the PSP's own CR.
//   * GetUpperChar (017E:B136): returns 0x0D when SI >= BP; otherwise the
//     next byte, upper-cased via `and AL,0xDF` when the byte is >= 0x61
//     (note the quirk: byte 0x80 maps to 0x00 — mirrored faithfully).
//     The trailing `cmp AL,0x20` inside B136 sets the flags the caller's
//     jb/je/jbe branches test.
//   * Token scan (017E:B0A5): a token is only searched in the keyword
//     table when it has at least 3 characters (char2 <= 0x20 ends a
//     1-char token at 017E:B0BF; char3 <= 0x20 ends a 2-char token at
//     017E:B0C6). All 15 keywords are exactly 3 characters, so shorter
//     tokens never match.
//   * Table search: linear scan of the 15×8-byte entries {c1,c2,c3,opt,
//     pad×3}; the target compares char1:char2 as one 16-bit word (scas AX)
//     then char3 (cmp DL,[DI]). A match ORs the option word into BX.
//   * After a match the target tests pad[0] (entry byte 5): zero → 017E:
//     B12A skip-rest-of-token (traced). Non-zero (only JOY and XMS) falls
//     into 017E:B0ED → the 0xB0F0-0xB129 region, which is NOT in the cfg
//     graph and is therefore dropped per the graph-only rule; the demo's
//     real command line never passes JOY/XMS, so the traced skip path is
//     used for every match.
//   * Skip-rest-of-token (017E:B12A): dec SI to unread the triggering
//     character, then discard characters until a space (next token) or a
//     control byte (end of parsing).
using System;

namespace DuneRepro.Engine.Core;

/// <summary>
/// Named bits of the demo's option word (DS:0x3EBF), as produced by the
/// 017E:B0A5 keyword table. Bits are OR-ed together in table order.
/// </summary>
[Flags]
public enum DemoOptions : ushort
{
    /// <summary>EGA keyword (017E table entry 2) — selects EGA video path.</summary>
    Ega = 0x0001,
    /// <summary>TDY keyword — "today" mode.</summary>
    Tdy = 0x0002,
    /// <summary>386 keyword — combines EGA|386 (0x0003) in the word.</summary>
    Enhanced386 = 0x0003,
    /// <summary>MON keyword — monochrome palette.</summary>
    Mono = 0x0004,
    /// <summary>JOY keyword — joystick input (pad-nonzero, untraced fall-through).</summary>
    Joy = 0x0008,
    /// <summary>NOM keyword — no sound.</summary>
    NoSound = 0x0010,
    /// <summary>REC keyword — record mode.</summary>
    Record = 0x0020,
    /// <summary>DEM keyword — demo mode.</summary>
    Demo = 0x0040,
    /// <summary>ADL keyword — AdLib/OPL music.</summary>
    AdLib = 0x0100,
    /// <summary>EM4 keyword — expanded-memory page count.</summary>
    Em4 = 0x0800,
    /// <summary>NOS keyword — no sound effects.</summary>
    NoSoundEffects = 0x1000,
    /// <summary>XMS keyword — extended/expanded memory manager (pad-nonzero).</summary>
    Xms = 0x2000,
    /// <summary>EMS keyword — expanded memory.</summary>
    Ems = 0x4000,
    /// <summary>HIM keyword — use HIMEM-style upper memory.</summary>
    Himem = 0x8000,
}

/// <summary>
/// The demo's command-line parser (017E:B0A5 + 017E:B136).
/// </summary>
public static class OptionFlags
{
    // Keyword table at CS:0xB02D — 15 entries × 8 bytes {c1,c2,c3,optlo,
    // opthi,pad×3}, read verbatim from the target image. JOY and XMS carry
    // non-zero pad bytes (01 FE A7 / 01 35 B4); every other entry's pad is
    // zero. Table order is irrelevant (no duplicate keys) but is kept in
    // image order.
    private static readonly (byte C1, byte C2, byte C3, ushort Option)[] Keywords =
    [
        ((byte)'V', (byte)'G', (byte)'A', 0x0000), // VGA
        ((byte)'E', (byte)'G', (byte)'A', 0x0001), // EGA
        ((byte)'T', (byte)'D', (byte)'Y', 0x0002), // TDY
        ((byte)'3', (byte)'8', (byte)'6', 0x0003), // 386
        ((byte)'M', (byte)'O', (byte)'N', 0x0004), // MON
        ((byte)'J', (byte)'O', (byte)'Y', 0x0008), // JOY
        ((byte)'N', (byte)'O', (byte)'M', 0x0010), // NOM
        ((byte)'R', (byte)'E', (byte)'C', 0x0020), // REC
        ((byte)'D', (byte)'E', (byte)'M', 0x0040), // DEM
        ((byte)'A', (byte)'D', (byte)'L', 0x0100), // ADL
        ((byte)'N', (byte)'O', (byte)'S', 0x1000), // NOS
        ((byte)'X', (byte)'M', (byte)'S', 0x2000), // XMS
        ((byte)'E', (byte)'M', (byte)'S', 0x4000), // EMS
        ((byte)'E', (byte)'M', (byte)'4', 0x0800), // EM4
        ((byte)'H', (byte)'I', (byte)'M', 0x8000), // HIM
    ];

    /// <summary>
    /// Parses the demo's command line (PSP:0x81..0x81+len) into the option
    /// word the engine stores at DS:0x3EBF. <paramref name="commandText"/>
    /// is the raw command-line text (the PSP length byte is implicit in its
    /// length, exactly as the target derives BP = len + 0x81).
    /// </summary>
    public static ushort ParseCommandLine(ReadOnlySpan<byte> commandText)
    {
        ushort options = 0; // BX — the target's option accumulator.
        int si = 0;         // SI — text cursor (target: PSP:0x81..).
        int end = commandText.Length; // BP — one past the last text byte.

        while (true)
        {
            // 017E:B0B3: AL = GetUpperChar (017E:B136).
            byte c = GetUpperChar(commandText, ref si, end);
            // 017E:B0B6: jb 017E:B135 — c < 0x20 (the synthesised 0x0D
            // terminator or a control byte) ends parsing.
            if (c < 0x20)
            {
                return options;
            }
            // 017E:B0B8: je 017E:B0B3 — c == 0x20 (space) skips to the
            // next token.
            if (c == 0x20)
            {
                continue;
            }

            // Token char 1 (DL) is c. Char 2:
            byte c2 = GetUpperChar(commandText, ref si, end);
            // 017E:B0BF: jbe 017E:B12A — c2 <= 0x20: 1-char token; the
            // skip-rest path unreads c2 and discards the rest of the token.
            if (c2 <= 0x20)
            {
                if (SkipRestOfToken(commandText, ref si, end))
                {
                    return options; // 017E:B12E jb → 017E:B135: parsing ends.
                }
                continue;
            }

            // Char 3:
            byte c3 = GetUpperChar(commandText, ref si, end);
            // 017E:B0C6: jbe 017E:B12A — c3 <= 0x20: 2-char token, skip.
            if (c3 <= 0x20)
            {
                if (SkipRestOfToken(commandText, ref si, end))
                {
                    return options;
                }
                continue;
            }

            // 017E:B0CB: search the 15-entry table. The target compares
            // (AH<<8)|AL = c2:c1 against the entry's 16-bit key word, then
            // char3 against entry byte 2 — equivalent to comparing all three
            // characters. No keyword appears twice, so order is irrelevant.
            int match = -1;
            for (int i = 0; i < Keywords.Length; i++)
            {
                var (k1, k2, k3, _) = Keywords[i];
                if (k1 == c && k2 == c2 && k3 == c3)
                {
                    match = i;
                    break;
                }
            }

            if (match < 0)
            {
                // 017E:B0DD: jmp 017E:B12A — unknown 3-char token; the
                // skip-rest path unreads c3 and discards the token.
                if (SkipRestOfToken(commandText, ref si, end))
                {
                    return options;
                }
                continue;
            }

            // 017E:B0DF: AX = ES:[DI+1..+2] — the entry's option word;
            // BX |= AX.
            options |= Keywords[match].Option;

            // 017E:B0E0: xor AX,AX; scas AL,[DI]; je 017E:B12A — pad[0]==0
            // takes the traced skip path. JOY/XMS have pad[0] != 0 and would
            // fall into the untraced 017E:B0F0-0xB129 region (dropped per
            // the graph-only rule); the demo's command line never contains
            // them, so every match uses the skip path here.
            if (SkipRestOfToken(commandText, ref si, end))
            {
                return options;
            }
        }
    }

    /// <summary>
    /// 017E:B136 — reads the next command-line character, upper-casing
    /// bytes >= 0x61 via `and AL,0xDF`; returns the synthesised 0x0D
    /// terminator once the text is exhausted (SI >= BP). The caller's
    /// jb/je/jbe branches test the flags left by B136's trailing
    /// `cmp AL,0x20`; the native model exposes that as ordinary
    /// comparisons on the returned byte.
    /// </summary>
    private static byte GetUpperChar(ReadOnlySpan<byte> commandText, ref int si, int end)
    {
        // 017E:B136: mov AL,0x0D; cmp SI,BP; jae 017E:B143.
        if (si >= end)
        {
            return 0x0D;
        }
        // 017E:B13A: lods AL; cmp AL,0x61; jb 017E:B143.
        byte c = commandText[si++];
        // 017E:B13C: and AL,0xDF — upper-cases a-z; note the quirk that
        // byte 0x80 maps to 0x00 (a control byte, ending parsing).
        if (c >= 0x61)
        {
            c &= 0xDF;
        }
        return c;
    }

    /// <summary>
    /// 017E:B12A — skip the remainder of the current token: unread the
    /// triggering character (dec SI), then discard characters until a space
    /// (017E:B132 → next token) or a control byte (017E:B12E jb → 017E:
    /// B135, which ends parsing). Returns true when parsing ended, false
    /// when the scanner should continue with the next token.
    /// </summary>
    private static bool SkipRestOfToken(ReadOnlySpan<byte> commandText, ref int si, int end)
    {
        // 017E:B12A: dec SI — unread the character that triggered the skip.
        si--;
        while (true)
        {
            // 017E:B12B: call 017E:B136.
            byte c = GetUpperChar(commandText, ref si, end);
            // 017E:B12E: jb 017E:B135 — c < 0x20 ends parsing entirely.
            if (c < 0x20)
            {
                return true;
            }
            // 017E:B130: jne 017E:B12B — c > 0x20: still inside the
            // token; discard and read the next character.
            if (c != 0x20)
            {
                continue;
            }
            // 017E:B132: jmp 017E:B0B3 — space: next token.
            return false;
        }
    }
}