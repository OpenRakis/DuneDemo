; 11 tile - DUNEDEM.EXE file offsets 0x0B000..0x0BFFF
;
; Part of the byte-exact NASM reconstruction of dunedemo\DUNEDEM.EXE
; (SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,
; 66,404 bytes). Concatenated in asm-re\order.txt order; build.bat verifies
; the result is byte-identical to build\unpacked.exe.
;
; Tile contents: file 0x0B000..0x0BFFF
;   = code segment 017E offsets 0xAE00..0xBDFF
;   (1414 instruction lines, 65 db lines in the raw generated tile).
;
; Naming: function entries use the f_017E_<offset> convention from
; c-re\src\funcs.h; semantic renames are layered on as each function is
; understood. Offsets in comments are FILE offsets (the byte authority).
[bits 16]
org 0xB000

    db 0x80, 0x3E, 0xFC, 0xAC, 0x00    ; 0B000:

; 0B005: 750c
    jne short 0xb013
; 0B007: 2efe06fcac
    inc byte cs:[0xacfc]
; 0B00C: a1bf54
    mov ax, word [0x54bf]
; 0B00F: 2ea3f3ac
    mov word cs:[0xacf3], ax
; 0B013: c3
    ret
; 0B014: 2e803efcac00
    cmp byte cs:[0xacfc], 0
; 0B01A: 783b
    js short 0xb057
; 0B01C: 7508
    jne short 0xb026
; 0B01E: 2efe06fcac
    inc byte cs:[0xacfc]
; 0B023: e8e6ff
    call 0xb00c
; 0B026: 2ea1f5ac
    mov ax, word cs:[0xacf5]
; 0B02A: 2b06bf54
    sub ax, word [0x54bf]
; 0B02E: 2e0306f3ac
    add ax, word cs:[0xacf3]
; 0B033: 3d9001
    cmp ax, 0x190
; 0B036: 7d1e
    jge short 0xb056
; 0B038: 2ea1f8ac
    mov ax, word cs:[0xacf8]
; 0B03C: 3dffff
    db 0x3D, 0xFF, 0xFF    ; cmp ax, 0xffff [raw: NASM encoding differs]
; 0B03F: 7415
    je short 0xb056
; 0B041: a31560
    mov word [0x6015], ax
; 0B044: 2ea1faac
    mov ax, word cs:[0xacfa]
; 0B048: a31760
    mov word [0x6017], ax
; 0B04B: c6061460c8
    mov byte [0x6014], 0xc8
; 0B050: 2ec606fcac80
    mov byte cs:[0xacfc], 0x80
; 0B056: c3
    ret
; 0B057: 803e146000
    cmp byte [0x6014], 0
; 0B05C: 75f8
    jne short 0xb056
; 0B05E: 2ea1f5ac
    mov ax, word cs:[0xacf5]
; 0B062: 2b06bf54
    sub ax, word [0x54bf]
; 0B066: 2e0306f3ac
    add ax, word cs:[0xacf3]
; 0B06B: 79e9
    jns short 0xb056
; 0B06D: 2ea0f7ac
    mov al, byte cs:[0xacf7]
; 0B071: a2fd5f
    mov byte [0x5ffd], al
; 0B074: e9a4fe
    jmp near 0xaf1b
f_017E_AE77:
; 0B077: 53
    push bx
; 0B078: 51
    push cx
; 0B079: 52
    push dx
; 0B07A: 56
    push si
; 0B07B: 57
    push di
; 0B07C: 55
    push bp
; 0B07D: 8bec
    db 0x8B, 0xEC    ; mov bp, sp [raw: NASM encoding differs]
; 0B07F: 87460c
    xchg word [bp + 0xc], ax
; 0B082: 50
    push ax
; 0B083: 8b460c
    mov ax, word [bp + 0xc]
; 0B086: 8b6e00
    mov bp, word [bp]
; 0B089: c3
    ret
f_017E_AE8A:
; 0B08A: 58
    pop ax
; 0B08B: 8bec
    db 0x8B, 0xEC    ; mov bp, sp [raw: NASM encoding differs]
; 0B08D: 87460c
    xchg word [bp + 0xc], ax
; 0B090: 5d
    pop bp
; 0B091: 5f
    pop di
; 0B092: 5e
    pop si
; 0B093: 5a
    pop dx
; 0B094: 59
    pop cx
; 0B095: 5b
    pop bx
; 0B096: c3
    ret
    db 0xE8, 0xC2, 0xED    ; 0B097:

; 0B09A: 51
    push cx
; 0B09B: b96400
    mov cx, 0x64
; 0B09E: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 0B0A0: f6f1
    div cl
; 0B0A2: 0430
    add al, 0x30
; 0B0A4: 3c30
    cmp al, 0x30
; 0B0A6: 7504
    jne short 0xb0ac
; 0B0A8: b020
    mov al, 0x20
; 0B0AA: fecd
    dec ch
; 0B0AC: ff16f03b
    call word [0x3bf0]
; 0B0B0: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 0B0B2: d40a
    aam 0xa
; 0B0B4: 86c4
    db 0x86, 0xC4    ; xchg ah, al [raw: NASM encoding differs]
; 0B0B6: 053030
    add ax, 0x3030
; 0B0B9: 0aed
    db 0x0A, 0xED    ; or ch, ch [raw: NASM encoding differs]
; 0B0BB: 7406
    je short 0xb0c3
; 0B0BD: 3c30
    cmp al, 0x30
; 0B0BF: 7502
    jne short 0xb0c3
; 0B0C1: b020
    mov al, 0x20
; 0B0C3: ff16f03b
    call word [0x3bf0]
; 0B0C7: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 0B0C9: ff16f03b
    call word [0x3bf0]
; 0B0CD: 59
    pop cx
; 0B0CE: c3
    ret
    db 0xD4, 0x0A, 0x86, 0xC4, 0x05, 0x30, 0x30, 0xFF, 0x16, 0xF0, 0x3B, 0x8A, 0xC4, 0xFF, 0x26, 0xF0    ; 0B0CF:
    db 0x3B    ; 0B0DF: ";"

; 0B0E0: 50
    push ax
; 0B0E1: e832ed
    call 0x9e16
; 0B0E4: e865ed
    call 0x9e4c
; 0B0E7: 58
    pop ax
; 0B0E8: 53
    push bx
; 0B0E9: 51
    push cx
; 0B0EA: b96400
    mov cx, 0x64
; 0B0ED: 8bd9
    db 0x8B, 0xD9    ; mov bx, cx [raw: NASM encoding differs]
; 0B0EF: 3de803
    cmp ax, 0x3e8
; 0B0F2: 7203
    jb short 0xb0f7
; 0B0F4: b8e703
    mov ax, 0x3e7
; 0B0F7: f6f1
    div cl
; 0B0F9: 0430
    add al, 0x30
; 0B0FB: 3c30
    cmp al, 0x30
; 0B0FD: 7504
    jne short 0xb103
; 0B0FF: b020
    mov al, 0x20
; 0B101: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 0B103: 8844fd
    mov byte [si - 3], al
; 0B106: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 0B108: d40a
    aam 0xa
; 0B10A: 86c4
    db 0x86, 0xC4    ; xchg ah, al [raw: NASM encoding differs]
; 0B10C: 053030
    add ax, 0x3030
; 0B10F: 0bdb
    db 0x0B, 0xDB    ; or bx, bx [raw: NASM encoding differs]
; 0B111: 7506
    jne short 0xb119
; 0B113: 3c30
    cmp al, 0x30
; 0B115: 7502
    jne short 0xb119
; 0B117: b020
    mov al, 0x20
; 0B119: 8944fe
    mov word [si - 2], ax
; 0B11C: 59
    pop cx
; 0B11D: 5b
    pop bx
; 0B11E: c3
    ret
; 0B11F: 53
    push bx
; 0B120: 51
    push cx
; 0B121: b9e803
    mov cx, 0x3e8
; 0B124: 8bd9
    db 0x8B, 0xD9    ; mov bx, cx [raw: NASM encoding differs]
; 0B126: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 0B128: f7f1
    div cx
; 0B12A: d40a
    aam 0xa
; 0B12C: 86c4
    db 0x86, 0xC4    ; xchg ah, al [raw: NASM encoding differs]
; 0B12E: 053030
    add ax, 0x3030
; 0B131: 3c30
    cmp al, 0x30
; 0B133: 750b
    jne short 0xb140
; 0B135: b020
    mov al, 0x20
; 0B137: 80fc30
    cmp ah, 0x30
; 0B13A: 7504
    jne short 0xb140
; 0B13C: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 0B13E: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 0B140: 8944fb
    mov word [si - 5], ax
; 0B143: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 0B145: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 0B147: b96400
    mov cx, 0x64
; 0B14A: f6f1
    div cl
; 0B14C: 0430
    add al, 0x30
; 0B14E: 0bdb
    db 0x0B, 0xDB    ; or bx, bx [raw: NASM encoding differs]
; 0B150: 75b1
    jne short 0xb103
; 0B152: 43
    inc bx
; 0B153: eba6
    jmp short 0xb0fb
; 0B155: ac
    lodsb
; 0B156: e81e00
    call 0xb177
; 0B159: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 0B15B: ac
    lodsb
; 0B15C: e81800
    call 0xb177
; 0B15F: 91
    xchg cx, ax
; 0B160: bb6400
    mov bx, 0x64
; 0B163: f7e3
    mul bx
; 0B165: 03c8
    db 0x03, 0xC8    ; add cx, ax [raw: NASM encoding differs]
; 0B167: ac
    lodsb
; 0B168: e80c00
    call 0xb177
; 0B16B: 91
    xchg cx, ax
; 0B16C: bb6400
    mov bx, 0x64
; 0B16F: f7e3
    mul bx
; 0B171: 03c1
    db 0x03, 0xC1    ; add ax, cx [raw: NASM encoding differs]
; 0B173: 83d200
    adc dx, 0
; 0B176: c3
    ret
; 0B177: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 0B179: d1e0
    shl ax, 1
; 0B17B: d1e0
    shl ax, 1
; 0B17D: d1e0
    shl ax, 1
; 0B17F: d1e0
    shl ax, 1
; 0B181: d0e8
    shr al, 1
; 0B183: d0e8
    shr al, 1
; 0B185: d0e8
    shr al, 1
; 0B187: d0e8
    shr al, 1
; 0B189: d50a
    aad 0xa
; 0B18B: c3
    ret
    db 0x1E, 0x07, 0xFD, 0xAC, 0x02, 0x05, 0x27, 0xAA, 0xAC, 0x12, 0x05, 0x27, 0xAA, 0xAC, 0x12, 0x05    ; 0B18C:
    db 0x27, 0xAA, 0xFC, 0xC3    ; 0B19C:

f_017E_AFA0:
; 0B1A0: 50
    push ax
; 0B1A1: ff36bf54
    push word [0x54bf]
; 0B1A5: ffd5
    call bp
; 0B1A7: 5b
    pop bx
; 0B1A8: 5d
    pop bp
; 0B1A9: e8ddf9
    call 0xab89
; 0B1AC: 7502
    jne short 0xb1b0
; 0B1AE: f9
    stc
; 0B1AF: c3
    ret
; 0B1B0: 803e2b5500
    cmp byte [0x552b], 0
; 0B1B5: 7403
    je short 0xb1ba
; 0B1B7: e9c9f9
    jmp near 0xab83
; 0B1BA: a1bf54
    mov ax, word [0x54bf]
; 0B1BD: 2bc3
    db 0x2B, 0xC3    ; sub ax, bx [raw: NASM encoding differs]
; 0B1BF: 3bc5
    db 0x3B, 0xC5    ; cmp ax, bp [raw: NASM encoding differs]
