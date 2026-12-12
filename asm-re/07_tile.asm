; 07 tile - DUNEDEM.EXE file offsets 0x07000..0x07FFF
;
; Part of the byte-exact NASM reconstruction of dunedemo\DUNEDEM.EXE
; (SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,
; 66,404 bytes). Concatenated in asm-re\order.txt order; build.bat verifies
; the result is byte-identical to build\unpacked.exe.
;
; Tile contents: file 0x07000..0x07FFF
;   = code segment 017E offsets 0x6E00..0x7DFF
;   (1342 instruction lines, 39 db lines in the raw generated tile).
;
; Naming: function entries use the f_017E_<offset> convention from
; c-re\src\funcs.h; semantic renames are layered on as each function is
; understood. Offsets in comments are FILE offsets (the byte authority).
[bits 16]
org 0x7000

    db 0xE8, 0xE8, 0x9D, 0x2B, 0x5F, 0x5E, 0xC3, 0xC6, 0x06, 0xE2, 0x51, 0x01, 0xE8, 0x10, 0xEE, 0xE8    ; 07000:
    db 0x5E, 0xF7, 0xE8, 0xA4, 0xE5, 0xE8, 0x06, 0xE1, 0xA0, 0x4B, 0x18, 0x3C, 0x42, 0x77, 0x16, 0xE8    ; 07010:
    db 0x66, 0xED, 0x73, 0x11, 0xA2, 0x4C, 0x18, 0x56, 0xE8, 0xD3, 0xED, 0x5E, 0x8B, 0x7C, 0x04, 0xE8    ; 07020:
    db 0xD8, 0xF7, 0xE8, 0x4D, 0xF5, 0xC3, 0x8B, 0x3E, 0xBE, 0x10, 0x8A, 0x45, 0x09, 0xA2, 0x4B, 0x18    ; 07030:
    db 0xE8, 0xFC, 0xE1, 0xFF, 0x16, 0xF4, 0x51, 0xEB, 0xBE, 0xE8, 0x91, 0xE2, 0x80, 0x3E, 0x24, 0x00    ; 07040:
    db 0x00, 0x74, 0xE2, 0x83, 0x3E, 0x7C, 0x11, 0x02, 0x72, 0xDC, 0xA1, 0x4B, 0x18, 0x0A, 0xC0, 0x75    ; 07050:
    db 0x16, 0x8A, 0xC4, 0x0A, 0xC0, 0x74, 0x10, 0xA2, 0x4B, 0x18, 0xE8, 0x1B, 0xED, 0xE8, 0x29, 0xED    ; 07060:
    db 0x74, 0x95, 0xC6, 0x06, 0x4B, 0x18, 0x00, 0xBE, 0xC8, 0x47, 0xAD, 0x8B, 0xC8, 0xE3, 0xB6, 0xA0    ; 07070:
    db 0x4B, 0x18, 0xB7, 0xFF, 0x33, 0xFF, 0x8B, 0x6C, 0x0A, 0x80, 0x7E, 0x03, 0x80, 0x73, 0x0F, 0x8A    ; 07080:
    db 0x66, 0x00, 0x2A, 0xE0, 0x74, 0x08, 0x3A, 0xE7, 0x77, 0x04, 0x8A, 0xFC, 0x8B, 0xFE, 0x83, 0xC6    ; 07090:
    db 0x11, 0xE2, 0xE3, 0x0B, 0xFF, 0x74, 0x8E, 0x8B, 0xF7, 0x8B, 0x74, 0x0A, 0x8A, 0x04, 0x83, 0x3E    ; 070A0:
    db 0x7C, 0x11, 0x02, 0x73, 0x09, 0x8B, 0x7C, 0x04, 0x3B, 0x3E, 0xBE, 0x10, 0x75, 0x0F, 0x3A, 0x06    ; 070B0:
    db 0x4B, 0x18, 0x74, 0x06, 0xA2, 0x4B, 0x18, 0xE9, 0x3D, 0xFF, 0xE9, 0x3D, 0xF7, 0xC7, 0x06, 0x99    ; 070C0:
    db 0x53, 0x00, 0x00, 0xC3, 0x80, 0x3E, 0x4B, 0x18, 0x00, 0x74, 0x33, 0xE8, 0x41, 0xED, 0xC6, 0x06    ; 070D0:
    db 0x4B, 0x18, 0x00, 0xE9, 0x8A, 0xF6, 0x80, 0x3E, 0xFA, 0x51, 0x00, 0x74, 0x06, 0xE8, 0x03, 0x00    ; 070E0:
    db 0xE9, 0x6A, 0xA6    ; 070F0: ".j."

; 070F3: 803e4b1800
    cmp byte [0x184b], 0
; 070F8: 7414
    je short 0x710e
; 070FA: e87a3f
    call 0xb077
; 070FD: c606fa5100
    mov byte [0x51fa], 0
; 07102: e80a00
    call 0x710f
; 07105: c706e3330000
    mov word [0x33e3], 0
; 0710B: e87c3f
    call 0xb08a
; 0710E: c3
    ret
; 0710F: c706fc530000
    mov word [0x53fc], 0
; 07115: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 07117: 803e0600ff
    cmp byte [6], 0xff
; 0711C: 7427
    je short 0x7145
; 0711E: b87840
    mov ax, 0x4078
; 07121: 803e060020
    cmp byte [6], 0x20
; 07126: 7207
    jb short 0x712f
; 07128: 803e090003
    cmp byte [9], 3
; 0712D: 7316
    jae short 0x7145
; 0712F: 57
    push di
; 07130: 8b3ebe10
    mov di, word [0x10be]
; 07134: e8e4f9
    call 0x6b1b
; 07137: 5f
    pop di
; 07138: b87800
    mov ax, 0x78
; 0713B: 803ef45200
    cmp byte [0x52f4], 0
; 07140: 7503
    jne short 0x7145
; 07142: 80cc40
    or ah, 0x40
; 07145: bd0138
    mov bp, 0x3801
; 07148: 89460e
    mov word [bp + 0xe], ax
; 0714B: 833e7c1102
    cmp word [0x117c], 2
; 07150: 7320
    jae short 0x7172
; 07152: c746066b40
    mov word [bp + 6], 0x406b
; 07157: 8b3ebe10
    mov di, word [0x10be]
; 0715B: 0bff
    db 0x0B, 0xFF    ; or di, di [raw: NASM encoding differs]
; 0715D: 7423
    je short 0x7182
; 0715F: 8a4509
    mov al, byte [di + 9]
; 07162: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 07164: 741c
    je short 0x7182
; 07166: e81fec
    call 0x5d88
; 07169: 7317
    jae short 0x7182
; 0716B: 816606ffbf
    and word [bp + 6], 0xbfff
; 07170: eb10
    jmp short 0x7182
; 07172: b83d00
    mov ax, 0x3d
; 07175: 833ec84700
    cmp word [0x47c8], 0
; 0717A: 7503
    jne short 0x717f
; 0717C: 80cc40
    or ah, 0x40
; 0717F: 894606
    mov word [bp + 6], ax
; 07182: bb1c12
    mov bx, 0x121c
; 07185: e8b82f
    call 0xa140
; 07188: e91925
    jmp near 0x96a4
; 0718B: be3a14
    mov si, 0x143a
; 0718E: eb0d
    jmp short 0x719d
; 07190: be3214
    mov si, 0x1432
; 07193: eb08
    jmp short 0x719d
; 07195: be2e14
    mov si, 0x142e
; 07198: eb03
    jmp short 0x719d
; 0719A: be3614
    mov si, 0x1436
; 0719D: a801
    test al, 1
; 0719F: 7424
    je short 0x71c5
; 071A1: 803ef25100
    cmp byte [0x51f2], 0
; 071A6: 790c
    jns short 0x71b4
; 071A8: e87830
    call 0xa223
; 071AB: 81fd3938
    cmp bp, 0x3839
; 071AF: 7414
    je short 0x71c5
; 071B1: e829e1
    call 0x52dd
; 071B4: ad
    lodsw
; 071B5: 01063020
    add word [0x2030], ax
; 071B9: ad
    lodsw
; 071BA: 01063220
    add word [0x2032], ax
; 071BE: e884f5
    call 0x6745
; 071C1: ff16f451
    call word [0x51f4]
; 071C5: c3
    ret
; 071C6: c3
    ret
; 071C7: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 071C9: 74fb
    je short 0x71c6
; 071CB: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 071CD: e8462c
    call 0x9e16
; 071D0: bf56c0
    mov di, 0xc056
; 071D3: 57
    push di
; 071D4: e8e100
    call 0x72b8
; 071D7: 8cd0
    mov ax, ss
; 071D9: 8ed8
    mov ds, ax
; 071DB: 5e
    pop si
; 071DC: ac
    lodsb
; 071DD: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 071DF: 7806
    js short 0x71e7
; 071E1: 4e
    dec si
; 071E2: e8ab01
    call 0x7390
; 071E5: ebf5
    jmp short 0x71dc
; 071E7: 3cf0
    cmp al, 0xf0
; 071E9: 73db
    jae short 0x71c6
; 071EB: 3cd0
    cmp al, 0xd0
; 071ED: 7330
    jae short 0x721f
; 071EF: 3cc0
    cmp al, 0xc0
; 071F1: 7321
    jae short 0x7214
; 071F3: 3cb0
    cmp al, 0xb0
; 071F5: 7316
    jae short 0x720d
; 071F7: 250300
    db 0x25, 0x03, 0x00    ; and ax, 3 [raw: NASM encoding differs]
; 071FA: 48
    dec ax
; 071FB: d1e0
    shl ax, 1
; 071FD: d1e0
    shl ax, 1
; 071FF: d1e0
    shl ax, 1
; 07201: bd1d39
    mov bp, 0x391d
; 07204: 03e8
    db 0x03, 0xE8    ; add bp, ax [raw: NASM encoding differs]
; 07206: 56
    push si
; 07207: e87e05
    call 0x7788
; 0720A: 5e
    pop si
; 0720B: ebcf
    jmp short 0x71dc
; 0720D: 240f
    and al, 0xf
; 0720F: a2d753
    mov byte [0x53d7], al
; 07212: ebc8
    jmp short 0x71dc
; 07214: 250f00
    db 0x25, 0x0F, 0x00    ; and ax, 0xf [raw: NASM encoding differs]
; 07217: 050a00
    db 0x05, 0x0A, 0x00    ; add ax, 0xa [raw: NASM encoding differs]
; 0721A: a34d39
    mov word [0x394d], ax
; 0721D: ebbd
    jmp short 0x71dc
; 0721F: 8a3c
    mov bh, byte [si]
