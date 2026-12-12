; 10 tile - DUNEDEM.EXE file offsets 0x0A000..0x0AFFF
;
; Part of the byte-exact NASM reconstruction of dunedemo\DUNEDEM.EXE
; (SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,
; 66,404 bytes). Concatenated in asm-re\order.txt order; build.bat verifies
; the result is byte-identical to build\unpacked.exe.
;
; Tile contents: file 0x0A000..0x0AFFF
;   = code segment 017E offsets 0x9E00..0xADFF
;   (1520 instruction lines, 24 db lines in the raw generated tile).
;
; Naming: function entries use the f_017E_<offset> convention from
; c-re\src\funcs.h; semantic renames are layered on as each function is
; understood. Offsets in comments are FILE offsets (the byte authority).
[bits 16]
org 0xA000

    db 0x0A    ; 0A000: "."

; 0A001: 3c62
    cmp al, 0x62
; 0A003: 75bc
    jne short 0x9fc1
; 0A005: ac
    lodsb
; 0A006: a2fa5f
    mov byte [0x5ffa], al
; 0A009: ebb6
    jmp short 0x9fc1
; 0A00B: ad
    lodsw
; 0A00C: 53
    push bx
; 0A00D: 52
    push dx
; 0A00E: 8ad0
    db 0x8A, 0xD0    ; mov dl, al [raw: NASM encoding differs]
; 0A010: 32f6
    db 0x32, 0xF6    ; xor dh, dh [raw: NASM encoding differs]
; 0A012: 8adc
    db 0x8A, 0xDC    ; mov bl, ah [raw: NASM encoding differs]
; 0A014: 8afe
    db 0x8A, 0xFE    ; mov bh, dh [raw: NASM encoding differs]
; 0A016: d1e2
    shl dx, 1
; 0A018: e841fe
    call 0x9e5c
; 0A01B: 5a
    pop dx
; 0A01C: 5b
    pop bx
; 0A01D: eba2
    jmp short 0x9fc1
; 0A01F: ad
    lodsw
; 0A020: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 0A022: e87bf6
    call 0x96a0
; 0A025: 51
    push cx
; 0A026: e80700
    call 0xa030
; 0A029: 59
    pop cx
; 0A02A: 83c60e
    add si, 0xe
; 0A02D: e2f6
    loop short 0xa025
; 0A02F: c3
    ret
; 0A030: ff36f05f
    push word [0x5ff0]
; 0A034: e8b9f5
    call 0x95f0
; 0A037: 56
    push si
; 0A038: f6440840
    test byte [si + 8], 0x40
; 0A03C: 740a
    je short 0xa048
; 0A03E: 8e06f05f
    mov es, word [0x5ff0]
; 0A042: 56
    push si
; 0A043: ff1e2844
    call far [0x4428]
; 0A047: 5e
    pop si
; 0A048: f6440820
    test byte [si + 8], 0x20
; 0A04C: 7515
    jne short 0xa063
; 0A04E: ad
    lodsw
; 0A04F: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 0A051: ad
    lodsw
; 0A052: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 0A054: ad
    lodsw
; 0A055: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 0A057: ad
    lodsw
; 0A058: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 0A05A: ad
    lodsw
; 0A05B: ad
    lodsw
; 0A05C: 40
    inc ax
; 0A05D: 7404
    je short 0xa063
; 0A05F: 48
    dec ax
; 0A060: e831f7
    call 0x9794
; 0A063: 5e
    pop si
; 0A064: 8f06f05f
    pop word [0x5ff0]
; 0A068: c3
    ret
; 0A069: b502
    mov ch, 2
; 0A06B: eb02
    jmp short 0xa06f
; 0A06D: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 0A06F: bedf32
    mov si, 0x32df
; 0A072: 8b440a
    mov ax, word [si + 0xa]
; 0A075: 2d0000
    db 0x2D, 0x00, 0x00    ; sub ax, 0 [raw: NASM encoding differs]
; 0A078: b103
    mov cl, 3
; 0A07A: f6f1
    div cl
; 0A07C: 3aec
    db 0x3A, 0xEC    ; cmp ch, ah [raw: NASM encoding differs]
; 0A07E: 7429
    je short 0xa0a9
; 0A080: b80100
    mov ax, 1
; 0A083: 7302
    jae short 0xa087
; 0A085: f7d8
    neg ax
; 0A087: 50
    push ax
; 0A088: 56
    push si
; 0A089: 01440a
    add word [si + 0xa], ax
; 0A08C: 014418
    add word [si + 0x18], ax
; 0A08F: b90200
    mov cx, 2
; 0A092: e88dff
    call 0xa022
; 0A095: b80a00
    mov ax, 0xa
; 0A098: e82911
    call 0xb1c4
; 0A09B: 5e
    pop si
; 0A09C: 58
    pop ax
; 0A09D: 01440a
    add word [si + 0xa], ax
; 0A0A0: 014418
    add word [si + 0x18], ax
; 0A0A3: b90200
    mov cx, 2
; 0A0A6: e879ff
    call 0xa022
; 0A0A9: c3
    ret
; 0A0AA: 803eaf6000
    cmp byte [0x60af], 0
; 0A0AF: 7e1a
    jle short 0xa0cb
; 0A0B1: e8c30f
    call 0xb077
; 0A0B4: c606af6000
    mov byte [0x60af], 0
; 0A0B9: e8adff
    call 0xa069
; 0A0BC: 8b36f45f
    mov si, word [0x5ff4]
; 0A0C0: b014
    mov al, 0x14
; 0A0C2: e855f5
    call 0x961a
; 0A0C5: e8a5ff
    call 0xa06d
; 0A0C8: e8bf0f
    call 0xb08a
; 0A0CB: c3
    ret
; 0A0CC: a0af60
    mov al, byte [0x60af]
; 0A0CF: 50
    push ax
; 0A0D0: c606af6080
    mov byte [0x60af], 0x80
; 0A0D5: 8b36e538
    mov si, word [0x38e5]
; 0A0D9: 8b34
    mov si, word [si]
; 0A0DB: ac
    lodsb
; 0A0DC: 3cff
    cmp al, 0xff
; 0A0DE: 7409
    je short 0xa0e9
; 0A0E0: 240f
    and al, 0xf
; 0A0E2: 7405
    je short 0xa0e9
; 0A0E4: e81400
    call 0xa0fb
; 0A0E7: ebe7
    jmp short 0xa0d0
; 0A0E9: 58
    pop ax
; 0A0EA: a2af60
    mov byte [0x60af], al
; 0A0ED: c3
    ret
    db 0xE8, 0x1D, 0x00    ; 0A0EE:

; 0A0F1: 800eaf6001
    or byte [0x60af], 1
; 0A0F6: e80200
    call 0xa0fb
; 0A0F9: ebaf
    jmp short 0xa0aa
; 0A0FB: 8b36e538
    mov si, word [0x38e5]
; 0A0FF: 8b3c
    mov di, word [si]
; 0A101: 8a05
    mov al, byte [di]
; 0A103: 240f
    and al, 0xf
; 0A105: 3c0f
    cmp al, 0xf
; 0A107: 741d
    je short 0xa126
; 0A109: 8b4402
    mov ax, word [si + 2]
; 0A10C: ffd0
    call ax
; 0A10E: 8b36e538
    mov si, word [0x38e5]
; 0A112: 81fec938
    cmp si, 0x38c9
; 0A116: 740e
    je short 0xa126
; 0A118: 83ee04
    sub si, 4
; 0A11B: 8936e538
    mov word [0x38e5], si
; 0A11F: 8b2c
    mov bp, word [si]
; 0A121: b1ff
    mov cl, 0xff
; 0A123: e84f00
    call 0xa175
; 0A126: c3
    ret
; 0A127: 800eaf6001
    or byte [0x60af], 1
; 0A12C: e81100
    call 0xa140
; 0A12F: e878ff
    call 0xa0aa
; 0A132: e9e300
    jmp near 0xa218
; 0A135: 800eaf6001
    or byte [0x60af], 1
; 0A13A: e80500
    call 0xa142
; 0A13D: e96aff
    jmp near 0xa0aa
; 0A140: b1ff
    mov cl, 0xff
; 0A142: 8b36e538
    mov si, word [0x38e5]
; 0A146: 8b3c
    mov di, word [si]
; 0A148: 8a4600
    mov al, byte [bp]
; 0A14B: 3a05
    cmp al, byte [di]
; 0A14D: 7421
    je short 0xa170
; 0A14F: 7212
    jb short 0xa163
; 0A151: 55
    push bp
; 0A152: 53
    push bx
; 0A153: 51
    push cx
; 0A154: 8b4402
    mov ax, word [si + 2]
; 0A157: ffd0
    call ax
; 0A159: 832ee53804
    sub word [0x38e5], 4
; 0A15E: 59
    pop cx
; 0A15F: 5b
    pop bx
; 0A160: 5d
    pop bp
; 0A161: ebdf
    jmp short 0xa142
; 0A163: 81fee138
    cmp si, 0x38e1
; 0A167: 7407
    je short 0xa170
; 0A169: 83c604
    add si, 4
; 0A16C: 8936e538
    mov word [0x38e5], si
; 0A170: 892c
    mov word [si], bp
; 0A172: 895c02
    mov word [si + 2], bx
; 0A175: 8b36e538
    mov si, word [0x38e5]
; 0A179: 892c
    mov word [si], bp
; 0A17B: 8bf5
    db 0x8B, 0xF5    ; mov si, bp [raw: NASM encoding differs]
; 0A17D: 83c502
    add bp, 2
; 0A180: 837e0000
    cmp word [bp], 0
; 0A184: 740a
    je short 0xa190
; 0A186: 816600ff7f
    and word [bp], 0x7fff
; 0A18B: 83c504
    add bp, 4
; 0A18E: ebf0
    jmp short 0xa180
; 0A190: 83f905
    cmp cx, 5
; 0A193: 730a
    jae short 0xa19f
; 0A195: d1e1
    shl cx, 1
; 0A197: d1e1
    shl cx, 1
; 0A199: 8bd9
    db 0x8B, 0xD9    ; mov bx, cx [raw: NASM encoding differs]
; 0A19B: 80480380
    or byte [bx + si + 3], 0x80
; 0A19F: c606b060ff
    mov byte [0x60b0], 0xff
; 0A1A4: 8b36e538
    mov si, word [0x38e5]
; 0A1A8: 8b34
    mov si, word [si]
; 0A1AA: 46
    inc si
; 0A1AB: ac
    lodsb
; 0A1AC: a2ad60
    mov byte [0x60ad], al
; 0A1AF: 98
    db 0x98    ; cwde [raw: NASM encoding differs]
; 0A1B0: 03f0
    db 0x03, 0xF0    ; add si, ax [raw: NASM encoding differs]
; 0A1B2: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 0A1B4: 880eb160
    mov byte [0x60b1], cl
; 0A1B8: c606ae60ff
    mov byte [0x60ae], 0xff
; 0A1BD: 8b04
    mov ax, word [si]
; 0A1BF: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 0A1C1: 7434
    je short 0xa1f7
; 0A1C3: 80f904
    cmp cl, 4
; 0A1C6: 7219
    jb short 0xa1e1
; 0A1C8: 803ead6000
    cmp byte [0x60ad], 0
; 0A1CD: 7506
    jne short 0xa1d5
; 0A1CF: 837c0400
    cmp word [si + 4], 0
; 0A1D3: 740c
    je short 0xa1e1
; 0A1D5: 800ead6080
    or byte [0x60ad], 0x80
; 0A1DA: b87100
    mov ax, 0x71
; 0A1DD: 880eae60
    mov byte [0x60ae], cl
; 0A1E1: 83c604
    add si, 4
; 0A1E4: 51
    push cx
; 0A1E5: 56
    push si
; 0A1E6: fe06b160
    inc byte [0x60b1]
; 0A1EA: e8a500
    call 0xa292
; 0A1ED: 5e
    pop si
; 0A1EE: 59
    pop cx
; 0A1EF: 41
    inc cx
; 0A1F0: 80f905
    cmp cl, 5
; 0A1F3: 72c8
    jb short 0xa1bd
; 0A1F5: eb21
    jmp short 0xa218
