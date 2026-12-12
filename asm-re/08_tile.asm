; 08 tile - DUNEDEM.EXE file offsets 0x08000..0x08FFF
;
; Part of the byte-exact NASM reconstruction of dunedemo\DUNEDEM.EXE
; (SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,
; 66,404 bytes). Concatenated in asm-re\order.txt order; build.bat verifies
; the result is byte-identical to build\unpacked.exe.
;
; Tile contents: file 0x08000..0x08FFF
;   = code segment 017E offsets 0x7E00..0x8DFF
;   (1138 instruction lines, 92 db lines in the raw generated tile).
;
; Naming: function entries use the f_017E_<offset> convention from
; c-re\src\funcs.h; semantic renames are layered on as each function is
; understood. Offsets in comments are FILE offsets (the byte authority).
[bits 16]
org 0x8000

; 08000: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 08002: 7406
    je short 0x800a
; 08004: be377d
    mov si, 0x7d37
; 08007: e9c027
    jmp near 0xa7ca
; 0800A: c3
    ret
f_017E_7E0B:
; 0800B: 56
    push si
; 0800C: e8e9f8
    call 0x78f8
; 0800F: 5e
    pop si
f_017E_7E10:
; 08010: e83b00
    call 0x804e
; 08013: 56
    push si
; 08014: 833e4a5000
    cmp word [0x504a], 0
; 08019: 7511
    jne short 0x802c
; 0801B: bee933
    mov si, 0x33e9
; 0801E: bf535e
    mov di, 0x5e53
; 08021: a5
    movsw
; 08022: a5
    movsw
; 08023: a5
    movsw
; 08024: a5
    movsw
; 08025: c7048000
    mov word [si], 0x80
; 08029: eb0c
    jmp short 0x8037
; 0802B: 90
    nop
; 0802C: e86200
    call 0x8091
; 0802F: 813e535e3f01
    cmp word [0x5e53], 0x13f
; 08035: 7415
    je short 0x804c
; 08037: be535e
    mov si, 0x5e53
; 0803A: 817c069800
    cmp word [si + 6], 0x98
; 0803F: 7205
    jb short 0x8046
; 08041: c744069800
    mov word [si + 6], 0x98
; 08046: e86119
    call 0x99aa
; 08049: e8e600
    call 0x8132
; 0804C: 5e
    pop si
; 0804D: c3
    ret
f_017E_7E4E:
; 0804E: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 08050: 8cd8
    mov ax, ds
; 08052: 8ec0
    mov es, ax
; 08054: 368e1ed95f
    mov ds, word ss:[0x5fd9]
; 08059: bf1451
    mov di, 0x5114
; 0805C: ac
    lodsb
; 0805D: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 0805F: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 08061: 7424
    je short 0x8087
; 08063: 3c01
    cmp al, 1
; 08065: 7503
    jne short 0x806a
; 08067: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 08069: ac
    lodsb
; 0806A: 56
    push si
; 0806B: 2d0200
    db 0x2D, 0x02, 0x00    ; sub ax, 2 [raw: NASM encoding differs]
; 0806E: d1e0
    shl ax, 1
; 08070: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 08072: 368b360b54
    mov si, word ss:[0x540b]
; 08077: 3e0332
    add si, word ds:[bp + si]
; 0807A: ac
    lodsb
; 0807B: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 0807D: 7405
    je short 0x8084
; 0807F: aa
    stosb
; 08080: a5
    movsw
; 08081: 41
    inc cx
; 08082: ebf6
    jmp short 0x807a
; 08084: 5e
    pop si
; 08085: ebd5
    jmp short 0x805c
; 08087: 36890e1251
    mov word ss:[0x5112], cx
; 0808C: 8cd0
    mov ax, ss
; 0808E: 8ed8
    mov ds, ax
; 08090: c3
    ret
f_017E_7E91:
; 08091: c706535e3f01
    mov word [0x5e53], 0x13f
; 08097: c706555ec700
    mov word [0x5e55], 0xc7
; 0809D: c706575e0000
    mov word [0x5e57], 0
; 080A3: c706595e0000
    mov word [0x5e59], 0
; 080A9: 8cd8
    mov ax, ds
; 080AB: 8ec0
    mov es, ax
; 080AD: be4a50
    mov si, 0x504a
; 080B0: bf1251
    mov di, 0x5112
; 080B3: e80600
    call 0x80bc
; 080B6: be1251
    mov si, 0x5112
; 080B9: bf4a50
    mov di, 0x504a
f_017E_7EBC:
; 080BC: ad
    lodsw
; 080BD: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 080BF: 51
    push cx
; 080C0: 57
    push di
; 080C1: 8b0d
    mov cx, word [di]
; 080C3: 83c702
    add di, 2
; 080C6: a7
    cmpsw
; 080C7: 9f
    lahf
; 080C8: a6
    cmpsb
; 080C9: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 080CB: 9f
    lahf
; 080CC: 22c4
    db 0x22, 0xC4    ; and al, ah [raw: NASM encoding differs]
; 080CE: a840
    test al, 0x40
; 080D0: 750b
    jne short 0x80dd
; 080D2: 83ee03
    sub si, 3
; 080D5: e2ef
    loop short 0x80c6
; 080D7: e80800
    call 0x80e2
; 080DA: 83c603
    add si, 3
; 080DD: 5f
    pop di
; 080DE: 59
    pop cx
; 080DF: e2de
    loop short 0x80bf
; 080E1: c3
    ret
f_017E_7EE2:
; 080E2: 56
    push si
; 080E3: 1e
    push ds
; 080E4: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 080E6: ac
    lodsb
; 080E7: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 080E9: 4d
    dec bp
; 080EA: ac
    lodsb
; 080EB: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 080ED: 0316e933
    add dx, word [0x33e9]
; 080F1: ac
    lodsb
; 080F2: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 080F4: 031eeb33
    add bx, word [0x33eb]
; 080F8: c536d75f
    lds si, [0x5fd7]
; 080FC: d1e5
    shl bp, 1
; 080FE: 3e0332
    add si, word ds:[bp + si]
; 08101: bd535e
    mov bp, 0x5e53
; 08104: 395600
    cmp word [bp], dx
; 08107: 7203
    jb short 0x810c
; 08109: 895600
    mov word [bp], dx
; 0810C: 395e02
    cmp word [bp + 2], bx
; 0810F: 7203
    jb short 0x8114
; 08111: 895e02
    mov word [bp + 2], bx
; 08114: ad
    lodsw
; 08115: 25ff01
    and ax, 0x1ff
; 08118: 03d0
    db 0x03, 0xD0    ; add dx, ax [raw: NASM encoding differs]
; 0811A: ad
    lodsw
; 0811B: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 0811D: 03d8
    db 0x03, 0xD8    ; add bx, ax [raw: NASM encoding differs]
; 0811F: 395604
    cmp word [bp + 4], dx
; 08122: 7303
    jae short 0x8127
; 08124: 895604
    mov word [bp + 4], dx
; 08127: 395e06
    cmp word [bp + 6], bx
; 0812A: 7303
    jae short 0x812f
; 0812C: 895e06
    mov word [bp + 6], bx
; 0812F: 1f
    pop ds
; 08130: 5e
    pop si
; 08131: c3
    ret
f_017E_7F32:
; 08132: 8cd8
    mov ax, ds
; 08134: 8ec0
    mov es, ax
; 08136: bf4a50
    mov di, 0x504a
; 08139: be1251
    mov si, 0x5112
; 0813C: 8b0c
    mov cx, word [si]
; 0813E: 56
    push si
; 0813F: 8bc1
    db 0x8B, 0xC1    ; mov ax, cx [raw: NASM encoding differs]
; 08141: d1e1
    shl cx, 1
; 08143: 03c8
    db 0x03, 0xC8    ; add cx, ax [raw: NASM encoding differs]
; 08145: 83c102
    add cx, 2
; 08148: f3a4
    rep movsb
; 0814A: 5e
    pop si
; 0814B: ad
    lodsw
; 0814C: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 0814E: 51
    push cx
; 0814F: ac
    lodsb
; 08150: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 08152: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 08154: ac
    lodsb
; 08155: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 08157: ac
    lodsb
; 08158: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 0815A: 0316e933
    add dx, word [0x33e9]
; 0815E: 031eeb33
    add bx, word [0x33eb]
; 08162: 56
    push si
; 08163: 4d
    dec bp
; 08164: 8e06f05f
    mov es, word [0x5ff0]
; 08168: c536d75f
    lds si, [0x5fd7]
; 0816C: d1e5
    shl bp, 1
; 0816E: 3e0332
    add si, word ds:[bp + si]
; 08171: ad
    lodsw
; 08172: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 08174: ad
    lodsw
; 08175: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 08177: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 08179: bd535e
    mov bp, 0x5e53
; 0817C: 36ff1e1c44
    call far ss:[0x441c]
; 08181: 8cd0
    mov ax, ss
; 08183: 8ed8
    mov ds, ax
; 08185: 5e
    pop si
; 08186: 59
    pop cx
; 08187: e2c5
    loop short 0x814e
; 08189: c3
    ret
; 0818A: 90
    nop
; 0818B: ac
    lodsb
; 0818C: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 0818E: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 08190: 746d
    je short 0x81ff
; 08192: 3c01
    cmp al, 1
; 08194: 7503
    jne short 0x8199
; 08196: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 08198: ac
    lodsb
; 08199: 56
    push si
; 0819A: 2d0200
    db 0x2D, 0x02, 0x00    ; sub ax, 2 [raw: NASM encoding differs]
; 0819D: d1e0
    shl ax, 1
; 0819F: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 081A1: 368b360b54
    mov si, word ss:[0x540b]
; 081A6: 3e0332
    add si, word ds:[bp + si]
; 081A9: ac
    lodsb
; 081AA: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 081AC: 744e
    je short 0x81fc
; 081AE: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 081B0: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 081B2: ac
    lodsb
; 081B3: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 081B5: ac
    lodsb
; 081B6: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 081B8: 360316e933
    add dx, word ss:[0x33e9]
; 081BD: 36031eeb33
    add bx, word ss:[0x33eb]
; 081C2: 362b16dc51
    sub dx, word ss:[0x51dc]
; 081C7: 362b1ede51
    sub bx, word ss:[0x51de]
; 081CC: 360316535e
    add dx, word ss:[0x5e53]
; 081D1: 36031e555e
    add bx, word ss:[0x5e55]
; 081D6: 56
    push si
; 081D7: 1e
    push ds
; 081D8: 4d
    dec bp
; 081D9: 368e06ee5f
    mov es, word ss:[0x5fee]