; 0B1C1: 72e6
    jb short 0xb1a9
; 0B1C3: c3
    ret
f_017E_AFC4:
; 0B1C4: 50
    push ax
; 0B1C5: 51
    push cx
; 0B1C6: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 0B1C8: e310
    jcxz short 0xb1da
; 0B1CA: 9c
    pushf
; 0B1CB: fb
    sti
; 0B1CC: 36a1bf54
    mov ax, word ss:[0x54bf]
; 0B1D0: 363b06bf54
    cmp ax, word ss:[0x54bf]
; 0B1D5: 74f9
    je short 0xb1d0
; 0B1D7: e2f3
    loop short 0xb1cc
; 0B1D9: 9d
    popf
; 0B1DA: 59
    pop cx
; 0B1DB: 58
    pop ax
; 0B1DC: c3
    ret
f_017E_AFDD:
; 0B1DD: 52
    push dx
; 0B1DE: a1435e
    mov ax, word [0x5e43]
; 0B1E1: ba6de5
    mov dx, 0xe56d
; 0B1E4: f7e2
    mul dx
; 0B1E6: 40
    inc ax
; 0B1E7: a3435e
    mov word [0x5e43], ax
; 0B1EA: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 0B1EC: 8ae2
    db 0x8A, 0xE2    ; mov ah, dl [raw: NASM encoding differs]
; 0B1EE: 23c3
    db 0x23, 0xC3    ; and ax, bx [raw: NASM encoding differs]
; 0B1F0: 5a
    pop dx
; 0B1F1: c3
    ret
f_017E_AFF2:
; 0B1F2: 52
    push dx
; 0B1F3: a1455e
    mov ax, word [0x5e45]
; 0B1F6: bad1cb
    mov dx, 0xcbd1
; 0B1F9: f7e2
    mul dx
; 0B1FB: 40
    inc ax
; 0B1FC: a3455e
    mov word [0x5e45], ax
; 0B1FF: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 0B201: 8ae2
    db 0x8A, 0xE2    ; mov ah, dl [raw: NASM encoding differs]
; 0B203: 5a
    pop dx
; 0B204: c3
    ret
; 0B205: 51
    push cx
; 0B206: 52
    push dx
; 0B207: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 0B209: b9ffff
    mov cx, 0xffff
; 0B20C: d1e1
    shl cx, 1
; 0B20E: d1e8
    shr ax, 1
; 0B210: 75fa
    jne short 0xb20c
; 0B212: f7d1
    not cx
; 0B214: a1475e
    mov ax, word [0x5e47]
; 0B217: bad1cb
    mov dx, 0xcbd1
; 0B21A: f7e2
    mul dx
; 0B21C: 40
    inc ax
; 0B21D: a3475e
    mov word [0x5e47], ax
; 0B220: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 0B222: 8ae2
    db 0x8A, 0xE2    ; mov ah, dl [raw: NASM encoding differs]
; 0B224: 23c1
    db 0x23, 0xC1    ; and ax, cx [raw: NASM encoding differs]
; 0B226: 3bc3
    db 0x3B, 0xC3    ; cmp ax, bx [raw: NASM encoding differs]
; 0B228: 77ea
    ja short 0xb214
; 0B22A: 5a
    pop dx
; 0B22B: 59
    pop cx
; 0B22C: c3
    ret
    db 0x56, 0x47, 0x41, 0x00, 0x00, 0x00, 0x00, 0x00, 0x45, 0x47, 0x41, 0x01, 0x00, 0x00, 0x00, 0x00    ; 0B22D:
    db 0x54, 0x44, 0x59, 0x02, 0x00, 0x00, 0x00, 0x00, 0x33, 0x38, 0x36, 0x03, 0x00, 0x00, 0x00, 0x00    ; 0B23D:
    db 0x4D, 0x4F, 0x4E, 0x04, 0x00, 0x00, 0x00, 0x00, 0x4A, 0x4F, 0x59, 0x08, 0x00, 0x01, 0xFE, 0xA7    ; 0B24D:
    db 0x4E, 0x4F, 0x4D, 0x10, 0x00, 0x00, 0x00, 0x00, 0x52, 0x45, 0x43, 0x20, 0x00, 0x00, 0x00, 0x00    ; 0B25D:
    db 0x44, 0x45, 0x4D, 0x40, 0x00, 0x00, 0x00, 0x00, 0x41, 0x44, 0x4C, 0x00, 0x01, 0x00, 0x00, 0x00    ; 0B26D:
    db 0x4E, 0x4F, 0x53, 0x00, 0x10, 0x00, 0x00, 0x00, 0x58, 0x4D, 0x53, 0x00, 0x20, 0x01, 0x35, 0xB4    ; 0B27D: "NOS.....XMS. .5."
    db 0x45, 0x4D, 0x53, 0x00, 0x40, 0x00, 0x00, 0x00, 0x45, 0x4D, 0x34, 0x00, 0x08, 0x00, 0x00, 0x00    ; 0B28D:
    db 0x48, 0x49, 0x4D, 0x00, 0x80, 0x00, 0x00, 0x00    ; 0B29D:

f_017E_B0A5:
; 0B2A5: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 0B2A7: be8000
    mov si, 0x80
; 0B2AA: ac
    lodsb
; 0B2AB: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 0B2AD: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 0B2AF: 03ee
    db 0x03, 0xEE    ; add bp, si [raw: NASM encoding differs]
; 0B2B1: 0e
    push cs
; 0B2B2: 07
    pop es
; 0B2B3: e88000
    call 0xb336
; 0B2B6: 727d
    jb short 0xb335
; 0B2B8: 74f9
    je short 0xb2b3
; 0B2BA: 8ad0
    db 0x8A, 0xD0    ; mov dl, al [raw: NASM encoding differs]
; 0B2BC: e87700
    call 0xb336
; 0B2BF: 7669
    jbe short 0xb32a
; 0B2C1: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 0B2C3: e87000
    call 0xb336
; 0B2C6: 7662
    jbe short 0xb32a
; 0B2C8: 86c2
    db 0x86, 0xC2    ; xchg dl, al [raw: NASM encoding differs]
; 0B2CA: bf2db0
    mov di, 0xb02d
; 0B2CD: b90f00
    mov cx, 0xf
; 0B2D0: af
    scasw
; 0B2D1: 7505
    jne short 0xb2d8
; 0B2D3: 263a15
    cmp dl, byte es:[di]
; 0B2D6: 7407
    je short 0xb2df
; 0B2D8: 83c706
    add di, 6
; 0B2DB: e2f3
    loop short 0xb2d0
; 0B2DD: eb4b
    jmp short 0xb32a
; 0B2DF: 268b4501
    mov ax, word es:[di + 1]
; 0B2E3: 0bd8
    db 0x0B, 0xD8    ; or bx, ax [raw: NASM encoding differs]
; 0B2E5: 83c703
    add di, 3
; 0B2E8: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0B2EA: ae
    scasb
; 0B2EB: 743d
    je short 0xb32a
; 0B2ED: e84600
    call 0xb336
; 0B2F0: 7243
    jb short 0xb335
; 0B2F2: 7436
    je short 0xb32a
; 0B2F4: 4e
    dec si
; 0B2F5: 53
    push bx
; 0B2F6: 268b1d
    mov bx, word es:[di]
; 0B2F9: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 0B2FB: e83800
    call 0xb336
; 0B2FE: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 0B300: 761c
    jbe short 0xb31e
; 0B302: 2c30
    sub al, 0x30
; 0B304: 7218
    jb short 0xb31e
; 0B306: 3c09
    cmp al, 9
; 0B308: 7608
    jbe short 0xb312
; 0B30A: 2c07
    sub al, 7
; 0B30C: 7210
    jb short 0xb31e
; 0B30E: 3c0f
    cmp al, 0xf
; 0B310: 770c
    ja short 0xb31e
; 0B312: d1e2
    shl dx, 1
; 0B314: d1e2
    shl dx, 1
; 0B316: d1e2
    shl dx, 1
; 0B318: d1e2
    shl dx, 1
; 0B31A: 0ad0
    db 0x0A, 0xD0    ; or dl, al [raw: NASM encoding differs]
; 0B31C: ebdd
    jmp short 0xb2fb
; 0B31E: 2e8917
    mov word cs:[bx], dx
; 0B321: 83c302
    add bx, 2
; 0B324: 80fc20
    cmp ah, 0x20
; 0B327: 77d0
    ja short 0xb2f9
; 0B329: 5b
    pop bx
; 0B32A: 4e
    dec si
; 0B32B: e80800
    call 0xb336
; 0B32E: 7205
    jb short 0xb335
; 0B330: 75f9
    jne short 0xb32b
; 0B332: e97eff
    jmp near 0xb2b3
; 0B335: c3
    ret
f_017E_B136:
; 0B336: b00d
    mov al, 0xd
; 0B338: 3bf5
    db 0x3B, 0xF5    ; cmp si, bp [raw: NASM encoding differs]
; 0B33A: 7307
    jae short 0xb343
; 0B33C: ac
    lodsb
; 0B33D: 3c61
    cmp al, 0x61
; 0B33F: 7202
    jb short 0xb343
; 0B341: 24df
    and al, 0xdf
; 0B343: 3c20
    cmp al, 0x20
; 0B345: c3
    ret
f_017E_B146:
; 0B346: 51
    push cx
; 0B347: 56
    push si
; 0B348: 055400
    db 0x05, 0x54, 0x00    ; add ax, 0x54 [raw: NASM encoding differs]
; 0B34B: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 0B34D: e8c508
    call 0xbc15
; 0B350: 5e
    pop si
; 0B351: 59
    pop cx
; 0B352: 8cc0
    mov ax, es
; 0B354: 2d1000
    db 0x2D, 0x10, 0x00    ; sub ax, 0x10 [raw: NASM encoding differs]
; 0B357: 8904
    mov word [si], ax
; 0B359: 83c604
    add si, 4
; 0B35C: e2f9
    loop short 0xb357
; 0B35E: c3
    ret
f_017E_B15F:
; 0B35F: b81610
    mov ax, 0x1016
; 0B362: b9d711
    mov cx, 0x11d7
; 0B365: 2bc8
    db 0x2B, 0xC8    ; sub cx, ax [raw: NASM encoding differs]
; 0B367: d1e1
    shl cx, 1
; 0B369: d1e1
    shl cx, 1
; 0B36B: d1e1
    shl cx, 1
; 0B36D: 1e
    push ds
; 0B36E: 07
    pop es
; 0B36F: bfc647
    mov di, 0x47c6
; 0B372: fc
    cld
; 0B373: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0B375: f3ab
    rep stosw
; 0B377: 892eb054
    mov word [0x54b0], bp
; 0B37B: 8c1eae54
    mov word [0x54ae], ds
; 0B37F: b93cfc
    mov cx, 0xfc3c
; 0B382: e8d608
    call 0xbc5b
; 0B385: b419
    mov ah, 0x19
; 0B387: cd21
    int 0x21
; 0B389: a2bb54
    mov byte [0x54bb], al
; 0B38C: a2bc54
    mov byte [0x54bc], al
; 0B38F: a0bf3e
    mov al, byte [0x3ebf]
; 0B392: 250300
    db 0x25, 0x03, 0x00    ; and ax, 3 [raw: NASM encoding differs]
; 0B395: be0644
    mov si, 0x4406
; 0B398: b92b00
    mov cx, 0x2b
; 0B39B: e8a8ff
    call 0xb346
; 0B39E: a0c03e
    mov al, byte [0x3ec0]
; 0B3A1: 250300
    db 0x25, 0x03, 0x00    ; and ax, 3 [raw: NASM encoding differs]