; 0A1F7: 803ead6000
    cmp byte [0x60ad], 0
; 0A1FC: 740d
    je short 0xa20b
; 0A1FE: b87100
    mov ax, 0x71
; 0A201: 880eae60
    mov byte [0x60ae], cl
; 0A205: fe06b160
    inc byte [0x60b1]
; 0A209: eb02
    jmp short 0xa20d
; 0A20B: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0A20D: 51
    push cx
; 0A20E: e88100
    call 0xa292
; 0A211: 59
    pop cx
; 0A212: 41
    inc cx
; 0A213: 80f905
    cmp cl, 5
; 0A216: 72f3
    jb short 0xa20b
; 0A218: 8b16ff5f
    mov dx, word [0x5fff]
; 0A21C: 8b1e0160
    mov bx, word [0x6001]
; 0A220: e9f400
    jmp near 0xa317
; 0A223: 8b2ee538
    mov bp, word [0x38e5]
; 0A227: 8b6e00
    mov bp, word [bp]
; 0A22A: c3
    ret
    db 0x80, 0x04, 0x10, 0xE9, 0x6E, 0xFF, 0xC6, 0x04, 0x00, 0xE9, 0x68, 0xFF, 0xB9, 0x04, 0x00, 0xEB    ; 0A22B:
    db 0x11, 0xB9, 0x03, 0x00, 0xEB, 0x0C, 0xB9, 0x02, 0x00, 0xEB, 0x07, 0xB9, 0x01, 0x00, 0xEB, 0x02    ; 0A23B:
    db 0x33, 0xC9, 0xE8, 0x0C, 0x00, 0x0B, 0xDB, 0x74, 0x07, 0xF6, 0xC4, 0x40, 0x75, 0x02, 0xFF, 0xE3    ; 0A24B:
    db 0xC3    ; 0A25B: "."

; 0A25C: 8b36e538
    mov si, word [0x38e5]
; 0A260: 8b34
    mov si, word [si]
; 0A262: 46
    inc si
; 0A263: 32ed
    db 0x32, 0xED    ; xor ch, ch [raw: NASM encoding differs]
; 0A265: 3a0eae60
    cmp cl, byte [0x60ae]
; 0A269: 7412
    je short 0xa27d
; 0A26B: ac
    lodsb
; 0A26C: 98
    db 0x98    ; cwde [raw: NASM encoding differs]
; 0A26D: 03f0
    db 0x03, 0xF0    ; add si, ax [raw: NASM encoding differs]
; 0A26F: 8bc1
    db 0x8B, 0xC1    ; mov ax, cx [raw: NASM encoding differs]
; 0A271: d1e0
    shl ax, 1
; 0A273: d1e0
    shl ax, 1
; 0A275: 03f0
    db 0x03, 0xF0    ; add si, ax [raw: NASM encoding differs]
; 0A277: 8b04
    mov ax, word [si]
; 0A279: 8b5c02
    mov bx, word [si + 2]
; 0A27C: c3
    ret
; 0A27D: b87100
    mov ax, 0x71
; 0A280: bb2ba0
    mov bx, 0xa02b
; 0A283: 803ead6000
    cmp byte [0x60ad], 0
; 0A288: 7807
    js short 0xa291
; 0A28A: bb31a0
    mov bx, 0xa031
; 0A28D: 7f02
    jg short 0xa291
; 0A28F: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 0A291: c3
    ret
; 0A292: ff36f05f
    push word [0x5ff0]
; 0A296: e857f3
    call 0x95f0
; 0A299: 803eaf6000
    cmp byte [0x60af], 0
; 0A29E: 7e03
    jle short 0xa2a3
; 0A2A0: e844f3
    call 0x95e7
; 0A2A3: e8ddfb
    call 0x9e83
; 0A2A6: 8bf0
    db 0x8B, 0xF0    ; mov si, ax [raw: NASM encoding differs]
; 0A2A8: b00e
    mov al, 0xe
; 0A2AA: f6e1
    mul cl
; 0A2AC: 8bf8
    db 0x8B, 0xF8    ; mov di, ax [raw: NASM encoding differs]
; 0A2AE: 81c74133
    add di, 0x3341
; 0A2B2: 8b5d02
    mov bx, word [di + 2]
; 0A2B5: 43
    inc bx
; 0A2B6: ba5d00
    mov dx, 0x5d
; 0A2B9: e8a0fb
    call 0x9e5c
; 0A2BC: c606fb5ff3
    mov byte [0x5ffb], 0xf3
; 0A2C1: 8065087f
    and byte [di + 8], 0x7f
; 0A2C5: 8bc6
    db 0x8B, 0xC6    ; mov ax, si [raw: NASM encoding differs]
; 0A2C7: 81e6ff3f
    and si, 0x3fff
; 0A2CB: 7424
    je short 0xa2f1
; 0A2CD: b0f5
    mov al, 0xf5
; 0A2CF: f6c440
    test ah, 0x40
; 0A2D2: 750e
    jne short 0xa2e2
; 0A2D4: 804d0880
    or byte [di + 8], 0x80
; 0A2D8: b0fa
    mov al, 0xfa
; 0A2DA: 0ae4
    db 0x0A, 0xE4    ; or ah, ah [raw: NASM encoding differs]
; 0A2DC: 7904
    jns short 0xa2e2
; 0A2DE: 8606fb5f
    xchg byte [0x5ffb], al
; 0A2E2: a2fa5f
    mov byte [0x5ffa], al
; 0A2E5: e82efb
    call 0x9e16
; 0A2E8: b020
    mov al, 0x20
; 0A2EA: ff16f03b
    call word [0x3bf0]
; 0A2EE: e8d0fc
    call 0x9fc1
; 0A2F1: e879fb
    call 0x9e6d
; 0A2F4: beb260
    mov si, 0x60b2
; 0A2F7: 8914
    mov word [si], dx
; 0A2F9: 895c02
    mov word [si + 2], bx
; 0A2FC: c74404e300
    mov word [si + 4], 0xe3
; 0A301: 83c307
    add bx, 7
; 0A304: 895c06
    mov word [si + 6], bx
; 0A307: a0fb5f
    mov al, byte [0x5ffb]
; 0A30A: 8e06f05f
    mov es, word [0x5ff0]
; 0A30E: ff1e2c44
    call far [0x442c]
; 0A312: 8f06f05f
    pop word [0x5ff0]
; 0A316: c3
    ret
; 0A317: 53
    push bx
; 0A318: 51
    push cx
; 0A319: 52
    push dx
; 0A31A: 56
    push si
; 0A31B: 57
    push di
; 0A31C: 55
    push bp
; 0A31D: 803eba5300
    cmp byte [0x53ba], 0
; 0A322: 7407
    je short 0xa32b
; 0A324: 8a0ebb53
    mov cl, byte [0x53bb]
; 0A328: e9af00
    jmp near 0xa3da
; 0A32B: e8f5fe
    call 0xa223
; 0A32E: 81fd5936
    cmp bp, 0x3659
; 0A332: 753e
    jne short 0xa372
; 0A334: 803ed21100
    cmp byte [0x11d2], 0
; 0A339: 7537
    jne short 0xa372
; 0A33B: bfe933
    mov di, 0x33e9
; 0A33E: 807d0800
    cmp byte [di + 8], 0
; 0A342: 7909
    jns short 0xa34d
; 0A344: e86601
    call 0xa4ad
; 0A347: 8b0ee253
    mov cx, word [0x53e2]
; 0A34B: 7207
    jb short 0xa354
; 0A34D: 55
    push bp
; 0A34E: e867d6
    call 0x79b8
; 0A351: 5d
    pop bp
; 0A352: 731e
    jae short 0xa372
; 0A354: 8be9
    db 0x8B, 0xE9    ; mov bp, cx [raw: NASM encoding differs]
; 0A356: 81c55000
    db 0x81, 0xC5, 0x50, 0x00    ; add bp, 0x50 [raw: NASM encoding differs]
; 0A35A: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 0A35C: e8fdfe
    call 0xa25c
; 0A35F: 3d6000
    db 0x3D, 0x60, 0x00    ; cmp ax, 0x60 [raw: NASM encoding differs]
; 0A362: 7201
    jb short 0xa365
; 0A364: 48
    dec ax
; 0A365: 3bc5
    db 0x3B, 0xC5    ; cmp ax, bp [raw: NASM encoding differs]
; 0A367: 7471
    je short 0xa3da
; 0A369: 41
    inc cx
; 0A36A: 3a0eb160
    cmp cl, byte [0x60b1]
; 0A36E: 72ec
    jb short 0xa35c
; 0A370: eb66
    jmp short 0xa3d8
; 0A372: 81fdc936
    cmp bp, 0x36c9
; 0A376: 7536
    jne short 0xa3ae
; 0A378: bfdb33
    mov di, 0x33db
; 0A37B: 807d0800
    cmp byte [di + 8], 0
; 0A37F: 790f
    jns short 0xa390
; 0A381: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 0A383: e82701
    call 0xa4ad
; 0A386: 7252
    jb short 0xa3da
; 0A388: bfe933
    mov di, 0x33e9
; 0A38B: e81f01
    call 0xa4ad
; 0A38E: 724a
    jb short 0xa3da
; 0A390: 803ef13300
    cmp byte [0x33f1], 0
; 0A395: 7917
    jns short 0xa3ae
; 0A397: bff733
    mov di, 0x33f7
; 0A39A: e81001
    call 0xa4ad
; 0A39D: b102
    mov cl, 2
; 0A39F: 7239
    jb short 0xa3da
; 0A3A1: e858d6
    call 0x79fc
; 0A3A4: 7308
    jae short 0xa3ae
; 0A3A6: 3b0ee253
    cmp cx, word [0x53e2]
; 0A3AA: b102
    mov cl, 2
; 0A3AC: 742c
    je short 0xa3da
; 0A3AE: 81fb9800
    cmp bx, 0x98
; 0A3B2: 7224
    jb short 0xa3d8
; 0A3B4: b1ff
    mov cl, 0xff
; 0A3B6: bf4133
    mov di, 0x3341
; 0A3B9: 3b15
    cmp dx, word [di]
; 0A3BB: 721d
    jb short 0xa3da
; 0A3BD: 3b5504
    cmp dx, word [di + 4]
; 0A3C0: 7318
    jae short 0xa3da
; 0A3C2: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 0A3C4: 3b5d02
    cmp bx, word [di + 2]
; 0A3C7: 760f
    jbe short 0xa3d8
; 0A3C9: 3b5d06
    cmp bx, word [di + 6]
; 0A3CC: 760c
    jbe short 0xa3da
; 0A3CE: 83c70e
    add di, 0xe
; 0A3D1: 41
    inc cx
; 0A3D2: 3a0eb160
    cmp cl, byte [0x60b1]
; 0A3D6: 72ec
    jb short 0xa3c4
; 0A3D8: b1ff
    mov cl, 0xff
; 0A3DA: 8ac1
    db 0x8A, 0xC1    ; mov al, cl [raw: NASM encoding differs]
; 0A3DC: 860eb060
    xchg byte [0x60b0], cl
; 0A3E0: 3ac1
    db 0x3A, 0xC1    ; cmp al, cl [raw: NASM encoding differs]
; 0A3E2: 7429
    je short 0xa40d
; 0A3E4: e83905
    call 0xa920
; 0A3E7: 0ac9
    db 0x0A, 0xC9    ; or cl, cl [raw: NASM encoding differs]
; 0A3E9: 780e
    js short 0xa3f9
; 0A3EB: 3a0eb160
    cmp cl, byte [0x60b1]
; 0A3EF: 7308
    jae short 0xa3f9
; 0A3F1: 50
    push ax
; 0A3F2: e867fe
    call 0xa25c
; 0A3F5: e89afe
    call 0xa292
; 0A3F8: 58
    pop ax
; 0A3F9: 3a06b160
    cmp al, byte [0x60b1]
; 0A3FD: 730b
    jae short 0xa40a
; 0A3FF: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 0A401: e858fe
    call 0xa25c
; 0A404: 80cc80
    or ah, 0x80
; 0A407: e888fe
    call 0xa292
; 0A40A: e82b05
    call 0xa938
