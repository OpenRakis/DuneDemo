; 09 tile - DUNEDEM.EXE file offsets 0x09000..0x09FFF
;
; Part of the byte-exact NASM reconstruction of dunedemo\DUNEDEM.EXE
; (SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,
; 66,404 bytes). Concatenated in asm-re\order.txt order; build.bat verifies
; the result is byte-identical to build\unpacked.exe.
;
; Tile contents: file 0x09000..0x09FFF
;   = code segment 017E offsets 0x8E00..0x9DFF
;   (1534 instruction lines, 42 db lines in the raw generated tile).
;
; Naming: function entries use the f_017E_<offset> convention from
; c-re\src\funcs.h; semantic renames are layered on as each function is
; understood. Offsets in comments are FILE offsets (the byte authority).
[bits 16]
org 0x9000

; 09000: 3bc1
    db 0x3B, 0xC1    ; cmp ax, cx [raw: NASM encoding differs]
; 09002: 7f02
    jg short 0x9006
; 09004: 8bc1
    db 0x8B, 0xC1    ; mov ax, cx [raw: NASM encoding differs]
; 09006: a3043b
    mov word [0x3b04], ax
; 09009: 1e
    push ds
; 0900A: 07
    pop es
; 0900B: bf0da6
    mov di, 0xa60d
; 0900E: bb6200
    mov bx, 0x62
; 09011: b9c400
    mov cx, 0xc4
; 09014: a1043b
    mov ax, word [0x3b04]
; 09017: 03c3
    db 0x03, 0xC3    ; add ax, bx [raw: NASM encoding differs]
; 09019: 3bc3
    db 0x3B, 0xC3    ; cmp ax, bx [raw: NASM encoding differs]
; 0901B: 7e14
    jle short 0x9031
; 0901D: f7db
    neg bx
; 0901F: 02c3
    db 0x02, 0xC3    ; add al, bl [raw: NASM encoding differs]
; 09021: 02c3
    db 0x02, 0xC3    ; add al, bl [raw: NASM encoding differs]
; 09023: fec8
    dec al
; 09025: ab
    stosw
; 09026: 3ac3
    db 0x3A, 0xC3    ; cmp al, bl [raw: NASM encoding differs]
; 09028: 7e02
    jle short 0x902c
; 0902A: e2f7
    loop short 0x9023
; 0902C: f7db
    neg bx
; 0902E: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 09030: 49
    dec cx
; 09031: ab
    stosw
; 09032: fec8
    dec al
; 09034: 7802
    js short 0x9038
; 09036: e2f9
    loop short 0x9031
; 09038: 49
    dec cx
; 09039: 7e15
    jle short 0x9050
; 0903B: f7d8
    neg ax
; 0903D: ab
    stosw
; 0903E: fec0
    inc al
; 09040: 3ac3
    db 0x3A, 0xC3    ; cmp al, bl [raw: NASM encoding differs]
; 09042: 7f02
    jg short 0x9046
; 09044: e2f7
    loop short 0x903d
; 09046: 49
    dec cx
; 09047: 7e07
    jle short 0x9050
; 09049: f6d8
    neg al
; 0904B: fec0
    inc al
; 0904D: ab
    stosw
; 0904E: e2fb
    loop short 0x904b
; 09050: c3
    ret
; 09051: bee263
    mov si, 0x63e2
; 09054: b88e01
    mov ax, 0x18e
; 09057: f7e2
    mul dx
; 09059: 8914
    mov word [si], dx
; 0905B: c744020000
    mov word [si + 2], 0
; 09060: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 09062: 3d2000
    db 0x3D, 0x20, 0x00    ; cmp ax, 0x20 [raw: NASM encoding differs]
; 09065: 7303
    jae short 0x906a
; 09067: b82000
    mov ax, 0x20
; 0906A: 3de0ff
    db 0x3D, 0xE0, 0xFF    ; cmp ax, 0xffe0 [raw: NASM encoding differs]
; 0906D: 7203
    jb short 0x9072
; 0906F: b8e0ff
    mov ax, 0xffe0
; 09072: a3043b
    mov word [0x3b04], ax
; 09075: e85aff
    call 0x8fd2
; 09078: eb8f
    jmp short 0x9009
; 0907A: e8a1a3
    call 0x341e
; 0907D: b88e01
    mov ax, 0x18e
; 09080: f7e2
    mul dx
; 09082: 8b2ee063
    mov bp, word [0x63e0]
; 09086: 03ed
    db 0x03, 0xED    ; add bp, bp [raw: NASM encoding differs]
; 09088: 2b16e263
    sub dx, word [0x63e2]
; 0908C: e8d7fb
    call 0x8c66
; 0908F: b90100
    mov cx, 1
; 09092: b82000
    mov ax, 0x20
; 09095: 3bd0
    db 0x3B, 0xD0    ; cmp dx, ax [raw: NASM encoding differs]
; 09097: 7c03
    jl short 0x909c
; 09099: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 0909B: 41
    inc cx
; 0909C: f7d8
    neg ax
; 0909E: 3bd0
    db 0x3B, 0xD0    ; cmp dx, ax [raw: NASM encoding differs]
; 090A0: 7f03
    jg short 0x90a5
; 090A2: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 090A4: 41
    inc cx
; 090A5: 2b1e043b
    sub bx, word [0x3b04]
; 090A9: b81800
    mov ax, 0x18
; 090AC: 3bd8
    db 0x3B, 0xD8    ; cmp bx, ax [raw: NASM encoding differs]
; 090AE: 7c03
    jl short 0x90b3
; 090B0: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 090B2: 41
    inc cx
; 090B3: f7d8
    neg ax
; 090B5: 3bd8
    db 0x3B, 0xD8    ; cmp bx, ax [raw: NASM encoding differs]
; 090B7: 7f03
    jg short 0x90bc
; 090B9: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 090BB: 41
    inc cx
; 090BC: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 090BE: 51
    push cx
; 090BF: 53
    push bx
; 090C0: e8f9fe
    call 0x8fbc
; 090C3: 58
    pop ax
; 090C4: e82aff
    call 0x8ff1
; 090C7: e89dfe
    call 0x8f67
; 090CA: 59
    pop cx
; 090CB: e2ad
    loop short 0x907a
; 090CD: c3
    ret
; 090CE: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 090D0: 803e773900
    cmp byte [0x3977], 0
; 090D5: 75f6
    jne short 0x90cd
; 090D7: e844a3
    call 0x341e
; 090DA: 83ec0a
    sub sp, 0xa
; 090DD: 8bec
    db 0x8B, 0xEC    ; mov bp, sp [raw: NASM encoding differs]
; 090DF: c746000000
    mov word [bp], 0
; 090E4: d1e3
    shl bx, 1
; 090E6: d1e3
    shl bx, 1
; 090E8: d1e3
    shl bx, 1
; 090EA: 7906
    jns short 0x90f2
; 090EC: c64601ff
    mov byte [bp + 1], 0xff
; 090F0: f7db
    neg bx
; 090F2: 8b8fe063
    mov cx, word [bx + 0x63e0]
; 090F6: 8bc1
    db 0x8B, 0xC1    ; mov ax, cx [raw: NASM encoding differs]
; 090F8: 03c0
    db 0x03, 0xC0    ; add ax, ax [raw: NASM encoding differs]
; 090FA: f7e2
    mul dx
; 090FC: 03c0
    db 0x03, 0xC0    ; add ax, ax [raw: NASM encoding differs]
; 090FE: 83d200
    adc dx, 0
; 09101: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 09103: 2b97e263
    sub dx, word [bx + 0x63e2]
; 09107: 7904
    jns short 0x910d
; 09109: f7da
    neg dx
; 0910B: f7d0
    not ax
; 0910D: 3bd1
    db 0x3B, 0xD1    ; cmp dx, cx [raw: NASM encoding differs]
; 0910F: 7208
    jb short 0x9119
; 09111: 2bd1
    db 0x2B, 0xD1    ; sub dx, cx [raw: NASM encoding differs]
; 09113: 2bd1
    db 0x2B, 0xD1    ; sub dx, cx [raw: NASM encoding differs]
; 09115: f7da
    neg dx
; 09117: f7d0
    not ax
; 09119: d1e9
    shr cx, 1
; 0911B: 3bd1
    db 0x3B, 0xD1    ; cmp dx, cx [raw: NASM encoding differs]
; 0911D: 720a
    jb short 0x9129
; 0911F: c6460080
    mov byte [bp], 0x80
; 09123: 2bd1
    db 0x2B, 0xD1    ; sub dx, cx [raw: NASM encoding differs]
; 09125: 2bd1
    db 0x2B, 0xD1    ; sub dx, cx [raw: NASM encoding differs]
; 09127: f7da
    neg dx
; 09129: 884604
    mov byte [bp + 4], al
; 0912C: d1eb
    shr bx, 1
; 0912E: d1eb
    shr bx, 1
; 09130: 1e
    push ds
; 09131: 07
    pop es
; 09132: bfd073
    mov di, 0x73d0
; 09135: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 09137: b96400
    mov cx, 0x64
; 0913A: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 0913C: f2ae
    repne scasb
; 0913E: 7516
    jne short 0x9156
; 09140: 41
    inc cx
; 09141: 3a5563
    cmp dl, byte [di + 0x63]
; 09144: 7613
    jbe short 0x9159
; 09146: 894e02
    mov word [bp + 2], cx
; 09149: 43
    inc bx
; 0914A: 81c7c700
    add di, 0xc7
; 0914E: 81ffd1a5
    cmp di, 0xa5d1
; 09152: 72e8
    jb short 0x913c
; 09154: eb6c
    jmp short 0x91c2
; 09156: 8b4e02
    mov cx, word [bp + 2]
; 09159: b86400
    mov ax, 0x64
; 0915C: 2bc1
    db 0x2B, 0xC1    ; sub ax, cx [raw: NASM encoding differs]
; 0915E: 895e02
    mov word [bp + 2], bx
; 09161: 8b4e00
    mov cx, word [bp]
; 09164: 8ae5
    db 0x8A, 0xE5    ; mov ah, ch [raw: NASM encoding differs]
; 09166: 0ac9
    db 0x0A, 0xC9    ; or cl, cl [raw: NASM encoding differs]
; 09168: 7902
    jns short 0x916c
; 0916A: f6d8
    neg al
; 0916C: bf51a6
    mov di, 0xa651
; 0916F: b98000
    mov cx, 0x80
; 09172: f2af
    repne scasw
; 09174: 754c
    jne short 0x91c2
; 09176: 32c0
    db 0x32, 0xC0    ; xor al, al [raw: NASM encoding differs]
; 09178: 81efd3a6
    sub di, 0xa6d3
; 0917C: 7904
    jns short 0x9182
; 0917E: f7df
    neg di
; 09180: f6d0
    not al
; 09182: 884605
    mov byte [bp + 5], al
; 09185: bb3600
    mov bx, 0x36
; 09188: 8bc7
    db 0x8B, 0xC7    ; mov ax, di [raw: NASM encoding differs]
; 0918A: d1e8
    shr ax, 1
; 0918C: bef666
    mov si, 0x66f6
; 0918F: 8b5602
    mov dx, word [bp + 2]
; 09192: 8ac8
    db 0x8A, 0xC8    ; mov cl, al [raw: NASM encoding differs]
; 09194: b5ff
    mov ch, 0xff
; 09196: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 09198: ac
    lodsb
; 09199: fec0
    inc al
; 0919B: 7420
    je short 0x91bd
; 0919D: f6d8
    neg al
; 0919F: 3ac2
    db 0x3A, 0xC2    ; cmp al, dl [raw: NASM encoding differs]
; 091A1: 761a
    jbe short 0x91bd
; 091A3: 8bfe
    db 0x8B, 0xFE    ; mov di, si [raw: NASM encoding differs]
; 091A5: 03f0
    db 0x03, 0xF0    ; add si, ax [raw: NASM encoding differs]
