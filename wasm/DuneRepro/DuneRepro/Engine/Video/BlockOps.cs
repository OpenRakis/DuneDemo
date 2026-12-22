// Native port of the 1CFC descriptor-driven row/block blit primitives, reached
// by the engine through the 1CFC:0100–017B far-pointer veneer:
//
//   veneer 0109 → 1CFC:14CD  MaskedRowDraw            (batch 3)
//   veneer 010C → 1CFC:1585  CopyStridedRowsFromTail  (batch 3)
//   veneer 010F → 1CFC:15B2  FillPatternBuffer (AX=0) (batch 3)
//   veneer 011B → 1CFC:15B4  FillPatternBuffer (AX=AL)(batch 3)
//   (1CFC:1602 CopyBlock2D is frame-driven, reached by direct call)
//
// Ground truth: the LIVE Spice86 emulator (cfgcpu via MCP, started --Debug),
// per the standing RE workflow. Each method reproduces its target's arithmetic
// exactly — same 16-bit wrap, same do-while (`dec`/`jne`) loop semantics, same
// flag-quirk branches — as idiomatic managed code. Descriptor words are read
// from DS:[SI] with the 8086 lodsw direction behaviour (see Lodsw below);
// ES=0xA000 accesses become VgaScreen.Segment indices.
namespace DuneRepro.Engine.Video;

public static class BlockOps
{
    // --- local 16-bit helpers (same semantics as RleDecoder's private set) ---

    static int Add16(int a, int b) => (a + b) & 0xFFFF;
    static bool Ule(int a, int b) => (a & 0xFFFF) <= (b & 0xFFFF);
    static bool Uge(int a, int b) => (a & 0xFFFF) >= (b & 0xFFFF);

    /// <summary>lodsw AX,word ptr DS:[SI]: reads the little-endian word and
    /// advances SI by ±2 per the emulated direction flag, exactly as the
    /// original's lods instruction does.</summary>
    static int Lodsw(CsGlobals g, byte[] source, ref int si)
    {
        int s = si & 0xFFFF;
        int v = source[s] | (source[(s + 1) & 0xFFFF] << 8);
        si = (s + (g.DirectionFlag ? -2 : 2)) & 0xFFFF;
        return v;
    }