; 0A40D: 5d
    pop bp
; 0A40E: 5f
    pop di
; 0A40F: 5e
    pop si
; 0A410: 5a
    pop dx
; 0A411: 59
    pop cx
; 0A412: 5b
    pop bx
; 0A413: c3
    ret
; 0A414: 53
    push bx
; 0A415: 52
    push dx
; 0A416: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 0A418: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 0A41A: e8fafe
    call 0xa317
; 0A41D: 5a
    pop dx
; 0A41E: 5b
    pop bx
; 0A41F: c3
    ret
; 0A420: f6450920
    test byte [di + 9], 0x20
; 0A424: 7416
    je short 0xa43c
; 0A426: 893e2960
    mov word [0x6029], di
; 0A42A: ff450a
    inc word [di + 0xa]
; 0A42D: 56
    push si
; 0A42E: 57
    push di
; 0A42F: 8bf7
    db 0x8B, 0xF7    ; mov si, di [raw: NASM encoding differs]
; 0A431: b90100
    mov cx, 1
; 0A434: e8ebfb
    call 0xa022
; 0A437: 5f
    pop di
; 0A438: 5e
    pop si
; 0A439: ff4d0a
    dec word [di + 0xa]
; 0A43C: c3
    ret
    db 0xE8, 0x37, 0x0C, 0x8B, 0x36, 0x29, 0x60, 0xB9, 0x01, 0x00, 0xE8, 0xD8, 0xFB, 0xE8, 0x3D, 0x0C    ; 0A43D:
    db 0xC3    ; 0A44D: "."

; 0A44E: a1123c
    mov ax, word [0x3c12]
; 0A451: bf9533
    mov di, 0x3395
; 0A454: 3d9c3c
    cmp ax, 0x3c9c
; 0A457: 7416
    je short 0xa46f
; 0A459: 83c70e
    add di, 0xe
; 0A45C: 3de03c
    cmp ax, 0x3ce0
; 0A45F: 740e
    je short 0xa46f
; 0A461: 83c70e
    add di, 0xe
; 0A464: 3d243d
    cmp ax, 0x3d24
; 0A467: 7406
    je short 0xa46f
; 0A469: 83c70e
    add di, 0xe
; 0A46C: 3d683d
    cmp ax, 0x3d68
; 0A46F: f9
    stc
; 0A470: c3
    ret
; 0A471: e8daff
    call 0xa44e
; 0A474: 7436
    je short 0xa4ac
; 0A476: bfcf32
    mov di, 0x32cf
; 0A479: 8b0d
    mov cx, word [di]
; 0A47B: 83c702
    add di, 2
; 0A47E: 803ee35100
    cmp byte [0x51e3], 0
; 0A483: 7406
    je short 0xa48b
; 0A485: b90500
    mov cx, 5
; 0A488: bf4133
    mov di, 0x3341
; 0A48B: 807d0800
    cmp byte [di + 8], 0
; 0A48F: 7915
    jns short 0xa4a6
; 0A491: 3b15
    cmp dx, word [di]
; 0A493: 7611
    jbe short 0xa4a6
; 0A495: 3b5504
    cmp dx, word [di + 4]
; 0A498: 730c
    jae short 0xa4a6
; 0A49A: 3b5d02
    cmp bx, word [di + 2]
; 0A49D: 7607
    jbe short 0xa4a6
; 0A49F: 4b
    dec bx
; 0A4A0: 3b5d06
    cmp bx, word [di + 6]
; 0A4A3: 43
    inc bx
; 0A4A4: 7206
    jb short 0xa4ac
; 0A4A6: 83c70e
    add di, 0xe
; 0A4A9: e2e0
    loop short 0xa48b
; 0A4AB: f8
    clc
; 0A4AC: c3
    ret
; 0A4AD: 3b15
    cmp dx, word [di]
; 0A4AF: 760e
    jbe short 0xa4bf
; 0A4B1: 3b5504
    cmp dx, word [di + 4]
; 0A4B4: 7309
    jae short 0xa4bf
; 0A4B6: 3b5d02
    cmp bx, word [di + 2]
; 0A4B9: 7604
    jbe short 0xa4bf
; 0A4BB: 3b5d06
    cmp bx, word [di + 6]
; 0A4BE: c3
    ret
; 0A4BF: f8
    clc
; 0A4C0: c3
    ret
; 0A4C1: beb534
    mov si, 0x34b5
; 0A4C4: eb14
    jmp short 0xa4da
; 0A4C6: 803ef25100
    cmp byte [0x51f2], 0
; 0A4CB: 75f4
    jne short 0xa4c1
; 0A4CD: be6134
    mov si, 0x3461
; 0A4D0: f606d21103
    test byte [0x11d2], 3
; 0A4D5: 7403
    je short 0xa4da
; 0A4D7: be5d35
    mov si, 0x355d
; 0A4DA: 1e
    push ds
; 0A4DB: 07
    pop es
; 0A4DC: bf8733
    mov di, 0x3387
; 0A4DF: b92a00
    mov cx, 0x2a
; 0A4E2: f3a5
    rep movsw
; 0A4E4: e80900
    call 0xa4f0
; 0A4E7: be8733
    mov si, 0x3387
; 0A4EA: b90600
    mov cx, 6
; 0A4ED: e932fb
    jmp near 0xa022
; 0A4F0: a1f732
    mov ax, word [0x32f7]
; 0A4F3: 2d0300
    db 0x2D, 0x03, 0x00    ; sub ax, 3 [raw: NASM encoding differs]
; 0A4F6: 3d0300
    db 0x3D, 0x03, 0x00    ; cmp ax, 3 [raw: NASM encoding differs]
; 0A4F9: 730d
    jae short 0xa508
; 0A4FB: befc3a
    mov si, 0x3afc
; 0A4FE: 8e06ee5f
    mov es, word [0x5fee]
; 0A502: b0f0
    mov al, 0xf0
; 0A504: ff1e2c44
    call far [0x442c]
; 0A508: c3
    ret
    db 0xBE, 0x21, 0x34, 0xE8, 0x32, 0x00    ; 0A509: ".!4.2."

; 0A50F: be0534
    mov si, 0x3405
; 0A512: b83e00
    mov ax, 0x3e
; 0A515: 89440a
    mov word [si + 0xa], ax
; 0A518: 894418
    mov word [si + 0x18], ax
; 0A51B: b90200
    mov cx, 2
; 0A51E: e801fb
    call 0xa022
; 0A521: be0534
    mov si, 0x3405
; 0A524: a0c210
    mov al, byte [0x10c2]
; 0A527: 98
    db 0x98    ; cwde [raw: NASM encoding differs]
; 0A528: 053f00
    db 0x05, 0x3F, 0x00    ; add ax, 0x3f [raw: NASM encoding differs]
; 0A52B: 89440a
    mov word [si + 0xa], ax
; 0A52E: a0c310
    mov al, byte [0x10c3]
; 0A531: 98
    db 0x98    ; cwde [raw: NASM encoding differs]
; 0A532: 053f00
    db 0x05, 0x3F, 0x00    ; add ax, 0x3f [raw: NASM encoding differs]
; 0A535: 894418
    mov word [si + 0x18], ax
; 0A538: b90200
    mov cx, 2
; 0A53B: e9e4fa
    jmp near 0xa022
; 0A53E: be5134
    mov si, 0x3451
; 0A541: 1e
    push ds
; 0A542: 07
    pop es
; 0A543: bfd932
    mov di, 0x32d9
; 0A546: b90400
    mov cx, 4
; 0A549: a5
    movsw
; 0A54A: a5
    movsw
; 0A54B: 83c70a
    add di, 0xa
; 0A54E: e2f9
    loop short 0xa549
; 0A550: bed132
    mov si, 0x32d1
; 0A553: b90300
    mov cx, 3
; 0A556: e9c9fa
    jmp near 0xa022
; 0A559: be4134
    mov si, 0x3441
; 0A55C: ebe3
    jmp short 0xa541
; 0A55E: be3134
    mov si, 0x3431
; 0A561: ebde
    jmp short 0xa541
; 0A563: a1bf54
    mov ax, word [0x54bf]
; 0A566: d1e0
    shl ax, 1
; 0A568: d1e0
    shl ax, 1
; 0A56A: 3a26ba60
    cmp ah, byte [0x60ba]
; 0A56E: 7450
    je short 0xa5c0
; 0A570: 8826ba60
    mov byte [0x60ba], ah
; 0A574: a11b39
    mov ax, word [0x391b]
; 0A577: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 0A579: 7445
    je short 0xa5c0
; 0A57B: 8b1ec210
    mov bx, word [0x10c2]
; 0A57F: 53
    push bx
; 0A580: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 0A582: 7408
    je short 0xa58c
; 0A584: fec8
    dec al
; 0A586: a801
    test al, 1
; 0A588: 7402
    je short 0xa58c
; 0A58A: b3ff
    mov bl, 0xff
; 0A58C: 0ae4
    db 0x0A, 0xE4    ; or ah, ah [raw: NASM encoding differs]
; 0A58E: 7409
    je short 0xa599
; 0A590: fecc
    dec ah
; 0A592: f6c401
    test ah, 1
; 0A595: 7402
    je short 0xa599
; 0A597: b7ff
    mov bh, 0xff
; 0A599: a31b39
    mov word [0x391b], ax
; 0A59C: 891ec210
    mov word [0x10c2], bx
; 0A5A0: 813ee9320000
    db 0x81, 0x3E, 0xE9, 0x32, 0x00, 0x00    ; cmp word [0x32e9], 0 [raw: NASM encoding differs]
; 0A5A6: 7514
    jne short 0xa5bc
; 0A5A8: ff360c3e
    push word [0x3e0c]
; 0A5AC: e8f1f0
    call 0x96a0
; 0A5AF: e86e03
    call 0xa920
; 0A5B2: e85aff
    call 0xa50f
; 0A5B5: e88003
    call 0xa938
; 0A5B8: 58
    pop ax
; 0A5B9: e8ebf0
    call 0x96a7
; 0A5BC: 8f06c210
    pop word [0x10c2]
; 0A5C0: c3
    ret
; 0A5C1: a1bf54
    mov ax, word [0x54bf]
; 0A5C4: a33160
    mov word [0x6031], ax
; 0A5C7: c606146000
    mov byte [0x6014], 0
; 0A5CC: e894ff
    call 0xa563
; 0A5CF: e82373
    call 0x18f5
; 0A5D2: e86a01
    call 0xa73f
; 0A5D5: e81a0c
    call 0xb1f2
; 0A5D8: a30000
    mov word [0], ax
; 0A5DB: 32c0
    db 0x32, 0xC0    ; xor al, al [raw: NASM encoding differs]
; 0A5DD: 86060e53
    xchg byte [0x530e], al
; 0A5E1: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 0A5E3: 7403
    je short 0xa5e8
; 0A5E5: e814a5
    call 0x4afc
; 0A5E8: 803e146000
    cmp byte [0x6014], 0
; 0A5ED: 7405
    je short 0xa5f4
; 0A5EF: e8fe00
    call 0xa6f0
; 0A5F2: eb06
    jmp short 0xa5fa
; 0A5F4: e80206
    call 0xabf9
; 0A5F7: e8bd02
    call 0xa8b7
; 0A5FA: e86f03
    call 0xa96c
; 0A5FD: 8bfa
    db 0x8B, 0xFA    ; mov di, dx [raw: NASM encoding differs]
; 0A5FF: 873e2b60
    xchg word [0x602b], di
; 0A603: 8bcb
    db 0x8B, 0xCB    ; mov cx, bx [raw: NASM encoding differs]
; 0A605: 870e2d60
    xchg word [0x602d], cx
; 0A609: 2bfa
    db 0x2B, 0xFA    ; sub di, dx [raw: NASM encoding differs]
; 0A60B: 2bcb
    db 0x2B, 0xCB    ; sub cx, bx [raw: NASM encoding differs]
; 0A60D: f7df
    neg di
; 0A60F: f7d9
    neg cx
; 0A611: 8b36003c
    mov si, word [0x3c00]
; 0A615: 250f00
    db 0x25, 0x0F, 0x00    ; and ax, 0xf [raw: NASM encoding differs]