; 07221: 46
    inc si
; 07222: 3cd2
    cmp al, 0xd2
; 07224: 7428
    je short 0x724e
; 07226: 3cd3
    cmp al, 0xd3
; 07228: 742a
    je short 0x7254
; 0722A: 8a1c
    mov bl, byte [si]
; 0722C: 46
    inc si
; 0722D: 3cd0
    cmp al, 0xd0
; 0722F: 7429
    je short 0x725a
; 07231: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 07233: 8a14
    mov dl, byte [si]
; 07235: 8a5c01
    mov bl, byte [si + 1]
; 07238: 83c602
    add si, 2
; 0723B: 32f6
    db 0x32, 0xF6    ; xor dh, dh [raw: NASM encoding differs]
; 0723D: 32ff
    db 0x32, 0xFF    ; xor bh, bh [raw: NASM encoding differs]
; 0723F: 0316d353
    add dx, word [0x53d3]
; 07243: 031ed553
    add bx, word [0x53d5]
; 07247: 56
    push si
; 07248: e84925
    call 0x9794
; 0724B: 5e
    pop si
; 0724C: eb8e
    jmp short 0x71dc
; 0724E: 883ecd53
    mov byte [0x53cd], bh
; 07252: eb88
    jmp short 0x71dc
; 07254: 883ecb53
    mov byte [0x53cb], bh
; 07258: eb82
    jmp short 0x71dc
; 0725A: 8ad7
    db 0x8A, 0xD7    ; mov dl, bh [raw: NASM encoding differs]
; 0725C: 32f6
    db 0x32, 0xF6    ; xor dh, dh [raw: NASM encoding differs]
; 0725E: 32ff
    db 0x32, 0xFF    ; xor bh, bh [raw: NASM encoding differs]
; 07260: 0316d353
    add dx, word [0x53d3]
; 07264: 031ed553
    add bx, word [0x53d5]
; 07268: 8916cf53
    mov word [0x53cf], dx
; 0726C: 891ed153
    mov word [0x53d1], bx
; 07270: e969ff
    jmp near 0x71dc
; 07273: 16
    push ss
; 07274: 07
    pop es
; 07275: bfe6c1
    mov di, 0xc1e6
; 07278: ac
    lodsb
; 07279: 3cfe
    cmp al, 0xfe
; 0727B: 7334
    jae short 0x72b1
; 0727D: 3ce0
    cmp al, 0xe0
; 0727F: 7303
    jae short 0x7284
; 07281: aa
    stosb
; 07282: ebf4
    jmp short 0x7278
; 07284: 240f
    and al, 0xf
; 07286: 8ae8
    db 0x8A, 0xE8    ; mov ch, al [raw: NASM encoding differs]
; 07288: ad
    lodsw
; 07289: 8acc
    db 0x8A, 0xCC    ; mov cl, ah [raw: NASM encoding differs]
; 0728B: 25ff3f
    and ax, 0x3fff
; 0728E: d0e9
    shr cl, 1
; 07290: d0e9
    shr cl, 1
; 07292: 80e130
    and cl, 0x30
; 07295: 0acd
    db 0x0A, 0xCD    ; or cl, ch [raw: NASM encoding differs]
; 07297: 32ed
    db 0x32, 0xED    ; xor ch, ch [raw: NASM encoding differs]
; 07299: 56
    push si
; 0729A: 368b36f653
    mov si, word ss:[0x53f6]
; 0729F: 03f0
    db 0x03, 0xF0    ; add si, ax [raw: NASM encoding differs]
; 072A1: f3a4
    rep movsb
; 072A3: 5e
    pop si
; 072A4: 803cff
    cmp byte [si], 0xff
; 072A7: 7407
    je short 0x72b0
; 072A9: 26c60520
    mov byte es:[di], 0x20
; 072AD: 47
    inc di
; 072AE: ebc8
    jmp short 0x7278
; 072B0: ac
    lodsb
; 072B1: aa
    stosb
; 072B2: bee6c1
    mov si, 0xc1e6
; 072B5: 16
    push ss
; 072B6: 1f
    pop ds
; 072B7: c3
    ret
; 072B8: 83ec32
    sub sp, 0x32
; 072BB: 8bec
    db 0x8B, 0xEC    ; mov bp, sp [raw: NASM encoding differs]
; 072BD: 16
    push ss
; 072BE: 07
    pop es
; 072BF: 803c20
    cmp byte [si], 0x20
; 072C2: 7503
    jne short 0x72c7
; 072C4: 46
    inc si
; 072C5: ebf8
    jmp short 0x72bf
; 072C7: ac
    lodsb
; 072C8: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 072CA: 7803
    js short 0x72cf
; 072CC: aa
    stosb
; 072CD: ebf8
    jmp short 0x72c7
; 072CF: 3cf0
    cmp al, 0xf0
; 072D1: 7348
    jae short 0x731b
; 072D3: 3cd0
    cmp al, 0xd0
; 072D5: 732f
    jae short 0x7306
; 072D7: 3ca0
    cmp al, 0xa0
; 072D9: 733d
    jae short 0x7318
; 072DB: 3c90
    cmp al, 0x90
; 072DD: 7202
    jb short 0x72e1
; 072DF: eb60
    jmp short 0x7341
; 072E1: 3c80
    cmp al, 0x80
; 072E3: 7505
    jne short 0x72ea
; 072E5: ad
    lodsw
; 072E6: 86e0
    db 0x86, 0xE0    ; xchg al, ah [raw: NASM encoding differs]
; 072E8: eb0c
    jmp short 0x72f6
; 072EA: 250f00
    db 0x25, 0x0F, 0x00    ; and ax, 0xf [raw: NASM encoding differs]
; 072ED: d1e0
    shl ax, 1
; 072EF: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 072F1: 368b87e011
    mov ax, word ss:[bx + 0x11e0]
; 072F6: 897600
    mov word [bp], si
; 072F9: 8c5e02
    mov word [bp + 2], ds
; 072FC: 83c504
    add bp, 4
; 072FF: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 07301: e8122b
    call 0x9e16
; 07304: ebc1
    jmp short 0x72c7
; 07306: aa
    stosb
; 07307: a4
    movsb
; 07308: 3cd2
    cmp al, 0xd2
; 0730A: 7202
    jb short 0x730e
; 0730C: ebb9
    jmp short 0x72c7
; 0730E: a4
    movsb
; 0730F: 3cd0
    cmp al, 0xd0
; 07311: 7502
    jne short 0x7315
; 07313: ebb2
    jmp short 0x72c7
; 07315: a5
    movsw
; 07316: ebaf
    jmp short 0x72c7
; 07318: aa
    stosb
; 07319: ebac
    jmp short 0x72c7
; 0731B: 8bdc
    db 0x8B, 0xDC    ; mov bx, sp [raw: NASM encoding differs]
; 0731D: 3beb
    db 0x3B, 0xEB    ; cmp bp, bx [raw: NASM encoding differs]
; 0731F: 740b
    je short 0x732c
; 07321: 83ed04
    sub bp, 4
; 07324: 8b7600
    mov si, word [bp]
; 07327: 8e5e02
    mov ds, word [bp + 2]
; 0732A: eb9b
    jmp short 0x72c7
; 0732C: aa
    stosb
; 0732D: 3cff
    cmp al, 0xff
; 0732F: 7502
    jne short 0x7333
; 07331: 33f6
    db 0x33, 0xF6    ; xor si, si [raw: NASM encoding differs]
; 07333: 368936f853
    mov word ss:[0x53f8], si
; 07338: 368c1efa53
    mov word ss:[0x53fa], ds
; 0733D: 83c432
    add sp, 0x32
; 07340: c3
    ret
; 07341: 55
    push bp
; 07342: 8ad8
    db 0x8A, 0xD8    ; mov bl, al [raw: NASM encoding differs]
; 07344: ac
    lodsb
; 07345: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 07347: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 07349: 8b860000
    db 0x8B, 0x86, 0x00, 0x00    ; mov ax, word [bp] [raw: NASM encoding differs]
; 0734D: 80fb92
    cmp bl, 0x92
; 07350: 7402
    je short 0x7354
; 07352: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 07354: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 07356: b91027
    mov cx, 0x2710
; 07359: f7f1
    div cx
; 0735B: 8ad8
    db 0x8A, 0xD8    ; mov bl, al [raw: NASM encoding differs]
; 0735D: b96400
    mov cx, 0x64
; 07360: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 07362: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 07364: f7f1
    div cx
; 07366: d40a
    aam 0xa
; 07368: 92
    xchg dx, ax
; 07369: d40a
    aam 0xa
; 0736B: 93
    xchg bx, ax
; 0736C: b90500
    mov cx, 5
; 0736F: eb08
    jmp short 0x7379
; 07371: 8ac6
    db 0x8A, 0xC6    ; mov al, dh [raw: NASM encoding differs]
; 07373: 8af2
    db 0x8A, 0xF2    ; mov dh, dl [raw: NASM encoding differs]
; 07375: 8ad7
    db 0x8A, 0xD7    ; mov dl, bh [raw: NASM encoding differs]
; 07377: 8afb
    db 0x8A, 0xFB    ; mov bh, bl [raw: NASM encoding differs]
; 07379: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 0737B: e1f4
    loope short 0x7371
; 0737D: 41
    inc cx
; 0737E: 0430
    add al, 0x30
; 07380: aa
    stosb
; 07381: 8ac6
    db 0x8A, 0xC6    ; mov al, dh [raw: NASM encoding differs]
; 07383: 8af2
    db 0x8A, 0xF2    ; mov dh, dl [raw: NASM encoding differs]
; 07385: 8ad7
    db 0x8A, 0xD7    ; mov dl, bh [raw: NASM encoding differs]
; 07387: 8afb
    db 0x8A, 0xFB    ; mov bh, bl [raw: NASM encoding differs]
; 07389: e2f3
    loop short 0x737e
; 0738B: 5d
    pop bp
; 0738C: e938ff
    jmp near 0x72c7
; 0738F: c3
    ret
; 07390: 833edc5300
    cmp word [0x53dc], 0
; 07395: 750b
    jne short 0x73a2
; 07397: e8bd01
    call 0x7557
; 0739A: 72f3
    jb short 0x738f
; 0739C: e8e903
    call 0x7788
; 0739F: eb1a
    jmp short 0x73bb
; 073A1: 90
    nop
; 073A2: 56
    push si
; 073A3: e8dd02
    call 0x7683
; 073A6: 5e
    pop si
; 073A7: a176c3
    mov ax, word [0xc376]
; 073AA: b40a
    mov ah, 0xa
; 073AC: f6e4
    mul ah
