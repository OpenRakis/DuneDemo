; 04 tile - DUNEDEM.EXE file offsets 0x04000..0x04FFF
;
; Part of the byte-exact NASM reconstruction of dunedemo\DUNEDEM.EXE
; (SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,
; 66,404 bytes). Concatenated in asm-re\order.txt order; build.bat verifies
; the result is byte-identical to build\unpacked.exe.
;
; Tile contents: file 0x04000..0x04FFF
;   = code segment 017E offsets 0x3E00..0x4DFF
;   (1272 instruction lines, 61 db lines in the raw generated tile).
;
; Naming: function entries use the f_017E_<offset> convention from
; c-re\src\funcs.h; semantic renames are layered on as each function is
; understood. Offsets in comments are FILE offsets (the byte authority).
[bits 16]
org 0x4000

    db 0xF0, 0x3B    ; 04000: ".;"

; 04002: ebf0
    jmp short 0x3ff4
; 04004: 8f06f05f
    pop word [0x5ff0]
; 04008: e92d69
    jmp near 0xa938
; 0400B: 833e845300
    cmp word [0x5384], 0
; 04010: 7533
    jne short 0x4045
; 04012: c70684539b22
    mov word [0x5384], 0x229b
; 04018: e85c70
    call 0xb077
; 0401B: c70686535500
    mov word [0x5386], 0x55
; 04021: b90cf5
    mov cx, 0xf50c
; 04024: b82200
    mov ax, 0x22
; 04027: 803e835300
    cmp byte [0x5383], 0
; 0402C: 7404
    je short 0x4032
; 0402E: 0404
    add al, 4
; 04030: b55e
    mov ch, 0x5e
; 04032: a38853
    mov word [0x5388], ax
; 04035: 890e8a53
    mov word [0x538a], cx
; 04039: be603e
    mov si, 0x3e60
; 0403C: bd1800
    mov bp, 0x18
; 0403F: e84e67
    call 0xa790
; 04042: e84570
    call 0xb08a
; 04045: c3
    ret
; 04046: 833e845300
    cmp word [0x5384], 0
; 0404B: 7412
    je short 0x405f
; 0404D: c70684530000
    mov word [0x5384], 0
; 04053: e82170
    call 0xb077
; 04056: be603e
    mov si, 0x3e60
; 04059: e86e67
    call 0xa7ca
; 0405C: e82b70
    call 0xb08a
; 0405F: c3
    ret
    db 0x8B, 0x36, 0x84, 0x53, 0x8A, 0x04, 0x0A, 0xC0, 0x78, 0x42, 0xFF, 0x06, 0x84, 0x53, 0xBE, 0x7C    ; 04060:
    db 0x14, 0xE8, 0x6E, 0x68, 0xFF, 0x36, 0xF0, 0x5F, 0xE8, 0x75, 0x55, 0x8B, 0x16, 0x86, 0x53, 0x8B    ; 04070:
    db 0x1E, 0x88, 0x53, 0xE8, 0xD6, 0x5D, 0x8B, 0x0E, 0x8A, 0x53, 0x89, 0x0E, 0xFA, 0x5F, 0xE8, 0xF2    ; 04080:
    db 0x5D, 0x50, 0xE8, 0xA4, 0x5E, 0xE8, 0xD5, 0x5D, 0x89, 0x16, 0x86, 0x53, 0x89, 0x1E, 0x88, 0x53    ; 04090:
    db 0x58, 0x8F, 0x06, 0xF0, 0x5F, 0xE8, 0x2D, 0x68, 0x3C, 0x20, 0x74, 0xB4, 0xC3    ; 040A0: "X..._.-h< t.."

; 040AD: e82a02
    call 0x42da
; 040B0: a0d211
    mov al, byte [0x11d2]
; 040B3: 50
    push ax
; 040B4: d0e8
    shr al, 1
; 040B6: d0e8
    shr al, 1
; 040B8: 0806d211
    or byte [0x11d2], al
; 040BC: e83c60
    call 0xa0fb
; 040BF: 58
    pop ax
; 040C0: a803
    test al, 3
; 040C2: 7553
    jne short 0x4117
; 040C4: c70611530000
    mov word [0x5311], 0
; 040CA: 50
    push ax
; 040CB: e8b4f3
    call 0x3482
; 040CE: 58
    pop ax
; 040CF: 8a1ed011
    mov bl, byte [0x11d0]
; 040D3: 53
    push bx
; 040D4: e84600
    call 0x411d
; 040D7: 58
    pop ax
; 040D8: a2d011
    mov byte [0x11d0], al
; 040DB: c6060600ff
    mov byte [6], 0xff
; 040E0: c606c11f48
    mov byte [0x1fc1], 0x48
; 040E5: e8c003
    call 0x44a8
; 040E8: c706be100000
    mov word [0x10be], 0
; 040EE: c606105300
    mov byte [0x5310], 0
; 040F3: 803ef25100
    cmp byte [0x51f2], 0
; 040F8: 7803
    js short 0x40fd
; 040FA: e815e2
    call 0x2312
; 040FD: bd1000
    mov bp, 0x10
; 04100: be2042
    mov si, 0x4220
; 04103: e88a66
    call 0xa790
; 04106: a0d211
    mov al, byte [0x11d2]
; 04109: 2403
    and al, 3
; 0410B: fec8
    dec al
; 0410D: 7508
    jne short 0x4117
; 0410F: 8b3ec010
    mov di, word [0x10c0]
; 04113: fe4d16
    dec byte [di + 0x16]
; 04116: c3
    ret
; 04117: e8b6e2
    call 0x23d0
; 0411A: e91c55
    jmp near 0x9639
; 0411D: 803ef25100
    cmp byte [0x51f2], 0
; 04122: 7822
    js short 0x4146
; 04124: 3c04
    cmp al, 4
; 04126: 7448
    je short 0x4170
; 04128: b050
    mov al, 0x50
; 0412A: e854d3
    call 0x1481
; 0412D: e893d5
    call 0x16c3
; 04130: e8db00
    call 0x420e
; 04133: c606773901
    mov byte [0x3977], 1
; 04138: e8fb58
    call 0x9a36
; 0413B: e81c01
    call 0x425a
; 0413E: c606773900
    mov byte [0x3977], 0
; 04143: e804d2
    call 0x134a
; 04146: c3
    ret
; 04147: c6067c5300
    mov byte [0x537c], 0
; 0414C: c6067b53ff
    mov byte [0x537b], 0xff
; 04151: e89354
    call 0x95e7
; 04154: e83b11
    call 0x5292
; 04157: e89fea
    call 0x2bf9
; 0415A: e8dc54
    call 0x9639
; 0415D: e81658
    call 0x9976
; 04160: c6067b531f
    mov byte [0x537b], 0x1f
; 04165: b1ff
    mov cl, 0xff
; 04167: e82b00
    call 0x4195
; 0416A: c6067b5300
    mov byte [0x537b], 0
; 0416F: c3
    ret
; 04170: 32c0
    db 0x32, 0xC0    ; xor al, al [raw: NASM encoding differs]
; 04172: 86067c53
    xchg byte [0x537c], al
; 04176: d0e0
    shl al, 1
; 04178: 73f5
    jae short 0x416f
; 0417A: e846d5
    call 0x16c3
; 0417D: c6067b53ff
    mov byte [0x537b], 0xff
; 04182: e86254
    call 0x95e7
; 04185: e871ea
    call 0x2bf9
; 04188: e8eb57
    call 0x9976
f_017E_3F8B:
; 0418B: e80411
    call 0x5292
; 0418E: c6067b5300
    mov byte [0x537b], 0
; 04193: b101
    mov cl, 1
; 04195: ff36bf54
    push word [0x54bf]
; 04199: 51
    push cx
; 0419A: e80558
    call 0x99a2
; 0419D: b82a00
    mov ax, 0x2a
; 041A0: e80455
    call 0x96a7
; 041A3: e84154
    call 0x95e7
; 041A6: e8eeec
    call 0x2e97
; 041A9: a07b53
    mov al, byte [0x537b]
; 041AC: 2c0e
    sub al, 0xe
; 041AE: 7619
    jbe short 0x41c9
; 041B0: 59
    pop cx
; 041B1: 51
    push cx
; 041B2: 0ac9
    db 0x0A, 0xC9    ; or cl, cl [raw: NASM encoding differs]
; 041B4: b90500
    mov cx, 5
; 041B7: 7902
    jns short 0x41bb
; 041B9: f7d9
    neg cx
; 041BB: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 041BD: 2bd1
    db 0x2B, 0xD1    ; sub dx, cx [raw: NASM encoding differs]
; 041BF: fecc
    dec ah
; 041C1: 75fa
    jne short 0x41bd
; 041C3: f6e0
    mul al
; 041C5: d1f8
    sar ax, 1
; 041C7: 2bd8
    db 0x2B, 0xD8    ; sub bx, ax [raw: NASM encoding differs]
; 041C9: e8dfec
    call 0x2eab
; 041CC: e8c8ec
    call 0x2e97
; 041CF: 8a0ef452
    mov cl, byte [0x52f4]
; 041D3: 32ed
    db 0x32, 0xED    ; xor ch, ch [raw: NASM encoding differs]
; 041D5: e310
    jcxz short 0x41e7
; 041D7: a07b53
    mov al, byte [0x537b]
; 041DA: 50
    push ax
; 041DB: c6067b5300
    mov byte [0x537b], 0
; 041E0: e892ec
    call 0x2e75
; 041E3: 58
    pop ax
; 041E4: a27b53
    mov byte [0x537b], al
; 041E7: e84c58
    call 0x9a36
; 041EA: 803ee15100
    cmp byte [0x51e1], 0
; 041EF: 7403
    je short 0x41f4
; 041F1: e84deb
    call 0x2d41
; 041F4: 59
    pop cx
; 041F5: 5b
    pop bx
; 041F6: 000e7b53
    add byte [0x537b], cl
; 041FA: 803e7b5320
    cmp byte [0x537b], 0x20
; 041FF: 730c
    jae short 0x420d
; 04201: a1bf54
    mov ax, word [0x54bf]
; 04204: 2bc3
    db 0x2B, 0xC3    ; sub ax, bx [raw: NASM encoding differs]
; 04206: 3d1400
    db 0x3D, 0x14, 0x00    ; cmp ax, 0x14 [raw: NASM encoding differs]
; 04209: 72f6
    jb short 0x4201
; 0420B: eb88
    jmp short 0x4195
; 0420D: c3
    ret
; 0420E: c606a75400
    mov byte [0x54a7], 0
; 04213: e88dea
    call 0x2ca3
; 04216: b83700
    mov ax, 0x37
; 04219: e88b54
    call 0x96a7