; 081DE: 36c536d75f
    lds si, ss:[0x5fd7]
; 081E3: d1e5
    shl bp, 1
; 081E5: 3e0332
    add si, word ds:[bp + si]
; 081E8: ad
    lodsw
; 081E9: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 081EB: ad
    lodsw
; 081EC: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 081EE: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 081F0: bd535e
    mov bp, 0x5e53
; 081F3: 36ff1e1c44
    call far ss:[0x441c]
; 081F8: 1f
    pop ds
; 081F9: 5e
    pop si
; 081FA: ebad
    jmp short 0x81a9
; 081FC: 5e
    pop si
; 081FD: eb8c
    jmp short 0x818b
; 081FF: c3
    ret
    db 0x8B, 0x36, 0x00, 0x54, 0x83, 0xE6, 0xF8, 0x03, 0xF0, 0xD1, 0xE6, 0x8B, 0xB4, 0x7C, 0xDD    ; 08200:

; 0820F: a1e253
    mov ax, word [0x53e2]
; 08212: b110
    mov cl, 0x10
; 08214: f6e1
    mul cl
; 08216: 05480f
    add ax, 0xf48
; 08219: a3e053
    mov word [0x53e0], ax
; 0821C: 803ef25100
    cmp byte [0x51f2], 0
; 08221: 751b
    jne short 0x823e
; 08223: e8c113
    call 0x95e7
; 08226: c706c2532800
    mov word [0x53c2], 0x28
; 0822C: c706c4531000
    mov word [0x53c4], 0x10
; 08232: c706c6531000
    mov word [0x53c6], 0x10
; 08238: c706c8531000
    mov word [0x53c8], 0x10
; 0823E: c706fa5ff000
    mov word [0x5ffa], 0xf0
; 08244: e92f1c
    jmp near 0x9e76
; 08247: ff360254
    push word [0x5402]
; 0824B: c606025420
    mov byte [0x5402], 0x20
; 08250: e80700
    call 0x825a
; 08253: 8f060254
    pop word [0x5402]
; 08257: c3
    ret
; 08258: f9
    stc
; 08259: c3
    ret
f_017E_805A:
; 0825A: e85cf9
    call 0x7bb9
; 0825D: c706fe5356c0
    mov word [0x53fe], 0xc056
; 08263: 8b04
    mov ax, word [si]
; 08265: 3dffff
    db 0x3D, 0xFF, 0xFF    ; cmp ax, 0xffff [raw: NASM encoding differs]
; 08268: 74ee
    je short 0x8258
; 0826A: a880
    test al, 0x80
; 0826C: 740a
    je short 0x8278
; 0826E: a840
    test al, 0x40
; 08270: 7506
    jne short 0x8278
; 08272: 22060254
    and al, byte [0x5402]
; 08276: 7513
    jne short 0x828b
; 08278: 56
    push si
; 08279: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 0827B: 8a6402
    mov ah, byte [si + 2]
; 0827E: d0c4
    rol ah, 1
; 08280: d0c4
    rol ah, 1
; 08282: 80e403
    and ah, 3
; 08285: e82e02
    call 0x84b6
; 08288: 5e
    pop si
; 08289: 7505
    jne short 0x8290
; 0828B: 83c604
    add si, 4
; 0828E: ebd3
    jmp short 0x8263
; 08290: 803ef25100
    cmp byte [0x51f2], 0
; 08295: 7512
    jne short 0x82a9
; 08297: a1e253
    mov ax, word [0x53e2]
; 0829A: 3d1000
    db 0x3D, 0x10, 0x00    ; cmp ax, 0x10 [raw: NASM encoding differs]
; 0829D: 730a
    jae short 0x82a9
; 0829F: 56
    push si
; 082A0: 50
    push ax
; 082A1: e857ac
    call 0x2efb
; 082A4: 58
    pop ax
; 082A5: e853f6
    call 0x78fb
; 082A8: 5e
    pop si
; 082A9: 56
    push si
; 082AA: 8b4402
    mov ax, word [si + 2]
; 082AD: 86e0
    db 0x86, 0xE0    ; xchg al, ah [raw: NASM encoding differs]
; 082AF: 25ff03
    and ax, 0x3ff
; 082B2: 0d0008
    or ax, 0x800
; 082B5: f60410
    test byte [si], 0x10
; 082B8: 741a
    je short 0x82d4
; 082BA: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 082BC: 1e
    push ds
; 082BD: e8561b
    call 0x9e16
; 082C0: 368b3efe53
    mov di, word ss:[0x53fe]
; 082C5: e8f0ef
    call 0x72b8
; 082C8: 1f
    pop ds
; 082C9: c645ff20
    mov byte [di - 1], 0x20
; 082CD: 893efe53
    mov word [0x53fe], di
; 082D1: 5e
    pop si
; 082D2: ebb7
    jmp short 0x828b
; 082D4: 8b3efe53
    mov di, word [0x53fe]
; 082D8: 81ff56c0
    cmp di, 0xc056
; 082DC: 7429
    je short 0x8307
; 082DE: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 082E0: e8331b
    call 0x9e16
; 082E3: 803c80
    cmp byte [si], 0x80
; 082E6: 720d
    jb short 0x82f5
; 082E8: 58
    pop ax
; 082E9: 2d0400
    db 0x2D, 0x04, 0x00    ; sub ax, 4 [raw: NASM encoding differs]
; 082EC: 50
    push ax
; 082ED: 36c645ffff
    mov byte ss:[di - 1], 0xff
; 082F2: eb07
    jmp short 0x82fb
; 082F4: 90
    nop
; 082F5: e87bef
    call 0x7273
; 082F8: e8bdef
    call 0x72b8
; 082FB: be56c0
    mov si, 0xc056
; 082FE: 8cd0
    mov ax, ss
; 08300: 8ed8
    mov ds, ax
; 08302: e88bf0
    call 0x7390
; 08305: eb0a
    jmp short 0x8311
; 08307: 803eb30000
    cmp byte [0xb3], 0
; 0830C: 7503
    jne short 0x8311
; 0830E: e8b6ee
    call 0x71c7
; 08311: 5e
    pop si
; 08312: e8661a
    call 0x9d7b
; 08315: 833ef85300
    cmp word [0x53f8], 0
; 0831A: 755a
    jne short 0x8376
; 0831C: 8a04
    mov al, byte [si]
; 0831E: 240f
    and al, 0xf
; 08320: 740f
    je short 0x8331
; 08322: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 08324: 56
    push si
; 08325: 48
    dec ax
; 08326: d1e0
    shl ax, 1
; 08328: bb9781
    mov bx, 0x8197
; 0832B: 03d8
    db 0x03, 0xD8    ; add bx, ax [raw: NASM encoding differs]
; 0832D: 2eff17
    call word cs:[bx]
; 08330: 5e
    pop si
; 08331: 8a4402
    mov al, byte [si + 2]
; 08334: 241c
    and al, 0x1c
; 08336: 7427
    je short 0x835f
; 08338: f60480
    test byte [si], 0x80
; 0833B: 7522
    jne short 0x835f
; 0833D: 8bc6
    db 0x8B, 0xC6    ; mov ax, si [raw: NASM encoding differs]
; 0833F: 2d7edd
    sub ax, 0xdd7e
; 08342: d1e8
    shr ax, 1
; 08344: d1e8
    shr ax, 1
; 08346: 8a1ee253
    mov bl, byte [0x53e2]
; 0834A: d0e3
    shl bl, 1
; 0834C: d0e3
    shl bl, 1
; 0834E: 0ae3
    db 0x0A, 0xE3    ; or ah, bl [raw: NASM encoding differs]
; 08350: 2e8b2e7b00
    mov bp, word cs:[0x7b]
; 08355: 2e894600
    mov word cs:[bp], ax
; 08359: 2e83067b0002
    add word cs:[0x7b], 2
; 0835F: c6061500ff
    mov byte [0x15], 0xff
; 08364: 800c80
    or byte [si], 0x80
; 08367: 83c604
    add si, 4
; 0836A: 32c0
    db 0x32, 0xC0    ; xor al, al [raw: NASM encoding differs]
; 0836C: 8606ea53
    xchg byte [0x53ea], al
; 08370: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 08372: 7402
    je short 0x8376
; 08374: 33f6
    db 0x33, 0xF6    ; xor si, si [raw: NASM encoding differs]
; 08376: 803ef25100
    cmp byte [0x51f2], 0
; 0837B: 7518
    jne short 0x8395
; 0837D: 833ee25310
    cmp word [0x53e2], 0x10
; 08382: 7311
    jae short 0x8395
; 08384: 56
    push si
; 08385: e816fa
    call 0x7d9e
; 08388: 5e
    pop si
; 08389: 803eba5300
    cmp byte [0x53ba], 0
; 0838E: 7405
    je short 0x8395
; 08390: 56
    push si
; 08391: e849a0
    call 0x23dd
; 08394: 5e
    pop si
; 08395: f8
    clc
; 08396: c3
    ret
    db 0xC1, 0x81, 0xC7, 0x81, 0xE5, 0x81, 0x24, 0x82, 0x28, 0x82, 0xD9, 0x81, 0xCD, 0x81, 0x1C, 0x12    ; 08397:
    db 0x1C, 0x12, 0xFD, 0x81, 0xFE, 0x81, 0x15, 0x82, 0xDE, 0x81, 0x1C, 0x12, 0x1C, 0x12    ; 083A7:

; 083B5: c606e753ff
    mov byte [0x53e7], 0xff
; 083BA: c3
    ret
    db 0xC6, 0x06, 0xE7, 0x53, 0x00, 0xC3, 0xC6, 0x06, 0xE7, 0x53, 0xFF, 0xC3, 0xC6, 0x06, 0xE7, 0x53    ; 083BB:
    db 0x00, 0xC3, 0xC6, 0x06, 0xE7, 0x53, 0x80, 0xC3, 0x80, 0x3E, 0xE7, 0x53, 0xFF, 0xC3, 0xFE, 0x06    ; 083CB:
    db 0xEA, 0x53, 0xC3, 0xC7, 0x06, 0xB8, 0x53, 0x58, 0x02, 0xC3, 0x8A, 0x1E, 0x26, 0x00, 0xB8, 0x02    ; 083DB:
    db 0x13, 0x80, 0xFB, 0x18, 0x72, 0x09, 0xB8, 0x23, 0x13, 0x80, 0xFB, 0x30, 0x72, 0x01, 0xC3, 0xE9    ; 083EB:
    db 0x50, 0x92, 0xC3, 0xF6, 0x04, 0x80, 0x75, 0x11, 0xFE, 0x06, 0x26, 0x00, 0xE8, 0xB1, 0x04, 0x80    ; 083FB:
    db 0x3E, 0x26, 0x00, 0x01, 0x75, 0x03, 0xE8, 0x65, 0x90, 0xC3, 0xF6, 0x04, 0x80, 0x75, 0xFA, 0xA0    ; 0840B:
    db 0x26, 0x00, 0x24, 0xFC, 0x04, 0x04, 0xE9, 0x5D, 0x90, 0x32, 0xC0, 0xEB, 0x02, 0xB0, 0x01, 0xA2    ; 0841B:
    db 0xB3, 0x53, 0xC6, 0x06, 0x93, 0x00, 0x00, 0xBD, 0x2D, 0x37, 0xBB, 0x1C, 0x12, 0xE9, 0xEC, 0x1C    ; 0842B:

f_017E_823B:
; 0843B: ac
    lodsb
; 0843C: 3c80
    cmp al, 0x80
; 0843E: 7318
    jae short 0x8458
; 08440: 53
    push bx
; 08441: 8a1c
    mov bl, byte [si]
; 08443: 46
    inc si
; 08444: 32ff
    db 0x32, 0xFF    ; xor bh, bh [raw: NASM encoding differs]
; 08446: 3c01
    cmp al, 1
; 08448: 7406
    je short 0x8450
; 0844A: 8b870000
    db 0x8B, 0x87, 0x00, 0x00    ; mov ax, word [bx] [raw: NASM encoding differs]
; 0844E: 5b
    pop bx
; 0844F: c3
    ret
; 08450: 8a870000
    db 0x8A, 0x87, 0x00, 0x00    ; mov al, byte [bx] [raw: NASM encoding differs]
; 08454: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 08456: 5b
    pop bx
; 08457: c3
    ret
; 08458: 7504
    jne short 0x845e
; 0845A: ac
    lodsb
; 0845B: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 0845D: c3
    ret
; 0845E: ad
    lodsw
; 0845F: c3
    ret
; 08460: 83e31f
    and bx, 0x1f
; 08463: 2effa7a282
    jmp word cs:[bx - 0x7d5e]
; 08468: 03d0
    db 0x03, 0xD0    ; add dx, ax [raw: NASM encoding differs]
; 0846A: c3
    ret
    db 0x2B, 0xD0, 0xC3, 0x23, 0xD0, 0xC3, 0x0B, 0xD0, 0xC3, 0x3B, 0xD0, 0x74, 0x26, 0x33, 0xD2, 0xC3    ; 0846B:
    db 0x3B, 0xD0, 0x72, 0x1F, 0x33, 0xD2, 0xC3, 0x3B, 0xD0, 0x77, 0x18, 0x33, 0xD2, 0xC3, 0x3B, 0xD0    ; 0847B:
    db 0x75, 0x11, 0x33, 0xD2, 0xC3, 0x3B, 0xD0, 0x7E, 0x0A, 0x33, 0xD2, 0xC3, 0x3B, 0xD0, 0x7D, 0x03    ; 0848B:
    db 0x33, 0xD2, 0xC3, 0xBA, 0xFF, 0xFF, 0xC3, 0x74, 0x82, 0x7B, 0x82, 0x82, 0x82, 0x89, 0x82, 0x90    ; 0849B:
    db 0x82, 0x97, 0x82, 0x68, 0x82, 0x6B, 0x82, 0x6E, 0x82, 0x71, 0x82    ; 084AB:

f_017E_82B6:
; 084B6: 83ec32
    sub sp, 0x32
; 084B9: 8bec
    db 0x8B, 0xEC    ; mov bp, sp [raw: NASM encoding differs]
; 084BB: d1e0
    shl ax, 1
; 084BD: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 084BF: 8bb416c4
    mov si, word [si - 0x3bea]
; 084C3: e875ff
    call 0x843b
; 084C6: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 084C8: ac
    lodsb
; 084C9: 3cff
    cmp al, 0xff
; 084CB: 7419
    je short 0x84e6
; 084CD: a880
    test al, 0x80
; 084CF: 750a
    jne short 0x84db
; 084D1: 8ad8
    db 0x8A, 0xD8    ; mov bl, al [raw: NASM encoding differs]
; 084D3: e865ff
    call 0x843b
; 084D6: e887ff
    call 0x8460
; 084D9: ebed
    jmp short 0x84c8
; 084DB: 895600
    mov word [bp], dx
; 084DE: 894602
    mov word [bp + 2], ax
; 084E1: 83c504
    add bp, 4
; 084E4: ebdd
    jmp short 0x84c3
; 084E6: 8bf4
    db 0x8B, 0xF4    ; mov si, sp [raw: NASM encoding differs]
; 084E8: 3bf5
    db 0x3B, 0xF5    ; cmp si, bp [raw: NASM encoding differs]
; 084EA: 7411
    je short 0x84fd
; 084EC: 895600
    mov word [bp], dx
; 084EF: ad
    lodsw
; 084F0: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 084F2: ad
    lodsw
; 084F3: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 084F5: ad
    lodsw
; 084F6: e867ff
    call 0x8460
; 084F9: 3bf5
    db 0x3B, 0xF5    ; cmp si, bp [raw: NASM encoding differs]
; 084FB: 72f5
    jb short 0x84f2
; 084FD: 83c432
    add sp, 0x32
; 08500: 0bd2
    db 0x0B, 0xD2    ; or dx, dx [raw: NASM encoding differs]
; 08502: c3
    ret
    db 0xBD, 0x85, 0x37, 0xBB, 0xAA, 0xA4, 0x8A, 0x0E, 0xE2, 0x5F, 0x83, 0xE1, 0x01, 0x41, 0xE9, 0x21    ; 08503:
    db 0x1C, 0xC6, 0x06, 0xE2, 0x5F, 0x00, 0xE8, 0xD5, 0x1B, 0xE9, 0xAF, 0x00, 0x80, 0x0E, 0xE2, 0x5F    ; 08513:
    db 0x01, 0xBD, 0x99, 0x37, 0xBB, 0xAA, 0xA4, 0x8A, 0x0E, 0xE2, 0x5F, 0x83, 0xE1, 0x02, 0xD0, 0xE9    ; 08523:
    db 0xE9, 0xFF, 0x1B, 0x80, 0x0E, 0xE2, 0x5F, 0x02, 0xEB, 0x12, 0x80, 0x26, 0xE2, 0x5F, 0xFD, 0x1E    ; 08533:
    db 0x07, 0xBE, 0xE6, 0x43, 0xBF, 0xDC, 0x43, 0xB9, 0x09, 0x00, 0xF3, 0xA4, 0xE8, 0x47, 0x01, 0xE8    ; 08543:
    db 0xB9, 0x1B, 0xE8, 0x99, 0x1B, 0xEB, 0x57, 0x90    ; 08553:

; 0855B: bddc43
    mov bp, 0x43dc
; 0855E: b91200
    mov cx, 0x12
; 08561: bb0800
    mov bx, 8
; 08564: e89e2c
    call 0xb205
; 08567: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 08569: a1bf54
    mov ax, word [0x54bf]
; 0856C: 33c1
    db 0x33, 0xC1    ; xor ax, cx [raw: NASM encoding differs]
; 0856E: 0106475e
    add word [0x5e47], ax
; 08572: e8902c
    call 0xb205
; 08575: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 08577: 8a02
    mov al, byte [bp + si]
; 08579: 8603
    xchg byte [bp + di], al
; 0857B: 8802
    mov byte [bp + si], al
; 0857D: e2e2
    loop short 0x8561
; 0857F: 8bf5
    db 0x8B, 0xF5    ; mov si, bp [raw: NASM encoding differs]
; 08581: c3
    ret
f_017E_8382:
; 08582: 803ee25f00
    cmp byte [0x5fe2], 0
; 08587: 743d
    je short 0x85c6
; 08589: 803ee35f00
    cmp byte [0x5fe3], 0
; 0858E: 7836
    js short 0x85c6
; 08590: a1e85f
    mov ax, word [0x5fe8]
; 08593: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 08595: 7506
    jne short 0x859d
; 08597: a1bf54
    mov ax, word [0x54bf]
; 0859A: a3e85f
    mov word [0x5fe8], ax
; 0859D: 2b06bf54
    sub ax, word [0x54bf]
; 085A1: f7d8
    neg ax
; 085A3: 3dc800
    cmp ax, 0xc8
; 085A6: 721e
    jb short 0x85c6
; 085A8: 8b36f043
    mov si, word [0x43f0]
; 085AC: ac
    lodsb
; 085AD: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 085AF: 790f
    jns short 0x85c0
; 085B1: bedc43
    mov si, 0x43dc
; 085B4: ac
    lodsb
; 085B5: f606e25f02
    test byte [0x5fe2], 2
; 085BA: 7404
    je short 0x85c0
; 085BC: e89cff
    call 0x855b
; 085BF: ac
    lodsb
; 085C0: 8936f043
    mov word [0x43f0], si
; 085C4: eb67
    jmp short 0x862d
; 085C6: c3
    ret
f_017E_83C7:
; 085C7: e8cf00
    call 0x8699
; 085CA: b004
    mov al, 4
; 085CC: eb5f
    jmp short 0x862d
; 085CE: e8d700
    call 0x86a8
; 085D1: 720e
    jb short 0x85e1
; 085D3: 803ee25f00
    cmp byte [0x5fe2], 0
; 085D8: 7408
    je short 0x85e2
; 085DA: 803ee35f00
    cmp byte [0x5fe3], 0
; 085DF: 79c7
    jns short 0x85a8
; 085E1: c3
    ret
; 085E2: b80100
    mov ax, 1
; 085E5: 803ed30000
    cmp byte [0xd3], 0
; 085EA: 7841
    js short 0x862d
; 085EC: 40
    inc ax
; 085ED: 803eb30000
    cmp byte [0xb3], 0
; 085F2: 7539
    jne short 0x862d
; 085F4: 40
    inc ax
; 085F5: 40
    inc ax
; 085F6: 803e0600ff
    cmp byte [6], 0xff
; 085FB: 741f
    je short 0x861c
; 085FD: 8b160200
    mov dx, word [2]
; 08601: 80fa01
    cmp dl, 1
; 08604: 7427
    je short 0x862d
; 08606: b007
    mov al, 7
; 08608: 80fe08
    cmp dh, 8
; 0860B: 7220
    jb short 0x862d
; 0860D: fec0
    inc al
; 0860F: 80fe20
    cmp dh, 0x20
; 08612: 7219
    jb short 0x862d