    // ====================================================================
    // 1CFC:14CD — MaskedRowDraw. Draws rows of mask-selected 0x0F pixels into
    // the ES=0xA000 framebuffer while backing up the original display words to
    // the video tail (A000:FA00+), and publishes the blit geometry into the
    // global slots [0181]/[0183]/[0185]/[0187]/[0189] that
    // CopyStridedRowsFromTail (1585) later consumes. Original body:
    //   lodsw AX; sub DX,AX; jae; xor DX,DX   (DX = max(0, DX-word0))
    //   lodsw AX; sub BX,AX; jae; xor BX,BX   (BX = max(0, BX-word1))
    //   CX = 0x10; if BX > 0xB8 then CX = 0xC8-BX (16-bit wrap)
    //   call 0B99 ScreenOffsetFromCoords(BX,DX) → DI
    //   ES=0xA000; DX = 0x140-DX, clamped to ≤0x10 → bytes/row [0183]
    //   [0185]=CX; [0181]=DI; BX=0xFA00; [0187]=DX>>1; [0189]=CX
    //   row loop: CX=[0187]; BP=[DS:SI+0x20] (mask word); lodsw AX→DX
    //     (pixel source); jcxz tail; word loop: backup ES:[DI]→ES:[BX],
    //     rol BP / add DX,DX per output byte (0x0F iff the shifted-in bit
    //     was set AND the add did not carry — the CF=1 path leaves AL/AH
    //     uninitialised-from-backup, transcribed as-is); stosw ES:[DI],AX
    //   odd tail (if [0183]&1): backup byte ES:[DI]→ES:[BX], then one
    //     masked byte via add BP,BP/jae; dec DI; stosb — and when the DX
    //     shift carries, DI is left INCREMENTED (the jb path skips dec DI),
    //     a real asymmetry of the original, transcribed as-is.
    //   row end: sub DI,[0183]; add DI,0x140; dec [0189]; jne row loop
    // ====================================================================
    public static void MaskedRowDraw(VgaScreen screen, CsGlobals g, byte[] source,
        int si, int dx, int bx)
    {
        int w0 = Lodsw(g, source, ref si);          // 14CD lods AX
        dx = Uge(dx, w0) ? Add16(dx, -w0) : 0;     // 14CE sub DX,AX / 14D0 jae / 14D2 xor DX,DX
        int w1 = Lodsw(g, source, ref si);          // 14D4 lods AX
        bx = Uge(bx, w1) ? Add16(bx, -w1) : 0;     // 14D5 sub BX,AX / 14D7 jae / 14D9 xor BX,BX

        int cx = 0x10;                               // 14DB mov CX,0x10
        if (((ushort)bx) > 0xB8)                       // 14DE cmp BX,0xB8 / 14E2 jbe
            cx = Add16(0xC8, -bx);                    // 14E4 mov CX,0xC8 / 14E7 sub CX,BX (16-bit wrap)

        int di = Blitter.ScreenOffsetFromCoords(bx, dx, screen.BaseOffset); // 14E9 call 0B99
        // 14EC mov AX,0xA000 / 14EF mov ES,AX — ES writes are Segment indices below.
        dx = Add16(0x140, -dx);                        // 14F1 sub DX,0x140 / 14F5 neg DX
        if (((ushort)dx) > 0x10) dx = 0x10;             // 14F7 cmp DX,0x10 / 14FA jbe / 14FC mov DX,0x10

        g.Word0183 = (ushort)dx;                       // 14FF mov [0183],DX  (bytes per row)
        g.Word0185 = (ushort)cx;                        // 1504 mov [0185],CX  (row count)
        g.Word0181 = (ushort)di;                        // 1509 mov [0181],DI  (dest fb offset)
        bx = 0xFA00;                                      // 150E mov BX,0xFA00 (video tail)
        dx >>= 1;                                          // 1511 shr DX,1
        g.Word0187 = (ushort)dx;                       // 1513 mov [0187],DX  (row-loop CX)
        g.Word0189 = (ushort)cx;                        // 1518 mov [0189],CX  (row counter)

        for (;;)
        {
            cx = g.Word0187;                                 // 151D mov CX,[0187]
            int s = si & 0xFFFF;
            int bp = source[s + 0x20 & 0xFFFF] | (source[s + 0x21 & 0xFFFF] << 8); // 1522 mov BP,[DS:SI+0x20] (mask word; SI unchanged)
            dx = Lodsw(g, source, ref si);       // 1525 lods AX / 1526 mov DX,AX (pixel source word)
            if (cx == 0) goto OddTail;                            // 1528 jcxz 1556

            for (;;) // 152A word loop (`loop` = dec CX / jne; CX≥1 guaranteed by jcxz)
            {
                int ax = screen.Segment[di & 0xFFFF] | (screen.Segment[(di + 1) & 0xFFFF] << 8); // 152A mov AX,ES:[DI]
                screen.Segment[bx & 0xFFFF] = (byte)ax;                 // 152D mov ES:[BX],AX (video-tail backup)
                screen.Segment[(bx + 1) & 0xFFFF] = (byte)(ax >> 8);
                bx = Add16(bx, 2);                             // 1530 add BX,2
                bp = ((bp << 1) | (bp >> 15)) & 0xFFFF;         // 1533 rol BP,1
                int cf1 = (dx >> 15) & 1;                        // 1535 add DX,DX → CF = old bit 15
                dx = Add16(dx, dx);
                int al = ax & 0xFF;
                if (cf1 == 0)                                       // 1537 jb 1543 (CF=1 path leaves AL = backup byte!)
                {
                    al = 0;                                      // 1539 xor AL,AL
                    if ((bp & 1) != 0) al = 0x0F;      // 153B test BP,1 / 153F je / 1541 mov AL,0F
                }
                bp = ((bp << 1) | (bp >> 15)) & 0xFFFF;         // 1543 rol BP,1
                int cf2 = (dx >> 15) & 1;                        // 1545 add DX,DX
                dx = Add16(dx, dx);
                int ah = (ax >> 8) & 0xFF;
                if (cf2 == 0)                                       // 1547 jb 1553
                {
                    ah = 0;                                      // 1549 xor AH,AH
                    if ((bp & 1) != 0) ah = 0x0F;      // 154B test BP,1 / 154F je / 1551 mov AH,0F
                }
                int outw = al | (ah << 8);
                screen.Segment[di & 0xFFFF] = (byte)outw;          // 1553 stosw ES:[DI],AX
                screen.Segment[(di + 1) & 0xFFFF] = (byte)(outw >> 8);
                di = Add16(di, 2);
                cx = (cx - 1) & 0xFFFF;                             // 1554 loop 152A
                if (cx != 0) continue;
                break;
            }

        OddTail:
            if ((g.Word0183 & 1) != 0)                    // 1556 test byte [0183],1 / 155C je 1574
            {
                int al = screen.Segment[di & 0xFFFF];       // 155E mov AL,ES:[DI]
                screen.Segment[bx & 0xFFFF] = (byte)al;      // 1561 mov ES:[BX],AL (backup)
                bx = Add16(bx, 1);                             // 1564 inc BX
                di = Add16(di, 1);                             // 1565 inc DI
                int cf = (dx >> 15) & 1;                        // 1566 add DX,DX
                dx = Add16(dx, dx);
                if (cf == 0)                                       // 1568 jb 1574 — CF=1 path skips dec DI/stosb entirely
                {
                    al = 0;                                      // 156A xor AL,AL
                    int cf2 = (bp >> 15) & 1;                   // 156C add BP,BP
                    bp = Add16(bp, bp);
                    if (cf2 != 0) al = 0x0F;               // 156E jae 1572 (CF=0 path skips mov AL,0F)
                    di = Add16(di, -1);                            // 1572 dec DI
                    screen.Segment[di & 0xFFFF] = (byte)al; // 1573 stosb ES:[DI],AL
                }
            }

            di = Add16(di, -g.Word0183);                // 1574 sub DI,[0183]
            di = Add16(di, 0x140);                         // 1579 add DI,0x140
            g.Word0189 = (ushort)((g.Word0189 - 1) & 0xFFFF); // 157D dec [0189] (do-while)
            if (g.Word0189 != 0) continue;              // 1582 jne 151D
            break;                                              // 1584 ret far
        }
    }

