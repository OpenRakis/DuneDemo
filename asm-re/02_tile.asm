; 02 tile - DUNEDEM.EXE file offsets 0x02000..0x02FFF
;
; Part of the byte-exact NASM reconstruction of dunedemo\DUNEDEM.EXE
; (SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,
; 66,404 bytes). Concatenated in asm-re\order.txt order; build.bat verifies
; the result is byte-identical to build\unpacked.exe.
;
; Tile contents: file 0x02000..0x02FFF
;   = code segment 017E offsets 0x1E00..0x2DFF
;   (1356 instruction lines, 36 db lines in the raw generated tile).
;
; Naming: function entries use the f_017E_<offset> convention from
; c-re\src\funcs.h; semantic renames are layered on as each function is
; understood. Offsets in comments are FILE offsets (the byte authority).
[bits 16]
org 0x2000

    db 0xEB, 0xD6, 0x80, 0x0C, 0x40, 0xE8, 0x2E, 0x00, 0xC6, 0x06, 0xCE, 0x00, 0x00, 0xC3, 0xA0, 0xF6    ; 02000:
    db 0x36, 0x98, 0xD1, 0xE8, 0xD1, 0xE8, 0x03, 0xC8, 0x41, 0xBE, 0x7F, 0x11, 0x33, 0xC0, 0xA0, 0xB7    ; 02010:
    db 0x00, 0x03, 0xF0, 0x03, 0xF0, 0x83, 0xEE, 0x02, 0x80, 0x3C, 0x00, 0x78, 0xF8, 0xE2, 0xF6, 0x80    ; 02020:
    db 0x0C, 0x80, 0xFE, 0x0E, 0xB8, 0x00, 0x8B, 0x04, 0x88, 0x26, 0x20, 0x00, 0x25, 0x3F, 0x00, 0x3A    ; 02030:
    db 0x06, 0xEB, 0x53, 0x74, 0x0A, 0x50, 0xE8, 0x74, 0xFF, 0x58, 0x50, 0xE8, 0x4D, 0xFF, 0x58, 0xA2    ; 02040: "..St.P.t.XP.M.X."
    db 0xCE, 0x00, 0x3C, 0x0B, 0x75, 0x0C, 0x80, 0x3E, 0x20, 0x00, 0x02, 0x72, 0x05, 0x80, 0x0E, 0xB2    ; 02050:
    db 0x00, 0x80, 0xE8, 0xA0, 0x5C, 0xA3, 0xFF, 0x33, 0x33, 0xC0, 0xA3, 0xF1, 0x33, 0xA3, 0xE3, 0x33    ; 02060:
    db 0xBD, 0x25, 0x37, 0xBB, 0x7A, 0x1E, 0xE8, 0xAE, 0x80, 0xC3, 0x80, 0x3E, 0xEB, 0x53, 0x00, 0x75    ; 02070:
    db 0x01, 0xC3, 0xE8, 0x4F, 0x5D, 0xC7, 0x06, 0xFF, 0x33, 0x00, 0x00, 0xC6, 0x06, 0x20, 0x00, 0x00    ; 02080:
    db 0xE8, 0x5D, 0x75, 0xE8, 0x13, 0xFF, 0xE8, 0x24, 0xFF, 0xC6, 0x06, 0x1F, 0x00, 0x06, 0x80, 0x0E    ; 02090:
    db 0xAF, 0x60, 0x01, 0xE8, 0x2A, 0x03, 0xE8, 0x82, 0x02, 0x80, 0x3E, 0xE9, 0x53, 0x00, 0x74, 0x0F    ; 020A0:
    db 0xC3, 0xE8, 0x09, 0xFF, 0x80, 0x0E, 0xAF, 0x60, 0x01, 0xE8, 0x14, 0x03, 0xE8, 0x6C, 0x02, 0xE9    ; 020B0:
    db 0xE8, 0x7F, 0x53, 0xE8, 0x2C, 0x91, 0x8A, 0x05, 0xBB, 0xB1, 0x10, 0xD7, 0x3A, 0xC4, 0x5B, 0xC3    ; 020C0:

; 020D0: f606080001
    test byte [8], 1
; 020D5: 743a
    je short 0x2111
; 020D7: be9411
    mov si, 0x1194
; 020DA: 8a0c
    mov cl, byte [si]
; 020DC: 32ed
    db 0x32, 0xED    ; xor ch, ch [raw: NASM encoding differs]
; 020DE: e314
    jcxz short 0x20f4
; 020E0: 46
    inc si
; 020E1: 3b04
    cmp ax, word [si]
; 020E3: 7505
    jne short 0x20ea
; 020E5: 3b7c02
    cmp di, word [si + 2]
; 020E8: 7427
    je short 0x2111
; 020EA: 83c604
    add si, 4
; 020ED: e2f2
    loop short 0x20e1
; 020EF: be9411
    mov si, 0x1194
; 020F2: 8a0c
    mov cl, byte [si]
; 020F4: 83f90a
    cmp cx, 0xa
; 020F7: 720a
    jb short 0x2103
; 020F9: 50
    push ax
; 020FA: 56
    push si
; 020FB: e81400
    call 0x2112
; 020FE: 5e
    pop si
; 020FF: 58
    pop ax
; 02100: b90900
    mov cx, 9
; 02103: fe04
    inc byte [si]
; 02105: 46
    inc si
; 02106: 03c9
    db 0x03, 0xC9    ; add cx, cx [raw: NASM encoding differs]
; 02108: 03c9
    db 0x03, 0xC9    ; add cx, cx [raw: NASM encoding differs]
; 0210A: 03f1
    db 0x03, 0xF1    ; add si, cx [raw: NASM encoding differs]
; 0210C: 8904
    mov word [si], ax
; 0210E: 897c02
    mov word [si + 2], di
; 02111: c3
    ret
; 02112: be9411
    mov si, 0x1194
; 02115: fe0c
    dec byte [si]
; 02117: 7504
    jne short 0x211d
; 02119: c644ff00
    mov byte [si - 1], 0
; 0211D: 46
    inc si
; 0211E: 8bfe
    db 0x8B, 0xFE    ; mov di, si [raw: NASM encoding differs]
; 02120: 83c604
    add si, 4
; 02123: 1e
    push ds
; 02124: 07
    pop es
; 02125: b91200
    mov cx, 0x12
; 02128: f3a5
    rep movsw
; 0212A: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0212C: ab
    stosw
; 0212D: ab
    stosw
; 0212E: c3
    ret
    db 0xBE, 0x94, 0x11, 0x33, 0xC9, 0x33, 0xED, 0xAC, 0x8A, 0xC8, 0xE3, 0x23, 0x8B, 0xFE, 0x1E, 0x07    ; 0212F:
    db 0xAD, 0x3C, 0x01, 0x75, 0x05, 0x83, 0xC6, 0x02, 0xEB, 0x03, 0xAB, 0xA5, 0x45, 0xE2, 0xF1, 0x8B    ; 0213F:
    db 0xCD, 0x8A, 0xE9, 0x86, 0x0E, 0x94, 0x11, 0x3A, 0xCD, 0x74, 0x04, 0x33, 0xC0, 0xAB, 0xAB, 0xC3    ; 0214F:

; 0215F: 803ee35100
    cmp byte [0x51e3], 0
; 02164: 7552
    jne short 0x21b8
; 02166: 803eba5300
    cmp byte [0x53ba], 0
; 0216B: 754b
    jne short 0x21b8
; 0216D: e8b380
    call 0xa223
; 02170: 81fd5936
    cmp bp, 0x3659
; 02174: 7542
    jne short 0x21b8
; 02176: 803ed21100
    cmp byte [0x11d2], 0
; 0217B: 753b
    jne short 0x21b8
; 0217D: 803ed30000
    cmp byte [0xd3], 0
; 02182: 7834
    js short 0x21b8
; 02184: a1bf54
    mov ax, word [0x54bf]
; 02187: 803e260014
    cmp byte [0x26], 0x14
; 0218C: 722a
    jb short 0x21b8
; 0218E: 743a
    je short 0x21ca
; 02190: 803e941100
    cmp byte [0x1194], 0
; 02195: 7421
    je short 0x21b8
; 02197: 2b062360
    sub ax, word [0x6023]
; 0219B: 3d9001
    cmp ax, 0x190
; 0219E: 7218
    jb short 0x21b8
; 021A0: b328
    mov bl, 0x28
; 021A2: 3df401
    cmp ax, 0x1f4
; 021A5: 7212
    jb short 0x21b9
; 021A7: 3d5802
    cmp ax, 0x258
; 021AA: 720c
    jb short 0x21b8
; 021AC: 3dbc02
    cmp ax, 0x2bc
; 021AF: b326
    mov bl, 0x26
; 021B1: 7206
    jb short 0x21b9
; 021B3: 3d2003
    cmp ax, 0x320
; 021B6: 7340
    jae short 0x21f8
; 021B8: c3
    ret
; 021B9: 53
    push bx
; 021BA: e86387
    call 0xa920
; 021BD: e83378
    call 0x99f3
; 021C0: 58
    pop ax
; 021C1: bd1c12
    mov bp, 0x121c
; 021C4: e88674
    call 0x964d
; 021C7: e96e87
    jmp near 0xa938
; 021CA: 833e0e0000
    cmp word [0xe], 0
; 021CF: 75e7
    jne short 0x21b8
; 021D1: 803e0600ff
    cmp byte [6], 0xff
; 021D6: 75e0
    jne short 0x21b8
; 021D8: 2b062360
    sub ax, word [0x6023]
; 021DC: 3de803
    cmp ax, 0x3e8
; 021DF: 72d7
    jb short 0x21b8
; 021E1: 810623605802
    add word [0x6023], 0x258
; 021E7: e897f2
    call 0x1481
; 021EA: e8ce66
    call 0x88bb
; 021ED: e86fff
    call 0x215f
; 021F0: 803eb600ff
    cmp byte [0xb6], 0xff
; 021F5: 75f6
    jne short 0x21ed
; 021F7: c3
    ret
; 021F8: e82587
    call 0xa920
; 021FB: 8b3e9711
    mov di, word [0x1197]
; 021FF: 0bff
    db 0x0B, 0xFF    ; or di, di [raw: NASM encoding differs]