; 091A7: 03fa
    db 0x03, 0xFA    ; add di, dx [raw: NASM encoding differs]
; 091A9: 8a05
    mov al, byte [di]
; 091AB: 2ac1
    db 0x2A, 0xC1    ; sub al, cl [raw: NASM encoding differs]
; 091AD: 3ac5
    db 0x3A, 0xC5    ; cmp al, ch [raw: NASM encoding differs]
; 091AF: 7309
    jae short 0x91ba
; 091B1: 8ae8
    db 0x8A, 0xE8    ; mov ch, al [raw: NASM encoding differs]
; 091B3: 895e06
    mov word [bp + 6], bx
; 091B6: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 091B8: 740e
    je short 0x91c8
; 091BA: 4b
    dec bx
; 091BB: 75db
    jne short 0x9198
; 091BD: 80fd02
    cmp ch, 2
; 091C0: 7606
    jbe short 0x91c8
; 091C2: 83c40a
    add sp, 0xa
; 091C5: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 091C7: c3
    ret
; 091C8: 8b4604
    mov ax, word [bp + 4]
; 091CB: 8b5e06
    mov bx, word [bp + 6]
; 091CE: 83eb36
    sub bx, 0x36
; 091D1: 0ae4
    db 0x0A, 0xE4    ; or ah, ah [raw: NASM encoding differs]
; 091D3: 7402
    je short 0x91d7
; 091D5: f7db
    neg bx
; 091D7: 83c34f
    add bx, 0x4f
; 091DA: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 091DC: 7402
    je short 0x91e0
; 091DE: f7da
    neg dx
; 091E0: 81c2a000
    add dx, 0xa0
; 091E4: 83c40a
    add sp, 0xa
; 091E7: c3
    ret
; 091E8: e80504
    call 0x95f0
; 091EB: e8b204
    call 0x96a0
; 091EE: b83600
    mov ax, 0x36
; 091F1: e86505
    call 0x9759
; 091F4: 262a5c02
    sub bl, byte es:[si + 2]
; 091F8: e99905
    jmp near 0x9794
; 091FB: e82510
    call 0xa223
; 091FE: 81fd6537
    cmp bp, 0x3765
; 09202: 7404
    je short 0x9208
; 09204: 81fd7d37
    cmp bp, 0x377d
; 09208: 751f
    jne short 0x9229
; 0920A: e81d00
    call 0x922a
; 0920D: 7209
    jb short 0x9218
; 0920F: 81fd6537
    cmp bp, 0x3765
; 09213: 7414
    je short 0x9229
; 09215: e905fd
    jmp near 0x8f1d
; 09218: 81fd7d37
    cmp bp, 0x377d
; 0921C: 740b
    je short 0x9229
; 0921E: bd7d37
    mov bp, 0x377d
; 09221: bbaaa4
    mov bx, 0xa4aa
; 09224: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 09226: e9190f
    jmp near 0xa142
; 09229: c3
    ret
; 0922A: 83ea60
    sub dx, 0x60
; 0922D: f5
    cmc
; 0922E: 730f
    jae short 0x923f
; 09230: 81fa8000
    cmp dx, 0x80
; 09234: 7309
    jae short 0x923f
; 09236: 83eb19
    sub bx, 0x19
; 09239: f5
    cmc
; 0923A: 7303
    jae short 0x923f
; 0923C: 83fb6d
    cmp bx, 0x6d
; 0923F: c3
    ret
    db 0x53, 0x52, 0xE8, 0xE5, 0xFF, 0x73, 0x13, 0xE8, 0xB4, 0x00, 0x73, 0x0E, 0xA3, 0x30, 0x20, 0x89    ; 09240:
    db 0x1E, 0x32, 0x20, 0xE8, 0x11, 0xFD, 0x5A, 0x5B, 0xEB, 0x12, 0x5A, 0x5B, 0xC3, 0xE8, 0x1A, 0xFE    ; 09250:
    db 0xE8, 0xDC, 0xBF, 0xBA, 0xA0, 0x00, 0xBB, 0x4F, 0x00, 0xE8, 0xB4, 0x16, 0xE8, 0x03, 0x00, 0xE9    ; 09260:
    db 0x05, 0xBF, 0xBE, 0xCE, 0x60, 0x89, 0x14, 0x89, 0x5C, 0x02, 0x42, 0x42, 0x43, 0x89, 0x54, 0x04    ; 09270:
    db 0x89, 0x5C, 0x06, 0xC6, 0x44, 0x08, 0x07, 0xE8, 0x66, 0x03, 0xB9, 0x08, 0x00, 0x51, 0xBE, 0xCE    ; 09280:
    db 0x60, 0xBF, 0xE4, 0x3A, 0xB9, 0x02, 0x00, 0xBA, 0xFC, 0xFF, 0x8B, 0x04, 0x03, 0xC2, 0x3B, 0x05    ; 09290:
    db 0x73, 0x02, 0x8B, 0x05, 0x89, 0x04, 0x83, 0xC7, 0x02, 0x83, 0xC6, 0x02, 0xD1, 0xFA, 0xE2, 0xEA    ; 092A0:
    db 0xB9, 0x02, 0x00, 0xBA, 0x04, 0x00, 0x8B, 0x04, 0x03, 0xC2, 0x3B, 0x05, 0x72, 0x02, 0x8B, 0x05    ; 092B0:
    db 0x89, 0x04, 0x83, 0xC7, 0x02, 0x83, 0xC6, 0x02, 0xD1, 0xFA, 0xE2, 0xEA, 0xBE, 0xCE, 0x60, 0xE8    ; 092C0:
    db 0xCD, 0x07, 0xE8, 0x04, 0x00, 0x59, 0xE2, 0xB5, 0xC3, 0x33, 0xC0, 0xB9, 0x0A, 0x00, 0xBE, 0xCE    ; 092D0:
    db 0x60, 0xFF, 0x04, 0xFF, 0x44, 0x02, 0xFF, 0x4C, 0x04, 0xFF, 0x4C, 0x06, 0xE8, 0x2B, 0x03, 0xBE    ; 092E0:
    db 0xCE, 0x60, 0xFF, 0x0C, 0xFF, 0x4C, 0x02, 0xFF, 0x44, 0x04, 0xFF, 0x44, 0x06, 0xC3, 0x83, 0xEB    ; 092F0:
    db 0x36, 0x8B, 0xCB, 0x79, 0x02, 0xF7, 0xD9, 0x1E, 0x07, 0xBE, 0xF6, 0x66, 0x41, 0x33, 0xC0, 0x03    ; 09300:
    db 0xF0, 0xAC, 0xFE, 0xC0, 0xF6, 0xD8, 0xE0, 0xF7, 0x8B, 0xFE, 0x03, 0xF8, 0x83, 0xEA, 0x40, 0x8B    ; 09310:
    db 0xC2, 0x79, 0x02, 0xF7, 0xDA, 0x03, 0xF2, 0x3B, 0xF7, 0x73, 0x68, 0x50, 0xAC, 0x32, 0xE4, 0x0B    ; 09320:
    db 0xDB, 0x78, 0x02, 0xF7, 0xD8, 0xBE, 0xD1, 0xA6, 0x03, 0xF0, 0x03, 0xF0, 0xAD, 0x50, 0xBE, 0xD0    ; 09330:
    db 0x73, 0x98, 0x8B, 0xE8, 0x0B, 0xC0, 0x79, 0x02, 0xF7, 0xDD, 0xB8, 0xC8, 0x00, 0xF7, 0xE2, 0x03    ; 09340:
    db 0xF0, 0x8A, 0x1A, 0x8A, 0x42, 0x64, 0x32, 0xE4, 0x32, 0xFF, 0x8B, 0xFB, 0x03, 0xFF, 0x03, 0xFF    ; 09350:
    db 0x8B, 0x8D, 0xE0, 0x63, 0x5A, 0x0A, 0xF6, 0x79, 0x02, 0xF7, 0xDB, 0x0A, 0xD2, 0x79, 0x04, 0xF7    ; 09360:
    db 0xD8, 0x03, 0xC1, 0x03, 0xC9, 0x8B, 0x95, 0xE2, 0x63, 0x5F, 0x0B, 0xFF, 0x79, 0x02, 0xF7, 0xD8    ; 09370:
    db 0x03, 0xD0, 0x79, 0x02, 0x03, 0xD1, 0x3B, 0xD1, 0x72, 0x02, 0x2B, 0xD1, 0x33, 0xC0, 0xF7, 0xF1    ; 09380:
    db 0xD1, 0xFB, 0xF9, 0xC3    ; 09390:

; 09394: be8f00
    mov si, 0x8f
; 09397: e82285
    call 0x18bc
; 0939A: 40
    inc ax
; 0939B: e8421d
    call 0xb0e0
; 0939E: e89601
    call 0x9537
; 093A1: a02500
    mov al, byte [0x25]
; 093A4: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 093A6: d1e8
    shr ax, 1
; 093A8: be9000
    mov si, 0x90
; 093AB: e8321d
    call 0xb0e0
; 093AE: e8c50a
    call 0x9e76
; 093B1: be4e3b
    mov si, 0x3b4e
; 093B4: e9f50b
    jmp near 0x9fac
; 093B7: bed83b
    mov si, 0x3bd8
; 093BA: e86dd3
    call 0x672a
; 093BD: bee23b
    mov si, 0x3be2
; 093C0: e867d3
    call 0x672a
; 093C3: e8ab00
    call 0x9471
; 093C6: beba3b
    mov si, 0x3bba
; 093C9: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 093CB: 8904
    mov word [si], ax
; 093CD: 894402
    mov word [si + 2], ax
; 093D0: 894404
    mov word [si + 4], ax
; 093D3: a1cf00
    mov ax, word [0xcf]
; 093D6: 25f0ff
    db 0x25, 0xF0, 0xFF    ; and ax, 0xfff0 [raw: NASM encoding differs]
; 093D9: a3ec10
    mov word [0x10ec], ax
; 093DC: e8a40a
    call 0x9e83
; 093DF: be603b
    mov si, 0x3b60
; 093E2: e8c70b
    call 0x9fac
; 093E5: beee91
    mov si, 0x91ee
; 093E8: bd0c00
    mov bp, 0xc
; 093EB: e8a213
    call 0xa790
; 093EE: e8ff01
    call 0x95f0
; 093F1: e8ac02
    call 0x96a0
; 093F4: be0211
    mov si, 0x1102
; 093F7: c706355e0000
    mov word [0x5e35], 0
; 093FD: 8dbcba3b
    lea di, [si + 0x3bba]
; 09401: 81ef0211
    sub di, 0x1102
; 09405: ac
    lodsb
; 09406: 3a05
    cmp al, byte [di]
; 09408: 7231
    jb short 0x943b
; 0940A: 56
    push si
; 0940B: 9c
    pushf
; 0940C: 8a05
    mov al, byte [di]
; 0940E: 81ee0311
    sub si, 0x1103
; 09412: d1e6
    shl si, 1
; 09414: d1e6
    shl si, 1
; 09416: 8b94c03b
    mov dx, word [si + 0x3bc0]
; 0941A: 8b9cc23b
    mov bx, word [si + 0x3bc2]
; 0941E: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 09420: 2bd8
    db 0x2B, 0xD8    ; sub bx, ax [raw: NASM encoding differs]
; 09422: 9d
    popf
; 09423: 7428
    je short 0x944d
; 09425: fe05
    inc byte [di]
; 09427: 81efba3b
    sub di, 0x3bba
; 0942B: d1ef
    shr di, 1
; 0942D: b83700
    mov ax, 0x37
; 09430: 150000
    db 0x15, 0x00, 0x00    ; adc ax, 0 [raw: NASM encoding differs]
; 09433: e82704
    call 0x985d
; 09436: ff06355e
    inc word [0x5e35]
; 0943A: 5e
    pop si
; 0943B: 81fe0811
    cmp si, 0x1108
; 0943F: 72bc
    jb short 0x93fd
; 09441: ff0e355e
    dec word [0x5e35]
