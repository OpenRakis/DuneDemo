; 05 tile - DUNEDEM.EXE file offsets 0x05000..0x05FFF
;
; Part of the byte-exact NASM reconstruction of dunedemo\DUNEDEM.EXE
; (SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,
; 66,404 bytes). Concatenated in asm-re\order.txt order; build.bat verifies
; the result is byte-identical to build\unpacked.exe.
;
; Tile contents: file 0x05000..0x05FFF
;   = code segment 017E offsets 0x4E00..0x5DFF
;   (1166 instruction lines, 85 db lines in the raw generated tile).
;
; Naming: function entries use the f_017E_<offset> convention from
; c-re\src\funcs.h; semantic renames are layered on as each function is
; understood. Offsets in comments are FILE offsets (the byte authority).
[bits 16]
org 0x5000


; ==========================================================================
; zero padding
; file 0x05000..0x05000 (017E:4E00..4E00) is 1 zero bytes - unused/padding region.
; ==========================================================================

    times 0x1 db 0x00    ; 05000..05000 zeros

; 05001: a34b5e
    mov word [0x5e4b], ax
; 05004: b02d
    mov al, 0x2d
; 05006: ff16f03b
    call word [0x3bf0]
; 0500A: 83064b5e42
    add word [0x5e4b], 0x42
; 0500F: b02b
    mov al, 0x2b
; 05011: ff16f03b
    call word [0x3bf0]
; 05015: e88c46
    call 0x96a4
; 05018: e8a000
    call 0x50bb
; 0501B: 83c260
    add dx, 0x60
; 0501E: 83c362
    add bx, 0x62
; 05021: b87f00
    mov ax, 0x7f
; 05024: e83648
    call 0x985d
; 05027: 83c23c
    add dx, 0x3c
; 0502A: b88000
    mov ax, 0x80
; 0502D: e86447
    call 0x9794
; 05030: c706fa3d5555
    mov word [0x3dfa], 0x5555
; 05036: 8b163420
    mov dx, word [0x2034]
; 0503A: 8b1e3620
    mov bx, word [0x2036]
; 0503E: e8d83b
    call 0x8c19
; 05041: 8bcb
    db 0x8B, 0xCB    ; mov cx, bx [raw: NASM encoding differs]
; 05043: e87500
    call 0x50bb
; 05046: 83c22c
    add dx, 0x2c
; 05049: 8bfa
    db 0x8B, 0xFA    ; mov di, dx [raw: NASM encoding differs]
; 0504B: 83c74e
    add di, 0x4e
; 0504E: 83e914
    sub cx, 0x14
; 05051: 8bc1
    db 0x8B, 0xC1    ; mov ax, cx [raw: NASM encoding differs]
; 05053: 83c304
    add bx, 4
; 05056: 3bc3
    db 0x3B, 0xC3    ; cmp ax, bx [raw: NASM encoding differs]
; 05058: 7d02
    jge short 0x505c
; 0505A: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 0505C: 83c127
    add cx, 0x27
; 0505F: 83c359
    add bx, 0x59
; 05062: 3bcb
    db 0x3B, 0xCB    ; cmp cx, bx [raw: NASM encoding differs]
; 05064: 7602
    jbe short 0x5068
; 05066: 8bcb
    db 0x8B, 0xCB    ; mov cx, bx [raw: NASM encoding differs]
; 05068: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 0506A: b0fb
    mov al, 0xfb
; 0506C: e83f4a
    call 0x9aae
; 0506F: c706fa3dffff
    mov word [0x3dfa], 0xffff
; 05075: be0553
    mov si, 0x5305
; 05078: bff65f
    mov di, 0x5ff6
; 0507B: 833d00
    cmp word [di], 0
; 0507E: 7407
    je short 0x5087
; 05080: 3935
    cmp word [di], si
; 05082: 7403
    je short 0x5087
; 05084: bff85f
    mov di, 0x5ff8
; 05087: 8935
    mov word [di], si
; 05089: bfea17
    mov di, 0x17ea
; 0508C: 833d00
    cmp word [di], 0
; 0508F: 740c
    je short 0x509d
; 05091: 87fe
    db 0x87, 0xFE    ; xchg si, di [raw: NASM encoding differs]
; 05093: b006
    mov al, 6
; 05095: e89545
    call 0x962d
; 05098: e8b307
    call 0x584e
; 0509B: eb03
    jmp short 0x50a0
; 0509D: e8bc07
    call 0x585c
; 050A0: be0553
    mov si, 0x5305
; 050A3: e8a349
    call 0x9a49
; 050A6: e8d43b
    call 0x8c7d
; 050A9: c606f251c0
    mov byte [0x51f2], 0xc0
; 050AE: be5214
    mov si, 0x1452
; 050B1: bfea51
    mov di, 0x51ea
; 050B4: e8d401
    call 0x528b
; 050B7: e8c501
    call 0x527f
; 050BA: c3
    ret
; 050BB: 8b160553
    mov dx, word [0x5305]
; 050BF: 8b1e0753
    mov bx, word [0x5307]
; 050C3: c3
    ret
; 050C4: e8b05f
    call 0xb077
; 050C7: 06
    push es
; 050C8: b83a00
    mov ax, 0x3a
; 050CB: e8d945
    call 0x96a7
; 050CE: 1e
    push ds
; 050CF: 07
    pop es
; 050D0: 8bfd
    db 0x8B, 0xFD    ; mov di, bp [raw: NASM encoding differs]
; 050D2: b092
    mov al, 0x92
; 050D4: b90001
    mov cx, 0x100
; 050D7: f3aa
    rep stosb
; 050D9: bed500
    mov si, 0xd5
; 050DC: 8bfd
    db 0x8B, 0xFD    ; mov di, bp [raw: NASM encoding differs]
; 050DE: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 050E0: 8a440a
    mov al, byte [si + 0xa]
; 050E3: a880
    test al, 0x80
; 050E5: 7518
    jne short 0x50ff
; 050E7: 8a5c11
    mov bl, byte [si + 0x11]
; 050EA: a840
    test al, 0x40
; 050EC: b093
    mov al, 0x93
; 050EE: 740d
    je short 0x50fd
; 050F0: 8a4413
    mov al, byte [si + 0x13]
; 050F3: d0e8
    shr al, 1
; 050F5: d0e8
    shr al, 1
; 050F7: d0e8
    shr al, 1
; 050F9: d0e8
    shr al, 1
; 050FB: 0450
    add al, 0x50
; 050FD: 8801
    mov byte [bx + di], al
; 050FF: 83c61d
    add si, 0x1d
; 05102: 803cff
    cmp byte [si], 0xff
; 05105: 75d9
    jne short 0x50e0
; 05107: 07
    pop es
; 05108: e87f5f
    call 0xb08a
; 0510B: c3
    ret
; 0510C: 81ec0001
    sub sp, 0x100
; 05110: 8bec
    db 0x8B, 0xEC    ; mov bp, sp [raw: NASM encoding differs]
; 05112: e8afff
    call 0x50c4
; 05115: ff1eac44
    call far [0x44ac]
; 05119: 81c40001
    add sp, 0x100
; 0511D: c3
    ret
; 0511E: f606f25140
    test byte [0x51f2], 0x40
; 05123: 741e
    je short 0x5143
; 05125: e84f5f
    call 0xb077
; 05128: 8026f251bf
    and byte [0x51f2], 0xbf
; 0512D: bff65f
    mov di, 0x5ff6
; 05130: 813d0553
    cmp word [di], 0x5305
; 05134: 7403
    je short 0x5139
; 05136: bff85f
    mov di, 0x5ff8
; 05139: 33f6
    db 0x33, 0xF6    ; xor si, si [raw: NASM encoding differs]
; 0513B: 8735
    xchg word [di], si
; 0513D: e8bb4a
    call 0x9bfb
; 05140: e8475f
    call 0xb08a
; 05143: c3
    ret
    db 0xFE, 0x06, 0xFA, 0x51, 0xE8, 0x29, 0x0C, 0xA2, 0x4B, 0x18, 0xF6, 0x16, 0xD3, 0x00, 0xE8, 0x03    ; 05144:
    db 0x00, 0xE9, 0xAF, 0x1E    ; 05154:

; 05158: e834c6
    call 0x178f
; 0515B: e8e100
    call 0x523f
; 0515E: bd8d4f
    mov bp, 0x4f8d
; 05161: a09632
    mov al, byte [0x3296]
; 05164: baffff
    mov dx, 0xffff
; 05167: e8e344
    call 0x964d
; 0516A: 803efa5100
    cmp byte [0x51fa], 0
; 0516F: 7503
    jne short 0x5174
; 05171: e82e01
    call 0x52a2
; 05174: e92ec5
    jmp near 0x16a5
; 05177: c606d300ff
    mov byte [0xd3], 0xff
; 0517C: e82545
    call 0x96a4
; 0517F: ff1e8444
    call far [0x4484]
; 05183: bd8d4f
    mov bp, 0x4f8d
; 05186: b002
    mov al, 2
; 05188: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 0518A: e9c044
    jmp near 0x964d
; 0518D: 803ef25100
    cmp byte [0x51f2], 0
; 05192: 7840
    js short 0x51d4
; 05194: e8354f
    call 0xa0cc
; 05197: e898f2
    call 0x4432
; 0519A: e8743d
    call 0x8f11
; 0519D: bed75d
    mov si, 0x5dd7
; 051A0: bd0f00
    mov bp, 0xf
; 051A3: e8ea55
    call 0xa790
; 051A6: be5214
    mov si, 0x1452
; 051A9: bfea51
    mov di, 0x51ea
; 051AC: e86656
    call 0xa815
; 051AF: e8d900
    call 0x528b
; 051B2: e8a600
    call 0x525b
; 051B5: e8b5c4
    call 0x166d
; 051B8: c606f25180
    mov byte [0x51f2], 0x80
; 051BD: e80e34
    call 0x85ce
; 051C0: c7060e3e559b
    mov word [0x3e0e], 0x9b55
; 051C6: b8d44f
    mov ax, 0x4fd4
; 051C9: a3f451
    mov word [0x51f4], ax
; 051CC: ffd0
    call ax
; 051CE: e86d53
    call 0xa53e
; 051D1: e9ed52
    jmp near 0xa4c1
; 051D4: e81044
    call 0x95e7
; 051D7: e8a500
    call 0x527f
; 051DA: b080
    mov al, 0x80
; 051DC: 8606f251
    xchg byte [0x51f2], al
; 051E0: 50
    push ax
; 051E1: e8c23a
    call 0x8ca6
; 051E4: e8bd44
    call 0x96a4
; 051E7: e85d02
    call 0x5447