; 02201: 7403
    je short 0x2206
; 02203: e86005
    call 0x2766
; 02206: a19511
    mov ax, word [0x1195]
; 02209: a2b600
    mov byte [0xb6], al
; 0220C: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 0220E: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 02210: a3e253
    mov word [0x53e2], ax
; 02213: 8b3e9711
    mov di, word [0x1197]
; 02217: 0bff
    db 0x0B, 0xFF    ; or di, di [raw: NASM encoding differs]
; 02219: 7421
    je short 0x223c
; 0221B: e84805
    call 0x2766
; 0221E: e89b01
    call 0x23bc
; 02221: 833ee2530e
    cmp word [0x53e2], 0xe
; 02226: 7214
    jb short 0x223c
; 02228: 8a4509
    mov al, byte [di + 9]
; 0222B: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 0222D: 740d
    je short 0x223c
; 0222F: e8563b
    call 0x5d88
; 02232: c706e2530e00
    mov word [0x53e2], 0xe
; 02238: 89369d53
    mov word [0x539d], si
; 0223C: e83200
    call 0x2271
; 0223F: e8d0fe
    call 0x2112
; 02242: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 02244: a25a36
    mov byte [0x365a], al
; 02247: a35b36
    mov word [0x365b], ax
; 0224A: e8527f
    call 0xa19f
; 0224D: b8d007
    mov ax, 0x7d0
; 02250: e88388
    call 0xaad6
; 02253: bead20
    mov si, 0x20ad
; 02256: e87185
    call 0xa7ca
; 02259: e83f5c
    call 0x7e9b
; 0225C: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0225E: a3dc53
    mov word [0x53dc], ax
; 02261: a34a50
    mov word [0x504a], ax
; 02264: c606b600ff
    mov byte [0xb6], 0xff
; 02269: b006
    mov al, 6
; 0226B: e80df5
    call 0x177b
; 0226E: e90577
    jmp near 0x9976
; 02271: b006
    mov al, 6
; 02273: bd7920
    mov bp, 0x2079
; 02276: e9d473
    jmp near 0x964d
; 02279: b82300
    mov ax, 0x23
; 0227C: e82874
    call 0x96a7
; 0227F: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 02281: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 02283: 8bda
    db 0x8B, 0xDA    ; mov bx, dx [raw: NASM encoding differs]
; 02285: 50
    push ax
; 02286: e80b75
    call 0x9794
; 02289: 58
    pop ax
; 0228A: 40
    inc ax
; 0228B: 3d0500
    db 0x3D, 0x05, 0x00    ; cmp ax, 5 [raw: NASM encoding differs]
; 0228E: 72f1
    jb short 0x2281
; 02290: e8e376
    call 0x9976
; 02293: a1e253
    mov ax, word [0x53e2]
; 02296: e85c5a
    call 0x7cf5
; 02299: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0229B: a3e333
    mov word [0x33e3], ax
; 0229E: a3f133
    mov word [0x33f1], ax
; 022A1: a2d711
    mov byte [0x11d7], al
; 022A4: bead20
    mov si, 0x20ad
; 022A7: bd0600
    mov bp, 6
; 022AA: e9e384
    jmp near 0xa790
; 022AD: b00a
    mov al, 0xa
; 022AF: be4814
    mov si, 0x1448
; 022B2: e96573
    jmp near 0x961a
; 022B5: 800e080008
    or byte [8], 8
; 022BA: 803e930001
    cmp byte [0x93], 1
; 022BF: 7511
    jne short 0x22d2
; 022C1: 800e080002
    or byte [8], 2
; 022C6: 803e250064
    cmp byte [0x25], 0x64
; 022CB: 7305
    jae short 0x22d2
; 022CD: c606e35103
    mov byte [0x51e3], 3
; 022D2: c3
    ret
f_017E_20D3:
; 022D3: 8b36be10
    mov si, word [0x10be]
; 022D7: 81fed500
    cmp si, 0xd5
; 022DB: 7226
    jb short 0x2303
; 022DD: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 022DF: e8cd31
    call 0x54af
; 022E2: 3d0400
    db 0x3D, 0x04, 0x00    ; cmp ax, 4 [raw: NASM encoding differs]
; 022E5: 771c
    ja short 0x2303
; 022E7: 7501
    jne short 0x22ea
; 022E9: 48
    dec ax
; 022EA: 38061c14
    cmp byte [0x141c], al
; 022EE: 7413
    je short 0x2303
; 022F0: a21c14
    mov byte [0x141c], al
; 022F3: 054100
    db 0x05, 0x41, 0x00    ; add ax, 0x41 [raw: NASM encoding differs]
; 022F6: 1e
    push ds
; 022F7: 07
    pop es
; 022F8: bf7ce9
    mov di, 0xe97c
; 022FB: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 022FD: e81599
    call 0xbc15
; 02300: e8cfef
    call 0x12d2
; 02303: c3
    ret
; 02304: bdc6a2
    mov bp, 0xa2c6
; 02307: e8ef72
    call 0x95f9
; 0230A: e8dc83
    call 0xa6e9
; 0230D: c606e853ff
    mov byte [0x53e8], 0xff
; 02312: e8beff
    call 0x22d3
; 02315: c606af6000
    mov byte [0x60af], 0
; 0231A: c606e65300
    mov byte [0x53e6], 0
; 0231F: c706ec530000
    mov word [0x53ec], 0
; 02325: bdd021
    mov bp, 0x21d0
; 02328: e8ce72
    call 0x95f9
; 0232B: f6067c5301
    test byte [0x537c], 1
; 02330: 7403
    je short 0x2335
; 02332: e8121e
    call 0x4147
; 02335: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 02337: a31200
    mov word [0x12], ax
; 0233A: a2d711
    mov byte [0x11d7], al
; 0233D: e8a772
    call 0x95e7
; 02340: e84f2f
    call 0x5292
; 02343: e8b308
    call 0x2bf9
; 02346: f606d21103
    test byte [0x11d2], 3
; 0234B: 7503
    jne short 0x2350
; 0234D: e82676
    call 0x9976
; 02350: e87b62
    call 0x85ce
; 02353: e817f3
    call 0x166d
; 02356: a0d711
    mov al, byte [0x11d7]
; 02359: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 0235B: 8606d811
    xchg byte [0x11d8], al
; 0235F: 3ac4
    db 0x3A, 0xC4    ; cmp al, ah [raw: NASM encoding differs]
; 02361: 740a
    je short 0x236d
; 02363: b010
    mov al, 0x10
; 02365: bd1c12
    mov bp, 0x121c
; 02368: e8e272
    call 0x964d
; 0236B: eb06
    jmp short 0x2373
; 0236D: e8c972
    call 0x9639
; 02370: e8b376
    call 0x9a26
; 02373: e86d06
    call 0x29e3
; 02376: a1bf54
    mov ax, word [0x54bf]
; 02379: a32360
    mov word [0x6023], ax
; 0237C: 803ee35100
    cmp byte [0x51e3], 0
; 02381: 7403
    je short 0x2386
; 02383: e974ef
    jmp near 0x12fa
; 02386: 803ee95300
    cmp byte [0x53e9], 0
; 0238B: 752e
    jne short 0x23bb
; 0238D: a07d53
    mov al, byte [0x537d]
; 02390: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 02392: 7903
    jns short 0x2397
; 02394: e9ab07
    jmp near 0x2b42
; 02397: 803e0600ff
    cmp byte [6], 0xff
; 0239C: 7403
    je short 0x23a1
; 0239E: e904f3
    jmp near 0x16a5
; 023A1: 803ed21100
    cmp byte [0x11d2], 0
; 023A6: 7513
    jne short 0x23bb
; 023A8: 8b36ec53
    mov si, word [0x53ec]
; 023AC: 0bf6
    db 0x0B, 0xF6    ; or si, si [raw: NASM encoding differs]
; 023AE: 740b
    je short 0x23bb
; 023B0: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 023B2: 8a440e
    mov al, byte [si + 0xe]
; 023B5: a3e253
    mov word [0x53e2], ax
; 023B8: e8e359
    call 0x7d9e
; 023BB: c3
    ret
; 023BC: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 023BE: 8a05
    mov al, byte [di]
; 023C0: 050000
    db 0x05, 0x00, 0x00    ; add ax, 0 [raw: NASM encoding differs]
; 023C3: a3e211
    mov word [0x11e2], ax
; 023C6: 8a4501
    mov al, byte [di + 1]
; 023C9: 050c00
    db 0x05, 0x0C, 0x00    ; add ax, 0xc [raw: NASM encoding differs]
; 023CC: a3e411
    mov word [0x11e4], ax
; 023CF: c3
    ret
; 023D0: 803eba5300
    cmp byte [0x53ba], 0
; 023D5: 740f
    je short 0x23e6
; 023D7: e80401
    call 0x24de
; 023DA: e8be5a
    call 0x7e9b
; 023DD: bded36
    mov bp, 0x36ed
; 023E0: bb1c12
    mov bx, 0x121c
; 023E3: e95a7d
    jmp near 0xa140
; 023E6: 8b3ebe10
    mov di, word [0x10be]
; 023EA: e8cfff
    call 0x23bc
; 023ED: e82800
    call 0x2418
; 023F0: 803ed21100
    cmp byte [0x11d2], 0
; 023F5: 7503
    jne short 0x23fa
; 023F7: e85a01
    call 0x2554
; 023FA: a10160
    mov ax, word [0x6001]
; 023FD: 3d8800
    cmp ax, 0x88
; 02400: 7207
    jb short 0x2409
; 02402: b838a7
    mov ax, 0xa738
; 02405: 50
    push ax
; 02406: e81785
    call 0xa920
; 02409: e8c100
    call 0x24cd
; 0240C: e80081
    call 0xa50f
; 0240F: bd5936
    mov bp, 0x3659
; 02412: bb1c12
    mov bx, 0x121c
; 02415: e9287d
    jmp near 0xa140
; 02418: 1e
    push ds
; 02419: 07
    pop es
; 0241A: bf5a36
    mov di, 0x365a
; 0241D: 32c0
    db 0x32, 0xC0    ; xor al, al [raw: NASM encoding differs]
; 0241F: aa
    stosb
; 02420: 8b1e0400
    mov bx, word [4]