; 073AE: 3b06cb53
    cmp ax, word [0x53cb]
; 073B2: 7207
    jb short 0x73bb
; 073B4: 56
    push si
; 073B5: e86401
    call 0x751c
; 073B8: 5e
    pop si
; 073B9: ebd5
    jmp short 0x7390
; 073BB: e89702
    call 0x7655
; 073BE: 8b16cf53
    mov dx, word [0x53cf]
; 073C2: 8b1ed153
    mov bx, word [0x53d1]
; 073C6: e8932a
    call 0x9e5c
; 073C9: bd76c3
    mov bp, 0xc376
; 073CC: c706d8530a00
    mov word [0x53d8], 0xa
; 073D2: f606d75304
    test byte [0x53d7], 4
; 073D7: 7425
    je short 0x73fe
; 073D9: 8b5e00
    mov bx, word [bp]
; 073DC: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 073DE: a1cb53
    mov ax, word [0x53cb]
; 073E1: 2d0800
    db 0x2D, 0x08, 0x00    ; sub ax, 8 [raw: NASM encoding differs]
; 073E4: 4b
    dec bx
; 073E5: 7408
    je short 0x73ef
; 073E7: f7f3
    div bx
; 073E9: a3d853
    mov word [0x53d8], ax
; 073EC: eb10
    jmp short 0x73fe
; 073EE: 90
    nop
; 073EF: d1e8
    shr ax, 1
; 073F1: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 073F3: 8b164b5e
    mov dx, word [0x5e4b]
; 073F7: 031e4d5e
    add bx, word [0x5e4d]
; 073FB: e85e2a
    call 0x9e5c
; 073FE: f606d75308
    test byte [0x53d7], 8
; 07403: 741d
    je short 0x7422
; 07405: 8b4600
    mov ax, word [bp]
; 07408: b40a
    mov ah, 0xa
; 0740A: f6e4
    mul ah
; 0740C: 8b1ecb53
    mov bx, word [0x53cb]
; 07410: 2bd8
    db 0x2B, 0xD8    ; sub bx, ax [raw: NASM encoding differs]
; 07412: a3cb53
    mov word [0x53cb], ax
; 07415: d1eb
    shr bx, 1
; 07417: 8b164b5e
    mov dx, word [0x5e4b]
; 0741B: 031e4d5e
    add bx, word [0x5e4d]
; 0741F: e83a2a
    call 0x9e5c
; 07422: 8b5600
    mov dx, word [bp]
; 07425: 83c502
    add bp, 2
; 07428: 52
    push dx
; 07429: 8b4e00
    mov cx, word [bp]
; 0742C: 83c502
    add bp, 2
; 0742F: 8b5600
    mov dx, word [bp]
; 07432: 8b5e02
    mov bx, word [bp + 2]
; 07435: 83c504
    add bp, 4
; 07438: e36b
    jcxz short 0x74a5
; 0743A: f606d75302
    test byte [0x53d7], 2
; 0743F: 7427
    je short 0x7468
; 07441: 8ac2
    db 0x8A, 0xC2    ; mov al, dl [raw: NASM encoding differs]
; 07443: 8ad1
    db 0x8A, 0xD1    ; mov dl, cl [raw: NASM encoding differs]
; 07445: feca
    dec dl
; 07447: 7402
    je short 0x744b
; 07449: f6e2
    mul dl
; 0744B: 02c3
    db 0x02, 0xC3    ; add al, bl [raw: NASM encoding differs]
; 0744D: 8ad0
    db 0x8A, 0xD0    ; mov dl, al [raw: NASM encoding differs]
; 0744F: 8ac1
    db 0x8A, 0xC1    ; mov al, cl [raw: NASM encoding differs]
; 07451: fec8
    dec al
; 07453: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 07455: d1e0
    shl ax, 1
; 07457: 2bd0
    db 0x2B, 0xD0    ; sub dx, ax [raw: NASM encoding differs]
; 07459: d1e0
    shl ax, 1
; 0745B: 2bd0
    db 0x2B, 0xD0    ; sub dx, ax [raw: NASM encoding differs]
; 0745D: d1ea
    shr dx, 1
; 0745F: 01164b5e
    add word [0x5e4b], dx
; 07463: 8026d753fe
    and byte [0x53d7], 0xfe
; 07468: 58
    pop ax
; 07469: 50
    push ax
; 0746A: 3d0100
    db 0x3D, 0x01, 0x00    ; cmp ax, 1 [raw: NASM encoding differs]
; 0746D: 7407
    je short 0x7476
; 0746F: f606d75301
    test byte [0x53d7], 1
; 07474: 7506
    jne short 0x747c
; 07476: ba0600
    mov dx, 6
; 07479: bb0000
    mov bx, 0
; 0747C: 891eda53
    mov word [0x53da], bx
; 07480: ac
    lodsb
; 07481: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 07483: 7841
    js short 0x74c6
; 07485: 3c20
    cmp al, 0x20
; 07487: 7430
    je short 0x74b9
; 07489: 7356
    jae short 0x74e1
; 0748B: 3c0d
    cmp al, 0xd
; 0748D: 742a
    je short 0x74b9
; 0748F: 3c06
    cmp al, 6
; 07491: 741c
    je short 0x74af
; 07493: 3c08
    cmp al, 8
; 07495: 741d
    je short 0x74b4
; 07497: 3c01
    cmp al, 1
; 07499: 750d
    jne short 0x74a8
; 0749B: a1fa5f
    mov ax, word [0x5ffa]
; 0749E: 86e0
    db 0x86, 0xE0    ; xchg al, ah [raw: NASM encoding differs]
; 074A0: a3fa5f
    mov word [0x5ffa], ax
; 074A3: ebdb
    jmp short 0x7480
; 074A5: eb40
    jmp short 0x74e7
; 074A7: 90
    nop
; 074A8: 240f
    and al, 0xf
; 074AA: a2fa5f
    mov byte [0x5ffa], al
; 074AD: ebd1
    jmp short 0x7480
; 074AF: e8d129
    call 0x9e83
; 074B2: ebcc
    jmp short 0x7480
; 074B4: e8bf29
    call 0x9e76
; 074B7: ebc7
    jmp short 0x7480
; 074B9: 803c20
    cmp byte [si], 0x20
; 074BC: 7405
    je short 0x74c3
; 074BE: 803c0d
    cmp byte [si], 0xd
; 074C1: 7503
    jne short 0x74c6
; 074C3: 46
    inc si
; 074C4: ebf3
    jmp short 0x74b9
; 074C6: 49
    dec cx
; 074C7: 741e
    je short 0x74e7
; 074C9: 52
    push dx
; 074CA: 03164b5e
    add dx, word [0x5e4b]
; 074CE: 833eda5300
    cmp word [0x53da], 0
; 074D3: 7405
    je short 0x74da
; 074D5: 42
    inc dx
; 074D6: ff0eda53
    dec word [0x53da]
; 074DA: 89164b5e
    mov word [0x5e4b], dx
; 074DE: 5a
    pop dx
; 074DF: eb9f
    jmp short 0x7480
; 074E1: ff16f03b
    call word [0x3bf0]
; 074E5: eb99
    jmp short 0x7480
; 074E7: 8b164f5e
    mov dx, word [0x5e4f]
; 074EB: 8b1e515e
    mov bx, word [0x5e51]
; 074EF: a1d853
    mov ax, word [0x53d8]
; 074F2: 03d8
    db 0x03, 0xD8    ; add bx, ax [raw: NASM encoding differs]
; 074F4: 2906cb53
    sub word [0x53cb], ax
; 074F8: 7306
    jae short 0x7500
; 074FA: c706cb530000
    mov word [0x53cb], 0
; 07500: e85929
    call 0x9e5c
; 07503: 5a
    pop dx
; 07504: 4a
    dec dx
; 07505: 7403
    je short 0x750a
; 07507: e91eff
    jmp near 0x7428
; 0750A: 8b164f5e
    mov dx, word [0x5e4f]
; 0750E: 8b1e515e
    mov bx, word [0x5e51]
; 07512: 8916cf53
    mov word [0x53cf], dx
; 07516: 891ed153
    mov word [0x53d1], bx
; 0751A: 4e
    dec si
; 0751B: c3
    ret
; 0751C: 833edc5300
    cmp word [0x53dc], 0
; 07521: 7433
    je short 0x7556
; 07523: c706dc530000
    mov word [0x53dc], 0
; 07529: bddb33
    mov bp, 0x33db
; 0752C: bef666
    mov si, 0x66f6
; 0752F: 8e06f45f
    mov es, word [0x5ff4]
; 07533: ff1e6c44
    call far [0x446c]
; 07537: bedb33
    mov si, 0x33db
; 0753A: c744080000
    mov word [si + 8], 0
; 0753F: e86824
    call 0x99aa
; 07542: 8b360754
    mov si, word [0x5407]
; 07546: 0bf6
    db 0x0B, 0xF6    ; or si, si [raw: NASM encoding differs]
; 07548: 7409
    je short 0x7553
; 0754A: c7064a500000
    mov word [0x504a], 0
; 07550: e8b80a
    call 0x800b
; 07553: e8e024
    call 0x9a36
; 07556: c3
    ret
; 07557: c606d75309
    mov byte [0x53d7], 9
; 0755C: c706fa5ff000
    mov word [0x5ffa], 0xf0
; 07562: 803ef25100
    cmp byte [0x51f2], 0
; 07567: 741c
    je short 0x7585
; 07569: 833ef65100
    cmp word [0x51f6], 0
; 0756E: 750f
    jne short 0x757f
; 07570: e8043b
    call 0xb077
; 07573: 06
    push es
; 07574: 8b36f851
    mov si, word [0x51f8]
; 07578: e896f0
    call 0x6611
; 0757B: 07
    pop es
; 0757C: e80b3b
    call 0xb08a
; 0757F: bd3539
    mov bp, 0x3935
; 07582: e9bb00
    jmp near 0x7640
; 07585: 833ee253ff
    cmp word [0x53e2], -1
; 0758A: 7517
    jne short 0x75a3
; 0758C: b81000
    mov ax, 0x10
; 0758F: a3c253
    mov word [0x53c2], ax
; 07592: a3c453
    mov word [0x53c4], ax
; 07595: b008
    mov al, 8
; 07597: a3c653
    mov word [0x53c6], ax
; 0759A: a3c853
    mov word [0x53c8], ax
; 0759D: bd3d39
    mov bp, 0x393d
; 075A0: e99d00
    jmp near 0x7640
; 075A3: 803eb30000
    cmp byte [0xb3], 0
; 075A8: 7422
    je short 0x75cc
; 075AA: bd4539
    mov bp, 0x3945