; 051EA: e86f06
    call 0x585c
; 051ED: e88647
    call 0x9976
; 051F0: c706c8470000
    mov word [0x47c8], 0
; 051F6: e8d409
    call 0x5bcd
; 051F9: beea51
    mov si, 0x51ea
; 051FC: e8fc49
    call 0x9bfb
; 051FF: e80d1f
    call 0x710f
; 05202: 58
    pop ax
; 05203: a2f251
    mov byte [0x51f2], al
; 05206: 2440
    and al, 0x40
; 05208: 7403
    je short 0x520d
; 0520A: e830fd
    call 0x4f3d
; 0520D: b89732
    mov ax, 0x3297
; 05210: e9d954
    jmp near 0xa6ec
; 05213: e82f15
    call 0x6745
; 05216: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 05218: a2f251
    mov byte [0x51f2], al
; 0521B: a2fa51
    mov byte [0x51fa], al
; 0521E: a3c847
    mov word [0x47c8], ax
; 05221: a30152
    mov word [0x5201], ax
; 05224: a3f65f
    mov word [0x5ff6], ax
; 05227: a3f85f
    mov word [0x5ff8], ax
; 0522A: a34b18
    mov word [0x184b], ax
; 0522D: c7060e3e479b
    mov word [0x3e0e], 0x9b47
; 05233: bed75d
    mov si, 0x5dd7
; 05236: e99155
    jmp near 0xa7ca
; 05239: e80300
    call 0x523f
; 0523C: e97f1f
    jmp near 0x71be
; 0523F: e8dce1
    call 0x341e
; 05242: 891e3220
    mov word [0x2032], bx
; 05246: d1e3
    shl bx, 1
; 05248: 7902
    jns short 0x524c
; 0524A: f7db
    neg bx
; 0524C: 8b871663
    mov ax, word [bx + 0x6316]
; 05250: d1e0
    shl ax, 1
; 05252: d1e0
    shl ax, 1
; 05254: 03d0
    db 0x03, 0xD0    ; add dx, ax [raw: NASM encoding differs]
; 05256: 89163020
    mov word [0x2030], dx
; 0525A: c3
    ret
; 0525B: beea51
    mov si, 0x51ea
; 0525E: b0fc
    mov al, 0xfc
; 05260: 8b14
    mov dx, word [si]
; 05262: 8b5c02
    mov bx, word [si + 2]
; 05265: 8b7c04
    mov di, word [si + 4]
; 05268: 8b4c06
    mov cx, word [si + 6]
; 0526B: bd0400
    mov bp, 4
; 0526E: 50
    push ax
; 0526F: 55
    push bp
; 05270: 4a
    dec dx
; 05271: 4b
    dec bx
; 05272: e83948
    call 0x9aae
; 05275: 5d
    pop bp
; 05276: 58
    pop ax
; 05277: 47
    inc di
; 05278: 41
    inc cx
; 05279: 2c02
    sub al, 2
; 0527B: 4d
    dec bp
; 0527C: 75f0
    jne short 0x526e
; 0527E: c3
    ret
; 0527F: bf5b5e
    mov di, 0x5e5b
; 05282: e80300
    call 0x5288
; 05285: bf535e
    mov di, 0x5e53
; 05288: beea51
    mov si, 0x51ea
; 0528B: 1e
    push ds
; 0528C: 07
    pop es
; 0528D: a5
    movsw
; 0528E: a5
    movsw
; 0528F: a5
    movsw
; 05290: a5
    movsw
; 05291: c3
    ret
f_017E_5092:
; 05292: be4014
    mov si, 0x1440
; 05295: bf5b5e
    mov di, 0x5e5b
; 05298: ebf1
    jmp short 0x528b
f_017E_509A:
; 0529A: be4014
    mov si, 0x1440
; 0529D: bf535e
    mov di, 0x5e53
; 052A0: ebe9
    jmp short 0x528b
; 052A2: e84b43
    call 0x95f0
; 052A5: be4118
    mov si, 0x1841
; 052A8: 8936f65f
    mov word [0x5ff6], si
; 052AC: e87b14
    call 0x672a
; 052AF: e8c44b
    call 0x9e76
; 052B2: beaf00
    mov si, 0xaf
; 052B5: e85e4b
    call 0x9e16
; 052B8: e8914b
    call 0x9e4c
; 052BB: a02400
    mov al, byte [0x24]
; 052BE: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 052C0: e8255e
    call 0xb0e8
; 052C3: 8b164118
    mov dx, word [0x1841]
; 052C7: 8b1e4318
    mov bx, word [0x1843]
; 052CB: 83c20a
    add dx, 0xa
; 052CE: 83c308
    add bx, 8
; 052D1: b9f000
    mov cx, 0xf0
; 052D4: b8af00
    mov ax, 0xaf
; 052D7: e8c04c
    call 0x9f9a
; 052DA: e90a43
    jmp near 0x95e7
; 052DD: 813ef65f4118
    cmp word [0x5ff6], 0x1841
; 052E3: 750f
    jne short 0x52f4
; 052E5: e88f5d
    call 0xb077
; 052E8: 33f6
    db 0x33, 0xF6    ; xor si, si [raw: NASM encoding differs]
; 052EA: 8736f65f
    xchg word [0x5ff6], si
; 052EE: e80a49
    call 0x9bfb
; 052F1: e8965d
    call 0xb08a
; 052F4: c3
    ret
    db 0x81, 0x3E, 0xF6, 0x5F, 0x41, 0x18, 0x75, 0xF7, 0xA1, 0xBF, 0x54, 0x2B, 0x06, 0x23, 0x60, 0x3D    ; 052F5: ".>._A.u...T+.#`="
    db 0xE8, 0x03, 0x72, 0xEB, 0xE8, 0x14, 0x56, 0xE8, 0xCE, 0xFF, 0xE9, 0x26, 0x56, 0xE8, 0xC8, 0xFF    ; 05305:
    db 0xE8, 0x8C, 0x43, 0x8B, 0x3E, 0xF6, 0x5F, 0x0B, 0xFF, 0x74, 0x08, 0xE8, 0x8A, 0x51, 0x73, 0x03    ; 05315:
    db 0xE9, 0x60, 0x17, 0x8B, 0x3E, 0xF8, 0x5F, 0x0B, 0xFF, 0x74, 0x08, 0xE8, 0x7A, 0x51, 0x73, 0x03    ; 05325:
    db 0xE9, 0x7B, 0x17, 0xE8, 0x8D, 0x0A, 0x73, 0x1B, 0x89, 0x36, 0x99, 0x53, 0xE8, 0x65, 0x1D, 0x80    ; 05335:
    db 0x3E, 0x46, 0x00, 0x00, 0x75, 0x06, 0xF6, 0x44, 0x03, 0x20, 0x74, 0x37, 0xC7, 0x06, 0x99, 0x53    ; 05345: ">F..u..D. t7...S"
    db 0x00, 0x00, 0xC3, 0xB0, 0x31, 0xE8, 0x70, 0x01, 0x3D, 0x0A, 0x00, 0x73, 0x09, 0x3B, 0x3E, 0xFD    ; 05355:
    db 0x51, 0x74, 0x08, 0xE9, 0x7D, 0x02, 0xE8, 0x9D, 0x00, 0x73, 0x18, 0xE8, 0x46, 0x02, 0xE8, 0xA8    ; 05365:
    db 0xFD, 0x80, 0x3E, 0x4B, 0x18, 0x00, 0x74, 0x0B, 0xC6, 0x06, 0xAF, 0x60, 0x01, 0xE8, 0x61, 0x1D    ; 05375:
    db 0xE8, 0x22, 0x4D, 0xC3, 0x80, 0x3E, 0x26, 0x00, 0x04, 0x72, 0x5A, 0xE8, 0x11, 0x43, 0x8B, 0x36    ; 05385: "."M..>&..rZ..C.6"
    db 0x99, 0x53, 0x0B, 0xF6, 0x74, 0x4F, 0x8B, 0x44, 0x08, 0x2D, 0x60, 0x00, 0x3D, 0x03, 0x00, 0x72    ; 05395: ".S..tO.D.-`.=..r"
    db 0x24, 0xC6, 0x06, 0xF3, 0x51, 0x00, 0x51, 0x57, 0x8B, 0x14, 0x8B, 0x5C, 0x02, 0x8B, 0x74, 0x0A    ; 053A5:
    db 0xE8, 0x05, 0x0A, 0x05, 0x60, 0x00, 0xE8, 0xA3, 0x47, 0x89, 0x3E, 0x99, 0x53, 0x80, 0x4D, 0x0C    ; 053B5:
    db 0x40, 0x8B, 0xF7, 0x5F, 0x59, 0x8B, 0xD7, 0x8B, 0xD9, 0x8B, 0xFE, 0xE8, 0xDC, 0x47, 0xA0, 0xF3    ; 053C5:
    db 0x51, 0x0A, 0xC0, 0x78, 0x10, 0xFE, 0x06, 0xF3, 0x51, 0x3C, 0x14, 0x75, 0x08, 0xC6, 0x06, 0xE2    ; 053D5:
    db 0x51, 0x01, 0xE8, 0x86, 0x13, 0xC3, 0xE8, 0xB6, 0x42, 0x8B, 0x36, 0x99, 0x53, 0x0B, 0xF6, 0x74    ; 053E5:
    db 0x0E, 0x8B, 0x44, 0x08, 0x2D, 0x60, 0x00, 0x3D, 0x03, 0x00, 0x73, 0x03, 0xE8, 0xCC, 0x18, 0xC7    ; 053F5:
    db 0x06, 0x99, 0x53, 0x00, 0x00, 0xC3    ; 05405:

; 0540B: 3b16ea51
    cmp dx, word [0x51ea]
; 0540F: f5
    cmc
; 05410: 7311
    jae short 0x5423
; 05412: 3b16ee51
    cmp dx, word [0x51ee]
; 05416: 730b
    jae short 0x5423
; 05418: 3b1eec51
    cmp bx, word [0x51ec]
; 0541C: f5
    cmc
; 0541D: 7304
    jae short 0x5423
; 0541F: 3b1ef051
    cmp bx, word [0x51f0]
; 05423: c3
    ret
; 05424: 56
    push si
; 05425: 57
    push di
; 05426: 803ef25100
    cmp byte [0x51f2], 0
; 0542B: 7417
    je short 0x5444
; 0542D: f6450a80
    test byte [di + 0xa], 0x80
; 05431: 7511
    jne short 0x5444
; 05433: 8bf7
    db 0x8B, 0xF7    ; mov si, di [raw: NASM encoding differs]
; 05435: e8ed03
    call 0x5825
; 05438: 720a
    jb short 0x5444