; 02424: 8b160200
    mov dx, word [2]
; 02428: 80fb80
    cmp bl, 0x80
; 0242B: 7540
    jne short 0x246d
; 0242D: be0f39
    mov si, 0x390f
; 02430: a5
    movsw
; 02431: a5
    movsw
; 02432: 80fa01
    cmp dl, 1
; 02435: 751e
    jne short 0x2455
; 02437: 57
    push di
; 02438: 8b3ebe10
    mov di, word [0x10be]
; 0243C: e8dc46
    call 0x6b1b
; 0243F: 5f
    pop di
; 02440: bee738
    mov si, 0x38e7
; 02443: ad
    lodsw
; 02444: 80e43f
    and ah, 0x3f
; 02447: 803ef45200
    cmp byte [0x52f4], 0
; 0244C: 7503
    jne short 0x2451
; 0244E: 80cc40
    or ah, 0x40
; 02451: ab
    stosw
; 02452: a5
    movsw
; 02453: eb74
    jmp short 0x24c9
; 02455: 80ff01
    cmp bh, 1
; 02458: 756f
    jne short 0x24c9
; 0245A: 80fa08
    cmp dl, 8
; 0245D: 750c
    jne short 0x246b
; 0245F: 803eb70000
    cmp byte [0xb7], 0
; 02464: 7405
    je short 0x246b
; 02466: bef338
    mov si, 0x38f3
; 02469: a5
    movsw
; 0246A: a5
    movsw
; 0246B: eb5c
    jmp short 0x24c9
; 0246D: f606d21103
    test byte [0x11d2], 3
; 02472: 7529
    jne short 0x249d
; 02474: be0f39
    mov si, 0x390f
; 02477: a5
    movsw
; 02478: a5
    movsw
; 02479: be1739
    mov si, 0x3917
; 0247C: ad
    lodsw
; 0247D: 80e4bf
    and ah, 0xbf
; 02480: 803e26004f
    cmp byte [0x26], 0x4f
; 02485: 7303
    jae short 0x248a
; 02487: 80cc40
    or ah, 0x40
; 0248A: ab
    stosw
; 0248B: a5
    movsw
; 0248C: e839f4
    call 0x18c8
; 0248F: beeb38
    mov si, 0x38eb
; 02492: 3c0b
    cmp al, 0xb
; 02494: 7203
    jb short 0x2499
; 02496: 83c604
    add si, 4
; 02499: a5
    movsw
; 0249A: a5
    movsw
; 0249B: eb2c
    jmp short 0x24c9
; 0249D: 803ed31100
    cmp byte [0x11d3], 0
; 024A2: 7405
    je short 0x24a9
; 024A4: be0b39
    mov si, 0x390b
; 024A7: a5
    movsw
; 024A8: a5
    movsw
; 024A9: beff38
    mov si, 0x38ff
; 024AC: 803ed41100
    cmp byte [0x11d4], 0
; 024B1: 740f
    je short 0x24c2
; 024B3: be0339
    mov si, 0x3903
; 024B6: 803e260032
    cmp byte [0x26], 0x32
; 024BB: 7205
    jb short 0x24c2
; 024BD: a5
    movsw
; 024BE: a5
    movsw
; 024BF: be0739
    mov si, 0x3907
; 024C2: a5
    movsw
; 024C3: a5
    movsw
; 024C4: befb38
    mov si, 0x38fb
; 024C7: a5
    movsw
; 024C8: a5
    movsw
; 024C9: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 024CB: ab
    stosw
; 024CC: c3
    ret
; 024CD: f606d21103
    test byte [0x11d2], 3
; 024D2: 7410
    je short 0x24e4
; 024D4: be5d35
    mov si, 0x355d
; 024D7: 803ed41100
    cmp byte [0x11d4], 0
; 024DC: 7503
    jne short 0x24e1
; 024DE: be0935
    mov si, 0x3509
; 024E1: e9f67f
    jmp near 0xa4da
; 024E4: 8b1e0400
    mov bx, word [4]
; 024E8: 80fb80
    cmp bl, 0x80
; 024EB: 754a
    jne short 0x2537
; 024ED: 8b160200
    mov dx, word [2]
; 024F1: 80fe21
    cmp dh, 0x21
; 024F4: 7441
    je short 0x2537
; 024F6: e8ef0d
    call 0x32e8
; 024F9: 46
    inc si
; 024FA: bf8f33
    mov di, 0x338f
; 024FD: b020
    mov al, 0x20
; 024FF: 813ebe10d500
    cmp word [0x10be], 0xd5
; 02505: 7502
    jne short 0x2509
; 02507: b080
    mov al, 0x80
; 02509: bb2100
    mov bx, 0x21
; 0250C: 80fa01
    cmp dl, 1
; 0250F: 7503
    jne short 0x2514
; 02511: 43
    inc bx
; 02512: b020
    mov al, 0x20
; 02514: 895d02
    mov word [di + 2], bx
; 02517: 884546
    mov byte [di + 0x46], al
; 0251A: a2af34
    mov byte [0x34af], al
; 0251D: b90400
    mov cx, 4
; 02520: ac
    lodsb
; 02521: 83c70e
    add di, 0xe
; 02524: b420
    mov ah, 0x20
; 02526: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 02528: 7406
    je short 0x2530
; 0252A: 3cfb
    cmp al, 0xfb
; 0252C: 7c02
    jl short 0x2530
; 0252E: b480
    mov ah, 0x80
; 02530: 8825
    mov byte [di], ah
; 02532: e2ec
    loop short 0x2520
; 02534: e9ad7f
    jmp near 0xa4e4
; 02537: bf9133
    mov di, 0x3391
; 0253A: c7052300
    mov word [di], 0x23
; 0253E: bb1d00
    mov bx, 0x1d
; 02541: b90400
    mov cx, 4
; 02544: 83c70e
    add di, 0xe
; 02547: 891d
    mov word [di], bx
; 02549: c745fe8000
    mov word [di - 2], 0x80
; 0254E: 43
    inc bx
; 0254F: e2f3
    loop short 0x2544
; 02551: e9907f
    jmp near 0xa4e4
; 02554: e84459
    call 0x7e9b
; 02557: e87400
    call 0x25ce
; 0255A: bf5736
    mov di, 0x3657
; 0255D: 83c704
    add di, 4
; 02560: 833d00
    cmp word [di], 0
; 02563: 75f8
    jne short 0x255d
; 02565: c70610000000
    mov word [0x10], 0
; 0256B: 1e
    push ds
; 0256C: 07
    pop es
; 0256D: bd7d23
    mov bp, 0x237d
; 02570: e89905
    call 0x2b0c
; 02573: bdc723
    mov bp, 0x23c7
; 02576: e89305
    call 0x2b0c
; 02579: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0257B: ab
    stosw
; 0257C: c3
    ret
    db 0xF6, 0x44, 0x0F, 0x40, 0x75, 0x43, 0x83, 0x3E, 0xEC, 0x53, 0x00, 0x75, 0x04, 0x89, 0x36, 0xEC    ; 0257D: ".D.@uC.>.S.u..6."
    db 0x53, 0x8A, 0x44, 0x0E, 0x8A, 0xC8, 0x32, 0xE4, 0x05, 0x50, 0x00, 0xAB, 0xB8, 0x01, 0x00, 0xD3    ; 0258D:
    db 0xE0, 0x09, 0x06, 0x10, 0x00, 0x8B, 0x44, 0x04, 0xAB, 0x80, 0xF9, 0x0F, 0x75, 0x1B, 0x8A, 0x0E    ; 0259D:
    db 0xB1, 0x53, 0x32, 0xED, 0x49, 0x7E, 0x12, 0x56, 0x8B, 0xF0, 0xB8, 0x60, 0x00, 0x26, 0x89, 0x45    ; 025AD: ".S2.I~.V...`.&.E"
    db 0xFC, 0x40, 0xAB, 0x96, 0xAB, 0x96, 0xE2, 0xF9, 0x5E, 0xC3, 0xF6, 0x44, 0x0F, 0x40, 0x75, 0xC1    ; 025BD:
    db 0xC3    ; 025CD: "."

; 025CE: c606b15300
    mov byte [0x53b1], 0
; 025D3: 8b1e0400
    mov bx, word [4]
; 025D7: 80fb80
    cmp bl, 0x80
; 025DA: 7540
    jne short 0x261c
; 025DC: 8b160200
    mov dx, word [2]
; 025E0: 80fa02
    cmp dl, 2
; 025E3: 751b
    jne short 0x2600
; 025E5: b8807f
    mov ax, 0x7f80
; 025E8: a33a10
    mov word [0x103a], ax
; 025EB: a32a10
    mov word [0x102a], ax
; 025EE: a31a10
    mov word [0x101a], ax
; 025F1: a30a10
    mov word [0x100a], ax
; 025F4: 8b3ebe10
    mov di, word [0x10be]
; 025F8: bd1d24
    mov bp, 0x241d
; 025FB: e8f934
    call 0x5af7
; 025FE: eb15
    jmp short 0x2615
; 02600: 8b3ebe10
    mov di, word [0x10be]
; 02604: 807d0821
    cmp byte [di + 8], 0x21
; 02608: 750b
    jne short 0x2615
; 0260A: 89161810
    mov word [0x1018], dx
; 0260E: 891e1a10
    mov word [0x101a], bx
; 02612: e832f6
    call 0x1c47
; 02615: 8b3ebe10
    mov di, word [0x10be]
; 02619: e84a01
    call 0x2766
; 0261C: c3
    ret
    db 0x73, 0x15, 0xBD, 0x38, 0x10, 0xBF, 0x9F, 0x53, 0xA0, 0xB1, 0x53, 0xFE, 0x06, 0xB1, 0x53, 0x32    ; 0261D:
    db 0xE4, 0x03, 0xC0, 0x03, 0xF8, 0xEB, 0x12, 0xF6, 0x44, 0x11, 0x80, 0xBD, 0x28, 0x10, 0xBF, 0x9D    ; 0262D:
    db 0x53, 0x74, 0x06, 0xBD, 0x08, 0x10, 0xBF, 0xAF, 0x53, 0x89, 0x35, 0x89, 0x56, 0x00, 0x89, 0x5E    ; 0263D:
    db 0x02, 0xC3    ; 0264D:

; 0264F: e8258a
    call 0xb077
; 02652: 8a04
    mov al, byte [si]
; 02654: a22a00
    mov byte [0x2a], al
; 02657: 8a4403
    mov al, byte [si + 3]
; 0265A: a22e00
    mov byte [0x2e], al
; 0265D: 250f00
    db 0x25, 0x0F, 0x00    ; and ax, 0xf [raw: NASM encoding differs]
; 02660: a22d00
    mov byte [0x2d], al
; 02663: 051800
    db 0x05, 0x18, 0x00    ; add ax, 0x18 [raw: NASM encoding differs]
; 02666: a3e811
    mov word [0x11e8], ax
; 02669: 8b4411
    mov ax, word [si + 0x11]
; 0266C: a32f00
    mov word [0x2f], ax
; 0266F: 8b4413
    mov ax, word [si + 0x13]
; 02672: a33100
    mov word [0x31], ax
; 02675: 250f00
    db 0x25, 0x0F, 0x00    ; and ax, 0xf [raw: NASM encoding differs]
; 02678: a23300
    mov byte [0x33], al
; 0267B: 050000
    db 0x05, 0x00, 0x00    ; add ax, 0 [raw: NASM encoding differs]
; 0267E: a3f411
    mov word [0x11f4], ax
; 02681: 8a4415
    mov al, byte [si + 0x15]
; 02684: a23400
    mov byte [0x34], al
; 02687: 8a4416
    mov al, byte [si + 0x16]
; 0268A: a23600
    mov byte [0x36], al
; 0268D: e8b100
    call 0x2741
; 02690: a3ec11
    mov word [0x11ec], ax
; 02693: 8a4417
    mov al, byte [si + 0x17]
; 02696: a23700
    mov byte [0x37], al
; 02699: e8a500
    call 0x2741
; 0269C: a3ee11
    mov word [0x11ee], ax
; 0269F: 8a4418
    mov al, byte [si + 0x18]
; 026A2: a23800
    mov byte [0x38], al
; 026A5: e89900
    call 0x2741
; 026A8: a3f011
    mov word [0x11f0], ax
; 026AB: 8b440c
    mov ax, word [si + 0xc]
; 026AE: a34100
    mov word [0x41], ax
; 026B1: 8b440e
    mov ax, word [si + 0xe]
; 026B4: a34300
    mov word [0x43], ax
; 026B7: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 026B9: 05d000
    add ax, 0xd0
; 026BC: a3e611
    mov word [0x11e6], ax
; 026BF: e8fb36
    call 0x5dbd
; 026C2: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 026C4: 8a4216
    mov al, byte [bp + si + 0x16]
; 026C7: a23500
    mov byte [0x35], al
; 026CA: 8a4419
    mov al, byte [si + 0x19]
; 026CD: a23900
    mov byte [0x39], al
; 026D0: 8a441a
    mov al, byte [si + 0x1a]
; 026D3: a23a00
    mov byte [0x3a], al
; 026D6: e8e3f1
    call 0x18bc
; 026D9: 2a4410
    sub al, byte [si + 0x10]
; 026DC: a24500
    mov byte [0x45], al
; 026DF: 8b7c04
    mov di, word [si + 4]
; 026E2: 893e2b00
    mov word [0x2b], di
; 026E6: e80700
    call 0x26f0
; 026E9: e87a00
    call 0x2766
; 026EC: e89b89
    call 0xb08a
; 026EF: c3
    ret
; 026F0: a1cf00
    mov ax, word [0xcf]
; 026F3: 2b440a
    sub ax, word [si + 0xa]
; 026F6: a33f00
    mov word [0x3f], ax
; 026F9: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 026FB: d1e8
    shr ax, 1
; 026FD: d1e8
    shr ax, 1
; 026FF: d1e8
    shr ax, 1
; 02701: d1e8
    shr ax, 1
; 02703: a23e00
    mov byte [0x3e], al
; 02706: b84c00
    mov ax, 0x4c
; 02709: f6440310
    test byte [si + 3], 0x10
; 0270D: 752e
    jne short 0x273d
; 0270F: b84800
    mov ax, 0x48
; 02712: 83fa03
    cmp dx, 3
; 02715: 7226
    jb short 0x273d
; 02717: 40
    inc ax
; 02718: 83fa10
    cmp dx, 0x10
; 0271B: 7220
    jb short 0x273d
; 0271D: 40
    inc ax
; 0271E: 83fa20
    cmp dx, 0x20
; 02721: 721a
    jb short 0x273d
; 02723: 40
    inc ax
; 02724: 50
    push ax
; 02725: 56
    push si
; 02726: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 02728: e8eb76
    call 0x9e16
; 0272B: e81e77
    call 0x9e4c
; 0272E: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 02730: d1e8
    shr ax, 1
; 02732: d1e8
    shr ax, 1
; 02734: d1e8
    shr ax, 1
; 02736: d1e8
    shr ax, 1
; 02738: e8ad89
    call 0xb0e8
; 0273B: 5e
    pop si
; 0273C: 58
    pop ax
; 0273D: a3ea11
    mov word [0x11ea], ax
; 02740: c3
    ret
; 02741: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 02743: 8aec
    db 0x8A, 0xEC    ; mov ch, ah [raw: NASM encoding differs]
; 02745: 3c0f
    cmp al, 0xf
; 02747: f5
    cmc
; 02748: 12e5
    db 0x12, 0xE5    ; adc ah, ch [raw: NASM encoding differs]
; 0274A: 3c1e
    cmp al, 0x1e
; 0274C: f5
    cmc
; 0274D: 12e5
    db 0x12, 0xE5    ; adc ah, ch [raw: NASM encoding differs]
; 0274F: 3c2d
    cmp al, 0x2d
; 02751: f5
    cmc
; 02752: 12e5
    db 0x12, 0xE5    ; adc ah, ch [raw: NASM encoding differs]
; 02754: 3c3c
    cmp al, 0x3c
; 02756: f5
    cmc
; 02757: 12e5
    db 0x12, 0xE5    ; adc ah, ch [raw: NASM encoding differs]
; 02759: 3c50
    cmp al, 0x50
; 0275B: f5
    cmc
; 0275C: 12e5
    db 0x12, 0xE5    ; adc ah, ch [raw: NASM encoding differs]
; 0275E: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 02760: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 02762: 059e00
    add ax, 0x9e
; 02765: c3
    ret
; 02766: 893ed911
    mov word [0x11d9], di
; 0276A: 56
    push si
; 0276B: 57
    push di
; 0276C: 8a25
    mov ah, byte [di]
; 0276E: 8a4501
    mov al, byte [di + 1]
; 02771: a34700
    mov word [0x47], ax
; 02774: bbb110
    mov bx, 0x10b1
; 02777: d7
    xlatb
; 02778: a24900
    mov byte [0x49], al
; 0277B: 8a450a
    mov al, byte [di + 0xa]
; 0277E: a24b00
    mov byte [0x4b], al
; 02781: 8a4513
    mov al, byte [di + 0x13]
; 02784: a24c00
    mov byte [0x4c], al
; 02787: 8a451c
    mov al, byte [di + 0x1c]
; 0278A: a24e00
    mov byte [0x4e], al
; 0278D: 8a4508
    mov al, byte [di + 8]
; 02790: a24a00
    mov byte [0x4a], al
; 02793: 1e
    push ds
; 02794: 07
    pop es
; 02795: 57
    push di
; 02796: 8d7519
    lea si, [di + 0x19]
; 02799: bf4f00
    mov di, 0x4f
; 0279C: b90700
    mov cx, 7
; 0279F: f3a4
    rep movsb
; 027A1: 5f
    pop di
; 027A2: e893f3
    call 0x1b38
; 027A5: e81f01
    call 0x28c7
; 027A8: e83800
    call 0x27e3
; 027AB: e84001
    call 0x28ee
; 027AE: e86a43
    call 0x6b1b
; 027B1: bff352
    mov di, 0x52f3
; 027B4: b0ff
    mov al, 0xff
; 027B6: b90700
    mov cx, 7
; 027B9: 803d01
    cmp byte [di], 1
; 027BC: d0d0
    rcl al, 1
; 027BE: 47
    inc di
; 027BF: e2f8
    loop short 0x27b9
; 027C1: f6d0
    not al
; 027C3: b101
    mov cl, 1
; 027C5: d2e0
    shl al, cl
; 027C7: a24d00
    mov byte [0x4d], al
; 027CA: 5f
    pop di
; 027CB: e80626
    call 0x4dd4
; 027CE: 81268738ffbf
    and word [0x3887], 0xbfff
; 027D4: 833ec8001e
    cmp word [0xc8], 0x1e
; 027D9: 7206
    jb short 0x27e1
; 027DB: 810e87380040
    or word [0x3887], 0x4000
; 027E1: 5e
    pop si
; 027E2: c3
    ret
; 027E3: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 027E5: a38c00
    mov word [0x8c], ax
; 027E8: a38e00
    mov word [0x8e], ax
; 027EB: a35600
    mov word [0x56], ax
; 027EE: a35800
    mov word [0x58], ax
; 027F1: bd3926
    mov bp, 0x2639
; 027F4: e80033
    call 0x5af7
; 027F7: e80400
    call 0x27fe
; 027FA: a29000
    mov byte [0x90], al
; 027FD: c3
    ret
; 027FE: a18e00
    mov ax, word [0x8e]
; 02801: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 02803: 8b168c00
    mov dx, word [0x8c]
; 02807: 2bc2
    db 0x2B, 0xC2    ; sub ax, dx [raw: NASM encoding differs]
; 02809: 7216
    jb short 0x2821
; 0280B: 3bc2
    db 0x3B, 0xC2    ; cmp ax, dx [raw: NASM encoding differs]
; 0280D: 730f
    jae short 0x281e
; 0280F: 8bda
    db 0x8B, 0xDA    ; mov bx, dx [raw: NASM encoding differs]
; 02811: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 02813: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 02815: f7f3
    div bx
; 02817: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 02819: d0e8
    shr al, 1
; 0281B: 0480
    add al, 0x80
; 0281D: c3
    ret
; 0281E: b0fe
    mov al, 0xfe
; 02820: c3
    ret
; 02821: f7d8
    neg ax