; 0B3A4: 050400
    db 0x05, 0x04, 0x00    ; add ax, 4 [raw: NASM encoding differs]
; 0B3A7: beb244
    mov si, 0x44b2
; 0B3AA: b90500
    mov cx, 5
; 0B3AD: e896ff
    call 0xb346
; 0B3B0: ff1eb044
    call far [0x44b0]
; 0B3B4: ff1e0844
    call far [0x4408]
; 0B3B8: a3ee5f
    mov word [0x5fee], ax
; 0B3BB: e832e2
    call 0x95f0
; 0B3BE: 890eb854
    mov word [0x54b8], cx
; 0B3C2: bff25f
    mov di, 0x5ff2
; 0B3C5: e88a08
    call 0xbc52
; 0B3C8: 892eec5f
    mov word [0x5fec], bp
; 0B3CC: 0bed
    db 0x0B, 0xED    ; or bp, bp [raw: NASM encoding differs]
; 0B3CE: 7506
    jne short 0xb3d6
; 0B3D0: bfea5f
    mov di, 0x5fea
; 0B3D3: e87c08
    call 0xbc52
; 0B3D6: ff1e0444
    call far [0x4404]
; 0B3DA: a0bf3e
    mov al, byte [0x3ebf]
; 0B3DD: a808
    test al, 8
; 0B3DF: 7405
    je short 0xb3e6
; 0B3E1: 50
    push ax
; 0B3E2: e80a02
    call 0xb5ef
; 0B3E5: 58
    pop ax
; 0B3E6: a810
    test al, 0x10
; 0B3E8: 7503
    jne short 0xb3ed
; 0B3EA: e84a01
    call 0xb537
; 0B3ED: e83900
    call 0xb429
; 0B3F0: e84a02
    call 0xb63d
; 0B3F3: a0bf3e
    mov al, byte [0x3ebf]
; 0B3F6: 2404
    and al, 4
; 0B3F8: bdbf54
    mov bp, 0x54bf
; 0B3FB: ff1e7444
    call far [0x4474]
; 0B3FF: c7061160ac3d
    mov word [0x6011], 0x3dac
; 0B405: c6060f60ff
    mov byte [0x600f], 0xff
; 0B40A: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0B40C: bbc700
    mov bx, 0xc7
; 0B40F: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 0B411: ba3f01
    mov dx, 0x13f
; 0B414: e868f4
    call 0xa87f
; 0B417: bbab00
    mov bx, 0xab
; 0B41A: baed00
    mov dx, 0xed
; 0B41D: e84ef4
    call 0xa86e
; 0B420: e8c4e1
    call 0x95e7
; 0B423: e8e9e1
    call 0x960f
; 0B426: e94de5
    jmp near 0x9976
f_017E_B229:
; 0B429: fa
    cli
; 0B42A: e8a100
    call 0xb4ce
; 0B42D: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0B42F: 8ec0
    mov es, ax
; 0B431: bf2000
    mov di, 0x20
; 0B434: 26c70585b2
    mov word es:[di], 0xb285
; 0B439: 9c
    pushf
; 0B43A: fb
    sti
; 0B43B: 2e803ea1b200
    cmp byte cs:[0xb2a1], 0
; 0B441: 74f8
    je short 0xb43b
; 0B443: 26c705dfb8
    mov word es:[di], 0xb8df
; 0B448: 9d
    popf
; 0B449: 2ea19fb2
    mov ax, word cs:[0xb29f]
; 0B44D: 0ae4
    db 0x0A, 0xE4    ; or ah, ah [raw: NASM encoding differs]
; 0B44F: 7421
    je short 0xb472
; 0B451: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 0B453: 741d
    je short 0xb472
; 0B455: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 0B457: b94517
    mov cx, 0x1745
; 0B45A: f7f1
    div cx
; 0B45C: d1e2
    shl dx, 1
; 0B45E: 3bd1
    db 0x3B, 0xD1    ; cmp dx, cx [raw: NASM encoding differs]
; 0B460: 7201
    jb short 0xb463
; 0B462: 40
    inc ax
; 0B463: 48
    dec ax
; 0B464: 7901
    jns short 0xb467
; 0B466: 40
    inc ax
; 0B467: 3d0a00
    db 0x3D, 0x0A, 0x00    ; cmp ax, 0xa [raw: NASM encoding differs]
; 0B46A: 7202
    jb short 0xb46e
; 0B46C: b00a
    mov al, 0xa
; 0B46E: 2ea24bb9
    mov byte cs:[0xb94b], al
; 0B472: b84517
    mov ax, 0x1745
; 0B475: 9c
    pushf
; 0B476: 50
    push ax
; 0B477: fa
    cli
; 0B478: b036
    mov al, 0x36
; 0B47A: e643
    out 0x43, al
; 0B47C: 58
    pop ax
; 0B47D: e640
    out 0x40, al
; 0B47F: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 0B481: e640
    out 0x40, al
; 0B483: 9d
    popf
; 0B484: c3
    ret
f_017E_B285:
; 0B485: 50
    push ax
; 0B486: b036
    mov al, 0x36
; 0B488: e643
    out 0x43, al
; 0B48A: e440
    in al, 0x40
; 0B48C: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 0B48E: e440
    in al, 0x40
; 0B490: 86e0
    db 0x86, 0xE0    ; xchg al, ah [raw: NASM encoding differs]
; 0B492: 2ea39fb2
    mov word cs:[0xb29f], ax
; 0B496: 2efe06a1b2
    inc byte cs:[0xb2a1]
; 0B49B: 58
    pop ax
; 0B49C: e94006
    jmp near 0xbadf
; 0B49F: 0000
    add byte [bx + si], al
; 0B4A1: 00f6
    add dh, dh
; 0B4A3: 06
    push es
; 0B4A4: c03e807405
    sar byte [0x7480], 5
; 0B4A9: b40a
    mov ah, 0xa
; 0B4AB: e8f205
    call 0xbaa0
; 0B4AE: 2e833eb5b600
    cmp word cs:[0xb6b5], 0
; 0B4B4: 7405
    je short 0xb4bb
; 0B4B6: b445
    mov ah, 0x45
; 0B4B8: e80004
    call 0xb8bb
; 0B4BB: 2e8b16b9b6
    mov dx, word cs:[0xb6b9]
; 0B4C0: 0bd2
    db 0x0B, 0xD2    ; or dx, dx [raw: NASM encoding differs]
; 0B4C2: 7405
    je short 0xb4c9
; 0B4C4: b445
    mov ah, 0x45
; 0B4C6: e8f703
    call 0xb8c0
; 0B4C9: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0B4CB: e8a7ff
    call 0xb475
f_017E_B2CE:
; 0B4CE: be813e
    mov si, 0x3e81
; 0B4D1: 9c
    pushf
; 0B4D2: fa
    cli
; 0B4D3: ad
    lodsw
; 0B4D4: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 0B4D6: ad
    lodsw
; 0B4D7: 97
    xchg di, ax
; 0B4D8: 56
    push si
; 0B4D9: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 0B4DB: d1e6
    shl si, 1
; 0B4DD: d1e6
    shl si, 1
; 0B4DF: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0B4E1: 8ec0
    mov es, ax
; 0B4E3: 2e8b05
    mov ax, word cs:[di]
; 0B4E6: 268704
    xchg word es:[si], ax
; 0B4E9: 2e8905
    mov word cs:[di], ax
; 0B4EC: 2e8b4502
    mov ax, word cs:[di + 2]
; 0B4F0: 26874402
    xchg word es:[si + 2], ax
; 0B4F4: 2e894502
    mov word cs:[di + 2], ax
; 0B4F8: 5e
    pop si
; 0B4F9: ad
    lodsw
; 0B4FA: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 0B4FC: 79d6
    jns short 0xb4d4
; 0B4FE: 9d
    popf
; 0B4FF: c3
    ret
; 0B500: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0B502: cf
    iret
    db 0x00, 0xB3, 0x00, 0x00, 0x00, 0xB3, 0x00, 0x00, 0x00, 0xB3, 0x00, 0x00, 0x00, 0xB3, 0x00, 0x00    ; 0B503:
    db 0x00, 0xB3, 0x00, 0x00, 0x00, 0xB3, 0x00, 0x00, 0x00, 0xB3, 0x00, 0x00, 0x00, 0xB3, 0x00, 0x00    ; 0B513:
    db 0x00, 0xB3, 0x00, 0x00, 0x00, 0xB3, 0x00, 0x00, 0x00, 0xB3, 0x00, 0x00, 0x00, 0xB3, 0x00, 0x00    ; 0B523:
    db 0x00, 0xB3, 0x00, 0x00    ; 0B533:

f_017E_B337:
; 0B537: b83335
    mov ax, 0x3533
; 0B53A: cd21
    int 0x21
; 0B53C: 8cc0
    mov ax, es
; 0B53E: 0bc3
    db 0x0B, 0xC3    ; or ax, bx [raw: NASM encoding differs]
; 0B540: 746e
    je short 0xb5b0
; 0B542: b80000
    mov ax, 0
; 0B545: cd33
    int 0x33
; 0B547: 40
    inc ax
; 0B548: 7566
    jne short 0xb5b0
; 0B54A: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 0B54C: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 0B54E: b80400
    mov ax, 4
; 0B551: cd33
    int 0x33
; 0B553: fe06103c
    inc byte [0x3c10]
; 0B557: 7817
    js short 0xb570
; 0B559: 8a0e103c
    mov cl, byte [0x3c10]
; 0B55D: b80100
    mov ax, 1
; 0B560: d3e0
    shl ax, cl
; 0B562: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 0B564: b80400
    mov ax, 4
; 0B567: cd33
    int 0x33
; 0B569: b80300
    mov ax, 3
; 0B56C: cd33
    int 0x33
; 0B56E: e3e3
    jcxz short 0xb553
; 0B570: fe06113c
    inc byte [0x3c11]
; 0B574: 7817
    js short 0xb58d
; 0B576: 8a0e113c
    mov cl, byte [0x3c11]
; 0B57A: ba0100
    mov dx, 1
; 0B57D: d3e2
    shl dx, cl
; 0B57F: b80400
    mov ax, 4
; 0B582: cd33
    int 0x33
; 0B584: b80300
    mov ax, 3
; 0B587: cd33
    int 0x33
; 0B589: 0bd2
    db 0x0B, 0xD2    ; or dx, dx [raw: NASM encoding differs]
; 0B58B: 74e3
    je short 0xb570
; 0B58D: b81000
    mov ax, 0x10
; 0B590: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 0B592: 8126103c7f7f
    and word [0x3c10], 0x7f7f
; 0B598: 8b0e103c
    mov cx, word [0x3c10]
; 0B59C: d3e8
    shr ax, cl
; 0B59E: 8acd
    db 0x8A, 0xCD    ; mov cl, ch [raw: NASM encoding differs]
; 0B5A0: d3ea
    shr dx, cl
; 0B5A2: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 0B5A4: b80f00
    mov ax, 0xf
; 0B5A7: 52
    push dx
; 0B5A8: cd33
    int 0x33
; 0B5AA: 5a
    pop dx
; 0B5AB: b81300
    mov ax, 0x13
; 0B5AE: cd33
    int 0x33