; 075AD: c706c2533c00
    mov word [0x53c2], 0x3c
; 075B3: c706c4533200
    mov word [0x53c4], 0x32
; 075B9: b80a00
    mov ax, 0xa
; 075BC: a3c653
    mov word [0x53c6], ax
; 075BF: a3c853
    mov word [0x53c8], ax
; 075C2: c606fa5f64
    mov byte [0x5ffa], 0x64
; 075C7: e8c628
    call 0x9e90
; 075CA: eb74
    jmp short 0x7640
; 075CC: 803e773900
    cmp byte [0x3977], 0
; 075D1: 7418
    je short 0x75eb
; 075D3: bd6f39
    mov bp, 0x396f
; 075D6: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 075D8: a3c653
    mov word [0x53c6], ax
; 075DB: a3c853
    mov word [0x53c8], ax
; 075DE: a3c253
    mov word [0x53c2], ax
; 075E1: a3c453
    mov word [0x53c4], ax
; 075E4: c606fa5f06
    mov byte [0x5ffa], 6
; 075E9: eb55
    jmp short 0x7640
; 075EB: bd1d39
    mov bp, 0x391d
; 075EE: b90300
    mov cx, 3
; 075F1: 8b4604
    mov ax, word [bp + 4]
; 075F4: 2b06c253
    sub ax, word [0x53c2]
; 075F8: 2b06c453
    sub ax, word [0x53c4]
; 075FC: a3cd53
    mov word [0x53cd], ax
; 075FF: 56
    push si
; 07600: 51
    push cx
; 07601: e87f00
    call 0x7683
; 07604: 59
    pop cx
; 07605: 5e
    pop si
; 07606: a176c3
    mov ax, word [0xc376]
; 07609: b40a
    mov ah, 0xa
; 0760B: f6e4
    mul ah
; 0760D: 0306c653
    add ax, word [0x53c6]
; 07611: 0306c853
    add ax, word [0x53c8]
; 07615: 3b4606
    cmp ax, word [bp + 6]
; 07618: 7218
    jb short 0x7632
; 0761A: 83c508
    add bp, 8
; 0761D: e2d2
    loop short 0x75f1
; 0761F: 83ed08
    sub bp, 8
; 07622: 41
    inc cx
; 07623: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 07625: a3c653
    mov word [0x53c6], ax
; 07628: 8706c853
    xchg word [0x53c8], ax
; 0762C: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 0762E: 75c1
    jne short 0x75f1
; 07630: f9
    stc
; 07631: c3
    ret
; 07632: 49
    dec cx
; 07633: 741e
    je short 0x7653
; 07635: bb0100
    mov bx, 1
; 07638: e8a23b
    call 0xb1dd
; 0763B: 7416
    je short 0x7653
; 0763D: 83c508
    add bp, 8
; 07640: 8b4604
    mov ax, word [bp + 4]
; 07643: 2b06c253
    sub ax, word [0x53c2]
; 07647: 2b06c453
    sub ax, word [0x53c4]
; 0764B: a3cd53
    mov word [0x53cd], ax
; 0764E: 56
    push si
; 0764F: e83100
    call 0x7683
; 07652: 5e
    pop si
; 07653: f8
    clc
; 07654: c3
    ret
; 07655: f606d75301
    test byte [0x53d7], 1
; 0765A: 7426
    je short 0x7682
; 0765C: 56
    push si
; 0765D: be76c3
    mov si, 0xc376
; 07660: ad
    lodsw
; 07661: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 07663: ad
    lodsw
; 07664: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 07666: 740d
    je short 0x7675
; 07668: ad
    lodsw
; 07669: 3d2800
    db 0x3D, 0x28, 0x00    ; cmp ax, 0x28 [raw: NASM encoding differs]
; 0766C: 730e
    jae short 0x767c
; 0766E: 83c602
    add si, 2
; 07671: e2f0
    loop short 0x7663
; 07673: 5e
    pop si
; 07674: c3
    ret
; 07675: 83c604
    add si, 4
; 07678: e2e9
    loop short 0x7663
; 0767A: 5e
    pop si
; 0767B: c3
    ret
; 0767C: 8026d753fe
    and byte [0x53d7], 0xfe
; 07681: 5e
    pop si
; 07682: c3
    ret
; 07683: 1e
    push ds
; 07684: 07
    pop es
; 07685: c606ca5300
    mov byte [0x53ca], 0
; 0768A: bf78c3
    mov di, 0xc378
; 0768D: 32f6
    db 0x32, 0xF6    ; xor dh, dh [raw: NASM encoding differs]
; 0768F: 8b1ecd53
    mov bx, word [0x53cd]
; 07693: 32d2
    db 0x32, 0xD2    ; xor dl, dl [raw: NASM encoding differs]
; 07695: 8a04
    mov al, byte [si]
; 07697: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 07699: 7846
    js short 0x76e1
; 0769B: 3c0d
    cmp al, 0xd
; 0769D: 7407
    je short 0x76a6
; 0769F: 3c20
    cmp al, 0x20
; 076A1: 7515
    jne short 0x76b8
; 076A3: 46
    inc si
; 076A4: ebef
    jmp short 0x7695
; 076A6: e86200
    call 0x770b
; 076A9: c745fc0600
    mov word [di - 4], 6
; 076AE: c745fe0000
    mov word [di - 2], 0
; 076B3: 32d2
    db 0x32, 0xD2    ; xor dl, dl [raw: NASM encoding differs]
; 076B5: 46
    inc si
; 076B6: ebdd
    jmp short 0x7695
; 076B8: e88200
    call 0x773d
; 076BB: 0bc9
    db 0x0B, 0xC9    ; or cx, cx [raw: NASM encoding differs]
; 076BD: 74d6
    je short 0x7695
; 076BF: 83c106
    add cx, 6
; 076C2: 2bd9
    db 0x2B, 0xD9    ; sub bx, cx [raw: NASM encoding differs]
; 076C4: 7204
    jb short 0x76ca
; 076C6: fec2
    inc dl
; 076C8: ebcb
    jmp short 0x7695
; 076CA: 83c306
    add bx, 6
; 076CD: 7807
    js short 0x76d6
; 076CF: fec2
    inc dl
; 076D1: e83700
    call 0x770b
; 076D4: ebbf
    jmp short 0x7695
; 076D6: 0ad2
    db 0x0A, 0xD2    ; or dl, dl [raw: NASM encoding differs]
; 076D8: 742a
    je short 0x7704
; 076DA: 03d9
    db 0x03, 0xD9    ; add bx, cx [raw: NASM encoding differs]
; 076DC: e82c00
    call 0x770b
; 076DF: ebe1
    jmp short 0x76c2
; 076E1: 0ad2
    db 0x0A, 0xD2    ; or dl, dl [raw: NASM encoding differs]
; 076E3: 7403
    je short 0x76e8
; 076E5: e82300
    call 0x770b
; 076E8: c745fc0600
    mov word [di - 4], 6
; 076ED: c745fe0000
    mov word [di - 2], 0
; 076F2: c7050000
    mov word [di], 0
; 076F6: c745020000
    mov word [di + 2], 0
; 076FB: 32d2
    db 0x32, 0xD2    ; xor dl, dl [raw: NASM encoding differs]
; 076FD: 86f2
    db 0x86, 0xF2    ; xchg dl, dh [raw: NASM encoding differs]
; 076FF: 891676c3
    mov word [0xc376], dx
; 07703: c3
    ret
; 07704: c70676c3c800
    mov word [0xc376], 0xc8
; 0770A: c3
    ret
; 0770B: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 0770D: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 0770F: ab
    stosw
; 07710: 0006ca53
    add byte [0x53ca], al
; 07714: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 07716: 741c
    je short 0x7734
; 07718: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 0771A: feca
    dec dl
; 0771C: 7402
    je short 0x7720
; 0771E: f6f2
    div dl
; 07720: 050600
    db 0x05, 0x06, 0x00    ; add ax, 6 [raw: NASM encoding differs]
; 07723: 8adc
    db 0x8A, 0xDC    ; mov bl, ah [raw: NASM encoding differs]
; 07725: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 07727: ab
    stosw
; 07728: 8ac3
    db 0x8A, 0xC3    ; mov al, bl [raw: NASM encoding differs]
; 0772A: ab
    stosw
; 0772B: fec6
    inc dh
; 0772D: 32d2
    db 0x32, 0xD2    ; xor dl, dl [raw: NASM encoding differs]
; 0772F: 8b1ecd53
    mov bx, word [0x53cd]
; 07733: c3
    ret
; 07734: ab
    stosw
; 07735: ab
    stosw
; 07736: fec6
    inc dh
; 07738: 8b1ecd53
    mov bx, word [0x53cd]
; 0773C: c3
    ret
; 0773D: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 0773F: 53
    push bx
; 07740: 8b1ede53
    mov bx, word [0x53de]
; 07744: ac
    lodsb
; 07745: 3c20
    cmp al, 0x20
; 07747: 743c
    je short 0x7785
; 07749: 721e
    jb short 0x7769
; 0774B: 7838
    js short 0x7785
; 0774D: 813ef03b0b9d
    cmp word [0x3bf0], 0x9d0b
; 07753: 750f
    jne short 0x7764
; 07755: 81fe57c0
    cmp si, 0xc057
; 07759: 7509
    jne short 0x7764
; 0775B: e89127
    call 0x9eef
; 0775E: 7204
    jb short 0x7764
; 07760: 02c8
    db 0x02, 0xC8    ; add cl, al [raw: NASM encoding differs]
; 07762: ebe0
    jmp short 0x7744
; 07764: d7
    xlatb
; 07765: 02c8
    db 0x02, 0xC8    ; add cl, al [raw: NASM encoding differs]
; 07767: ebdb
    jmp short 0x7744
; 07769: 3c0d
    cmp al, 0xd
; 0776B: 7418
    je short 0x7785
; 0776D: 3c06
    cmp al, 6
; 0776F: 740c
    je short 0x777d
; 07771: 3c08
    cmp al, 8
; 07773: 75cf
    jne short 0x7744
; 07775: c706de532d55
    mov word [0x53de], 0x552d
; 0777B: ebc7
    jmp short 0x7744
; 0777D: c706de53ad55
    mov word [0x53de], 0x55ad
; 07783: ebbf
    jmp short 0x7744
; 07785: 4e
    dec si
; 07786: 5b
    pop bx
; 07787: c3
    ret
; 07788: 892edc53
    mov word [0x53dc], bp
; 0778C: bfdb33
    mov di, 0x33db
; 0778F: 1e
    push ds
; 07790: 07
    pop es
; 07791: 8b4600
    mov ax, word [bp]