; 02823: 3bc3
    db 0x3B, 0xC3    ; cmp ax, bx [raw: NASM encoding differs]
; 02825: 730f
    jae short 0x2836
; 02827: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 02829: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0282B: f7f3
    div bx
; 0282D: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 0282F: d0e8
    shr al, 1
; 02831: 2c80
    sub al, 0x80
; 02833: f6d8
    neg al
; 02835: c3
    ret
; 02836: b002
    mov al, 2
; 02838: c3
    ret
    db 0xE8, 0x1E, 0x00, 0xF6, 0x44, 0x11, 0x80, 0x75, 0x13, 0x01, 0x06, 0x8E, 0x00, 0x8B, 0x44, 0x11    ; 02839:
    db 0x09, 0x06, 0x56, 0x00, 0x8B, 0x44, 0x13, 0x09, 0x06, 0x58, 0x00, 0xC3, 0x01, 0x06, 0x8C, 0x00    ; 02849:
    db 0xC3, 0x33, 0xC0, 0x8B, 0xD8, 0x8A, 0x44, 0x15, 0x02, 0xC0, 0x02, 0x44, 0x17, 0x73, 0x02, 0xB0    ; 02859:
    db 0xFF, 0xF6, 0x64, 0x1A, 0xD1, 0xE8, 0xD1, 0xE8, 0xD1, 0xE8, 0xD1, 0xE8, 0x8B, 0xD0, 0x8A, 0x5C    ; 02869:
    db 0x19, 0xD0, 0xE3, 0xD0, 0xE3, 0xD1, 0xE2, 0xD0, 0xE3, 0x73, 0x02, 0x03, 0xC2, 0xD1, 0xE2, 0xD0    ; 02879:
    db 0xE3, 0x73, 0x02, 0x03, 0xC2, 0xD1, 0xE2, 0xD0, 0xE3, 0x73, 0x02, 0x03, 0xC2, 0x8A, 0xC4, 0x32    ; 02889:
    db 0xE4, 0x0B, 0xC0, 0x75, 0x07, 0x80, 0x7C, 0x1A, 0x01, 0xF5, 0x12, 0xC4, 0xC3, 0x33, 0xC0, 0x8B    ; 02899:
    db 0xD8, 0x8A, 0x44, 0x15, 0x02, 0xC0, 0x02, 0x44, 0x16, 0x73, 0x02, 0xB0, 0xFF, 0xF6, 0x64, 0x1A    ; 028A9:
    db 0xF6, 0x44, 0x19, 0x80, 0x75, 0xD7, 0xD1, 0xE8, 0xD1, 0xE8, 0xD1, 0xE8, 0xEB, 0xCF    ; 028B9:

; 028C7: 8b4517
    mov ax, word [di + 0x17]
; 028CA: e81200
    call 0x28df
; 028CD: 8a6519
    mov ah, byte [di + 0x19]
; 028D0: e80c00
    call 0x28df
; 028D3: e80900
    call 0x28df
; 028D6: 8a6519
    mov ah, byte [di + 0x19]
; 028D9: e80300
    call 0x28df
; 028DC: e80000
    call 0x28df
; 028DF: 0ae4
    db 0x0A, 0xE4    ; or ah, ah [raw: NASM encoding differs]
; 028E1: 7902
    jns short 0x28e5
; 028E3: b07f
    mov al, 0x7f
; 028E5: 02e4
    db 0x02, 0xE4    ; add ah, ah [raw: NASM encoding differs]
; 028E7: 02c4
    db 0x02, 0xC4    ; add al, ah [raw: NASM encoding differs]
; 028E9: 7302
    jae short 0x28ed
; 028EB: b0ff
    mov al, 0xff
; 028ED: c3
    ret
; 028EE: 56
    push si
; 028EF: 1e
    push ds
; 028F0: 07
    pop es
; 028F1: ba5a00
    mov dx, 0x5a
; 028F4: 57
    push di
; 028F5: 8bfa
    db 0x8B, 0xFA    ; mov di, dx [raw: NASM encoding differs]
; 028F7: b93200
    mov cx, 0x32
; 028FA: 32c0
    db 0x32, 0xC0    ; xor al, al [raw: NASM encoding differs]
; 028FC: f3aa
    rep stosb
; 028FE: 5f
    pop di
; 028FF: bd4527
    mov bp, 0x2745
; 02902: e8f231
    call 0x5af7
; 02905: ba7800
    mov dx, 0x78
; 02908: be1908
    mov si, 0x819
; 0290B: 83c61b
    add si, 0x1b
; 0290E: 803c00
    cmp byte [si], 0
; 02911: 741c
    je short 0x292f
; 02913: 8a4403
    mov al, byte [si + 3]
; 02916: a840
    test al, 0x40
; 02918: 74f1
    je short 0x290b
; 0291A: 2403
    and al, 3
; 0291C: 3c03
    cmp al, 3
; 0291E: 7405
    je short 0x2925
; 02920: 3b7c04
    cmp di, word [si + 4]
; 02923: eb03
    jmp short 0x2928
; 02925: 3b7c0c
    cmp di, word [si + 0xc]
; 02928: 75e1
    jne short 0x290b
; 0292A: e81800
    call 0x2945
; 0292D: ebdc
    jmp short 0x290b
; 0292F: a05a00
    mov al, byte [0x5a]
; 02932: 02067800
    add al, byte [0x78]
; 02936: a28a00
    mov byte [0x8a], al
; 02939: a05b00
    mov al, byte [0x5b]
; 0293C: 02067900
    add al, byte [0x79]
; 02940: a28b00
    mov byte [0x8b], al
; 02943: 5e
    pop si
; 02944: c3
    ret
; 02945: 8bda
    db 0x8B, 0xDA    ; mov bx, dx [raw: NASM encoding differs]
; 02947: f6441180
    test byte [si + 0x11], 0x80
; 0294B: 7401
    je short 0x294e
; 0294D: 43
    inc bx
; 0294E: fe07
    inc byte [bx]
; 02950: 8a4403
    mov al, byte [si + 3]
; 02953: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 02955: 250f03
    and ax, 0x30f
; 02958: 80fc03
    cmp ah, 3
; 0295B: 7502
    jne short 0x295f
; 0295D: 24fc
    and al, 0xfc
; 0295F: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 02961: 8bda
    db 0x8B, 0xDA    ; mov bx, dx [raw: NASM encoding differs]
; 02963: 03d8
    db 0x03, 0xD8    ; add bx, ax [raw: NASM encoding differs]
; 02965: fe4702
    inc byte [bx + 2]
; 02968: 81fb7800
    db 0x81, 0xFB, 0x78, 0x00    ; cmp bx, 0x78 [raw: NASM encoding differs]
; 0296C: 730d
    jae short 0x297b
; 0296E: 8b4413
    mov ax, word [si + 0x13]
; 02971: 250f00
    db 0x25, 0x0F, 0x00    ; and ax, 0xf [raw: NASM encoding differs]
; 02974: bb6b00
    mov bx, 0x6b
; 02977: 03d8
    db 0x03, 0xD8    ; add bx, ax [raw: NASM encoding differs]
; 02979: fe07
    inc byte [bx]
; 0297B: c3
    ret
; 0297C: 803ee95300
    cmp byte [0x53e9], 0
; 02981: 755f
    jne short 0x29e2
; 02983: 8a440e
    mov al, byte [si + 0xe]
; 02986: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 02988: 56
    push si
; 02989: e87953
    call 0x7d05
; 0298C: 5e
    pop si
; 0298D: 7253
    jb short 0x29e2
; 0298F: c606d40000
    mov byte [0xd4], 0
; 02994: fe06e953
    inc byte [0x53e9]
; 02998: 803e1f0003
    cmp byte [0x1f], 3
; 0299D: 7516
    jne short 0x29b5
; 0299F: bdd936
    mov bp, 0x36d9
; 029A2: bbd47b
    mov bx, 0x7bd4
; 029A5: e87f77
    call 0xa127
; 029A8: c706e3330000
    mov word [0x33e3], 0
; 029AE: c706f1330000
    mov word [0x33f1], 0
; 029B4: c3
    ret
; 029B5: 803e1f0004
    cmp byte [0x1f], 4
; 029BA: 7516
    jne short 0x29d2
; 029BC: bde136
    mov bp, 0x36e1
; 029BF: bbd47b
    mov bx, 0x7bd4
; 029C2: e86277
    call 0xa127
; 029C5: c706e3330000
    mov word [0x33e3], 0
; 029CB: c706f1330000
    mov word [0x33f1], 0
; 029D1: c3
    ret
; 029D2: 803eba5300
    cmp byte [0x53ba], 0
; 029D7: 7509
    jne short 0x29e2
; 029D9: a1e253
    mov ax, word [0x53e2]
; 029DC: e8f950
    call 0x7ad8
; 029DF: e8c876
    call 0xa0aa
; 029E2: c3
    ret
; 029E3: 803ed21100
    cmp byte [0x11d2], 0
; 029E8: 7540
    jne short 0x2a2a
; 029EA: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 029EC: a21600
    mov byte [0x16], al
; 029EF: a2e953
    mov byte [0x53e9], al
; 029F2: 8606e853
    xchg byte [0x53e8], al
; 029F6: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 029F8: 75e8
    jne short 0x29e2
; 029FA: 803e1f0006
    cmp byte [0x1f], 6
; 029FF: 750e
    jne short 0x2a0f
; 02A01: f70610000400
    test word [0x10], 4
; 02A07: 74d9
    je short 0x29e2
; 02A09: be680f
    mov si, 0xf68
; 02A0C: e96dff
    jmp near 0x297c
; 02A0F: fe061600
    inc byte [0x16]
; 02A13: 803e090008
    cmp byte [9], 8
; 02A18: 750a
    jne short 0x2a24
; 02A1A: a0b100
    mov al, byte [0xb1]
; 02A1D: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 02A1F: 7403
    je short 0x2a24
; 02A21: e818f4
    call 0x1e3c
; 02A24: bd7c27
    mov bp, 0x277c
; 02A27: e9e200
    jmp near 0x2b0c
; 02A2A: 833ec210ff
    cmp word [0x10c2], -1
; 02A2F: 74b1
    je short 0x29e2
; 02A31: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 02A33: a21600
    mov byte [0x16], al