; 08614: b009
    mov al, 9
; 08616: 7415
    je short 0x862d
; 08618: b003
    mov al, 3
; 0861A: eb11
    jmp short 0x862d
; 0861C: 8a26d211
    mov ah, byte [0x11d2]
; 08620: 80e403
    and ah, 3
; 08623: 7408
    je short 0x862d
; 08625: fec0
    inc al
; 08627: fecc
    dec ah
; 08629: 7402
    je short 0x862d
; 0862B: fec0
    inc al
; 0862D: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 0862F: e87600
    call 0x86a8
; 08632: 7228
    jb short 0x865c
; 08634: 3a06e15f
    cmp al, byte [0x5fe1]
; 08638: 7422
    je short 0x865c
; 0863A: 3a06e05f
    cmp al, byte [0x5fe0]
; 0863E: 7403
    je short 0x8643
; 08640: e82f00
    call 0x8672
; 08643: a2e15f
    mov byte [0x5fe1], al
; 08646: c436dc5f
    les si, [0x5fdc]
; 0864A: a0e25f
    mov al, byte [0x5fe2]
; 0864D: 250100
    db 0x25, 0x01, 0x00    ; and ax, 1 [raw: NASM encoding differs]
; 08650: ff1eb844
    call far [0x44b8]
; 08654: a2e35f
    mov byte [0x5fe3], al
; 08657: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 08659: a3e85f
    mov word [0x5fe8], ax
; 0865C: c3
    ret
f_017E_845D:
; 0865D: e84800
    call 0x86a8
; 08660: 72fa
    jb short 0x865c
; 08662: bfdc5f
    mov di, 0x5fdc
; 08665: 8b05
    mov ax, word [di]
; 08667: 0b4502
    or ax, word [di + 2]
; 0866A: 75f0
    jne short 0x865c
; 0866C: b9509c
    mov cx, 0x9c50
; 0866F: e9e035
    jmp near 0xbc52
f_017E_8472:
; 08672: e82400
    call 0x8699
; 08675: 50
    push ax
; 08676: 054400
    db 0x05, 0x44, 0x00    ; add ax, 0x44 [raw: NASM encoding differs]
; 08679: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 0867B: c43edc5f
    les di, [0x5fdc]
; 0867F: e89335
    call 0xbc15
; 08682: 58
    pop ax
; 08683: a2e05f
    mov byte [0x5fe0], al
; 08686: c3
    ret
    db 0x80, 0x36, 0xC0, 0x3E, 0x10, 0xE8, 0x62, 0x1A, 0xF6, 0x06, 0xC0, 0x3E, 0x10, 0x75, 0x03, 0xE9    ; 08687:
    db 0x35, 0xFF    ; 08697: "5."

f_017E_8499:
; 08699: 50
    push ax
; 0869A: c606e15f00
    mov byte [0x5fe1], 0
; 0869F: ff1ebc44
    call far [0x44bc]
; 086A3: a2e35f
    mov byte [0x5fe3], al
; 086A6: 58
    pop ax
; 086A7: c3
    ret
f_017E_84A8:
; 086A8: 8a1ec03e
    mov bl, byte [0x3ec0]
; 086AC: f6c310
    test bl, 0x10
; 086AF: 7507
    jne short 0x86b8
; 086B1: f6c303
    test bl, 3
; 086B4: 7402
    je short 0x86b8
; 086B6: f8
    clc
; 086B7: c3
    ret
; 086B8: f9
    stc
; 086B9: c3
    ret
    db 0x80, 0x3E, 0xD2, 0x11, 0x00, 0x74, 0x01, 0xC3, 0xE8, 0xCA, 0x90, 0xE8, 0xFB, 0x8F, 0xE8, 0x43    ; 086BA:
    db 0x21, 0xC6, 0x06, 0xB3, 0x00, 0x01, 0xE8, 0x16, 0x20, 0xE8, 0xF8, 0xFE, 0xB0, 0x34, 0xBD, 0x04    ; 086CA:
    db 0x85, 0xE9, 0x6F, 0x0F, 0xB7, 0x04, 0xB3, 0x1C, 0xE8, 0xA3, 0x01, 0xB8, 0x00, 0x40, 0x74, 0x02    ; 086DA:
    db 0x32, 0xE4, 0x33, 0xC9, 0x8A, 0xCF, 0xBE, 0x4F, 0x37, 0x03, 0xF1, 0x81, 0x24, 0xFF, 0xBF, 0x09    ; 086EA:
    db 0x04, 0x80, 0xC7, 0x04, 0x80, 0xFF, 0x10, 0x76, 0xDD, 0xC3, 0xE8, 0x52, 0x1E, 0xBE, 0x05, 0x36    ; 086FA:
    db 0xE8, 0xCD, 0x1D, 0xE8, 0xCE, 0xFF, 0xC7, 0x06, 0xE2, 0x3A, 0x00, 0x00, 0xBD, 0x4D, 0x37, 0xBB    ; 0870A:
    db 0xAA, 0xA4, 0x33, 0xC9, 0xE8, 0x21, 0x1A, 0x80, 0x0E, 0xB3, 0x00, 0x02, 0xB8, 0x32, 0x00, 0xE8    ; 0871A:
    db 0x7B, 0x0F, 0xE8, 0x67, 0x12, 0xB8, 0x02, 0x00, 0x33, 0xDB, 0x33, 0xD2, 0x50, 0xE8, 0x5A, 0x10    ; 0872A:
    db 0x58, 0x48, 0x79, 0xF4, 0xE8, 0x2C, 0x8F, 0xC3, 0xBB, 0x00, 0x00, 0xBD, 0x00, 0x00, 0xEB, 0x1E    ; 0873A:
    db 0xBB, 0x1C, 0x04, 0xBD, 0x04, 0x00, 0xEB, 0x16, 0xBB, 0x1C, 0x08, 0xBD, 0x08, 0x00, 0xEB, 0x0E    ; 0874A:
    db 0xBB, 0x1C, 0x0C, 0xBD, 0x0C, 0x00, 0xEB, 0x06, 0xBB, 0x1C, 0x10, 0xBD, 0x10, 0x00, 0x55, 0xF6    ; 0875A:
    db 0x06, 0xB3, 0x00, 0x02, 0x75, 0x05, 0x53, 0xE8, 0x78, 0x00, 0x5B, 0xE8, 0x10, 0x01, 0x5D, 0x74    ; 0876A:
    db 0x3D, 0x89, 0x1E, 0xE2, 0x3A, 0xB8, 0x7D, 0x00, 0xF6, 0x06, 0xB3, 0x00, 0x02, 0x74, 0x03, 0x05    ; 0877A:
    db 0x02, 0x00, 0xA3, 0xE0, 0x3A, 0xBE, 0x4F, 0x37, 0xB8, 0xFF, 0x7F, 0x21, 0x04, 0x21, 0x44, 0x04    ; 0878A:
    db 0x21, 0x44, 0x08, 0x21, 0x44, 0x0C, 0x21, 0x44, 0x10, 0x81, 0x0A, 0x00, 0x80, 0xB9, 0x01, 0x00    ; 0879A:
    db 0xBA, 0x02, 0x00, 0xF6, 0x06, 0xB3, 0x00, 0x02, 0x74, 0x12, 0x33, 0xD2, 0xEB, 0x0E, 0xC3, 0xF6    ; 087AA:
    db 0x06, 0xB3, 0x00, 0x02, 0x75, 0xF8, 0xB9, 0x01, 0x00, 0xBA, 0xFE, 0xFF, 0x8B, 0x1E, 0xE2, 0x3A    ; 087BA:
    db 0x8B, 0x36, 0xE0, 0x3A, 0xE8, 0xC0, 0x00, 0x74, 0x15, 0x89, 0x3E, 0xE0, 0x3A, 0xE8, 0xFD, 0x00    ; 087CA:
    db 0xB0, 0x0E, 0xBD, 0xF9, 0x85, 0xE8, 0x6B, 0x0E, 0xE8, 0xCD, 0xF6, 0xE9, 0xB7, 0x19, 0x0B, 0xD2    ; 087DA:
    db 0x79, 0xCC, 0xB6, 0xFF, 0xE8, 0xE6, 0x00, 0xB0, 0x0E, 0xBD, 0x21, 0x85, 0xE9, 0x54, 0x0E, 0x80    ; 087EA:
    db 0x26, 0xB3, 0x00, 0xFD, 0xBE, 0x56, 0xC0, 0x89, 0x36, 0xFE, 0x53, 0x56, 0x8B, 0x36, 0xE0, 0x3A    ; 087FA:
    db 0x2E, 0x8B, 0x34, 0x8B, 0xC6, 0xD0, 0xEC, 0xD0, 0xEC, 0x8A, 0xC4, 0x32, 0xE4, 0x05, 0xF2, 0x00    ; 0880A:
    db 0xE8, 0x47, 0x00, 0x81, 0xE6, 0xFF, 0x03, 0xD1, 0xE6, 0xD1, 0xE6, 0x8B, 0x84, 0x80, 0xDD, 0x5E    ; 0881A:
    db 0x50, 0x86, 0xC4, 0x80, 0xE4, 0x03, 0x80, 0xCC, 0x08, 0xE8, 0x2E, 0x00, 0x8B, 0x3E, 0xFE, 0x53    ; 0882A:
    db 0xC6, 0x45, 0xFF, 0xFF, 0xE8, 0x9B, 0xE9, 0xE8, 0x29, 0x8E, 0x58, 0x81, 0x3E, 0xE0, 0x3A, 0x7F    ; 0883A:
    db 0x00, 0x74, 0x16, 0x25, 0x1C, 0x00, 0xD1, 0xE8, 0xD1, 0xE8, 0x05, 0x02, 0x01, 0xBB, 0x8B, 0x00    ; 0884A:
    db 0xBA, 0xFA, 0x00, 0xB9, 0x64, 0x00, 0xE9, 0x37, 0x17, 0xC3, 0x56, 0x8B, 0xF0, 0x1E, 0xE8, 0xAB    ; 0885A:
    db 0x15, 0x36, 0x8B, 0x3E, 0xFE, 0x53, 0x80, 0x3C, 0xFF, 0x74, 0x0C, 0x57, 0xE8, 0xFA, 0xE9, 0x5F    ; 0886A:
    db 0xE8, 0x3B, 0xEA, 0x4F, 0xB0, 0x20, 0xAA, 0x1F, 0x89, 0x3E, 0xFE, 0x53, 0x5E, 0xC3, 0xBE, 0x7D    ; 0887A:
    db 0x00, 0xBA, 0x02, 0x00, 0xB9, 0x01, 0x00, 0x33, 0xFF, 0x03, 0xF2, 0x83, 0xCA, 0x02, 0x2E, 0x8B    ; 0888A:
    db 0x2C, 0x81, 0xE5, 0xFF, 0x03, 0x74, 0x17, 0xD1, 0xE5, 0xD1, 0xE5, 0x81, 0xC5, 0x7E, 0xDD, 0x8A    ; 0889A:
    db 0x46, 0x02, 0x22, 0xC3, 0x74, 0x04, 0x3A, 0xC7, 0x75, 0xDF, 0x8B, 0xFE, 0xE2, 0xDB, 0x0B, 0xFF    ; 088AA:
    db 0xC3    ; 088BA: "."