; 09445: 7903
    jns short 0x944a
; 09447: e8cdfa
    call 0x8f17
; 0944A: e9a301
    jmp near 0x95f0
; 0944D: 81efba3b
    sub di, 0x3bba
; 09451: 8bf7
    db 0x8B, 0xF7    ; mov si, di [raw: NASM encoding differs]
; 09453: d1ef
    shr di, 1
; 09455: b83600
    mov ax, 0x36
; 09458: 7302
    jae short 0x945c
; 0945A: b026
    mov al, 0x26
; 0945C: a3fa5f
    mov word [0x5ffa], ax
; 0945F: 83eb0a
    sub bx, 0xa
; 09462: 83c204
    add dx, 4
; 09465: e8f409
    call 0x9e5c
; 09468: 8a84fa10
    mov al, byte [si + 0x10fa]
; 0946C: e8ca0a
    call 0x9f39
; 0946F: ebc9
    jmp short 0x943a
; 09471: e83301
    call 0x95a7
; 09474: e84000
    call 0x94b7
; 09477: 1e
    push ds
; 09478: 07
    pop es
; 09479: bf0211
    mov di, 0x1102
; 0947C: a19900
    mov ax, word [0x99]
; 0947F: d1e8
    shr ax, 1
; 09481: 40
    inc ax
; 09482: aa
    stosb
; 09483: a19700
    mov ax, word [0x97]
; 09486: d1e8
    shr ax, 1
; 09488: 40
    inc ax
; 09489: aa
    stosb
; 0948A: a19d00
    mov ax, word [0x9d]
; 0948D: d1e8
    shr ax, 1
; 0948F: d1e8
    shr ax, 1
; 09491: d1e8
    shr ax, 1
; 09493: d1e8
    shr ax, 1
; 09495: fec0
    inc al
; 09497: aa
    stosb
; 09498: a19b00
    mov ax, word [0x9b]
; 0949B: d1e8
    shr ax, 1
; 0949D: d1e8
    shr ax, 1
; 0949F: d1e8
    shr ax, 1
; 094A1: d1e8
    shr ax, 1
; 094A3: fec0
    inc al
; 094A5: aa
    stosb
; 094A6: a1a100
    mov ax, word [0xa1]
; 094A9: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 094AB: fec0
    inc al
; 094AD: aa
    stosb
; 094AE: a19f00
    mov ax, word [0x9f]
; 094B1: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 094B3: fec0
    inc al
; 094B5: aa
    stosb
; 094B6: c3
    ret
; 094B7: bfee10
    mov di, 0x10ee
; 094BA: bdfa10
    mov bp, 0x10fa
; 094BD: be9100
    mov si, 0x91
; 094C0: e85309
    call 0x9e16
; 094C3: a19900
    mov ax, word [0x99]
; 094C6: e83a00
    call 0x9503
; 094C9: a19700
    mov ax, word [0x97]
; 094CC: e83400
    call 0x9503
; 094CF: a19d00
    mov ax, word [0x9d]
; 094D2: e81d00
    call 0x94f2
; 094D5: a19b00
    mov ax, word [0x9b]
; 094D8: e81700
    call 0x94f2
; 094DB: a1a100
    mov ax, word [0xa1]
; 094DE: e81100
    call 0x94f2
; 094E1: a19f00
    mov ax, word [0x9f]
; 094E4: eb0c
    jmp short 0x94f2
; 094E6: 57
    push di
; 094E7: 50
    push ax
; 094E8: e86109
    call 0x9e4c
; 094EB: 58
    pop ax
; 094EC: 50
    push ax
; 094ED: e82f1c
    call 0xb11f
; 094F0: eb1b
    jmp short 0x950d
; 094F2: 57
    push di
; 094F3: 50
    push ax
; 094F4: e85509
    call 0x9e4c
; 094F7: 4e
    dec si
; 094F8: c60430
    mov byte [si], 0x30
; 094FB: 58
    pop ax
; 094FC: 50
    push ax
; 094FD: e81f1c
    call 0xb11f
; 09500: 46
    inc si
; 09501: eb0a
    jmp short 0x950d
; 09503: 57
    push di
; 09504: 50
    push ax
; 09505: e84409
    call 0x9e4c
; 09508: 58
    pop ax
; 09509: 50
    push ax
; 0950A: e8db1b
    call 0xb0e8
; 0950D: 58
    pop ax
; 0950E: 5f
    pop di
; 0950F: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 09511: 8705
    xchg word [di], ax
; 09513: 3bd0
    db 0x3B, 0xD0    ; cmp dx, ax [raw: NASM encoding differs]
; 09515: b003
    mov al, 3
; 09517: 7510
    jne short 0x9529
; 09519: a1cf00
    mov ax, word [0xcf]
; 0951C: 25f0ff
    db 0x25, 0xF0, 0xFF    ; and ax, 0xfff0 [raw: NASM encoding differs]
; 0951F: 3906ec10
    cmp word [0x10ec], ax
; 09523: 740d
    je short 0x9532
; 09525: b003
    mov al, 3
; 09527: eb06
    jmp short 0x952f
; 09529: b002
    mov al, 2
; 0952B: 7202
    jb short 0x952f
; 0952D: fec8
    dec al
; 0952F: 884600
    mov byte [bp], al
; 09532: 83c702
    add di, 2
; 09535: 45
    inc bp
; 09536: c3
    ret
; 09537: 8b44fe
    mov ax, word [si - 2]
; 0953A: bb7468
    mov bx, 0x6874
; 0953D: 80ec31
    sub ah, 0x31
; 09540: 80fc03
    cmp ah, 3
; 09543: 7314
    jae short 0x9559
; 09545: 3c31
    cmp al, 0x31
; 09547: 7410
    je short 0x9559
; 09549: bb7374
    mov bx, 0x7473
; 0954C: 80fc01
    cmp ah, 1
; 0954F: 7208
    jb short 0x9559
; 09551: bb6e64
    mov bx, 0x646e
; 09554: 7403
    je short 0x9559
; 09556: bb7264
    mov bx, 0x6472
; 09559: 891c
    mov word [si], bx
; 0955B: c3
    ret
; 0955C: 1e
    push ds
; 0955D: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 0955F: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 09561: b9f9c5
    mov cx, 0xc5f9
; 09564: 33f6
    db 0x33, 0xF6    ; xor si, si [raw: NASM encoding differs]
; 09566: 8e1ec960
    mov ds, word [0x60c9]
; 0956A: ac
    lodsb
; 0956B: 2430
    and al, 0x30
; 0956D: 7406
    je short 0x9575
; 0956F: 42
    inc dx
; 09570: 3c30
    cmp al, 0x30
; 09572: 7401
    je short 0x9575
; 09574: 43
    inc bx
; 09575: e2f3
    loop short 0x956a
; 09577: 2bd3
    db 0x2B, 0xD3    ; sub dx, bx [raw: NASM encoding differs]
; 09579: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0957B: 81ee8801
    sub si, 0x188
; 0957F: 46
    inc si
; 09580: f7f6
    div si
; 09582: ba6400
    mov dx, 0x64
; 09585: f7e2
    mul dx
; 09587: 03c0
    db 0x03, 0xC0    ; add ax, ax [raw: NASM encoding differs]
; 09589: 83d200
    adc dx, 0
; 0958C: 87d3
    db 0x87, 0xD3    ; xchg bx, dx [raw: NASM encoding differs]
; 0958E: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 09590: f7f6
    div si
; 09592: ba6400
    mov dx, 0x64
; 09595: f7e2
    mul dx
; 09597: 03c0
    db 0x03, 0xC0    ; add ax, ax [raw: NASM encoding differs]
; 09599: 83d200
    adc dx, 0
; 0959C: 42
    inc dx
; 0959D: 1f
    pop ds
; 0959E: 89169700
    mov word [0x97], dx
; 095A2: 891e9900
    mov word [0x99], bx
; 095A6: c3
    ret
; 095A7: e8b2ff
    call 0x955c
; 095AA: a19500
    mov ax, word [0x95]
; 095AD: 2b060011
    sub ax, word [0x1100]
; 095B1: 3b069b00
    cmp ax, word [0x9b]
; 095B5: 7203
    jb short 0x95ba
; 095B7: a39b00
    mov word [0x9b], ax
; 095BA: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 095BC: a39f00
    mov word [0x9f], ax
; 095BF: a3a100
    mov word [0xa1], ax
; 095C2: be3408
    mov si, 0x834
; 095C5: 8a441a
    mov al, byte [si + 0x1a]
; 095C8: f6441180
    test byte [si + 0x11], 0x80
; 095CC: 7406
    je short 0x95d4
; 095CE: 0106a100
    add word [0xa1], ax
; 095D2: eb0a
    jmp short 0x95de
; 095D4: f6440380
    test byte [si + 3], 0x80
; 095D8: 7504
    jne short 0x95de
; 095DA: 01069f00
    add word [0x9f], ax
; 095DE: 83c61b
    add si, 0x1b
; 095E1: 803c00
    cmp byte [si], 0
; 095E4: 75df
    jne short 0x95c5
; 095E6: c3
    ret
f_017E_93E7:
; 095E7: ff36ec5f
    push word [0x5fec]
; 095EB: 8f06f05f
    pop word [0x5ff0]
; 095EF: c3
    ret
f_017E_93F0:
; 095F0: ff36ee5f
    push word [0x5fee]
; 095F4: 8f06f05f
    pop word [0x5ff0]
; 095F8: c3
    ret
f_017E_93F9:
; 095F9: e8ebff
    call 0x95e7
; 095FC: ff36ee5f
    push word [0x5fee]
; 09600: ff36ec5f
    push word [0x5fec]
; 09604: 8f06ee5f
    pop word [0x5fee]
; 09608: ffd5
    call bp
; 0960A: 8f06ee5f
    pop word [0x5fee]
; 0960E: c3
    ret
f_017E_940F:
; 0960F: 8e06f05f
    mov es, word [0x5ff0]
; 09613: ff1e2444
    call far [0x4424]
; 09617: c3
    ret
f_017E_9418:
; 09618: b00c
    mov al, 0xc
; 0961A: 1e
    push ds
; 0961B: 8e06ee5f
    mov es, word [0x5fee]
; 0961F: 8e1eec5f
    mov ds, word [0x5fec]
; 09623: bdbf54
    mov bp, 0x54bf
; 09626: 36ff1e7c44
    call far ss:[0x447c]
; 0962B: 1f
    pop ds
; 0962C: c3
    ret
; 0962D: 8e06ee5f
    mov es, word [0x5fee]
; 09631: bdbf54
    mov bp, 0x54bf
; 09634: ff1e7c44
    call far [0x447c]
; 09638: c3
    ret
f_017E_9439:
; 09639: a1ec5f
    mov ax, word [0x5fec]
; 0963C: 3b06ee5f
    cmp ax, word [0x5fee]
; 09640: 7404
    je short 0x9646
; 09642: ff1e8444
    call far [0x4484]
; 09646: c3
    ret
; 09647: ff1ea844
    call far [0x44a8]
; 0964B: b03a
    mov al, 0x3a
f_017E_944D:
; 0964D: c606af6080
    mov byte [0x60af], 0x80
; 09652: 50
    push ax
; 09653: 52
    push dx
; 09654: e8a2ff
    call 0x95f9
; 09657: 5a
    pop dx
; 09658: 58
    pop ax
; 09659: 1e
    push ds
; 0965A: 8b36f45f
    mov si, word [0x5ff4]
; 0965E: 8e06ee5f
    mov es, word [0x5fee]
; 09662: 8e1eec5f
    mov ds, word [0x5fec]
; 09666: bdbf54
    mov bp, 0x54bf
; 09669: 36ff1e7044
    call far ss:[0x4470]
; 0966E: 1f
    pop ds
; 0966F: e8b403
    call 0x9a26
; 09672: ff1e8444
    call far [0x4484]
; 09676: c606af6000
    mov byte [0x60af], 0
; 0967B: c3
    ret