; 0A618: 750d
    jne short 0xa627
; 0A61A: e8fafc
    call 0xa317
; 0A61D: 8bc1
    db 0x8B, 0xC1    ; mov ax, cx [raw: NASM encoding differs]
; 0A61F: 0bc7
    db 0x0B, 0xC7    ; or ax, di [raw: NASM encoding differs]
; 0A621: 7400
    je short 0xa623
; 0A623: ff14
    call word [si]
; 0A625: eba5
    jmp short 0xa5cc
; 0A627: 8b2ebf54
    mov bp, word [0x54bf]
; 0A62B: 892e2360
    mov word [0x6023], bp
; 0A62F: 803eba5300
    cmp byte [0x53ba], 0
; 0A634: 740e
    je short 0xa644
; 0A636: 2405
    and al, 5
; 0A638: 3c05
    cmp al, 5
; 0A63A: 752e
    jne short 0xa66a
; 0A63C: e8e102
    call 0xa920
; 0A63F: e8cb6f
    call 0x160d
; 0A642: eb88
    jmp short 0xa5cc
; 0A644: a805
    test al, 5
; 0A646: 7505
    jne short 0xa64d
; 0A648: 83c602
    add si, 2
; 0A64B: d1e8
    shr ax, 1
; 0A64D: 2405
    and al, 5
; 0A64F: fec8
    dec al
; 0A651: 7534
    jne short 0xa687
; 0A653: 8b2e2560
    mov bp, word [0x6025]
; 0A657: 0bed
    db 0x0B, 0xED    ; or bp, bp [raw: NASM encoding differs]
; 0A659: 7512
    jne short 0xa66d
; 0A65B: 8bc1
    db 0x8B, 0xC1    ; mov ax, cx [raw: NASM encoding differs]
; 0A65D: 0bc7
    db 0x0B, 0xC7    ; or ax, di [raw: NASM encoding differs]
; 0A65F: 7409
    je short 0xa66a
; 0A661: e8bc02
    call 0xa920
; 0A664: a0fe5f
    mov al, byte [0x5ffe]
; 0A667: ff540a
    call word [si + 0xa]
; 0A66A: e95fff
    jmp near 0xa5cc
; 0A66D: a1bf54
    mov ax, word [0x54bf]
; 0A670: 2b062760
    sub ax, word [0x6027]
; 0A674: 3d3200
    db 0x3D, 0x32, 0x00    ; cmp ax, 0x32 [raw: NASM encoding differs]
; 0A677: 72f1
    jb short 0xa66a
; 0A679: e8f5fd
    call 0xa471
; 0A67C: 73ec
    jae short 0xa66a
; 0A67E: 3bfd
    db 0x3B, 0xFD    ; cmp di, bp [raw: NASM encoding differs]
; 0A680: 75e8
    jne short 0xa66a
; 0A682: e89b02
    call 0xa920
; 0A685: eb3c
    jmp short 0xa6c3
; 0A687: e89602
    call 0xa920
; 0A68A: e81109
    call 0xaf9e
; 0A68D: 2c03
    sub al, 3
; 0A68F: 7441
    je short 0xa6d2
; 0A691: 3b36003c
    cmp si, word [0x3c00]
; 0A695: 750a
    jne short 0xa6a1
; 0A697: e8d7fd
    call 0xa471
; 0A69A: 720f
    jb short 0xa6ab
; 0A69C: 56
    push si
; 0A69D: e8c6d2
    call 0x7966
; 0A6A0: 5e
    pop si
; 0A6A1: a0fe5f
    mov al, byte [0x5ffe]
; 0A6A4: ff5402
    call word [si + 2]
; 0A6A7: e922ff
    jmp near 0xa5cc
; 0A6AA: c3
    ret
; 0A6AB: 893e2960
    mov word [0x6029], di
; 0A6AF: e86efd
    call 0xa420
; 0A6B2: f606bf3e60
    test byte [0x3ebf], 0x60
; 0A6B7: 750a
    jne short 0xa6c3
; 0A6B9: f6450940
    test byte [di + 9], 0x40
; 0A6BD: 7404
    je short 0xa6c3
; 0A6BF: 893e2560
    mov word [0x6025], di
; 0A6C3: a1bf54
    mov ax, word [0x54bf]
; 0A6C6: a32760
    mov word [0x6027], ax
; 0A6C9: a0fe5f
    mov al, byte [0x5ffe]
; 0A6CC: ff550c
    call word [di + 0xc]
; 0A6CF: e9fafe
    jmp near 0xa5cc
; 0A6D2: 8b3e2560
    mov di, word [0x6025]
; 0A6D6: c70625600000
    mov word [0x6025], 0
; 0A6DC: 0bff
    db 0x0B, 0xFF    ; or di, di [raw: NASM encoding differs]
; 0A6DE: 75e3
    jne short 0xa6c3
; 0A6E0: a0fe5f
    mov al, byte [0x5ffe]
; 0A6E3: ff5406
    call word [si + 6]
; 0A6E6: e9e3fe
    jmp near 0xa5cc
; 0A6E9: b8023c
    mov ax, 0x3c02
; 0A6EC: a3003c
    mov word [0x3c00], ax
; 0A6EF: c3
    ret
; 0A6F0: a1bf54
    mov ax, word [0x54bf]
; 0A6F3: 2a061360
    sub al, byte [0x6013]
; 0A6F7: 3c06
    cmp al, 6
; 0A6F9: 7241
    jb short 0xa73c
; 0A6FB: a1bf54
    mov ax, word [0x54bf]
; 0A6FE: a21360
    mov byte [0x6013], al
; 0A701: fe0e1460
    dec byte [0x6014]
; 0A705: 8b161560
    mov dx, word [0x6015]
; 0A709: 8b1e1760
    mov bx, word [0x6017]
; 0A70D: 2b16ff5f
    sub dx, word [0x5fff]
; 0A711: 7407
    je short 0xa71a
; 0A713: d1fa
    sar dx, 1
; 0A715: d1fa
    sar dx, 1
; 0A717: 80ca01
    or dl, 1
; 0A71A: 2b1e0160
    sub bx, word [0x6001]
; 0A71E: 7407
    je short 0xa727
; 0A720: d1fb
    sar bx, 1
; 0A722: d1fb
    sar bx, 1
; 0A724: 80cb01
    or bl, 1
; 0A727: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 0A729: 0bc2
    db 0x0B, 0xC2    ; or ax, dx [raw: NASM encoding differs]
; 0A72B: 7507
    jne short 0xa734
; 0A72D: c606146000
    mov byte [0x6014], 0
; 0A732: eb08
    jmp short 0xa73c
; 0A734: e8e300
    call 0xa81a
; 0A737: c606fd5f00
    mov byte [0x5ffd], 0
; 0A73C: e97801
    jmp near 0xa8b7
f_017E_A53F:
; 0A73F: e840de
    call 0x8582
; 0A742: a1bf54
    mov ax, word [0x54bf]
; 0A745: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 0A747: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 0A749: be3160
    mov si, 0x6031
; 0A74C: 870c
    xchg word [si], cx
; 0A74E: 2bd9
    db 0x2B, 0xD9    ; sub bx, cx [raw: NASM encoding differs]
; 0A750: 7420
    je short 0xa772
; 0A752: 8b4c02
    mov cx, word [si + 2]
; 0A755: e31b
    jcxz short 0xa772
; 0A757: 83c604
    add si, 4
; 0A75A: ad
    lodsw
; 0A75B: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 0A75D: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 0A75F: 0304
    add ax, word [si]
; 0A761: 3bc5
    db 0x3B, 0xC5    ; cmp ax, bp [raw: NASM encoding differs]
; 0A763: 730e
    jae short 0xa773
; 0A765: 8904
    mov word [si], ax
; 0A767: 83c604
    add si, 4
; 0A76A: e2ee
    loop short 0xa75a
; 0A76C: c7062f600000
    mov word [0x602f], 0
; 0A772: c3
    ret
; 0A773: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 0A775: f7f5
    div bp
; 0A777: 8914
    mov word [si], dx
; 0A779: 83ee02
    sub si, 2
; 0A77C: 53
    push bx
; 0A77D: 51
    push cx
; 0A77E: 56
    push si
; 0A77F: 89262f60
    mov word [0x602f], sp
; 0A783: ff5404
    call word [si + 4]
; 0A786: 5e
    pop si
; 0A787: 59
    pop cx
; 0A788: 5b
    pop bx
; 0A789: 83c606
    add si, 6
; 0A78C: e2cc
    loop short 0xa75a
; 0A78E: ebdc
    jmp short 0xa76c
f_017E_A590:
; 0A790: 1e
    push ds
; 0A791: 07
    pop es
; 0A792: bf3360
    mov di, 0x6033
; 0A795: 8b05
    mov ax, word [di]
; 0A797: 40
    inc ax
; 0A798: 3d1400
    db 0x3D, 0x14, 0x00    ; cmp ax, 0x14 [raw: NASM encoding differs]
; 0A79B: 7720
    ja short 0xa7bd
; 0A79D: ab
    stosw
; 0A79E: 48
    dec ax
; 0A79F: 03c0
    db 0x03, 0xC0    ; add ax, ax [raw: NASM encoding differs]
; 0A7A1: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 0A7A3: 03c0
    db 0x03, 0xC0    ; add ax, ax [raw: NASM encoding differs]
; 0A7A5: 03c3
    db 0x03, 0xC3    ; add ax, bx [raw: NASM encoding differs]
; 0A7A7: 03f8
    db 0x03, 0xF8    ; add di, ax [raw: NASM encoding differs]
; 0A7A9: 8bc5
    db 0x8B, 0xC5    ; mov ax, bp [raw: NASM encoding differs]
; 0A7AB: ab
    stosw
; 0A7AC: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0A7AE: ab
    stosw
; 0A7AF: 8bc6
    db 0x8B, 0xC6    ; mov ax, si [raw: NASM encoding differs]
; 0A7B1: ab
    stosw
; 0A7B2: 8b2e2f60
    mov bp, word [0x602f]
; 0A7B6: 0bed
    db 0x0B, 0xED    ; or bp, bp [raw: NASM encoding differs]
; 0A7B8: 7403
    je short 0xa7bd
; 0A7BA: ff4602
    inc word [bp + 2]
; 0A7BD: c3
    ret
f_017E_A5BE:
; 0A7BE: c70633600000
    mov word [0x6033], 0
; 0A7C4: c606e15100
    mov byte [0x51e1], 0
; 0A7C9: c3
    ret
f_017E_A5CA:
; 0A7CA: bf3360
    mov di, 0x6033
; 0A7CD: 8b0d
    mov cx, word [di]
; 0A7CF: e30c
    jcxz short 0xa7dd
; 0A7D1: 83c706
    add di, 6
; 0A7D4: 3935
    cmp word [di], si
; 0A7D6: 7406
    je short 0xa7de
; 0A7D8: 83c706
    add di, 6
; 0A7DB: e2f7
    loop short 0xa7d4
; 0A7DD: c3
    ret
; 0A7DE: 83ef04
    sub di, 4
; 0A7E1: ff0e3360
    dec word [0x6033]
; 0A7E5: 8b2e2f60
    mov bp, word [0x602f]
; 0A7E9: 0bed
    db 0x0B, 0xED    ; or bp, bp [raw: NASM encoding differs]
; 0A7EB: 740e
    je short 0xa7fb
; 0A7ED: 3b7e00
    cmp di, word [bp]
; 0A7F0: 7706
    ja short 0xa7f8
; 0A7F2: 836e0006
    sub word [bp], 6
; 0A7F6: eb03
    jmp short 0xa7fb
; 0A7F8: ff4e02
    dec word [bp + 2]
; 0A7FB: 49
    dec cx
; 0A7FC: 74df
    je short 0xa7dd
; 0A7FE: 8bc1
    db 0x8B, 0xC1    ; mov ax, cx [raw: NASM encoding differs]
; 0A800: 03c9
    db 0x03, 0xC9    ; add cx, cx [raw: NASM encoding differs]
; 0A802: 03c8
    db 0x03, 0xC8    ; add cx, ax [raw: NASM encoding differs]