; 0B5B0: c3
    ret
    db 0x50, 0x1E, 0x2E, 0x8E, 0x1E, 0xED, 0xB3, 0x89, 0x0E, 0xFF, 0x5F, 0x89, 0x16, 0x01, 0x60, 0xD0    ; 0B5B1:
    db 0xE8, 0x74, 0x26, 0x51, 0x8A, 0x0E, 0xFD, 0x5F, 0xD0, 0xE8, 0x73, 0x03, 0x80, 0xC9, 0x01, 0xD0    ; 0B5C1:
    db 0xE8, 0x73, 0x03, 0x80, 0xE1, 0xFE, 0xD0, 0xE8, 0x73, 0x03, 0x80, 0xC9, 0x02, 0xD0, 0xE8, 0x73    ; 0B5D1:
    db 0x03, 0x80, 0xE1, 0xFD, 0x88, 0x0E, 0xFD, 0x5F, 0x59, 0x1F, 0x58, 0xCB, 0xCA, 0x0B    ; 0B5E1:

; 0B5EF: befea7
    mov si, 0xa7fe
; 0B5F2: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 0B5F4: b90400
    mov cx, 4
; 0B5F7: 2ead
    db 0x2E, 0xAD    ; lodsw [raw: NASM encoding differs]
; 0B5F9: 0bd8
    db 0x0B, 0xD8    ; or bx, ax [raw: NASM encoding differs]
; 0B5FB: e2fa
    loop short 0xb5f7
; 0B5FD: 0bdb
    db 0x0B, 0xDB    ; or bx, bx [raw: NASM encoding differs]
; 0B5FF: 7533
    jne short 0xb634
; 0B601: e802f4
    call 0xaa06
; 0B604: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 0B606: 2d0400
    db 0x2D, 0x04, 0x00    ; sub ax, 4 [raw: NASM encoding differs]
; 0B609: 0ae4
    db 0x0A, 0xE4    ; or ah, ah [raw: NASM encoding differs]
; 0B60B: 75a3
    jne short 0xb5b0
; 0B60D: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 0B60F: 2d0400
    db 0x2D, 0x04, 0x00    ; sub ax, 4 [raw: NASM encoding differs]
; 0B612: 0ae4
    db 0x0A, 0xE4    ; or ah, ah [raw: NASM encoding differs]
; 0B614: 759a
    jne short 0xb5b0
; 0B616: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 0B618: d1e8
    shr ax, 1
; 0B61A: 03d0
    db 0x03, 0xD0    ; add dx, ax [raw: NASM encoding differs]
; 0B61C: befea7
    mov si, 0xa7fe
; 0B61F: 2e8904
    mov word cs:[si], ax
; 0B622: 2e895402
    mov word cs:[si + 2], dx
; 0B626: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 0B628: d1e8
    shr ax, 1
; 0B62A: 03d8
    db 0x03, 0xD8    ; add bx, ax [raw: NASM encoding differs]
; 0B62C: 2e894404
    mov word cs:[si + 4], ax
; 0B630: 2e895c06
    mov word cs:[si + 6], bx
; 0B634: c3
    ret
    db 0x00, 0x01, 0x00, 0x00, 0x17, 0xB6, 0x67, 0xB6    ; 0B635:

f_017E_B43D:
; 0B63D: f606c03e80
    test byte [0x3ec0], 0x80
; 0B642: 7403
    je short 0xb647
; 0B644: e8cd03
    call 0xba14
; 0B647: f606c03e48
    test byte [0x3ec0], 0x48
; 0B64C: 7403
    je short 0xb651
; 0B64E: e87602
    call 0xb8c7
; 0B651: f606c03ee8
    test byte [0x3ec0], 0xe8
; 0B656: 7421
    je short 0xb679
; 0B658: bfb254
    mov di, 0x54b2
; 0B65B: 2e8b0e35b4
    mov cx, word cs:[0xb435]
; 0B660: b84e00
    mov ax, 0x4e
; 0B663: a2b654
    mov byte [0x54b6], al
; 0B666: 03c8
    db 0x03, 0xC8    ; add cx, ax [raw: NASM encoding differs]
; 0B668: 03c8
    db 0x03, 0xC8    ; add cx, ax [raw: NASM encoding differs]
; 0B66A: 51
    push cx
; 0B66B: d1e1
    shl cx, 1
; 0B66D: e8e205
    call 0xbc52
; 0B670: c43eb254
    les di, [0x54b2]
; 0B674: 59
    pop cx
; 0B675: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0B677: f3ab
    rep stosw
; 0B679: c3
    ret
f_017E_B47A:
; 0B67A: e8faf9
    call 0xb077
; 0B67D: 1e
    push ds
; 0B67E: 06
    push es
; 0B67F: 83ec06
    sub sp, 6
; 0B682: 8bec
    db 0x8B, 0xEC    ; mov bp, sp [raw: NASM encoding differs]
; 0B684: 57
    push di
; 0B685: 06
    push es
; 0B686: c43eb254
    les di, [0x54b2]
; 0B68A: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 0B68C: 2ea135b4
    mov ax, word cs:[0xb435]
; 0B690: d1e0
    shl ax, 1
; 0B692: 894600
    mov word [bp], ax
; 0B695: d1e6
    shl si, 1
; 0B697: 03f0
    db 0x03, 0xF0    ; add si, ax [raw: NASM encoding differs]
; 0B699: 8bd6
    db 0x8B, 0xD6    ; mov dx, si [raw: NASM encoding differs]
; 0B69B: 2ea137b4
    mov ax, word cs:[0xb437]
; 0B69F: 40
    inc ax
; 0B6A0: 2689849c00
    mov word es:[si + 0x9c], ax
; 0B6A5: 2ea337b4
    mov word cs:[0xb437], ax
; 0B6A9: 894e02
    mov word [bp + 2], cx
; 0B6AC: 1f
    pop ds
; 0B6AD: 5e
    pop si
; 0B6AE: 3b7e00
    cmp di, word [bp]
; 0B6B1: 7202
    jb short 0xb6b5
; 0B6B3: 33ff
    db 0x33, 0xFF    ; xor di, di [raw: NASM encoding differs]
; 0B6B5: 8b4e00
    mov cx, word [bp]
; 0B6B8: 2bcf
    db 0x2B, 0xCF    ; sub cx, di [raw: NASM encoding differs]
; 0B6BA: d1e9
    shr cx, 1
; 0B6BC: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0B6BE: f2af
    repne scasw
; 0B6C0: 7407
    je short 0xb6c9
; 0B6C2: e85a00
    call 0xb71f
; 0B6C5: 72ec
    jb short 0xb6b3
; 0B6C7: eb4d
    jmp short 0xb716
; 0B6C9: 83ef02
    sub di, 2
; 0B6CC: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 0B6CE: 8bdf
    db 0x8B, 0xDF    ; mov bx, di [raw: NASM encoding differs]
; 0B6D0: d1eb
    shr bx, 1
; 0B6D2: 43
    inc bx
; 0B6D3: 895e04
    mov word [bp + 4], bx
; 0B6D6: eb11
    jmp short 0xb6e9
; 0B6D8: 8bfa
    db 0x8B, 0xFA    ; mov di, dx [raw: NASM encoding differs]
; 0B6DA: 83c702
    add di, 2
; 0B6DD: 3b7e00
    cmp di, word [bp]
; 0B6E0: 731e
    jae short 0xb700
; 0B6E2: 26833d00
    cmp word es:[di], 0
; 0B6E6: 7518
    jne short 0xb700
; 0B6E8: 43
    inc bx
; 0B6E9: 87fa
    db 0x87, 0xFA    ; xchg dx, di [raw: NASM encoding differs]
; 0B6EB: 26891d
    mov word es:[di], bx
; 0B6EE: b80004
    mov ax, 0x400
; 0B6F1: 03c8
    db 0x03, 0xC8    ; add cx, ax [raw: NASM encoding differs]
; 0B6F3: 294602
    sub word [bp + 2], ax
; 0B6F6: 77e0
    ja short 0xb6d8
; 0B6F8: 8bfa
    db 0x8B, 0xFA    ; mov di, dx [raw: NASM encoding differs]
; 0B6FA: 8b4602
    mov ax, word [bp + 2]
; 0B6FD: ab
    stosw
; 0B6FE: 03c8
    db 0x03, 0xC8    ; add cx, ax [raw: NASM encoding differs]
; 0B700: 8b5e04
    mov bx, word [bp + 4]
; 0B703: 52
    push dx
; 0B704: e8cd00
    call 0xb7d4
; 0B707: 5a
    pop dx
; 0B708: 8bfa
    db 0x8B, 0xFA    ; mov di, dx [raw: NASM encoding differs]
; 0B70A: 26810d0080
    or word es:[di], 0x8000
; 0B70F: 817e0200fc
    cmp word [bp + 2], 0xfc00
; 0B714: 7698
    jbe short 0xb6ae
; 0B716: 83c406
    add sp, 6
; 0B719: 07
    pop es
; 0B71A: 1f
    pop ds
; 0B71B: e86cf9
    call 0xb08a
; 0B71E: c3
    ret
; 0B71F: 52
    push dx
; 0B720: 56
    push si
; 0B721: 8b7600
    mov si, word [bp]
; 0B724: b94e00
    mov cx, 0x4e
; 0B727: 2e8b1637b4
    mov dx, word cs:[0xb437]
; 0B72C: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 0B72E: 268b04
    mov ax, word es:[si]
; 0B731: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 0B733: 740f
    je short 0xb744
; 0B735: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 0B737: 262b849c00
    sub ax, word es:[si + 0x9c]
; 0B73C: 3bc3
    db 0x3B, 0xC3    ; cmp ax, bx [raw: NASM encoding differs]
; 0B73E: 7204
    jb short 0xb744
; 0B740: 8bfe
    db 0x8B, 0xFE    ; mov di, si [raw: NASM encoding differs]
; 0B742: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 0B744: 83c602
    add si, 2
; 0B747: e2e5
    loop short 0xb72e
; 0B749: 0bdb
    db 0x0B, 0xDB    ; or bx, bx [raw: NASM encoding differs]
; 0B74B: 740d
    je short 0xb75a
; 0B74D: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 0B74F: 26871d
    xchg word es:[di], bx
; 0B752: d1e3
    shl bx, 1
; 0B754: 8bfb
    db 0x8B, 0xFB    ; mov di, bx [raw: NASM encoding differs]
; 0B756: 4f
    dec di
; 0B757: 4f
    dec di
; 0B758: 73f3
    jae short 0xb74d
; 0B75A: 5e
    pop si
; 0B75B: 5a
    pop dx
; 0B75C: c3
    ret
f_017E_B55D:
; 0B75D: 52
    push dx
; 0B75E: 1e
    push ds
; 0B75F: c536b254
    lds si, [0x54b2]
; 0B763: 2e8b3635b4
    mov si, word cs:[0xb435]
; 0B768: 03f0
    db 0x03, 0xF0    ; add si, ax [raw: NASM encoding differs]
; 0B76A: d1e6
    shl si, 1
; 0B76C: 8b04
    mov ax, word [si]
; 0B76E: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 0B770: 744c
    je short 0xb7be
; 0B772: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 0B774: 2ea137b4
    mov ax, word cs:[0xb437]
; 0B778: 40
    inc ax
; 0B779: 89849c00
    mov word [si + 0x9c], ax
; 0B77D: 2ea337b4
    mov word cs:[0xb437], ax
; 0B781: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 0B783: 57
    push di
; 0B784: 06
    push es
; 0B785: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 0B787: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 0B789: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 0B78B: 81c10004
    add cx, 0x400
; 0B78F: d1e0
    shl ax, 1
; 0B791: 721b
    jb short 0xb7ae
; 0B793: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 0B795: 83ee02
    sub si, 2
; 0B798: 42
    inc dx
; 0B799: 8b04
    mov ax, word [si]
; 0B79B: 3bc2
    db 0x3B, 0xC2    ; cmp ax, dx [raw: NASM encoding differs]
; 0B79D: 74ec
    je short 0xb78b
; 0B79F: d1e0
    shl ax, 1