; 0967C: c706bd3f0000
    mov word [0x3fbd], 0
; 09682: c43eee53
    les di, [0x53ee]
; 09686: be3f00
    mov si, 0x3f
; 09689: e88925
    call 0xbc15
; 0968C: e8437c
    call 0x12d2
; 0968F: c706d53f0000
    mov word [0x3fd5], 0
; 09695: c43e635e
    les di, [0x5e63]
; 09699: 33ff
    db 0x33, 0xFF    ; xor di, di [raw: NASM encoding differs]
; 0969B: 33f6
    db 0x33, 0xF6    ; xor si, si [raw: NASM encoding differs]
; 0969D: e97525
    jmp near 0xbc15
; 096A0: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 096A2: eb03
    jmp short 0x96a7
f_017E_94A4:
; 096A4: b82500
    mov ax, 0x25
f_017E_94A7:
; 096A7: 53
    push bx
; 096A8: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 096AA: 871e0c3e
    xchg word [0x3e0c], bx
; 096AE: 3bc3
    db 0x3B, 0xC3    ; cmp ax, bx [raw: NASM encoding differs]
; 096B0: 745b
    je short 0x970d
; 096B2: 56
    push si
; 096B3: 57
    push di
; 096B4: d1e3
    shl bx, 1
; 096B6: 7808
    js short 0x96c0
; 096B8: 8b36c054
    mov si, word [0x54c0]
; 096BC: 89b75b5f
    mov word [bx + 0x5f5b], si
; 096C0: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 096C2: d1e6
    shl si, 1
; 096C4: d1e6
    shl si, 1
; 096C6: 81c6635e
    add si, 0x5e63
; 096CA: c43c
    les di, [si]
; 096CC: 8cc3
    mov bx, es
; 096CE: 0bdb
    db 0x0B, 0xDB    ; or bx, bx [raw: NASM encoding differs]
; 096D0: 740a
    je short 0x96dc
; 096D2: 83ff02
    cmp di, 2
; 096D5: 762c
    jbe short 0x9703
; 096D7: e83500
    call 0x970f
; 096DA: eb27
    jmp short 0x9703
; 096DC: 51
    push cx
; 096DD: 52
    push dx
; 096DE: 55
    push bp
; 096DF: 56
    push si
; 096E0: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 096E2: e83025
    call 0xbc15
; 096E5: 26833d02
    cmp word es:[di], 2
; 096E9: 7603
    jbe short 0x96ee
; 096EB: e82100
    call 0x970f
; 096EE: 5e
    pop si
; 096EF: 268b3d
    mov di, word es:[di]
; 096F2: 2bcf
    db 0x2B, 0xCF    ; sub cx, di [raw: NASM encoding differs]
; 096F4: 893c
    mov word [si], di
; 096F6: 8c4402
    mov word [si + 2], es
; 096F9: a10c3e
    mov ax, word [0x3e0c]
; 096FC: ff1e5444
    call far [0x4454]
; 09700: 5d
    pop bp
; 09701: 5a
    pop dx
; 09702: 59
    pop cx
; 09703: 893ed75f
    mov word [0x5fd7], di
; 09707: 8c06d95f
    mov word [0x5fd9], es
; 0970B: 5f
    pop di
; 0970C: 5e
    pop si
; 0970D: 5b
    pop bx
; 0970E: c3
    ret
f_017E_950F:
; 0970F: a10c3e
    mov ax, word [0x3e0c]
; 09712: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 09714: 8606db5f
    xchg byte [0x5fdb], al
; 09718: 3ac4
    db 0x3A, 0xC4    ; cmp al, ah [raw: NASM encoding differs]
; 0971A: 74f2
    je short 0x970e
; 0971C: 51
    push cx
; 0971D: 52
    push dx
; 0971E: 57
    push di
; 0971F: be0200
    mov si, 2
; 09722: 26ad
    db 0x26, 0xAD    ; lodsw [raw: NASM encoding differs]
; 09724: 3d0001
    cmp ax, 0x100
; 09727: 7505
    jne short 0x972e
; 09729: 83c603
    add si, 3
; 0972C: ebf4
    jmp short 0x9722
; 0972E: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 09730: 40
    inc ax
; 09731: 7422
    je short 0x9755
; 09733: 8acf
    db 0x8A, 0xCF    ; mov cl, bh [raw: NASM encoding differs]
; 09735: 32ff
    db 0x32, 0xFF    ; xor bh, bh [raw: NASM encoding differs]
; 09737: 81e1ff00
    and cx, 0xff
; 0973B: 7502
    jne short 0x973f
; 0973D: fec5
    inc ch
; 0973F: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 09741: 03db
    db 0x03, 0xDB    ; add bx, bx [raw: NASM encoding differs]
; 09743: 03d8
    db 0x03, 0xD8    ; add bx, ax [raw: NASM encoding differs]
; 09745: 8bc1
    db 0x8B, 0xC1    ; mov ax, cx [raw: NASM encoding differs]
; 09747: 03c9
    db 0x03, 0xC9    ; add cx, cx [raw: NASM encoding differs]
; 09749: 03c8
    db 0x03, 0xC8    ; add cx, ax [raw: NASM encoding differs]
; 0974B: 8bd6
    db 0x8B, 0xD6    ; mov dx, si [raw: NASM encoding differs]
; 0974D: 03f1
    db 0x03, 0xF1    ; add si, cx [raw: NASM encoding differs]
; 0974F: ff1e0c44
    call far [0x440c]
; 09753: ebcd
    jmp short 0x9722
; 09755: 5f
    pop di
; 09756: 5a
    pop dx
; 09757: 59
    pop cx
; 09758: c3
    ret
f_017E_9559:
; 09759: 53
    push bx
; 0975A: c436d75f
    les si, [0x5fd7]
; 0975E: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 09760: d1e3
    shl bx, 1
; 09762: 260330
    add si, word es:[bx + si]
; 09765: 5b
    pop bx
; 09766: c3
    ret
f_017E_9567:
; 09767: 50
    push ax
; 09768: 56
    push si
; 09769: e8edff
    call 0x9759
; 0976C: 26ad
    db 0x26, 0xAD    ; lodsw [raw: NASM encoding differs]
; 0976E: 80e40f
    and ah, 0xf
; 09771: d1e8
    shr ax, 1
; 09773: 2bd0
    db 0x2B, 0xD0    ; sub dx, ax [raw: NASM encoding differs]
; 09775: 26ac
    db 0x26, 0xAC    ; lodsb [raw: NASM encoding differs]
; 09777: d0e8
    shr al, 1
; 09779: 98
    db 0x98    ; cwde [raw: NASM encoding differs]
; 0977A: 2bd8
    db 0x2B, 0xD8    ; sub bx, ax [raw: NASM encoding differs]
; 0977C: 5e
    pop si
; 0977D: 58
    pop ax
; 0977E: c3
    ret

; ==========================================================================
; zero padding
; file 0x0977F..0x0977F (017E:957F..957F) is 1 zero bytes - unused/padding region.
; ==========================================================================

    times 0x1 db 0x00    ; 0977F..0977F zeros

f_017E_9580:
; 09780: ad
    lodsw
; 09781: 3dffff
    db 0x3D, 0xFF, 0xFF    ; cmp ax, 0xffff [raw: NASM encoding differs]
; 09784: 744b
    je short 0x97d1
; 09786: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 09788: ad
    lodsw
; 09789: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 0978B: ad
    lodsw
; 0978C: 93
    xchg bx, ax
; 0978D: 56
    push si
; 0978E: e80300
    call 0x9794
; 09791: 5e
    pop si
; 09792: ebec
    jmp short 0x9780
f_017E_9594:
; 09794: 8e06f05f
    mov es, word [0x5ff0]
; 09798: c536d75f
    lds si, [0x5fd7]
; 0979C: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 0979E: 81e5ff01
    and bp, 0x1ff
; 097A2: d1e5
    shl bp, 1
; 097A4: 3e0332
    add si, word ds:[bp + si]
; 097A7: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 097A9: 50
    push ax
; 097AA: ad
    lodsw
; 097AB: 80e560
    and ch, 0x60
; 097AE: 0ae5
    db 0x0A, 0xE5    ; or ah, ch [raw: NASM encoding differs]
; 097B0: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 097B2: ad
    lodsw
; 097B3: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 097B5: 2e803e7f9500
    cmp byte cs:[0x957f], 0
; 097BB: 7405
    je short 0x97c2
; 097BD: 2e8a2e7f95
    mov ch, byte cs:[0x957f]
; 097C2: 58
    pop ax
; 097C3: 25001c
    and ax, 0x1c00
; 097C6: 750a
    jne short 0x97d2
; 097C8: 36ff1e1844
    call far ss:[0x4418]
; 097CD: 8cd0
    mov ax, ss
; 097CF: 8ed8
    mov ds, ax
; 097D1: c3
    ret
; 097D2: 86e0
    db 0x86, 0xE0    ; xchg al, ah [raw: NASM encoding differs]
; 097D4: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 097D6: d1ed
    shr bp, 1
; 097D8: 8baefc3d
    mov bp, word [bp + 0x3dfc]
; 097DC: 8bc7
    db 0x8B, 0xC7    ; mov ax, di [raw: NASM encoding differs]
; 097DE: 25ff01
    and ax, 0x1ff
; 097E1: 52
    push dx
; 097E2: 86e0
    db 0x86, 0xE0    ; xchg al, ah [raw: NASM encoding differs]
; 097E4: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 097E6: f7f5
    div bp
; 097E8: 5a
    pop dx
; 097E9: 50
    push ax
; 097EA: 8bc1
    db 0x8B, 0xC1    ; mov ax, cx [raw: NASM encoding differs]
; 097EC: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 097EE: 52
    push dx
; 097EF: 86e0
    db 0x86, 0xE0    ; xchg al, ah [raw: NASM encoding differs]
; 097F1: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 097F3: f7f5
    div bp
; 097F5: 5a
    pop dx
; 097F6: 8ac8
    db 0x8A, 0xC8    ; mov cl, al [raw: NASM encoding differs]
; 097F8: 58
    pop ax
; 097F9: 0bff
    db 0x0B, 0xFF    ; or di, di [raw: NASM encoding differs]
; 097FB: 7903
    jns short 0x9800
; 097FD: e80a00
    call 0x980a
; 09800: 36ff1e9044
    call far ss:[0x4490]
; 09805: 8cd0
    mov ax, ss
; 09807: 8ed8
    mov ds, ax
; 09809: c3
    ret
f_017E_960A:
; 0980A: 50
    push ax
; 0980B: 53
    push bx
; 0980C: 51
    push cx
; 0980D: 57
    push di
; 0980E: 06
    push es
; 0980F: 55
    push bp
; 09810: 16
    push ss
; 09811: 07
    pop es
; 09812: 8bef
    db 0x8B, 0xEF    ; mov bp, di [raw: NASM encoding differs]
; 09814: bff666
    mov di, 0x66f6
; 09817: 81e5ff01
    and bp, 0x1ff
; 0981B: 83c503
    add bp, 3
; 0981E: d1ed
    shr bp, 1
; 09820: d1ed
    shr bp, 1
; 09822: d1e5
    shl bp, 1
; 09824: 8b4cfe
    mov cx, word [si - 2]
; 09827: 32ed
    db 0x32, 0xED    ; xor ch, ch [raw: NASM encoding differs]
; 09829: 51
    push cx
; 0982A: 8bdd
    db 0x8B, 0xDD    ; mov bx, bp [raw: NASM encoding differs]
; 0982C: ac
    lodsb
; 0982D: a880
    test al, 0x80
; 0982F: 750e
    jne short 0x983f
; 09831: b101
    mov cl, 1
; 09833: 02c8
    db 0x02, 0xC8    ; add cl, al [raw: NASM encoding differs]
; 09835: 32ed
    db 0x32, 0xED    ; xor ch, ch [raw: NASM encoding differs]
; 09837: 2bd9
    db 0x2B, 0xD9    ; sub bx, cx [raw: NASM encoding differs]