; 0A804: 8bf7
    db 0x8B, 0xF7    ; mov si, di [raw: NASM encoding differs]
; 0A806: 83c606
    add si, 6
; 0A809: 1e
    push ds
; 0A80A: 07
    pop es
; 0A80B: f3a5
    rep movsw
; 0A80D: c3
    ret
; 0A80E: c70621600000
    mov word [0x6021], 0
; 0A814: c3
    ret
; 0A815: 89362160
    mov word [0x6021], si
; 0A819: c3
    ret
; 0A81A: be0360
    mov si, 0x6003
; 0A81D: a1ff5f
    mov ax, word [0x5fff]
; 0A820: 03c2
    db 0x03, 0xC2    ; add ax, dx [raw: NASM encoding differs]
; 0A822: 3b04
    cmp ax, word [si]
; 0A824: 7d02
    jge short 0xa828
; 0A826: 8b04
    mov ax, word [si]
; 0A828: 83c602
    add si, 2
; 0A82B: 3b04
    cmp ax, word [si]
; 0A82D: 7e02
    jle short 0xa831
; 0A82F: 8b04
    mov ax, word [si]
; 0A831: a3ff5f
    mov word [0x5fff], ax
; 0A834: 83c602
    add si, 2
; 0A837: a10160
    mov ax, word [0x6001]
; 0A83A: 03c3
    db 0x03, 0xC3    ; add ax, bx [raw: NASM encoding differs]
; 0A83C: 3b04
    cmp ax, word [si]
; 0A83E: 7d02
    jge short 0xa842
; 0A840: 8b04
    mov ax, word [si]
; 0A842: 83c602
    add si, 2
; 0A845: 3b04
    cmp ax, word [si]
; 0A847: 7e02
    jle short 0xa84b
; 0A849: 8b04
    mov ax, word [si]
; 0A84B: a30160
    mov word [0x6001], ax
f_017E_A64E:
; 0A84E: f606bf3e10
    test byte [0x3ebf], 0x10
; 0A853: 7518
    jne short 0xa86d
; 0A855: a1ff5f
    mov ax, word [0x5fff]
; 0A858: 8b160160
    mov dx, word [0x6001]
; 0A85C: 8b0e103c
    mov cx, word [0x3c10]
; 0A860: d3e0
    shl ax, cl
; 0A862: 8acd
    db 0x8A, 0xCD    ; mov cl, ch [raw: NASM encoding differs]
; 0A864: d3e2
    shl dx, cl
; 0A866: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 0A868: b80400
    mov ax, 4
; 0A86B: cd33
    int 0x33
; 0A86D: c3
    ret
f_017E_A66E:
; 0A86E: e8af00
    call 0xa920
; 0A871: 8916ff5f
    mov word [0x5fff], dx
; 0A875: 891e0160
    mov word [0x6001], bx
; 0A879: e8d2ff
    call 0xa84e
; 0A87C: e9b900
    jmp near 0xa938
f_017E_A67F:
; 0A87F: bf0360
    mov di, 0x6003
; 0A882: 890d
    mov word [di], cx
; 0A884: 895502
    mov word [di + 2], dx
; 0A887: 894504
    mov word [di + 4], ax
; 0A88A: 895d06
    mov word [di + 6], bx
; 0A88D: f606bf3e10
    test byte [0x3ebf], 0x10
; 0A892: 751a
    jne short 0xa8ae
; 0A894: 50
    push ax
; 0A895: 53
    push bx
; 0A896: a0103c
    mov al, byte [0x3c10]
; 0A899: e81300
    call 0xa8af
; 0A89C: b80700
    mov ax, 7
; 0A89F: cd33
    int 0x33
; 0A8A1: 5a
    pop dx
; 0A8A2: 59
    pop cx
; 0A8A3: a0113c
    mov al, byte [0x3c11]
; 0A8A6: e80600
    call 0xa8af
; 0A8A9: b80800
    mov ax, 8
; 0A8AC: cd33
    int 0x33
; 0A8AE: c3
    ret
f_017E_A6AF:
; 0A8AF: 91
    xchg cx, ax
; 0A8B0: d3e0
    shl ax, cl
; 0A8B2: d3e2
    shl dx, cl
; 0A8B4: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 0A8B6: c3
    ret
; 0A8B7: e83a07
    call 0xaff4
; 0A8BA: a1fd5f
    mov ax, word [0x5ffd]
; 0A8BD: 2403
    and al, 3
; 0A8BF: a2fe5f
    mov byte [0x5ffe], al
; 0A8C2: 32e0
    db 0x32, 0xE0    ; xor ah, al [raw: NASM encoding differs]
; 0A8C4: 02e4
    db 0x02, 0xE4    ; add ah, ah [raw: NASM encoding differs]
; 0A8C6: 02e4
    db 0x02, 0xE4    ; add ah, ah [raw: NASM encoding differs]
; 0A8C8: 0ac4
    db 0x0A, 0xC4    ; or al, ah [raw: NASM encoding differs]
; 0A8CA: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 0A8CC: 8b16ff5f
    mov dx, word [0x5fff]
; 0A8D0: 8b1e0160
    mov bx, word [0x6001]
; 0A8D4: c3
    ret
; 0A8D5: 803e106000
    cmp byte [0x6010], 0
; 0A8DA: 793d
    jns short 0xa919
; 0A8DC: fe061060
    inc byte [0x6010]
; 0A8E0: eb56
    jmp short 0xa938
f_017E_A6E2:
; 0A8E2: 803e0f6000
    cmp byte [0x600f], 0
; 0A8E7: 7830
    js short 0xa919
; 0A8E9: 53
    push bx
; 0A8EA: 52
    push dx
; 0A8EB: 8b1e123c
    mov bx, word [0x3c12]
; 0A8EF: 8b160b60
    mov dx, word [0x600b]
; 0A8F3: 2b17
    sub dx, word [bx]
; 0A8F5: 8b5f02
    mov bx, word [bx + 2]
; 0A8F8: f7db
    neg bx
; 0A8FA: 031e0d60
    add bx, word [0x600d]
; 0A8FE: 3b5404
    cmp dx, word [si + 4]
; 0A901: 7d14
    jge short 0xa917
; 0A903: 3b5c06
    cmp bx, word [si + 6]
; 0A906: 7d0f
    jge short 0xa917
; 0A908: 83c210
    add dx, 0x10
; 0A90B: 3b14
    cmp dx, word [si]
; 0A90D: 7e08
    jle short 0xa917
; 0A90F: 83c310
    add bx, 0x10
; 0A912: 3b5c02
    cmp bx, word [si + 2]
; 0A915: 7f03
    jg short 0xa91a
; 0A917: 5a
    pop dx
; 0A918: 5b
    pop bx
; 0A919: c3
    ret
; 0A91A: 5a
    pop dx
; 0A91B: 5b
    pop bx
; 0A91C: fe0e1060
    dec byte [0x6010]
f_017E_A720:
; 0A920: 50
    push ax
; 0A921: a00f60
    mov al, byte [0x600f]
; 0A924: fe0e0f60
    dec byte [0x600f]
; 0A928: 7804
    js short 0xa92e
; 0A92A: fe060f60
    inc byte [0x600f]
; 0A92E: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 0A930: 7804
    js short 0xa936
; 0A932: ff1e1444
    call far [0x4414]
; 0A936: 58
    pop ax
; 0A937: c3
    ret
; 0A938: fe060f60
    inc byte [0x600f]
; 0A93C: 7828
    js short 0xa966
; 0A93E: 7527
    jne short 0xa967
; 0A940: 50
    push ax
; 0A941: 53
    push bx
; 0A942: 51
    push cx
; 0A943: 52
    push dx
; 0A944: 56
    push si
; 0A945: 57
    push di
; 0A946: 55
    push bp
; 0A947: 8b16ff5f
    mov dx, word [0x5fff]
; 0A94B: 8b1e0160
    mov bx, word [0x6001]
; 0A94F: 89160b60
    mov word [0x600b], dx
; 0A953: 891e0d60
    mov word [0x600d], bx
; 0A957: 8b36123c
    mov si, word [0x3c12]
; 0A95B: ff1e1044
    call far [0x4410]
; 0A95F: 5d
    pop bp
; 0A960: 5f
    pop di
; 0A961: 5e
    pop si
; 0A962: 5a
    pop dx
; 0A963: 59
    pop cx
; 0A964: 5b
    pop bx
; 0A965: 58
    pop ax
; 0A966: c3
    ret
; 0A967: fe0e0f60
    dec byte [0x600f]
; 0A96B: c3
    ret
; 0A96C: 50
    push ax
; 0A96D: 53
    push bx
; 0A96E: 51
    push cx
; 0A96F: 52
    push dx
; 0A970: 56
    push si
; 0A971: 57
    push di
; 0A972: 55
    push bp
; 0A973: 8b16ff5f
    mov dx, word [0x5fff]
; 0A977: 8b1e0160
    mov bx, word [0x6001]
; 0A97B: e83800
    call 0xa9b6
; 0A97E: 8bf5
    db 0x8B, 0xF5    ; mov si, bp [raw: NASM encoding differs]
; 0A980: 872e123c
    xchg word [0x3c12], bp
; 0A984: 32c0
    db 0x32, 0xC0    ; xor al, al [raw: NASM encoding differs]
; 0A986: 86060f60
    xchg byte [0x600f], al
; 0A98A: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 0A98C: 7814
    js short 0xa9a2
; 0A98E: 3b160b60
    cmp dx, word [0x600b]
; 0A992: 750a
    jne short 0xa99e
; 0A994: 3b1e0d60
    cmp bx, word [0x600d]
; 0A998: 7504
    jne short 0xa99e
; 0A99A: 3bf5
    db 0x3B, 0xF5    ; cmp si, bp [raw: NASM encoding differs]
; 0A99C: 7410
    je short 0xa9ae
; 0A99E: ff1e1444
    call far [0x4414]
; 0A9A2: 89160b60
    mov word [0x600b], dx
; 0A9A6: 891e0d60
    mov word [0x600d], bx
; 0A9AA: ff1e1044
    call far [0x4410]
; 0A9AE: 5d
    pop bp
; 0A9AF: 5f
    pop di
; 0A9B0: 5e
    pop si
; 0A9B1: 5a
    pop dx
; 0A9B2: 59
    pop cx
; 0A9B3: 5b
    pop bx
; 0A9B4: 58
    pop ax
; 0A9B5: c3
    ret
; 0A9B6: 8b3e2160
    mov di, word [0x6021]
; 0A9BA: 0bff
    db 0x0B, 0xFF    ; or di, di [raw: NASM encoding differs]
; 0A9BC: 743c
    je short 0xa9fa
; 0A9BE: e8ecfa
    call 0xa4ad
; 0A9C1: bd583c
    mov bp, 0x3c58
; 0A9C4: 7237
    jb short 0xa9fd
; 0A9C6: 52
    push dx
; 0A9C7: 83c210
    add dx, 0x10
; 0A9CA: e8e0fa
    call 0xa4ad
; 0A9CD: 5a
    pop dx
; 0A9CE: bd683d
    mov bp, 0x3d68
; 0A9D1: 722a
    jb short 0xa9fd
; 0A9D3: 52
    push dx
; 0A9D4: 83ea10
    sub dx, 0x10
; 0A9D7: e8d3fa
    call 0xa4ad
; 0A9DA: 5a
    pop dx
; 0A9DB: bde03c
    mov bp, 0x3ce0
; 0A9DE: 721d
    jb short 0xa9fd
; 0A9E0: 53
    push bx
; 0A9E1: 83c30b
    add bx, 0xb
; 0A9E4: e8c6fa
    call 0xa4ad
; 0A9E7: 5b
    pop bx
; 0A9E8: bd9c3c
    mov bp, 0x3c9c
; 0A9EB: 7210
    jb short 0xa9fd
; 0A9ED: 53
    push bx
; 0A9EE: 83eb0b
    sub bx, 0xb
; 0A9F1: e8b9fa
    call 0xa4ad
; 0A9F4: 5b
    pop bx
; 0A9F5: bd243d
    mov bp, 0x3d24
; 0A9F8: 7203
    jb short 0xa9fd