    // ====================================================================
    // 1CFC:1585 — CopyStridedRowsFromTail. Copies [0185] rows of [0183]
    // bytes from the video tail (DS:SI starting at A000:FA00, advancing
    // continuously across rows with 16-bit offset wrap) into the ES=0xA000
    // framebuffer at destination [0181], strided +0x140 per row. Original
    // body: pusha/push DS/push ES; BP=[0181]; BX=[0183]; DX=[0185];
    // ES=DS=0xA000; SI=0xFA00; row loop: DI=BP; CX=BX; rep movsb;
    // BP+=0x140; dec DX; jne; popf/retf. The register save/restore pairs are
    // net no-ops; the row loop is a do-while (`dec DX`/`jne`), so a zero
    // [0185] would run 65536 times — transcribed as-is.
    // ====================================================================
    public static void CopyStridedRowsFromTail(VgaScreen screen, CsGlobals g)
    {
        int bp = g.Word0181; // 1588 mov BP,[0181] (destination fb offset)
        int bx = g.Word0183; // 158D mov BX,[0183] (bytes per row)
        int dx = g.Word0185; // 1592 mov DX,[0185] (row count)
        // 1597 mov AX,0xA000 / 159A mov ES,AX / 159C mov DS,AX — both segments are the A000 window.
        int si = 0xFA00;                                       // 159E mov SI,0xFA00 (video tail source)

        do
        {
            int di = bp;                                         // 15A1 mov DI,BP
            int cx = bx;                                         // 15A3 mov CX,BX
            for (int i = 0; i < cx; i++)                      // 15A5 rep movsb ES:[DI] ← DS:[SI]
                screen.Segment[(di + i) & 0xFFFF] = screen.Segment[(si + i) & 0xFFFF];
            si = (si + cx) & 0xFFFF;        // rep movsb leaves SI advanced (continuous source stream)
            bp = Add16(bp, 0x140);                        // 15A7 add BP,0x140
            dx = (dx - 1) & 0xFFFF;                        // 15AB dec DX (do-while)
        } while (dx != 0);                              // 15AC jne 15A1
    }