; 09839: f3a4
    rep movsb
; 0983B: 75ef
    jne short 0x982c
; 0983D: eb0d
    jmp short 0x984c
; 0983F: b101
    mov cl, 1
; 09841: 2ac8
    db 0x2A, 0xC8    ; sub cl, al [raw: NASM encoding differs]
; 09843: 32ed
    db 0x32, 0xED    ; xor ch, ch [raw: NASM encoding differs]
; 09845: 2bd9
    db 0x2B, 0xD9    ; sub bx, cx [raw: NASM encoding differs]
; 09847: ac
    lodsb
; 09848: f3aa
    rep stosb
; 0984A: 75e0
    jne short 0x982c
; 0984C: 59
    pop cx
; 0984D: e2da
    loop short 0x9829
; 0984F: bef666
    mov si, 0x66f6
; 09852: 8cd0
    mov ax, ss
; 09854: 8ed8
    mov ds, ax
; 09856: 5d
    pop bp
; 09857: 07
    pop es
; 09858: 5f
    pop di
; 09859: 59
    pop cx
; 0985A: 5b
    pop bx
; 0985B: 58
    pop ax
; 0985C: c3
    ret
f_017E_965D:
; 0985D: 53
    push bx
; 0985E: 52
    push dx
; 0985F: e832ff
    call 0x9794
; 09862: 5a
    pop dx
; 09863: 5b
    pop bx
; 09864: c3
    ret
f_017E_9665:
; 09865: 53
    push bx
; 09866: 52
    push dx
; 09867: e80300
    call 0x986d
; 0986A: 5a
    pop dx
; 0986B: 5b
    pop bx
; 0986C: c3
    ret
f_017E_966D:
; 0986D: 8e06f05f
    mov es, word [0x5ff0]
; 09871: c536d75f
    lds si, [0x5fd7]
; 09875: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 09877: d1e5
    shl bp, 1
; 09879: 3e0332
    add si, word ds:[bp + si]
; 0987C: ad
    lodsw
; 0987D: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 0987F: ad
    lodsw
; 09880: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 09882: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 09884: bd535e
    mov bp, 0x5e53
; 09887: 36ff1e1c44
    call far ss:[0x441c]
; 0988C: 8cd0
    mov ax, ss
; 0988E: 8ed8
    mov ds, ax
; 09890: c3
    ret
f_017E_9691:
; 09891: ad
    lodsw
; 09892: 3dffff
    db 0x3D, 0xFF, 0xFF    ; cmp ax, 0xffff [raw: NASM encoding differs]
; 09895: 74f9
    je short 0x9890
; 09897: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 09899: ad
    lodsw
; 0989A: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 0989C: ad
    lodsw
; 0989D: 93
    xchg bx, ax
; 0989E: 56
    push si
; 0989F: e8cbff
    call 0x986d
; 098A2: 5e
    pop si
; 098A3: ebec
    jmp short 0x9891
f_017E_96A5:
; 098A5: 8e06f05f
    mov es, word [0x5ff0]
; 098A9: c536d75f
    lds si, [0x5fd7]
; 098AD: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 098AF: d1e5
    shl bp, 1
; 098B1: 3e0332
    add si, word ds:[bp + si]
; 098B4: ad
    lodsw
; 098B5: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 098B7: 80e40f
    and ah, 0xf
; 098BA: d1e8
    shr ax, 1
; 098BC: 2bd0
    db 0x2B, 0xD0    ; sub dx, ax [raw: NASM encoding differs]
; 098BE: ad
    lodsw
; 098BF: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 098C1: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 098C3: d1e8
    shr ax, 1
; 098C5: 2bd8
    db 0x2B, 0xD8    ; sub bx, ax [raw: NASM encoding differs]
; 098C7: bd535e
    mov bp, 0x5e53
; 098CA: 36ff1e1c44
    call far ss:[0x441c]
; 098CF: 8cd0
    mov ax, ss
; 098D1: 8ed8
    mov ds, ax
; 098D3: c3
    ret
f_017E_96D4:
; 098D4: 1e
    push ds
; 098D5: 1e
    push ds
; 098D6: 50
    push ax
; 098D7: 56
    push si
; 098D8: ff1e2844
    call far [0x4428]
; 098DC: 5e
    pop si
; 098DD: 58
    pop ax
; 098DE: 1f
    pop ds
; 098DF: 8b14
    mov dx, word [si]
; 098E1: 52
    push dx
; 098E2: 8b5c02
    mov bx, word [si + 2]
; 098E5: 53
    push bx
; 098E6: 8b4c04
    mov cx, word [si + 4]
; 098E9: 2bca
    db 0x2B, 0xCA    ; sub cx, dx [raw: NASM encoding differs]
; 098EB: 51
    push cx
; 098EC: 8b4c06
    mov cx, word [si + 6]
; 098EF: 2bcb
    db 0x2B, 0xCB    ; sub cx, bx [raw: NASM encoding differs]
; 098F1: 51
    push cx
; 098F2: c536d75f
    lds si, [0x5fd7]
; 098F6: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 098F8: d1e5
    shl bp, 1
; 098FA: 3e0332
    add si, word ds:[bp + si]
; 098FD: ad
    lodsw
; 098FE: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 09900: 25ff01
    and ax, 0x1ff
; 09903: 50
    push ax
; 09904: ad
    lodsw
; 09905: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 09907: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 09909: 50
    push ax
; 0990A: 36ff1e1844
    call far ss:[0x4418]
; 0990F: 06
    push es
; 09910: 1f
    pop ds
; 09911: 8bec
    db 0x8B, 0xEC    ; mov bp, sp [raw: NASM encoding differs]
; 09913: 8b560a
    mov dx, word [bp + 0xa]
; 09916: 8b5e08
    mov bx, word [bp + 8]
; 09919: 53
    push bx
; 0991A: 52
    push dx
; 0991B: ff7600
    push word [bp]
; 0991E: ff7602
    push word [bp + 2]
; 09921: 53
    push bx
; 09922: 52
    push dx
; 09923: 8bec
    db 0x8B, 0xEC    ; mov bp, sp [raw: NASM encoding differs]
; 09925: 8b5612
    mov dx, word [bp + 0x12]
; 09928: 2b5604
    sub dx, word [bp + 4]
; 0992B: 8b4604
    mov ax, word [bp + 4]
; 0992E: 014608
    add word [bp + 8], ax
; 09931: 2bd0
    db 0x2B, 0xD0    ; sub dx, ax [raw: NASM encoding differs]
; 09933: 7303
    jae short 0x9938
; 09935: 015604
    add word [bp + 4], dx
; 09938: 52
    push dx
; 09939: 36ff1e8044
    call far ss:[0x4480]
; 0993E: 5a
    pop dx
; 0993F: 83fa00
    cmp dx, 0
; 09942: 7fe7
    jg short 0x992b
; 09944: 8b4612
    mov ax, word [bp + 0x12]
; 09947: 894604
    mov word [bp + 4], ax
; 0994A: 8b4600
    mov ax, word [bp]
; 0994D: 894608
    mov word [bp + 8], ax
; 09950: 8b5e10
    mov bx, word [bp + 0x10]
; 09953: 2b5e06
    sub bx, word [bp + 6]
; 09956: 7419
    je short 0x9971
; 09958: 8b4606
    mov ax, word [bp + 6]
; 0995B: 01460a
    add word [bp + 0xa], ax
; 0995E: 2bd8
    db 0x2B, 0xD8    ; sub bx, ax [raw: NASM encoding differs]
; 09960: 7303
    jae short 0x9965
; 09962: 015e06
    add word [bp + 6], bx
; 09965: 53
    push bx
; 09966: 36ff1e8044
    call far ss:[0x4480]
; 0996B: 5b
    pop bx
; 0996C: 83fb00
    cmp bx, 0
; 0996F: 7fe7
    jg short 0x9958
; 09971: 83c418
    add sp, 0x18
; 09974: 1f
    pop ds
; 09975: c3
    ret
f_017E_9776:
; 09976: 1e
    push ds
; 09977: 8e06f45f
    mov es, word [0x5ff4]
; 0997B: 8e1ef05f
    mov ds, word [0x5ff0]
; 0997F: 36ff1e3044
    call far ss:[0x4430]
; 09984: 1f
    pop ds
; 09985: c3
    ret
    db 0x8E, 0x06, 0xF0, 0x5F, 0x1E, 0x8E, 0x1E, 0xF4, 0x5F, 0x36, 0xFF, 0x1E, 0x38, 0x44, 0x1F, 0xC3    ; 09986:

f_017E_9796:
; 09996: be4014
    mov si, 0x1440
; 09999: 8e06f05f
    mov es, word [0x5ff0]
; 0999D: ff1e2844
    call far [0x4428]
; 099A1: c3
    ret
f_017E_97A2:
; 099A2: be4014
    mov si, 0x1440
; 099A5: eb03
    jmp short 0x99aa
f_017E_97A7:
; 099A7: be535e
    mov si, 0x5e53
f_017E_97AA:
; 099AA: 8b14
    mov dx, word [si]
; 099AC: 8b5c02
    mov bx, word [si + 2]
; 099AF: 8b6c04
    mov bp, word [si + 4]
; 099B2: 8b4406
    mov ax, word [si + 6]
; 099B5: 2bea
    db 0x2B, 0xEA    ; sub bp, dx [raw: NASM encoding differs]
; 099B7: 7613
    jbe short 0x99cc
; 099B9: 2bc3
    db 0x2B, 0xC3    ; sub ax, bx [raw: NASM encoding differs]
; 099BB: 760f
    jbe short 0x99cc
; 099BD: 8e06ec5f
    mov es, word [0x5fec]
; 099C1: 1e
    push ds
; 099C2: 8e1ef45f
    mov ds, word [0x5ff4]
; 099C6: 36ff1e3c44
    call far ss:[0x443c]
; 099CB: 1f
    pop ds
; 099CC: c3
    ret
; 099CD: be4014
    mov si, 0x1440
; 099D0: 8b14
    mov dx, word [si]
; 099D2: 8b5c02
    mov bx, word [si + 2]
; 099D5: 8b6c04
    mov bp, word [si + 4]
; 099D8: 8b4406
    mov ax, word [si + 6]
; 099DB: 2bea
    db 0x2B, 0xEA    ; sub bp, dx [raw: NASM encoding differs]
; 099DD: 7613
    jbe short 0x99f2
; 099DF: 2bc3
    db 0x2B, 0xC3    ; sub ax, bx [raw: NASM encoding differs]
; 099E1: 760f
    jbe short 0x99f2
; 099E3: 8e06f45f
    mov es, word [0x5ff4]
; 099E7: 1e
    push ds
; 099E8: 8e1eec5f
    mov ds, word [0x5fec]
; 099EC: 36ff1e3444
    call far ss:[0x4434]
; 099F1: 1f
    pop ds
; 099F2: c3
    ret
; 099F3: 1e
    push ds
; 099F4: 8e06ec5f
    mov es, word [0x5fec]
; 099F8: 8e1eee5f
    mov ds, word [0x5fee]
; 099FC: 36ff1e4044
    call far ss:[0x4440]
; 09A01: 1f
    pop ds
; 09A02: c3
    ret
    db 0x8B, 0x14, 0x8B, 0x5C, 0x02, 0x8B, 0x6C, 0x04, 0x8B, 0x44, 0x06, 0x2B, 0xEA, 0x76, 0x13, 0x2B    ; 09A03:
    db 0xC3, 0x76, 0x0F, 0x8E, 0x06, 0xEE, 0x5F, 0x1E, 0x8E, 0x1E, 0xEC, 0x5F, 0x36, 0xFF, 0x1E, 0x44    ; 09A13:
    db 0x44, 0x1F, 0xC3    ; 09A23: "D.."

f_017E_9826:
; 09A26: 1e
    push ds
; 09A27: 8e06ee5f
    mov es, word [0x5fee]