; 0A9FA: bd143c
    mov bp, 0x3c14
; 0A9FD: c3
    ret

; ==========================================================================
; zero padding
; file 0x0A9FE..0x0AA05 (017E:A7FE..A805) is 8 zero bytes - unused/padding region.
; ==========================================================================

    times 0x8 db 0x00    ; 0A9FE..0AA05 zeros

; 0AA06: ba0102
    mov dx, 0x201
; 0AA09: 9c
    pushf
; 0AA0A: fa
    cli
; 0AA0B: ee
    out dx, al
; 0AA0C: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 0AA0E: 8bcb
    db 0x8B, 0xCB    ; mov cx, bx [raw: NASM encoding differs]
; 0AA10: bf0008
    mov di, 0x800
; 0AA13: ec
    in al, dx
; 0AA14: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 0AA16: d0ec
    shr ah, 1
; 0AA18: 250101
    and ax, 0x101
; 0AA1B: 7412
    je short 0xaa2f
; 0AA1D: 02c8
    db 0x02, 0xC8    ; add cl, al [raw: NASM encoding differs]
; 0AA1F: 80d500
    adc ch, 0
; 0AA22: 02dc
    db 0x02, 0xDC    ; add bl, ah [raw: NASM encoding differs]
; 0AA24: 80d700
    adc bh, 0
; 0AA27: 4f
    dec di
; 0AA28: 75e9
    jne short 0xaa13
; 0AA2A: 8026bf3ef7
    and byte [0x3ebf], 0xf7
; 0AA2F: ec
    in al, dx
; 0AA30: 9d
    popf
; 0AA31: 8bd1
    db 0x8B, 0xD1    ; mov dx, cx [raw: NASM encoding differs]
; 0AA33: f6d0
    not al
; 0AA35: c3
    ret
; 0AA36: e8cdff
    call 0xaa06
; 0AA39: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 0AA3B: 32c0
    db 0x32, 0xC0    ; xor al, al [raw: NASM encoding differs]
; 0AA3D: f6c430
    test ah, 0x30
; 0AA40: 7402
    je short 0xaa44
; 0AA42: f6d0
    not al
; 0AA44: a22955
    mov byte [0x5529], al
; 0AA47: b8ff00
    mov ax, 0xff
; 0AA4A: 2e3b16fea7
    cmp dx, word cs:[0xa7fe]
; 0AA4F: 7704
    ja short 0xaa55
; 0AA51: 86e0
    db 0x86, 0xE0    ; xchg al, ah [raw: NASM encoding differs]
; 0AA53: eb09
    jmp short 0xaa5e
; 0AA55: 2e3b1600a8
    cmp dx, word cs:[0xa800]
; 0AA5A: 7302
    jae short 0xaa5e
; 0AA5C: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0AA5E: a22455
    mov byte [0x5524], al
; 0AA61: 88262255
    mov byte [0x5522], ah
; 0AA65: b8ff00
    mov ax, 0xff
; 0AA68: 2e3b1e02a8
    cmp bx, word cs:[0xa802]
; 0AA6D: 7704
    ja short 0xaa73
; 0AA6F: 86c4
    db 0x86, 0xC4    ; xchg ah, al [raw: NASM encoding differs]
; 0AA71: eb09
    jmp short 0xaa7c
; 0AA73: 2e3b1e04a8
    cmp bx, word cs:[0xa804]
; 0AA78: 7302
    jae short 0xaa7c
; 0AA7A: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0AA7C: a22755
    mov byte [0x5527], al
; 0AA7F: 88261f55
    mov byte [0x551f], ah
; 0AA83: c3
    ret
    db 0x32, 0xC0, 0x86, 0x06, 0x2B, 0x55, 0x0A, 0xC0, 0xC3    ; 0AA84:

f_017E_A88D:
; 0AA8D: e8f900
    call 0xab89
; 0AA90: 7442
    je short 0xaad4
; 0AA92: 803e2b5500
    cmp byte [0x552b], 0
; 0AA97: 753b
    jne short 0xaad4
; 0AA99: f606bf3e10
    test byte [0x3ebf], 0x10
; 0AA9E: 7510
    jne short 0xaab0
; 0AAA0: b80300
    mov ax, 3
; 0AAA3: cd33
    int 0x33
; 0AAA5: 87de
    db 0x87, 0xDE    ; xchg si, bx [raw: NASM encoding differs]
; 0AAA7: 33de
    db 0x33, 0xDE    ; xor bx, si [raw: NASM encoding differs]
; 0AAA9: 23de
    db 0x23, 0xDE    ; and bx, si [raw: NASM encoding differs]
; 0AAAB: 80e307
    and bl, 7
; 0AAAE: 7524
    jne short 0xaad4
; 0AAB0: f606bf3e08
    test byte [0x3ebf], 8
; 0AAB5: 740e
    je short 0xaac5
; 0AAB7: 57
    push di
; 0AAB8: e84bff
    call 0xaa06
; 0AABB: 5f
    pop di
; 0AABC: 97
    xchg di, ax
; 0AABD: 33c7
    db 0x33, 0xC7    ; xor ax, di [raw: NASM encoding differs]
; 0AABF: 23c7
    db 0x23, 0xC7    ; and ax, di [raw: NASM encoding differs]
; 0AAC1: 2430
    and al, 0x30
; 0AAC3: 750f
    jne short 0xaad4
; 0AAC5: 56
    push si
; 0AAC6: 57
    push di
; 0AAC7: e82807
    call 0xb1f2
; 0AACA: a30000
    mov word [0], ax
; 0AACD: e86ffc
    call 0xa73f
; 0AAD0: 5f
    pop di
; 0AAD1: 5e
    pop si
; 0AAD2: f8
    clc
; 0AAD3: c3
    ret
; 0AAD4: f9
    stc
; 0AAD5: c3
    ret
f_017E_A8D6:
; 0AAD6: e89e05
    call 0xb077
; 0AAD9: 50
    push ax
; 0AADA: c6062b5500
    mov byte [0x552b], 0
; 0AADF: 803e773900
    cmp byte [0x3977], 0
; 0AAE4: 7506
    jne short 0xaaec
; 0AAE6: e82bf9
    call 0xa414
; 0AAE9: e8cc04
    call 0xafb8
; 0AAEC: beffff
    mov si, 0xffff
; 0AAEF: 8bfe
    db 0x8B, 0xFE    ; mov di, si [raw: NASM encoding differs]
; 0AAF1: 59
    pop cx
; 0AAF2: ff36bf54
    push word [0x54bf]
; 0AAF6: 51
    push cx
; 0AAF7: e893ff
    call 0xaa8d
; 0AAFA: 59
    pop cx
; 0AAFB: 58
    pop ax
; 0AAFC: 720f
    jb short 0xab0d
; 0AAFE: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 0AB00: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 0AB02: 362b06bf54
    sub ax, word ss:[0x54bf]
; 0AB07: 74f7
    je short 0xab00
; 0AB09: 03c8
    db 0x03, 0xC8    ; add cx, ax [raw: NASM encoding differs]
; 0AB0B: 72e5
    jb short 0xaaf2
; 0AB0D: e87300
    call 0xab83
; 0AB10: 803e773900
    cmp byte [0x3977], 0
; 0AB15: 7503
    jne short 0xab1a
; 0AB17: e8c204
    call 0xafdc
; 0AB1A: e86d05
    call 0xb08a
; 0AB1D: 803e2c5501
    cmp byte [0x552c], 1
; 0AB22: f5
    cmc
; 0AB23: c3
    ret
f_017E_A924:
; 0AB24: 803ee35f00
    cmp byte [0x5fe3], 0
; 0AB29: 79ab
    jns short 0xaad6
; 0AB2B: f8
    clc
; 0AB2C: c3
    ret
f_017E_A92D:
; 0AB2D: 803ee35f00
    cmp byte [0x5fe3], 0
; 0AB32: 79f7
    jns short 0xab2b
; 0AB34: e84005
    call 0xb077
; 0AB37: c6062b5500
    mov byte [0x552b], 0
; 0AB3C: beffff
    mov si, 0xffff
; 0AB3F: 8bfe
    db 0x8B, 0xFE    ; mov di, si [raw: NASM encoding differs]
; 0AB41: ff36bf54
    push word [0x54bf]
; 0AB45: b86000
    mov ax, 0x60
; 0AB48: 2b06e65f
    sub ax, word [0x5fe6]
; 0AB4C: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 0AB4E: b206
    mov dl, 6
; 0AB50: f6f2
    div dl
; 0AB52: 240f
    and al, 0xf
; 0AB54: 8b16e45f
    mov dx, word [0x5fe4]
; 0AB58: d1e2
    shl dx, 1
; 0AB5A: d1e2
    shl dx, 1
; 0AB5C: d1e2
    shl dx, 1
; 0AB5E: d1e2
    shl dx, 1
; 0AB60: 0ad0
    db 0x0A, 0xD0    ; or dl, al [raw: NASM encoding differs]
; 0AB62: 3bda
    db 0x3B, 0xDA    ; cmp bx, dx [raw: NASM encoding differs]
; 0AB64: 58
    pop ax
; 0AB65: 76a6
    jbe short 0xab0d
; 0AB67: 50
    push ax
; 0AB68: 53
    push bx
; 0AB69: e821ff
    call 0xaa8d
; 0AB6C: 5b
    pop bx
; 0AB6D: 58
    pop ax
; 0AB6E: 730a
    jae short 0xab7a
; 0AB70: 803e2c5501
    cmp byte [0x552c], 1
; 0AB75: 7396
    jae short 0xab0d
; 0AB77: e80900
    call 0xab83
; 0AB7A: 363b06bf54
    cmp ax, word ss:[0x54bf]
; 0AB7F: 74f9
    je short 0xab7a
; 0AB81: ebbe
    jmp short 0xab41
f_017E_A983:
; 0AB83: c6062b5500
    mov byte [0x552b], 0
; 0AB88: c3
    ret
f_017E_A989:
; 0AB89: c6062c5500
    mov byte [0x552c], 0
; 0AB8E: 803e2b5501
    cmp byte [0x552b], 1
; 0AB93: 7507
    jne short 0xab9c
; 0AB95: c6062c5501
    mov byte [0x552c], 1
; 0AB9A: ebe7
    jmp short 0xab83
; 0AB9C: c3
    ret
    db 0xE8, 0xE4, 0xFE, 0x75, 0xFB, 0xE9, 0x5E, 0x10, 0x32, 0xE4, 0xCD, 0x16, 0xB4, 0x01, 0xCD, 0x16    ; 0AB9D:
    db 0x75, 0xF6, 0xC3, 0xE8, 0xD1, 0xFE, 0x74, 0xFB, 0xC3, 0xA1, 0xFF, 0x54, 0x0B, 0xC0, 0x74, 0x39    ; 0ABAD:
    db 0x80, 0x3E, 0xC3, 0x54, 0x00, 0x74, 0x32, 0xC6, 0x06, 0xC3, 0x54, 0x00, 0xFF, 0x36, 0xFD, 0x5F    ; 0ABBD:
    db 0xFF, 0x36, 0xFF, 0x5F, 0xFF, 0x36, 0x01, 0x60, 0xFF, 0x36, 0xBF, 0x54, 0xE8, 0xC1, 0xFF, 0xE8    ; 0ABCD:
    db 0xD1, 0xFF, 0xE8, 0xBB, 0xFF, 0x8F, 0x06, 0xBF, 0x54, 0x8F, 0x06, 0x01, 0x60, 0x8F, 0x06, 0xFF    ; 0ABDD:
    db 0x5F, 0x8F, 0x06, 0xFD, 0x5F, 0xFE, 0x0E, 0xC3, 0x54    ; 0ABED:

; 0ABF6: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0ABF8: c3
    ret
; 0ABF9: f606bf3e40
    test byte [0x3ebf], 0x40
; 0ABFE: 75f6
    jne short 0xabf6
; 0AC00: f606bf3e10
    test byte [0x3ebf], 0x10
; 0AC05: 751f
    jne short 0xac26
; 0AC07: b80300
    mov ax, 3
; 0AC0A: cd33
    int 0x33
; 0AC0C: 8bc1
    db 0x8B, 0xC1    ; mov ax, cx [raw: NASM encoding differs]