; 0B7A1: 720b
    jb short 0xb7ae
; 0B7A3: d1e8
    shr ax, 1
; 0B7A5: 50
    push ax
; 0B7A6: e81800
    call 0xb7c1
; 0B7A9: 58
    pop ax
; 0B7AA: 7209
    jb short 0xb7b5
; 0B7AC: ebd7
    jmp short 0xb785
; 0B7AE: d1f8
    sar ax, 1
; 0B7B0: 03c8
    db 0x03, 0xC8    ; add cx, ax [raw: NASM encoding differs]
; 0B7B2: e80c00
    call 0xb7c1
; 0B7B5: 8bcf
    db 0x8B, 0xCF    ; mov cx, di [raw: NASM encoding differs]
; 0B7B7: 07
    pop es
; 0B7B8: 5f
    pop di
; 0B7B9: 9c
    pushf
; 0B7BA: 2bcf
    db 0x2B, 0xCF    ; sub cx, di [raw: NASM encoding differs]
; 0B7BC: 9d
    popf
; 0B7BD: f5
    cmc
; 0B7BE: 1f
    pop ds
; 0B7BF: 5a
    pop dx
; 0B7C0: c3
    ret
f_017E_B5C1:
; 0B7C1: 51
    push cx
; 0B7C2: 57
    push di
; 0B7C3: 1e
    push ds
; 0B7C4: 06
    push es
; 0B7C5: 4b
    dec bx
; 0B7C6: 2eff163bb4
    call word cs:[0xb43b]
; 0B7CB: 07
    pop es
; 0B7CC: 1f
    pop ds
; 0B7CD: 5f
    pop di
; 0B7CE: 59
    pop cx
; 0B7CF: 9c
    pushf
; 0B7D0: 03f9
    db 0x03, 0xF9    ; add di, cx [raw: NASM encoding differs]
; 0B7D2: 9d
    popf
; 0B7D3: c3
    ret
f_017E_B5D4:
; 0B7D4: 56
    push si
; 0B7D5: 1e
    push ds
; 0B7D6: 06
    push es
; 0B7D7: 51
    push cx
; 0B7D8: 4b
    dec bx
; 0B7D9: 2eff1639b4
    call word cs:[0xb439]
; 0B7DE: 58
    pop ax
; 0B7DF: 07
    pop es
; 0B7E0: 1f
    pop ds
; 0B7E1: 5e
    pop si
; 0B7E2: 9c
    pushf
; 0B7E3: 03f0
    db 0x03, 0xF0    ; add si, ax [raw: NASM encoding differs]
; 0B7E5: 9d
    popf
; 0B7E6: c3
    ret
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 0B7E7:
    db 0xFF, 0xFF, 0x00, 0x00, 0x00, 0x92, 0x00, 0x00, 0xFF, 0xFF, 0x00, 0x00, 0x00, 0x92, 0x00, 0x00    ; 0B7F7:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 0B807:
    db 0xBF, 0xE7, 0xB5, 0x41, 0xD1, 0xE9, 0x51, 0xD1, 0xE1, 0x2E, 0x89, 0x4D, 0x10, 0x2E, 0x89, 0x4D    ; 0B817:
    db 0x18, 0x8C, 0xD8, 0x33, 0xD2, 0xB9, 0x04, 0x00, 0xD1, 0xE0, 0xD1, 0xD2, 0xE2, 0xFA, 0x03, 0xC6    ; 0B827:
    db 0x83, 0xD2, 0x00, 0x2E, 0x89, 0x45, 0x12, 0xB6, 0x92, 0x2E, 0x89, 0x55, 0x14, 0x32, 0xD2, 0x86    ; 0B837:
    db 0xDF, 0x86, 0xDA, 0xD1, 0xE3, 0xD0, 0xD2, 0xD1, 0xE3, 0xD0, 0xD2, 0x80, 0xC2, 0x10, 0x2E, 0x89    ; 0B847:
    db 0x5D, 0x1A, 0x2E, 0x89, 0x55, 0x1C, 0x8B, 0xF7, 0x0E, 0x07, 0x59, 0xB4, 0x87, 0xCD, 0x15, 0xC3    ; 0B857:
    db 0xBE, 0xE7, 0xB5, 0x41, 0xD1, 0xE9, 0x51, 0xD1, 0xE1, 0x2E, 0x89, 0x4C, 0x10, 0x2E, 0x89, 0x4C    ; 0B867:
    db 0x18, 0x8C, 0xC0, 0x33, 0xD2, 0xB9, 0x04, 0x00, 0xD1, 0xE0, 0xD1, 0xD2, 0xE2, 0xFA, 0x03, 0xC7    ; 0B877:
    db 0x83, 0xD2, 0x00, 0x2E, 0x89, 0x44, 0x1A, 0xB6, 0x92, 0x2E, 0x89, 0x54, 0x1C, 0x32, 0xD2, 0x86    ; 0B887:
    db 0xDF, 0x86, 0xDA, 0xD1, 0xE3, 0xD0, 0xD2, 0xD1, 0xE3, 0xD0, 0xD2, 0x80, 0xC2, 0x10, 0x2E, 0x89    ; 0B897:
    db 0x5C, 0x12, 0x2E, 0x89, 0x54, 0x14, 0x0E, 0x07, 0x59, 0xB4, 0x87, 0xCD, 0x15, 0xC3, 0x00, 0x00    ; 0B8A7:
    db 0x00, 0x00, 0x00, 0x00    ; 0B8B7:

f_017E_B6BB:
; 0B8BB: 2e8b16b5b6
    mov dx, word cs:[0xb6b5]
f_017E_B6C0:
; 0B8C0: cd67
    int 0x67
; 0B8C2: 80fc80
    cmp ah, 0x80
; 0B8C5: f5
    cmc
; 0B8C6: c3
    ret
f_017E_B6C7:
; 0B8C7: b441
    mov ah, 0x41
; 0B8C9: e8f4ff
    call 0xb8c0
; 0B8CC: 725b
    jb short 0xb929
; 0B8CE: 2e891eb7b6
    mov word cs:[0xb6b7], bx
; 0B8D3: b442
    mov ah, 0x42
; 0B8D5: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 0B8D7: e8e6ff
    call 0xb8c0
; 0B8DA: 724d
    jb short 0xb929
; 0B8DC: 83fb03
    cmp bx, 3
; 0B8DF: 7213
    jb short 0xb8f4
; 0B8E1: e84b00
    call 0xb92f
; 0B8E4: f606c03e08
    test byte [0x3ec0], 8
; 0B8E9: 753e
    jne short 0xb929
; 0B8EB: b442
    mov ah, 0x42
; 0B8ED: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 0B8EF: e8ceff
    call 0xb8c0
; 0B8F2: 7235
    jb short 0xb929
; 0B8F4: 83fb50
    cmp bx, 0x50
; 0B8F7: 7203
    jb short 0xb8fc
; 0B8F9: bb5000
    mov bx, 0x50
; 0B8FC: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 0B8FE: d1e0
    shl ax, 1
; 0B900: 7427
    je short 0xb929
; 0B902: d1e0
    shl ax, 1
; 0B904: d1e0
    shl ax, 1
; 0B906: d1e0
    shl ax, 1
; 0B908: 2ea335b4
    mov word cs:[0xb435], ax
; 0B90C: b443
    mov ah, 0x43
; 0B90E: e8afff
    call 0xb8c0
; 0B911: 7216
    jb short 0xb929
; 0B913: 2e8916b5b6
    mov word cs:[0xb6b5], dx
; 0B918: bebab7
    mov si, 0xb7ba
; 0B91B: bf76b7
    mov di, 0xb776
; 0B91E: 2e893e39b4
    mov word cs:[0xb439], di
; 0B923: 2e89363bb4
    mov word cs:[0xb43b], si
; 0B928: c3
    ret
; 0B929: 8026c03eb7
    and byte [0x3ec0], 0xb7
; 0B92E: c3
    ret
f_017E_B72F:
; 0B92F: e876cd
    call 0x86a8
; 0B932: 723c
    jb short 0xb970
; 0B934: bb0300
    mov bx, 3
; 0B937: b443
    mov ah, 0x43
; 0B939: e884ff
    call 0xb8c0
; 0B93C: 7232
    jb short 0xb970
; 0B93E: 2e8916b9b6
    mov word cs:[0xb6b9], dx
; 0B943: b80144
    mov ax, 0x4401
; 0B946: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 0B948: e875ff
    call 0xb8c0
; 0B94B: 7224
    jb short 0xb971
; 0B94D: b80244
    mov ax, 0x4402
; 0B950: bb0100
    mov bx, 1
; 0B953: e86aff
    call 0xb8c0
; 0B956: 7219
    jb short 0xb971
; 0B958: b80344
    mov ax, 0x4403
; 0B95B: bb0200
    mov bx, 2
; 0B95E: e85fff
    call 0xb8c0
; 0B961: 720e
    jb short 0xb971
; 0B963: 2ea1b7b6
    mov ax, word cs:[0xb6b7]
; 0B967: a3de5f
    mov word [0x5fde], ax
; 0B96A: c706dc5f0040
    mov word [0x5fdc], 0x4000
; 0B970: c3
    ret
; 0B971: b445
    mov ah, 0x45
; 0B973: e94aff
    jmp near 0xb8c0
f_017E_B776:
; 0B976: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 0B978: d1e0
    shl ax, 1
; 0B97A: d1e0
    shl ax, 1
; 0B97C: 86c4
    db 0x86, 0xC4    ; xchg ah, al [raw: NASM encoding differs]
; 0B97E: 25003c
    and ax, 0x3c00
; 0B981: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 0B983: d1eb
    shr bx, 1
; 0B985: d1eb
    shr bx, 1
; 0B987: d1eb
    shr bx, 1
; 0B989: d1eb
    shr bx, 1
; 0B98B: b80044
    mov ax, 0x4400
; 0B98E: e82aff
    call 0xb8bb
; 0B991: 7226
    jb short 0xb9b9
; 0B993: 2e8e06b7b6
    mov es, word cs:[0xb6b7]
; 0B998: 8bd1
    db 0x8B, 0xD1    ; mov dx, cx [raw: NASM encoding differs]
; 0B99A: b90040
    mov cx, 0x4000
; 0B99D: 2bcf
    db 0x2B, 0xCF    ; sub cx, di [raw: NASM encoding differs]
; 0B99F: 3bca
    db 0x3B, 0xCA    ; cmp cx, dx [raw: NASM encoding differs]
; 0B9A1: 7202
    jb short 0xb9a5
; 0B9A3: 8bca
    db 0x8B, 0xCA    ; mov cx, dx [raw: NASM encoding differs]
; 0B9A5: 2bd1
    db 0x2B, 0xD1    ; sub dx, cx [raw: NASM encoding differs]
; 0B9A7: d1e9
    shr cx, 1
; 0B9A9: f3a5
    rep movsw
; 0B9AB: 12c9
    db 0x12, 0xC9    ; adc cl, cl [raw: NASM encoding differs]
; 0B9AD: f3a4
    rep movsb
; 0B9AF: 8bca
    db 0x8B, 0xCA    ; mov cx, dx [raw: NASM encoding differs]
; 0B9B1: e305
    jcxz short 0xb9b8
; 0B9B3: 43
    inc bx
; 0B9B4: 33ff
    db 0x33, 0xFF    ; xor di, di [raw: NASM encoding differs]
; 0B9B6: ebd3
    jmp short 0xb98b
; 0B9B8: f8
    clc
; 0B9B9: c3
    ret
f_017E_B7BA:
; 0B9BA: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 0B9BC: d1e0
    shl ax, 1
; 0B9BE: d1e0
    shl ax, 1