; 09A2B: 8e1eec5f
    mov ds, word [0x5fec]
; 09A2F: 36ff1e4044
    call far ss:[0x4440]
; 09A34: 1f
    pop ds
; 09A35: c3
    ret
f_017E_9836:
; 09A36: a10160
    mov ax, word [0x6001]
; 09A39: 3d9800
    cmp ax, 0x98
; 09A3C: 7303
    jae short 0x9a41
; 09A3E: e8df0e
    call 0xa920
; 09A41: be4014
    mov si, 0x1440
; 09A44: eb03
    jmp short 0x9a49
f_017E_9846:
; 09A46: be535e
    mov si, 0x5e53
f_017E_9849:
; 09A49: 8b14
    mov dx, word [si]
; 09A4B: 8b5c02
    mov bx, word [si + 2]
; 09A4E: 8b6c04
    mov bp, word [si + 4]
; 09A51: 8b4406
    mov ax, word [si + 6]
; 09A54: 803e773900
    cmp byte [0x3977], 0
; 09A59: 751c
    jne short 0x9a77
; 09A5B: 3d8900
    cmp ax, 0x89
; 09A5E: 7217
    jb short 0x9a77
; 09A60: 81fd7e00
    db 0x81, 0xFD, 0x7E, 0x00    ; cmp bp, 0x7e [raw: NASM encoding differs]
; 09A64: 7211
    jb short 0x9a77
; 09A66: 81fac200
    cmp dx, 0xc2
; 09A6A: 730b
    jae short 0x9a77
; 09A6C: 50
    push ax
; 09A6D: 53
    push bx
; 09A6E: 52
    push dx
; 09A6F: 55
    push bp
; 09A70: e8fa7b
    call 0x166d
; 09A73: 5d
    pop bp
; 09A74: 5a
    pop dx
; 09A75: 5b
    pop bx
; 09A76: 58
    pop ax
; 09A77: 2bea
    db 0x2B, 0xEA    ; sub bp, dx [raw: NASM encoding differs]
; 09A79: 7613
    jbe short 0x9a8e
; 09A7B: 2bc3
    db 0x2B, 0xC3    ; sub ax, bx [raw: NASM encoding differs]
; 09A7D: 760f
    jbe short 0x9a8e
; 09A7F: 1e
    push ds
; 09A80: 8e06ee5f
    mov es, word [0x5fee]
; 09A84: 8e1eec5f
    mov ds, word [0x5fec]
; 09A88: 36ff1e4444
    call far ss:[0x4444]
; 09A8D: 1f
    pop ds
; 09A8E: c3
    ret
; 09A8F: 8b2efa3d
    mov bp, word [0x3dfa]
; 09A93: a0fa5f
    mov al, byte [0x5ffa]
; 09A96: 8e06f05f
    mov es, word [0x5ff0]
; 09A9A: ff1e5044
    call far [0x4450]
; 09A9E: c3
    ret
; 09A9F: ad
    lodsw
; 09AA0: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 09AA2: ad
    lodsw
; 09AA3: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 09AA5: ad
    lodsw
; 09AA6: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 09AA8: 4f
    dec di
; 09AA9: ad
    lodsw
; 09AAA: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 09AAC: 49
    dec cx
; 09AAD: ac
    lodsb
; 09AAE: a2fa5f
    mov byte [0x5ffa], al
; 09AB1: 53
    push bx
; 09AB2: 51
    push cx
; 09AB3: 52
    push dx
; 09AB4: 57
    push di
; 09AB5: 8bcb
    db 0x8B, 0xCB    ; mov cx, bx [raw: NASM encoding differs]
; 09AB7: e8d5ff
    call 0x9a8f
; 09ABA: 8bec
    db 0x8B, 0xEC    ; mov bp, sp [raw: NASM encoding differs]
; 09ABC: 8b4e04
    mov cx, word [bp + 4]
; 09ABF: 8bd9
    db 0x8B, 0xD9    ; mov bx, cx [raw: NASM encoding differs]
; 09AC1: e8cbff
    call 0x9a8f
; 09AC4: 8bec
    db 0x8B, 0xEC    ; mov bp, sp [raw: NASM encoding differs]
; 09AC6: 8bfa
    db 0x8B, 0xFA    ; mov di, dx [raw: NASM encoding differs]
; 09AC8: 8b5e06
    mov bx, word [bp + 6]
; 09ACB: e8c1ff
    call 0x9a8f
; 09ACE: 5f
    pop di
; 09ACF: 8bd7
    db 0x8B, 0xD7    ; mov dx, di [raw: NASM encoding differs]
; 09AD1: e8bbff
    call 0x9a8f
; 09AD4: 5a
    pop dx
; 09AD5: 59
    pop cx
; 09AD6: 5b
    pop bx
; 09AD7: c3
    ret
f_017E_98D8:
; 09AD8: e8c9fb
    call 0x96a4
; 09ADB: bec847
    mov si, 0x47c8
; 09ADE: ad
    lodsw
; 09ADF: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 09AE1: 7439
    je short 0x9b1c
; 09AE3: b411
    mov ah, 0x11
; 09AE5: f6e4
    mul ah
; 09AE7: 03f0
    db 0x03, 0xF0    ; add si, ax [raw: NASM encoding differs]
; 09AE9: 3bfe
    db 0x3B, 0xFE    ; cmp di, si [raw: NASM encoding differs]
; 09AEB: 732f
    jae short 0x9b1c
; 09AED: 804d0c80
    or byte [di + 0xc], 0x80
; 09AF1: 56
    push si
; 09AF2: 57
    push di
; 09AF3: 8bf7
    db 0x8B, 0xF7    ; mov si, di [raw: NASM encoding differs]
; 09AF5: e80301
    call 0x9bfb
; 09AF8: 5f
    pop di
; 09AF9: 59
    pop cx
; 09AFA: 57
    push di
; 09AFB: 8d7511
    lea si, [di + 0x11]
; 09AFE: 2bce
    db 0x2B, 0xCE    ; sub cx, si [raw: NASM encoding differs]
; 09B00: 7404
    je short 0x9b06
; 09B02: 1e
    push ds
; 09B03: 07
    pop es
; 09B04: f3a4
    rep movsb
; 09B06: ff0ec847
    dec word [0x47c8]
; 09B0A: 5f
    pop di
; 09B0B: be9553
    mov si, 0x5395
; 09B0E: b90400
    mov cx, 4
; 09B11: ad
    lodsw
; 09B12: 3bc7
    db 0x3B, 0xC7    ; cmp ax, di [raw: NASM encoding differs]
; 09B14: 7204
    jb short 0x9b1a
; 09B16: 836cfe11
    sub word [si - 2], 0x11
; 09B1A: e2f5
    loop short 0x9b11
; 09B1C: c3
    ret
; 09B1D: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 09B1F: 8a4600
    mov al, byte [bp]
; 09B22: 807e0300
    cmp byte [bp + 3], 0
; 09B26: 7431
    je short 0x9b59
; 09B28: 55
    push bp
; 09B29: e82d00
    call 0x9b59
; 09B2C: 5d
    pop bp
; 09B2D: 896d0f
    mov word [di + 0xf], bp
; 09B30: 56
    push si
; 09B31: 8bf5
    db 0x8B, 0xF5    ; mov si, bp [raw: NASM encoding differs]
; 09B33: bbffff
    mov bx, 0xffff
; 09B36: 43
    inc bx
; 09B37: 781e
    js short 0x9b57
; 09B39: 83c603
    add si, 3
; 09B3C: 803c00
    cmp byte [si], 0
; 09B3F: 75f5
    jne short 0x9b36
; 09B41: 0bdb
    db 0x0B, 0xDB    ; or bx, bx [raw: NASM encoding differs]
; 09B43: 7412
    je short 0x9b57
; 09B45: e8bd16
    call 0xb205
; 09B48: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 09B4A: d1e0
    shl ax, 1
; 09B4C: 03c3
    db 0x03, 0xC3    ; add ax, bx [raw: NASM encoding differs]
; 09B4E: 03e8
    db 0x03, 0xE8    ; add bp, ax [raw: NASM encoding differs]
; 09B50: 896d0d
    mov word [di + 0xd], bp
; 09B53: 804d0c01
    or byte [di + 0xc], 1
; 09B57: 5e
    pop si
; 09B58: c3
    ret
f_017E_9959:
; 09B59: 50
    push ax
; 09B5A: e847fb
    call 0x96a4
; 09B5D: 58
    pop ax
; 09B5E: e806fc
    call 0x9767
; 09B61: 56
    push si
; 09B62: bfc847
    mov di, 0x47c8
; 09B65: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 09B67: 8b05
    mov ax, word [di]
; 09B69: ff05
    inc word [di]
; 09B6B: b411
    mov ah, 0x11
; 09B6D: f6e4
    mul ah
; 09B6F: 95
    xchg bp, ax
; 09B70: 8d7b02
    lea di, [bp + di + 2]
; 09B73: 8915
    mov word [di], dx
; 09B75: 895d02
    mov word [di + 2], bx
; 09B78: 894508
    mov word [di + 8], ax
; 09B7B: 89750a
    mov word [di + 0xa], si
; 09B7E: c6450c00
    mov byte [di + 0xc], 0
; 09B82: e8d4fb
    call 0x9759
; 09B85: 26ad
    db 0x26, 0xAD    ; lodsw [raw: NASM encoding differs]
; 09B87: 80e40f
    and ah, 0xf
; 09B8A: 03d0
    db 0x03, 0xD0    ; add dx, ax [raw: NASM encoding differs]
; 09B8C: 26021c
    add bl, byte es:[si]
; 09B8F: 80d700
    adc bh, 0
; 09B92: 895504
    mov word [di + 4], dx
; 09B95: 895d06
    mov word [di + 6], bx
; 09B98: 5e
    pop si
; 09B99: c3
    ret
    db 0xE8, 0xBC, 0xFF, 0x8B, 0xF7, 0xEB, 0x5A    ; 09B9A:

; 09BA1: e800fb
    call 0x96a4
; 09BA4: 8b4508
    mov ax, word [di + 8]
; 09BA7: e8bdfb
    call 0x9767
; 09BAA: 2b15
    sub dx, word [di]
; 09BAC: 2b5d02
    sub bx, word [di + 2]
f_017E_99AF:
; 09BAF: e8f2fa
    call 0x96a4
; 09BB2: 8bf7
    db 0x8B, 0xF7    ; mov si, di [raw: NASM encoding differs]
; 09BB4: 83ec08
    sub sp, 8
; 09BB7: 8bfc
    db 0x8B, 0xFC    ; mov di, sp [raw: NASM encoding differs]
; 09BB9: 1e
    push ds
; 09BBA: 07
    pop es
; 09BBB: a5
    movsw
; 09BBC: a5
    movsw
; 09BBD: a5
    movsw
; 09BBE: a5
    movsw
; 09BBF: 83ee08
    sub si, 8
; 09BC2: 83ef08
    sub di, 8
; 09BC5: 0114
    add word [si], dx
; 09BC7: 015c02
    add word [si + 2], bx
; 09BCA: 015404
    add word [si + 4], dx
; 09BCD: 015c06
    add word [si + 6], bx
; 09BD0: 0bd2
    db 0x0B, 0xD2    ; or dx, dx [raw: NASM encoding differs]
; 09BD2: 7808
    js short 0x9bdc
; 09BD4: 8b4404
    mov ax, word [si + 4]
; 09BD7: 894504
    mov word [di + 4], ax
; 09BDA: eb04
    jmp short 0x9be0
; 09BDC: 8b04
    mov ax, word [si]
; 09BDE: 8905
    mov word [di], ax
; 09BE0: 0bdb
    db 0x0B, 0xDB    ; or bx, bx [raw: NASM encoding differs]
; 09BE2: 7808
    js short 0x9bec
; 09BE4: 8b4406
    mov ax, word [si + 6]
; 09BE7: 894506
    mov word [di + 6], ax
; 09BEA: eb06
    jmp short 0x9bf2