; 0421C: b001
    mov al, 1
; 0421E: 8606a854
    xchg byte [0x54a8], al
; 04222: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 04224: 750a
    jne short 0x4230
; 04226: c43eee53
    les di, [0x53ee]
; 0422A: be4000
    mov si, 0x40
; 0422D: e8e579
    call 0xbc15
; 04230: b82d00
    mov ax, 0x2d
; 04233: e82355
    call 0x9759
; 04236: 83c602
    add si, 2
; 04239: 26ad
    db 0x26, 0xAD    ; lodsw [raw: NASM encoding differs]
; 0423B: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 0423D: bff666
    mov di, 0x66f6
; 04240: 893ea954
    mov word [0x54a9], di
; 04244: 1e
    push ds
; 04245: 1e
    push ds
; 04246: 06
    push es
; 04247: 1f
    pop ds
; 04248: 07
    pop es
; 04249: f3a4
    rep movsb
; 0424B: 1f
    pop ds
; 0424C: b82c00
    mov ax, 0x2c
; 0424F: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 04251: bb4a00
    mov bx, 0x4a
; 04254: e83d55
    call 0x9794
; 04257: e91c57
    jmp near 0x9976
f_017E_405A:
; 0425A: b83700
    mov ax, 0x37
; 0425D: e84754
    call 0x96a7
; 04260: bd7540
    mov bp, 0x4075
; 04263: b82100
    mov ax, 0x21
; 04266: e8376f
    call 0xb1a0
; 04269: fe06a754
    inc byte [0x54a7]
; 0426D: 803ea7542c
    cmp byte [0x54a7], 0x2c
; 04272: 72ec
    jb short 0x4260
; 04274: c3
    ret
f_017E_4075:
; 04275: 8b36a954
    mov si, word [0x54a9]
; 04279: 8306a95408
    add word [0x54a9], 8
; 0427E: 56
    push si
; 0427F: e82857
    call 0x99aa
; 04282: e81900
    call 0x429e
; 04285: a0a754
    mov al, byte [0x54a7]
; 04288: 3c16
    cmp al, 0x16
; 0428A: 720e
    jb short 0x429a
; 0428C: 3c18
    cmp al, 0x18
; 0428E: 7207
    jb short 0x4297
; 04290: 3c25
    cmp al, 0x25
; 04292: 7303
    jae short 0x4297
; 04294: e80700
    call 0x429e
; 04297: e80400
    call 0x429e
; 0429A: 5e
    pop si
; 0429B: e9ab57
    jmp near 0x9a49
f_017E_409E:
; 0429E: ff36d75f
    push word [0x5fd7]
; 042A2: ff36d95f
    push word [0x5fd9]
; 042A6: 8b36a954
    mov si, word [0x54a9]
; 042AA: ad
    lodsw
; 042AB: 3d2c00
    db 0x3D, 0x2C, 0x00    ; cmp ax, 0x2c [raw: NASM encoding differs]
; 042AE: 7213
    jb short 0x42c3
; 042B0: 50
    push ax
; 042B1: a1ee53
    mov ax, word [0x53ee]
; 042B4: 050200
    db 0x05, 0x02, 0x00    ; add ax, 2 [raw: NASM encoding differs]
; 042B7: a3d75f
    mov word [0x5fd7], ax
; 042BA: a1f053
    mov ax, word [0x53f0]
; 042BD: a3d95f
    mov word [0x5fd9], ax
; 042C0: 58
    pop ax
; 042C1: 2c2d
    sub al, 0x2d
; 042C3: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 042C5: ad
    lodsw
; 042C6: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 042C8: ad
    lodsw
; 042C9: 93
    xchg bx, ax
; 042CA: 8936a954
    mov word [0x54a9], si
; 042CE: e8c354
    call 0x9794
; 042D1: 8f06d95f
    pop word [0x5fd9]
; 042D5: 8f06d75f
    pop word [0x5fd7]
; 042D9: c3
    ret
; 042DA: e85209
    call 0x4c2f
; 042DD: 83fff0
    cmp di, -0x10
; 042E0: 7219
    jb short 0x42fb
; 042E2: fe0ed411
    dec byte [0x11d4]
; 042E6: e8e248
    call 0x8bcb
; 042E9: 8bcb
    db 0x8B, 0xCB    ; mov cx, bx [raw: NASM encoding differs]
; 042EB: 8bfa
    db 0x8B, 0xFA    ; mov di, dx [raw: NASM encoding differs]
; 042ED: e82ef1
    call 0x341e
; 042F0: e8a009
    call 0x4c93
; 042F3: 8b3ec010
    mov di, word [0x10c0]
; 042F7: b101
    mov cl, 1
; 042F9: eb05
    jmp short 0x4300
; 042FB: e88609
    call 0x4c84
; 042FE: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 04300: 893ece11
    mov word [0x11ce], di
; 04304: 880ed111
    mov byte [0x11d1], cl
; 04308: c606d01100
    mov byte [0x11d0], 0
; 0430D: e96909
    jmp near 0x4c79
; 04310: e8883b
    call 0x7e9b
; 04313: bd3938
    mov bp, 0x3839
; 04316: c6060f5301
    mov byte [0x530f], 1
; 0431B: e9f4f9
    jmp near 0x3d12
; 0431E: c706f1520000
    mov word [0x52f1], 0
; 04324: e8180f
    call 0x523f
; 04327: be5a14
    mov si, 0x145a
; 0432A: bfea51
    mov di, 0x51ea
; 0432D: e85b0f
    call 0x528b
; 04330: c706f4513641
    mov word [0x51f4], 0x4136
; 04336: e8ae52
    call 0x95e7
; 04339: e81f0f
    call 0x525b
; 0433C: e8460f
    call 0x5285
; 0433F: c606f25101
    mov byte [0x51f2], 1
; 04344: e85f49
    call 0x8ca6
; 04347: e85653
    call 0x96a0
; 0434A: e8fa10
    call 0x5447
; 0434D: 8b36ce11
    mov si, word [0x11ce]
; 04351: 0bf6
    db 0x0B, 0xF6    ; or si, si [raw: NASM encoding differs]
; 04353: 740d
    je short 0x4362
; 04355: e8cd14
    call 0x5825
; 04358: 7208
    jb short 0x4362
; 0435A: 4b
    dec bx
; 0435B: 4a
    dec dx
; 0435C: b82e00
    mov ax, 0x2e
; 0435F: e83254
    call 0x9794
; 04362: c606f25100
    mov byte [0x51f2], 0
; 04367: c3
    ret
; 04368: e8b3ff
    call 0x431e
; 0436B: eb0a
    jmp short 0x4377
; 0436D: 803ef25100
    cmp byte [0x51f2], 0
; 04372: 780f
    js short 0x4383
; 04374: e8bfff
    call 0x4336
; 04377: be6a14
    mov si, 0x146a
; 0437A: e86565
    call 0xa8e2
; 0437D: e8c956
    call 0x9a49
; 04380: eb63
    jmp short 0x43e5
; 04382: 90
    nop
; 04383: ff26f451
    jmp word [0x51f4]
; 04387: c6060f5300
    mov byte [0x530f], 0
; 0438C: 1e
    push ds
; 0438D: 07
    pop es
; 0438E: bf1353
    mov di, 0x5313
; 04391: b93200
    mov cx, 0x32
; 04394: b80008
    mov ax, 0x800
; 04397: f3ab
    rep stosw
; 04399: c3
    ret
; 0439A: 1e
    push ds
; 0439B: 07
    pop es
; 0439C: 8b3e7214
    mov di, word [0x1472]
; 043A0: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 043A2: ab
    stosw
; 043A3: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 043A5: ab
    stosw
; 043A6: 81ff7753
    cmp di, 0x5377
; 043AA: 7203
    jb short 0x43af
; 043AC: bf1353
    mov di, 0x5313
; 043AF: 893e7214
    mov word [0x1472], di
; 043B3: c3
    ret
; 043B4: 8b367214
    mov si, word [0x1472]
; 043B8: 81fe1353
    cmp si, 0x5313
; 043BC: 7503
    jne short 0x43c1
; 043BE: be7753
    mov si, 0x5377
; 043C1: 83ee04
    sub si, 4
; 043C4: ad
    lodsw
; 043C5: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 043C7: ad
    lodsw
; 043C8: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 043CA: fecc
    dec ah
; 043CC: 7916
    jns short 0x43e4
; 043CE: e86114
    call 0x5832
; 043D1: 7211
    jb short 0x43e4
; 043D3: 4b
    dec bx
; 043D4: 4a
    dec dx
; 043D5: e8c852
    call 0x96a0
; 043D8: b82f00
    mov ax, 0x2f
; 043DB: e81252
    call 0x95f0
; 043DE: e8b353
    call 0x9794
; 043E1: e80352
    call 0x95e7
; 043E4: c3
    ret
; 043E5: e8b852
    call 0x96a0
; 043E8: ff36f05f
    push word [0x5ff0]
; 043EC: e80152
    call 0x95f0
; 043EF: 8b367214
    mov si, word [0x1472]
; 043F3: ad
    lodsw
; 043F4: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 043F6: ad
    lodsw
; 043F7: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 043F9: fecc
    dec ah
; 043FB: 790f
    jns short 0x440c
; 043FD: 56
    push si
; 043FE: e83114
    call 0x5832
; 04401: 7208
    jb short 0x440b
; 04403: 4b
    dec bx
; 04404: 4a
    dec dx
; 04405: b82f00
    mov ax, 0x2f
; 04408: e88953
    call 0x9794
; 0440B: 5e
    pop si
; 0440C: 81fe7753
    cmp si, 0x5377
; 04410: 7203
    jb short 0x4415
; 04412: be1353
    mov si, 0x5313
; 04415: 3b367214
    cmp si, word [0x1472]
; 04419: 75d8
    jne short 0x43f3
; 0441B: 8f06f05f
    pop word [0x5ff0]
; 0441F: c3
    ret
    db 0xC6, 0x06, 0x0E, 0x53, 0xFF, 0xC3    ; 04420:

; 04426: c606d31100
    mov byte [0x11d3], 0
; 0442B: c3
    ret
    db 0xE8, 0x03, 0x00, 0xE9, 0x9E, 0xDF    ; 0442C:

f_017E_4232:
; 04432: c606d31101
    mov byte [0x11d3], 1
; 04437: c3
    ret
    db 0xE8, 0xA0, 0x04, 0xB4, 0xFC, 0xEB, 0x05, 0xE8, 0x6E, 0x04, 0xB4, 0x04, 0xD0, 0xE8, 0x73, 0x0A    ; 04438:
    db 0xC6, 0x06, 0xD1, 0x11, 0x01, 0x8A, 0xC4, 0xE8, 0x27, 0x08, 0xC3    ; 04448:

; 04453: c606c11f1e
    mov byte [0x1fc1], 0x1e
; 04458: b82400
    mov ax, 0x24
; 0445B: e84952
    call 0x96a7
; 0445E: c70616c40000
    mov word [0xc416], 0
; 04464: d10ed33a
    ror word [0x3ad3], 1
; 04468: 7306
    jae short 0x4470
; 0446A: c70616c40100
    mov word [0xc416], 1
; 04470: 833e16c400
    cmp word [0xc416], 0
; 04475: 7406
    je short 0x447d
; 04477: a1b71f
    mov ax, word [0x1fb7]
; 0447A: e8c003
    call 0x483d
; 0447D: e8b002
    call 0x4730
; 04480: e8b004
    call 0x4933
; 04483: b83900
    mov ax, 0x39
; 04486: e81e52
    call 0x96a7
; 04489: e81202
    call 0x469e
; 0448C: e8b102
    call 0x4740
; 0448F: c3
    ret
; 04490: a0d211
    mov al, byte [0x11d2]
; 04493: 2403
    and al, 3
; 04495: fec8
    dec al
; 04497: 75ba
    jne short 0x4453
; 04499: c70616c40100
    mov word [0xc416], 1
; 0449F: b82400
    mov ax, 0x24
; 044A2: e80252
    call 0x96a7
; 044A5: e97902
    jmp near 0x4721
; 044A8: ff061153
    inc word [0x5311]
; 044AC: f70611530f00
    test word [0x5311], 0xf
; 044B2: 7506
    jne short 0x44ba
; 044B4: b90100
    mov cx, 1
; 044B7: e89acf
    call 0x1454
; 044BA: e861ef
    call 0x341e
; 044BD: e8a608
    call 0x4d66
; 044C0: e8a0ef
    call 0x3463
; 044C3: 89160200
    mov word [2], dx
; 044C7: 891e0400
    mov word [4], bx
; 044CB: c3
    ret
    db 0xBE, 0x40, 0x14, 0x8B, 0xC2, 0x03, 0x06, 0xA3, 0x54, 0x3B, 0x14, 0x7D, 0x02, 0x8B, 0x14, 0x3B    ; 044CC:
    db 0x54, 0x04, 0x7E, 0x03, 0x8B, 0x54, 0x04, 0x89, 0x16, 0x89, 0x54, 0x3B, 0x04, 0x7D, 0x02, 0x8B    ; 044DC:
    db 0x04, 0x3B, 0x44, 0x04, 0x7E, 0x03, 0x8B, 0x44, 0x04, 0xA3, 0x8D, 0x54, 0x8B, 0xC3, 0x03, 0x06    ; 044EC:
    db 0xA5, 0x54, 0x3B, 0x5C, 0x02, 0x7D, 0x03, 0x8B, 0x5C, 0x02, 0x3B, 0x5C, 0x06, 0x7E, 0x03, 0x8B    ; 044FC: ".T;\.}..\.;\.~.."
    db 0x5C, 0x06, 0x89, 0x1E, 0x8B, 0x54, 0x3B, 0x44, 0x02, 0x7D, 0x03, 0x8B, 0x44, 0x02, 0x3B, 0x44    ; 0450C: "\....T;D.}..D.;D"
    db 0x06, 0x7E, 0x03, 0x8B, 0x44, 0x06, 0xA3, 0x8F, 0x54, 0xC3, 0xE8, 0xFA, 0x5C, 0x81, 0xFD, 0x59    ; 0451C:
    db 0x36, 0x74, 0x01, 0xC3, 0xBE, 0x89, 0x54, 0xE8, 0x74, 0x54, 0xA1, 0x87, 0x54, 0xE8, 0x6B, 0x51    ; 0452C: "6t....T.tT..T.kQ"
    db 0xA1, 0xA1, 0x54, 0x32, 0xE4, 0x03, 0x06, 0x9D, 0x54, 0xA3, 0xA1, 0x54, 0x8A, 0xC4, 0x98, 0x01    ; 0453C:
    db 0x06, 0x99, 0x54, 0xA1, 0x9F, 0x54, 0x32, 0xE4, 0x03, 0x06, 0x9B, 0x54, 0xA3, 0x9F, 0x54, 0x8A    ; 0454C:
    db 0xC4, 0x98, 0x01, 0x06, 0x97, 0x54, 0x8B, 0x16, 0x97, 0x54, 0x8B, 0x1E, 0x99, 0x54, 0xE8, 0x5F    ; 0455C:
    db 0xFF, 0x8B, 0x36, 0x93, 0x54, 0x36, 0x8E, 0x1E, 0xD9, 0x5F, 0x80, 0x3C, 0xFF, 0x75, 0x05, 0x36    ; 0456C:
    db 0x8B, 0x36, 0x91, 0x54, 0xAC, 0x32, 0xE4, 0x0A, 0xC0, 0x74, 0x0E, 0x3C, 0x01, 0x75, 0x03, 0x8A    ; 0457C:
    db 0xE0, 0xAC, 0x56, 0xE8, 0x18, 0x00, 0x5E, 0xEB, 0xEB, 0x8C, 0xD0, 0x8E, 0xD8, 0x89, 0x36, 0x93    ; 0458C:
    db 0x54, 0xBE, 0x89, 0x54, 0xE8, 0x3F, 0x63, 0xE8, 0xA3, 0x54, 0xE8, 0x2C, 0x63, 0xC3, 0x2D, 0x02    ; 0459C: "T..T.?c..T.,c.-."
    db 0x00, 0xD1, 0xE0, 0x8B, 0xE8, 0x36, 0x8B, 0x36, 0x95, 0x54, 0x3E, 0x03, 0x32, 0xAC, 0x0A, 0xC0    ; 045AC:
    db 0x74, 0x38, 0x32, 0xE4, 0x8B, 0xE8, 0xAC, 0x8B, 0xD0, 0xAC, 0x8B, 0xD8, 0x36, 0x03, 0x16, 0x97    ; 045BC:
    db 0x54, 0x36, 0x03, 0x1E, 0x99, 0x54, 0x56, 0x4D, 0x36, 0x8E, 0x06, 0xF0, 0x5F, 0x36, 0x8B, 0x36    ; 045CC: "T6...TVM6..._6.6"
    db 0xD7, 0x5F, 0xD1, 0xE5, 0x3E, 0x03, 0x32, 0xAD, 0x8B, 0xF8, 0xAD, 0x32, 0xE4, 0x8B, 0xC8, 0xBD    ; 045DC:
    db 0x89, 0x54, 0x36, 0xFF, 0x1E, 0x1C, 0x44, 0x5E, 0xEB, 0xC3, 0xC3, 0x1E, 0x50, 0x32, 0xE4, 0xA3    ; 045EC:
    db 0x87, 0x54, 0x89, 0x16, 0x97, 0x54, 0x89, 0x1E, 0x99, 0x54, 0x89, 0x2E, 0x9B, 0x54, 0x89, 0x0E    ; 045FC:
    db 0x9D, 0x54, 0xC7, 0x06, 0x9F, 0x54, 0x00, 0x00, 0xC7, 0x06, 0xA1, 0x54, 0x00, 0x00, 0xE8, 0x8A    ; 0460C:
    db 0x50, 0x1E, 0x07, 0xC5, 0x36, 0xD7, 0x5F, 0x8B, 0x1C, 0x03, 0x70, 0xFE, 0xBF, 0x89, 0x54, 0x83    ; 0461C:
    db 0xC6, 0x04, 0xAD, 0x8B, 0xD0, 0xAD, 0x8B, 0xD8, 0xAD, 0x2B, 0xC2, 0x36, 0xA3, 0xA3, 0x54, 0xAD    ; 0462C:
    db 0x2B, 0xC3, 0x36, 0xA3, 0xA5, 0x54, 0x8B, 0xC6, 0x05, 0x02, 0x00, 0x36, 0xA3, 0x95, 0x54, 0x03    ; 0463C:
    db 0x34, 0x58, 0x8A, 0xC4, 0x32, 0xE4, 0xD1, 0xE0, 0x8B, 0xE8, 0x3E, 0x03, 0x32, 0x36, 0x89, 0x36    ; 0464C:
    db 0x91, 0x54, 0x36, 0x89, 0x36, 0x93, 0x54, 0x1F, 0xC3    ; 0465C: ".T6.6.T.."

f_017E_4465:
; 04665: be2643
    mov si, 0x4326
; 04668: e95f61
    jmp near 0xa7ca
f_017E_446B:
; 0466B: c3
    ret
    db 0x8B, 0x3E, 0xC0, 0x10, 0x8B, 0x55, 0x02, 0x8B, 0x5D, 0x04, 0xB7, 0x01, 0x3B, 0x16, 0x02, 0x00    ; 0466C:
    db 0x75, 0x1F, 0x3B, 0x1E, 0x04, 0x00, 0x75, 0x19, 0xB8, 0x31, 0x00, 0xBA, 0x05, 0x00, 0xBB, 0x29    ; 0467C:
    db 0x00, 0x33, 0xED, 0x33, 0xC9, 0xE8, 0x63, 0xFF, 0xBE, 0x26, 0x43, 0xBD, 0x10, 0x00, 0xE8, 0xF3    ; 0468C:
    db 0x60, 0xC3    ; 0469C: "`."

; 0469E: 8b3614c4
    mov si, word [0xc414]
; 046A2: 2e803cff
    cmp byte cs:[si], 0xff
; 046A6: 750c
    jne short 0x46b4
; 046A8: 2e8b362034
    mov si, word cs:[0x3420]
; 046AD: 2e0334
    add si, word cs:[si]
; 046B0: 893614c4
    mov word [0xc414], si
; 046B4: 0e
    push cs
; 046B5: 1f
    pop ds
; 046B6: ac
    lodsb
; 046B7: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 046B9: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 046BB: 740e
    je short 0x46cb
; 046BD: 3c01
    cmp al, 1
; 046BF: 7503
    jne short 0x46c4
; 046C1: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 046C3: ac
    lodsb
; 046C4: 56
    push si
; 046C5: e80c00
    call 0x46d4
; 046C8: 5e
    pop si
; 046C9: ebeb
    jmp short 0x46b6
; 046CB: 8cd0
    mov ax, ss
; 046CD: 8ed8
    mov ds, ax
; 046CF: 893614c4
    mov word [0xc414], si
; 046D3: c3
    ret
; 046D4: 2d0200
    db 0x2D, 0x02, 0x00    ; sub ax, 2 [raw: NASM encoding differs]
; 046D7: d1e0
    shl ax, 1
; 046D9: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 046DB: be2234
    mov si, 0x3422