; 0B9C0: 86c4
    db 0x86, 0xC4    ; xchg ah, al [raw: NASM encoding differs]
; 0B9C2: 25003c
    and ax, 0x3c00
; 0B9C5: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 0B9C7: d1eb
    shr bx, 1
; 0B9C9: d1eb
    shr bx, 1
; 0B9CB: d1eb
    shr bx, 1
; 0B9CD: d1eb
    shr bx, 1
; 0B9CF: b80044
    mov ax, 0x4400
; 0B9D2: e8e6fe
    call 0xb8bb
; 0B9D5: 72e2
    jb short 0xb9b9
; 0B9D7: 2e8e1eb7b6
    mov ds, word cs:[0xb6b7]
; 0B9DC: 8bd1
    db 0x8B, 0xD1    ; mov dx, cx [raw: NASM encoding differs]
; 0B9DE: b90040
    mov cx, 0x4000
; 0B9E1: 2bce
    db 0x2B, 0xCE    ; sub cx, si [raw: NASM encoding differs]
; 0B9E3: 3bca
    db 0x3B, 0xCA    ; cmp cx, dx [raw: NASM encoding differs]
; 0B9E5: 7202
    jb short 0xb9e9
; 0B9E7: 8bca
    db 0x8B, 0xCA    ; mov cx, dx [raw: NASM encoding differs]
; 0B9E9: 2bd1
    db 0x2B, 0xD1    ; sub dx, cx [raw: NASM encoding differs]
; 0B9EB: d1e9
    shr cx, 1
; 0B9ED: f3a5
    rep movsw
; 0B9EF: 12c9
    db 0x12, 0xC9    ; adc cl, cl [raw: NASM encoding differs]
; 0B9F1: f3a4
    rep movsb
; 0B9F3: 8bca
    db 0x8B, 0xCA    ; mov cx, dx [raw: NASM encoding differs]
; 0B9F5: e305
    jcxz short 0xb9fc
; 0B9F7: 43
    inc bx
; 0B9F8: 33f6
    db 0x33, 0xF6    ; xor si, si [raw: NASM encoding differs]
; 0B9FA: ebd3
    jmp short 0xb9cf
; 0B9FC: f8
    clc
; 0B9FD: c3
    ret

; ==========================================================================
; zero padding
; file 0x0B9FE..0x0BA13 (017E:B7FE..B813) is 22 zero bytes - unused/padding region.
; ==========================================================================

    times 0x16 db 0x00    ; 0B9FE..0BA13 zeros

; 0BA14: b81043
    mov ax, 0x4310
; 0BA17: cd2f
    int 0x2f
; 0BA19: 2e891e00b8
    mov word cs:[0xb800], bx
; 0BA1E: 2e8c0602b8
    mov word cs:[0xb802], es
; 0BA23: b408
    mov ah, 8
; 0BA25: e86f00
    call 0xba97
; 0BA28: 3d3f00
    db 0x3D, 0x3F, 0x00    ; cmp ax, 0x3f [raw: NASM encoding differs]
; 0BA2B: 722b
    jb short 0xba58
; 0BA2D: 3d0005
    cmp ax, 0x500
; 0BA30: 7203
    jb short 0xba35
; 0BA32: b80005
    mov ax, 0x500
; 0BA35: 2ea335b4
    mov word cs:[0xb435], ax
; 0BA39: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 0BA3B: b409
    mov ah, 9
; 0BA3D: e85700
    call 0xba97
; 0BA40: 7216
    jb short 0xba58
; 0BA42: 2e8916feb7
    mov word cs:[0xb7fe], dx
; 0BA47: bea7b8
    mov si, 0xb8a7
; 0BA4A: bf5eb8
    mov di, 0xb85e
; 0BA4D: 2e893e39b4
    mov word cs:[0xb439], di
; 0BA52: 2e89363bb4
    mov word cs:[0xb43b], si
; 0BA57: c3
    ret
; 0BA58: 8026c03e7f
    and byte [0x3ec0], 0x7f
; 0BA5D: c3
    ret
    db 0xBF, 0x04, 0xB8, 0x2E, 0x8C, 0x5D, 0x08, 0x0E, 0x1F, 0x89, 0x75, 0x06, 0x41, 0x80, 0xE1, 0xFE    ; 0BA5E:
    db 0x89, 0x0D, 0x33, 0xC0, 0x89, 0x45, 0x02, 0x89, 0x45, 0x04, 0x2E, 0xA1, 0xFE, 0xB7, 0x89, 0x45    ; 0BA6E:
    db 0x0A, 0x33, 0xD2, 0x86, 0xDF, 0x86, 0xDA, 0xD1, 0xE3, 0xD0, 0xD2, 0xD1, 0xE3, 0xD0, 0xD2, 0x89    ; 0BA7E:
    db 0x5D, 0x0C, 0x89, 0x55, 0x0E, 0x8B, 0xF7, 0xB4, 0x0B    ; 0BA8E:

; 0BA97: 2eff1e00b8
    call far cs:[0xb800]
; 0BA9C: 3d0100
    db 0x3D, 0x01, 0x00    ; cmp ax, 1 [raw: NASM encoding differs]
; 0BA9F: c3
    ret
; 0BAA0: 2e8b16feb7
    mov dx, word cs:[0xb7fe]
; 0BAA5: ebf0
    jmp short 0xba97
; 0BAA7: 0e
    push cs
; 0BAA8: 1f
    pop ds
; 0BAA9: be04b8
    mov si, 0xb804
; 0BAAC: 41
    inc cx
; 0BAAD: 80e1fe
    and cl, 0xfe
; 0BAB0: 890c
    mov word [si], cx
; 0BAB2: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0BAB4: 894402
    mov word [si + 2], ax
; 0BAB7: 89440a
    mov word [si + 0xa], ax
; 0BABA: 897c0c
    mov word [si + 0xc], di
; 0BABD: 8c440e
    mov word [si + 0xe], es
; 0BAC0: 2ea1feb7
    mov ax, word cs:[0xb7fe]
; 0BAC4: 894404
    mov word [si + 4], ax
; 0BAC7: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 0BAC9: 86df
    db 0x86, 0xDF    ; xchg bh, bl [raw: NASM encoding differs]
; 0BACB: 86da
    db 0x86, 0xDA    ; xchg dl, bl [raw: NASM encoding differs]
; 0BACD: d1e3
    shl bx, 1
; 0BACF: d0d2
    rcl dl, 1
; 0BAD1: d1e3
    shl bx, 1
; 0BAD3: d0d2
    rcl dl, 1
; 0BAD5: 895c06
    mov word [si + 6], bx
; 0BAD8: 895408
    mov word [si + 8], dx
; 0BADB: b40b
    mov ah, 0xb
; 0BADD: ebb8
    jmp short 0xba97
f_017E_B8DF:
; 0BADF: 50
    push ax
; 0BAE0: 1e
    push ds
; 0BAE1: 06
    push es
; 0BAE2: b8ca0b
    mov ax, 0xbca
; 0BAE5: 8ed8
    mov ds, ax
; 0BAE7: fc
    cld
; 0BAE8: 803eba5400
    cmp byte [0x54ba], 0
; 0BAED: 7f2f
    jg short 0xbb1e
; 0BAEF: ff06bf54
    inc word [0x54bf]
; 0BAF3: 7504
    jne short 0xbaf9
; 0BAF5: ff06c154
    inc word [0x54c1]
; 0BAF9: 803ed30000
    cmp byte [0xd3], 0
; 0BAFE: 781b
    js short 0xbb1b
; 0BB00: 803eba5300
    cmp byte [0x53ba], 0
; 0BB05: 7514
    jne short 0xbb1b
; 0BB07: ff0ee451
    dec word [0x51e4]
; 0BB0B: 790e
    jns short 0xbb1b
; 0BB0D: a13e14
    mov ax, word [0x143e]
; 0BB10: a3e451
    mov word [0x51e4], ax
; 0BB13: ff06cf00
    inc word [0xcf]
; 0BB17: fe06e651
    inc byte [0x51e6]
; 0BB1B: e80e00
    call 0xbb2c
; 0BB1E: 07
    pop es
; 0BB1F: fe0eb754
    dec byte [0x54b7]
; 0BB23: 7822
    js short 0xbb47
; 0BB25: 1f
    pop ds
; 0BB26: b020
    mov al, 0x20
; 0BB28: e620
    out 0x20, al
; 0BB2A: 58
    pop ax
; 0BB2B: cf
    iret
f_017E_B92C:
; 0BB2C: f606c03e10
    test byte [0x3ec0], 0x10
; 0BB31: 7513
    jne short 0xbb46
; 0BB33: 53
    push bx
; 0BB34: 51
    push cx
; 0BB35: ff1ec044
    call far [0x44c0]
; 0BB39: a2e35f
    mov byte [0x5fe3], al
; 0BB3C: 891ee45f
    mov word [0x5fe4], bx
; 0BB40: 890ee65f
    mov word [0x5fe6], cx
; 0BB44: 59
    pop cx
; 0BB45: 5b
    pop bx
; 0BB46: c3
    ret
; 0BB47: c606b7540a
    mov byte [0x54b7], 0xa
; 0BB4C: 1f
    pop ds
; 0BB4D: 58
    pop ax
; 0BB4E: eadfb80000
    jmp far 0:0xb8df
; 0BB53: e8ad00
    call 0xbc03
; 0BB56: eb61
    jmp short 0xbbb9
; 0BB58: 90
    nop
; 0BB59: 50
    push ax
; 0BB5A: 51
    push cx
; 0BB5B: 57
    push di
; 0BB5C: 1e
    push ds
; 0BB5D: b8ca0b
    mov ax, 0xbca
; 0BB60: 8ed8
    mov ds, ax
; 0BB62: fc
    cld
; 0BB63: e460
    in al, 0x60
; 0BB65: 3cff
    cmp al, 0xff
; 0BB67: 74ea
    je short 0xbb53
; 0BB69: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 0BB6B: 83e77f
    and di, 0x7f
; 0BB6E: 83ff5a
    cmp di, 0x5a
; 0BB71: 7346
    jae short 0xbbb9
; 0BB73: 81c7c454
    add di, 0x54c4
; 0BB77: 98
    db 0x98    ; cwde [raw: NASM encoding differs]
; 0BB78: f6d4
    not ah
; 0BB7A: 86c4
    db 0x86, 0xC4    ; xchg ah, al [raw: NASM encoding differs]
; 0BB7C: 8805
    mov byte [di], al
; 0BB7E: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 0BB80: 7437
    je short 0xbbb9
; 0BB82: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 0BB84: a22b55
    mov byte [0x552b], al
; 0BB87: 3c53
    cmp al, 0x53
; 0BB89: 750d
    jne short 0xbb98
; 0BB8B: a0fc54
    mov al, byte [0x54fc]
; 0BB8E: 0206e154
    add al, byte [0x54e1]
; 0BB92: 3cfe
    cmp al, 0xfe
; 0BB94: 7444
    je short 0xbbda
; 0BB96: b053
    mov al, 0x53
; 0BB98: 3c1f
    cmp al, 0x1f
; 0BB9A: 7512
    jne short 0xbbae
; 0BB9C: 803ee154ff
    cmp byte [0x54e1], 0xff
; 0BBA1: 750b
    jne short 0xbbae
; 0BBA3: 8036c03e10
    xor byte [0x3ec0], 0x10
; 0BBA8: 50
    push ax
; 0BBA9: ff1eb444
    call far [0x44b4]
; 0BBAD: 58
    pop ax
; 0BBAE: 3c2e
    cmp al, 0x2e
; 0BBB0: 7507
    jne short 0xbbb9
; 0BBB2: 803ee154ff
    cmp byte [0x54e1], 0xff