f_017E_86BB:
; 088BB: a0b300
    mov al, byte [0xb3]
; 088BE: 50
    push ax
; 088BF: 0c80
    or al, 0x80
; 088C1: a2b300
    mov byte [0xb3], al
; 088C4: e80bf4
    call 0x7cd2
; 088C7: 58
    pop ax
; 088C8: a2b300
    mov byte [0xb3], al
; 088CB: c3
    ret
    db 0xC6, 0x06, 0xB3, 0x00, 0x00, 0xE8, 0xDE, 0xF5, 0xE9, 0x92, 0x8E, 0x52, 0xE8, 0x15, 0x0D, 0xE8    ; 088CC:
    db 0xC2, 0x0D, 0xB8, 0x0B, 0x00, 0x0B, 0xD2, 0x78, 0x01, 0x48, 0xBB, 0x9E, 0x00, 0xBA, 0x1B, 0x00    ; 088DC:
    db 0x50, 0xE8, 0x6D, 0x0F, 0xB8, 0x0A, 0x00, 0xE8, 0xCE, 0x28, 0x58, 0x40, 0x3D, 0x0B, 0x00, 0x74    ; 088EC:
    db 0x03, 0x2D, 0x02, 0x00, 0xE8, 0x91, 0x0E, 0xB8, 0x0A, 0x00, 0xE8, 0xBB, 0x28, 0xBE, 0xDF, 0x32    ; 088FC:
    db 0xB9, 0x01, 0x00, 0xE8, 0x10, 0x17, 0x5A, 0xE9, 0xD1, 0x0C, 0xBD, 0xA9, 0x37, 0xBB, 0xAA, 0xA4    ; 0890C:
    db 0xE8, 0x08, 0x18, 0xB9, 0x00, 0x80, 0xBE, 0xAB, 0x37, 0xE8, 0x15, 0x00, 0xE9, 0x74, 0x18, 0xB9    ; 0891C:
    db 0x00, 0x40, 0xBE, 0xC3, 0x37, 0xE8, 0x09, 0x00, 0xBD, 0xC1, 0x37, 0xBB, 0xAA, 0xA4, 0xE9, 0xEA    ; 0892C:
    db 0x17, 0xBF, 0xF7, 0x43, 0xC6, 0x45, 0x07, 0x31, 0xB8, 0x00, 0x3D, 0x8B, 0xD7, 0xCD, 0x21, 0x72    ; 0893C:
    db 0x07, 0x8B, 0xD8, 0xB4, 0x3E, 0xCD, 0x21, 0xF8, 0x1B, 0xC0, 0x80, 0xFD, 0x80, 0x75, 0x02, 0xF7    ; 0894C:
    db 0xD0, 0x23, 0xC1, 0x81, 0x24, 0xFF, 0x3F, 0x09, 0x04, 0x83, 0xC6, 0x04, 0xFE, 0x45, 0x07, 0x80    ; 0895C:
    db 0x7D, 0x07, 0x35, 0x72, 0xD3, 0xC3, 0xE8, 0x03, 0x00, 0xE9, 0x79, 0x17    ; 0896C:

; 08978: 80c131
    add cl, 0x31
; 0897B: 880efe43
    mov byte [0x43fe], cl
; 0897F: e87700
    call 0x89f9
; 08982: 1e
    push ds
; 08983: 06
    push es
; 08984: 1f
    pop ds
; 08985: 8bf7
    db 0x8B, 0xF7    ; mov si, di [raw: NASM encoding differs]
; 08987: 33ff
    db 0x33, 0xFF    ; xor di, di [raw: NASM encoding differs]
; 08989: e83001
    call 0x8abc
; 0898C: 1f
    pop ds
; 0898D: baf743
    mov dx, 0x43f7
; 08990: e8fa33
    call 0xbd8d
; 08993: 7301
    jae short 0x8996
; 08995: 90
    nop
; 08996: c3
    ret
    db 0x80, 0x3E, 0xE3, 0x51, 0x00, 0x74, 0x03, 0xE9, 0x96, 0x89, 0x80, 0xC1, 0x31, 0x88, 0x0E, 0xFE    ; 08997:
    db 0x43, 0xB9, 0x4C, 0x05, 0xE8, 0xCD, 0x32, 0xBA, 0xF7, 0x43, 0xE8, 0xA4, 0x33, 0xA0, 0xD3, 0x00    ; 089A7:
    db 0x50, 0x1E, 0x06, 0x1F, 0x8B, 0xF7, 0x03, 0xF1, 0x4E, 0xBF, 0xBE, 0x54, 0xFD, 0xF3, 0xA4, 0xFC    ; 089B7:
    db 0x8D, 0x75, 0x01, 0x33, 0xFF, 0xE8, 0xBE, 0x00, 0x8B, 0xF7, 0xE8, 0x71, 0x00, 0x1F, 0xE8, 0xE6    ; 089C7:
    db 0x1D, 0x58, 0xA2, 0xD3, 0x00, 0x0A, 0xC0, 0x79, 0x13, 0x80, 0x3E, 0xCB, 0x60, 0x00, 0x74, 0x03    ; 089D7:
    db 0xE8, 0x0C, 0x05, 0xE8, 0x5A, 0x05, 0xE8, 0xD8, 0x04, 0xE9, 0x87, 0x06, 0xE8, 0xD6, 0x16, 0xE9    ; 089E7:
    db 0x0B, 0x99    ; 089F7:

; 089F9: b94c05
    mov cx, 0x54c
; 089FC: e87c32
    call 0xbc7b
; 089FF: bf0001
    mov di, 0x100
; 08A02: 57
    push di
; 08A03: 06
    push es
; 08A04: 1e
    push ds
; 08A05: c536c760
    lds si, [0x60c7]
; 08A09: 33f6
    db 0x33, 0xF6    ; xor si, si [raw: NASM encoding differs]
; 08A0B: b9fcc5
    mov cx, 0xc5fc
; 08A0E: d1e9
    shr cx, 1
; 08A10: d1e9
    shr cx, 1
; 08A12: b403
    mov ah, 3
; 08A14: ac
    lodsb
; 08A15: d0e0
    shl al, 1
; 08A17: d0e0
    shl al, 1
; 08A19: d1e0
    shl ax, 1
; 08A1B: d1e0
    shl ax, 1
; 08A1D: 73f5
    jae short 0x8a14
; 08A1F: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 08A21: aa
    stosb
; 08A22: e2ee
    loop short 0x8a12
; 08A24: 0e
    push cs
; 08A25: 1f
    pop ds
; 08A26: be7f00
    mov si, 0x7f
; 08A29: b9ea03
    mov cx, 0x3ea
; 08A2C: f3a4
    rep movsb
; 08A2E: 1f
    pop ds
; 08A2F: be7cdd
    mov si, 0xdd7c
; 08A32: b9000c
    mov cx, 0xc00
; 08A35: f3a4
    rep movsb
; 08A37: be0000
    mov si, 0
; 08A3A: b95612
    mov cx, 0x1256
; 08A3D: f3a4
    rep movsb
; 08A3F: 07
    pop es
; 08A40: 5f
    pop di
; 08A41: b9bf53
    mov cx, 0x53bf
; 08A44: c3
    ret
    db 0x36, 0x8E, 0x06, 0xC9, 0x60, 0x33, 0xFF, 0xBB, 0xFC, 0xC5, 0xD1, 0xEB, 0xD1, 0xEB, 0xAC, 0xB9    ; 08A45:
    db 0x04, 0x00, 0x8A, 0xE0, 0xD0, 0xCC, 0xD0, 0xCC, 0x26, 0x8A, 0x05, 0x32, 0xC4, 0x24, 0xCF, 0x32    ; 08A55:
    db 0xC4, 0xAA, 0xD0, 0xC4, 0xD0, 0xC4, 0xE2, 0xF0, 0x4B, 0x75, 0xE3, 0x0E, 0x07, 0xBF, 0x7F, 0x00    ; 08A65:
    db 0xB9, 0xEA, 0x03, 0xF3, 0xA4, 0x16, 0x07, 0xBF, 0x7C, 0xDD, 0xB9, 0x00, 0x0C, 0xF3, 0xA4, 0xBF    ; 08A75:
    db 0x00, 0x00, 0xB9, 0x56, 0x12, 0xF3, 0xA4, 0xC3, 0xAD, 0x8A, 0xD8, 0xAD, 0x8B, 0xC8, 0x83, 0xE9    ; 08A85:
    db 0x04, 0x57, 0xAC, 0x3A, 0xC3, 0x74, 0x09, 0xAA, 0xE2, 0xF8, 0x59, 0x2B, 0xF9, 0x87, 0xCF, 0xC3    ; 08A95:
    db 0xAC, 0x8B, 0xD1, 0x8A, 0xC8, 0x32, 0xED, 0xAC, 0xF3, 0xAA, 0x8B, 0xCA, 0x83, 0xE9, 0x02, 0xE3    ; 08AA5:
    db 0xE9, 0x72, 0xE7, 0xE2, 0xDD, 0xEB, 0xE3    ; 08AB5:

; 08ABC: b2f7
    mov dl, 0xf7
; 08ABE: 57
    push di
; 08ABF: 83c704
    add di, 4
; 08AC2: 32f6
    db 0x32, 0xF6    ; xor dh, dh [raw: NASM encoding differs]
; 08AC4: ac
    lodsb
; 08AC5: fec6
    inc dh
; 08AC7: 3a04
    cmp al, byte [si]
; 08AC9: 750b
    jne short 0x8ad6
; 08ACB: 80feff
    cmp dh, 0xff
; 08ACE: 7406
    je short 0x8ad6
; 08AD0: 49
    dec cx
; 08AD1: 0bc9
    db 0x0B, 0xC9    ; or cx, cx [raw: NASM encoding differs]
; 08AD3: 75ef
    jne short 0x8ac4
; 08AD5: 41
    inc cx