    // ====================================================================
    // 1CFC:15B2/15B4 — FillPatternBuffer. Fills BX rows starting at the
    // framebuffer offset computed from descriptor words, strided +0x140.
    // Entry 15B2 (veneer 010F) is `xor AX,AX` falling into 15B4; entry 15B4
    // (veneer 011B) uses the caller's AL as the fill value — natively one
    // method with axIn = the incoming AX (pass 0 for the 15B2 entry).
    // Original body: mov AH,AL (fill word = AL in both bytes); push AX;
    // lodsw→DX (word0); lodsw→BX (word1); call 0B99→DI; lodsw→BP (word2);
    // BP -= word0, early return if word2 <= word0; lodsw→AX (word3);
    // BX = word3-word1, early return if word1 >= word3; neg BX (row count);
    // pop AX; SI=DI; shr BP,1 with CF/ZF branching:
    //   odd BP: 15E7 loop — per row: DI=SI, rep stosw BP words + 1 stosb,
    //            SI+=0x140, dec BX/jne; BP>>1==0 → 15F6 byte-rows path
    //   even BP: 15D7 loop — per row: DI=SI, rep stosw BP words,
    //            SI+=0x140, dec BX/jne
    //   15F6 path: CX=BX rows of 1 byte, DI += 0x140 per row (stosb+add).
    // All row loops are do-while (`dec`/`jne`), transcribed as-is.
    // ====================================================================
    public static void FillPatternBuffer(VgaScreen screen, CsGlobals g, byte[] source,
        int si, int axIn)
    {
        int al = axIn & 0xFF;
        int fill = al | (al << 8);                   // 15B2 xor AX,AX / 15B4 mov AH,AL
        int dx = Lodsw(g, source, ref si);      // 15B7 lods AX / 15B8 mov DX,AX (word0)
        int bx = Lodsw(g, source, ref si);      // 15BA lods AX / 15BB mov BX,AX (word1)
        int di = Blitter.ScreenOffsetFromCoords(bx, dx, screen.BaseOffset); // 15BD call 0B99
        int bp = Lodsw(g, source, ref si);      // 15C0 lods AX / 15C1 mov BP,AX (word2)
        if (Ule(bp, dx)) return;                              // 15C3 sub BP,DX / 15C5 jbe 1600 — word2 ≤ word0 → height ≤ 0
        bp = Add16(bp, -dx);                                    // 15C3 sub BP,DX (row count = word2-word0)
        int w3 = Lodsw(g, source, ref si);       // 15C7 lods AX (word3)
        if (Uge(bx, w3)) return;                              // 15CA sub BX,AX / jae 1600 — word1 ≥ word3 → width ≤ 0
        bx = (w3 - bx) & 0xFFFF;                                 // 15CA sub BX,AX / 15CC neg BX (row count = word3-word1)
        // 15CE pop AX (fill word) — net no-op; 15CF mov SI,DI
        int siRow = di;
        int cf = bp & 1;                                          // 15D1 shr BP,1 → CF = old bit 0
        bp >>= 1;
        bool zf = bp == 0;                                  // 15D1 shr BP,1 → ZF = (BP>>1)==0

        if (cf != 0)                                       // 15D3 jb 15E5 (odd BP)
        {
            if (zf) goto ByteRows;              // 15E5 je 15F6 (BP>>1 == 0 → byte-rows path)
            do // 15E7 odd loop: BP words + 1 byte per row
            {
                int diRow = siRow;                            // 15E7 mov DI,SI
                for (int i = 0; i < bp; i++)                 // 15E9 mov CX,BP / 15EB rep stosw
                    WriteWord(screen, diRow + 2 * i, fill);
                screen.Segment[(diRow + 2 * bp) & 0xFFFF] = (byte)al; // 15ED stosb ES:[DI],AL
                siRow = Add16(siRow, 0x140);                    // 15EE add SI,0x140
                bx = (bx - 1) & 0xFFFF;                            // 15F1 dec BX (do-while)
            } while (bx != 0);                              // 15F3 jne 15E7
            return;                                                   // 15F5 ret far
        }

        if (zf) return;                                    // 15D5 je 15FF (dead in practice: BP≥1 even → BP>>1≥1)

        do // 15D7 even loop: BP words per row
        {
            int diRow = siRow;                            // 15D7 mov DI,SI
            for (int i = 0; i < bp; i++)                 // 15D9 mov CX,BP / 15DB rep stosw
                WriteWord(screen, diRow + 2 * i, fill);
            siRow = Add16(siRow, 0x140);                    // 15DD add SI,0x140
            bx = (bx - 1) & 0xFFFF;                            // 15E1 dec BX (do-while)
        } while (bx != 0);                              // 15E2 jne 15D7
        return;                                                   // 15E4 ret far

    ByteRows:
        do // 15F6 byte-rows path: 1 byte per row, DI += 0x140 net
        {
            screen.Segment[di & 0xFFFF] = (byte)al;        // 15F8 stosb ES:[DI],AL
            di = Add16(di, 0x13F);                                  // 15F9 add DI,0x13F (+1 from stosb = 0x140)
            bx = (bx - 1) & 0xFFFF;                                   // 15FD loop (dec CX / jne)
        } while (bx != 0);
        return;                                                   // 15FF ret far
    }