; 046DE: 2e0332
    add si, word cs:[bp + si]
; 046E1: ac
    lodsb
; 046E2: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 046E4: 743a
    je short 0x4720
; 046E6: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 046E8: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 046EA: ac
    lodsb
; 046EB: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 046ED: ac
    lodsb
; 046EE: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 046F0: 3603160cc4
    add dx, word ss:[0xc40c]
; 046F5: 36031e0ec4
    add bx, word ss:[0xc40e]
; 046FA: 56
    push si
; 046FB: 1e
    push ds
; 046FC: 4d
    dec bp
; 046FD: 368e06f05f
    mov es, word ss:[0x5ff0]
; 04702: 36c536d75f
    lds si, ss:[0x5fd7]
; 04707: d1e5
    shl bp, 1
; 04709: 3e0332
    add si, word ds:[bp + si]
; 0470C: ad
    lodsw
; 0470D: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 0470F: ad
    lodsw
; 04710: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 04712: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 04714: bd0cc4
    mov bp, 0xc40c
; 04717: 36ff1e1c44
    call far ss:[0x441c]
; 0471C: 1f
    pop ds
; 0471D: 5e
    pop si
; 0471E: ebc1
    jmp short 0x46e1
; 04720: c3
    ret
; 04721: a1b71f
    mov ax, word [0x1fb7]
; 04724: e81601
    call 0x483d
; 04727: e80600
    call 0x4730
; 0472A: e80602
    call 0x4933
; 0472D: eb11
    jmp short 0x4740
; 0472F: 90
    nop
f_017E_4530:
; 04730: 1e
    push ds
; 04731: 8e06ec5f
    mov es, word [0x5fec]
; 04735: 8e1ef45f
    mov ds, word [0x5ff4]
; 04739: 36ff1e4844
    call far ss:[0x4448]
; 0473E: 1f
    pop ds
; 0473F: c3
    ret
; 04740: a10160
    mov ax, word [0x6001]
; 04743: 3d9800
    cmp ax, 0x98
; 04746: 7308
    jae short 0x4750
; 04748: 3d3000
    db 0x3D, 0x30, 0x00    ; cmp ax, 0x30 [raw: NASM encoding differs]
; 0474B: 7203
    jb short 0x4750
; 0474D: e8d061
    call 0xa920
; 04750: e81acf
    call 0x166d
f_017E_4553:
; 04753: 1e
    push ds
; 04754: 8e06ee5f
    mov es, word [0x5fee]
; 04758: 8e1eec5f
    mov ds, word [0x5fec]
; 0475C: 36ff1e4c44
    call far ss:[0x444c]
; 04761: 1f
    pop ds
; 04762: c3
    ret
f_017E_4563:
; 04763: bf5b18
    mov di, 0x185b
; 04766: 893ec21f
    mov word [0x1fc2], di
; 0476A: b98403
    mov cx, 0x384
; 0476D: 1e
    push ds
; 0476E: 07
    pop es
; 0476F: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 04771: f3ab
    rep stosw
; 04773: a2c81f
    mov byte [0x1fc8], al
; 04776: a3c61f
    mov word [0x1fc6], ax
; 04779: a3c41f
    mov word [0x1fc4], ax
; 0477C: e89fec
    call 0x341e
; 0477F: 803ec11f14
    cmp byte [0x1fc1], 0x14
; 04784: 7423
    je short 0x47a9
; 04786: b90100
    mov cx, 1
; 04789: b80500
    mov ax, 5
; 0478C: ff36d511
    push word [0x11d5]
; 04790: 50
    push ax
; 04791: 51
    push cx
; 04792: 52
    push dx
; 04793: 53
    push bx
; 04794: e88700
    call 0x481e
; 04797: 5b
    pop bx
; 04798: 5a
    pop dx
; 04799: e8ca05
    call 0x4d66
; 0479C: 59
    pop cx
; 0479D: 58
    pop ax
; 0479E: 83c108
    add cx, 8
; 047A1: 48
    dec ax
; 047A2: 75ec
    jne short 0x4790
; 047A4: 8f06d511
    pop word [0x11d5]
; 047A8: c3
    ret
; 047A9: a10400
    mov ax, word [4]
; 047AC: 33c2
    db 0x33, 0xC2    ; xor ax, dx [raw: NASM encoding differs]
; 047AE: a3b91f
    mov word [0x1fb9], ax
; 047B1: e85043
    call 0x8b04
; 047B4: 50
    push ax
; 047B5: e8f302
    call 0x4aab
; 047B8: 33ed
    db 0x33, 0xED    ; xor bp, bp [raw: NASM encoding differs]
; 047BA: 58
    pop ax
; 047BB: a840
    test al, 0x40
; 047BD: 742d
    je short 0x47ec
; 047BF: e878ec
    call 0x343a
; 047C2: 7528
    jne short 0x47ec
; 047C4: 8b4402
    mov ax, word [si + 2]
; 047C7: 2bc2
    db 0x2B, 0xC2    ; sub ax, dx [raw: NASM encoding differs]
; 047C9: 050400
    db 0x05, 0x04, 0x00    ; add ax, 4 [raw: NASM encoding differs]
; 047CC: 3d0800
    db 0x3D, 0x08, 0x00    ; cmp ax, 8 [raw: NASM encoding differs]
; 047CF: 731b
    jae short 0x47ec
; 047D1: 86c4
    db 0x86, 0xC4    ; xchg ah, al [raw: NASM encoding differs]
; 047D3: 80ec04
    sub ah, 4
; 047D6: d1e0
    shl ax, 1
; 047D8: a3c61f
    mov word [0x1fc6], ax
; 047DB: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 047DD: e8cf0c
    call 0x54af
; 047E0: bb0920
    mov bx, 0x2009
; 047E3: d7
    xlatb
; 047E4: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 047E6: c7062e20ba48
    mov word [0x202e], 0x48ba
; 047EC: b80100
    mov ax, 1
; 047EF: 8b1e0400
    mov bx, word [4]
; 047F3: 80fb80
    cmp bl, 0x80
; 047F6: 7502
    jne short 0x47fa
; 047F8: 33ed
    db 0x33, 0xED    ; xor bp, bp [raw: NASM encoding differs]
; 047FA: 53
    push bx
; 047FB: 55
    push bp
; 047FC: 331e0200
    xor bx, word [2]
; 04800: 81c30103
    add bx, 0x301
; 04804: 891eb91f
    mov word [0x1fb9], bx
; 04808: e83200
    call 0x483d
; 0480B: 5d
    pop bp
; 0480C: 5b
    pop bx
; 0480D: 40
    inc ax
; 0480E: fecf
    dec bh
; 04810: 7506
    jne short 0x4818
; 04812: 892ec41f
    mov word [0x1fc4], bp
; 04816: 33ed
    db 0x33, 0xED    ; xor bp, bp [raw: NASM encoding differs]
; 04818: 3d1e00
    db 0x3D, 0x1E, 0x00    ; cmp ax, 0x1e [raw: NASM encoding differs]
; 0481B: 72dd
    jb short 0x47fa
; 0481D: c3
    ret
f_017E_461E:
; 0481E: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 04820: 33c2
    db 0x33, 0xC2    ; xor ax, dx [raw: NASM encoding differs]
; 04822: a3b91f
    mov word [0x1fb9], ax
; 04825: 51
    push cx
; 04826: e8db42
    call 0x8b04
; 04829: e87f02
    call 0x4aab
; 0482C: e83aed
    call 0x3569
; 0482F: 59
    pop cx
; 04830: 8bc1
    db 0x8B, 0xC1    ; mov ax, cx [raw: NASM encoding differs]
; 04832: ba0800
    mov dx, 8
; 04835: e80500
    call 0x483d
; 04838: 40
    inc ax
; 04839: 4a
    dec dx
; 0483A: 75f9
    jne short 0x4835
; 0483C: c3
    ret
f_017E_463D:
; 0483D: b90400
    mov cx, 4
; 04840: 1e
    push ds
; 04841: 07
    pop es
; 04842: 8b3ec21f
    mov di, word [0x1fc2]
; 04846: 50
    push ax
; 04847: e87002
    call 0x4aba
; 0484A: a1b91f
    mov ax, word [0x1fb9]
; 0484D: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 0484F: 253800
    db 0x25, 0x38, 0x00    ; and ax, 0x38 [raw: NASM encoding differs]
; 04852: bec91f
    mov si, 0x1fc9
; 04855: 03f0
    db 0x03, 0xF0    ; add si, ax [raw: NASM encoding differs]
; 04857: 58
    pop ax
; 04858: 50
    push ax
; 04859: ab
    stosw
; 0485A: a5
    movsw
; 0485B: 83f902
    cmp cx, 2
; 0485E: 7518
    jne short 0x4878
; 04860: a1c41f
    mov ax, word [0x1fc4]
; 04863: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 04865: 7411
    je short 0x4878
; 04867: c706c41f0000
    mov word [0x1fc4], 0
; 0486D: 50
    push ax
; 0486E: a1c61f
    mov ax, word [0x1fc6]
; 04871: 268945fe
    mov word es:[di - 2], ax
; 04875: 58
    pop ax
; 04876: eb04
    jmp short 0x487c
; 04878: ff162e20
    call word [0x202e]
; 0487C: ab
    stosw
; 0487D: eb1f
    jmp short 0x489e
; 0487F: 8b45fa
    mov ax, word [di - 6]
; 04882: 8b5dfc
    mov bx, word [di - 4]
; 04885: 81ff631f
    cmp di, 0x1f63
; 04889: 7504
    jne short 0x488f
; 0488B: 8d3e5b18
    lea di, [0x185b]
; 0488F: ab
    stosw
; 04890: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 04892: f7d8
    neg ax
; 04894: ab
    stosw
; 04895: a0b91f
    mov al, byte [0x1fb9]
; 04898: 250300
    db 0x25, 0x03, 0x00    ; and ax, 3 [raw: NASM encoding differs]
; 0489B: 040c
    add al, 0xc
; 0489D: ab
    stosw
; 0489E: 81ff631f
    cmp di, 0x1f63
; 048A2: 7504
    jne short 0x48a8
; 048A4: 8d3e5b18
    lea di, [0x185b]
; 048A8: 58
    pop ax
; 048A9: e2ad
    loop short 0x4858
; 048AB: 893ec21f
    mov word [0x1fc2], di