; 08AD6: 3ac2
    db 0x3A, 0xC2    ; cmp al, dl [raw: NASM encoding differs]
; 08AD8: 740a
    je short 0x8ae4
; 08ADA: 80fe01
    cmp dh, 1
; 08ADD: 740f
    je short 0x8aee
; 08ADF: 80fe02
    cmp dh, 2
; 08AE2: 741d
    je short 0x8b01
; 08AE4: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 08AE6: 8ac2
    db 0x8A, 0xC2    ; mov al, dl [raw: NASM encoding differs]
; 08AE8: aa
    stosb
; 08AE9: 8ac6
    db 0x8A, 0xC6    ; mov al, dh [raw: NASM encoding differs]
; 08AEB: aa
    stosb
; 08AEC: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 08AEE: aa
    stosb
; 08AEF: e2d1
    loop short 0x8ac2
; 08AF1: 8bcf
    db 0x8B, 0xCF    ; mov cx, di [raw: NASM encoding differs]
; 08AF3: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 08AF5: ab
    stosw
; 08AF6: 5f
    pop di
; 08AF7: 2bcf
    db 0x2B, 0xCF    ; sub cx, di [raw: NASM encoding differs]
; 08AF9: 268915
    mov word es:[di], dx
; 08AFC: 26894d02
    mov word es:[di + 2], cx
; 08B00: c3
    ret
; 08B01: aa
    stosb
; 08B02: ebea
    jmp short 0x8aee
f_017E_8904:
; 08B04: 52
    push dx
; 08B05: e85500
    call 0x8b5d
; 08B08: 5a
    pop dx
; 08B09: 268a05
    mov al, byte es:[di]
; 08B0C: c3
    ret
f_017E_890D:
; 08B0D: 53
    push bx
; 08B0E: 51
    push cx
; 08B0F: 52
    push dx
; 08B10: 50
    push ax
; 08B11: e84900
    call 0x8b5d
; 08B14: 58
    pop ax
; 08B15: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 08B17: d1e8
    shr ax, 1
; 08B19: 2bf8
    db 0x2B, 0xF8    ; sub di, ax [raw: NASM encoding differs]
; 08B1B: 2bd0
    db 0x2B, 0xD0    ; sub dx, ax [raw: NASM encoding differs]
; 08B1D: 7304
    jae short 0x8b23
; 08B1F: 03d5
    db 0x03, 0xD5    ; add dx, bp [raw: NASM encoding differs]
; 08B21: 03fd
    db 0x03, 0xFD    ; add di, bp [raw: NASM encoding differs]
; 08B23: 268a05
    mov al, byte es:[di]
; 08B26: 8804
    mov byte [si], al
; 08B28: 897c01
    mov word [si + 1], di
; 08B2B: 83c603
    add si, 3
; 08B2E: 47
    inc di
; 08B2F: 42
    inc dx
; 08B30: 3bd5
    db 0x3B, 0xD5    ; cmp dx, bp [raw: NASM encoding differs]
; 08B32: 7204
    jb short 0x8b38
; 08B34: 2bd5
    db 0x2B, 0xD5    ; sub dx, bp [raw: NASM encoding differs]
; 08B36: 2bfd
    db 0x2B, 0xFD    ; sub di, bp [raw: NASM encoding differs]
; 08B38: e2e9
    loop short 0x8b23
; 08B3A: 5a
    pop dx
; 08B3B: 59
    pop cx
; 08B3C: 5b
    pop bx
; 08B3D: c3
    ret
f_017E_893E:
; 08B3E: 51
    push cx
; 08B3F: 8bf1
    db 0x8B, 0xF1    ; mov si, cx [raw: NASM encoding differs]
; 08B41: d1ee
    shr si, 1
; 08B43: 2bde
    db 0x2B, 0xDE    ; sub bx, si [raw: NASM encoding differs]
; 08B45: 83fb9e
    cmp bx, -0x62
; 08B48: 7d03
    jge short 0x8b4d
; 08B4A: bb9eff
    mov bx, 0xff9e
; 08B4D: bef666
    mov si, 0x66f6
; 08B50: 50
    push ax
; 08B51: e8b9ff
    call 0x8b0d
; 08B54: 58
    pop ax
; 08B55: 43
    inc bx
; 08B56: e2f8
    loop short 0x8b50
; 08B58: bef666
    mov si, 0x66f6
; 08B5B: 59
    pop cx
; 08B5C: c3
    ret
f_017E_895D:
; 08B5D: e81200
    call 0x8b72
; 08B60: c43ec760
    les di, [0x60c7]
; 08B64: 03f8
    db 0x03, 0xF8    ; add di, ax [raw: NASM encoding differs]
; 08B66: 8bc5
    db 0x8B, 0xC5    ; mov ax, bp [raw: NASM encoding differs]
; 08B68: f7e2
    mul dx
; 08B6A: d1e0
    shl ax, 1
; 08B6C: 83d200
    adc dx, 0
; 08B6F: 03fa
    db 0x03, 0xFA    ; add di, dx [raw: NASM encoding differs]
; 08B71: c3
    ret
f_017E_8972:
; 08B72: 53
    push bx
; 08B73: d1e3
    shl bx, 1
; 08B75: d1e3
    shl bx, 1
; 08B77: d1e3
    shl bx, 1
; 08B79: 7910
    jns short 0x8b8b
; 08B7B: f7db
    neg bx
; 08B7D: 8b87de63
    mov ax, word [bx + 0x63de]
; 08B81: f7d8
    neg ax
; 08B83: 8bafe063
    mov bp, word [bx + 0x63e0]
; 08B87: d1e5
    shl bp, 1
; 08B89: 5b
    pop bx
; 08B8A: c3
    ret
; 08B8B: 8b87de63
    mov ax, word [bx + 0x63de]
; 08B8F: 8bafe063
    mov bp, word [bx + 0x63e0]
; 08B93: d1e5
    shl bp, 1
; 08B95: 5b
    pop bx
; 08B96: c3
    ret
f_017E_8997:
; 08B97: e8c3ff
    call 0x8b5d
; 08B9A: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 08B9C: f7f5
    div bp
; 08B9E: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 08BA0: c3
    ret
    db 0x0A, 0xE4, 0x74, 0x22, 0x78, 0x11, 0x02, 0xFC, 0x73, 0x1C, 0xFE, 0xC3, 0x80, 0xFB, 0x62, 0x7C    ; 08BA1:
    db 0x15, 0xFE, 0xCB, 0x2A, 0xFC, 0xEB, 0x0F, 0x02, 0xFC, 0x72, 0x0B, 0xFE, 0xCB, 0x80, 0xFB, 0x9E    ; 08BB1:
    db 0x7F, 0x04, 0xFE, 0xC3, 0x2A, 0xFC, 0x98, 0x03, 0xD0, 0xC3    ; 08BC1:

; 08BCB: 2b16bf60
    sub dx, word [0x60bf]
; 08BCF: 2b1ec160
    sub bx, word [0x60c1]
; 08BD3: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 08BD5: f606f25180
    test byte [0x51f2], 0x80
; 08BDA: 7402
    je short 0x8bde
; 08BDC: b102
    mov cl, 2
; 08BDE: d3fb
    sar bx, cl
; 08BE0: 031e3220
    add bx, word [0x2032]
; 08BE4: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 08BE6: 7902
    jns short 0x8bea
; 08BE8: f7d8
    neg ax
; 08BEA: d1e0
    shl ax, 1
; 08BEC: d1e0
    shl ax, 1
; 08BEE: d1e0
    shl ax, 1
; 08BF0: bede63
    mov si, 0x63de
; 08BF3: 03f0
    db 0x03, 0xF0    ; add si, ax [raw: NASM encoding differs]
; 08BF5: e307
    jcxz short 0x8bfe
; 08BF7: d3fa
    sar dx, cl
; 08BF9: 035404
    add dx, word [si + 4]
; 08BFC: eb12
    jmp short 0x8c10
; 08BFE: 035406
    add dx, word [si + 6]
; 08C01: 8b4c02
    mov cx, word [si + 2]
; 08C04: d1e1
    shl cx, 1
; 08C06: 3bd1
    db 0x3B, 0xD1    ; cmp dx, cx [raw: NASM encoding differs]
; 08C08: 7208
    jb short 0x8c12
; 08C0A: 7804
    js short 0x8c10
; 08C0C: 2bd1
    db 0x2B, 0xD1    ; sub dx, cx [raw: NASM encoding differs]
; 08C0E: eb02
    jmp short 0x8c12
; 08C10: 03d1
    db 0x03, 0xD1    ; add dx, cx [raw: NASM encoding differs]
; 08C12: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 08C14: f7f1
    div cx
; 08C16: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 08C18: c3
    ret
; 08C19: 56
    push si
; 08C1A: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 08C1C: f606f25180
    test byte [0x51f2], 0x80
; 08C21: 7402
    je short 0x8c25
; 08C23: b102
    mov cl, 2
; 08C25: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 08C27: 2b1e3220
    sub bx, word [0x2032]
; 08C2B: d3e3
    shl bx, cl
; 08C2D: 031ec160
    add bx, word [0x60c1]
; 08C31: d1e0
    shl ax, 1
; 08C33: d1e0
    shl ax, 1
; 08C35: d1e0
    shl ax, 1
; 08C37: 7902
    jns short 0x8c3b
; 08C39: f7d8
    neg ax
; 08C3B: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 08C3D: 8b84e063
    mov ax, word [si + 0x63e0]
; 08C41: 03c0
    db 0x03, 0xC0    ; add ax, ax [raw: NASM encoding differs]
; 08C43: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 08C45: f7e2
    mul dx
; 08C47: e306
    jcxz short 0x8c4f
; 08C49: 2b94e263
    sub dx, word [si + 0x63e2]
; 08C4D: eb04
    jmp short 0x8c53
; 08C4F: 2b94e463
    sub dx, word [si + 0x63e4]
; 08C53: 51
    push cx
; 08C54: e80f00
    call 0x8c66
; 08C57: 59
    pop cx
; 08C58: e306
    jcxz short 0x8c60
; 08C5A: d1e0
    shl ax, 1
; 08C5C: d1d2
    rcl dx, 1
; 08C5E: e2fa
    loop short 0x8c5a
; 08C60: 0316bf60
    add dx, word [0x60bf]
; 08C64: 5e
    pop si
; 08C65: c3
    ret
; 08C66: 7806
    js short 0x8c6e
; 08C68: 2bea
    db 0x2B, 0xEA    ; sub bp, dx [raw: NASM encoding differs]
; 08C6A: f7dd
    neg bp