; 07794: ab
    stosw
; 07795: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 07797: 0306c253
    add ax, word [0x53c2]
; 0779B: a3cf53
    mov word [0x53cf], ax
; 0779E: a3d353
    mov word [0x53d3], ax
; 077A1: 8b4602
    mov ax, word [bp + 2]
; 077A4: ab
    stosw
; 077A5: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 077A7: 0306c653
    add ax, word [0x53c6]
; 077AB: a3d153
    mov word [0x53d1], ax
; 077AE: a3d553
    mov word [0x53d5], ax
; 077B1: 8b4604
    mov ax, word [bp + 4]
; 077B4: 03d0
    db 0x03, 0xD0    ; add dx, ax [raw: NASM encoding differs]
; 077B6: 2b06c253
    sub ax, word [0x53c2]
; 077BA: 2b06c453
    sub ax, word [0x53c4]
; 077BE: a3cd53
    mov word [0x53cd], ax
; 077C1: 8b4606
    mov ax, word [bp + 6]
; 077C4: 03d8
    db 0x03, 0xD8    ; add bx, ax [raw: NASM encoding differs]
; 077C6: 2b06c653
    sub ax, word [0x53c6]
; 077CA: 2b06c853
    sub ax, word [0x53c8]
; 077CE: a3cb53
    mov word [0x53cb], ax
; 077D1: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 077D3: 3d4001
    cmp ax, 0x140
; 077D6: 7203
    jb short 0x77db
; 077D8: b84001
    mov ax, 0x140
; 077DB: ab
    stosw
; 077DC: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 077DE: ab
    stosw
; 077DF: 803ef25100
    cmp byte [0x51f2], 0
; 077E4: 753d
    jne short 0x7823
; 077E6: 803eb30000
    cmp byte [0xb3], 0
; 077EB: 755a
    jne short 0x7847
; 077ED: 803e773900
    cmp byte [0x3977], 0
; 077F2: 752e
    jne short 0x7822
; 077F4: 56
    push si
; 077F5: bef666
    mov si, 0x66f6
; 077F8: bddb33
    mov bp, 0x33db
; 077FB: b88000
    mov ax, 0x80
; 077FE: 894608
    mov word [bp + 8], ax
; 07801: a3ff33
    mov word [0x33ff], ax
; 07804: c7460c4179
    mov word [bp + 0xc], 0x7941
; 07809: 8e06f45f
    mov es, word [0x5ff4]
; 0780D: ff1e6844
    call far [0x4468]
; 07811: e88c1e
    call 0x96a0
; 07814: bedb33
    mov si, 0x33db
; 07817: 8e06ec5f
    mov es, word [0x5fec]
; 0781B: b81c00
    mov ax, 0x1c
; 0781E: e8b320
    call 0x98d4
; 07821: 5e
    pop si
; 07822: c3
    ret
; 07823: 56
    push si
; 07824: bedb33
    mov si, 0x33db
; 07827: c744088000
    mov word [si + 8], 0x80
; 0782C: c7440cf565
    mov word [si + 0xc], 0x65f5
; 07831: 836c0202
    sub word [si + 2], 2
; 07835: a0e917
    mov al, byte [0x17e9]
; 07838: 8e06f05f
    mov es, word [0x5ff0]
; 0783C: ff1e2c44
    call far [0x442c]
; 07840: 8306dd3302
    add word [0x33dd], 2
; 07845: 5e
    pop si
; 07846: c3
    ret
; 07847: 56
    push si
; 07848: b83200
    mov ax, 0x32
; 0784B: e8591e
    call 0x96a7
; 0784E: b80300
    mov ax, 3
; 07851: be4539
    mov si, 0x3945
; 07854: 8e06ec5f
    mov es, word [0x5fec]
; 07858: e87920
    call 0x98d4
; 0785B: 5e
    pop si
; 0785C: c3
    ret
; 0785D: 8a440e
    mov al, byte [si + 0xe]
; 07860: 3c0f
    cmp al, 0xf
; 07862: bb6b00
    mov bx, 0x6b
; 07865: ba444f
    mov dx, 0x4f44
; 07868: 742e
    je short 0x7898
; 0786A: 3c0e
    cmp al, 0xe
; 0786C: 7510
    jne short 0x787e
; 0786E: bb6e00
    mov bx, 0x6e
; 07871: ba147a
    mov dx, 0x7a14
; 07874: f606080010
    test byte [8], 0x10
; 07879: 741d
    je short 0x7898
; 0787B: 43
    inc bx
; 0787C: eb1a
    jmp short 0x7898
; 0787E: 8a4c0f
    mov cl, byte [si + 0xf]
; 07881: bb6940
    mov bx, 0x4069
; 07884: f6c180
    test cl, 0x80
; 07887: 750f
    jne short 0x7898
; 07889: 80e7bf
    and bh, 0xbf
; 0788C: ba2b7a
    mov dx, 0x7a2b
; 0788F: f6c140
    test cl, 0x40
; 07892: 7404
    je short 0x7898
; 07894: 43
    inc bx
; 07895: bacd79
    mov dx, 0x79cd
; 07898: bdc936
    mov bp, 0x36c9
; 0789B: 895e06
    mov word [bp + 6], bx
; 0789E: 895608
    mov word [bp + 8], dx
; 078A1: c606af6001
    mov byte [0x60af], 1
; 078A6: bbd47b
    mov bx, 0x7bd4
; 078A9: e99428
    jmp near 0xa140
f_017E_76AC:
; 078AC: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 078AE: 3c0d
    cmp al, 0xd
; 078B0: 723f
    jb short 0x78f1
; 078B2: 750c
    jne short 0x78c0
; 078B4: 8b3ebe10
    mov di, word [0x10be]
; 078B8: 8a25
    mov ah, byte [di]
; 078BA: d0ec
    shr ah, 1
; 078BC: fec4
    inc ah
; 078BE: eb31
    jmp short 0x78f1
; 078C0: 8b369d53
    mov si, word [0x539d]
; 078C4: 3c0e
    cmp al, 0xe
; 078C6: 740b
    je short 0x78d3
; 078C8: a0b253
    mov al, byte [0x53b2]
; 078CB: d1e0
    shl ax, 1
; 078CD: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 078CF: 8bb49f53
    mov si, word [si + 0x539f]
; 078D3: 8a04
    mov al, byte [si]
; 078D5: 52
    push dx
; 078D6: b203
    mov dl, 3
; 078D8: f6f2
    div dl
; 078DA: b20f
    mov dl, 0xf
; 078DC: 0ae4
    db 0x0A, 0xE4    ; or ah, ah [raw: NASM encoding differs]
; 078DE: 7402
    je short 0x78e2
; 078E0: b211
    mov dl, 0x11
; 078E2: 3ac2
    db 0x3A, 0xC2    ; cmp al, dl [raw: NASM encoding differs]
; 078E4: 7204
    jb short 0x78ea
; 078E6: 2ac2
    db 0x2A, 0xC2    ; sub al, dl [raw: NASM encoding differs]
; 078E8: ebf8
    jmp short 0x78e2
; 078EA: 5a
    pop dx
; 078EB: 86c4
    db 0x86, 0xC4    ; xchg ah, al [raw: NASM encoding differs]
; 078ED: 040e
    add al, 0xe
; 078EF: fec4
    inc ah
; 078F1: 88260f54
    mov byte [0x540f], ah
; 078F5: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 078F7: c3
    ret
f_017E_76F8:
; 078F8: a1e253
    mov ax, word [0x53e2]
f_017E_76FB:
; 078FB: c706e4530000
    mov word [0x53e4], 0
; 07901: 3d0c00
    db 0x3D, 0x0C, 0x00    ; cmp ax, 0xc [raw: NASM encoding differs]
; 07904: 750d
    jne short 0x7913
; 07906: f606171010
    test byte [0x1017], 0x10
; 0790B: 7406
    je short 0x7913
; 0790D: c706e4530a00
    mov word [0x53e4], 0xa
; 07913: e896ff
    call 0x78ac
; 07916: 3b06983a
    cmp ax, word [0x3a98]
; 0791A: 7444
    je short 0x7960
; 0791C: 50
    push ax
; 0791D: e84e05
    call 0x7e6e
; 07920: 58
    pop ax
; 07921: a3983a
    mov word [0x3a98], ax
; 07924: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 07926: e83700
    call 0x7960
; 07929: 8a849a3a
    mov al, byte [si + 0x3a9a]
; 0792D: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 0792F: a31d39
    mov word [0x391d], ax
; 07932: a32539
    mov word [0x3925], ax
; 07935: a32d39
    mov word [0x392d], ax
; 07938: 1e
    push ds
; 07939: 1e
    push ds
; 0793A: 07
    pop es
; 0793B: c536d75f
    lds si, [0x5fd7]
; 0793F: 8b1c
    mov bx, word [si]
; 07941: 0370fe
    add si, word [bx + si - 2]
; 07944: 83c604
    add si, 4
; 07947: bfe933
    mov di, 0x33e9
; 0794A: a5
    movsw
; 0794B: a5
    movsw
; 0794C: a5
    movsw
; 0794D: a5
    movsw
; 0794E: 8bc6
    db 0x8B, 0xC6    ; mov ax, si [raw: NASM encoding differs]
; 07950: 050200
    db 0x05, 0x02, 0x00    ; add ax, 2 [raw: NASM encoding differs]
; 07953: 36a30b54
    mov word ss:[0x540b], ax
; 07957: 0334
    add si, word [si]
; 07959: 3689360954
    mov word ss:[0x5409], si
; 0795E: 1f
    pop ds
; 0795F: c3
    ret
f_017E_7760:
; 07960: 050200
    db 0x05, 0x02, 0x00    ; add ax, 2 [raw: NASM encoding differs]
; 07963: e9411d
    jmp near 0x96a7
; 07966: e8ba28
    call 0xa223
; 07969: 81fd5936
    cmp bp, 0x3659
; 0796D: 752a
    jne short 0x7999
; 0796F: 803ed21100
    cmp byte [0x11d2], 0
; 07974: 753e
    jne short 0x79b4
; 07976: e83f00
    call 0x79b8
; 07979: 7339
    jae short 0x79b4
; 0797B: 80f927
    cmp cl, 0x27
; 0797E: 7435
    je short 0x79b5
; 07980: 80f90f
    cmp cl, 0xf
; 07983: 730c
    jae short 0x7991
; 07985: b010
    mov al, 0x10
; 07987: f6e1
    mul cl
; 07989: 05480f
    add ax, 0xf48
; 0798C: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 0798E: ff6404
    jmp word [si + 4]
; 07991: 80e90f
    sub cl, 0xf