; 0543A: e8e354
    call 0xa920
; 0543D: ff16f451
    call word [0x51f4]
; 05441: e8f454
    call 0xa938
; 05444: 5f
    pop di
; 05445: 5e
    pop si
; 05446: c3
    ret
; 05447: a0f251
    mov al, byte [0x51f2]
; 0544A: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 0544C: 7905
    jns short 0x5453
; 0544E: 50
    push ax
; 0544F: e82c04
    call 0x587e
; 05452: 58
    pop ax
; 05453: bf0152
    mov di, 0x5201
; 05456: 2440
    and al, 0x40
; 05458: 7410
    je short 0x546a
; 0545A: 83ef06
    sub di, 6
; 0545D: 83c706
    add di, 6
; 05460: 833d00
    cmp word [di], 0
; 05463: 7405
    je short 0x546a
; 05465: 844505
    test byte [di + 5], al
; 05468: 74f3
    je short 0x545d
; 0546A: bed500
    mov si, 0xd5
; 0546D: 833cff
    cmp word [si], -1
; 05470: 742b
    je short 0x549d
; 05472: f6440a80
    test byte [si + 0xa], 0x80
; 05476: 7520
    jne short 0x5498
; 05478: e8aa03
    call 0x5825
; 0547B: 721b
    jb short 0x5498
; 0547D: 8935
    mov word [di], si
; 0547F: 895502
    mov word [di + 2], dx
; 05482: 8a3ef251
    mov bh, byte [0x51f2]
; 05486: 895d04
    mov word [di + 4], bx
; 05489: 32ff
    db 0x32, 0xFF    ; xor bh, bh [raw: NASM encoding differs]
; 0548B: e81400
    call 0x54a2
; 0548E: 56
    push si
; 0548F: 57
    push di
; 05490: e81244
    call 0x98a5
; 05493: 5f
    pop di
; 05494: 5e
    pop si
; 05495: 83c706
    add di, 6
; 05498: 83c61d
    add si, 0x1d
; 0549B: ebd0
    jmp short 0x546d
; 0549D: c7050000
    mov word [di], 0
; 054A1: c3
    ret
; 054A2: b83900
    mov ax, 0x39
; 054A5: f606f25180
    test byte [0x51f2], 0x80
; 054AA: 7403
    je short 0x54af
; 054AC: b87a00
    mov ax, 0x7a
f_017E_52AF:
; 054AF: 8a4c08
    mov cl, byte [si + 8]
; 054B2: 80f920
    cmp cl, 0x20
; 054B5: 7213
    jb short 0x54ca
; 054B7: 40
    inc ax
; 054B8: 80f921
    cmp cl, 0x21
; 054BB: 720d
    jb short 0x54ca
; 054BD: 40
    inc ax
; 054BE: 80f928
    cmp cl, 0x28
; 054C1: 7207
    jb short 0x54ca
; 054C3: 40
    inc ax
; 054C4: 80f930
    cmp cl, 0x30
; 054C7: 7201
    jb short 0x54ca
; 054C9: 40
    inc ax
; 054CA: c3
    ret
    db 0xB0, 0x20    ; 054CB: ". "

; 054CD: 56
    push si
; 054CE: 8bec
    db 0x8B, 0xEC    ; mov bp, sp [raw: NASM encoding differs]
; 054D0: 83ec08
    sub sp, 8
; 054D3: c746f8ffff
    mov word [bp - 8], 0xffff
; 054D8: 8956fa
    mov word [bp - 6], dx
; 054DB: 895efc
    mov word [bp - 4], bx
; 054DE: c746fe0000
    mov word [bp - 2], 0
; 054E3: befb51
    mov si, 0x51fb
; 054E6: 83c606
    add si, 6
; 054E9: 8b3c
    mov di, word [si]
; 054EB: 0bff
    db 0x0B, 0xFF    ; or di, di [raw: NASM encoding differs]
; 054ED: 7430
    je short 0x551f
; 054EF: 384508
    cmp byte [di + 8], al
; 054F2: 73f2
    jae short 0x54e6
; 054F4: 8b5c04
    mov bx, word [si + 4]
; 054F7: 3a3ef251
    cmp bh, byte [0x51f2]
; 054FB: 75e9
    jne short 0x54e6
; 054FD: 32ff
    db 0x32, 0xFF    ; xor bh, bh [raw: NASM encoding differs]
; 054FF: 8b5402
    mov dx, word [si + 2]
; 05502: 2b56fa
    sub dx, word [bp - 6]
; 05505: 7902
    jns short 0x5509
; 05507: f7da
    neg dx
; 05509: 2b5efc
    sub bx, word [bp - 4]
; 0550C: 7902
    jns short 0x5510
; 0550E: f7db
    neg bx
; 05510: 03d3
    db 0x03, 0xD3    ; add dx, bx [raw: NASM encoding differs]
; 05512: 3b56f8
    cmp dx, word [bp - 8]
; 05515: 73cf
    jae short 0x54e6
; 05517: 8956f8
    mov word [bp - 8], dx
; 0551A: 897efe
    mov word [bp - 2], di
; 0551D: ebc7
    jmp short 0x54e6
; 0551F: 8b7efe
    mov di, word [bp - 2]
; 05522: 8b46f8
    mov ax, word [bp - 8]
; 05525: 8b56fa
    mov dx, word [bp - 6]
; 05528: 8b5efc
    mov bx, word [bp - 4]
; 0552B: 83c408
    add sp, 8
; 0552E: 5e
    pop si
; 0552F: c3
    ret
; 05530: bdfb51
    mov bp, 0x51fb
; 05533: 83c506
    add bp, 6
; 05536: 8b4600
    mov ax, word [bp]
; 05539: 3bc7
    db 0x3B, 0xC7    ; cmp ax, di [raw: NASM encoding differs]
; 0553B: 7406
    je short 0x5543
; 0553D: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 0553F: 75f2
    jne short 0x5533
; 05541: 0bed
    db 0x0B, 0xED    ; or bp, bp [raw: NASM encoding differs]
; 05543: c3
    ret
; 05544: e8e9ff
    call 0x5530
; 05547: 75fa
    jne short 0x5543
; 05549: beb415
    mov si, 0x15b4
; 0554C: e8a202
    call 0x57f1
; 0554F: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 05551: 8a8fdb11
    mov cl, byte [bx + 0x11db]
; 05555: 32ed
    db 0x32, 0xED    ; xor ch, ch [raw: NASM encoding differs]
; 05557: 8b5602
    mov dx, word [bp + 2]
; 0555A: 8b5e04
    mov bx, word [bp + 4]
; 0555D: 0aff
    db 0x0A, 0xFF    ; or bh, bh [raw: NASM encoding differs]
; 0555F: 79e2
    jns short 0x5543
; 05561: 32ff
    db 0x32, 0xFF    ; xor bh, bh [raw: NASM encoding differs]
; 05563: 8bc1
    db 0x8B, 0xC1    ; mov ax, cx [raw: NASM encoding differs]
; 05565: d1e8
    shr ax, 1
; 05567: 2bd8
    db 0x2B, 0xD8    ; sub bx, ax [raw: NASM encoding differs]
; 05569: 83fb04
    cmp bx, 4
; 0556C: 7d03
    jge short 0x5571
; 0556E: bb0400
    mov bx, 4
; 05571: b89400
    mov ax, 0x94
; 05574: 2bc1
    db 0x2B, 0xC1    ; sub ax, cx [raw: NASM encoding differs]
; 05576: 3bd8
    db 0x3B, 0xD8    ; cmp bx, ax [raw: NASM encoding differs]
; 05578: 7c02
    jl short 0x557c
; 0557A: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 0557C: 83c20f
    add dx, 0xf
; 0557F: 81fad400
    cmp dx, 0xd4
; 05583: 7c04
    jl short 0x5589
; 05585: 81ea8000
    sub dx, 0x80
; 05589: 8914
    mov word [si], dx
; 0558B: 895c02
    mov word [si + 2], bx
; 0558E: 83c268
    add dx, 0x68
; 05591: 895404
    mov word [si + 4], dx
; 05594: 03d9
    db 0x03, 0xD9    ; add bx, cx [raw: NASM encoding differs]
; 05596: 895c06
    mov word [si + 6], bx
; 05599: 8936f65f
    mov word [0x5ff6], si
; 0559D: 8b5602
    mov dx, word [bp + 2]
; 055A0: 8b5e04
    mov bx, word [bp + 4]
; 055A3: 32ff
    db 0x32, 0xFF    ; xor bh, bh [raw: NASM encoding differs]
; 055A5: b80a00
    mov ax, 0xa
; 055A8: 2bd0
    db 0x2B, 0xD0    ; sub dx, ax [raw: NASM encoding differs]
; 055AA: 2bd8
    db 0x2B, 0xD8    ; sub bx, ax [raw: NASM encoding differs]
; 055AC: bf355e
    mov di, 0x5e35
; 055AF: 8915
    mov word [di], dx
; 055B1: 895d02
    mov word [di + 2], bx
; 055B4: b006
    mov al, 6
; 055B6: e96511
    jmp near 0x671e
; 055B9: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 055BB: 8706fd51
    xchg word [0x51fd], ax
; 055BF: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 055C1: 740d
    je short 0x55d0
; 055C3: e85d4c
    call 0xa223
; 055C6: 8a4600
    mov al, byte [bp]
; 055C9: fec0
    inc al
; 055CB: 7404
    je short 0x55d1
; 055CD: e9214b
    jmp near 0xa0f1
; 055D0: c3
    ret
; 055D1: beb415
    mov si, 0x15b4
; 055D4: c706f65f0000
    mov word [0x5ff6], 0
; 055DA: e81e46
    call 0x9bfb
; 055DD: c706fd510000
    mov word [0x51fd], 0
; 055E3: b008
    mov al, 8
; 055E5: e95211
    jmp near 0x673a
; 055E8: e833fb
    call 0x511e
; 055EB: e86311
    call 0x6751
; 055EE: 3b3ebe10
    cmp di, word [0x10be]
; 055F2: 7461
    je short 0x5655
; 055F4: 81fff200
    cmp di, 0xf2
; 055F8: 745b
    je short 0x5655
; 055FA: 803e0600ff
    cmp byte [6], 0xff
; 055FF: 7433
    je short 0x5634
; 05601: 803e090002
    cmp byte [9], 2
; 05606: 760e
    jbe short 0x5616
; 05608: 803e060020
    cmp byte [6], 0x20
; 0560D: 7346
    jae short 0x5655
; 0560F: 803e060028
    cmp byte [6], 0x28
; 05614: 733f
    jae short 0x5655
; 05616: 57
    push di