; 0BBB7: 7426
    je short 0xbbdf
; 0BBB9: 3c70
    cmp al, 0x70
; 0BBBB: 7314
    jae short 0xbbd1
; 0BBBD: e461
    in al, 0x61
; 0BBBF: 0c80
    or al, 0x80
; 0BBC1: e661
    out 0x61, al
; 0BBC3: 247f
    and al, 0x7f
; 0BBC5: e661
    out 0x61, al
; 0BBC7: b020
    mov al, 0x20
; 0BBC9: fa
    cli
; 0BBCA: e620
    out 0x20, al
; 0BBCC: 1f
    pop ds
; 0BBCD: 5f
    pop di
; 0BBCE: 59
    pop cx
; 0BBCF: 58
    pop ax
; 0BBD0: cf
    iret
; 0BBD1: 1f
    pop ds
; 0BBD2: 5f
    pop di
; 0BBD3: 59
    pop cx
; 0BBD4: 58
    pop ax
; 0BBD5: ea59b90000
    jmp far 0:0xb959
; 0BBDA: eaf0ff00f0
    jmp far 0xf000:0xfff0
; 0BBDF: 803eba5400
    cmp byte [0x54ba], 0
; 0BBE4: 75d3
    jne short 0xbbb9
; 0BBE6: fe06ba54
    inc byte [0x54ba]
; 0BBEA: e461
    in al, 0x61
; 0BBEC: 0c80
    or al, 0x80
; 0BBEE: e661
    out 0x61, al
; 0BBF0: 247c
    and al, 0x7c
; 0BBF2: e661
    out 0x61, al
; 0BBF4: b020
    mov al, 0x20
; 0BBF6: fa
    cli
; 0BBF7: e620
    out 0x20, al
; 0BBF9: 53
    push bx
; 0BBFA: 52
    push dx
; 0BBFB: 56
    push si
; 0BBFC: 55
    push bp
; 0BBFD: 06
    push es
; 0BBFE: 1e
    push ds
; 0BBFF: 07
    pop es
; 0BC00: e94a46
    jmp near 0x24d
; 0BC03: 06
    push es
; 0BC04: 1e
    push ds
; 0BC05: 07
    pop es
; 0BC06: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0BC08: a22b55
    mov byte [0x552b], al
; 0BC0B: bfc454
    mov di, 0x54c4
; 0BC0E: b96700
    mov cx, 0x67
; 0BC11: f3aa
    rep stosb
; 0BC13: 07
    pop es
; 0BC14: c3
    ret
f_017E_BA15:
; 0BC15: 8936bd54
    mov word [0x54bd], si
; 0BC19: d1e6
    shl si, 1
; 0BC1B: 8bb4a742
    mov si, word [si + 0x42a7]
; 0BC1F: ad
    lodsw
; 0BC20: 8bd6
    db 0x8B, 0xD6    ; mov dx, si [raw: NASM encoding differs]
; 0BC22: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 0BC24: 740c
    je short 0xbc32
; 0BC26: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 0BC28: 52
    push dx
; 0BC29: e84f00
    call 0xbc7b
; 0BC2C: 5a
    pop dx
; 0BC2D: e80200
    call 0xbc32
; 0BC30: eb29
    jmp short 0xbc5b
f_017E_BA32:
; 0BC32: a1bd54
    mov ax, word [0x54bd]
; 0BC35: 3a06b654
    cmp al, byte [0x54b6]
; 0BC39: 7305
    jae short 0xbc40
; 0BC3B: e81ffb
    call 0xb75d
; 0BC3E: 720f
    jb short 0xbc4f
; 0BC40: e81501
    call 0xbd58
; 0BC43: a1bd54
    mov ax, word [0x54bd]
; 0BC46: 3a06b654
    cmp al, byte [0x54b6]
; 0BC4A: 7303
    jae short 0xbc4f
; 0BC4C: e82bfa
    call 0xb67a
; 0BC4F: e97c01
    jmp near 0xbdce
f_017E_BA52:
; 0BC52: c436ac54
    les si, [0x54ac]
; 0BC56: 8935
    mov word [di], si
; 0BC58: 8c4502
    mov word [di + 2], es
f_017E_BA5B:
; 0BC5B: 8bc1
    db 0x8B, 0xC1    ; mov ax, cx [raw: NASM encoding differs]
; 0BC5D: 050f00
    db 0x05, 0x0F, 0x00    ; add ax, 0xf [raw: NASM encoding differs]
; 0BC60: d1d8
    rcr ax, 1
; 0BC62: d1e8
    shr ax, 1
; 0BC64: d1e8
    shr ax, 1
; 0BC66: d1e8
    shr ax, 1
; 0BC68: 0106ae54
    add word [0x54ae], ax
; 0BC6C: 50
    push ax
; 0BC6D: a1ae54
    mov ax, word [0x54ae]
; 0BC70: 3b06b054
    cmp ax, word [0x54b0]
; 0BC74: 58
    pop ax
; 0BC75: 7701
    ja short 0xbc78
; 0BC77: c3
    ret
; 0BC78: e9b700
    jmp near 0xbd32
f_017E_BA7B:
; 0BC7B: c43eac54
    les di, [0x54ac]
; 0BC7F: 8cc0
    mov ax, es
; 0BC81: 03c1
    db 0x03, 0xC1    ; add ax, cx [raw: NASM encoding differs]
; 0BC83: 3b06b054
    cmp ax, word [0x54b0]
; 0BC87: 7301
    jae short 0xbc8a
; 0BC89: c3
    ret
; 0BC8A: e80200
    call 0xbc8f
; 0BC8D: ebec
    jmp short 0xbc7b
f_017E_BA8F:
; 0BC8F: 51
    push cx
; 0BC90: 8b2ecf00
    mov bp, word [0xcf]
; 0BC94: be635e
    mov si, 0x5e63
; 0BC97: bf5b5f
    mov di, 0x5f5b
; 0BC9A: b93d00
    mov cx, 0x3d
; 0BC9D: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 0BC9F: 8bda
    db 0x8B, 0xDA    ; mov bx, dx [raw: NASM encoding differs]
; 0BCA1: 83c702
    add di, 2
; 0BCA4: 83c604
    add si, 4
; 0BCA7: 8b4402
    mov ax, word [si + 2]
; 0BCAA: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 0BCAC: 740c
    je short 0xbcba
; 0BCAE: 8bc5
    db 0x8B, 0xC5    ; mov ax, bp [raw: NASM encoding differs]
; 0BCB0: 2b05
    sub ax, word [di]
; 0BCB2: 3bc2
    db 0x3B, 0xC2    ; cmp ax, dx [raw: NASM encoding differs]
; 0BCB4: 7204
    jb short 0xbcba
; 0BCB6: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 0BCB8: 8bde
    db 0x8B, 0xDE    ; mov bx, si [raw: NASM encoding differs]
; 0BCBA: e2e5
    loop short 0xbca1
; 0BCBC: 0bdb
    db 0x0B, 0xDB    ; or bx, bx [raw: NASM encoding differs]
; 0BCBE: 7471
    je short 0xbd31
; 0BCC0: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 0BCC2: 875702
    xchg word [bx + 2], dx
; 0BCC5: be695e
    mov si, 0x5e69
; 0BCC8: b93d00
    mov cx, 0x3d
; 0BCCB: bb0080
    mov bx, 0x8000
; 0BCCE: ad
    lodsw
; 0BCCF: 83c602
    add si, 2
; 0BCD2: 2bc2
    db 0x2B, 0xC2    ; sub ax, dx [raw: NASM encoding differs]
; 0BCD4: 7206
    jb short 0xbcdc
; 0BCD6: 3bc3
    db 0x3B, 0xC3    ; cmp ax, bx [raw: NASM encoding differs]
; 0BCD8: 7302
    jae short 0xbcdc
; 0BCDA: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 0BCDC: e2f0
    loop short 0xbcce
; 0BCDE: 0bdb
    db 0x0B, 0xDB    ; or bx, bx [raw: NASM encoding differs]
; 0BCE0: 7849
    js short 0xbd2b
; 0BCE2: be655e
    mov si, 0x5e65
; 0BCE5: b93d00
    mov cx, 0x3d
; 0BCE8: 83c604
    add si, 4
; 0BCEB: 8b04
    mov ax, word [si]
; 0BCED: 3bc2
    db 0x3B, 0xC2    ; cmp ax, dx [raw: NASM encoding differs]
; 0BCEF: 7204
    jb short 0xbcf5
; 0BCF1: 2bc3
    db 0x2B, 0xC3    ; sub ax, bx [raw: NASM encoding differs]
; 0BCF3: 8904
    mov word [si], ax
; 0BCF5: e2f1
    loop short 0xbce8
; 0BCF7: 8ec2
    mov es, dx
; 0BCF9: 03d3
    db 0x03, 0xD3    ; add dx, bx [raw: NASM encoding differs]
; 0BCFB: 8eda
    mov ds, dx
; 0BCFD: 33f6
    db 0x33, 0xF6    ; xor si, si [raw: NASM encoding differs]
; 0BCFF: 8bfe
    db 0x8B, 0xFE    ; mov di, si [raw: NASM encoding differs]
; 0BD01: 36a1ae54
    mov ax, word ss:[0x54ae]
; 0BD05: 2bc2
    db 0x2B, 0xC2    ; sub ax, dx [raw: NASM encoding differs]
; 0BD07: 3d0010
    cmp ax, 0x1000
; 0BD0A: 760d
    jbe short 0xbd19
; 0BD0C: b90080
    mov cx, 0x8000
; 0BD0F: f3a5
    rep movsw
; 0BD11: 8cc2
    mov dx, es
; 0BD13: 81c20010
    add dx, 0x1000
; 0BD17: ebde
    jmp short 0xbcf7
; 0BD19: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 0BD1B: d1e1
    shl cx, 1
; 0BD1D: d1e1
    shl cx, 1
; 0BD1F: d1e1
    shl cx, 1
; 0BD21: f3a5
    rep movsw
; 0BD23: 16
    push ss
; 0BD24: 1f
    pop ds
; 0BD25: 291eae54
    sub word [0x54ae], bx
; 0BD29: 59
    pop cx
; 0BD2A: c3
    ret
; 0BD2B: 8916ae54
    mov word [0x54ae], dx
; 0BD2F: 59
    pop cx
; 0BD30: c3
    ret
; 0BD31: 59
    pop cx
; 0BD32: e8bbd8
    call 0x95f0
; 0BD35: e8d7d8
    call 0x960f
; 0BD38: e83be1
    call 0x9e76
; 0BD3B: bb1400
    mov bx, 0x14
; 0BD3E: 8bd3
    db 0x8B, 0xD3    ; mov dx, bx [raw: NASM encoding differs]
; 0BD40: b90f00
    mov cx, 0xf
; 0BD43: b89a00
    mov ax, 0x9a
; 0BD46: e851e2
    call 0x9f9a
; 0BD49: c70633600000
    mov word [0x6033], 0
; 0BD4F: b8ffff
    mov ax, 0xffff
; 0BD52: e881ed
    call 0xaad6
; 0BD55: e9f544
    jmp near 0x24d
f_017E_BB58:
; 0BD58: 52
    push dx
; 0BD59: 57
    push di
; 0BD5A: 06
    push es
; 0BD5B: b8003d
    mov ax, 0x3d00
; 0BD5E: cd21
    int 0x21
; 0BD60: 7305
    jae short 0xbd67
; 0BD62: e84900
    call 0xbdae
; 0BD65: ebf4
    jmp short 0xbd5b
; 0BD67: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 0BD69: 1e
    push ds
; 0BD6A: 8cc0
    mov ax, es