; 07994: 8ac1
    db 0x8A, 0xC1    ; mov al, cl [raw: NASM encoding differs]
; 07996: e90101
    jmp near 0x7a9a
; 07999: 81fdc936
    cmp bp, 0x36c9
; 0799D: 7515
    jne short 0x79b4
; 0799F: e85a00
    call 0x79fc
; 079A2: 7310
    jae short 0x79b4
; 079A4: 3b0ee253
    cmp cx, word [0x53e2]
; 079A8: 7503
    jne short 0x79ad
; 079AA: e98701
    jmp near 0x7b34
; 079AD: 51
    push cx
; 079AE: e81b27
    call 0xa0cc
; 079B1: 59
    pop cx
; 079B2: ebd1
    jmp short 0x7985
; 079B4: c3
    ret
; 079B5: e947c3
    jmp near 0x3cff
; 079B8: 81fb9800
    cmp bx, 0x98
; 079BC: 733e
    jae short 0x79fc
; 079BE: be2154
    mov si, 0x5421
; 079C1: b91700
    mov cx, 0x17
; 079C4: ad
    lodsw
; 079C5: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 079C7: ad
    lodsw
; 079C8: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 079CA: 0bff
    db 0x0B, 0xFF    ; or di, di [raw: NASM encoding differs]
; 079CC: 780e
    js short 0x79dc
; 079CE: 2bfa
    db 0x2B, 0xFA    ; sub di, dx [raw: NASM encoding differs]
; 079D0: 83ffe0
    cmp di, -0x20
; 079D3: 7207
    jb short 0x79dc
; 079D5: 2beb
    db 0x2B, 0xEB    ; sub bp, bx [raw: NASM encoding differs]
; 079D7: 83fdb0
    cmp bp, -0x50
; 079DA: 7342
    jae short 0x7a1e
; 079DC: e2e6
    loop short 0x79c4
; 079DE: a17753
    mov ax, word [0x5377]
; 079E1: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 079E3: 7416
    je short 0x79fb
; 079E5: 2bc2
    db 0x2B, 0xC2    ; sub ax, dx [raw: NASM encoding differs]
; 079E7: 3db2ff
    db 0x3D, 0xB2, 0xFF    ; cmp ax, 0xffb2 [raw: NASM encoding differs]
; 079EA: f5
    cmc
; 079EB: 730e
    jae short 0x79fb
; 079ED: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 079EF: 2b067953
    sub ax, word [0x5379]
; 079F3: 3d3c00
    db 0x3D, 0x3C, 0x00    ; cmp ax, 0x3c [raw: NASM encoding differs]
; 079F6: 7303
    jae short 0x79fb
; 079F8: b92700
    mov cx, 0x27
; 079FB: c3
    ret
; 079FC: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 079FE: 8a0ec210
    mov cl, byte [0x10c2]
; 07A02: 80f9ff
    cmp cl, 0xff
; 07A05: 74ad
    je short 0x79b4
; 07A07: bf0534
    mov di, 0x3405
; 07A0A: e8a02a
    call 0xa4ad
; 07A0D: 72a5
    jb short 0x79b4
; 07A0F: 8a0ec310
    mov cl, byte [0x10c3]
; 07A13: 80f9ff
    cmp cl, 0xff
; 07A16: 749c
    je short 0x79b4
; 07A18: bf1334
    mov di, 0x3413
; 07A1B: e98f2a
    jmp near 0xa4ad
; 07A1E: 83e917
    sub cx, 0x17
; 07A21: f7d9
    neg cx
; 07A23: f9
    stc
; 07A24: c3
    ret
    db 0x32, 0xC0, 0xE9, 0x83, 0x00, 0xB0, 0x01, 0xEB, 0x7F, 0x90, 0xB0, 0x02, 0xEB, 0x7A, 0xB8, 0xC7    ; 07A25:
    db 0x19, 0x2E, 0xA3, 0xA5, 0x81, 0xB8, 0xD7, 0x1B, 0x2E, 0xA3, 0xA7, 0x81, 0xB0, 0x03, 0xEB, 0x68    ; 07A35:
    db 0xB0, 0x04, 0xEB, 0x64, 0xB8, 0xB5, 0x20, 0x2E, 0xA3, 0xA5, 0x81, 0xB0, 0x05, 0xEB, 0x59, 0xB0    ; 07A45:
    db 0x06, 0xEB, 0x55, 0xB0, 0x07, 0xEB, 0x51, 0xB0, 0x08, 0xEB, 0x4D, 0xB0, 0x09, 0xEB, 0x49, 0xB0    ; 07A55:
    db 0x0A, 0xEB, 0x45, 0xB0, 0x0B, 0xEB, 0x41, 0x8B, 0x36, 0xAF, 0x53, 0xE8, 0xDC, 0xAB, 0xB0, 0x0C    ; 07A65:
    db 0xEB, 0x36, 0xB8, 0xB7, 0x1A, 0x2E, 0xA3, 0xA5, 0x81, 0xB8, 0x44, 0x1B, 0x2E, 0xA3, 0xA7, 0x81    ; 07A75:
    db 0xB0, 0x0D, 0xEB, 0x24, 0x8B, 0x36, 0x9D, 0x53, 0xE8, 0xBF, 0xAB, 0xB0, 0x0E, 0xEB, 0x19, 0x2C    ; 07A85:
    db 0x60, 0x73, 0x02, 0x33, 0xC0    ; 07A95: "`s.3."

; 07A9A: a2b253
    mov byte [0x53b2], al
; 07A9D: be9f53
    mov si, 0x539f
; 07AA0: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 07AA2: 03c0
    db 0x03, 0xC0    ; add ax, ax [raw: NASM encoding differs]
; 07AA4: 03f0
    db 0x03, 0xF0    ; add si, ax [raw: NASM encoding differs]
; 07AA6: 8b34
    mov si, word [si]
; 07AA8: e8a4ab
    call 0x264f
; 07AAB: b00f
    mov al, 0xf
; 07AAD: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 07AAF: 50
    push ax
; 07AB0: a3e253
    mov word [0x53e2], ax
; 07AB3: e845fe
    call 0x78fb
; 07AB6: e842b4
    call 0x2efb
; 07AB9: e83cfe
    call 0x78f8
; 07ABC: e8fa03
    call 0x7eb9
; 07ABF: 8b360754
    mov si, word [0x5407]
; 07AC3: c7064a500000
    mov word [0x504a], 0
; 07AC9: e83f05
    call 0x800b
; 07ACC: e86a1b
    call 0x9639
; 07ACF: e8641f
    call 0x9a36
; 07AD2: 58
    pop ax
; 07AD3: e80200
    call 0x7ad8
; 07AD6: eb73
    jmp short 0x7b4b
; 07AD8: 8ac8
    db 0x8A, 0xC8    ; mov cl, al [raw: NASM encoding differs]
; 07ADA: d0e0
    shl al, 1
; 07ADC: d0e0
    shl al, 1
; 07ADE: d0e0
    shl al, 1
; 07AE0: a30054
    mov word [0x5400], ax
; 07AE3: b80100
    mov ax, 1
; 07AE6: d3e0
    shl ax, cl
; 07AE8: 09060c00
    or word [0xc], ax
; 07AEC: 09061200
    or word [0x12], ax
; 07AF0: b010
    mov al, 0x10
; 07AF2: f6e1
    mul cl
; 07AF4: 05480f
    add ax, 0xf48
; 07AF7: a3e053
    mov word [0x53e0], ax
; 07AFA: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 07AFC: c706fc530000
    mov word [0x53fc], 0
; 07B02: e858fd
    call 0x785d
; 07B05: c706f8530000
    mov word [0x53f8], 0
; 07B0B: c606025480
    mov byte [0x5402], 0x80
; 07B10: c606150000
    mov byte [0x15], 0
; 07B15: c3
    ret
    db 0x80, 0x3E, 0xEB, 0x53, 0x00, 0x74, 0x03, 0xE9, 0x5A, 0xA5, 0x83, 0x3E, 0xDC, 0x53, 0x00, 0x75    ; 07B16:
    db 0x0A, 0x53, 0x52, 0xE8, 0xD8, 0xA7, 0x5A, 0x5B, 0xE9, 0x35, 0xFE, 0xE9, 0xBD, 0x25    ; 07B26:

; 07B34: 833edc5300
    cmp word [0x53dc], 0
; 07B39: 7506
    jne short 0x7b41
; 07B3B: a1e253
    mov ax, word [0x53e2]
; 07B3E: e96cff
    jmp near 0x7aad
; 07B41: e8df26
    call 0xa223
; 07B44: 81fd2d37
    cmp bp, 0x372d
; 07B48: 7501
    jne short 0x7b4b
; 07B4A: c3
    ret
; 07B4B: e8c106
    call 0x820f
; 07B4E: c6064d390a
    mov byte [0x394d], 0xa
; 07B53: c606170000
    mov byte [0x17], 0
; 07B58: 833ef85300
    cmp word [0x53f8], 0
; 07B5D: 754a
    jne short 0x7ba9
; 07B5F: 8b36fc53
    mov si, word [0x53fc]
; 07B63: 0bf6
    db 0x0B, 0xF6    ; or si, si [raw: NASM encoding differs]
; 07B65: 750c
    jne short 0x7b73
; 07B67: 8b360054
    mov si, word [0x5400]
; 07B6B: 8bc6
    db 0x8B, 0xC6    ; mov ax, si [raw: NASM encoding differs]
; 07B6D: d1e6
    shl si, 1
; 07B6F: 8bb47cdd
    mov si, word [si - 0x2284]
; 07B73: e8e406
    call 0x825a
; 07B76: 8936fc53
    mov word [0x53fc], si
; 07B7A: 731f
    jae short 0x7b9b
; 07B7C: a10054
    mov ax, word [0x5400]
; 07B7F: 40
    inc ax
; 07B80: a30054
    mov word [0x5400], ax
; 07B83: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 07B85: 250300
    db 0x25, 0x03, 0x00    ; and ax, 3 [raw: NASM encoding differs]
; 07B88: 75e1
    jne short 0x7b6b
; 07B8A: 8bc6
    db 0x8B, 0xC6    ; mov ax, si [raw: NASM encoding differs]
; 07B8C: 25f8ff
    db 0x25, 0xF8, 0xFF    ; and ax, 0xfff8 [raw: NASM encoding differs]
; 07B8F: a30054
    mov word [0x5400], ax
; 07B92: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 07B94: c606025420
    mov byte [0x5402], 0x20
; 07B99: ebd0
    jmp short 0x7b6b
; 07B9B: e80c25
    call 0xa0aa