; 05617: 8b3ebe10
    mov di, word [0x10be]
; 0561B: e8fd14
    call 0x6b1b
; 0561E: 5f
    pop di
; 0561F: bde937
    mov bp, 0x37e9
; 05622: 8b4602
    mov ax, word [bp + 2]
; 05625: 80e43f
    and ah, 0x3f
; 05628: 803ef45200
    cmp byte [0x52f4], 0
; 0562D: 7518
    jne short 0x5647
; 0562F: 80cc40
    or ah, 0x40
; 05632: eb13
    jmp short 0x5647
; 05634: bdf537
    mov bp, 0x37f5
; 05637: 8b4602
    mov ax, word [bp + 2]
; 0563A: 80e43f
    and ah, 0x3f
; 0563D: f606080040
    test byte [8], 0x40
; 05642: 7503
    jne short 0x5647
; 05644: 80cc40
    or ah, 0x40
; 05647: 894602
    mov word [bp + 2], ax
; 0564A: 55
    push bp
; 0564B: e80700
    call 0x5655
; 0564E: 5d
    pop bp
; 0564F: bbd153
    mov bx, 0x53d1
; 05652: e9d24a
    jmp near 0xa127
; 05655: e8983f
    call 0x95f0
; 05658: 57
    push di
; 05659: 893efd51
    mov word [0x51fd], di
; 0565D: e8e4fe
    call 0x5544
; 05660: 5f
    pop di
; 05661: e81248
    call 0x9e76
; 05664: b10e
    mov cl, 0xe
; 05666: 8a2ebd15
    mov ch, byte [0x15bd]
; 0566A: 8b16b415
    mov dx, word [0x15b4]
; 0566E: 8b1eb615
    mov bx, word [0x15b6]
; 05672: 83c20c
    add dx, 0xc
; 05675: 83c304
    add bx, 4
; 05678: e88001
    call 0x57fb
; 0567B: b10f
    mov cl, 0xf
; 0567D: 83ea08
    sub dx, 8
; 05680: 83c309
    add bx, 9
; 05683: e87e01
    call 0x5804
; 05686: e86801
    call 0x57f1
; 05689: 3c04
    cmp al, 4
; 0568B: 7417
    je short 0x56a4
; 0568D: f606080040
    test byte [8], 0x40
; 05692: 7409
    je short 0x569d
; 05694: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 05696: 7505
    jne short 0x569d
; 05698: 50
    push ax
; 05699: e80b00
    call 0x56a7
; 0569C: 58
    pop ax
; 0569D: a801
    test al, 1
; 0569F: 7503
    jne short 0x56a4
; 056A1: e85300
    call 0x56f7
; 056A4: e9403f
    jmp near 0x95e7
; 056A7: e8d947
    call 0x9e83
; 056AA: b106
    mov cl, 6
; 056AC: 83c30a
    add bx, 0xa
; 056AF: 8b16b415
    mov dx, word [0x15b4]
; 056B3: 83c204
    add dx, 4
; 056B6: b84400
    mov ax, 0x44
; 056B9: e8de48
    call 0x9f9a
; 056BC: 8a451c
    mov al, byte [di + 0x1c]
; 056BF: be7500
    mov si, 0x75
; 056C2: bd4500
    mov bp, 0x45
; 056C5: f6450a20
    test byte [di + 0xa], 0x20
; 056C9: 741d
    je short 0x56e8
; 056CB: 51
    push cx
; 056CC: 50
    push ax
; 056CD: 56
    push si
; 056CE: e8c959
    call 0xb09a
; 056D1: 58
    pop ax
; 056D2: 59
    pop cx
; 056D3: 83c307
    add bx, 7
; 056D6: 8b16b415
    mov dx, word [0x15b4]
; 056DA: 83c204
    add dx, 4
; 056DD: 8b2eb815
    mov bp, word [0x15b8]
; 056E1: 53
    push bx
; 056E2: e83400
    call 0x5719
; 056E5: 5b
    pop bx
; 056E6: 59
    pop cx
; 056E7: c3
    ret
; 056E8: 8bc5
    db 0x8B, 0xC5    ; mov ax, bp [raw: NASM encoding differs]
; 056EA: 83c307
    add bx, 7
; 056ED: 8b16b415
    mov dx, word [0x15b4]
; 056F1: 83c20a
    add dx, 0xa
; 056F4: e9a348
    jmp near 0x9f9a
; 056F7: e87c47
    call 0x9e76
; 056FA: b10e
    mov cl, 0xe
; 056FC: 8b16b415
    mov dx, word [0x15b4]
; 05700: 83c30c
    add bx, 0xc
; 05703: 83c204
    add dx, 4
; 05706: b84600
    mov ax, 0x46
; 05709: e88e48
    call 0x9f9a
; 0570C: 83c30a
    add bx, 0xa
; 0570F: 8d7515
    lea si, [di + 0x15]
; 05712: 8b2eba15
    mov bp, word [0x15ba]
; 05716: e91813
    jmp near 0x6a31
; 05719: 81e1ff00
    and cx, 0xff
; 0571D: 7452
    je short 0x5771
; 0571F: 53
    push bx
; 05720: 57
    push di
; 05721: 50
    push ax
; 05722: 52
    push dx
; 05723: e83340
    call 0x9759
; 05726: 8bfd
    db 0x8B, 0xFD    ; mov di, bp [raw: NASM encoding differs]
; 05728: 2bfa
    db 0x2B, 0xFA    ; sub di, dx [raw: NASM encoding differs]
; 0572A: 268b2c
    mov bp, word es:[si]
; 0572D: 81e5ff0f
    and bp, 0xfff
; 05731: 83c502
    add bp, 2
; 05734: 8bc7
    db 0x8B, 0xC7    ; mov ax, di [raw: NASM encoding differs]
; 05736: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 05738: f7f1
    div cx
; 0573A: 3bc5
    db 0x3B, 0xC5    ; cmp ax, bp [raw: NASM encoding differs]
; 0573C: 7316
    jae short 0x5754
; 0573E: 2bfd
    db 0x2B, 0xFD    ; sub di, bp [raw: NASM encoding differs]
; 05740: 8bc7
    db 0x8B, 0xC7    ; mov ax, di [raw: NASM encoding differs]
; 05742: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 05744: f7f1
    div cx
; 05746: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 05748: 83fd02
    cmp bp, 2
; 0574B: 7307
    jae short 0x5754
; 0574D: bd0200
    mov bp, 2
; 05750: 8bcf
    db 0x8B, 0xCF    ; mov cx, di [raw: NASM encoding differs]
; 05752: d1e9
    shr cx, 1
; 05754: 5a
    pop dx
; 05755: 58
    pop ax
; 05756: 50
    push ax
; 05757: 53
    push bx
; 05758: 51
    push cx
; 05759: 52
    push dx
; 0575A: 55
    push bp
; 0575B: e83640
    call 0x9794
; 0575E: 5d
    pop bp
; 0575F: 5a
    pop dx
; 05760: 59
    pop cx
; 05761: 5b
    pop bx
; 05762: 58
    pop ax
; 05763: 03d5
    db 0x03, 0xD5    ; add dx, bp [raw: NASM encoding differs]
; 05765: e2ef
    loop short 0x5756
; 05767: 5f
    pop di
; 05768: 5b
    pop bx
; 05769: e8ed3f
    call 0x9759
; 0576C: 26025c02
    add bl, byte es:[si + 2]
; 05770: 43
    inc bx
; 05771: c3
    ret
; 05772: 81e1ff00
    and cx, 0xff
; 05776: 74f9
    je short 0x5771
; 05778: 53
    push bx
; 05779: 57
    push di
; 0577A: 50
    push ax
; 0577B: 52
    push dx
; 0577C: e8da3f
    call 0x9759
; 0577F: 8bfd
    db 0x8B, 0xFD    ; mov di, bp [raw: NASM encoding differs]
; 05781: 2bfb
    db 0x2B, 0xFB    ; sub di, bx [raw: NASM encoding differs]
; 05783: 268b6c02
    mov bp, word es:[si + 2]
; 05787: 81e5ff00
    and bp, 0xff
; 0578B: 83c502
    add bp, 2
; 0578E: 8bc7
    db 0x8B, 0xC7    ; mov ax, di [raw: NASM encoding differs]
; 05790: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 05792: f7f1
    div cx
; 05794: 3bc5
    db 0x3B, 0xC5    ; cmp ax, bp [raw: NASM encoding differs]
; 05796: 7316
    jae short 0x57ae
; 05798: 2bfd
    db 0x2B, 0xFD    ; sub di, bp [raw: NASM encoding differs]
; 0579A: 8bc7
    db 0x8B, 0xC7    ; mov ax, di [raw: NASM encoding differs]
; 0579C: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 0579E: f7f1
    div cx
; 057A0: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 057A2: 83fd02
    cmp bp, 2
; 057A5: 7307
    jae short 0x57ae
; 057A7: bd0200
    mov bp, 2
; 057AA: 8bcf
    db 0x8B, 0xCF    ; mov cx, di [raw: NASM encoding differs]
; 057AC: d1e9
    shr cx, 1
; 057AE: 5a
    pop dx
; 057AF: 58
    pop ax
; 057B0: 50
    push ax
; 057B1: 53
    push bx
; 057B2: 51
    push cx
; 057B3: 52
    push dx
; 057B4: 55
    push bp
; 057B5: e8dc3f
    call 0x9794
; 057B8: 5d
    pop bp
; 057B9: 5a
    pop dx
; 057BA: 59
    pop cx
; 057BB: 5b
    pop bx
; 057BC: 58
    pop ax
; 057BD: 03dd
    db 0x03, 0xDD    ; add bx, bp [raw: NASM encoding differs]
; 057BF: e2ef
    loop short 0x57b0
; 057C1: 5f
    pop di
; 057C2: 5b
    pop bx
; 057C3: e8933f
    call 0x9759
; 057C6: 268b04
    mov ax, word es:[si]
; 057C9: 80e40f
    and ah, 0xf
; 057CC: 03d0
    db 0x03, 0xD0    ; add dx, ax [raw: NASM encoding differs]
; 057CE: 42
    inc dx
; 057CF: c3
    ret
; 057D0: 53
    push bx
; 057D1: 8a5d08
    mov bl, byte [di + 8]
; 057D4: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 057D6: 80fb20
    cmp bl, 0x20
; 057D9: 7214
    jb short 0x57ef
; 057DB: 40
    inc ax
; 057DC: 80fb21
    cmp bl, 0x21
; 057DF: 720e
    jb short 0x57ef
; 057E1: 40
    inc ax
; 057E2: 80fb28
    cmp bl, 0x28
; 057E5: 7208
    jb short 0x57ef