; 0AC0E: 8b0e103c
    mov cx, word [0x3c10]
; 0AC12: d3e8
    shr ax, cl
; 0AC14: 8acd
    db 0x8A, 0xCD    ; mov cl, ch [raw: NASM encoding differs]
; 0AC16: d3ea
    shr dx, cl
; 0AC18: 8bc8
    db 0x8B, 0xC8    ; mov cx, ax [raw: NASM encoding differs]
; 0AC1A: 8ac3
    db 0x8A, 0xC3    ; mov al, bl [raw: NASM encoding differs]
; 0AC1C: 2403
    and al, 3
; 0AC1E: 890eff5f
    mov word [0x5fff], cx
; 0AC22: 89160160
    mov word [0x6001], dx
; 0AC26: a2fd5f
    mov byte [0x5ffd], al
; 0AC29: f606bf3e08
    test byte [0x3ebf], 8
; 0AC2E: 7403
    je short 0xac33
; 0AC30: e803fe
    call 0xaa36
; 0AC33: be0b55
    mov si, 0x550b
; 0AC36: 8b3e1160
    mov di, word [0x6011]
; 0AC3A: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 0AC3C: 8bda
    db 0x8B, 0xDA    ; mov bx, dx [raw: NASM encoding differs]
; 0AC3E: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 0AC40: b90d00
    mov cx, 0xd
; 0AC43: ac
    lodsb
; 0AC44: 0a4412
    or al, byte [si + 0x12]
; 0AC47: 7408
    je short 0xac51
; 0AC49: 0a25
    or ah, byte [di]
; 0AC4B: 035502
    add dx, word [di + 2]
; 0AC4E: 035d04
    add bx, word [di + 4]
; 0AC51: 83c706
    add di, 6
; 0AC54: e2ed
    loop short 0xac43
; 0AC56: a0fd54
    mov al, byte [0x54fd]
; 0AC59: 0a06e054
    or al, byte [0x54e0]
; 0AC5D: 0a062955
    or al, byte [0x5529]
; 0AC61: 2401
    and al, 1
; 0AC63: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 0AC65: 86062060
    xchg byte [0x6020], al
; 0AC69: f6d0
    not al
; 0AC6B: 2206fd5f
    and al, byte [0x5ffd]
; 0AC6F: 0ac4
    db 0x0A, 0xC4    ; or al, ah [raw: NASM encoding differs]
; 0AC71: a2fd5f
    mov byte [0x5ffd], al
; 0AC74: 8bc2
    db 0x8B, 0xC2    ; mov ax, dx [raw: NASM encoding differs]
; 0AC76: 0bc3
    db 0x0B, 0xC3    ; or ax, bx [raw: NASM encoding differs]
; 0AC78: 751a
    jne short 0xac94
; 0AC7A: a31a60
    mov word [0x601a], ax
; 0AC7D: a31c60
    mov word [0x601c], ax
; 0AC80: a31e60
    mov word [0x601e], ax
; 0AC83: c3
    ret
    db 0x24, 0xAC, 0xF1, 0xAB, 0x4D, 0xAC, 0x3B, 0xAC, 0x0E, 0xAC, 0x45, 0xAC, 0x14, 0xAC, 0x1D, 0xAC    ; 0AC84:

; 0AC94: 803ee154ff
    cmp byte [0x54e1], 0xff
; 0AC99: 7503
    jne short 0xac9e
; 0AC9B: e9b501
    jmp near 0xae53
; 0AC9E: bf86aa
    mov di, 0xaa86
; 0ACA1: 0ad2
    db 0x0A, 0xD2    ; or dl, dl [raw: NASM encoding differs]
; 0ACA3: 7413
    je short 0xacb8
; 0ACA5: 7903
    jns short 0xacaa
; 0ACA7: 83c706
    add di, 6
; 0ACAA: 0adb
    db 0x0A, 0xDB    ; or bl, bl [raw: NASM encoding differs]
; 0ACAC: 7416
    je short 0xacc4
; 0ACAE: 8d7dfe
    lea di, [di - 2]
; 0ACB1: 7811
    js short 0xacc4
; 0ACB3: 83c704
    add di, 4
; 0ACB6: eb0c
    jmp short 0xacc4
; 0ACB8: bf90aa
    mov di, 0xaa90
; 0ACBB: 0adb
    db 0x0A, 0xDB    ; or bl, bl [raw: NASM encoding differs]
; 0ACBD: 74c4
    je short 0xac83
; 0ACBF: 7803
    js short 0xacc4
; 0ACC1: 83c702
    add di, 2
; 0ACC4: 2e8b1d
    mov bx, word cs:[di]
; 0ACC7: 83ec0a
    sub sp, 0xa
; 0ACCA: 8bec
    db 0x8B, 0xEC    ; mov bp, sp [raw: NASM encoding differs]
; 0ACCC: 895e00
    mov word [bp], bx
; 0ACCF: e8b1fe
    call 0xab83
; 0ACD2: 8b16ff5f
    mov dx, word [0x5fff]
; 0ACD6: 8b1e0160
    mov bx, word [0x6001]
; 0ACDA: bfcf32
    mov di, 0x32cf
; 0ACDD: 8b0d
    mov cx, word [di]
; 0ACDF: c746020080
    mov word [bp + 2], 0x8000
; 0ACE4: 83c702
    add di, 2
; 0ACE7: f6450880
    test byte [di + 8], 0x80
; 0ACEB: 741c
    je short 0xad09
; 0ACED: e8bdf7
    call 0xa4ad
; 0ACF0: 7217
    jb short 0xad09
; 0ACF2: e8e600
    call 0xaddb
; 0ACF5: ff5600
    call word [bp]
; 0ACF8: 3b4602
    cmp ax, word [bp + 2]
; 0ACFB: 730c
    jae short 0xad09
; 0ACFD: 894602
    mov word [bp + 2], ax
; 0AD00: e8d800
    call 0xaddb
; 0AD03: 894604
    mov word [bp + 4], ax
; 0AD06: 897606
    mov word [bp + 6], si
; 0AD09: 83c70e
    add di, 0xe
; 0AD0C: e2d9
    loop short 0xace7
; 0AD0E: e82100
    call 0xad32
; 0AD11: e85000
    call 0xad64
; 0AD14: e88700
    call 0xad9e
; 0AD17: 837e0200
    cmp word [bp + 2], 0
; 0AD1B: 7811
    js short 0xad2e
; 0AD1D: 8b4604
    mov ax, word [bp + 4]
; 0AD20: a31560
    mov word [0x6015], ax
; 0AD23: 8b4606
    mov ax, word [bp + 6]
; 0AD26: a31760
    mov word [0x6017], ax
; 0AD29: c606146064
    mov byte [0x6014], 0x64
; 0AD2E: 83c40a
    add sp, 0xa
; 0AD31: c3
    ret
; 0AD32: bfc847
    mov di, 0x47c8
; 0AD35: 8b0d
    mov cx, word [di]
; 0AD37: e32a
    jcxz short 0xad63
; 0AD39: 83c702
    add di, 2
; 0AD3C: f6450cc0
    test byte [di + 0xc], 0xc0
; 0AD40: 751c
    jne short 0xad5e
; 0AD42: e868f7
    call 0xa4ad
; 0AD45: 7217
    jb short 0xad5e
; 0AD47: e89100
    call 0xaddb
; 0AD4A: ff5600
    call word [bp]
; 0AD4D: 3b4602
    cmp ax, word [bp + 2]
; 0AD50: 730c
    jae short 0xad5e
; 0AD52: 894602
    mov word [bp + 2], ax
; 0AD55: e88300
    call 0xaddb
; 0AD58: 894604
    mov word [bp + 4], ax
; 0AD5B: 897606
    mov word [bp + 6], si
; 0AD5E: 83c711
    add di, 0x11
; 0AD61: e2d9
    loop short 0xad3c
; 0AD63: c3
    ret
; 0AD64: bf0152
    mov di, 0x5201
; 0AD67: 833d00
    cmp word [di], 0
; 0AD6A: 74f7
    je short 0xad63
; 0AD6C: 8b7504
    mov si, word [di + 4]
; 0AD6F: 81e6ff00
    and si, 0xff
; 0AD73: 8b4502
    mov ax, word [di + 2]
; 0AD76: 3bc2
    db 0x3B, 0xC2    ; cmp ax, dx [raw: NASM encoding differs]
; 0AD78: 7504
    jne short 0xad7e
; 0AD7A: 3bf3
    db 0x3B, 0xF3    ; cmp si, bx [raw: NASM encoding differs]
; 0AD7C: 741b
    je short 0xad99
; 0AD7E: ff5600
    call word [bp]
; 0AD81: 3b4602
    cmp ax, word [bp + 2]
; 0AD84: 7313
    jae short 0xad99
; 0AD86: 894602
    mov word [bp + 2], ax
; 0AD89: 8b4502
    mov ax, word [di + 2]
; 0AD8C: 894604
    mov word [bp + 4], ax
; 0AD8F: 8b7504
    mov si, word [di + 4]
; 0AD92: 81e6ff00
    and si, 0xff
; 0AD96: 897606
    mov word [bp + 6], si
; 0AD99: 83c706
    add di, 6
; 0AD9C: ebc9
    jmp short 0xad67
; 0AD9E: f606f25101
    test byte [0x51f2], 1
; 0ADA3: 74be
    je short 0xad63
; 0ADA5: 833e8c5300
    cmp word [0x538c], 0
; 0ADAA: 74b7
    je short 0xad63
; 0ADAC: bf063b
    mov di, 0x3b06
; 0ADAF: b90800
    mov cx, 8
; 0ADB2: 8b05
    mov ax, word [di]
; 0ADB4: 8b7502
    mov si, word [di + 2]
; 0ADB7: 3bc2
    db 0x3B, 0xC2    ; cmp ax, dx [raw: NASM encoding differs]
; 0ADB9: 7504
    jne short 0xadbf
; 0ADBB: 3bf3
    db 0x3B, 0xF3    ; cmp si, bx [raw: NASM encoding differs]
; 0ADBD: 7416
    je short 0xadd5
; 0ADBF: ff5600
    call word [bp]
; 0ADC2: 3b4602
    cmp ax, word [bp + 2]
; 0ADC5: 730e
    jae short 0xadd5
; 0ADC7: 894602
    mov word [bp + 2], ax
; 0ADCA: 8b05
    mov ax, word [di]
; 0ADCC: 8b7502
    mov si, word [di + 2]
; 0ADCF: 894604
    mov word [bp + 4], ax
; 0ADD2: 897606
    mov word [bp + 6], si
; 0ADD5: 83c704
    add di, 4
; 0ADD8: e2d8
    loop short 0xadb2
; 0ADDA: c3
    ret
; 0ADDB: 8b7506
    mov si, word [di + 6]
; 0ADDE: 8bc6
    db 0x8B, 0xC6    ; mov ax, si [raw: NASM encoding differs]
; 0ADE0: 2b4502
    sub ax, word [di + 2]
; 0ADE3: d1e8
    shr ax, 1
; 0ADE5: d1e8
    shr ax, 1
; 0ADE7: 2bf0
    db 0x2B, 0xF0    ; sub si, ax [raw: NASM encoding differs]
; 0ADE9: 8b05
    mov ax, word [di]
; 0ADEB: 034504
    add ax, word [di + 4]
; 0ADEE: d1e8
    shr ax, 1