; 07B9E: 803ee35100
    cmp byte [0x51e3], 0
; 07BA3: 7501
    jne short 0x7ba6
; 07BA5: c3
    ret
; 07BA6: e95197
    jmp near 0x12fa
; 07BA9: c536f853
    lds si, [0x53f8]
; 07BAD: e820f6
    call 0x71d0
; 07BB0: 8b36fc53
    mov si, word [0x53fc]
; 07BB4: e85b07
    call 0x8312
; 07BB7: ebbd
    jmp short 0x7b76
f_017E_79B9:
; 07BB9: 833ee25310
    cmp word [0x53e2], 0x10
; 07BBE: 730c
    jae short 0x7bcc
; 07BC0: 56
    push si
; 07BC1: 8b36e053
    mov si, word [0x53e0]
; 07BC5: 8a440f
    mov al, byte [si + 0xf]
; 07BC8: a21400
    mov byte [0x14], al
; 07BCB: 5e
    pop si
; 07BCC: c3
    ret
    db 0xE8, 0xE5, 0x07, 0xB8, 0x06, 0x00, 0xE8, 0x2A, 0x06, 0xE8, 0x6E, 0x06, 0xFE, 0x06, 0x17, 0x00    ; 07BCD:
    db 0xE8, 0xF3, 0x07, 0x75, 0x1A, 0x8B, 0x36, 0xE0, 0x53    ; 07BDD:

; 07BE6: 80640fbf
    and byte [si + 0xf], 0xbf
; 07BEA: bb0200
    mov bx, 2
; 07BED: e80d00
    call 0x7bfd
; 07BF0: 8a4c0e
    mov cl, byte [si + 0xe]
; 07BF3: b8feff
    mov ax, 0xfffe
; 07BF6: d3c0
    rol ax, cl
; 07BF8: 21060e00
    and word [0xe], ax
; 07BFC: c3
    ret
; 07BFD: 8beb
    db 0x8B, 0xEB    ; mov bp, bx [raw: NASM encoding differs]
; 07BFF: 83f502
    xor bp, 2
; 07C02: a1cf00
    mov ax, word [0xcf]
; 07C05: 2b4208
    sub ax, word [bp + si + 8]
; 07C08: 3d0200
    db 0x3D, 0x02, 0x00    ; cmp ax, 2 [raw: NASM encoding differs]
; 07C0B: 7206
    jb short 0x7c13
; 07C0D: a1cf00
    mov ax, word [0xcf]
; 07C10: 894008
    mov word [bx + si + 8], ax
; 07C13: c3
    ret
    db 0xB8, 0x64, 0x00, 0x2A, 0x06, 0x25, 0x00, 0xD0, 0xE8, 0xD0, 0xE8, 0x3A, 0x06, 0x34, 0x00, 0x7E    ; 07C14:
    db 0x02, 0xB4, 0x02, 0x88, 0x26, 0x1F, 0x00, 0xE8, 0x87, 0x07, 0xB8, 0x05, 0x00, 0xE8, 0xCC, 0x05    ; 07C24:
    db 0xE8, 0x10, 0x06, 0xFE, 0x06, 0x17, 0x00, 0xC6, 0x06, 0x1F, 0x00, 0x00, 0xE8, 0x90, 0x07, 0x75    ; 07C34:
    db 0x1E, 0x8B, 0x36, 0xE0, 0x53, 0x8A, 0x4C, 0x0E, 0x80, 0xF9, 0x0E, 0x74, 0x13, 0x80, 0x4C, 0x0F    ; 07C44:
    db 0x40, 0x33, 0xDB, 0xE8, 0xA3, 0xFF, 0xB8, 0x01, 0x00, 0xD3, 0xE0, 0x09, 0x06, 0x0E, 0x00    ; 07C54:

; 07C63: c3
    ret
    db 0x8B, 0x36, 0x9D, 0x53, 0xE8, 0x13, 0xDF, 0xE8, 0xAA, 0xA7, 0xE8, 0xE6, 0xA8, 0xBE, 0x38, 0x10    ; 07C64:
    db 0xE8, 0xE6, 0xFB, 0xE9, 0x30, 0x24    ; 07C74:

; 07C7A: 8a4c0e
    mov cl, byte [si + 0xe]
; 07C7D: bfc310
    mov di, 0x10c3
; 07C80: b0ff
    mov al, 0xff
; 07C82: 380d
    cmp byte [di], cl
; 07C84: 7408
    je short 0x7c8e
; 07C86: 4f
    dec di
; 07C87: 380d
    cmp byte [di], cl
; 07C89: 75d8
    jne short 0x7c63
; 07C8B: 864501
    xchg byte [di + 1], al
; 07C8E: 8805
    mov byte [di], al
; 07C90: c685592800
    mov byte [di + 0x2859], 0
; 07C95: e97728
    jmp near 0xa50f
; 07C98: 8a4c0e
    mov cl, byte [si + 0xe]
; 07C9B: bfc210
    mov di, 0x10c2
; 07C9E: 380d
    cmp byte [di], cl
; 07CA0: 74c1
    je short 0x7c63
; 07CA2: 803dff
    cmp byte [di], 0xff
; 07CA5: 7421
    je short 0x7cc8
; 07CA7: 47
    inc di
; 07CA8: 380d
    cmp byte [di], cl
; 07CAA: 74b7
    je short 0x7c63
; 07CAC: 803dff
    cmp byte [di], 0xff
; 07CAF: 7417
    je short 0x7cc8
; 07CB1: 4f
    dec di
; 07CB2: 51
    push cx
; 07CB3: 8a0d
    mov cl, byte [di]
; 07CB5: b010
    mov al, 0x10
; 07CB7: f6e1
    mul cl
; 07CB9: 05480f
    add ax, 0xf48
; 07CBC: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 07CBE: e825ff
    call 0x7be6
; 07CC1: 59
    pop cx
; 07CC2: 47
    inc di
; 07CC3: 8a05
    mov al, byte [di]
; 07CC5: 8845ff
    mov byte [di - 1], al
; 07CC8: 880d
    mov byte [di], cl
; 07CCA: c685592810
    mov byte [di + 0x2859], 0x10
; 07CCF: e93d28
    jmp near 0xa50f
f_017E_7AD2:
; 07CD2: ff36e253
    push word [0x53e2]
; 07CD6: ff360254
    push word [0x5402]
; 07CDA: c706e2531000
    mov word [0x53e2], 0x10
; 07CE0: c606025480
    mov byte [0x5402], 0x80
; 07CE5: 8b368ade
    mov si, word [0xde8a]
; 07CE9: e86e05
    call 0x825a
; 07CEC: 8f060254
    pop word [0x5402]
; 07CF0: 8f06e253
    pop word [0x53e2]
; 07CF4: c3
    ret
; 07CF5: a3e253
    mov word [0x53e2], ax
; 07CF8: b81000
    mov ax, 0x10
; 07CFB: e81800
    call 0x7d16
; 07CFE: c706e3330000
    mov word [0x33e3], 0
; 07D04: c3
    ret
; 07D05: a3e253
    mov word [0x53e2], ax
; 07D08: 3c0e
    cmp al, 0xe
; 07D0A: 750a
    jne short 0x7d16
; 07D0C: 8b369d53
    mov si, word [0x539d]
; 07D10: e83ca9
    call 0x264f
; 07D13: b80e00
    mov ax, 0xe
; 07D16: d1e0
    shl ax, 1
; 07D18: d1e0
    shl ax, 1
; 07D1A: d1e0
    shl ax, 1
; 07D1C: 0d0400
    db 0x0D, 0x04, 0x00    ; or ax, 4 [raw: NASM encoding differs]
; 07D1F: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 07D21: d1e6
    shl si, 1
; 07D23: 8bb47cdd
    mov si, word [si - 0x2284]
; 07D27: e8e504
    call 0x820f
; 07D2A: e91a05
    jmp near 0x8247
; 07D2D: e80e05
    call 0x823e
; 07D30: c706e2530f00
    mov word [0x53e2], 0xf
; 07D36: c706e0533810
    mov word [0x53e0], 0x1038
; 07D3C: e87606
    call 0x83b5
; 07D3F: 8b36fc53
    mov si, word [0x53fc]
; 07D43: 0bf6
    db 0x0B, 0xF6    ; or si, si [raw: NASM encoding differs]
; 07D45: 7504
    jne short 0x7d4b
; 07D47: 8b3670de
    mov si, word [0xde70]
; 07D4B: c606025420
    mov byte [0x5402], 0x20
; 07D50: e80705
    call 0x825a
; 07D53: 8936fc53
    mov word [0x53fc], si
; 07D57: 7306
    jae short 0x7d5f
; 07D59: c706fc530000
    mov word [0x53fc], 0
; 07D5F: c3
    ret
    db 0x53, 0xA3, 0xE2, 0x53, 0xE8, 0x94, 0xFB, 0xE8, 0xA5, 0x04, 0x58, 0xE8, 0x59, 0xF4, 0xEB, 0x2E    ; 07D60:
    db 0x90, 0xA3, 0xE2, 0x53, 0x3C, 0x0E, 0x75, 0x0A, 0x8B, 0x36, 0x9D, 0x53, 0xE8, 0xD0, 0xA8, 0xB8    ; 07D70:
    db 0x0E, 0x00, 0xD1, 0xE0, 0xD1, 0xE0, 0xD1, 0xE0, 0x0D, 0x07, 0x00, 0x8B, 0xF0, 0xD1, 0xE6, 0x8B    ; 07D80:
    db 0xB4, 0x7C, 0xDD, 0xE8, 0x79, 0x04, 0xC6, 0x06, 0x02, 0x54, 0x80, 0xE9, 0xBC, 0x04    ; 07D90:

; 07D9E: e891c6
    call 0x4432
; 07DA1: a1e253
    mov ax, word [0x53e2]
; 07DA4: 3dffff
    db 0x3D, 0xFF, 0xFF    ; cmp ax, 0xffff [raw: NASM encoding differs]
; 07DA7: 742a
    je short 0x7dd3
; 07DA9: e84ffb
    call 0x78fb
; 07DAC: e80a01
    call 0x7eb9
; 07DAF: 833edc5300
    cmp word [0x53dc], 0
; 07DB4: 7406
    je short 0x7dbc
; 07DB6: bedb33
    mov si, 0x33db
; 07DB9: e8141c
    call 0x99d0
; 07DBC: 8b360754
    mov si, word [0x5407]
; 07DC0: 0bf6
    db 0x0B, 0xF6    ; or si, si [raw: NASM encoding differs]
; 07DC2: 7409
    je short 0x7dcd
; 07DC4: c7064a500000
    mov word [0x504a], 0