; 057E7: 40
    inc ax
; 057E8: 80fb30
    cmp bl, 0x30
; 057EB: 7202
    jb short 0x57ef
; 057ED: 2c02
    sub al, 2
; 057EF: 5b
    pop bx
; 057F0: c3
    ret
; 057F1: f6450a10
    test byte [di + 0xa], 0x10
; 057F5: 75d9
    jne short 0x57d0
; 057F7: b80400
    mov ax, 4
; 057FA: c3
    ret
; 057FB: e8d2ff
    call 0x57d0
; 057FE: 052400
    db 0x05, 0x24, 0x00    ; add ax, 0x24 [raw: NASM encoding differs]
; 05801: e99647
    jmp near 0x9f9a
; 05804: 8a05
    mov al, byte [di]
; 05806: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 05808: 0400
    add al, 0
; 0580A: e88d47
    call 0x9f9a
; 0580D: 807d0103
    cmp byte [di + 1], 3
; 05811: b020
    mov al, 0x20
; 05813: 7202
    jb short 0x5817
; 05815: b02d
    mov al, 0x2d
; 05817: ff16f03b
    call word [0x3bf0]
; 0581B: 8a4501
    mov al, byte [di + 1]
; 0581E: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 05820: 040c
    add al, 0xc
; 05822: e97c47
    jmp near 0x9fa1
; 05825: 803ef25101
    cmp byte [0x51f2], 1
; 0582A: 7221
    jb short 0x584d
; 0582C: 8b5402
    mov dx, word [si + 2]
; 0582F: 8b5c04
    mov bx, word [si + 4]
; 05832: e8e433
    call 0x8c19
; 05835: 3b16ea51
    cmp dx, word [0x51ea]
; 05839: 7212
    jb short 0x584d
; 0583B: 3b16ee51
    cmp dx, word [0x51ee]
; 0583F: f5
    cmc
; 05840: 720b
    jb short 0x584d
; 05842: 3b1eec51
    cmp bx, word [0x51ec]
; 05846: 7205
    jb short 0x584d
; 05848: 3b1ef051
    cmp bx, word [0x51f0]
; 0584C: f5
    cmc
; 0584D: c3
    ret
; 0584E: e82305
    call 0x5d74
; 05851: 8b7404
    mov si, word [si + 4]
; 05854: e8ceff
    call 0x5825
; 05857: b83600
    mov ax, 0x36
; 0585A: eb09
    jmp short 0x5865
; 0585C: e8bfdb
    call 0x341e
; 0585F: e8d0ff
    call 0x5832
; 05862: b83600
    mov ax, 0x36
; 05865: 72e6
    jb short 0x584d
; 05867: ff360c3e
    push word [0x3e0c]
; 0586B: 50
    push ax
; 0586C: e8313e
    call 0x96a0
; 0586F: 58
    pop ax
; 05870: e8e63e
    call 0x9759
; 05873: 262a5c02
    sub bl, byte es:[si + 2]
; 05877: e8f33f
    call 0x986d
; 0587A: 58
    pop ax
; 0587B: e9293e
    jmp near 0x96a7
; 0587E: 8b163020
    mov dx, word [0x2030]
; 05882: 8b1e3220
    mov bx, word [0x2032]
; 05886: 83eb12
    sub bx, 0x12
; 05889: e80400
    call 0x5890
; 0588C: 43
    inc bx
; 0588D: 73fa
    jae short 0x5889
; 0588F: c3
    ret
; 05890: 53
    push bx
; 05891: 52
    push dx
; 05892: e89dff
    call 0x5832
; 05895: 5e
    pop si
; 05896: 59
    pop cx
; 05897: 7213
    jb short 0x58ac
; 05899: 53
    push bx
; 0589A: 51
    push cx
; 0589B: 52
    push dx
; 0589C: 56
    push si
; 0589D: e80d00
    call 0x58ad
; 058A0: 5e
    pop si
; 058A1: 5a
    pop dx
; 058A2: 59
    pop cx
; 058A3: 5b
    pop bx
; 058A4: 51
    push cx
; 058A5: 56
    push si
; 058A6: e83400
    call 0x58dd
; 058A9: 5a
    pop dx
; 058AA: 5b
    pop bx
; 058AB: f8
    clc
; 058AC: c3
    ret
; 058AD: 87d6
    db 0x87, 0xD6    ; xchg si, dx [raw: NASM encoding differs]
; 058AF: 87d9
    db 0x87, 0xD9    ; xchg cx, bx [raw: NASM encoding differs]
; 058B1: e8a932
    call 0x8b5d
; 058B4: 87d6
    db 0x87, 0xD6    ; xchg si, dx [raw: NASM encoding differs]
; 058B6: 8bd9
    db 0x8B, 0xD9    ; mov bx, cx [raw: NASM encoding differs]
; 058B8: 268b05
    mov ax, word es:[di]
; 058BB: 253030
    and ax, 0x3030
; 058BE: 3c10
    cmp al, 0x10
; 058C0: 7416
    je short 0x58d8
; 058C2: 83c204
    add dx, 4
; 058C5: 3b16ee51
    cmp dx, word [0x51ee]
; 058C9: 730c
    jae short 0x58d7
; 058CB: 47
    inc di
; 058CC: 46
    inc si
; 058CD: 3bf5
    db 0x3B, 0xF5    ; cmp si, bp [raw: NASM encoding differs]
; 058CF: 72e7
    jb short 0x58b8
; 058D1: 2bf5
    db 0x2B, 0xF5    ; sub si, bp [raw: NASM encoding differs]
; 058D3: 2bfd
    db 0x2B, 0xFD    ; sub di, bp [raw: NASM encoding differs]
; 058D5: ebe1
    jmp short 0x58b8
; 058D7: c3
    ret
; 058D8: e82f00
    call 0x590a
; 058DB: ebe5
    jmp short 0x58c2
; 058DD: 87d6
    db 0x87, 0xD6    ; xchg si, dx [raw: NASM encoding differs]
; 058DF: 87d9
    db 0x87, 0xD9    ; xchg cx, bx [raw: NASM encoding differs]
; 058E1: e87932
    call 0x8b5d
; 058E4: 87d6
    db 0x87, 0xD6    ; xchg si, dx [raw: NASM encoding differs]
; 058E6: 8bd9
    db 0x8B, 0xD9    ; mov bx, cx [raw: NASM encoding differs]
; 058E8: 268b05
    mov ax, word es:[di]
; 058EB: 253030
    and ax, 0x3030
; 058EE: 3c10
    cmp al, 0x10
; 058F0: 7413
    je short 0x5905
; 058F2: 83ea04
    sub dx, 4
; 058F5: 3b16ea51
    cmp dx, word [0x51ea]
; 058F9: 72dc
    jb short 0x58d7
; 058FB: 4f
    dec di
; 058FC: 4e
    dec si
; 058FD: 79e9
    jns short 0x58e8
; 058FF: 03f5
    db 0x03, 0xF5    ; add si, bp [raw: NASM encoding differs]
; 05901: 03fd
    db 0x03, 0xFD    ; add di, bp [raw: NASM encoding differs]
; 05903: ebe3
    jmp short 0x58e8
; 05905: e80200
    call 0x590a
; 05908: ebe8
    jmp short 0x58f2
; 0590A: 53
    push bx
; 0590B: 52
    push dx
; 0590C: 56
    push si
; 0590D: 57
    push di
; 0590E: 55
    push bp
; 0590F: 06
    push es
; 05910: 80fc10
    cmp ah, 0x10
; 05913: b87800
    mov ax, 0x78
; 05916: 7501
    jne short 0x5919
; 05918: 40
    inc ax
; 05919: 03ef
    db 0x03, 0xEF    ; add bp, di [raw: NASM encoding differs]
; 0591B: 83e703
    and di, 3
; 0591E: d1ed
    shr bp, 1
; 05920: d1ed
    shr bp, 1
; 05922: 83e503
    and bp, 3
; 05925: 03df
    db 0x03, 0xDF    ; add bx, di [raw: NASM encoding differs]
; 05927: 03d5
    db 0x03, 0xD5    ; add dx, bp [raw: NASM encoding differs]
; 05929: e8793f
    call 0x98a5
; 0592C: 07
    pop es
; 0592D: 5d
    pop bp
; 0592E: 5f
    pop di
; 0592F: 5e
    pop si
; 05930: 5a
    pop dx
; 05931: 5b
    pop bx
; 05932: c3
    ret
; 05933: 803ee75100
    cmp byte [0x51e7], 0
; 05938: 744b
    je short 0x5985
; 0593A: 8e06c960
    mov es, word [0x60c9]
; 0593E: bfd500
    mov di, 0xd5
; 05941: 8a450a
    mov al, byte [di + 0xa]
; 05944: a820
    test al, 0x20
; 05946: 7432
    je short 0x597a
; 05948: 8a5d1c
    mov bl, byte [di + 0x1c]
; 0594B: b7fa
    mov bh, 0xfa
; 0594D: 3adf
    db 0x3A, 0xDF    ; cmp bl, bh [raw: NASM encoding differs]
; 0594F: 7329
    jae short 0x597a
; 05951: 8b7506
    mov si, word [di + 6]
; 05954: b90300
    mov cx, 3
; 05957: 4e
    dec si
; 05958: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 0595A: 26ad
    db 0x26, 0xAD    ; lodsw [raw: NASM encoding differs]
; 0595C: 253030
    and ax, 0x3030
; 0595F: 80fc10
    cmp ah, 0x10
; 05962: 7501
    jne short 0x5965
; 05964: 42
    inc dx
; 05965: 3c10
    cmp al, 0x10
; 05967: 7501
    jne short 0x596a
; 05969: 42
    inc dx
; 0596A: e2ee
    loop short 0x595a
; 0596C: d1ea
    shr dx, 1
; 0596E: 42
    inc dx
; 0596F: 02da
    db 0x02, 0xDA    ; add bl, dl [raw: NASM encoding differs]
; 05971: 3adf
    db 0x3A, 0xDF    ; cmp bl, bh [raw: NASM encoding differs]
; 05973: 7202
    jb short 0x5977
; 05975: 8adf
    db 0x8A, 0xDF    ; mov bl, bh [raw: NASM encoding differs]
; 05977: 885d1c
    mov byte [di + 0x1c], bl
; 0597A: 83c71d
    add di, 0x1d
; 0597D: 833dff
    cmp word [di], -1
; 05980: 75bf
    jne short 0x5941
; 05982: e93701
    jmp near 0x5abc