; 0ADF0: c3
    ret
    db 0x2B, 0xC2, 0x2B, 0xF3, 0x79, 0x02, 0xF7, 0xDE, 0x3D, 0x06, 0x00, 0x7C, 0x0A, 0x83, 0xFE, 0x32    ; 0ADF1:
    db 0x73, 0x05, 0x03, 0xC6, 0x03, 0xC6, 0xC3, 0xB8, 0xFF, 0xFF, 0x8B, 0xF0, 0xC3, 0x2B, 0xC2, 0xF7    ; 0AE01:
    db 0xD8, 0xEB, 0xDF, 0x96, 0x2B, 0xC3, 0xF7, 0xD8, 0x2B, 0xF2, 0xEB, 0xD8, 0x96, 0x2B, 0xC3, 0x2B    ; 0AE11:
    db 0xF2, 0xEB, 0xD1, 0x2B, 0xC2, 0x2B, 0xF3, 0xF7, 0xDE, 0x3D, 0x06, 0x00, 0x7C, 0xD9, 0x83, 0xFE    ; 0AE21:
    db 0x06, 0x7C, 0xD4, 0x2B, 0xC6, 0x79, 0x02, 0xF7, 0xD8, 0xC3, 0x2B, 0xC2, 0xF7, 0xD8, 0x2B, 0xF3    ; 0AE31:
    db 0xF7, 0xDE, 0xEB, 0xE5, 0x2B, 0xC2, 0xF7, 0xD8, 0x2B, 0xF3, 0xEB, 0xDD, 0x2B, 0xC2, 0x2B, 0xF3    ; 0AE41:
    db 0xEB, 0xD7    ; 0AE51:

; 0AE53: 0ad2
    db 0x0A, 0xD2    ; or dl, dl [raw: NASM encoding differs]
; 0AE55: 741e
    je short 0xae75
; 0AE57: a11a60
    mov ax, word [0x601a]
; 0AE5A: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 0AE5C: 7902
    jns short 0xae60
; 0AE5E: f7d8
    neg ax
; 0AE60: 3d0400
    db 0x3D, 0x04, 0x00    ; cmp ax, 4 [raw: NASM encoding differs]
; 0AE63: 7210
    jb short 0xae75
; 0AE65: 02d2
    db 0x02, 0xD2    ; add dl, dl [raw: NASM encoding differs]
; 0AE67: 3d0c00
    db 0x3D, 0x0C, 0x00    ; cmp ax, 0xc [raw: NASM encoding differs]
; 0AE6A: 7209
    jb short 0xae75
; 0AE6C: 02d2
    db 0x02, 0xD2    ; add dl, dl [raw: NASM encoding differs]
; 0AE6E: 3d2400
    db 0x3D, 0x24, 0x00    ; cmp ax, 0x24 [raw: NASM encoding differs]
; 0AE71: 7202
    jb short 0xae75
; 0AE73: 02d2
    db 0x02, 0xD2    ; add dl, dl [raw: NASM encoding differs]
; 0AE75: 0adb
    db 0x0A, 0xDB    ; or bl, bl [raw: NASM encoding differs]
; 0AE77: 741c
    je short 0xae95
; 0AE79: a11c60
    mov ax, word [0x601c]
; 0AE7C: 7902
    jns short 0xae80
; 0AE7E: f7d8
    neg ax
; 0AE80: 3d0300
    db 0x3D, 0x03, 0x00    ; cmp ax, 3 [raw: NASM encoding differs]
; 0AE83: 7210
    jb short 0xae95
; 0AE85: 02db
    db 0x02, 0xDB    ; add bl, bl [raw: NASM encoding differs]
; 0AE87: 3d0a00
    db 0x3D, 0x0A, 0x00    ; cmp ax, 0xa [raw: NASM encoding differs]
; 0AE8A: 7209
    jb short 0xae95
; 0AE8C: 02db
    db 0x02, 0xDB    ; add bl, bl [raw: NASM encoding differs]
; 0AE8E: 3d1c00
    db 0x3D, 0x1C, 0x00    ; cmp ax, 0x1c [raw: NASM encoding differs]
; 0AE91: 7202
    jb short 0xae95
; 0AE93: 02db
    db 0x02, 0xDB    ; add bl, bl [raw: NASM encoding differs]
; 0AE95: a0bf54
    mov al, byte [0x54bf]
; 0AE98: 8ae0
    db 0x8A, 0xE0    ; mov ah, al [raw: NASM encoding differs]
; 0AE9A: 86261960
    xchg byte [0x6019], ah
; 0AE9E: 2ac4
    db 0x2A, 0xC4    ; sub al, ah [raw: NASM encoding differs]
; 0AEA0: 3c08
    cmp al, 8
; 0AEA2: 7202
    jb short 0xaea6
; 0AEA4: b008
    mov al, 8
; 0AEA6: 8ac8
    db 0x8A, 0xC8    ; mov cl, al [raw: NASM encoding differs]
; 0AEA8: be1e60
    mov si, 0x601e
; 0AEAB: 8ac2
    db 0x8A, 0xC2    ; mov al, dl [raw: NASM encoding differs]
; 0AEAD: e81500
    call 0xaec5
; 0AEB0: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 0AEB2: 01061a60
    add word [0x601a], ax
; 0AEB6: 46
    inc si
; 0AEB7: 8ac3
    db 0x8A, 0xC3    ; mov al, bl [raw: NASM encoding differs]
; 0AEB9: e80900
    call 0xaec5
; 0AEBC: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 0AEBE: 01061c60
    add word [0x601c], ax
; 0AEC2: e955f9
    jmp near 0xa81a
; 0AEC5: f6e9
    imul cl
; 0AEC7: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 0AEC9: 7811
    js short 0xaedc
; 0AECB: 0204
    add al, byte [si]
; 0AECD: 8ae8
    db 0x8A, 0xE8    ; mov ch, al [raw: NASM encoding differs]
; 0AECF: 80e507
    and ch, 7
; 0AED2: 882c
    mov byte [si], ch
; 0AED4: 98
    db 0x98    ; cwde [raw: NASM encoding differs]
; 0AED5: d1e8
    shr ax, 1
; 0AED7: d1e8
    shr ax, 1
; 0AED9: d1e8
    shr ax, 1
; 0AEDB: c3
    ret
; 0AEDC: f7d8
    neg ax
; 0AEDE: 0204
    add al, byte [si]
; 0AEE0: 8ae8
    db 0x8A, 0xE8    ; mov ch, al [raw: NASM encoding differs]
; 0AEE2: 80e507
    and ch, 7
; 0AEE5: 882c
    mov byte [si], ch
; 0AEE7: 98
    db 0x98    ; cwde [raw: NASM encoding differs]
; 0AEE8: d1e8
    shr ax, 1
; 0AEEA: d1e8
    shr ax, 1
; 0AEEC: d1e8
    shr ax, 1
; 0AEEE: f7d8
    neg ax
; 0AEF0: c3
    ret

; ==========================================================================
; zero padding
; file 0x0AEF1..0x0AEFC (017E:ACF1..ACFC) is 12 zero bytes - unused/padding region.
; ==========================================================================

    times 0xC db 0x00    ; 0AEF1..0AEFC zeros

f_017E_ACFD:
; 0AEFD: a0bf3e
    mov al, byte [0x3ebf]
; 0AF00: d0e0
    shl al, 1
; 0AF02: d0e0
    shl al, 1
; 0AF04: 7331
    jae short 0xaf37
; 0AF06: baf243
    mov dx, 0x43f2
; 0AF09: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 0AF0B: b43d
    mov ah, 0x3d
; 0AF0D: cd21
    int 0x21
; 0AF0F: 2ea3f1ac
    mov word cs:[0xacf1], ax
; 0AF13: 7306
    jae short 0xaf1b
; 0AF15: 8026bf3ebf
    and byte [0x3ebf], 0xbf
; 0AF1A: c3
    ret
; 0AF1B: 1e
    push ds
; 0AF1C: 0e
    push cs
; 0AF1D: 1f
    pop ds
; 0AF1E: baf5ac
    mov dx, 0xacf5
; 0AF21: b90700
    mov cx, 7
; 0AF24: 2e8b1ef1ac
    mov bx, word cs:[0xacf1]
; 0AF29: b43f
    mov ah, 0x3f
; 0AF2B: cd21
    int 0x21
; 0AF2D: 1f
    pop ds
; 0AF2E: 2ec606fcac00
    mov byte cs:[0xacfc], 0
; 0AF34: e9d500
    jmp near 0xb00c
; 0AF37: 7913
    jns short 0xaf4c
; 0AF39: baf243
    mov dx, 0x43f2
; 0AF3C: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 0AF3E: b43c
    mov ah, 0x3c
; 0AF40: cd21
    int 0x21
; 0AF42: 2ea3f1ac
    mov word cs:[0xacf1], ax
; 0AF46: c706bf540000
    mov word [0x54bf], 0
; 0AF4C: c3
    ret
; 0AF4D: 8b0ebf54
    mov cx, word [0x54bf]
; 0AF51: 1e
    push ds
; 0AF52: 0e
    push cs
; 0AF53: 1f
    pop ds
; 0AF54: 8bf1
    db 0x8B, 0xF1    ; mov si, cx [raw: NASM encoding differs]
; 0AF56: 2e8736f3ac
    xchg word cs:[0xacf3], si
; 0AF5B: 2bce
    db 0x2B, 0xCE    ; sub cx, si [raw: NASM encoding differs]
; 0AF5D: 81f9007e
    cmp cx, 0x7e00
; 0AF61: 7203
    jb short 0xaf66
; 0AF63: b9007e
    mov cx, 0x7e00
; 0AF66: bef5ac
    mov si, 0xacf5
; 0AF69: 890c
    mov word [si], cx
; 0AF6B: 884402
    mov byte [si + 2], al
; 0AF6E: 895403
    mov word [si + 3], dx
; 0AF71: 895c05
    mov word [si + 5], bx
; 0AF74: 8bd6
    db 0x8B, 0xD6    ; mov dx, si [raw: NASM encoding differs]
; 0AF76: b90700
    mov cx, 7
; 0AF79: 2e8b1ef1ac
    mov bx, word cs:[0xacf1]
; 0AF7E: b440
    mov ah, 0x40
; 0AF80: cd21
    int 0x21
; 0AF82: 1f
    pop ds
; 0AF83: c3
    ret
; 0AF84: f606bf3e20
    test byte [0x3ebf], 0x20
; 0AF89: 7412
    je short 0xaf9d
; 0AF8B: b001
    mov al, 1
; 0AF8D: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 0AF8F: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 0AF91: e8b9ff
    call 0xaf4d
; 0AF94: 2e8b1ef1ac
    mov bx, word cs:[0xacf1]
; 0AF99: b43e
    mov ah, 0x3e
; 0AF9B: cd21
    int 0x21
; 0AF9D: c3
    ret
; 0AF9E: f606bf3e20
    test byte [0x3ebf], 0x20
; 0AFA3: 7412
    je short 0xafb7
; 0AFA5: e8cf00
    call 0xb077
; 0AFA8: a0fd5f
    mov al, byte [0x5ffd]
; 0AFAB: e89fff
    call 0xaf4d
; 0AFAE: 2ec606fcac00
    mov byte cs:[0xacfc], 0
; 0AFB4: e8d300
    call 0xb08a
; 0AFB7: c3
    ret
; 0AFB8: e85100
    call 0xb00c
; 0AFBB: f606bf3e40
    test byte [0x3ebf], 0x40
; 0AFC0: 74f5
    je short 0xafb7
; 0AFC2: e87af7
    call 0xa73f
; 0AFC5: a1bf54
    mov ax, word [0x54bf]
; 0AFC8: 2e2b06f3ac
    sub ax, word cs:[0xacf3]
; 0AFCD: 2e3b06f5ac
    cmp ax, word cs:[0xacf5]
; 0AFD2: 72ee
    jb short 0xafc2
; 0AFD4: c6062b550a
    mov byte [0x552b], 0xa
; 0AFD9: e93fff
    jmp near 0xaf1b
; 0AFDC: f606bf3e20
    test byte [0x3ebf], 0x20
; 0AFE1: 7410
    je short 0xaff3
; 0AFE3: b8ffff
    mov ax, 0xffff
; 0AFE6: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 0AFE8: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 0AFEA: e860ff
    call 0xaf4d
; 0AFED: 2ec606fcac00
    mov byte cs:[0xacfc], 0
; 0AFF3: c3
    ret
; 0AFF4: a0bf3e
    mov al, byte [0x3ebf]
; 0AFF7: d0e0
    shl al, 1
; 0AFF9: d0e0
    shl al, 1
; 0AFFB: 7217
    jb short 0xb014
; 0AFFD: 7914
    jns short 0xb013
; 0AFFF: 2e803efcac00
    db 0x2E    ; cmp byte cs:[0xacfc], 0 [raw: NASM encoding differs]