; 02A36: a2e953
    mov byte [0x53e9], al
; 02A39: a21f00
    mov byte [0x1f], al
; 02A3C: 8606e853
    xchg byte [0x53e8], al
; 02A40: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 02A42: 759e
    jne short 0x29e2
; 02A44: e8610a
    call 0x34a8
; 02A47: e8de0a
    call 0x3528
; 02A4A: 803e1f0000
    cmp byte [0x1f], 0
; 02A4F: 741b
    je short 0x2a6c
; 02A51: e81900
    call 0x2a6d
; 02A54: 7816
    js short 0x2a6c
; 02A56: e85a00
    call 0x2ab3
; 02A59: 50
    push ax
; 02A5A: e89852
    call 0x7cf5
; 02A5D: 58
    pop ax
; 02A5E: 720c
    jb short 0x2a6c
; 02A60: b110
    mov cl, 0x10
; 02A62: f6e1
    mul cl
; 02A64: 05480f
    add ax, 0xf48
; 02A67: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 02A69: e828ff
    call 0x2994
; 02A6C: c3
    ret
; 02A6D: a1c210
    mov ax, word [0x10c2]
; 02A70: 3dffff
    db 0x3D, 0xFF, 0xFF    ; cmp ax, 0xffff [raw: NASM encoding differs]
; 02A73: 7411
    je short 0x2a86
; 02A75: 80fcff
    cmp ah, 0xff
; 02A78: 740a
    je short 0x2a84
; 02A7A: f70600008000
    test word [0], 0x80
; 02A80: 7502
    jne short 0x2a84
; 02A82: 86c4
    db 0x86, 0xC4    ; xchg ah, al [raw: NASM encoding differs]
; 02A84: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 02A86: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 02A88: c3
    ret
; 02A89: a0d211
    mov al, byte [0x11d2]
; 02A8C: 2403
    and al, 3
; 02A8E: fec8
    dec al
; 02A90: 7520
    jne short 0x2ab2
; 02A92: 833e11531e
    cmp word [0x5311], 0x1e
; 02A97: 7219
    jb short 0x2ab2
; 02A99: f70600001f00
    test word [0], 0x1f
; 02A9F: 7511
    jne short 0x2ab2
; 02AA1: e8c9ff
    call 0x2a6d
; 02AA4: 780c
    js short 0x2ab2
; 02AA6: e80a00
    call 0x2ab3
; 02AA9: b89001
    mov ax, 0x190
; 02AAC: e81587
    call 0xb1c4
; 02AAF: e82253
    call 0x7dd4
; 02AB2: c3
    ret
; 02AB3: e8c185
    call 0xb077
; 02AB6: 50
    push ax
; 02AB7: a0d211
    mov al, byte [0x11d2]
; 02ABA: 2403
    and al, 3
; 02ABC: fec8
    dec al
; 02ABE: 58
    pop ax
; 02ABF: 752c
    jne short 0x2aed
; 02AC1: c606e65301
    mov byte [0x53e6], 1
; 02AC6: 50
    push ax
; 02AC7: e8d901
    call 0x2ca3
; 02ACA: b83400
    mov ax, 0x34
; 02ACD: e8d76b
    call 0x96a7
; 02AD0: e8666b
    call 0x9639
; 02AD3: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 02AD5: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 02AD7: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 02AD9: e8b86c
    call 0x9794
; 02ADC: e8976e
    call 0x9976
; 02ADF: 58
    pop ax
; 02AE0: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 02AE2: 7806
    js short 0x2aea
; 02AE4: a3e253
    mov word [0x53e2], ax
; 02AE7: e8b452
    call 0x7d9e
; 02AEA: e8496f
    call 0x9a36
; 02AED: e89a85
    call 0xb08a
; 02AF0: c3
    ret
; 02AF1: 803e1f0000
    cmp byte [0x1f], 0
; 02AF6: 7413
    je short 0x2b0b
; 02AF8: e87353
    call 0x7e6e
; 02AFB: c606e95300
    mov byte [0x53e9], 0
; 02B00: bd7c27
    mov bp, 0x277c
; 02B03: e80600
    call 0x2b0c
; 02B06: c6061f0000
    mov byte [0x1f], 0
; 02B0B: c3
    ret
; 02B0C: 53
    push bx
; 02B0D: 52
    push dx
; 02B0E: be480f
    mov si, 0xf48
; 02B11: b91000
    mov cx, 0x10
; 02B14: 8b1e0400
    mov bx, word [4]
; 02B18: 8b160200
    mov dx, word [2]
; 02B1C: 3b5c02
    cmp bx, word [si + 2]
; 02B1F: 7518
    jne short 0x2b39
; 02B21: 3b14
    cmp dx, word [si]
; 02B23: 7514
    jne short 0x2b39
; 02B25: 5a
    pop dx
; 02B26: 5b
    pop bx
; 02B27: 53
    push bx
; 02B28: 52
    push dx
; 02B29: 51
    push cx
; 02B2A: 56
    push si
; 02B2B: 55
    push bp
; 02B2C: ffd5
    call bp
; 02B2E: 5d
    pop bp
; 02B2F: 5e
    pop si
; 02B30: 59
    pop cx
; 02B31: 8b1e0400
    mov bx, word [4]
; 02B35: 8b160200
    mov dx, word [2]
; 02B39: 83c610
    add si, 0x10
; 02B3C: e2de
    loop short 0x2b1c
; 02B3E: 5a
    pop dx
; 02B3F: 5b
    pop bx
; 02B40: c3
    ret
; 02B41: c3
    ret
; 02B42: 80267d537f
    and byte [0x537d], 0x7f
; 02B47: 2c94
    sub al, 0x94
; 02B49: 72f6
    jb short 0x2b41
; 02B4B: a80f
    test al, 0xf
; 02B4D: 75f2
    jne short 0x2b41
; 02B4F: 50
    push ax
; 02B50: e8cd7d
    call 0xa920
; 02B53: e8916a
    call 0x95e7
; 02B56: e88300
    call 0x2bdc
; 02B59: ff1e8444
    call far [0x4484]
; 02B5D: e8d66e
    call 0x9a36
; 02B60: 58
    pop ax
; 02B61: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 02B63: d1e8
    shr ax, 1
; 02B65: d1e8
    shr ax, 1
; 02B67: d1e8
    shr ax, 1
; 02B69: d1e8
    shr ax, 1
; 02B6B: 40
    inc ax
; 02B6C: 3c0a
    cmp al, 0xa
; 02B6E: 7202
    jb short 0x2b72
; 02B70: b00a
    mov al, 0xa
; 02B72: 86c4
    db 0x86, 0xC4    ; xchg ah, al [raw: NASM encoding differs]
; 02B74: e84d86
    call 0xb1c4
; 02B77: 803e7d5337
    cmp byte [0x537d], 0x37
; 02B7C: 725b
    jb short 0x2bd9
; 02B7E: c706b0150500
    mov word [0x15b0], 5
; 02B84: c706b2150100
    mov word [0x15b2], 1
; 02B8A: e8cbe7
    call 0x1358
; 02B8D: c706b0151900
    mov word [0x15b0], 0x19
; 02B93: bd0f94
    mov bp, 0x940f
; 02B96: a09632
    mov al, byte [0x3296]
; 02B99: e8b16a
    call 0x964d
; 02B9C: e8dde5
    call 0x117c
; 02B9F: 8b36c010
    mov si, word [0x10c0]
; 02BA3: c606e853ff
    mov byte [0x53e8], 0xff
; 02BA8: bdd631
    mov bp, 0x31d6
; 02BAB: e84b6a
    call 0x95f9
; 02BAE: 8b160200
    mov dx, word [2]
; 02BB2: 8b1e0400
    mov bx, word [4]
; 02BB6: 80fe21
    cmp dh, 0x21
; 02BB9: 7309
    jae short 0x2bc4
; 02BBB: b202
    mov dl, 2
; 02BBD: 80fe20
    cmp dh, 0x20
; 02BC0: 7502
    jne short 0x2bc4
; 02BC2: b20a
    mov dl, 0xa
; 02BC4: bdff31
    mov bp, 0x31ff
; 02BC7: a09632
    mov al, byte [0x3296]
; 02BCA: c606e853ff
    mov byte [0x53e8], 0xff
; 02BCF: e87b6a
    call 0x964d
; 02BD2: fe06d400
    inc byte [0xd4]
; 02BD6: e90afe
    jmp near 0x29e3
; 02BD9: e928f7
    jmp near 0x2304
; 02BDC: be4014
    mov si, 0x1440
; 02BDF: 8e06f05f
    mov es, word [0x5ff0]
; 02BE3: b07e
    mov al, 0x7e
; 02BE5: ff1e2c44
    call far [0x442c]
; 02BE9: b82200
    mov ax, 0x22
; 02BEC: e8b86a
    call 0x96a7
; 02BEF: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 02BF1: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 02BF3: ba2c00
    mov dx, 0x2c
; 02BF6: e99b6b
    jmp near 0x9794
f_017E_29F9:
; 02BF9: e8691a
    call 0x4665
; 02BFC: c70677530000
    mov word [0x5377], 0
; 02C02: e89526
    call 0x529a
; 02C05: e88e6d
    call 0x9996
; 02C08: b8ffff
    mov ax, 0xffff
; 02C0B: 38060600
    cmp byte [6], al
; 02C0F: 7408
    je short 0x2c19
; 02C11: 8b160200
    mov dx, word [2]
; 02C15: e8d006
    call 0x32e8
; 02C18: ac
    lodsb
; 02C19: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 02C1B: 7803
    js short 0x2c20
; 02C1D: e9d101
    jmp near 0x2df1
; 02C20: 800ee65301
    or byte [0x53e6], 1
; 02C25: f606d21103
    test byte [0x11d2], 3
; 02C2A: 7532
    jne short 0x2c5e
f_017E_2A2C:
; 02C2C: 1e
    push ds
; 02C2D: 07
    pop es
; 02C2E: bf5b18
    mov di, 0x185b
; 02C31: b98403
    mov cx, 0x384
; 02C34: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 02C36: f3ab
    rep stosw
; 02C38: c606c11f14
    mov byte [0x1fc1], 0x14
; 02C3D: c606d01100
    mov byte [0x11d0], 0