; 07DCA: e83e02
    call 0x800b
; 07DCD: e86918
    call 0x9639
; 07DD0: e9631c
    jmp near 0x9a36
; 07DD3: c3
    ret
; 07DD4: 833ee253ff
    cmp word [0x53e2], -1
; 07DD9: 74f8
    je short 0x7dd3
; 07DDB: 8b36e053
    mov si, word [0x53e0]
; 07DDF: 804c0f20
    or byte [si + 0xf], 0x20
; 07DE3: 803ed21100
    cmp byte [0x11d2], 0
; 07DE8: 741f
    je short 0x7e09
; 07DEA: bd6b7c
    mov bp, 0x7c6b
; 07DED: e80918
    call 0x95f9
; 07DF0: e86bae
    call 0x2c5e
; 07DF3: b82400
    mov ax, 0x24
; 07DF6: e8ae18
    call 0x96a7
; 07DF9: 8e06ec5f
    mov es, word [0x5fec]
; 07DFD: e833cb
    call 0x4933
; 07E00: e8331c
    call 0x9a36
; 07E03: e867c5
    call 0x436d
; 07E06: e91dc6
    jmp near 0x4426
; 07E09: e810f7
    call 0x751c
; 07E0C: 803ee65300
    cmp byte [0x53e6], 0
; 07E11: 8b36e053
    mov si, word [0x53e0]
; 07E15: 7814
    js short 0x7e2b
; 07E17: f6440f40
    test byte [si + 0xf], 0x40
; 07E1B: 750b
    jne short 0x7e28
; 07E1D: e85afe
    call 0x7c7a
; 07E20: f606e65301
    test byte [0x53e6], 1
; 07E25: 742b
    je short 0x7e52
; 07E27: c3
    ret
; 07E28: e96dfe
    jmp near 0x7c98
; 07E2B: c706ff330000
    mov word [0x33ff], 0
; 07E31: f6440f40
    test byte [si + 0xf], 0x40
; 07E35: 7403
    je short 0x7e3a
; 07E37: e85efe
    call 0x7c98
; 07E3A: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 07E3C: a34a50
    mov word [0x504a], ax
; 07E3F: a3dc53
    mov word [0x53dc], ax
; 07E42: 802610543f
    and byte [0x5410], 0x3f
; 07E47: a30754
    mov word [0x5407], ax
; 07E4A: 8026e6537f
    and byte [0x53e6], 0x7f
; 07E4F: e8a001
    call 0x7ff2
; 07E52: e8c3a5
    call 0x2418
; 07E55: 803ed21100
    cmp byte [0x11d2], 0
; 07E5A: 7503
    jne short 0x7e5f
; 07E5C: e8f5a6
    call 0x2554
; 07E5F: e897ad
    call 0x2bf9
; 07E62: e8111b
    call 0x9976
; 07E65: e8d117
    call 0x9639
; 07E68: e9cb1b
    jmp near 0x9a36
; 07E6B: e8aef6
    call 0x751c
f_017E_7C6E:
; 07E6E: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 07E70: a34a50
    mov word [0x504a], ax
; 07E73: 802610543f
    and byte [0x5410], 0x3f
; 07E78: 87060754
    xchg word [0x5407], ax
; 07E7C: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 07E7E: 741a
    je short 0x7e9a
; 07E80: bee933
    mov si, 0x33e9
; 07E83: c744080000
    mov word [si + 8], 0
; 07E88: c706ff330000
    mov word [0x33ff], 0
; 07E8E: e8191b
    call 0x99aa
; 07E91: bee933
    mov si, 0x33e9
; 07E94: e8b21b
    call 0x9a49
; 07E97: e95801
    jmp near 0x7ff2
; 07E9A: c3
    ret
f_017E_7C9B:
; 07E9B: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 07E9D: a30754
    mov word [0x5407], ax
; 07EA0: a3ec53
    mov word [0x53ec], ax
; 07EA3: a3f133
    mov word [0x33f1], ax
; 07EA6: a3ff33
    mov word [0x33ff], ax
; 07EA9: a3e333
    mov word [0x33e3], ax
; 07EAC: a3dc53
    mov word [0x53dc], ax
; 07EAF: e94001
    jmp near 0x7ff2
; 07EB2: c706dc530000
    mov word [0x53dc], 0
; 07EB8: c3
    ret
f_017E_7CB9:
; 07EB9: 8b360954
    mov si, word [0x5409]
; 07EBD: 8e06d95f
    mov es, word [0x5fd9]
; 07EC1: e83c00
    call 0x7f00
; 07EC4: c6061054c0
    mov byte [0x5410], 0xc0
; 07EC9: a0ca53
    mov al, byte [0x53ca]
; 07ECC: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 07ECE: d1e0
    shl ax, 1
; 07ED0: d1e0
    shl ax, 1
; 07ED2: a30d54
    mov word [0x540d], ax
; 07ED5: 260332
    add si, word es:[bp + si]
; 07ED8: e84200
    call 0x7f1d
; 07EDB: 89360754
    mov word [0x5407], si
; 07EDF: 87360554
    xchg word [0x5405], si
; 07EE3: 0bf6
    db 0x0B, 0xF6    ; or si, si [raw: NASM encoding differs]
; 07EE5: 7518
    jne short 0x7eff
; 07EE7: 803eb60000
    cmp byte [0xb6], 0
; 07EEC: 7f11
    jg short 0x7eff
; 07EEE: a1e253
    mov ax, word [0x53e2]
; 07EF1: e8a795
    call 0x149b
; 07EF4: 7209
    jb short 0x7eff
; 07EF6: be377d
    mov si, 0x7d37
; 07EF9: bd1000
    mov bp, 0x10
; 07EFC: e89128
    call 0xa790
; 07EFF: c3
    ret
f_017E_7D00:
; 07F00: a00f54
    mov al, byte [0x540f]
; 07F03: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 07F05: 750d
    jne short 0x7f14
; 07F07: bb0600
    mov bx, 6
; 07F0A: e8d032
    call 0xb1dd
; 07F0D: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 07F0F: 032ee453
    add bp, word [0x53e4]
; 07F13: c3
    ret
; 07F14: fec8
    dec al
; 07F16: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 07F18: d1e0
    shl ax, 1
; 07F1A: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 07F1C: c3
    ret
f_017E_7D1D:
; 07F1D: 803e0f5400
    cmp byte [0x540f], 0
; 07F22: 7412
    je short 0x7f36
; 07F24: b92000
    mov cx, 0x20
; 07F27: 8cc0
    mov ax, es
; 07F29: 8ed8
    mov ds, ax
; 07F2B: ac
    lodsb
; 07F2C: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 07F2E: 75fb
    jne short 0x7f2b
; 07F30: e2f9
    loop short 0x7f2b
; 07F32: 8cd0
    mov ax, ss
; 07F34: 8ed8
    mov ds, ax
; 07F36: c3
    ret
f_017E_7D37:
; 07F37: e8bef9
    call 0x78f8
; 07F3A: a01054
    mov al, byte [0x5410]
; 07F3D: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 07F3F: 7935
    jns short 0x7f76
; 07F41: a810
    test al, 0x10
; 07F43: 7555
    jne short 0x7f9a
; 07F45: 8b360554
    mov si, word [0x5405]
; 07F49: 8e06d95f
    mov es, word [0x5fd9]
; 07F4D: 26803cff
    cmp byte es:[si], 0xff
; 07F51: 7424
    je short 0x7f77
; 07F53: ff0e0d54
    dec word [0x540d]
; 07F57: 89360754
    mov word [0x5407], si
; 07F5B: e8b200
    call 0x8010
; 07F5E: 89360554
    mov word [0x5405], si
; 07F62: 813e535e3f01
    cmp word [0x5e53], 0x13f
; 07F68: 740c
    je short 0x7f76
; 07F6A: be535e
    mov si, 0x5e53
; 07F6D: e87229
    call 0xa8e2
; 07F70: e8d61a
    call 0x9a49
; 07F73: e95f29
    jmp near 0xa8d5
; 07F76: c3
    ret
; 07F77: 833e0d5400
    cmp word [0x540d], 0
; 07F7C: 7817
    js short 0x7f95
; 07F7E: 8b360954
    mov si, word [0x5409]
; 07F82: 8e06d95f
    mov es, word [0x5fd9]
; 07F86: e877ff
    call 0x7f00
; 07F89: 260332
    add si, word es:[bp + si]
; 07F8C: e88eff
    call 0x7f1d
; 07F8F: 89360554
    mov word [0x5405], si
; 07F93: ebb8
    jmp short 0x7f4d
; 07F95: 800e105410
    or byte [0x5410], 0x10
; 07F9A: 8b360554
    mov si, word [0x5405]
; 07F9E: 8e06d95f
    mov es, word [0x5fd9]
; 07FA2: 833e0d5400
    cmp word [0x540d], 0
; 07FA7: 7faa
    jg short 0x7f53
; 07FA9: a00f54
    mov al, byte [0x540f]
; 07FAC: bb180f
    mov bx, 0xf18
; 07FAF: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 07FB1: 7505
    jne short 0x7fb8
; 07FB3: b005
    mov al, 5
; 07FB5: bb380f
    mov bx, 0xf38
; 07FB8: fec8
    dec al
; 07FBA: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 07FBC: d1e0
    shl ax, 1
; 07FBE: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 07FC0: 032ee453
    add bp, word [0x53e4]
; 07FC4: 8b360954
    mov si, word [0x5409]
; 07FC8: 8e06d95f
    mov es, word [0x5fd9]
; 07FCC: 260332
    add si, word es:[bp + si]
; 07FCF: e80b32
    call 0xb1dd
; 07FD2: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 07FD4: 0ae4
    db 0x0A, 0xE4    ; or ah, ah [raw: NASM encoding differs]
; 07FD6: 759e
    jne short 0x7f76
; 07FD8: e30b
    jcxz short 0x7fe5
; 07FDA: 8cc0
    mov ax, es
; 07FDC: 8ed8
    mov ds, ax
; 07FDE: ac
    lodsb
; 07FDF: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 07FE1: 75fb
    jne short 0x7fde
; 07FE3: e2f9
    loop short 0x7fde
; 07FE5: 8cd0
    mov ax, ss
; 07FE7: 8ed8
    mov ds, ax
; 07FE9: c7060d540800
    mov word [0x540d], 8
; 07FEF: e961ff
    jmp near 0x7f53
; 07FF2: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 07FF4: a30d54
    mov word [0x540d], ax
; 07FF7: 802610547f
    and byte [0x5410], 0x7f
; 07FFC: 87060554
    xchg word [0x5405], ax