; 05985: c3
    ret
    db 0x33, 0xC9, 0x8A, 0x4D, 0x0B, 0x2E, 0xC7, 0x06, 0x1E, 0x58, 0xA2, 0x57, 0x8B, 0x55, 0x02, 0x8B    ; 05986:
    db 0x5D, 0x04, 0x89, 0x16, 0x3B, 0x5E, 0x89, 0x1E, 0x37, 0x5E, 0xEB, 0x41, 0x03, 0x1E, 0x37, 0x5E    ; 05996: "]...;^..7^.A..7^"
    db 0x83, 0xFB, 0x5D, 0x7F, 0x37, 0x83, 0xFB, 0xA3, 0x7C, 0x32, 0x52, 0x8B, 0x16, 0x3B, 0x5E, 0xE8    ; 059A6:
    db 0xA5, 0x31, 0x58, 0x03, 0xF8, 0x03, 0xD0, 0x79, 0x06, 0x03, 0xFD, 0x03, 0xD5, 0x78, 0xFA, 0x26    ; 059B6:
    db 0x8A, 0x05, 0x8A, 0xE0, 0x80, 0xE4, 0x30, 0x80, 0xFC, 0x10, 0x74, 0x04, 0x32, 0xC4, 0x0C, 0x20    ; 059C6:
    db 0xAA, 0x42, 0x3B, 0xD5, 0x72, 0x04, 0x2B, 0xD5, 0x2B, 0xFD, 0xE2, 0xE3, 0xC3, 0x33, 0xDB, 0x8B    ; 059D6:
    db 0xD3, 0x8B, 0xFA, 0x2B, 0xD9, 0x8B, 0xF1, 0x4E, 0x8B, 0xC1, 0x33, 0xED, 0xEB, 0x03, 0x45, 0x42    ; 059E6:
    db 0x4F, 0x2B, 0xC5, 0x79, 0xF9, 0xE8, 0x22, 0x00, 0x43, 0x4E, 0x03, 0xC1, 0x78, 0x02, 0xE2, 0xEE    ; 059F6:
    db 0x45, 0x49, 0xEB, 0x05, 0x42, 0x4F, 0x2B, 0xC5, 0x45, 0xE8, 0x0E, 0x00, 0x43, 0x4E, 0x03, 0xC1    ; 05A06: "EI..BO+.E...CN.."
    db 0x72, 0x02, 0xE2, 0xF5, 0x49, 0x79, 0xED, 0xC3, 0x00, 0x00, 0x50, 0x53, 0x51, 0x52, 0x56, 0x57    ; 05A16: "r...Iy....PSQRVW"
    db 0x55, 0x8B, 0xCA, 0x2B, 0xCF, 0x41, 0x8B, 0xD7, 0x56, 0x51, 0x52, 0x2E, 0xFF, 0x16, 0x1E, 0x58    ; 05A26: "U..+.A..VQR....X"
    db 0x5A, 0x59, 0x5B, 0x2E, 0xFF, 0x16, 0x1E, 0x58, 0x5D, 0x5F, 0x5E, 0x5A, 0x59, 0x5B, 0x58, 0xC3    ; 05A36: "ZY[....X]_^ZY[X."
    db 0xC6, 0x06, 0x7E, 0x53, 0x44, 0x33, 0xC9, 0x8A, 0x4D, 0x0C, 0x2E, 0xC7, 0x06, 0x1E, 0x58, 0x69    ; 05A46: "..~SD3..M.....Xi"
    db 0x58, 0x8B, 0x55, 0x0D, 0x8B, 0x5D, 0x0F, 0x89, 0x16, 0x3B, 0x5E, 0x89, 0x1E, 0x37, 0x5E, 0xE8    ; 05A56:
    db 0x7B, 0xFF, 0xC3, 0x03, 0x1E, 0x37, 0x5E, 0x83, 0xFB, 0x56, 0x7F, 0x47, 0x83, 0xFB, 0xAA, 0x7C    ; 05A66:
    db 0x42, 0x52, 0x8B, 0x16, 0x3B, 0x5E, 0xE8, 0xDE, 0x30, 0x58, 0x03, 0xF8, 0x03, 0xD0, 0x79, 0x06    ; 05A76:
    db 0x03, 0xFD, 0x03, 0xD5, 0x78, 0xFA, 0x26, 0x8A, 0x05, 0x8A, 0xE0, 0x24, 0x30, 0x3C, 0x10, 0x8A    ; 05A86:
    db 0xC4, 0x74, 0x14, 0x25, 0xCF, 0x0E, 0x0C, 0x20, 0x80, 0xFC, 0x08, 0x73, 0x0A, 0xD0, 0x06, 0x7E    ; 05A96:
    db 0x53, 0x73, 0x04, 0x24, 0xCF, 0x0C, 0x10, 0xAA, 0x42, 0x3B, 0xD5, 0x72, 0x04, 0x2B, 0xD5, 0x2B    ; 05AA6: "Ss.$....B;.r.+.+"
    db 0xFD, 0xE2, 0xD3, 0xC3, 0x01, 0x00    ; 05AB6:

; 05ABC: 8e06c960
    mov es, word [0x60c9]
; 05AC0: 2e8b36ba58
    mov si, word cs:[0x58ba]
; 05AC5: b94600
    mov cx, 0x46
; 05AC8: d1ee
    shr si, 1
; 05ACA: 7304
    jae short 0x5ad0
; 05ACC: 81f60204
    xor si, 0x402
; 05AD0: 8bfe
    db 0x8B, 0xFE    ; mov di, si [raw: NASM encoding differs]
; 05AD2: 268a05
    mov al, byte es:[di]
; 05AD5: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 05AD7: 80e430
    and ah, 0x30
; 05ADA: 80fc10
    cmp ah, 0x10
; 05ADD: 7506
    jne short 0x5ae5
; 05ADF: 24cf
    and al, 0xcf
; 05AE1: 0c20
    or al, 0x20
; 05AE3: aa
    stosb
; 05AE4: 4f
    dec di
; 05AE5: 81c7ff07
    add di, 0x7ff
; 05AE9: 81fff9c5
    cmp di, 0xc5f9
; 05AED: 72e3
    jb short 0x5ad2
; 05AEF: e2d7
    loop short 0x5ac8
; 05AF1: 2e8936ba58
    mov word cs:[0x58ba], si
; 05AF6: c3
    ret
f_017E_58F7:
; 05AF7: 56
    push si
; 05AF8: 8a4509
    mov al, byte [di + 9]
; 05AFB: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 05AFD: 7410
    je short 0x5b0f
; 05AFF: e88602
    call 0x5d88
; 05B02: 56
    push si
; 05B03: 57
    push di
; 05B04: 55
    push bp
; 05B05: ffd5
    call bp
; 05B07: 5d
    pop bp
; 05B08: 5f
    pop di
; 05B09: 5e
    pop si
; 05B0A: 8a4401
    mov al, byte [si + 1]
; 05B0D: ebec
    jmp short 0x5afb
; 05B0F: 5e
    pop si
; 05B10: c3
    ret
; 05B11: 56
    push si
; 05B12: 8a4509
    mov al, byte [di + 9]
; 05B15: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 05B17: 7412
    je short 0x5b2b
; 05B19: e86c02
    call 0x5d88
; 05B1C: 7308
    jae short 0x5b26
; 05B1E: 56
    push si
; 05B1F: 57
    push di
; 05B20: 55
    push bp
; 05B21: ffd5
    call bp
; 05B23: 5d
    pop bp
; 05B24: 5f
    pop di
; 05B25: 5e
    pop si
; 05B26: 8a4401
    mov al, byte [si + 1]
; 05B29: ebea
    jmp short 0x5b15
; 05B2B: 5e
    pop si
; 05B2C: c3
    ret
    db 0x8A, 0x5C, 0x03, 0x80, 0xE3, 0xEF, 0x33, 0xC9, 0xBD, 0x3A, 0x59, 0xEB, 0xBD, 0x8A, 0x44, 0x03    ; 05B2D:
    db 0x24, 0xEF, 0x3A, 0xC3, 0x75, 0x08, 0x03, 0x4C, 0x0E, 0x73, 0x03, 0xB9, 0xFF, 0xFF, 0xC3, 0xF6    ; 05B3D:
    db 0x44, 0x03, 0x20, 0x75, 0x7A, 0xF6, 0x44, 0x11, 0x80, 0x75, 0x74, 0xFE, 0x0E, 0x24, 0x00, 0x80    ; 05B4D: "D. uz.D..ut..$.."
    db 0x4C, 0x03, 0x20, 0xA1, 0xCF, 0x00, 0x89, 0x44, 0x0A, 0xC3, 0xE8, 0xD2, 0x13, 0x56, 0xE8, 0x2B    ; 05B5D:
    db 0x02, 0x75, 0x03, 0xE8, 0x65, 0x3F, 0x5E, 0xC7, 0x44, 0x04, 0x2B, 0x0F, 0xC6, 0x44, 0x03, 0xA0    ; 05B6D:
    db 0xC3, 0xF6, 0x44, 0x03, 0x80, 0x74, 0x48, 0xF6, 0x44, 0x11, 0x80, 0x75, 0x42, 0xFE, 0x06, 0x24    ; 05B7D:
    db 0x00, 0xA0, 0x24, 0x00, 0x3A, 0x06, 0x7E, 0x11, 0x72, 0x05, 0xB0, 0x4C, 0xE8, 0xE5, 0xB8, 0x80    ; 05B8D:
    db 0x3E, 0x25, 0x00, 0xC6, 0x73, 0x08, 0xFE, 0x06, 0x25, 0x00, 0xFE, 0x06, 0x25, 0x00, 0xC6, 0x44    ; 05B9D:
    db 0x03, 0x00, 0x56, 0xB1, 0x02, 0xE8, 0xD0, 0x03, 0x5E, 0xE8, 0x03, 0xBD, 0x88, 0x44, 0x10, 0x8B    ; 05BAD:
    db 0x7C, 0x04, 0x80, 0x7D, 0x0B, 0x00, 0x75, 0x07, 0xC6, 0x45, 0x0B, 0x02, 0xE8, 0xBA, 0xFD, 0xC3    ; 05BBD:

; 05BCD: bd0152
    mov bp, 0x5201
; 05BD0: 8b7e00
    mov di, word [bp]
; 05BD3: 0bff
    db 0x0B, 0xFF    ; or di, di [raw: NASM encoding differs]
; 05BD5: 7418
    je short 0x5bef
; 05BD7: 8a4509
    mov al, byte [di + 9]
; 05BDA: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 05BDC: 740c
    je short 0x5bea
; 05BDE: 55
    push bp
; 05BDF: e82c00
    call 0x5c0e
; 05BE2: 5d
    pop bp
; 05BE3: 8a4401
    mov al, byte [si + 1]