; 048AF: c3
    ret
    db 0x50, 0xBE, 0x5B, 0x18, 0xB9, 0x2C, 0x01, 0x8B, 0x1C, 0x0B, 0xDB, 0x74, 0x17, 0x8B, 0xC3, 0xD1    ; 048B0:
    db 0xE0, 0xD1, 0xE0, 0x8B, 0x5C, 0x02, 0x2B, 0xD8, 0x81, 0xFB, 0xEC, 0xFA, 0x7F, 0x03, 0xBB, 0x14    ; 048C0:
    db 0x05, 0x89, 0x5C, 0x02, 0x83, 0xC6, 0x06, 0xE2, 0xDE, 0x58, 0xC3, 0x50, 0xBE, 0x5B, 0x18, 0xB9    ; 048D0:
    db 0x2C, 0x01, 0x8B, 0x1C, 0x0B, 0xDB, 0x74, 0x17, 0x8B, 0xC3, 0xD1, 0xE0, 0xD1, 0xE0, 0x8B, 0x5C    ; 048E0:
    db 0x02, 0x03, 0xD8, 0x81, 0xFB, 0x14, 0x05, 0x7E, 0x03, 0xBB, 0xEC, 0xFA, 0x89, 0x5C, 0x02, 0x83    ; 048F0:
    db 0xC6, 0x06, 0xE2, 0xDE, 0x58, 0xC3    ; 04900:

f_017E_4706:
; 04906: bf651f
    mov di, 0x1f65
; 04909: 1e
    push ds
; 0490A: 07
    pop es
; 0490B: b90100
    mov cx, 1
; 0490E: 8bc1
    db 0x8B, 0xC1    ; mov ax, cx [raw: NASM encoding differs]
; 04910: 8b1ebb1f
    mov bx, word [0x1fbb]
; 04914: f7e3
    mul bx
; 04916: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 04918: a1bf1f
    mov ax, word [0x1fbf]
; 0491B: f7f3
    div bx
; 0491D: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 0491F: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 04921: f7f3
    div bx
; 04923: 8ad4
    db 0x8A, 0xD4    ; mov dl, ah [raw: NASM encoding differs]
; 04925: 8bc5
    db 0x8B, 0xC5    ; mov ax, bp [raw: NASM encoding differs]
; 04927: 8af0
    db 0x8A, 0xF0    ; mov dh, al [raw: NASM encoding differs]
; 04929: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 0492B: ab
    stosw
; 0492C: 41
    inc cx
; 0492D: 83f929
    cmp cx, 0x29
; 04930: 75dc
    jne short 0x490e
; 04932: c3
    ret
f_017E_4733:
; 04933: 8b36c21f
    mov si, word [0x1fc2]
; 04937: 83ee06
    sub si, 6
; 0493A: 81fe5b18
    cmp si, 0x185b
; 0493E: 7303
    jae short 0x4943
; 04940: be5d1f
    mov si, 0x1f5d
; 04943: b92c01
    mov cx, 0x12c
; 04946: 8b04
    mov ax, word [si]
; 04948: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 0494A: 743f
    je short 0x498b
; 0494C: bb631f
    mov bx, 0x1f63
; 0494F: d1e0
    shl ax, 1
; 04951: 03d8
    db 0x03, 0xD8    ; add bx, ax [raw: NASM encoding differs]
; 04953: 8b2f
    mov bp, word [bx]
; 04955: 8a26c11f
    mov ah, byte [0x1fc1]
; 04959: 32c0
    db 0x32, 0xC0    ; xor al, al [raw: NASM encoding differs]
; 0495B: f7e5
    mul bp
; 0495D: 0316bd1f
    add dx, word [0x1fbd]
; 04961: 52
    push dx
; 04962: 8b4402
    mov ax, word [si + 2]
; 04965: f7ed
    imul bp
; 04967: bb0001
    mov bx, 0x100
; 0496A: f7fb
    idiv bx
; 0496C: 05a000
    add ax, 0xa0
; 0496F: 50
    push ax
; 04970: ba0100
    mov dx, 1
; 04973: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 04975: f7f5
    div bp
; 04977: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 04979: 5a
    pop dx
; 0497A: 5b
    pop bx
; 0497B: 8b4404
    mov ax, word [si + 4]
; 0497E: 51
    push cx
; 0497F: 56
    push si
; 04980: e81a00
    call 0x499d
; 04983: 5e
    pop si
; 04984: 59
    pop cx
; 04985: 36a116c4
    mov ax, word ss:[0xc416]
; 04989: 2904
    sub word [si], ax
; 0498B: 83ee06
    sub si, 6
; 0498E: 81fe5b18
    cmp si, 0x185b
; 04992: 7303
    jae short 0x4997
; 04994: be5d1f
    mov si, 0x1f5d
; 04997: e2ad
    loop short 0x4946
; 04999: c3
    ret
; 0499A: 1f
    pop ds
; 0499B: f9
    stc
; 0499C: c3
    ret
f_017E_479D:
; 0499D: 3d1000
    db 0x3D, 0x10, 0x00    ; cmp ax, 0x10 [raw: NASM encoding differs]
; 049A0: 7212
    jb short 0x49b4
; 049A2: 36803ec11f14
    cmp byte ss:[0x1fc1], 0x14
; 049A8: 750a
    jne short 0x49b4
; 049AA: 81fd0001
    cmp bp, 0x100
; 049AE: 7604
    jbe short 0x49b4
; 049B0: 81ed0001
    sub bp, 0x100
; 049B4: 1e
    push ds
; 049B5: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 049B7: 55
    push bp
; 049B8: c536d75f
    lds si, [0x5fd7]
; 049BC: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 049BE: 81e5ff01
    and bp, 0x1ff
; 049C2: d1e5
    shl bp, 1
; 049C4: 3e0332
    add si, word ds:[bp + si]
; 049C7: 5d
    pop bp
; 049C8: ad
    lodsw
; 049C9: 050300
    db 0x05, 0x03, 0x00    ; add ax, 3 [raw: NASM encoding differs]
; 049CC: 25fc01
    and ax, 0x1fc
; 049CF: 52
    push dx
; 049D0: 86e0
    db 0x86, 0xE0    ; xchg al, ah [raw: NASM encoding differs]
; 049D2: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 049D4: f7f5
    div bp
; 049D6: 36a35718
    mov word ss:[0x1857], ax
; 049DA: 5a
    pop dx
; 049DB: 33ff
    db 0x33, 0xFF    ; xor di, di [raw: NASM encoding differs]
; 049DD: 0bd2
    db 0x0B, 0xD2    ; or dx, dx [raw: NASM encoding differs]
; 049DF: 791d
    jns short 0x49fe
; 049E1: 8bfa
    db 0x8B, 0xFA    ; mov di, dx [raw: NASM encoding differs]
; 049E3: 03d0
    db 0x03, 0xD0    ; add dx, ax [raw: NASM encoding differs]
; 049E5: 7eb3
    jle short 0x499a
; 049E7: 3689165718
    mov word ss:[0x1857], dx
; 049EC: 8bc7
    db 0x8B, 0xC7    ; mov ax, di [raw: NASM encoding differs]
; 049EE: f7d8
    neg ax
; 049F0: 86e0
    db 0x86, 0xE0    ; xchg al, ah [raw: NASM encoding differs]
; 049F2: f7e5
    mul bp
; 049F4: d1ea
    shr dx, 1
; 049F6: 8bfa
    db 0x8B, 0xFA    ; mov di, dx [raw: NASM encoding differs]
; 049F8: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 049FA: 36a15718
    mov ax, word ss:[0x1857]
; 049FE: 81fa4001
    cmp dx, 0x140
; 04A02: 7396
    jae short 0x499a
; 04A04: 03c2
    db 0x03, 0xC2    ; add ax, dx [raw: NASM encoding differs]
; 04A06: 3d4001
    cmp ax, 0x140
; 04A09: 7209
    jb short 0x4a14
; 04A0B: b84001
    mov ax, 0x140
; 04A0E: 2bc2
    db 0x2B, 0xC2    ; sub ax, dx [raw: NASM encoding differs]
; 04A10: 36a35718
    mov word ss:[0x1857], ax
; 04A14: ad
    lodsw
; 04A15: 52
    push dx
; 04A16: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 04A18: 86e0
    db 0x86, 0xE0    ; xchg al, ah [raw: NASM encoding differs]
; 04A1A: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 04A1C: f7f5
    div bp
; 04A1E: 36a35918
    mov word ss:[0x1859], ax
; 04A22: ad
    lodsw
; 04A23: 86e0
    db 0x86, 0xE0    ; xchg al, ah [raw: NASM encoding differs]
; 04A25: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 04A27: f7f5
    div bp
; 04A29: 5a
    pop dx
; 04A2A: 2bd8
    db 0x2B, 0xD8    ; sub bx, ax [raw: NASM encoding differs]
; 04A2C: 7903
    jns short 0x4a31
; 04A2E: bb0000
    mov bx, 0
; 04A31: 81fb9600
    cmp bx, 0x96
; 04A35: 7343
    jae short 0x4a7a
; 04A37: 36a15918
    mov ax, word ss:[0x1859]
; 04A3B: 03c3
    db 0x03, 0xC3    ; add ax, bx [raw: NASM encoding differs]
; 04A3D: 3d9600
    cmp ax, 0x96
; 04A40: 720b
    jb short 0x4a4d
; 04A42: b89600
    mov ax, 0x96
; 04A45: 2bc3
    db 0x2B, 0xC3    ; sub ax, bx [raw: NASM encoding differs]
; 04A47: 7431
    je short 0x4a7a
; 04A49: 36a35918
    mov word ss:[0x1859], ax
; 04A4D: 81e1ff61
    and cx, 0x61ff
; 04A51: 83ee06
    sub si, 6
; 04A54: ad
    lodsw
; 04A55: 25ff01
    and ax, 0x1ff
; 04A58: 46
    inc si
; 04A59: 50
    push ax
; 04A5A: ac
    lodsb
; 04A5B: 83c602
    add si, 2
; 04A5E: 8ae8
    db 0x8A, 0xE8    ; mov ch, al [raw: NASM encoding differs]
; 04A60: 58
    pop ax
; 04A61: 03f7
    db 0x03, 0xF7    ; add si, di [raw: NASM encoding differs]
; 04A63: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 04A65: 36a15718
    mov ax, word ss:[0x1857]
; 04A69: 368a0e5918
    mov cl, byte ss:[0x1859]
; 04A6E: 0ac9
    db 0x0A, 0xC9    ; or cl, cl [raw: NASM encoding differs]
; 04A70: 7408
    je short 0x4a7a
; 04A72: 36ff1e9044
    call far ss:[0x4490]
; 04A77: 1f
    pop ds
; 04A78: f8
    clc
; 04A79: c3
    ret
; 04A7A: 1f
    pop ds
; 04A7B: f9
    stc
; 04A7C: c3
    ret
; 04A7D: 8b160200
    mov dx, word [2]
; 04A81: 8b1e0400
    mov bx, word [4]