    // ====================================================================
    // 1CFC:1602 — CopyBlock2D. 2D block copy: source offset computed from
    // SS:[BP+0]/SS:[BP+2] (frame0/frame2), destination from SS:[BP+8]/
    // SS:[BP+0A] (frame8/frameA), rows of frame4 bytes, frame6 rows. Source
    // reads go through DS:[SI] (the caller's data segment — supplied as the
    // `source` array, same convention as the RLE family); destination writes
    // go to ES=0xA000 (VgaScreen.Segment). Original body:
    //   DX=[BP]; BX=[BP+2]; call 0B99→DI; SI=DI
    //   DX=[BP+8]; BX=[BP+0A]; call 0B99→DI
    //   DX=[BP+4] (bytes/row); BX=[BP+6] (rows)
    //   loop: CX=DX; rep movsb ES:[DI]←DS:[SI]; SI-=DX; DI-=DX;
    //         SI+=0x140; DI+=0x140; dec BX; jne; retf
    // The row loop is a do-while (`dec BX`/`jne`) — transcribed as-is.
    // ====================================================================
    public static void CopyBlock2D(VgaScreen screen, byte[] source,
        int frame0, int frame2, int frame4, int frame6, int frame8, int frameA)
    {
        int si = Blitter.ScreenOffsetFromCoords(frame2, frame0, screen.BaseOffset); // 1602/1605/1608 → 160B mov SI,DI
        int di = Blitter.ScreenOffsetFromCoords(frameA, frame8, screen.BaseOffset); // 160D/1610/1613 call 0B99
        int rowBytes = frame4;                             // 1616 mov DX,[BP+4] (bytes per row)
        int rows = frame6;                                    // 1619 mov BX,[BP+6] (row count)

        do
        {
            int cx = rowBytes;                                  // 161C mov CX,DX
            for (int i = 0; i < cx; i++)                     // 161E rep movsb ES:[DI] ← DS:[SI]
                screen.Segment[(di + i) & 0xFFFF] = source[(si + i) & 0xFFFF];
            si = Add16(si, -rowBytes);                      // 1620 sub SI,DX
            di = Add16(di, -rowBytes);                      // 1622 sub DI,DX
            si = Add16(si, 0x140);                                   // 1624 add SI,0x140
            di = Add16(di, 0x140);                                   // 1628 add DI,0x140
            rows = (rows - 1) & 0xFFFF;                          // 162C dec BX (do-while)
        } while (rows != 0);                             // 162D jne 161C
    }                                                 // 162F ret far

    static void WriteWord(VgaScreen screen, int offset, int value)
    {
        screen.Segment[offset & 0xFFFF] = (byte)value;
        screen.Segment[(offset + 1) & 0xFFFF] = (byte)(value >> 8);
    }
}