; 05BE6: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 05BE8: 75f4
    jne short 0x5bde
; 05BEA: 83c506
    add bp, 6
; 05BED: ebe1
    jmp short 0x5bd0
; 05BEF: be1908
    mov si, 0x819
; 05BF2: 83c61b
    add si, 0x1b
; 05BF5: 803c00
    cmp byte [si], 0
; 05BF8: 7413
    je short 0x5c0d
; 05BFA: f6441110
    test byte [si + 0x11], 0x10
; 05BFE: 75f2
    jne short 0x5bf2
; 05C00: f6440340
    test byte [si + 3], 0x40
; 05C04: 74ec
    je short 0x5bf2
; 05C06: 8a04
    mov al, byte [si]
; 05C08: e80300
    call 0x5c0e
; 05C0B: ebe5
    jmp short 0x5bf2
; 05C0D: c3
    ret
; 05C0E: e87701
    call 0x5d88
; 05C11: e8f600
    call 0x5d0a
; 05C14: 720e
    jb short 0x5c24
; 05C16: e80e00
    call 0x5c27
; 05C19: 83fd01
    cmp bp, 1
; 05C1C: 7206
    jb short 0x5c24
; 05C1E: 56
    push si
; 05C1F: e8fb3e
    call 0x9b1d
; 05C22: 5e
    pop si
; 05C23: f8
    clc
; 05C24: c3
    ret
    db 0xF9, 0xC3    ; 05C25:

; 05C27: f6441110
    test byte [si + 0x11], 0x10
; 05C2B: 7519
    jne short 0x5c46
; 05C2D: 8a4403
    mov al, byte [si + 3]
; 05C30: f6441180
    test byte [si + 0x11], 0x80
; 05C34: 7513
    jne short 0x5c49
; 05C36: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 05C38: 790f
    jns short 0x5c49
; 05C3A: 8b6c04
    mov bp, word [si + 4]
; 05C3D: f6460a10
    test byte [bp + 0xa], 0x10
; 05C41: bd2817
    mov bp, 0x1728
; 05C44: 7502
    jne short 0x5c48
; 05C46: 33ed
    db 0x33, 0xED    ; xor bp, bp [raw: NASM encoding differs]
; 05C48: c3
    ret
; 05C49: a840
    test al, 0x40
; 05C4B: 7403
    je short 0x5c50
; 05C4D: eb74
    jmp short 0x5cc3
; 05C4F: 90
    nop
; 05C50: a810
    test al, 0x10
; 05C52: 7428
    je short 0x5c7c
; 05C54: 250f00
    db 0x25, 0x0F, 0x00    ; and ax, 0xf [raw: NASM encoding differs]
; 05C57: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 05C59: d1e5
    shl bp, 1
; 05C5B: 8baefe15
    mov bp, word [bp + 0x15fe]
; 05C5F: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 05C61: 7518
    jne short 0x5c7b
; 05C63: 8a4419
    mov al, byte [si + 0x19]
; 05C66: 24c0
    and al, 0xc0
; 05C68: 7411
    je short 0x5c7b
; 05C6A: bd1c17
    mov bp, 0x171c
; 05C6D: 3c80
    cmp al, 0x80
; 05C6F: 740a
    je short 0x5c7b
; 05C71: bd2017
    mov bp, 0x1720
; 05C74: 3c40
    cmp al, 0x40
; 05C76: 7403
    je short 0x5c7b
; 05C78: bd2417
    mov bp, 0x1724
; 05C7B: c3
    ret
; 05C7C: 250f00
    db 0x25, 0x0F, 0x00    ; and ax, 0xf [raw: NASM encoding differs]
; 05C7F: 7425
    je short 0x5ca6
; 05C81: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 05C83: d1e5
    shl bp, 1
; 05C85: 8baea716
    mov bp, word [bp + 0x16a7]
; 05C89: 81fd6516
    cmp bp, 0x1665
; 05C8D: 7516
    jne short 0x5ca5
; 05C8F: 8a4402
    mov al, byte [si + 2]
; 05C92: 3c04
    cmp al, 4
; 05C94: 720f
    jb short 0x5ca5
; 05C96: bd6f16
    mov bp, 0x166f
; 05C99: 740a
    je short 0x5ca5
; 05C9B: bd7916
    mov bp, 0x1679
; 05C9E: 3c05
    cmp al, 5
; 05CA0: 7403
    je short 0x5ca5
; 05CA2: bd8316
    mov bp, 0x1683
; 05CA5: c3
    ret
; 05CA6: f64419c0
    test byte [si + 0x19], 0xc0
; 05CAA: 74d5
    je short 0x5c81
; 05CAC: 8a4419
    mov al, byte [si + 0x19]
; 05CAF: 24c0
    and al, 0xc0
; 05CB1: bdc516
    mov bp, 0x16c5
; 05CB4: 3c80
    cmp al, 0x80
; 05CB6: 740a
    je short 0x5cc2
; 05CB8: bdd216
    mov bp, 0x16d2
; 05CBB: 3c40
    cmp al, 0x40
; 05CBD: 7403
    je short 0x5cc2
; 05CBF: bd0f17
    mov bp, 0x170f
; 05CC2: c3
    ret
; 05CC3: 53
    push bx
; 05CC4: 52
    push dx
; 05CC5: 57
    push di
; 05CC6: 8b7c04
    mov di, word [si + 4]
; 05CC9: 8b4502
    mov ax, word [di + 2]
; 05CCC: 8b5d04
    mov bx, word [di + 4]
; 05CCF: 2b4406
    sub ax, word [si + 6]
; 05CD2: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 05CD4: 98
    db 0x98    ; cwde [raw: NASM encoding differs]
; 05CD5: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 05CD7: 8bfa
    db 0x8B, 0xFA    ; mov di, dx [raw: NASM encoding differs]
; 05CD9: 7902
    jns short 0x5cdd
; 05CDB: f7df
    neg di
; 05CDD: 2b5c08
    sub bx, word [si + 8]
; 05CE0: 8bcb
    db 0x8B, 0xCB    ; mov cx, bx [raw: NASM encoding differs]
; 05CE2: 7902
    jns short 0x5ce6
; 05CE4: f7d9
    neg cx
; 05CE6: bd0200
    mov bp, 2
; 05CE9: 3bf9
    db 0x3B, 0xF9    ; cmp di, cx [raw: NASM encoding differs]
; 05CEB: 7203
    jb short 0x5cf0
; 05CED: 4d
    dec bp
; 05CEE: 87d3
    db 0x87, 0xD3    ; xchg bx, dx [raw: NASM encoding differs]
; 05CF0: 0bdb
    db 0x0B, 0xDB    ; or bx, bx [raw: NASM encoding differs]
; 05CF2: 7903
    jns short 0x5cf7
; 05CF4: 83f502
    xor bp, 2
; 05CF7: e8c300
    call 0x5dbd
; 05CFA: d1e0
    shl ax, 1
; 05CFC: d1e0
    shl ax, 1
; 05CFE: 03e8
    db 0x03, 0xE8    ; add bp, ax [raw: NASM encoding differs]
; 05D00: d1e5
    shl bp, 1
; 05D02: 8baec817
    mov bp, word [bp + 0x17c8]
; 05D06: 5f
    pop di
; 05D07: 5a
    pop dx
; 05D08: 5b
    pop bx
; 05D09: c3
    ret
; 05D0A: 803ef25180
    cmp byte [0x51f2], 0x80
; 05D0F: 722b
    jb short 0x5d3c
; 05D11: f6440340
    test byte [si + 3], 0x40
; 05D15: 7526
    jne short 0x5d3d
; 05D17: 8a5c02
    mov bl, byte [si + 2]
; 05D1A: 4b
    dec bx
; 05D1B: 83e30f
    and bx, 0xf
; 05D1E: 03db
    db 0x03, 0xDB    ; add bx, bx [raw: NASM encoding differs]
; 05D20: 8a87be15
    mov al, byte [bx + 0x15be]
; 05D24: 98
    db 0x98    ; cwde [raw: NASM encoding differs]
; 05D25: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 05D27: 8a87bf15
    mov al, byte [bx + 0x15bf]
; 05D2B: 98
    db 0x98    ; cwde [raw: NASM encoding differs]
; 05D2C: 035602
    add dx, word [bp + 2]
; 05D2F: 8b5e04
    mov bx, word [bp + 4]
; 05D32: 80ff80
    cmp bh, 0x80
; 05D35: 7205
    jb short 0x5d3c
; 05D37: 32ff
    db 0x32, 0xFF    ; xor bh, bh [raw: NASM encoding differs]
; 05D39: 03d8
    db 0x03, 0xD8    ; add bx, ax [raw: NASM encoding differs]
; 05D3B: f8
    clc
; 05D3C: c3
    ret
; 05D3D: 8b5406
    mov dx, word [si + 6]
; 05D40: 8b5c08
    mov bx, word [si + 8]
; 05D43: e8d32e
    call 0x8c19
; 05D46: 83faf0
    cmp dx, -0x10
; 05D49: 7e13
    jle short 0x5d5e
; 05D4B: 83fbf0
    cmp bx, -0x10
; 05D4E: 7e0e
    jle short 0x5d5e
; 05D50: 81fa4801
    cmp dx, 0x148
; 05D54: 7d08
    jge short 0x5d5e
; 05D56: 81fba000
    cmp bx, 0xa0
; 05D5A: 7d02
    jge short 0x5d5e
; 05D5C: f8
    clc
; 05D5D: c3
    ret
; 05D5E: f9
    stc
; 05D5F: c3
    ret
    db 0xBD, 0x66, 0x5B, 0xE9, 0x91, 0xFD, 0xF6, 0x44, 0x11, 0x10, 0x74, 0x07, 0x80, 0x64, 0x11, 0xEF    ; 05D60:
    db 0xE9, 0x2C, 0x11, 0xC3    ; 05D70:

; 05D74: a04b18
    mov al, byte [0x184b]
; 05D77: 803ef25180
    cmp byte [0x51f2], 0x80
; 05D7C: 730a
    jae short 0x5d88
; 05D7E: 8b369f53
    mov si, word [0x539f]
; 05D82: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 05D84: 8a04
    mov al, byte [si]
; 05D86: eb0c
    jmp short 0x5d94
f_017E_5B88:
; 05D88: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 05D8A: fec8
    dec al
; 05D8C: b41b
    mov ah, 0x1b
; 05D8E: f6e4
    mul ah
; 05D90: 053408
    add ax, 0x834
; 05D93: 96
    xchg si, ax
; 05D94: 807c0380
    cmp byte [si + 3], 0x80
; 05D98: c3
    ret
; 05D99: 803ef25100
    cmp byte [0x51f2], 0