; 09BEC: 8b4402
    mov ax, word [si + 2]
; 09BEF: 894502
    mov word [di + 2], ax
; 09BF2: 8bf7
    db 0x8B, 0xF7    ; mov si, di [raw: NASM encoding differs]
; 09BF4: e80400
    call 0x9bfb
; 09BF7: 83c408
    add sp, 8
; 09BFA: c3
    ret
f_017E_99FB:
; 09BFB: e8a6fa
    call 0x96a4
; 09BFE: 803e0f6000
    cmp byte [0x600f], 0
; 09C03: 782d
    js short 0x9c32
; 09C05: a10d60
    mov ax, word [0x600d]
; 09C08: 3b4406
    cmp ax, word [si + 6]
; 09C0B: 7d25
    jge short 0x9c32
; 09C0D: 051000
    db 0x05, 0x10, 0x00    ; add ax, 0x10 [raw: NASM encoding differs]
; 09C10: 3b4402
    cmp ax, word [si + 2]
; 09C13: 7e1d
    jle short 0x9c32
; 09C15: a10b60
    mov ax, word [0x600b]
; 09C18: 3b4404
    cmp ax, word [si + 4]
; 09C1B: 7d15
    jge short 0x9c32
; 09C1D: 051000
    db 0x05, 0x10, 0x00    ; add ax, 0x10 [raw: NASM encoding differs]
; 09C20: 8b1c
    mov bx, word [si]
; 09C22: 80e70f
    and bh, 0xf
; 09C25: 3bc3
    db 0x3B, 0xC3    ; cmp ax, bx [raw: NASM encoding differs]
; 09C27: 7e09
    jle short 0x9c32
; 09C29: b838a7
    mov ax, 0xa738
; 09C2C: 50
    push ax
; 09C2D: 56
    push si
; 09C2E: e8ef0c
    call 0xa920
; 09C31: 5e
    pop si
; 09C32: 8cd8
    mov ax, ds
; 09C34: 8ec0
    mov es, ax
; 09C36: bf535e
    mov di, 0x5e53
; 09C39: bb0800
    mov bx, 8
; 09C3C: ad
    lodsw
; 09C3D: 3b01
    cmp ax, word [bx + di]
; 09C3F: 7d02
    jge short 0x9c43
; 09C41: 8b01
    mov ax, word [bx + di]
; 09C43: ab
    stosw
; 09C44: ad
    lodsw
; 09C45: 3b01
    cmp ax, word [bx + di]
; 09C47: 7d02
    jge short 0x9c4b
; 09C49: 8b01
    mov ax, word [bx + di]
; 09C4B: ab
    stosw
; 09C4C: ad
    lodsw
; 09C4D: 3b01
    cmp ax, word [bx + di]
; 09C4F: 7e02
    jle short 0x9c53
; 09C51: 8b01
    mov ax, word [bx + di]
; 09C53: 3b45fc
    cmp ax, word [di - 4]
; 09C56: 7ea2
    jle short 0x9bfa
; 09C58: ab
    stosw
; 09C59: ad
    lodsw
; 09C5A: 3b01
    cmp ax, word [bx + di]
; 09C5C: 7e02
    jle short 0x9c60
; 09C5E: 8b01
    mov ax, word [bx + di]
; 09C60: 3b45fc
    cmp ax, word [di - 4]
; 09C63: 7e95
    jle short 0x9bfa
; 09C65: ab
    stosw
; 09C66: e83efd
    call 0x99a7
; 09C69: 81ec0002
    sub sp, 0x200
; 09C6D: 8bfc
    db 0x8B, 0xFC    ; mov di, sp [raw: NASM encoding differs]
; 09C6F: 8b0ec847
    mov cx, word [0x47c8]
; 09C73: e359
    jcxz short 0x9cce
; 09C75: be535e
    mov si, 0x5e53
; 09C78: ad
    lodsw
; 09C79: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 09C7B: ad
    lodsw
; 09C7C: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 09C7E: ad
    lodsw
; 09C7F: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 09C81: 8b04
    mov ax, word [si]
; 09C83: beca47
    mov si, 0x47ca
; 09C86: 807c0c00
    cmp byte [si + 0xc], 0
; 09C8A: 7818
    js short 0x9ca4
; 09C8C: 392c
    cmp word [si], bp
; 09C8E: 7d14
    jge short 0x9ca4
; 09C90: 394402
    cmp word [si + 2], ax
; 09C93: 7d0f
    jge short 0x9ca4
; 09C95: 395404
    cmp word [si + 4], dx
; 09C98: 7e0a
    jle short 0x9ca4
; 09C9A: 395c06
    cmp word [si + 6], bx
; 09C9D: 7e05
    jle short 0x9ca4
; 09C9F: 8935
    mov word [di], si
; 09CA1: 83c702
    add di, 2
; 09CA4: 83c611
    add si, 0x11
; 09CA7: e2dd
    loop short 0x9c86
; 09CA9: 8bcf
    db 0x8B, 0xCF    ; mov cx, di [raw: NASM encoding differs]
; 09CAB: 2bcc
    db 0x2B, 0xCC    ; sub cx, sp [raw: NASM encoding differs]
; 09CAD: d1e9
    shr cx, 1
; 09CAF: 741d
    je short 0x9cce
; 09CB1: 8bf4
    db 0x8B, 0xF4    ; mov si, sp [raw: NASM encoding differs]
; 09CB3: 51
    push cx
; 09CB4: ff160e3e
    call word [0x3e0e]
; 09CB8: 7813
    js short 0x9ccd
; 09CBA: 33f6
    db 0x33, 0xF6    ; xor si, si [raw: NASM encoding differs]
; 09CBC: 8777fe
    xchg word [bx - 2], si
; 09CBF: 8b4408
    mov ax, word [si + 8]
; 09CC2: 8b14
    mov dx, word [si]
; 09CC4: 8b5c02
    mov bx, word [si + 2]
; 09CC7: e8a3fb
    call 0x986d
; 09CCA: 59
    pop cx
; 09CCB: ebe4
    jmp short 0x9cb1
; 09CCD: 59
    pop cx
; 09CCE: 8b36f65f
    mov si, word [0x5ff6]
; 09CD2: 0bf6
    db 0x0B, 0xF6    ; or si, si [raw: NASM encoding differs]
; 09CD4: 7414
    je short 0x9cea
; 09CD6: bf535e
    mov di, 0x5e53
; 09CD9: e81600
    call 0x9cf2
; 09CDC: 8b36f85f
    mov si, word [0x5ff8]
; 09CE0: 0bf6
    db 0x0B, 0xF6    ; or si, si [raw: NASM encoding differs]
; 09CE2: 7406
    je short 0x9cea
; 09CE4: bf535e
    mov di, 0x5e53
; 09CE7: e80800
    call 0x9cf2
; 09CEA: e859fd
    call 0x9a46
; 09CED: 81c40002
    add sp, 0x200
; 09CF1: c3
    ret
; 09CF2: ad
    lodsw
; 09CF3: 3b4504
    cmp ax, word [di + 4]
; 09CF6: 7d4e
    jge short 0x9d46
; 09CF8: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 09CFA: ad
    lodsw
; 09CFB: 3b4506
    cmp ax, word [di + 6]
; 09CFE: 7d46
    jge short 0x9d46
; 09D00: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 09D02: ad
    lodsw
; 09D03: 3b05
    cmp ax, word [di]
; 09D05: 7e3f
    jle short 0x9d46
; 09D07: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 09D09: ad
    lodsw
; 09D0A: 3b4502
    cmp ax, word [di + 2]
; 09D0D: 7e37
    jle short 0x9d46
; 09D0F: 3b15
    cmp dx, word [di]
; 09D11: 7302
    jae short 0x9d15
; 09D13: 8b15
    mov dx, word [di]
; 09D15: 3b6d04
    cmp bp, word [di + 4]
; 09D18: 7203
    jb short 0x9d1d
; 09D1A: 8b6d04
    mov bp, word [di + 4]
; 09D1D: 3b5d02
    cmp bx, word [di + 2]
; 09D20: 7303
    jae short 0x9d25
; 09D22: 8b5d02
    mov bx, word [di + 2]
; 09D25: 3b4506
    cmp ax, word [di + 6]
; 09D28: 7203
    jb short 0x9d2d
; 09D2A: 8b4506
    mov ax, word [di + 6]
; 09D2D: 2bea
    db 0x2B, 0xEA    ; sub bp, dx [raw: NASM encoding differs]
; 09D2F: 7615
    jbe short 0x9d46
; 09D31: 2bc3
    db 0x2B, 0xC3    ; sub ax, bx [raw: NASM encoding differs]
; 09D33: 7611
    jbe short 0x9d46
; 09D35: 8e06ec5f
    mov es, word [0x5fec]
; 09D39: 8e1eee5f
    mov ds, word [0x5fee]
; 09D3D: 36ff1e4444
    call far ss:[0x4444]
; 09D42: 8cd0
    mov ax, ss
; 09D44: 8ed8
    mov ds, ax
; 09D46: c3
    ret
f_017E_9B47:
; 09D47: ad
    lodsw
; 09D48: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 09D4A: e1fb
    loope short 0x9d47
; 09D4C: 7405
    je short 0x9d53
; 09D4E: 8bde
    db 0x8B, 0xDE    ; mov bx, si [raw: NASM encoding differs]
; 09D50: b80100
    mov ax, 1
; 09D53: 48
    dec ax
; 09D54: c3
    ret
    db 0xBA, 0xFF, 0xFF, 0xAD, 0x0B, 0xC0, 0x74, 0x19, 0x8B, 0xF8, 0x8B, 0x45, 0x04, 0x03, 0x45, 0x06    ; 09D55:
    db 0xF6, 0x45, 0x0C, 0x40, 0x74, 0x03, 0xB8, 0xFF, 0x7F, 0x3B, 0xC2, 0x77, 0x04, 0x8B, 0xD0, 0x8B    ; 09D65:
    db 0xDE, 0xE2, 0xE0, 0x0B, 0xD2, 0xC3    ; 09D75:

f_017E_9B7B:
; 09D7B: a1bf54
    mov ax, word [0x54bf]
; 09D7E: a3b453
    mov word [0x53b4], ax
; 09D81: c706b8537017
    mov word [0x53b8], 0x1770
; 09D87: c3
    ret
f_017E_9B88:
; 09D88: 8b36983a
    mov si, word [0x3a98]
; 09D8C: 81fe1100
    db 0x81, 0xFE, 0x11, 0x00    ; cmp si, 0x11 [raw: NASM encoding differs]
; 09D90: 7349
    jae short 0x9ddb
; 09D92: d1e6
    shl si, 1
; 09D94: d1e6
    shl si, 1
; 09D96: 8b943d3e
    mov dx, word [si + 0x3e3d]
; 09D9A: 8b9c3f3e
    mov bx, word [si + 0x3e3f]
; 09D9E: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 09DA0: 0bc2
    db 0x0B, 0xC2    ; or ax, dx [raw: NASM encoding differs]
; 09DA2: 7437
    je short 0x9ddb
; 09DA4: be193e
    mov si, 0x3e19
; 09DA7: 803e773900
    cmp byte [0x3977], 0
; 09DAC: 7510
    jne short 0x9dbe
; 09DAE: 53
    push bx
; 09DAF: bb0100
    mov bx, 1
; 09DB2: e82814
    call 0xb1dd
; 09DB5: 5b
    pop bx
; 09DB6: be103e
    mov si, 0x3e10
; 09DB9: 7403
    je short 0x9dbe
; 09DBB: be153e
    mov si, 0x3e15
; 09DBE: ac
    lodsb
; 09DBF: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 09DC1: 7415
    je short 0x9dd8
; 09DC3: 7908
    jns short 0x9dcd
; 09DC5: b82c01
    mov ax, 0x12c
; 09DC8: e8f913
    call 0xb1c4
; 09DCB: ebf1
    jmp short 0x9dbe
; 09DCD: 56
    push si
