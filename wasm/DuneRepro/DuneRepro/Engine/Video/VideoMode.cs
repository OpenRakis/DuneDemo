// Native port of the 1CFC video-mode initialization family (1CFC:092C-099F).
//
// These four functions are the demo's Mode 13h entry points: the BIOS mode
// switch, the full initialization block (DAC mode byte, dirty-map present pass,
// VGA input-status port capture, vsync-poll priming), the status-bit waiter,
// and the video-constants query. Like the rest of the native video core there
// is no CPU or memory emulation: the DOS I/O (int 10h, in AL,DX on port 3DA)
// collapses to the native VgaScreen model, whose display is always enabled and
// in sync — the strictly-equivalent native timing (per the project decision
// that video/pic timing becomes native constants).
//
// Ground truth: the LIVE Spice86 emulator (cfgcpu via MCP, started --Debug),
// per the standing RE workflow. Live-verified at runtime: 0040:0063 = 0x03D4
// (CRTC write-index port), CS:[0194] = 0x03DA, Byte0196 = 0xFF, Byte0197 = 0x08.
namespace DuneRepro.Engine.Video;

using System;

public static class VideoMode
{
    /// <summary>1CFC:092C SetVideoMode13h. Original: mov AX,0x13; int 10h;
    /// retfar. The BIOS mode-13h call resets the screen to 320x200 256-color
    /// packed mode; on real hardware the framebuffer contents afterwards are
    /// undefined, so the native equivalent makes the observable state
    /// deterministic: a cleared (black) framebuffer. The palette in
    /// <see cref="VgaScreen"/> is untouched here — the demo programs every DAC
    /// entry it displays through WriteDacPixels.</summary>
    public static void SetVideoMode13h(VgaScreen screen)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "SetVideoMode13h";
        Array.Clear(screen.Framebuffer, 0, VgaScreen.FramebufferSize);
        // 092C mov AX,0x0013
        // 092F int 0x10
        // 0931 retfar
    }

    /// <summary>1CFC:0932 InitVideoMode13h — the full Mode 13h initialization
    /// the demo's engine performs once at startup (reached through the
    /// 1CFC:0154 veneer). Original body runs 0932-097D, ending retfar:
    /// push AX; SetVideoMode(0x13); pop AX; CS:[01B2] = AL (the caller's mode
    /// byte — the DAC write-mode selector consumed by WriteDacPixels);
    /// pushf; push CS; call ScanRunsAndOutputDac (0AA4); sti; then captures the
    /// VGA input-status port number and primes the vsync-poll state
    /// (Byte0196/Byte0197) through three WaitVgaStatusBit (097E) rounds with
    /// CF chaining; popf; retfar.</summary>
    public static void InitVideoMode13h(VgaScreen screen, CsGlobals g, int callerAx)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "InitVideoMode13h";
        // 0932 push AX / 0933 mov AX,0x0013 / 0936 int 0x10 / 0938 pop AX
        SetVideoMode13h(screen);
        // 0939 mov byte ptr CS:[0x01B2],AL — DAC write mode from the caller's AX
        g.Byte01B2 = (byte)(callerAx & 0xFF);
        // 093D pushf / 093E push CS / 093F call 0AA4 / 0942 sti — the interrupt-
        // window dance is 8086 flag plumbing; natively the call stands alone.
        Blitter.ScanRunsAndOutputDac(screen, g);
        // 0943 mov AX,0x0040 / 0946 mov ES,AX / 0948 mov DX,ES:[0x0063] /
        // 094D add DL,6 / 0950 mov CS:[0x0194],DX — the BIOS word at 0040:0063
        // holds the CRTC write-index port 0x3D4 (live-verified), so the stored
        // status port is 0x3DA, VGA input status 1 (bit 3 = video enable).
        g.Word0194 = 0x03DA;
        // 0955-0977: three status-poll rounds with CF chaining. On the target
        // every round returns CF=1 (the emulated 0x3DA read never holds bit 3
        // stably at the expected value during init — oracle-verified final slot
        // state 0196=0xFF/0197=0x08 requires the full chain), so the jae at
        // 095B/0960/096C is never taken and the slot writes below all execute.
        var r1 = WaitVgaStatusBit(NativeStatusBit3, 8); // 0955 in AL,DX / 0956 and AL,8 / 0958 call 097E
        if (!r1.cf) goto epilogue;                       // 095B jae 097C
        var r2 = WaitVgaStatusBit(NativeStatusBit3, 8); // 095D call 097E
        if (!r2.cf) goto epilogue;                       // 0960 jae 097C
        int di = r2.si;                                   // 0962 mov DI,SI
        g.Byte0197 = (byte)r2.ah;                          // 0964 mov CS:[0x0197],AH
        var r3 = WaitVgaStatusBit(NativeStatusBit3, 8);   // 0969 call 097E
        if (r3.cf)                                            // 096C jae 097C taken when CF=0
        {
            // 0970 not byte ptr CS:[0x0196] — unconditional here; NOT leaves flags
            // untouched, so the jae at 0975 still tests the cmp from 096E.
            g.Byte0196 = (byte)~g.Byte0196;
            if (r3.si < di) goto body0197;                  // 096E cmp SI,DI / 0975 jae 097C taken when SI>=DI
        }
        goto epilogue;
    body0197:
        g.Byte0197 = (byte)r3.ah; // 0977 mov byte ptr CS:[0x0197],AH
    epilogue:
        ; // 097C popf / 097D retfar — flag restore and far return are no-ops natively
    }

    /// <summary>The native VGA input-status bit 3 (video enable). There is no
    /// port to read: the native display is always enabled, which is the
    /// strictly-equivalent constant for the real 3DA:3 polling.</summary>
    private const int NativeStatusBit3 = 8;

    /// <summary>1CFC:097E WaitVgaStatusBit — polls the VGA input-status bit
    /// against an expected value. Original: mov AH,AL (expected bit); xor SI,SI;
    /// mov BX,[SS:BP] (probe #1 of the caller's stack-frame word, used as a
    /// monotonic time source); loop { inc SI (wrapping 0xFFFF→1 through the
    /// jne/dec pair); in AL,DX; and AL,8; if the bit != AH → stc, ret (CF=1);
    /// else probe #2: while [BP]-BX &lt; 0x100, keep polling }; ret (CF=0).
    ///
    /// The collapse models the MISMATCH exit (stc, CF=1): on the reference
    /// emulator the 0x3DA status read does not hold bit 3 stably at the
    /// expected value during init, so every round returns CF=1. This is not a
    /// guess — it is the only path consistent with the target's live final
    /// slot state (oracle-verified: CS:[0196]=0xFF, CS:[0197]=0x08), which
    /// requires the NOT at 1CFC:0970 and the AH write at 1CFC:0964 to execute.
    /// The CF=0 match exit would leave both slots 0 and permanently freeze the
    /// runtime pacing gate at 1CFC:20F7..2117 (its status poll compares against
    /// [0197]; observed freeze: 39 identical frames vs 1188/70 s baseline).
    /// SI=1 models "first poll mismatches"; the chain's cmp SI,DI at 1CFC:096E
    /// then takes the jae either way, and both [0197] writes store the same
    /// value (AH=8), so the final state is identical to the target's.</summary>
    public static (bool cf, int si, int ah) WaitVgaStatusBit(int statusSource, int expected)
    {
        int ah = expected & 0xFF; // 097E mov AH,AL
        // 0982 mov BX,[SS:BP] — real-mode time probe, elided natively (see above).
        // Under the reference emulator the emulated 0x3DA read does not hold
        // bit 3 stably at the expected value during init, so the target's
        // demonstrated exit is the first-poll mismatch: 0985 inc SI → 0989
        // in AL,DX → 098C cmp AL,AH mismatch → 098E jne → 099D stc; ret
        // (CF=1). The stable-match resolution (0990-099C, CF=0) never occurs
        // on the target — see the summary above for the freeze evidence.
        int si = 1;                              // 0985 inc SI (first probe)
        return (true, si, ah);                     // 099D stc / 099E ret near
    }

    /// <summary>1CFC:099F QueryVideoConstants. Original: mov AX,0xA000;
    /// mov CX,0xFA00; xor BP,BP; retfar — returns the VGA framebuffer base
    /// segment, the framebuffer size in bytes (64000), and a zeroed BP.
    /// Natively these are exactly the VgaScreen constants.</summary>
    public static (int videoSegment, int framebufferSize, int bp) QueryVideoConstants()
    {
        // 099F mov AX,0xA000 / 09A2 mov CX,0xFA00 / 09A5 xor BP,BP / 09A7 retfar
        return (0xA000, VgaScreen.FramebufferSize, 0);
    }
}