; 05D9E: bfb947
    mov di, 0x47b9
; 05DA1: 7917
    jns short 0x5dba
; 05DA3: 8b0ec847
    mov cx, word [0x47c8]
; 05DA7: e311
    jcxz short 0x5dba
; 05DA9: 83c711
    add di, 0x11
; 05DAC: 39750a
    cmp word [di + 0xa], si
; 05DAF: e0f8
    loopne short 0x5da9
; 05DB1: 7506
    jne short 0x5db9
; 05DB3: f6450c40
    test byte [di + 0xc], 0x40
; 05DB7: 75ee
    jne short 0x5da7
; 05DB9: c3
    ret
; 05DBA: 0bff
    db 0x0B, 0xFF    ; or di, di [raw: NASM encoding differs]
; 05DBC: c3
    ret
; 05DBD: 8a4403
    mov al, byte [si + 3]
; 05DC0: 250f00
    db 0x25, 0x0F, 0x00    ; and ax, 0xf [raw: NASM encoding differs]
; 05DC3: d1e8
    shr ax, 1
; 05DC5: d1e8
    shr ax, 1
; 05DC7: c3
    ret
    db 0xBE, 0xC8, 0x47, 0xAD, 0x8B, 0xC8, 0xE3, 0x24, 0xB0, 0x11, 0xF6, 0xE1, 0x03, 0xF0, 0x83, 0xEE    ; 05DC8:
    db 0x11, 0x39, 0x14, 0x7D, 0x15, 0x39, 0x5C, 0x02, 0x7D, 0x10, 0x3B, 0x54, 0x04, 0x7D, 0x0B, 0xF6    ; 05DD8: ".9.}.9\.}.;T.}.."
    db 0x44, 0x0C, 0x40, 0x75, 0x05, 0x3B, 0x5C, 0x06, 0x7C, 0x04, 0xE2, 0xE2, 0xF8, 0xC3, 0x8B, 0x7C    ; 05DE8:
    db 0x0A, 0x80, 0x7D, 0x03, 0x80, 0xC3, 0xE8, 0x98, 0xFF, 0x75, 0x1B, 0x8B, 0x7C, 0x04, 0xE8, 0x27    ; 05DF8:
    db 0xF7, 0x75, 0x13, 0xE8, 0xFC, 0xFE, 0x72, 0x0E, 0xBD, 0xF4, 0x17, 0xE8, 0x07, 0x3D, 0x80, 0x4D    ; 05E08:
    db 0x0C, 0x40, 0x89, 0x3E, 0x95, 0x53, 0xC3, 0x57, 0x33, 0xFF, 0x87, 0x3E, 0x95, 0x53, 0x0B, 0xFF    ; 05E18:
    db 0x74, 0x03, 0xE8, 0xAB, 0x3C, 0x5F, 0xC3, 0x8B, 0x36, 0x97, 0x53, 0xFF, 0x0E, 0xFF, 0x51, 0x74    ; 05E28:
    db 0x07, 0x80, 0x74, 0x0C, 0x80, 0xE9, 0xBB, 0x3D, 0x8B, 0xFE, 0xE8, 0x93, 0x3C, 0xBE, 0x2F, 0x5C    ; 05E38:
    db 0xE9, 0x7F, 0x49, 0x83, 0x3E, 0xFF, 0x51, 0x00, 0x74, 0x12, 0x89, 0x36, 0x9B, 0x53, 0xE8, 0xD6    ; 05E48:
    db 0xFF, 0x83, 0x3E, 0xFF, 0x51, 0x00, 0x75, 0xF6, 0x8B, 0x36, 0x9B, 0x53, 0x89, 0x36, 0x97, 0x53    ; 05E58:
    db 0xC7, 0x06, 0xFF, 0x51, 0x1E, 0x00, 0xBE, 0x2F, 0x5C, 0xBD, 0x0A, 0x00, 0xE9, 0x19, 0x49, 0xE8    ; 05E68:
    db 0xFA, 0xFE, 0xBD, 0x59, 0x38, 0x80, 0x7C, 0x03, 0x02, 0x74, 0x47, 0xE8, 0x37, 0xFF, 0xBD, 0x6D    ; 05E78:
    db 0x38, 0x3D, 0x01, 0x00, 0x72, 0x14, 0xBD, 0xB1, 0x38, 0x75, 0x0F, 0xBD, 0x81, 0x38, 0x8A, 0x44    ; 05E88:
    db 0x03, 0x24, 0x0F, 0x3C, 0x05, 0x75, 0x03, 0xBD, 0x99, 0x38, 0x81, 0x66, 0x02, 0xFF, 0xBF, 0x80    ; 05E98:
    db 0x3E, 0x26, 0x00, 0x10, 0x73, 0x05, 0x81, 0x4E, 0x02, 0x00, 0x40, 0x8B, 0x46, 0x0E, 0x3C, 0x4F    ; 05EA8: ">&..s..N..@.F.<O"
    db 0x75, 0x0D, 0x25, 0xFF, 0xBF, 0xF6, 0x06, 0x08, 0x00, 0x20, 0x75, 0x03, 0x0D, 0x00, 0x40, 0x89    ; 05EB8:
    db 0x46, 0x0E, 0xBB, 0x1C, 0x12, 0xE9, 0x57, 0x42, 0xB0, 0x01, 0xEB, 0x06, 0xB0, 0x02, 0xEB, 0x02    ; 05EC8:
    db 0xB0, 0x03, 0x50, 0xE8, 0x96, 0xFE, 0x58, 0x8A, 0x4C, 0x03, 0x80, 0xE1, 0x0C, 0x0A, 0xC8, 0xE8    ; 05ED8:
    db 0x9B, 0x00, 0xE8, 0xFB, 0x08, 0xE8, 0x01, 0x42, 0xE9, 0xB1, 0x37, 0xB0, 0x01, 0xE8, 0xE2, 0xFF    ; 05EE8:
    db 0xC6, 0x06, 0xE2, 0x51, 0x01, 0xE8, 0x74, 0xFE, 0x80, 0x64, 0x11, 0x9F, 0x8B, 0x7C, 0x04, 0xE8    ; 05EF8:
    db 0x5C, 0xC8, 0x8B, 0x3E, 0xCA, 0x00, 0xE8, 0x46, 0x0E, 0x75, 0x6C, 0xE8, 0xDD, 0x11, 0xC7, 0x06    ; 05F08:
    db 0x99, 0x53, 0x00, 0x00, 0xE9, 0xA3, 0x0F, 0xE8, 0xD1, 0x11, 0xC7, 0x06, 0x99, 0x53, 0x00, 0x00    ; 05F18:
    db 0xEB, 0x55, 0x90, 0xE8, 0x46, 0xFE, 0x32, 0xC9, 0x80, 0x3C, 0x03, 0x75, 0x09, 0x41, 0xEB, 0x06    ; 05F28:
    db 0xB1, 0x04, 0xEB, 0x02, 0xB1, 0x08, 0xE8, 0x33, 0xFE, 0x8A, 0x44, 0x03, 0x24, 0x0F, 0x3A, 0xC1    ; 05F38:
    db 0x74, 0x25, 0xFF, 0x74, 0x03, 0x56, 0xE8, 0x34, 0x00, 0xE8, 0x61, 0x24, 0xB0, 0x0A, 0xE8, 0x6D    ; 05F48: "t%.t.V.4..a$...m"
    db 0x08, 0xE8, 0x77, 0x24, 0x5E, 0x59, 0x74, 0x12, 0x51, 0xE8, 0x21, 0x00, 0x59, 0x80, 0xF9, 0x02    ; 05F58: "..w$^Yt.Q.!.Y..."
    db 0x75, 0x05, 0x81, 0x64, 0x13, 0xFF, 0x1F, 0xE9, 0x7F, 0x41, 0xE8, 0x48, 0xFE, 0x0A, 0xC0, 0x74    ; 05F68:
    db 0xF6, 0x80, 0x64, 0x19, 0x3F, 0xEB, 0xF0    ; 05F78:

; 05F7F: 8a4c03
    mov cl, byte [si + 3]
; 05F82: 80e1fc
    and cl, 0xfc
; 05F85: 8a4403
    mov al, byte [si + 3]
; 05F88: 240f
    and al, 0xf
; 05F8A: 3ac1
    db 0x3A, 0xC1    ; cmp al, cl [raw: NASM encoding differs]
; 05F8C: 7448
    je short 0x5fd6
; 05F8E: 806413cf
    and byte [si + 0x13], 0xcf
; 05F92: 806403e0
    and byte [si + 3], 0xe0
; 05F96: 084c03
    or byte [si + 3], cl
; 05F99: 80f901
    cmp cl, 1
; 05F9C: 7711
    ja short 0x5faf
; 05F9E: 8b7c04
    mov di, word [si + 4]
; 05FA1: 8a450a
    mov al, byte [di + 0xa]
; 05FA4: 7202
    jb short 0x5fa8
; 05FA6: f6d0
    not al
; 05FA8: a840
    test al, 0x40
; 05FAA: 7503
    jne short 0x5faf
; 05FAC: e85502
    call 0x6204
; 05FAF: e8e20e
    call 0x6e94
; 05FB2: a1cf00
    mov ax, word [0xcf]
; 05FB5: 89440a
    mov word [si + 0xa], ax
; 05FB8: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 05FBA: 89440c
    mov word [si + 0xc], ax
; 05FBD: 89440e
    mov word [si + 0xe], ax
; 05FC0: 807c0302
    cmp byte [si + 3], 2
; 05FC4: 7410
    je short 0x5fd6
; 05FC6: e8f4fd
    call 0x5dbd
; 05FC9: 8ac8
    db 0x8A, 0xC8    ; mov cl, al [raw: NASM encoding differs]
; 05FCB: b80020
    mov ax, 0x2000
; 05FCE: d3e0
    shl ax, cl
; 05FD0: 094413
    or word [si + 0x13], ax
; 05FD3: e8e305
    call 0x65b9
; 05FD6: c3
    ret
    db 0xFE, 0x06, 0xFC, 0x51, 0xA0, 0xFC, 0x51, 0x24, 0x03, 0x74, 0x0C, 0xB9, 0x01, 0x00, 0x8B, 0x3E    ; 05FD7:
    db 0x95, 0x53, 0x0B, 0xFF, 0x75, 0x0B, 0xC3, 0xBE, 0xC8, 0x47, 0xAD, 0x8B, 0xC8, 0xE3, 0x36, 0x8B    ; 05FE7:
    db 0xFE, 0xF6, 0x45, 0x0C, 0x01, 0x74, 0x29, 0x8B, 0x75    ; 05FF7: "..E..t).u"