; 04A85: ff36d511
    push word [0x11d5]
; 04A89: e8da02
    call 0x4d66
; 04A8C: e8d702
    call 0x4d66
; 04A8F: e8d402
    call 0x4d66
; 04A92: e8d102
    call 0x4d66
; 04A95: e8ce02
    call 0x4d66
; 04A98: 8f06d511
    pop word [0x11d5]
; 04A9C: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 04A9E: 33c3
    db 0x33, 0xC3    ; xor ax, bx [raw: NASM encoding differs]
; 04AA0: a3b91f
    mov word [0x1fb9], ax
; 04AA3: e85e40
    call 0x8b04
; 04AA6: 50
    push ax
; 04AA7: e8bfea
    call 0x3569
; 04AAA: 58
    pop ax
f_017E_48AB:
; 04AAB: 250f00
    db 0x25, 0x0F, 0x00    ; and ax, 0xf [raw: NASM encoding differs]
; 04AAE: d1e0
    shl ax, 1
; 04AB0: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 04AB2: 8b870e20
    mov ax, word [bx + 0x200e]
; 04AB6: a32e20
    mov word [0x202e], ax
; 04AB9: c3
    ret
f_017E_48BA:
; 04ABA: 52
    push dx
; 04ABB: b86de5
    mov ax, 0xe56d
; 04ABE: f726b91f
    mul word [0x1fb9]
; 04AC2: 40
    inc ax
; 04AC3: a3b91f
    mov word [0x1fb9], ax
; 04AC6: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 04AC8: 250700
    db 0x25, 0x07, 0x00    ; and ax, 7 [raw: NASM encoding differs]
; 04ACB: 5a
    pop dx
; 04ACC: c3
    ret
    db 0x52, 0xB8, 0x6D, 0xE5, 0xF7, 0x26, 0xB9, 0x1F, 0x40, 0xA3, 0xB9, 0x1F, 0x8A, 0xC4, 0x25, 0x03    ; 04ACD:
    db 0x00, 0x04, 0x08, 0x5A, 0xC3    ; 04ADD:

f_017E_48E2:
; 04AE2: 52
    push dx
; 04AE3: b86de5
    mov ax, 0xe56d
; 04AE6: f726b91f
    mul word [0x1fb9]
; 04AEA: 40
    inc ax
; 04AEB: a3b91f
    mov word [0x1fb9], ax
; 04AEE: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 04AF0: 250f00
    db 0x25, 0x0F, 0x00    ; and ax, 0xf [raw: NASM encoding differs]
; 04AF3: 3c0b
    cmp al, 0xb
; 04AF5: 77ec
    ja short 0x4ae3
; 04AF7: 5a
    pop dx
; 04AF8: c3
    ret
    db 0xE8, 0x2A, 0xF9    ; 04AF9: ".*."

; 04AFC: 803ed31100
    cmp byte [0x11d3], 0
; 04B01: 7401
    je short 0x4b04
; 04B03: c3
    ret
; 04B04: b838a7
    mov ax, 0xa738
; 04B07: 50
    push ax
; 04B08: e885f9
    call 0x4490
; 04B0B: fe0e1053
    dec byte [0x5310]
; 04B0F: 797d
    jns short 0x4b8e
; 04B11: c606105307
    mov byte [0x5310], 7
; 04B16: e88ff9
    call 0x44a8
; 04B19: e898f8
    call 0x43b4
; 04B1C: e86adf
    call 0x2a89
; 04B1F: e8fce8
    call 0x341e
; 04B22: e875f8
    call 0x439a
; 04B25: e83540
    call 0x8b5d
; 04B28: 8b36ce11
    mov si, word [0x11ce]
; 04B2C: 3b7c06
    cmp di, word [si + 6]
; 04B2F: 745e
    je short 0x4b8f
; 04B31: e83fd8
    call 0x2373
; 04B34: 803ee95300
    cmp byte [0x53e9], 0
; 04B39: 7553
    jne short 0x4b8e
; 04B3B: 32c0
    db 0x32, 0xC0    ; xor al, al [raw: NASM encoding differs]
; 04B3D: 86060f53
    xchg byte [0x530f], al
; 04B41: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 04B43: 7406
    je short 0x4b4b
; 04B45: e8f706
    call 0x523f
; 04B48: e822f8
    call 0x436d
; 04B4B: e8d0e8
    call 0x341e
; 04B4E: e8e10c
    call 0x5832
; 04B51: 723b
    jb short 0x4b8e
; 04B53: be6214
    mov si, 0x1462
; 04B56: 803ef25100
    cmp byte [0x51f2], 0
; 04B5B: 7903
    jns short 0x4b60
; 04B5D: be5214
    mov si, 0x1452
; 04B60: 3b14
    cmp dx, word [si]
; 04B62: 7c0f
    jl short 0x4b73
; 04B64: 3b5c02
    cmp bx, word [si + 2]
; 04B67: 7c0a
    jl short 0x4b73
; 04B69: 3b5404
    cmp dx, word [si + 4]
; 04B6C: 7d05
    jge short 0x4b73
; 04B6E: 3b5c06
    cmp bx, word [si + 6]
; 04B71: 7c07
    jl short 0x4b7a
; 04B73: c6060f5301
    mov byte [0x530f], 1
; 04B78: eb11
    jmp short 0x4b8b
; 04B7A: 4b
    dec bx
; 04B7B: 4a
    dec dx
; 04B7C: e8214b
    call 0x96a0
; 04B7F: b83000
    mov ax, 0x30
; 04B82: e86b4a
    call 0x95f0
; 04B85: e80c4c
    call 0x9794
; 04B88: e85c4a
    call 0x95e7
; 04B8B: e8effe
    call 0x4a7d
; 04B8E: c3
    ret
; 04B8F: a0d211
    mov al, byte [0x11d2]
; 04B92: 2401
    and al, 1
; 04B94: a27c53
    mov byte [0x537c], al
; 04B97: e85866
    call 0xb1f2
; 04B9A: a29400
    mov byte [0x94], al
; 04B9D: be2042
    mov si, 0x4220
; 04BA0: e8275c
    call 0xa7ca
; 04BA3: 32c0
    db 0x32, 0xC0    ; xor al, al [raw: NASM encoding differs]
; 04BA5: a20e53
    mov byte [0x530e], al
; 04BA8: 8606d211
    xchg byte [0x11d2], al
; 04BAC: 2403
    and al, 3
; 04BAE: fec8
    dec al
; 04BB0: 7507
    jne short 0x4bb9
; 04BB2: 8b3ece11
    mov di, word [0x11ce]
; 04BB6: fe4516
    inc byte [di + 0x16]
; 04BB9: e86af8
    call 0x4426
; 04BBC: e8615d
    call 0xa920
; 04BBF: e80459
    call 0xa4c6
; 04BC2: 8b3ece11
    mov di, word [0x11ce]
; 04BC6: 8b5d04
    mov bx, word [di + 4]
; 04BC9: 8b5502
    mov dx, word [di + 2]
; 04BCC: c706ce110000
    mov word [0x11ce], 0
; 04BD2: e9e4e7
    jmp near 0x33b9
; 04BD5: c606d11100
    mov byte [0x11d1], 0
; 04BDA: b9c800
    mov cx, 0xc8
; 04BDD: 51
    push cx
; 04BDE: e8c7f8
    call 0x44a8
; 04BE1: e83ae8
    call 0x341e
; 04BE4: e8763f
    call 0x8b5d
; 04BE7: 8b36ce11
    mov si, word [0x11ce]
; 04BEB: 3b7c06
    cmp di, word [si + 6]
; 04BEE: 7425
    je short 0x4c15
; 04BF0: 807c0828
    cmp byte [si + 8], 0x28
; 04BF4: 7305
    jae short 0x4bfb
; 04BF6: 59
    pop cx
; 04BF7: e2e4
    loop short 0x4bdd
; 04BF9: eb9c
    jmp short 0x4b97
; 04BFB: c6061f0000
    mov byte [0x1f], 0
; 04C00: e825e9
    call 0x3528
; 04C03: 803e1f0000
    cmp byte [0x1f], 0
; 04C08: 59
    pop cx
; 04C09: e1d2
    loope short 0x4bdd
; 04C0B: 748a
    je short 0x4b97
; 04C0D: c6060d5300
    mov byte [0x530d], 0
; 04C12: e95ed7
    jmp near 0x2373
; 04C15: 59
    pop cx
; 04C16: e97eff
    jmp near 0x4b97
; 04C19: e8d554
    call 0xa0f1
; 04C1C: 8b3ec010
    mov di, word [0x10c0]
; 04C20: e8fbe7
    call 0x341e
; 04C23: e8d5f6
    call 0x42fb
; 04C26: e8fdf7
    call 0x4426
; 04C29: e80300
    call 0x4c2f
; 04C2C: e9a1d7
    jmp near 0x23d0
; 04C2F: c606d41100
    mov byte [0x11d4], 0
; 04C34: c3
    ret
    db 0xE8, 0xE6, 0xE7, 0xE8, 0x55, 0x02, 0xE8, 0x9C, 0xF6, 0xE8, 0xE5, 0xF7, 0xC6, 0x06, 0xD1, 0x11    ; 04C35:
    db 0x00, 0xE8, 0xE6, 0xFF, 0xE9, 0x84, 0xD7, 0xB0, 0x04, 0xEB, 0x05, 0xE8, 0x73, 0xF0, 0xB0, 0x08    ; 04C45:
    db 0x8B, 0x3E, 0xFD, 0x51, 0x57, 0x50, 0xE8, 0x6E, 0x54, 0xE8, 0x26, 0xF7, 0x8B, 0x16, 0x02, 0x00    ; 04C55:
    db 0x8B, 0x1E, 0x04, 0x00, 0xB2, 0x01, 0xE8, 0x91, 0xE7, 0xE8, 0xEC, 0xCA, 0x58, 0xA2, 0xD2, 0x11    ; 04C65:
    db 0x5F, 0xE9, 0x34, 0xF4    ; 04C75: "_.4."

; 04C79: 0006d011
    add byte [0x11d0], al
; 04C7D: c706d5118000
    mov word [0x11d5], 0x80
; 04C83: c3
    ret
f_017E_4A84:
; 04C84: 57
    push di
; 04C85: e896e7
    call 0x341e
; 04C88: 8b4d04
    mov cx, word [di + 4]
; 04C8B: 8b7d02
    mov di, word [di + 2]
; 04C8E: e80200
    call 0x4c93
; 04C91: 5f
    pop di
; 04C92: c3
    ret
f_017E_4A93:
; 04C93: 2bd9
    db 0x2B, 0xD9    ; sub bx, cx [raw: NASM encoding differs]