; 08C6C: eb04
    jmp short 0x8c72
; 08C6E: 87d5
    db 0x87, 0xD5    ; xchg bp, dx [raw: NASM encoding differs]
; 08C70: 03d5
    db 0x03, 0xD5    ; add dx, bp [raw: NASM encoding differs]
; 08C72: 8bcd
    db 0x8B, 0xCD    ; mov cx, bp [raw: NASM encoding differs]
; 08C74: f7d9
    neg cx
; 08C76: 3bca
    db 0x3B, 0xCA    ; cmp cx, dx [raw: NASM encoding differs]
; 08C78: 7302
    jae short 0x8c7c
; 08C7A: 8bd5
    db 0x8B, 0xD5    ; mov dx, bp [raw: NASM encoding differs]
; 08C7C: c3
    ret
; 08C7D: a13020
    mov ax, word [0x2030]
; 08C80: 87063420
    xchg word [0x2034], ax
; 08C84: a33020
    mov word [0x2030], ax
; 08C87: a13220
    mov ax, word [0x2032]
; 08C8A: 87063620
    xchg word [0x2036], ax
; 08C8E: a33220
    mov word [0x2032], ax
; 08C91: a1bf60
    mov ax, word [0x60bf]
; 08C94: 8706c360
    xchg word [0x60c3], ax
; 08C98: a3bf60
    mov word [0x60bf], ax
; 08C9B: a1c160
    mov ax, word [0x60c1]
; 08C9E: 8706c560
    xchg word [0x60c5], ax
; 08CA2: a3c160
    mov word [0x60c1], ax
; 08CA5: c3
    ret
; 08CA6: f606f25180
    test byte [0x51f2], 0x80
; 08CAB: 744a
    je short 0x8cf7
; 08CAD: 1e
    push ds
; 08CAE: 07
    pop es
; 08CAF: c706bf60a000
    mov word [0x60bf], 0xa0
; 08CB5: c706c1604c00
    mov word [0x60c1], 0x4c
; 08CBB: b91200
    mov cx, 0x12
; 08CBE: bb4b00
    mov bx, 0x4b
; 08CC1: a13220
    mov ax, word [0x2032]
; 08CC4: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 08CC6: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 08CC8: 7902
    jns short 0x8ccc
; 08CCA: f7d8
    neg ax
; 08CCC: 3bc3
    db 0x3B, 0xC3    ; cmp ax, bx [raw: NASM encoding differs]
; 08CCE: 720b
    jb short 0x8cdb
; 08CD0: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 08CD2: 0bd2
    db 0x0B, 0xD2    ; or dx, dx [raw: NASM encoding differs]
; 08CD4: 7902
    jns short 0x8cd8
; 08CD6: f7d8
    neg ax
; 08CD8: a33220
    mov word [0x2032], ax
; 08CDB: bdde63
    mov bp, 0x63de
; 08CDE: 8b163020
    mov dx, word [0x2030]
; 08CE2: a13220
    mov ax, word [0x2032]
; 08CE5: 2bc1
    db 0x2B, 0xC1    ; sub ax, cx [raw: NASM encoding differs]
; 08CE7: c43ec760
    les di, [0x60c7]
; 08CEB: bef666
    mov si, 0x66f6
; 08CEE: 8b1ef05f
    mov bx, word [0x5ff0]
; 08CF2: ff1e7844
    call far [0x4478]
; 08CF6: c3
    ret
; 08CF7: bff666
    mov di, 0x66f6
; 08CFA: a1ee51
    mov ax, word [0x51ee]
; 08CFD: 2b06ea51
    sub ax, word [0x51ea]
; 08D01: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 08D03: d1ea
    shr dx, 1
; 08D05: 0316ea51
    add dx, word [0x51ea]
; 08D09: 8916bf60
    mov word [0x60bf], dx
; 08D0D: a3bb60
    mov word [0x60bb], ax
; 08D10: a1f051
    mov ax, word [0x51f0]
; 08D13: 2b06ec51
    sub ax, word [0x51ec]
; 08D17: 48
    dec ax
; 08D18: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 08D1A: d1eb
    shr bx, 1
; 08D1C: 031eec51
    add bx, word [0x51ec]
; 08D20: 891ec160
    mov word [0x60c1], bx
; 08D24: 40
    inc ax
; 08D25: a3bd60
    mov word [0x60bd], ax
; 08D28: 48
    dec ax
; 08D29: d1e8
    shr ax, 1
; 08D2B: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 08D2D: bb5600
    mov bx, 0x56
; 08D30: 2bd8
    db 0x2B, 0xD8    ; sub bx, ax [raw: NASM encoding differs]
; 08D32: a13220
    mov ax, word [0x2032]
; 08D35: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 08D37: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 08D39: 7902
    jns short 0x8d3d
; 08D3B: f7d8
    neg ax
; 08D3D: 3bc3
    db 0x3B, 0xC3    ; cmp ax, bx [raw: NASM encoding differs]
; 08D3F: 720b
    jb short 0x8d4c
; 08D41: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 08D43: 0bd2
    db 0x0B, 0xD2    ; or dx, dx [raw: NASM encoding differs]
; 08D45: 7902
    jns short 0x8d49
; 08D47: f7d8
    neg ax
; 08D49: a33220
    mov word [0x2032], ax
; 08D4C: bdde63
    mov bp, 0x63de
; 08D4F: 8b163020
    mov dx, word [0x2030]
; 08D53: a13220
    mov ax, word [0x2032]
; 08D56: 2bc1
    db 0x2B, 0xC1    ; sub ax, cx [raw: NASM encoding differs]
; 08D58: 50
    push ax
; 08D59: 8b0ebd60
    mov cx, word [0x60bd]
; 08D5D: d1e0
    shl ax, 1
; 08D5F: d1e0
    shl ax, 1
; 08D61: d1e0
    shl ax, 1
; 08D63: 791a
    jns short 0x8d7f
; 08D65: f7d8
    neg ax
; 08D67: 03e8
    db 0x03, 0xE8    ; add bp, ax [raw: NASM encoding differs]
; 08D69: 51
    push cx
; 08D6A: 8b4e00
    mov cx, word [bp]
; 08D6D: 8b5e02
    mov bx, word [bp + 2]
; 08D70: f7d9
    neg cx
; 08D72: 7414
    je short 0x8d88
; 08D74: e83e00
    call 0x8db5
; 08D77: 83ed08
    sub bp, 8
; 08D7A: 59
    pop cx
; 08D7B: e2ec
    loop short 0x8d69
; 08D7D: eb12
    jmp short 0x8d91
; 08D7F: 03e8
    db 0x03, 0xE8    ; add bp, ax [raw: NASM encoding differs]
; 08D81: 51
    push cx
; 08D82: 8b4e00
    mov cx, word [bp]
; 08D85: 8b5e02
    mov bx, word [bp + 2]
; 08D88: e82a00
    call 0x8db5
; 08D8B: 83c508
    add bp, 8
; 08D8E: 59
    pop cx
; 08D8F: e2f0
    loop short 0x8d81
; 08D91: 8e06f05f
    mov es, word [0x5ff0]
; 08D95: 8b3ebb60
    mov di, word [0x60bb]
; 08D99: 8b0ebd60
    mov cx, word [0x60bd]
; 08D9D: 8b16ea51
    mov dx, word [0x51ea]
; 08DA1: 8b1eec51
    mov bx, word [0x51ec]
; 08DA5: bef666
    mov si, 0x66f6
; 08DA8: 58
    pop ax
; 08DA9: f606f25140
    test byte [0x51f2], 0x40
; 08DAE: 7504
    jne short 0x8db4
; 08DB0: ff1e5c44
    call far [0x445c]
; 08DB4: c3
    ret
; 08DB5: 52
    push dx
; 08DB6: 57
    push di
; 08DB7: 1e
    push ds
; 08DB8: c536c760
    lds si, [0x60c7]
; 08DBC: 8cd0
    mov ax, ss
; 08DBE: 8ec0
    mov es, ax
; 08DC0: 03f1
    db 0x03, 0xF1    ; add si, cx [raw: NASM encoding differs]
; 08DC2: 03db
    db 0x03, 0xDB    ; add bx, bx [raw: NASM encoding differs]
; 08DC4: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 08DC6: f7e3
    mul bx
; 08DC8: 895606
    mov word [bp + 6], dx
; 08DCB: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 08DCD: 368b16bb60
    mov dx, word ss:[0x60bb]
; 08DD2: 3bda
    db 0x3B, 0xDA    ; cmp bx, dx [raw: NASM encoding differs]
; 08DD4: 730a
    jae short 0x8de0
; 08DD6: 8bca
    db 0x8B, 0xCA    ; mov cx, dx [raw: NASM encoding differs]
; 08DD8: 2bcb
    db 0x2B, 0xCB    ; sub cx, bx [raw: NASM encoding differs]
; 08DDA: d1e9
    shr cx, 1
; 08DDC: 03f9
    db 0x03, 0xF9    ; add di, cx [raw: NASM encoding differs]
; 08DDE: 8bd3
    db 0x8B, 0xD3    ; mov dx, bx [raw: NASM encoding differs]
; 08DE0: 8bca
    db 0x8B, 0xCA    ; mov cx, dx [raw: NASM encoding differs]
; 08DE2: d1e9
    shr cx, 1
; 08DE4: 2bc1
    db 0x2B, 0xC1    ; sub ax, cx [raw: NASM encoding differs]
; 08DE6: 7902
    jns short 0x8dea
; 08DE8: 03c3
    db 0x03, 0xC3    ; add ax, bx [raw: NASM encoding differs]
; 08DEA: 8bca
    db 0x8B, 0xCA    ; mov cx, dx [raw: NASM encoding differs]
; 08DEC: 2bd8
    db 0x2B, 0xD8    ; sub bx, ax [raw: NASM encoding differs]
; 08DEE: 2bcb
    db 0x2B, 0xCB    ; sub cx, bx [raw: NASM encoding differs]
; 08DF0: 7906
    jns short 0x8df8
; 08DF2: 03cb
    db 0x03, 0xCB    ; add cx, bx [raw: NASM encoding differs]
; 08DF4: 03f0
    db 0x03, 0xF0    ; add si, ax [raw: NASM encoding differs]
; 08DF6: eb0a
    jmp short 0x8e02
; 08DF8: 87d9
    db 0x87, 0xD9    ; xchg cx, bx [raw: NASM encoding differs]
; 08DFA: 56
    push si
; 08DFB: 03f0
    db 0x03, 0xF0    ; add si, ax [raw: NASM encoding differs]