; 09DCE: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 09DD0: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 09DD2: e80700
    call 0x9ddc
; 09DD5: 5e
    pop si
; 09DD6: ebe6
    jmp short 0x9dbe
; 09DD8: e85bfc
    call 0x9a36
; 09DDB: c3
    ret
f_017E_9BDC:
; 09DDC: 53
    push bx
; 09DDD: 52
    push dx
; 09DDE: ff36bf54
    push word [0x54bf]
; 09DE2: 8bf5
    db 0x8B, 0xF5    ; mov si, bp [raw: NASM encoding differs]
; 09DE4: d1e6
    shl si, 1
; 09DE6: d1e6
    shl si, 1
; 09DE8: 2b941d3e
    sub dx, word [si + 0x3e1d]
; 09DEC: 7302
    jae short 0x9df0
; 09DEE: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 09DF0: 2b9c1f3e
    sub bx, word [si + 0x3e1f]
; 09DF4: 7302
    jae short 0x9df8
; 09DF6: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 09DF8: 1e
    push ds
; 09DF9: 8e06ee5f
    mov es, word [0x5fee]
; 09DFD: 8e1eec5f
    mov ds, word [0x5fec]
; 09E01: 36ff1e9844
    call far ss:[0x4498]
; 09E06: 1f
    pop ds
; 09E07: 5b
    pop bx
; 09E08: a1bf54
    mov ax, word [0x54bf]
; 09E0B: 2bc3
    db 0x2B, 0xC3    ; sub ax, bx [raw: NASM encoding differs]
; 09E0D: 3a06fc5f
    cmp al, byte [0x5ffc]
; 09E11: 72f5
    jb short 0x9e08
; 09E13: 5a
    pop dx
; 09E14: 5b
    pop bx
; 09E15: c3
    ret
; 09E16: 4e
    dec si
; 09E17: f7c60008
    test si, 0x800
; 09E1B: 7426
    je short 0x9e43
; 09E1D: 81e6ff07
    and si, 0x7ff
; 09E21: d1e6
    shl si, 1
; 09E23: 360336ee53
    add si, word ss:[0x53ee]
; 09E28: 368e1ef053
    mov ds, word ss:[0x53f0]
; 09E2D: 8b34
    mov si, word [si]
; 09E2F: 56
    push si
; 09E30: 368b36ee53
    mov si, word ss:[0x53ee]
; 09E35: 8b34
    mov si, word [si]
; 09E37: 83ee02
    sub si, 2
; 09E3A: 8b34
    mov si, word [si]
; 09E3C: 368936f653
    mov word ss:[0x53f6], si
; 09E41: 5e
    pop si
; 09E42: c3
    ret
; 09E43: d1e6
    shl si, 1
; 09E45: 16
    push ss
; 09E46: 1f
    pop ds
; 09E47: 8bb4da60
    mov si, word [si + 0x60da]
; 09E4B: c3
    ret
; 09E4C: ac
    lodsb
; 09E4D: 2c30
    sub al, 0x30
; 09E4F: 3c09
    cmp al, 9
; 09E51: 77f9
    ja short 0x9e4c
; 09E53: ac
    lodsb
; 09E54: 2c30
    sub al, 0x30
; 09E56: 3c09
    cmp al, 9
; 09E58: 76f9
    jbe short 0x9e53
; 09E5A: 4e
    dec si
; 09E5B: c3
    ret
; 09E5C: 89164b5e
    mov word [0x5e4b], dx
; 09E60: 891e4d5e
    mov word [0x5e4d], bx
; 09E64: 89164f5e
    mov word [0x5e4f], dx
; 09E68: 891e515e
    mov word [0x5e51], bx
; 09E6C: c3
    ret
; 09E6D: 8b164b5e
    mov dx, word [0x5e4b]
; 09E71: 8b1e4d5e
    mov bx, word [0x5e4d]
; 09E75: c3
    ret
; 09E76: c706f03ba49c
    mov word [0x3bf0], 0x9ca4
; 09E7C: c706de532d55
    mov word [0x53de], 0x552d
; 09E82: c3
    ret
f_017E_9C83:
; 09E83: c706f03b399d
    mov word [0x3bf0], 0x9d39
; 09E89: c706de53ad55
    mov word [0x53de], 0x55ad
; 09E8F: c3
    ret
; 09E90: c706f03b0b9d
    mov word [0x3bf0], 0x9d0b
; 09E96: c706de532d55
    mov word [0x53de], 0x552d
; 09E9C: c3
    ret
    db 0xC7, 0x06, 0xF0, 0x3B, 0x72, 0x9D, 0xC3, 0x50, 0x53, 0x51, 0x52, 0x56, 0x57, 0x55, 0x32, 0xE4    ; 09E9D: "...;r..PSQRVWU2."
    db 0x8B, 0xF0, 0xD1, 0xE6, 0xD1, 0xE6, 0xD1, 0xE6, 0x03, 0xF0, 0x03, 0x36, 0xEC, 0x3B, 0xBB, 0x2D    ; 09EAD:
    db 0x55, 0xD7, 0xE8, 0xAB, 0xFF, 0x01, 0x06, 0x4B, 0x5E, 0x8A, 0xC8, 0xB5, 0x09, 0xA1, 0xFA, 0x5F    ; 09EBD:
    db 0x8E, 0x06, 0xF0, 0x5F, 0xFF, 0x1E, 0x20, 0x44, 0x5D, 0x5F, 0x5E, 0x5A, 0x59, 0x5B, 0x58, 0xC3    ; 09ECD: "..._.. D]_^ZY[X."
    db 0x41, 0x44, 0x45, 0x4C, 0x4F, 0x50, 0x53, 0x54, 0x55, 0x21, 0x1E, 0x1C, 0x21, 0x19, 0x18, 0x18    ; 09EDD: "ADELOPSTU!..!..."
    db 0x17, 0x1F    ; 09EED:

; 09EEF: 51
    push cx
; 09EF0: 57
    push di
; 09EF1: 06
    push es
; 09EF2: 0e
    push cs
; 09EF3: 07
    pop es
; 09EF4: bfdd9c
    mov di, 0x9cdd
; 09EF7: b90900
    mov cx, 9
; 09EFA: f2ae
    repne scasb
; 09EFC: 07
    pop es
; 09EFD: f9
    stc
; 09EFE: 7508
    jne short 0x9f08
; 09F00: 2e8a4508
    mov al, byte cs:[di + 8]
; 09F04: b40c
    mov ah, 0xc
; 09F06: 2ae1
    db 0x2A, 0xE1    ; sub ah, cl [raw: NASM encoding differs]
; 09F08: 5f
    pop di
; 09F09: 59
    pop cx
; 09F0A: c3
    ret
    db 0xE8, 0x68, 0xFF, 0xE8, 0xDE, 0xFF, 0x72, 0x91, 0xE8, 0x61, 0x11, 0x50, 0xB8, 0x32, 0x00, 0xE8    ; 09F0B:
    db 0x8A, 0xF7, 0xE8, 0x4D, 0xFF, 0x58, 0x8A, 0xCC, 0x32, 0xE4, 0x01, 0x06, 0x4B, 0x5E, 0x8A, 0xC1    ; 09F1B:
    db 0x83, 0xEB, 0x13, 0x73, 0x02, 0x33, 0xDB, 0xE8, 0x5F, 0xF8, 0xE8, 0x52, 0x11, 0xC3    ; 09F2B:

; 09F39: 50
    push ax
; 09F3A: 53
    push bx
; 09F3B: 51
    push cx
; 09F3C: 52
    push dx
; 09F3D: 56
    push si
; 09F3E: 57
    push di
; 09F3F: 55
    push bp
; 09F40: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 09F42: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 09F44: d1e6
    shl si, 1
; 09F46: d1e6
    shl si, 1
; 09F48: d1e6
    shl si, 1
; 09F4A: 2bf0
    db 0x2B, 0xF0    ; sub si, ax [raw: NASM encoding differs]
; 09F4C: 0336ee3b
    add si, word [0x3bee]
; 09F50: bbad55
    mov bx, 0x55ad
; 09F53: d7
    xlatb
; 09F54: e816ff
    call 0x9e6d
; 09F57: 01064b5e
    add word [0x5e4b], ax
; 09F5B: 8ac8
    db 0x8A, 0xC8    ; mov cl, al [raw: NASM encoding differs]
; 09F5D: b507
    mov ch, 7
; 09F5F: a1fa5f
    mov ax, word [0x5ffa]
; 09F62: 8e06f05f
    mov es, word [0x5ff0]
; 09F66: ff1e2044
    call far [0x4420]
; 09F6A: 5d
    pop bp
; 09F6B: 5f
    pop di
; 09F6C: 5e
    pop si
; 09F6D: 5a
    pop dx
; 09F6E: 59
    pop cx
; 09F6F: 5b
    pop bx
; 09F70: 58
    pop ax
; 09F71: c3
    ret
    db 0xE8, 0x02, 0x11, 0x32, 0xE4, 0x2C, 0x20, 0x50, 0xB8, 0x35, 0x00, 0xE8, 0x27, 0xF7, 0x58, 0x50    ; 09F72: "...2., P.5..'.XP"
    db 0xE8, 0xD4, 0xF7, 0x26, 0xAD, 0x32, 0xE4, 0x04, 0x02, 0xE8, 0xDF, 0xFE, 0x01, 0x06, 0x4B, 0x5E    ; 09F82:
    db 0x58, 0xE8, 0xFE, 0xF7, 0xE8, 0xF1, 0x10, 0xC3    ; 09F92:

; 09F9A: 890efa5f
    mov word [0x5ffa], cx
; 09F9E: e8bbfe
    call 0x9e5c
; 09FA1: 56
    push si
; 09FA2: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 09FA4: e86ffe
    call 0x9e16
; 09FA7: e81700
    call 0x9fc1
; 09FAA: 5e
    pop si
; 09FAB: c3
    ret
; 09FAC: ad
    lodsw
; 09FAD: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 09FAF: 40
    inc ax
; 09FB0: 74f9
    je short 0x9fab
; 09FB2: ad
    lodsw
; 09FB3: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 09FB5: ad
    lodsw
; 09FB6: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 09FB8: ad
    lodsw
; 09FB9: 91
    xchg cx, ax
; 09FBA: 56
    push si
; 09FBB: e8dcff
    call 0x9f9a
; 09FBE: 5e
    pop si
; 09FBF: ebeb
    jmp short 0x9fac
; 09FC1: ac
    lodsb
; 09FC2: 3cff
    cmp al, 0xff
; 09FC4: 74e5
    je short 0x9fab
; 09FC6: 3c0d
    cmp al, 0xd
; 09FC8: 7414
    je short 0x9fde
; 09FCA: 3c1b
    cmp al, 0x1b
; 09FCC: 742e
    je short 0x9ffc
; 09FCE: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 09FD0: 7906
    jns short 0x9fd8
; 09FD2: 53
    push bx
; 09FD3: bba63a
    mov bx, 0x3aa6
; 09FD6: d7
    xlatb
; 09FD7: 5b
    pop bx
; 09FD8: ff16f03b
    call word [0x3bf0]
; 09FDC: ebe3
    jmp short 0x9fc1
; 09FDE: a14f5e
    mov ax, word [0x5e4f]
; 09FE1: a34b5e
    mov word [0x5e4b], ax
; 09FE4: b80a00
    mov ax, 0xa
; 09FE7: 813ef03b399d
    cmp word [0x3bf0], 0x9d39
; 09FED: 7503
    jne short 0x9ff2
; 09FEF: b80700
    mov ax, 7
; 09FF2: 0106515e
    add word [0x5e51], ax
; 09FF6: 01064d5e
    add word [0x5e4d], ax
; 09FFA: ebc5
    jmp short 0x9fc1
; 09FFC: ac
    lodsb
; 09FFD: 3c59
    cmp al, 0x59
; 09FFF: 740a
    db 0x74    ; je short 0xa00b [raw: NASM encoding differs]