; 02C42: e82f00
    call 0x2c74
; 02C45: e8231a
    call 0x466b
f_017E_2A48:
; 02C48: e8181b
    call 0x4763
; 02C4B: b82400
    mov ax, 0x24
; 02C4E: e8566a
    call 0x96a7
; 02C51: c70616c40000
    mov word [0xc416], 0
; 02C57: 8e06ec5f
    mov es, word [0x5fec]
; 02C5B: e9d51c
    jmp near 0x4933
; 02C5E: e81300
    call 0x2c74
; 02C61: e8126d
    call 0x9976
; 02C64: e8e1ff
    call 0x2c48
; 02C67: 803e773900
    cmp byte [0x3977], 0
; 02C6C: 7534
    jne short 0x2ca2
; 02C6E: e8ad16
    call 0x431e
; 02C71: e97117
    jmp near 0x43e5
f_017E_2A74:
; 02C74: e88f1c
    call 0x4906
; 02C77: e82900
    call 0x2ca3
; 02C7A: 8e06ec5f
    mov es, word [0x5fec]
; 02C7E: bef666
    mov si, 0x66f6
; 02C81: c7040000
    mov word [si], 0
; 02C85: a1bd1f
    mov ax, word [0x1fbd]
; 02C88: 894402
    mov word [si + 2], ax
; 02C8B: c744044001
    mov word [si + 4], 0x140
; 02C90: c744069800
    mov word [si + 6], 0x98
; 02C95: b0bf
    mov al, 0xbf
; 02C97: ff1e2c44
    call far [0x442c]
; 02C9B: bf5b18
    mov di, 0x185b
; 02C9E: 893ec21f
    mov word [0x1fc2], di
; 02CA2: c3
    ret
f_017E_2AA3:
; 02CA3: c606d71101
    mov byte [0x11d7], 1
; 02CA8: e8d400
    call 0x2d7f
; 02CAB: 803ee15100
    cmp byte [0x51e1], 0
; 02CB0: 7413
    je short 0x2cc5
; 02CB2: 381ee051
    cmp byte [0x51e0], bl
; 02CB6: 7413
    je short 0x2ccb
; 02CB8: c606e15130
    mov byte [0x51e1], 0x30
; 02CBD: e8d400
    call 0x2d94
; 02CC0: e80801
    call 0x2dcb
; 02CC3: eb06
    jmp short 0x2ccb
; 02CC5: e8cc00
    call 0x2d94
; 02CC8: e8e000
    call 0x2dab
; 02CCB: b82800
    mov ax, 0x28
; 02CCE: e8d669
    call 0x96a7
; 02CD1: 8b160200
    mov dx, word [2]
; 02CD5: b80400
    mov ax, 4
; 02CD8: bd1e00
    mov bp, 0x1e
; 02CDB: 81fa0120
    cmp dx, 0x2001
; 02CDF: 740b
    je short 0x2cec
; 02CE1: 81fa0130
    cmp dx, 0x3001
; 02CE5: 7405
    je short 0x2cec
; 02CE7: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 02CE9: bd1400
    mov bp, 0x14
; 02CEC: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 02CEE: b90400
    mov cx, 4
; 02CF1: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 02CF3: 51
    push cx
; 02CF4: 55
    push bp
; 02CF5: 50
    push ax
; 02CF6: e8646b
    call 0x985d
; 02CF9: 58
    pop ax
; 02CFA: 83c228
    add dx, 0x28
; 02CFD: 81fa4001
    cmp dx, 0x140
; 02D01: 72f2
    jb short 0x2cf5
; 02D03: 5d
    pop bp
; 02D04: 59
    pop cx
; 02D05: 40
    inc ax
; 02D06: 03dd
    db 0x03, 0xDD    ; add bx, bp [raw: NASM encoding differs]
; 02D08: e2e7
    loop short 0x2cf1
; 02D0A: c3
    ret
; 02D0B: 803ed71100
    cmp byte [0x11d7], 0
; 02D10: 7422
    je short 0x2d34
; 02D12: e86a00
    call 0x2d7f
; 02D15: 381ee051
    cmp byte [0x51e0], bl
; 02D19: 7419
    je short 0x2d34
; 02D1B: e87600
    call 0x2d94
; 02D1E: e8aa00
    call 0x2dcb
; 02D21: b040
    mov al, 0x40
; 02D23: 8606e151
    xchg byte [0x51e1], al
; 02D27: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 02D29: 7509
    jne short 0x2d34
; 02D2B: be412b
    mov si, 0x2b41
; 02D2E: bd1000
    mov bp, 0x10
; 02D31: e95c7a
    jmp near 0xa790
; 02D34: c3
    ret
    db 0x80, 0x3E, 0xE1, 0x51, 0x00, 0x74, 0xF8, 0xE8, 0x02, 0x00, 0xEB, 0xF4    ; 02D35:

; 02D41: 803ed71100
    cmp byte [0x11d7], 0
; 02D46: 742b
    je short 0x2d73
f_017E_2B48:
; 02D48: b9f000
    mov cx, 0xf0
; 02D4B: bb8001
    mov bx, 0x180
; 02D4E: a0e151
    mov al, byte [0x51e1]
; 02D51: ff1ea044
    call far [0x44a0]
; 02D55: 803e773900
    cmp byte [0x3977], 0
; 02D5A: 7511
    jne short 0x2d6d
; 02D5C: 81c2f000
    add dx, 0xf0
; 02D60: b92d00
    mov cx, 0x2d
; 02D63: bbd002
    mov bx, 0x2d0
; 02D66: a0e151
    mov al, byte [0x51e1]
; 02D69: ff1ea044
    call far [0x44a0]
; 02D6D: fe0ee151
    dec byte [0x51e1]
; 02D71: 750b
    jne short 0x2d7e
; 02D73: c606e15100
    mov byte [0x51e1], 0
; 02D78: be412b
    mov si, 0x2b41
; 02D7B: e94c7a
    jmp near 0xa7ca
; 02D7E: c3
    ret
f_017E_2B7F:
; 02D7F: a1cf00
    mov ax, word [0xcf]
; 02D82: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 02D84: d0ec
    shr ah, 1
; 02D86: d0ec
    shr ah, 1
; 02D88: 250f1c
    and ax, 0x1c0f
; 02D8B: bb7839
    mov bx, 0x3978
; 02D8E: d7
    xlatb
; 02D8F: 02c4
    db 0x02, 0xC4    ; add al, ah [raw: NASM encoding differs]
; 02D91: 8ad8
    db 0x8A, 0xD8    ; mov bl, al [raw: NASM encoding differs]
; 02D93: c3
    ret
f_017E_2B94:
; 02D94: b82800
    mov ax, 0x28
; 02D97: a2db5f
    mov byte [0x5fdb], al
; 02D9A: e80a69
    call 0x96a7
; 02D9D: 8ac3
    db 0x8A, 0xC3    ; mov al, bl [raw: NASM encoding differs]
; 02D9F: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 02DA1: a2e051
    mov byte [0x51e0], al
; 02DA4: e8b269
    call 0x9759
; 02DA7: 8d5406
    lea dx, [si + 6]
; 02DAA: c3
    ret
f_017E_2BAB:
; 02DAB: b9f000
    mov cx, 0xf0
; 02DAE: bb8001
    mov bx, 0x180
; 02DB1: ff1e0c44
    call far [0x440c]
; 02DB5: 803e773900
    cmp byte [0x3977], 0
; 02DBA: 750e
    jne short 0x2dca
; 02DBC: 81c2f000
    add dx, 0xf0
; 02DC0: b92d00
    mov cx, 0x2d
; 02DC3: bbd002
    mov bx, 0x2d0
; 02DC6: ff1e0c44
    call far [0x440c]
; 02DCA: c3
    ret
f_017E_2BCB:
; 02DCB: b9f000
    mov cx, 0xf0
; 02DCE: bb8001
    mov bx, 0x180
; 02DD1: ff1e9c44
    call far [0x449c]
; 02DD5: 803e773900
    cmp byte [0x3977], 0
; 02DDA: 750e
    jne short 0x2dea
; 02DDC: 81c2f000
    add dx, 0xf0
; 02DE0: b92d00
    mov cx, 0x2d
; 02DE3: bbd002
    mov bx, 0x2d0
; 02DE6: ff1e9c44
    call far [0x449c]
; 02DEA: c3
    ret
f_017E_2BEB:
; 02DEB: be1894
    mov si, 0x9418
; 02DEE: e9d979
    jmp near 0xa7ca
; 02DF1: e8f700
    call 0x2eeb
; 02DF4: 8b1e0200
    mov bx, word [2]
; 02DF8: 81fb0520
    cmp bx, 0x2005
; 02DFC: 7402
    je short 0x2e00
; 02DFE: fecb
    dec bl
; 02E00: 7525
    jne short 0x2e27
; 02E02: 50
    push ax
; 02E03: a00600
    mov al, byte [6]
; 02E06: 3c20
    cmp al, 0x20
; 02E08: 740d
    je short 0x2e17
; 02E0A: 3c21
    cmp al, 0x21
; 02E0C: 7409
    je short 0x2e17
; 02E0E: 3c30
    cmp al, 0x30
; 02E10: 7405
    je short 0x2e17
; 02E12: e817fe
    call 0x2c2c
; 02E15: eb03
    jmp short 0x2e1a
; 02E17: e889fe
    call 0x2ca3
; 02E1A: 58
    pop ax
; 02E1B: 3c81
    cmp al, 0x81
; 02E1D: 7508
    jne short 0x2e27
; 02E1F: 8b3ebe10
    mov di, word [0x10be]
; 02E23: 8a05
    mov al, byte [di]
; 02E25: 0c80
    or al, 0x80
; 02E27: e82701
    call 0x2f51
; 02E2A: 803ed71100
    cmp byte [0x11d7], 0
; 02E2F: 744d
    je short 0x2e7e
; 02E31: 803e020001
    cmp byte [2], 1
; 02E36: 7545
    jne short 0x2e7d
; 02E38: 803e7b53ff
    cmp byte [0x537b], 0xff
; 02E3D: 743e
    je short 0x2e7d
; 02E3F: 8a0ef452
    mov cl, byte [0x52f4]