; 04C95: f7db
    neg bx
; 04C97: 2bd7
    db 0x2B, 0xD7    ; sub dx, di [raw: NASM encoding differs]
; 04C99: f7da
    neg dx
; 04C9B: 83fb80
    cmp bx, -0x80
; 04C9E: 7c06
    jl short 0x4ca6
; 04CA0: 81fb8000
    cmp bx, 0x80
; 04CA4: 7c04
    jl short 0x4caa
; 04CA6: d1fb
    sar bx, 1
; 04CA8: d1fa
    sar dx, 1
; 04CAA: 8afb
    db 0x8A, 0xFB    ; mov bh, bl [raw: NASM encoding differs]
; 04CAC: 32db
    db 0x32, 0xDB    ; xor bl, bl [raw: NASM encoding differs]
; 04CAE: 0bdb
    db 0x0B, 0xDB    ; or bx, bx [raw: NASM encoding differs]
; 04CB0: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 04CB2: 7902
    jns short 0x4cb6
; 04CB4: f7d8
    neg ax
; 04CB6: 0bd2
    db 0x0B, 0xD2    ; or dx, dx [raw: NASM encoding differs]
; 04CB8: 8bfa
    db 0x8B, 0xFA    ; mov di, dx [raw: NASM encoding differs]
; 04CBA: 8bca
    db 0x8B, 0xCA    ; mov cx, dx [raw: NASM encoding differs]
; 04CBC: 7902
    jns short 0x4cc0
; 04CBE: f7d9
    neg cx
; 04CC0: 3bc8
    db 0x3B, 0xC8    ; cmp cx, ax [raw: NASM encoding differs]
; 04CC2: 721c
    jb short 0x4ce0
; 04CC4: 83f901
    cmp cx, 1
; 04CC7: 7216
    jb short 0x4cdf
; 04CC9: b82000
    mov ax, 0x20
; 04CCC: 8bca
    db 0x8B, 0xCA    ; mov cx, dx [raw: NASM encoding differs]
; 04CCE: f7eb
    imul bx
; 04CD0: f7f9
    idiv cx
; 04CD2: 8bd7
    db 0x8B, 0xD7    ; mov dx, di [raw: NASM encoding differs]
; 04CD4: 0bc9
    db 0x0B, 0xC9    ; or cx, cx [raw: NASM encoding differs]
; 04CD6: 7804
    js short 0x4cdc
; 04CD8: 0440
    add al, 0x40
; 04CDA: f8
    clc
; 04CDB: c3
    ret
; 04CDC: 04c0
    add al, 0xc0
; 04CDE: f8
    clc
; 04CDF: c3
    ret
; 04CE0: 3d0100
    db 0x3D, 0x01, 0x00    ; cmp ax, 1 [raw: NASM encoding differs]
; 04CE3: 72fa
    jb short 0x4cdf
; 04CE5: b82000
    mov ax, 0x20
; 04CE8: f7ea
    imul dx
; 04CEA: f7fb
    idiv bx
; 04CEC: 8bd7
    db 0x8B, 0xD7    ; mov dx, di [raw: NASM encoding differs]
; 04CEE: 0bdb
    db 0x0B, 0xDB    ; or bx, bx [raw: NASM encoding differs]
; 04CF0: 7802
    js short 0x4cf4
; 04CF2: 2c80
    sub al, 0x80
; 04CF4: f6d8
    neg al
; 04CF6: f8
    clc
; 04CF7: c3
    ret
f_017E_4AF8:
; 04CF8: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 04CFA: 80c320
    add bl, 0x20
; 04CFD: 8afb
    db 0x8A, 0xFB    ; mov bh, bl [raw: NASM encoding differs]
; 04CFF: 80e77f
    and bh, 0x7f
; 04D02: 80ff40
    cmp bh, 0x40
; 04D05: 7213
    jb short 0x4d1a
; 04D07: ba2000
    mov dx, 0x20
; 04D0A: 2c40
    sub al, 0x40
; 04D0C: 0adb
    db 0x0A, 0xDB    ; or bl, bl [raw: NASM encoding differs]
; 04D0E: 7906
    jns short 0x4d16
; 04D10: f7da
    neg dx
; 04D12: 2c80
    sub al, 0x80
; 04D14: f6d8
    neg al
; 04D16: 98
    db 0x98    ; cwde [raw: NASM encoding differs]
; 04D17: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 04D19: c3
    ret
; 04D1A: 0adb
    db 0x0A, 0xDB    ; or bl, bl [raw: NASM encoding differs]
; 04D1C: bbe0ff
    mov bx, 0xffe0
; 04D1F: 7906
    jns short 0x4d27
; 04D21: 2c80
    sub al, 0x80
; 04D23: f6d8
    neg al
; 04D25: f7db
    neg bx
; 04D27: 98
    db 0x98    ; cwde [raw: NASM encoding differs]
; 04D28: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 04D2A: c3
    ret
f_017E_4B2B:
; 04D2B: 803ed41100
    cmp byte [0x11d4], 0
; 04D30: 7507
    jne short 0x4d39
; 04D32: 803ed11100
    cmp byte [0x11d1], 0
; 04D37: 741c
    je short 0x4d55
; 04D39: 83fbb3
    cmp bx, -0x4d
; 04D3C: 7c05
    jl short 0x4d43
; 04D3E: 83fb4d
    cmp bx, 0x4d
; 04D41: 7e22
    jle short 0x4d65
; 04D43: a0d011
    mov al, byte [0x11d0]
; 04D46: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 04D48: 80ec40
    sub ah, 0x40
; 04D4B: 32e7
    db 0x32, 0xE7    ; xor ah, bh [raw: NASM encoding differs]
; 04D4D: 7816
    js short 0x4d65
; 04D4F: 2480
    and al, 0x80
; 04D51: 0c40
    or al, 0x40
; 04D53: eb0d
    jmp short 0x4d62
; 04D55: 8b3ece11
    mov di, word [0x11ce]
; 04D59: 53
    push bx
; 04D5A: 52
    push dx
; 04D5B: e826ff
    call 0x4c84
; 04D5E: 5a
    pop dx
; 04D5F: 5b
    pop bx
; 04D60: 7203
    jb short 0x4d65
; 04D62: a2d011
    mov byte [0x11d0], al
; 04D65: c3
    ret
f_017E_4B66:
; 04D66: e8c2ff
    call 0x4d2b
; 04D69: a0d011
    mov al, byte [0x11d0]
; 04D6C: 52
    push dx
; 04D6D: 53
    push bx
; 04D6E: d1e3
    shl bx, 1
; 04D70: 7902
    jns short 0x4d74
; 04D72: f7db
    neg bx
; 04D74: 8baf1663
    mov bp, word [bx + 0x6316]
; 04D78: e87dff
    call 0x4cf8
; 04D7B: b92000
    mov cx, 0x20
; 04D7E: 8bc5
    db 0x8B, 0xC5    ; mov ax, bp [raw: NASM encoding differs]
; 04D80: f7ea
    imul dx
; 04D82: f7f9
    idiv cx
; 04D84: 93
    xchg bx, ax
; 04D85: f7ed
    imul bp
; 04D87: f7f9
    idiv cx
; 04D89: 8bd3
    db 0x8B, 0xD3    ; mov dx, bx [raw: NASM encoding differs]
; 04D8B: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 04D8D: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 04D8F: 7902
    jns short 0x4d93
; 04D91: f7d8
    neg ax
; 04D93: 0306d511
    add ax, word [0x11d5]
; 04D97: 80fc01
    cmp ah, 1
; 04D9A: 7612
    jbe short 0x4dae
; 04D9C: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 04D9E: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 04DA0: 99
    db 0x99    ; cdq [raw: NASM encoding differs]
; 04DA1: 8ad4
    db 0x8A, 0xD4    ; mov dl, ah [raw: NASM encoding differs]
; 04DA3: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 04DA5: 32c0
    db 0x32, 0xC0    ; xor al, al [raw: NASM encoding differs]
; 04DA7: f7f9
    idiv cx
; 04DA9: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 04DAB: b80001
    mov ax, 0x100
; 04DAE: a2d511
    mov byte [0x11d5], al
; 04DB1: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 04DB3: 98
    db 0x98    ; cwde [raw: NASM encoding differs]
; 04DB4: 0bdb
    db 0x0B, 0xDB    ; or bx, bx [raw: NASM encoding differs]
; 04DB6: 7902
    jns short 0x4dba
; 04DB8: f7d8
    neg ax
; 04DBA: 5b
    pop bx
; 04DBB: 03d8
    db 0x03, 0xD8    ; add bx, ax [raw: NASM encoding differs]
; 04DBD: 58
    pop ax
; 04DBE: 03d0
    db 0x03, 0xD0    ; add dx, ax [raw: NASM encoding differs]
; 04DC0: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 04DC2: 056000
    db 0x05, 0x60, 0x00    ; add ax, 0x60 [raw: NASM encoding differs]
; 04DC5: 3dc000
    cmp ax, 0xc0
; 04DC8: 7209
    jb short 0x4dd3
; 04DCA: 8006d01180
    add byte [0x11d0], 0x80
; 04DCF: 81c20080
    add dx, 0x8000
; 04DD3: c3
    ret
; 04DD4: 8b5502
    mov dx, word [di + 2]
; 04DD7: 8b5d04
    mov bx, word [di + 4]
; 04DDA: 56
    push si
; 04DDB: b8ffff
    mov ax, 0xffff
; 04DDE: a3b900
    mov word [0xb9], ax
; 04DE1: a3be00
    mov word [0xbe], ax
; 04DE4: a3c300
    mov word [0xc3], ax
; 04DE7: a3c800
    mov word [0xc8], ax
; 04DEA: bed500
    mov si, 0xd5
; 04DED: 833cff
    cmp word [si], -1
; 04DF0: 745b
    je short 0x4e4d
; 04DF2: 3bf7
    db 0x3B, 0xF7    ; cmp si, di [raw: NASM encoding differs]
; 04DF4: 7452
    je short 0x4e48
; 04DF6: 8b4c02
    mov cx, word [si + 2]
; 04DF9: 2bca
    db 0x2B, 0xCA    ; sub cx, dx [raw: NASM encoding differs]
; 04DFB: 7902
    jns short 0x4dff
; 04DFD: f7d9
    neg cx
; 04DFF: 8b4404
    mov ax, word [si + 4]
; 04E02: 2bc3
    db 0x2B, 0xC3    ; sub ax, bx [raw: NASM encoding differs]
; 04E04: 7902
    jns short 0x4e08
; 04E06: f7d8
    neg ax
; 04E08: 8acd
    db 0x8A, 0xCD    ; mov cl, ch [raw: NASM encoding differs]