; 08DFD: f3a4
    rep movsb
; 08DFF: 5e
    pop si
; 08E00: 87d9
    db 0x87, 0xD9    ; xchg cx, bx [raw: NASM encoding differs]
; 08E02: f3a4
    rep movsb
; 08E04: 1f
    pop ds
; 08E05: 5f
    pop di
; 08E06: 5a
    pop dx
; 08E07: 81c7c800
    add di, 0xc8
; 08E0B: c3
    ret
    db 0xC6, 0x06, 0xCB, 0x60, 0x00, 0xE8, 0x1B, 0x00, 0xC7, 0x06, 0xD7, 0x60, 0x00, 0x00, 0xE8, 0x46    ; 08E0C:
    db 0x00, 0xE8, 0x4D, 0x88, 0xE8, 0xFA, 0x00, 0xE8, 0x38, 0x17, 0xBE, 0xB1, 0x35, 0xE8, 0xAE, 0x16    ; 08E1C:
    db 0xE9, 0x9F, 0xF7    ; 08E2C:

; 08E2F: e8b507
    call 0x95e7
; 08E32: 8e06f05f
    mov es, word [0x5ff0]
; 08E36: be4014
    mov si, 0x1440
; 08E39: b0f1
    mov al, 0xf1
; 08E3B: ff1e2c44
    call far [0x442c]
; 08E3F: b80100
    mov ax, 1
; 08E42: e86208
    call 0x96a7
; 08E45: ba5b00
    mov dx, 0x5b
; 08E48: bb1400
    mov bx, 0x14
; 08E4B: b80200
    mov ax, 2
; 08E4E: e84309
    call 0x9794
; 08E51: beec3a
    mov si, 0x3aec
; 08E54: e8be19
    call 0xa815
; 08E57: bee43a
    mov si, 0x3ae4
; 08E5A: bf535e
    mov di, 0x5e53
; 08E5D: e82bc4
    call 0x528b
; 08E60: e9f000
    jmp near 0x8f53
; 08E63: e834c4
    call 0x529a
; 08E66: b80100
    mov ax, 1
; 08E69: e83b08
    call 0x96a7
; 08E6C: 8b16d760
    mov dx, word [0x60d7]
; 08E70: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 08E72: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 08E74: e8ee09
    call 0x9865
; 08E77: 81ead600
    sub dx, 0xd6
; 08E7B: f7da
    neg dx
; 08E7D: b80100
    mov ax, 1
; 08E80: e8ea09
    call 0x986d
; 08E83: bee43a
    mov si, 0x3ae4
; 08E86: bf535e
    mov di, 0x5e53
; 08E89: e9ffc3
    jmp near 0x528b
; 08E8C: 1e
    push ds
; 08E8D: 07
    pop es
; 08E8E: bff666
    mov di, 0x66f6
; 08E91: be3e00
    mov si, 0x3e
; 08E94: e87e2d
    call 0xbc15
; 08E97: 8b163020
    mov dx, word [0x2030]
; 08E9B: 8b1e3220
    mov bx, word [0x2032]
; 08E9F: e8af01
    call 0x9051
; 08EA2: b80100
    mov ax, 1
; 08EA5: e8ff07
    call 0x96a7
; 08EA8: e98e07
    jmp near 0x9639
; 08EAB: e81e12
    call 0xa0cc
; 08EAE: e862c3
    call 0x5213
; 08EB1: e8d8ff
    call 0x8e8c
; 08EB4: 32c0
    db 0x32, 0xC0    ; xor al, al [raw: NASM encoding differs]
; 08EB6: baffff
    mov dx, 0xffff
; 08EB9: bd0c8c
    mov bp, 0x8c0c
; 08EBC: e88e07
    call 0x964d
; 08EBF: b8f23b
    mov ax, 0x3bf2
; 08EC2: e82718
    call 0xa6ec
; 08EC5: e8dd87
    call 0x16a5
; 08EC8: be8a8d
    mov si, 0x8d8a
; 08ECB: bd0100
    mov bp, 1
; 08ECE: e9bf18
    jmp near 0xa790
; 08ED1: e85bff
    call 0x8e2f
; 08ED4: e8bd04
    call 0x9394
; 08ED7: bdb791
    mov bp, 0x91b7
; 08EDA: e81c07
    call 0x95f9
; 08EDD: e8ed0a
    call 0x99cd
; 08EE0: e8bf0a
    call 0x99a2
; 08EE3: e87dff
    call 0x8e63
; 08EE6: e84d0b
    call 0x9a36
; 08EE9: 832ed76010
    sub word [0x60d7], 0x10
; 08EEE: 833ed76096
    cmp word [0x60d7], -0x6a
; 08EF3: 7feb
    jg short 0x8ee0
; 08EF5: c3
    ret
; 08EF6: e81e00
    call 0x8f17
; 08EF9: e8f406
    call 0x95f0
; 08EFC: 8306d76010
    add word [0x60d7], 0x10
; 08F01: e85fff
    call 0x8e63
; 08F04: 833ed76000
    cmp word [0x60d7], 0
; 08F09: 75f1
    jne short 0x8efc
; 08F0B: e8d906
    call 0x95e7
; 08F0E: e952ff
    jmp near 0x8e63
f_017E_8D11:
; 08F11: be8a8d
    mov si, 0x8d8a
; 08F14: e8b318
    call 0xa7ca
; 08F17: beee91
    mov si, 0x91ee
; 08F1A: e9ad18
    jmp near 0xa7ca
; 08F1D: bd6537
    mov bp, 0x3765
; 08F20: b88400
    mov ax, 0x84
; 08F23: bb478d
    mov bx, 0x8d47
; 08F26: 803ecb6000
    cmp byte [0x60cb], 0
; 08F2B: 7404
    je short 0x8f31
; 08F2D: 40
    inc ax
; 08F2E: bb3d8d
    mov bx, 0x8d3d
; 08F31: 894606
    mov word [bp + 6], ax
; 08F34: 895e08
    mov word [bp + 8], bx
; 08F37: bbaaa4
    mov bx, 0xa4aa
; 08F3A: e90312
    jmp near 0xa140
; 08F3D: e8b6ff
    call 0x8ef6
; 08F40: c606cb6000
    mov byte [0x60cb], 0
; 08F45: eb07
    jmp short 0x8f4e
; 08F47: e887ff
    call 0x8ed1
; 08F4A: fe0ecb60
    dec byte [0x60cb]
; 08F4E: e81600
    call 0x8f67
; 08F51: ebca
    jmp short 0x8f1d
; 08F53: bdde63
    mov bp, 0x63de
; 08F56: 8e06ec5f
    mov es, word [0x5fec]
; 08F5A: a0cb60
    mov al, byte [0x60cb]
; 08F5D: c536c760
    lds si, [0x60c7]
; 08F61: 36ff1e6044
    call far ss:[0x4460]
; 08F66: c3
    ret
; 08F67: e8e9ff
    call 0x8f53
; 08F6A: e86101
    call 0x90ce
; 08F6D: 53
    push bx
; 08F6E: 52
    push dx
; 08F6F: be535e
    mov si, 0x5e53
; 08F72: e86d19
    call 0xa8e2
; 08F75: e8ce0a
    call 0x9a46
; 08F78: 5a
    pop dx
; 08F79: 5b
    pop bx
; 08F7A: 0bd2
    db 0x0B, 0xD2    ; or dx, dx [raw: NASM encoding differs]
; 08F7C: 7403
    je short 0x8f81
; 08F7E: e86702
    call 0x91e8
; 08F81: e85119
    call 0xa8d5
; 08F84: b80100
    mov ax, 1
; 08F87: eb33
    jmp short 0x8fbc
; 08F89: 90
    nop
; 08F8A: 8e06ec5f
    mov es, word [0x5fec]
; 08F8E: ff1e6444
    call far [0x4464]
; 08F92: 72d6
    jb short 0x8f6a
; 08F94: c3
    ret
    db 0xD1, 0xE8, 0xB8, 0x08, 0x00, 0xEB, 0x05, 0xD1, 0xE8, 0xB8, 0xF8, 0xFF, 0x73, 0x18, 0xE8, 0x4B    ; 08F95:
    db 0x00, 0xEB, 0xBF, 0xD1, 0xE8, 0xB8, 0xE0, 0xFF, 0xEB, 0x05, 0xD1, 0xE8, 0xB8, 0x20, 0x00, 0x73    ; 08FA5:
    db 0x05, 0xE8, 0x03, 0x00, 0xEB, 0xAC, 0xC3    ; 08FB5:

; 08FBC: bee263
    mov si, 0x63e2
; 08FBF: 8b14
    mov dx, word [si]
; 08FC1: b98e01
    mov cx, 0x18e
; 08FC4: 03d0
    db 0x03, 0xD0    ; add dx, ax [raw: NASM encoding differs]
; 08FC6: 7902
    jns short 0x8fca
; 08FC8: 03d1
    db 0x03, 0xD1    ; add dx, cx [raw: NASM encoding differs]
; 08FCA: 3bd1
    db 0x3B, 0xD1    ; cmp dx, cx [raw: NASM encoding differs]
; 08FCC: 7802
    js short 0x8fd0
; 08FCE: 2bd1
    db 0x2B, 0xD1    ; sub dx, cx [raw: NASM encoding differs]
; 08FD0: 8914
    mov word [si], dx
; 08FD2: b80080
    mov ax, 0x8000
; 08FD5: b98e01
    mov cx, 0x18e
; 08FD8: f7f1
    div cx
; 08FDA: b96200
    mov cx, 0x62
; 08FDD: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 08FDF: 83c606
    add si, 6
; 08FE2: ad
    lodsw
; 08FE3: f7e3
    mul bx
; 08FE5: 03c0
    db 0x03, 0xC0    ; add ax, ax [raw: NASM encoding differs]
; 08FE7: 13d2
    db 0x13, 0xD2    ; adc dx, dx [raw: NASM encoding differs]
; 08FE9: 8914
    mov word [si], dx
; 08FEB: 894402
    mov word [si + 2], ax
; 08FEE: e2ef
    loop short 0x8fdf
; 08FF0: c3
    ret
; 08FF1: 0306043b
    add ax, word [0x3b04]
; 08FF5: b96200
    mov cx, 0x62
; 08FF8: 3bc1
    db 0x3B, 0xC1    ; cmp ax, cx [raw: NASM encoding differs]
; 08FFA: 7c02
    jl short 0x8ffe
; 08FFC: 8bc1
    db 0x8B, 0xC1    ; mov ax, cx [raw: NASM encoding differs]
; 08FFE: f7d9
    neg cx