; 02E43: 32ed
    db 0x32, 0xED    ; xor ch, ch [raw: NASM encoding differs]
; 02E45: e336
    jcxz short 0x2e7d
; 02E47: c6067b5300
    mov byte [0x537b], 0
; 02E4C: f606e65381
    test byte [0x53e6], 0x81
; 02E51: 752a
    jne short 0x2e7d
; 02E53: b83300
    mov ax, 0x33
; 02E56: e84e68
    call 0x96a7
; 02E59: e83b00
    call 0x2e97
; 02E5C: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 02E5E: 050c00
    db 0x05, 0x0C, 0x00    ; add ax, 0xc [raw: NASM encoding differs]
; 02E61: a37753
    mov word [0x5377], ax
; 02E64: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 02E66: 050800
    db 0x05, 0x08, 0x00    ; add ax, 8 [raw: NASM encoding differs]
; 02E69: a37953
    mov word [0x5379], ax
; 02E6C: 51
    push cx
; 02E6D: 53
    push bx
; 02E6E: 52
    push dx
; 02E6F: e83900
    call 0x2eab
; 02E72: 5a
    pop dx
; 02E73: 5b
    pop bx
; 02E74: 59
    pop cx
; 02E75: 83c246
    add dx, 0x46
; 02E78: 83c30a
    add bx, 0xa
; 02E7B: e2ef
    loop short 0x2e6c
; 02E7D: c3
    ret
f_017E_2C7E:
; 02E7E: e86aff
    call 0x2deb
; 02E81: a10200
    mov ax, word [2]
; 02E84: 3c04
    cmp al, 4
; 02E86: 750e
    jne short 0x2e96
; 02E88: 80fc20
    cmp ah, 0x20
; 02E8B: 7309
    jae short 0x2e96
; 02E8D: be1894
    mov si, 0x9418
; 02E90: bd0c00
    mov bp, 0xc
; 02E93: e8fa78
    call 0xa790
; 02E96: c3
    ret
f_017E_2C97:
; 02E97: ba9500
    mov dx, 0x95
; 02E9A: bb3900
    mov bx, 0x39
; 02E9D: 803e030020
    cmp byte [3], 0x20
; 02EA2: 7206
    jb short 0x2eaa
; 02EA4: bab500
    mov dx, 0xb5
; 02EA7: bb4900
    mov bx, 0x49
; 02EAA: c3
    ret
f_017E_2CAB:
; 02EAB: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 02EAD: e8b569
    call 0x9865
; 02EB0: 83c206
    add dx, 6
; 02EB3: 83c31e
    add bx, 0x1e
; 02EB6: b80100
    mov ax, 1
; 02EB9: e8a969
    call 0x9865
; 02EBC: 83ea02
    sub dx, 2
; 02EBF: 83c314
    add bx, 0x14
; 02EC2: a07b53
    mov al, byte [0x537b]
; 02EC5: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 02EC7: 50
    push ax
; 02EC8: 2c0f
    sub al, 0xf
; 02ECA: 7302
    jae short 0x2ece
; 02ECC: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 02ECE: 3c05
    cmp al, 5
; 02ED0: 7602
    jbe short 0x2ed4
; 02ED2: b005
    mov al, 5
; 02ED4: 0402
    add al, 2
; 02ED6: e88c69
    call 0x9865
; 02ED9: 83ea55
    sub dx, 0x55
; 02EDC: 83eb35
    sub bx, 0x35
; 02EDF: 58
    pop ax
; 02EE0: 3c0e
    cmp al, 0xe
; 02EE2: 7202
    jb short 0x2ee6
; 02EE4: b00e
    mov al, 0xe
; 02EE6: 0408
    add al, 8
; 02EE8: e98269
    jmp near 0x986d
f_017E_2CEB:
; 02EEB: 50
    push ax
; 02EEC: 1e
    push ds
; 02EED: 07
    pop es
; 02EEE: b92e00
    mov cx, 0x2e
; 02EF1: b8ffff
    mov ax, 0xffff
; 02EF4: bf2154
    mov di, 0x5421
; 02EF7: f3ab
    rep stosw
; 02EF9: 58
    pop ax
; 02EFA: c3
    ret
f_017E_2CFB:
; 02EFB: 803ee65300
    cmp byte [0x53e6], 0
; 02F00: 784e
    js short 0x2f50
; 02F02: a1e253
    mov ax, word [0x53e2]
; 02F05: 3c0f
    cmp al, 0xf
; 02F07: 7504
    jne short 0x2f0d
; 02F09: 0206b253
    add al, byte [0x53b2]
; 02F0D: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 02F0F: d1e7
    shl di, 1
; 02F11: d1e7
    shl di, 1
; 02F13: 8b952154
    mov dx, word [di + 0x5421]
; 02F17: 0bd2
    db 0x0B, 0xD2    ; or dx, dx [raw: NASM encoding differs]
; 02F19: 7835
    js short 0x2f50
; 02F1B: ffb52354
    push word [di + 0x5423]
; 02F1F: 52
    push dx
; 02F20: 800ee65380
    or byte [0x53e6], 0x80
; 02F25: e8d1fc
    call 0x2bf9
; 02F28: 5a
    pop dx
; 02F29: 5b
    pop bx
; 02F2A: 81faf000
    cmp dx, 0xf0
; 02F2E: 7203
    jb short 0x2f33
; 02F30: baf000
    mov dx, 0xf0
; 02F33: 83fb71
    cmp bx, 0x71
; 02F36: 7203
    jb short 0x2f3b
; 02F38: bb7100
    mov bx, 0x71
; 02F3B: 8e06f45f
    mov es, word [0x5ff4]
; 02F3F: 1e
    push ds
; 02F40: 8e1ef05f
    mov ds, word [0x5ff0]
; 02F44: bd0600
    mov bp, 6
; 02F47: 36ff1e9844
    call far ss:[0x4498]
; 02F4C: 1f
    pop ds
; 02F4D: e9526a
    jmp near 0x99a2
; 02F50: c3
    ret
f_017E_2D51:
; 02F51: 83ec18
    sub sp, 0x18
; 02F54: 89261f54
    mov word [0x541f], sp
; 02F58: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 02F5A: 48
    dec ax
; 02F5B: 50
    push ax
; 02F5C: d1e8
    shr ax, 1
; 02F5E: d1e8
    shr ax, 1
; 02F60: d1e8
    shr ax, 1
; 02F62: d1e8
    shr ax, 1
; 02F64: 051300
    db 0x05, 0x13, 0x00    ; add ax, 0x13 [raw: NASM encoding differs]
; 02F67: e83d67
    call 0x96a7
; 02F6A: 58
    pop ax
; 02F6B: 250f00
    db 0x25, 0x0F, 0x00    ; and ax, 0xf [raw: NASM encoding differs]
; 02F6E: d1e0
    shl ax, 1
; 02F70: be7ce9
    mov si, 0xe97c
; 02F73: 03f0
    db 0x03, 0xF0    ; add si, ax [raw: NASM encoding differs]
; 02F75: 8b34
    mov si, word [si]
; 02F77: e8f301
    call 0x316d
; 02F7A: ad
    lodsw
; 02F7B: 3dffff
    db 0x3D, 0xFF, 0xFF    ; cmp ax, 0xffff [raw: NASM encoding differs]
; 02F7E: 742f
    je short 0x2faf
; 02F80: 7837
    js short 0x2fb9
; 02F82: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 02F84: d0ec
    shr ah, 1
; 02F86: 80e401
    and ah, 1
; 02F89: ac
    lodsb
; 02F8A: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 02F8C: ac
    lodsb
; 02F8D: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 02F8F: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 02F91: ac
    lodsb
; 02F92: 56
    push si
; 02F93: 2ea27f95
    mov byte cs:[0x957f], al
; 02F97: 8bc7
    db 0x8B, 0xC7    ; mov ax, di [raw: NASM encoding differs]
; 02F99: 25fffd
    and ax, 0xfdff
; 02F9C: 48
    dec ax
; 02F9D: 81e7ff01
    and di, 0x1ff
; 02FA1: 83ff01
    cmp di, 1
; 02FA4: 7503
    jne short 0x2fa9
; 02FA6: e96001
    jmp near 0x3109
; 02FA9: e8e867
    call 0x9794
; 02FAC: 5e
    pop si
; 02FAD: ebcb
    jmp short 0x2f7a
; 02FAF: 2ec6067f9500
    mov byte cs:[0x957f], 0
; 02FB5: 83c418
    add sp, 0x18
; 02FB8: c3
    ret
; 02FB9: 80fcc0
    cmp ah, 0xc0
; 02FBC: 7405
    je short 0x2fc3
; 02FBE: e81f00
    call 0x2fe0
; 02FC1: ebb7
    jmp short 0x2f7a
; 02FC3: 50
    push ax
; 02FC4: 8e06f05f
    mov es, word [0x5ff0]
; 02FC8: ad
    lodsw
; 02FC9: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 02FCB: ad
    lodsw
; 02FCC: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 02FCE: ad
    lodsw
; 02FCF: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 02FD1: ad
    lodsw
; 02FD2: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 02FD4: 58
    pop ax
; 02FD5: 56
    push si
; 02FD6: bdffff
    mov bp, 0xffff
; 02FD9: ff1e5044
    call far [0x4450]
; 02FDD: 5e
    pop si
; 02FDE: eb9a
    jmp short 0x2f7a
f_017E_2DE0:
; 02FE0: c706cb3af666
    mov word [0x3acb], 0x66f6
; 02FE6: 1e
    push ds
; 02FE7: 07
    pop es
; 02FE8: 8a44fe
    mov al, byte [si - 2]
; 02FEB: a21654
    mov byte [0x5416], al
; 02FEE: 8a44ff
    mov al, byte [si - 1]
; 02FF1: a21554
    mov byte [0x5415], al
; 02FF4: ac
    lodsb
; 02FF5: 98
    db 0x98    ; cwde [raw: NASM encoding differs]
; 02FF6: d1e0
    shl ax, 1
; 02FF8: d1e0
    shl ax, 1
; 02FFA: d1e0
    shl ax, 1
; 02FFC: d1e0
    shl ax, 1
; 02FFE: a3cd3a
    db 0xA3, 0xCD    ; mov word [0x3acd], ax [raw: NASM encoding differs]