; 04E0A: 32ed
    db 0x32, 0xED    ; xor ch, ch [raw: NASM encoding differs]
; 04E0C: 3ac8
    db 0x3A, 0xC8    ; cmp cl, al [raw: NASM encoding differs]
; 04E0E: 7302
    jae short 0x4e12
; 04E10: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 04E12: bdc800
    mov bp, 0xc8
; 04E15: 807c0828
    cmp byte [si + 8], 0x28
; 04E19: 7314
    jae short 0x4e2f
; 04E1B: bdbe00
    mov bp, 0xbe
; 04E1E: f6440a80
    test byte [si + 0xa], 0x80
; 04E22: 740b
    je short 0x4e2f
; 04E24: a02600
    mov al, byte [0x26]
; 04E27: 3a440b
    cmp al, byte [si + 0xb]
; 04E2A: 721c
    jb short 0x4e48
; 04E2C: bdc300
    mov bp, 0xc3
; 04E2F: 3b4e00
    cmp cx, word [bp]
; 04E32: 7306
    jae short 0x4e3a
; 04E34: 894e00
    mov word [bp], cx
; 04E37: 897602
    mov word [bp + 2], si
; 04E3A: 3b0eb900
    cmp cx, word [0xb9]
; 04E3E: 7308
    jae short 0x4e48
; 04E40: 890eb900
    mov word [0xb9], cx
; 04E44: 8936bb00
    mov word [0xbb], si
; 04E48: 83c61d
    add si, 0x1d
; 04E4B: eba0
    jmp short 0x4ded
; 04E4D: 57
    push di
; 04E4E: bdca00
    mov bp, 0xca
; 04E51: e81b00
    call 0x4e6f
; 04E54: bdc500
    mov bp, 0xc5
; 04E57: e81500
    call 0x4e6f
; 04E5A: 05a700
    add ax, 0xa7
; 04E5D: a3f211
    mov word [0x11f2], ax
; 04E60: bdbb00
    mov bp, 0xbb
; 04E63: e80900
    call 0x4e6f
; 04E66: bdc000
    mov bp, 0xc0
; 04E69: e80300
    call 0x4e6f
; 04E6C: 5f
    pop di
; 04E6D: 5e
    pop si
; 04E6E: c3
    ret
; 04E6F: 53
    push bx
; 04E70: 52
    push dx
; 04E71: 8b7e00
    mov di, word [bp]
; 04E74: 8b4d04
    mov cx, word [di + 4]
; 04E77: 8b7d02
    mov di, word [di + 2]
; 04E7A: 55
    push bp
; 04E7B: e815fe
    call 0x4c93
; 04E7E: 5d
    pop bp
; 04E7F: 0410
    add al, 0x10
; 04E81: d0c0
    rol al, 1
; 04E83: d0c0
    rol al, 1
; 04E85: d0c0
    rol al, 1
; 04E87: 250700
    db 0x25, 0x07, 0x00    ; and ax, 7 [raw: NASM encoding differs]
; 04E8A: 884602
    mov byte [bp + 2], al
; 04E8D: 5a
    pop dx
; 04E8E: 5b
    pop bx
; 04E8F: c3
    ret
; 04E90: 56
    push si
; 04E91: bdffff
    mov bp, 0xffff
; 04E94: bed500
    mov si, 0xd5
; 04E97: 833cff
    cmp word [si], -1
; 04E9A: 742f
    je short 0x4ecb
; 04E9C: f6440a80
    test byte [si + 0xa], 0x80
; 04EA0: 7524
    jne short 0x4ec6
; 04EA2: 8b4c02
    mov cx, word [si + 2]
; 04EA5: 2bca
    db 0x2B, 0xCA    ; sub cx, dx [raw: NASM encoding differs]
; 04EA7: 7902
    jns short 0x4eab
; 04EA9: f7d9
    neg cx
; 04EAB: 8b4404
    mov ax, word [si + 4]
; 04EAE: 2bc3
    db 0x2B, 0xC3    ; sub ax, bx [raw: NASM encoding differs]
; 04EB0: 7902
    jns short 0x4eb4
; 04EB2: f7d8
    neg ax
; 04EB4: 8acd
    db 0x8A, 0xCD    ; mov cl, ch [raw: NASM encoding differs]
; 04EB6: 32ed
    db 0x32, 0xED    ; xor ch, ch [raw: NASM encoding differs]
; 04EB8: 3ac8
    db 0x3A, 0xC8    ; cmp cl, al [raw: NASM encoding differs]
; 04EBA: 7302
    jae short 0x4ebe
; 04EBC: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 04EBE: 3bcd
    db 0x3B, 0xCD    ; cmp cx, bp [raw: NASM encoding differs]
; 04EC0: 7304
    jae short 0x4ec6
; 04EC2: 8be9
    db 0x8B, 0xE9    ; mov bp, cx [raw: NASM encoding differs]
; 04EC4: 8bfe
    db 0x8B, 0xFE    ; mov di, si [raw: NASM encoding differs]
; 04EC6: 83c61d
    add si, 0x1d
; 04EC9: ebcc
    jmp short 0x4e97
; 04ECB: 5e
    pop si
; 04ECC: c3
    ret
    db 0x56, 0xBD, 0xFF, 0xFF, 0xBE, 0xD5, 0x00, 0x83, 0x3C, 0xFF, 0x74, 0xF2, 0x8B, 0x4C, 0x02, 0x2B    ; 04ECD:
    db 0xCA, 0x79, 0x02, 0xF7, 0xD9, 0x8B, 0x44, 0x04, 0x2B, 0xC3, 0x79, 0x02, 0xF7, 0xD8, 0x8A, 0xCD    ; 04EDD:
    db 0x32, 0xED, 0x3A, 0xC8, 0x73, 0x02, 0x8B, 0xC8, 0x3B, 0xCD, 0x73, 0x04, 0x8B, 0xE9, 0x8B, 0xFE    ; 04EED:
    db 0x83, 0xC6, 0x1D, 0xEB, 0xD2, 0x56, 0xBD, 0xFF, 0xFF, 0xBE, 0xD5, 0x00, 0x83, 0x3C, 0xFF, 0x74    ; 04EFD:
    db 0xBD, 0x80, 0x7C, 0x08, 0x28, 0x72, 0x24, 0x8B, 0x4C, 0x02, 0x2B, 0xCA, 0x79, 0x02, 0xF7, 0xD9    ; 04F0D:
    db 0x8B, 0x44, 0x04, 0x2B, 0xC3, 0x79, 0x02, 0xF7, 0xD8, 0x8A, 0xCD, 0x32, 0xED, 0x3A, 0xC8, 0x73    ; 04F1D:
    db 0x02, 0x8B, 0xC8, 0x3B, 0xCD, 0x73, 0x04, 0x8B, 0xE9, 0x8B, 0xFE, 0x83, 0xC6, 0x1D, 0xEB, 0xCC    ; 04F2D:

; 04F3D: ba0500
    mov dx, 5
; 04F40: 8bda
    db 0x8B, 0xDA    ; mov bx, dx [raw: NASM encoding differs]
; 04F42: 89160553
    mov word [0x5305], dx
; 04F46: 891e0753
    mov word [0x5307], bx
; 04F4A: e89003
    call 0x52dd
; 04F4D: e86906
    call 0x55b9
; 04F50: c706ea170000
    mov word [0x17ea], 0
; 04F56: c706dc530000
    mov word [0x53dc], 0
; 04F5C: e85c01
    call 0x50bb
; 04F5F: bfea51
    mov di, 0x51ea
; 04F62: b80400
    mov ax, 4
; 04F65: 03d0
    db 0x03, 0xD0    ; add dx, ax [raw: NASM encoding differs]
; 04F67: 03d8
    db 0x03, 0xD8    ; add bx, ax [raw: NASM encoding differs]
; 04F69: 8915
    mov word [di], dx
; 04F6B: 895d02
    mov word [di + 2], bx
; 04F6E: 81c2a000
    add dx, 0xa0
; 04F72: 895504
    mov word [di + 4], dx
; 04F75: 83c359
    add bx, 0x59
; 04F78: 895d06
    mov word [di + 6], bx
; 04F7B: be0553
    mov si, 0x5305
; 04F7E: 03d0
    db 0x03, 0xD0    ; add dx, ax [raw: NASM encoding differs]
; 04F80: 895404
    mov word [si + 4], dx
; 04F83: 83c30b
    add bx, 0xb
; 04F86: 895c06
    mov word [si + 6], bx
; 04F89: e8cf02
    call 0x525b
; 04F8C: e85846
    call 0x95e7
; 04F8F: e8ed02
    call 0x527f
; 04F92: ff36c960
    push word [0x60c9]
; 04F96: b83a00
    mov ax, 0x3a
; 04F99: e80b47
    call 0x96a7
; 04F9C: ff36d95f
    push word [0x5fd9]
; 04FA0: 8f06c960
    pop word [0x60c9]
; 04FA4: c606f25140
    mov byte [0x51f2], 0x40
; 04FA9: ff363020
    push word [0x2030]
; 04FAD: ff363220
    push word [0x2032]
; 04FB1: e8c93c
    call 0x8c7d
; 04FB4: 8f063220
    pop word [0x2032]
; 04FB8: 8f063020
    pop word [0x2030]
; 04FBC: e8e73c
    call 0x8ca6
; 04FBF: 8f06c960
    pop word [0x60c9]
; 04FC3: e84601
    call 0x510c
; 04FC6: e8d746
    call 0x96a0
; 04FC9: e87b04
    call 0x5447
; 04FCC: 1e
    push ds
; 04FCD: 07
    pop es
; 04FCE: be0553
    mov si, 0x5305
; 04FD1: bff666
    mov di, 0x66f6
; 04FD4: 57
    push di
; 04FD5: e8b302
    call 0x528b
; 04FD8: 5e
    pop si
; 04FD9: 83440261
    add word [si + 2], 0x61
; 04FDD: b0f5
    mov al, 0xf5
; 04FDF: 8e06f05f
    mov es, word [0x5ff0]
; 04FE3: ff1e2c44
    call far [0x442c]
; 04FE7: e8994e
    call 0x9e83
; 04FEA: e8ce00
    call 0x50bb
; 04FED: 83c206
    add dx, 6
; 04FF0: 52
    push dx
; 04FF1: 83c361
    add bx, 0x61
; 04FF4: b9fef5
    mov cx, 0xf5fe
; 04FF7: b84000
    mov ax, 0x40
; 04FFA: e89d4f
    call 0x9f9a
; 04FFD: 58
    pop ax
; 04FFE: 055500
    db 0x05, 0x55    ; add ax, 0x55 [raw: NASM encoding differs]