; 0BD6C: 8ed8
    mov ds, ax
; 0BD6E: b9ffff
    mov cx, 0xffff
; 0BD71: 8bd7
    db 0x8B, 0xD7    ; mov dx, di [raw: NASM encoding differs]
; 0BD73: b43f
    mov ah, 0x3f
; 0BD75: cd21
    int 0x21
; 0BD77: 1f
    pop ds
; 0BD78: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 0BD7A: 9c
    pushf
; 0BD7B: b43e
    mov ah, 0x3e
; 0BD7D: cd21
    int 0x21
; 0BD7F: 9d
    popf
; 0BD80: 07
    pop es
; 0BD81: 5f
    pop di
; 0BD82: 5a
    pop dx
; 0BD83: 72d3
    jb short 0xbd58
; 0BD85: a0bb54
    mov al, byte [0x54bb]
; 0BD88: e82e00
    call 0xbdb9
; 0BD8B: f8
    clc
; 0BD8C: c3
    ret
; 0BD8D: 51
    push cx
; 0BD8E: b43c
    mov ah, 0x3c
; 0BD90: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 0BD92: cd21
    int 0x21
; 0BD94: 59
    pop cx
; 0BD95: 7216
    jb short 0xbdad
; 0BD97: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 0BD99: 1e
    push ds
; 0BD9A: 8cc0
    mov ax, es
; 0BD9C: 8ed8
    mov ds, ax
; 0BD9E: 8bd7
    db 0x8B, 0xD7    ; mov dx, di [raw: NASM encoding differs]
; 0BDA0: b440
    mov ah, 0x40
; 0BDA2: cd21
    int 0x21
; 0BDA4: 1f
    pop ds
; 0BDA5: 2bc1
    db 0x2B, 0xC1    ; sub ax, cx [raw: NASM encoding differs]
; 0BDA7: 9c
    pushf
; 0BDA8: b43e
    mov ah, 0x3e
; 0BDAA: cd21
    int 0x21
; 0BDAC: 9d
    popf
; 0BDAD: c3
    ret
; 0BDAE: a0bc54
    mov al, byte [0x54bc]
; 0BDB1: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 0BDB3: fec8
    dec al
; 0BDB5: 3c02
    cmp al, 2
; 0BDB7: 780c
    js short 0xbdc5
f_017E_BBB9:
; 0BDB9: 52
    push dx
; 0BDBA: a2bc54
    mov byte [0x54bc], al
; 0BDBD: 8ad0
    db 0x8A, 0xD0    ; mov dl, al [raw: NASM encoding differs]
; 0BDBF: b40e
    mov ah, 0xe
; 0BDC1: cd21
    int 0x21
; 0BDC3: 5a
    pop dx
; 0BDC4: c3
    ret
; 0BDC5: a0bb54
    mov al, byte [0x54bb]
; 0BDC8: e8eeff
    call 0xbdb9
; 0BDCB: e97f44
    jmp near 0x24d
; 0BDCE: 51
    push cx
; 0BDCF: 57
    push di
; 0BDD0: 1e
    push ds
; 0BDD1: 06
    push es
; 0BDD2: 1f
    pop ds
; 0BDD3: 8bd7
    db 0x8B, 0xD7    ; mov dx, di [raw: NASM encoding differs]
; 0BDD5: 03d1
    db 0x03, 0xD1    ; add dx, cx [raw: NASM encoding differs]
; 0BDD7: b90600
    mov cx, 6
; 0BDDA: 8bf7
    db 0x8B, 0xF7    ; mov si, di [raw: NASM encoding differs]
; 0BDDC: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0BDDE: ac
    lodsb
; 0BDDF: 02e0
    db 0x02, 0xE0    ; add ah, al [raw: NASM encoding differs]
; 0BDE1: e2fb
    loop short 0xbdde
; 0BDE3: 80fcab
    cmp ah, 0xab
; 0BDE6: 750a
    jne short 0xbdf2
; 0BDE8: 8bf7
    db 0x8B, 0xF7    ; mov si, di [raw: NASM encoding differs]
; 0BDEA: ad
    lodsw
; 0BDEB: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 0BDED: ac
    lodsb
; 0BDEE: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 0BDF0: 740f
    je short 0xbe01
; 0BDF2: f9
    stc
; 0BDF3: 1f
    pop ds
; 0BDF4: 5f
    pop di
; 0BDF5: 59
    pop cx
; 0BDF6: c3
    ret
    db 0x51, 0x57, 0x1E, 0x83, 0xC6, 0x06, 0x33, 0xED, 0xEB, 0x28    ; 0BDF7:

; 0BE01: ad
    lodsw
; 0BE02: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 0BE04: 83ee05
    sub si, 5
; 0BE07: 8bee
    db 0x8B, 0xEE    ; mov bp, si [raw: NASM encoding differs]
; 0BE09: 03fe
    db 0x03, 0xFE    ; add di, si [raw: NASM encoding differs]
; 0BE0B: 83c710
    add di, 0x10
; 0BE0E: 03f1
    db 0x03, 0xF1    ; add si, cx [raw: NASM encoding differs]
; 0BE10: 4e
    dec si
; 0BE11: 4f
    dec di
; 0BE12: 83e906
    sub cx, 6
; 0BE15: fd
    std
; 0BE16: d1e9
    shr cx, 1
; 0BE18: 7301
    jae short 0xbe1b
; 0BE1A: a4
    movsb
; 0BE1B: 4e
    dec si
; 0BE1C: 4f
    dec di
; 0BE1D: f3a5
    rep movsw
; 0BE1F: fc
    cld
; 0BE20: 8bf7
    db 0x8B, 0xF7    ; mov si, di [raw: NASM encoding differs]
; 0BE22: 83c602
    add si, 2
; 0BE25: 8bfd
    db 0x8B, 0xFD    ; mov di, bp [raw: NASM encoding differs]
; 0BE27: 33ed
    db 0x33, 0xED    ; xor bp, bp [raw: NASM encoding differs]
; 0BE29: d1ed
    shr bp, 1
; 0BE2B: 7405
    je short 0xbe32
; 0BE2D: 730b
    jae short 0xbe3a
; 0BE2F: a4
    movsb
; 0BE30: ebf7
    jmp short 0xbe29
; 0BE32: ad
    lodsw
; 0BE33: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 0BE35: f9
    stc
; 0BE36: d1dd
    rcr bp, 1
; 0BE38: 72f5
    jb short 0xbe2f
; 0BE3A: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 0BE3C: d1ed
    shr bp, 1
; 0BE3E: 7506
    jne short 0xbe46
; 0BE40: ad
    lodsw
; 0BE41: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 0BE43: f9
    stc
; 0BE44: d1dd
    rcr bp, 1
; 0BE46: 722e
    jb short 0xbe76
; 0BE48: d1ed
    shr bp, 1
; 0BE4A: 7506
    jne short 0xbe52
; 0BE4C: ad
    lodsw
; 0BE4D: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 0BE4F: f9
    stc
; 0BE50: d1dd
    rcr bp, 1
; 0BE52: d1d1
    rcl cx, 1
; 0BE54: d1ed
    shr bp, 1
; 0BE56: 7506
    jne short 0xbe5e
; 0BE58: ad
    lodsw
; 0BE59: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 0BE5B: f9
    stc
; 0BE5C: d1dd
    rcr bp, 1
; 0BE5E: d1d1
    rcl cx, 1
; 0BE60: ac
    lodsb
; 0BE61: b4ff
    mov ah, 0xff
; 0BE63: 03c7
    db 0x03, 0xC7    ; add ax, di [raw: NASM encoding differs]
; 0BE65: 96
    xchg si, ax
; 0BE66: 8cdb
    mov bx, ds
; 0BE68: 8cc2
    mov dx, es
; 0BE6A: 8eda
    mov ds, dx
; 0BE6C: 41
    inc cx
; 0BE6D: 41
    inc cx
; 0BE6E: f3a4
    rep movsb
; 0BE70: 8edb
    mov ds, bx
; 0BE72: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 0BE74: ebb3
    jmp short 0xbe29
; 0BE76: ad
    lodsw
; 0BE77: 8ac8
    db 0x8A, 0xC8    ; mov cl, al [raw: NASM encoding differs]
; 0BE79: d1e8
    shr ax, 1
; 0BE7B: d1e8
    shr ax, 1
; 0BE7D: d1e8
    shr ax, 1
; 0BE7F: 80cce0
    or ah, 0xe0
; 0BE82: 80e107
    and cl, 7
; 0BE85: 75dc
    jne short 0xbe63
; 0BE87: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 0BE89: ac
    lodsb
; 0BE8A: 8ac8
    db 0x8A, 0xC8    ; mov cl, al [raw: NASM encoding differs]
; 0BE8C: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 0BE8E: 0ac9
    db 0x0A, 0xC9    ; or cl, cl [raw: NASM encoding differs]
; 0BE90: 75d1
    jne short 0xbe63
; 0BE92: f9
    stc
; 0BE93: 8bcf
    db 0x8B, 0xCF    ; mov cx, di [raw: NASM encoding differs]
; 0BE95: 1f
    pop ds
; 0BE96: 5f
    pop di
; 0BE97: 83c402
    add sp, 2
; 0BE9A: 2bcf
    db 0x2B, 0xCF    ; sub cx, di [raw: NASM encoding differs]
; 0BE9C: c3
    ret
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x0A, 0x20, 0x80, 0x01, 0x20, 0x00, 0x00, 0x0A, 0x00, 0x00, 0x00    ; 0BE9D:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 0BEAD:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x03, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 0BEBD:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 0BECD:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 0BEDD:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 0BEED:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 0BEFD:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 0BF0D:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 0BF1D:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x32, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 0BF2D:
    db 0xC3, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 0BF3D:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x00, 0xFF, 0xFF, 0x00, 0x00    ; 0BF4D:
    db 0x00, 0xFF, 0xFF, 0x00, 0x00, 0x00, 0xFF, 0xFF, 0x00, 0x00, 0x00, 0xFF, 0xFF, 0x00, 0x00, 0x00    ; 0BF5D:
    db 0x00, 0x00, 0x02, 0x00, 0x00, 0x00, 0xFF, 0x00, 0x02, 0x01, 0x15, 0x19, 0xFC, 0xFF, 0x00, 0x00    ; 0BF6D:
    db 0x20, 0x00, 0x10, 0x5A, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x01, 0x00    ; 0BF7D:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x01, 0x02, 0xCB, 0x3D, 0xC2, 0xFF, 0x00, 0x00, 0x30, 0x00, 0x00    ; 0BF8D:
    db 0x5A, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 0BF9D:
    db 0x00, 0x00, 0x01, 0x03, 0xD0, 0x26, 0xD5, 0xFF, 0x00, 0x00, 0x28, 0x21, 0x80, 0x5A, 0x00, 0x00    ; 0BFAD:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0xB4, 0x00, 0x02, 0x03, 0x03, 0x03, 0x03, 0x00, 0x00, 0x00, 0x01    ; 0BFBD:
    db 0x04, 0x37, 0x1B, 0xE0, 0xFF, 0x00, 0x00, 0x29, 0x24, 0x80, 0x5A, 0x00, 0x00, 0x00, 0x00, 0x00    ; 0BFCD:
    db 0x00, 0x00, 0xC8, 0x00, 0x02, 0x02, 0x03, 0x03, 0x03, 0x00, 0x00, 0x00, 0x01, 0x05, 0x0C, 0x33    ; 0BFDD:
    db 0xD9, 0xFF, 0x00, 0x00, 0x2A, 0x1B, 0x80, 0x5A, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x2D    ; 0BFED:
    db 0x00, 0x02, 0x02    ; 0BFFD:

