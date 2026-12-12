; 00_mz_header_entry.asm - DUNEDEM.EXE file offsets 0x00000..0x00FFF
;
; Part of the byte-exact NASM reconstruction of dunedemo\DUNEDEM.EXE
; (SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,
; 66,404 bytes). Concatenated in asm-re\order.txt order; build.bat verifies
; the result is byte-identical to build\unpacked.exe.
;
; Contents of this 4 KiB tile:
;   0x00000..0x001FF  MS-DOS MZ header, relocation table, header padding
;   0x00200..0x00FFF  code segment 017E offsets 0x0000..0x0DFF
;
; Evidence sources: Spice86 dump listing (spice86dumpListing.asm), Ghidra
; symbol import (spice86dumpGhidraSymbols.txt), execution-flow JSON, and the
; C reconstruction in c-re\src (code017e.c / funcs.h).
[bits 16]
org 0x0000


; ==========================================================================
; MS-DOS MZ header + relocation table (file 0x00000..0x001FF)
; e_cblp=0x0164 e_cp=0x0082 e_crlc=0x0016(22 relocs) e_cparhdr=0x0020
; e_minalloc=0x0B88 e_maxalloc=0xFFFF e_ss=0x1B8E e_sp=0x0100
; e_ip=0x0000 e_cs=0x0000 e_lfarlc=0x0000 (vestigial; real entry 017E:0000)
; Relocation table words begin at 0x01C (22 x 4-byte entries, ..0x073);
; 0x074..0x1FF is header padding (zeros) up to the 0x200 code start.
; ==========================================================================

    db 0x4D, 0x5A, 0x64, 0x01, 0x82, 0x00, 0x16, 0x00, 0x20, 0x00, 0x88, 0x0B, 0xFF, 0xFF, 0x8E, 0x1B    ; 00000:
    db 0x00, 0x01, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x1C, 0x00, 0x00, 0x00, 0x02, 0x00, 0x01, 0x00    ; 00010:
    db 0x02, 0x00, 0x05, 0x00, 0x00, 0x00, 0x16, 0x0B, 0x03, 0x00, 0x16, 0x0B, 0x05, 0x00, 0x30, 0x0B    ; 00020:
    db 0x09, 0x00, 0x30, 0x0B, 0x0D, 0x00, 0x30, 0x0B, 0x01, 0x00, 0x31, 0x0B, 0x05, 0x00, 0x31, 0x0B    ; 00030:
    db 0x09, 0x00, 0x31, 0x0B, 0x0D, 0x00, 0x31, 0x0B, 0x01, 0x00, 0x32, 0x0B, 0x05, 0x00, 0x32, 0x0B    ; 00040:
    db 0x09, 0x00, 0x32, 0x0B, 0x0D, 0x00, 0x32, 0x0B, 0x01, 0x00, 0x33, 0x0B, 0x05, 0x00, 0x33, 0x0B    ; 00050:
    db 0x0D, 0x00, 0x3E, 0x0B, 0x03, 0x00, 0x8E, 0x0B, 0x01, 0x00, 0x95, 0x0B, 0x0E, 0x00, 0x95, 0x0B    ; 00060:
    db 0x08, 0x00, 0x9D, 0x0B, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 00070:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 00080:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 00090:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 000A0:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 000B0:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 000C0:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 000D0:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 000E0:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 000F0:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 00100:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 00110:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 00120:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 00130:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 00140:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 00150:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 00160:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 00170:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 00180:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 00190:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 001A0:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 001B0:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 001C0:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 001D0:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 001E0:
    db 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00    ; 001F0:


; ==========================================================================
; Traced entry point - code segment 017E:0000 (file 0x00200)
; Spice86 execution begins at 017E:0000 = file 0x200.
; ==========================================================================


; demo_entry  (017E:0000, file 0x200)
; Traced program entry. Spice86 begins execution here (017E:0000). Sets up
; the initial state and tails into demoMainEventLoop (017E:0749). NOTE: the
; MZ header e_ip/e_cs read 0x0000; the real entry is 017E:0000 per Spice86.
demo_entry:
; 00200: b83cfc
    mov ax, 0xfc3c
; 00203: e89fb0
    call 0xb2a5
; 00206: 8cd9
    mov cx, ds
; 00208: 2e890e7900
    mov word cs:[0x79], cx
; 0020D: 8b2e0200
    mov bp, word [2]
; 00211: b8ca0b
    mov ax, 0xbca
; 00214: 8ed8
    mov ds, ax
; 00216: 891ebf3e
    mov word [0x3ebf], bx
; 0021A: 9c
    pushf
; 0021B: fa
    cli
; 0021C: 5a
    pop dx
; 0021D: 8ed0
    mov ss, ax
; 0021F: bcc447
    mov sp, 0x47c4
; 00222: 52
    push dx
; 00223: 9d
    popf
; 00224: e838b1
    call 0xb35f
; 00227: e8d3ac
    call 0xaefd
; 0022A: e8240f
    call 0x1151
; 0022D: bcc447
    mov sp, 0x47c4
; 00230: fb
    sti
; 00231: e81507
    call 0x949

; ==========================================================================
; Untraced exit / cleanup code (file 0x00232..0x0027A)  ??
; Code present in the image but NOT on the traced execution path:
; call 0x679; int 0x33; call far [44B4]; mov ax,3; int 0x10;
; mov ax,0xC06; int 0x21; jmp far 0:0. Likely terminate/reset paths.
; Kept verbatim (bytes are payload); semantics ?? - evidence only.
; ==========================================================================

; 00234: e84204
    call 0x679
; 00237: e85f84
    call 0x8699
; 0023A: c606e25f01
    mov byte [0x5fe2], 1
; 0023F: b1ff
    mov cl, 0xff
; 00241: e83487
    call 0x8978
; 00244: e8350f
    call 0x117c
; 00247: e80815
    call 0x1752
; 0024A: e874a3
    call 0xa5c1
; 0024D: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0024F: cd33
    int 0x33
; 00251: b8ca0b
    mov ax, 0xbca
; 00254: 8ed8
    mov ds, ax
; 00256: e82bad
    call 0xaf84
; 00259: e846b2
    call 0xb4a2
; 0025C: ff1eb444
    call far [0x44b4]
; 00260: b80300
    mov ax, 3
; 00263: cd10
    int 0x10
; 00265: 0e
    push cs
; 00266: 07
    pop es
; 00267: bf7b00
    mov di, 0x7b
; 0026A: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 0026C: b90001
    mov cx, 0x100
; 0026F: b2ff
    mov dl, 0xff
; 00271: b8060c
    mov ax, 0xc06
; 00274: cd21
    int 0x21
; 00276: ea00000000
    jmp far 0:0

; ==========================================================================
; Stray byte pair + zero padding (file 0x0027B..0x00666)
; 0x27B: 7F 00 (jg short +0) - orphaned byte, not reached in the trace.
; 0x27D..0x666: 0x3EA zero bytes (emitted as a `times` run).
; ==========================================================================

; 0027B: 7f00
    jg short 0x27d
    times 0x3EA db 0x00    ; 0027D..00666 zeros


; ==========================================================================
; Untraced code fragment (file 0x00667..0x006E2)  ??
; A short loop (jbe back to 0x67F) calling 9647 / AB89 /AAD6 / 09E7.
; Present in the image but not on the traced path; kept verbatim, ?? .
; ==========================================================================

; 00667: 2405
    and al, 5
; 00669: 2905
    sub word [di], ax
; 0066B: 8b0a
    mov cx, word [bp + si]
; 0066D: 3e054105
    db 0x3E, 0x05, 0x41, 0x05    ; add ax, 0x541 [raw: NASM encoding differs]
; 00671: 2905
    sub word [di], ax
; 00673: 3e054405
    db 0x3E, 0x05, 0x44, 0x05    ; add ax, 0x544 [raw: NASM encoding differs]
; 00677: 58
    pop ax
; 00678: 05b8e8
    add ax, 0xe8b8
; 0067B: 03be0100
    db 0x03, 0xBE, 0x01, 0x00    ; add di, word [bp + 1] [raw: NASM encoding differs]
; 0067F: 56
    push si
; 00680: bd0705
    mov bp, 0x507
; 00683: e8c18f
    call 0x9647
; 00686: 5e
    pop si
; 00687: e8ffa4
    call 0xab89
; 0068A: 7438
    je short 0x6c4
; 0068C: 56
    push si
; 0068D: b82003
    mov ax, 0x320
; 00690: f606bf3e40
    test byte [0x3ebf], 0x40
; 00695: 7503
    jne short 0x69a
; 00697: b8ffff
    mov ax, 0xffff
; 0069A: e839a4
    call 0xaad6
; 0069D: 9c
    pushf
; 0069E: e84603
    call 0x9e7
; 006A1: 9d
    popf
; 006A2: 5e
    pop si
; 006A3: 721f
    jb short 0x6c4
; 006A5: f606bf3e40
    test byte [0x3ebf], 0x40
; 006AA: 7518
    jne short 0x6c4
; 006AC: 46
    inc si
; 006AD: 83fe08
    cmp si, 8
; 006B0: 76cd
    jbe short 0x67f
; 006B2: bd0705
    mov bp, 0x507
; 006B5: e88f8f
    call 0x9647
; 006B8: b86400
    mov ax, 0x64
; 006BB: e818a4
    call 0xaad6
; 006BE: bd0f94
    mov bp, 0x940f
; 006C1: e8838f
    call 0x9647
; 006C4: 8e06ee5f
    mov es, word [0x5fee]
; 006C8: ff1e2444
    call far [0x4424]
; 006CC: fe0e7739
    dec byte [0x3977]
; 006D0: c606940000
    mov byte [0x94], 0
; 006D5: e80f03
    call 0x9e7
; 006D8: c606fc5f06
    mov byte [0x5ffc], 6
; 006DD: ba0a20
    mov dx, 0x200a
; 006E0: bb8001
    mov bx, 0x180

; ==========================================================================
; 017E:04E3 function cluster (file 0x006E3..0x00948)
; Code cluster executed per the listing (017E:04E3 .. 017E:0748).
; Mostly anonymous (no Ghidra symbols); helper routines for the demo.
; ==========================================================================

; 006E3: 32c0
    db 0x32, 0xC0    ; xor al, al [raw: NASM encoding differs]
; 006E5: a2e653
    mov byte [0x53e6], al
; 006E8: c606d71100
    mov byte [0x11d7], 0
; 006ED: 89160200
    mov word [2], dx
; 006F1: 891e0400
    mov word [4], bx
; 006F5: 88360600
    mov byte [6], dh
; 006F9: b01d
    mov al, 0x1d
; 006FB: f6e7
    mul bh
; 006FD: 05b800
    add ax, 0xb8
; 00700: a3be10
    mov word [0x10be], ax
; 00703: e8cd1b
    call 0x22d3
; 00706: c3
    ret
    db 0x56, 0xE8, 0x04, 0x8F, 0x03, 0xF6, 0x2E, 0x8B, 0xAC, 0x65, 0x04, 0xFF, 0xD5, 0x58, 0x05, 0x12    ; 00707:
    db 0x01, 0xE8, 0x5B, 0x97, 0xE8, 0x94, 0x77, 0xE8, 0xA6, 0x6A, 0xE9, 0x8E, 0x77, 0x33, 0xC9, 0xE9    ; 00717:
    db 0xEC, 0x03, 0xB9, 0x20, 0x00, 0xE8, 0xF7, 0xFF, 0xE8, 0x5A, 0x87, 0xE8, 0x0A, 0x87, 0xB8, 0x2C    ; 00727:
    db 0x00, 0xE8, 0x6C, 0x8F, 0xE9, 0x8A, 0x87, 0xE9, 0x79, 0x04, 0xE9, 0xFE, 0x05, 0xC7, 0x06, 0x02    ; 00737:
    db 0x00, 0x15, 0x19, 0xC7, 0x06, 0x04, 0x00, 0xFC, 0x01, 0xC6, 0x06, 0x06, 0x00, 0xFF, 0xE9, 0xA1    ; 00747:
    db 0x24, 0xBA, 0x01, 0x20, 0xBB, 0x80, 0x01, 0xC7, 0x06, 0x10, 0x00, 0x00, 0x00, 0xE9, 0x4F, 0x05    ; 00757:
    db 0x00, 0x00, 0x1B, 0x08, 0x00, 0x00, 0x3A, 0x00, 0x1C, 0x12, 0x2C, 0x01, 0x00, 0x00, 0x2A, 0x08    ; 00767:
    db 0x00, 0x00, 0x04, 0x00, 0x1C, 0x12, 0xC8, 0x00, 0x00, 0x00, 0x47, 0x08, 0x00, 0x00, 0x3A, 0x00    ; 00777:
    db 0x1C, 0x12, 0x90, 0x01, 0x00, 0x00, 0x4F, 0x08, 0x00, 0x00, 0x3A, 0x00, 0x1C, 0x12, 0x90, 0x01    ; 00787:
    db 0x00, 0x00, 0x0F, 0x94, 0x40, 0x00, 0x3A, 0x00, 0x1C, 0x12, 0x01, 0x00, 0x00, 0x00, 0xBE, 0x08    ; 00797:
    db 0x00, 0x00, 0x36, 0x00, 0x1C, 0x12, 0xC8, 0x00, 0x00, 0x00, 0x13, 0x09, 0xA0, 0x00, 0x30, 0x00    ; 007A7:
    db 0xD3, 0x08, 0x00, 0x00, 0x00, 0x00, 0xA2, 0x97, 0x00, 0x00, 0x2E, 0x00, 0x1C, 0x12, 0x00, 0x00    ; 007B7:
    db 0x00, 0x00, 0x61, 0x08, 0xD0, 0x00, 0x22, 0x00, 0x1C, 0x12, 0x64, 0x00, 0x00, 0x00, 0x6D, 0x08    ; 007C7:
    db 0x00, 0x00, 0x30, 0x00, 0xAC, 0x08, 0xE8, 0x03, 0x00, 0x00, 0xA2, 0x97, 0x30, 0x01, 0x3A, 0x00    ; 007D7:
    db 0x5A, 0x40, 0x01, 0x00, 0x80, 0x01, 0xBA, 0x09, 0x80, 0x01, 0x3A, 0x00, 0x1C, 0x12, 0xC8, 0x00    ; 007E7:
    db 0x00, 0x00, 0xD2, 0x09, 0xA0, 0x01, 0x3A, 0x00, 0x22, 0x0A, 0xB0, 0x04, 0xED, 0x01, 0x4C, 0x0A    ; 007F7:
    db 0xF0, 0x01, 0xFF, 0xFF, 0x59, 0x0A, 0x58, 0x02, 0x2C, 0x02, 0x66, 0x0A, 0x30, 0x02, 0x30, 0x00    ; 00807:
    db 0x1C, 0x12, 0x90, 0x01, 0x4D, 0x02, 0x49, 0x0A, 0x50, 0x02, 0x30, 0x00, 0x1C, 0x12, 0x85, 0x00    ; 00817:
    db 0x64, 0x02, 0x9F, 0x0A, 0x70, 0x02, 0x30, 0x00, 0x1C, 0x12, 0xC8, 0x00, 0x00, 0x00, 0xA5, 0x0A    ; 00827:
    db 0x88, 0x02, 0x3A, 0x00, 0x1C, 0x12, 0x90, 0x01, 0xAD, 0x02, 0xBF, 0x0A, 0xB0, 0x02, 0x30, 0x00    ; 00837:
    db 0x1C, 0x12, 0x90, 0x01, 0xCC, 0x02, 0xA5, 0x0A, 0xD0, 0x02, 0x30, 0x00, 0x1C, 0x12, 0xC8, 0x00    ; 00847:
    db 0xEA, 0x02, 0xC7, 0x0A, 0xEF, 0x02, 0x30, 0x00, 0x1C, 0x12, 0x58, 0x02, 0x0C, 0x03, 0xD4, 0x0A    ; 00857:
    db 0x10, 0x03, 0x10, 0x00, 0x1C, 0x12, 0x0A, 0x00, 0x1E, 0x03, 0xE8, 0x0A, 0x20, 0x03, 0x30, 0x00    ; 00867:
    db 0x1C, 0x12, 0x14, 0x00, 0x00, 0x00, 0xF6, 0x0A, 0x30, 0x03, 0x30, 0x00, 0x1C, 0x12, 0x28, 0x00    ; 00877:
    db 0x00, 0x00, 0x0F, 0x0B, 0x40, 0x03, 0x30, 0x00, 0x1C, 0x12, 0x64, 0x00, 0x4B, 0x03, 0x07, 0x0B    ; 00887:
    db 0x50, 0x03, 0x30, 0x00, 0x1C, 0x12, 0x64, 0x00, 0x5C, 0x03, 0xBA, 0x09, 0x60, 0x03, 0x10, 0x00    ; 00897:
    db 0x1C, 0x12, 0xC8, 0x00, 0x00, 0x00, 0x24, 0x0B, 0x6F, 0x03, 0x10, 0x00, 0x37, 0x0B, 0x20, 0x03    ; 008A7:
    db 0x9A, 0x03, 0x42, 0x0B, 0x9E, 0x03, 0x10, 0x00, 0x1C, 0x12, 0x90, 0x01, 0xAD, 0x03, 0x5C, 0x0B    ; 008B7:
    db 0xB0, 0x03, 0x30, 0x00, 0x1C, 0x12, 0x2C, 0x01, 0xD4, 0x03, 0x42, 0x0B, 0xD8, 0x03, 0x30, 0x00    ; 008C7:
    db 0x1C, 0x12, 0xC8, 0x00, 0xE4, 0x03, 0x1C, 0x12, 0xE4, 0x03, 0xFF, 0xFF, 0x8C, 0x0B, 0x32, 0x00    ; 008D7:
    db 0xEC, 0x03, 0xF2, 0x0C, 0xEC, 0x03, 0x10, 0x00, 0x1C, 0x12, 0xD0, 0x07, 0x3F, 0x04, 0xBA, 0x09    ; 008E7:
    db 0x3F, 0x04, 0x10, 0x00, 0x1C, 0x12, 0xC8, 0x00, 0x00, 0x00, 0xBB, 0x0B, 0x4D, 0x04, 0x10, 0x00    ; 008F7:
    db 0x1C, 0x12, 0x2C, 0x01, 0x00, 0x00, 0xC4, 0x13, 0x70, 0x04, 0x30, 0x00, 0x1C, 0x12, 0x2C, 0x01    ; 00907:
    db 0x80, 0x04, 0xE4, 0x0B, 0x90, 0x04, 0x3A, 0x00, 0x21, 0x0C, 0xB0, 0x04, 0x38, 0x05, 0x0F, 0x94    ; 00917:
    db 0x38, 0x05, 0x3A, 0x00, 0x1C, 0x12, 0x01, 0x00, 0x00, 0x00, 0x2A, 0x08, 0x50, 0x05, 0x30, 0x00    ; 00927:
    db 0x1C, 0x12, 0x58, 0x02, 0x00, 0x00, 0x0F, 0x94, 0x80, 0x05, 0x38, 0x00, 0x1C, 0x12, 0x64, 0x00    ; 00937:
    db 0xFF, 0xFF    ; 00947:


; ==========================================================================
; Tranche-1 function group (file 0x00949..0x00C2C)
; 017E:0749 .. 017E:0A21 - the 24 functions ported in c-re (tranche 1).
; Semantic labels applied per TRANCHED1 above; purposes from funcs.h.
; ==========================================================================


; demoMainEventLoop  (017E:0749, file 0x949)
; Main demo event loop. Drives the animated scenes in sequence; Esc resets the
; loop, Ctrl-C exits (the demo is non-interactive otherwise).
demoMainEventLoop:
; 00949: b81800
    mov ax, 0x18
; 0094C: ff1e8844
    call far [0x4488]
; 00950: e836a2
    call 0xab89
; 00953: 7478
    je short 0x9cd
; 00955: ff1ea844
    call far [0x44a8]
; 00959: e83d7d
    call 0x8699
; 0095C: be6705
    mov si, 0x567
; 0095F: e8ae00
    call 0xa10
; 00962: e8a500
    call 0xa0a
; 00965: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 00967: 40
    inc ax
; 00968: 7509
    jne short 0x973
; 0096A: f606bf3e40
    test byte [0x3ebf], 0x40
; 0096F: 755c
    jne short 0x9cd
; 00971: ebd6
    jmp short 0x949
; 00973: e8b7a1
    call 0xab2d
; 00976: 7255
    jb short 0x9cd
; 00978: e86c00
    call 0x9e7
; 0097B: ff1ea844
    call far [0x44a8]
; 0097F: e88800
    call 0xa0a
; 00982: 8be8
    db 0x8B, 0xE8    ; mov bp, ax [raw: NASM encoding differs]
; 00984: e8728c
    call 0x95f9
; 00987: 802610547f
    and byte [0x5410], 0x7f
; 0098C: e85c24
    call 0x2deb
; 0098F: e87800
    call 0xa0a
; 00992: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 00994: e896a1
    call 0xab2d
; 00997: 7234
    jb short 0x9cd
; 00999: e86e00
    call 0xa0a
; 0099C: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 0099E: 780c
    js short 0x9ac
; 009A0: bd1c12
    mov bp, 0x121c
; 009A3: e8a78c
    call 0x964d
; 009A6: e8908c
    call 0x9639
; 009A9: e8d224
    call 0x2e7e
; 009AC: e8388c
    call 0x95e7
; 009AF: 800e105480
    or byte [0x5410], 0x80
; 009B4: e8d2a1
    call 0xab89
; 009B7: 7414
    je short 0x9cd
; 009B9: e84e00
    call 0xa0a
; 009BC: f8
    clc
; 009BD: ffd0
    call ax
; 009BF: 720c
    jb short 0x9cd
; 009C1: e84600
    call 0xa0a
; 009C4: 0bc0
    db 0x0B, 0xC0    ; or ax, ax [raw: NASM encoding differs]
; 009C6: 749a
    je short 0x962
; 009C8: e859a1
    call 0xab24
; 009CB: 7395
    jae short 0x962
; 009CD: 8e06ee5f
    mov es, word [0x5fee]
; 009D1: ff1e2444
    call far [0x4424]
; 009D5: e971ff
    jmp near 0x949
; 009D8: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 009DA: ff1e8844
    call far [0x4488]
; 009DE: e86909
    call 0x134a
; 009E1: c706cf000200
    mov word [0xcf], 2

; subsystemUpdate  (017E:07E7, file 0x9E7)
; Per-frame subsystem update; registers its own callback so the next frame can
; re-enter it. Called from the main event loop.
subsystemUpdate:
; 009E7: e80124
    call 0x2deb
; 009EA: e82485
    call 0x8f11
; 009ED: e85705
    call 0xf47
; 009F0: e8a874
    call 0x7e9b
; 009F3: c606e15100
    mov byte [0x51e1], 0
; 009F8: be9608
    mov si, 0x896
; 009FB: e8cc9d
    call 0xa7ca
; 009FE: be4f0c
    mov si, 0xc4f
; 00A01: e8c69d
    call 0xa7ca
; 00A04: bef109
    mov si, 0x9f1
; 00A07: e9c09d
    jmp near 0xa7ca
tableFetchWord:
; 00A0A: 8b367d54
    mov si, word [0x547d]
; 00A0E: 2ead
    db 0x2E, 0xAD    ; lodsw [raw: NASM encoding differs]
tableSetCursor:
; 00A10: 89367d54
    mov word [0x547d], si
; 00A14: c3
    ret
    db 0xB8, 0xC8, 0x00, 0xE9, 0xBB, 0xA0    ; 00A15:

sceneHelper081B:
; 00A1B: e8f18b
    call 0x960f
; 00A1E: b83600
    mov ax, 0x36
; 00A21: e8838c
    call 0x96a7
; 00A24: be7215
    mov si, 0x1572
; 00A27: e9568d
    jmp near 0x9780
sceneDrawLoop:
; 00A2A: e8e28b
    call 0x960f
; 00A2D: b83600
    mov ax, 0x36
; 00A30: e8748c
    call 0x96a7
; 00A33: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 00A35: bb0200
    mov bx, 2
; 00A38: ba6c00
    mov dx, 0x6c
; 00A3B: 50
    push ax
; 00A3C: e8558d
    call 0x9794
; 00A3F: 58
    pop ax
; 00A40: 40
    inc ax
; 00A41: 3d0a00
    db 0x3D, 0x0A, 0x00    ; cmp ax, 0xa [raw: NASM encoding differs]
; 00A44: 72ef
    jb short 0xa35
; 00A46: c3
    ret
sceneHelper0847:
; 00A47: e8c58b
    call 0x960f
; 00A4A: beb414
    mov si, 0x14b4
; 00A4D: eb09
    jmp short 0xa58
sceneHelper084F:
; 00A4F: e8757b
    call 0x85c7
; 00A52: e8ba8b
    call 0x960f
; 00A55: bec214
    mov si, 0x14c2
; 00A58: b82d00
    mov ax, 0x2d
; 00A5B: e8498c
    call 0x96a7
; 00A5E: e91f8d
    jmp near 0x9780
sceneHelper0861:
; 00A61: b82d00
    mov ax, 0x2d
; 00A64: e8408c
    call 0x96a7
; 00A67: bea014
    mov si, 0x14a0
; 00A6A: e9138d
    jmp near 0x9780
sceneSetupCountdown:
; 00A6D: b82d00
    mov ax, 0x2d
; 00A70: e8348c
    call 0x96a7
; 00A73: bba602
    mov bx, 0x2a6
; 00A76: b90c00
    mov cx, 0xc
; 00A79: ff1ea444
    call far [0x44a4]
; 00A7D: be9608
    mov si, 0x896
; 00A80: bd0c00
    mov bp, 0xc
; 00A83: e80a9d
    call 0xa790
; 00A86: c606e1511e
    mov byte [0x51e1], 0x1e
; 00A8B: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 00A8D: bb3200
    mov bx, 0x32
; 00A90: b80500
    mov ax, 5
; 00A93: e9fe8c
    jmp near 0x9794

; countdownTick  (017E:0896, file 0xA96)
; Countdown tick handler. This is the function Spice86 was used to generate C#
; overrides for (the codegen experiment); see the generated override for 0896.
countdownTick:
; 00A96: bba602
    mov bx, 0x2a6
; 00A99: b90c00
    mov cx, 0xc
; 00A9C: a0e151
    mov al, byte [0x51e1]
; 00A9F: 0ac0
    db 0x0A, 0xC0    ; or al, al [raw: NASM encoding differs]
; 00AA1: 7e08
    jle short 0xaab
; 00AA3: ff1ea044
    call far [0x44a0]
; 00AA7: fe0ee151
    dec byte [0x51e1]
; 00AAB: c3
    ret

; waitFor_key  (017E:08AC, file 0xAAC)
; Wait-for-key outer loop: pauses demo progression until a key is available.
waitFor_key:
; 00AAC: b80c00
    mov ax, 0xc
; 00AAF: e824a0
    call 0xaad6
; 00AB2: 72f7
    jb short 0xaab
; 00AB4: 803ee15100
    cmp byte [0x51e1], 0
; 00AB9: 7ff1
    jg short 0xaac
; 00ABB: e95037
    jmp near 0x420e
sceneHelper08BE:
; 00ABE: e8c293
    call 0x9e83
; 00AC1: b81201
    mov ax, 0x112
; 00AC4: bbaa00
    mov bx, 0xaa
; 00AC7: badc00
    mov dx, 0xdc
; 00ACA: b90800
    mov cx, 8
; 00ACD: e8ce00
    call 0xb9e
; 00AD0: eb41
    jmp short 0xb13
; 00AD2: 90
    nop
projectionHelper08D3:
; 00AD3: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]
; 00AD5: 51
    push cx
; 00AD6: bd1509
    mov bp, 0x915
; 00AD9: b81000
    mov ax, 0x10
; 00ADC: e8c1a6
    call 0xb1a0
; 00ADF: 59
    pop cx
; 00AE0: 7230
    jb short 0xb12
; 00AE2: 41
    inc cx
; 00AE3: 80f921
    cmp cl, 0x21
; 00AE6: 72ed
    jb short 0xad5
; 00AE8: b81000
    mov ax, 0x10
; 00AEB: e8e89f
    call 0xaad6
; 00AEE: 7222
    jb short 0xb12
; 00AF0: c606fc5f10
    mov byte [0x5ffc], 0x10
; 00AF5: bd0100
    mov bp, 1
; 00AF8: baa000
    mov dx, 0xa0
; 00AFB: bb4f00
    mov bx, 0x4f
; 00AFE: 55
    push bp
; 00AFF: e8da92
    call 0x9ddc
; 00B02: 5d
    pop bp
; 00B03: 45
    inc bp
; 00B04: 83fd07
    cmp bp, 7
; 00B07: 72f5
    jb short 0xafe
; 00B09: c606fc5f01
    mov byte [0x5ffc], 1
; 00B0E: e8cb92
    call 0x9ddc
; 00B11: f8
    clc
; 00B12: c3
    ret
projectionEntry:
; 00B13: 33c9
    db 0x33, 0xC9    ; xor cx, cx [raw: NASM encoding differs]

; projectionMath  (017E:0915, file 0xB15)
; Projection math body. Entered directly here and via the CX = 0 entry at
; 017E:0913 (projectionEntry). Shared by the scene-projection callers.
projectionMath:
; 00B15: b82c00
    mov ax, 0x2c
; 00B18: e88c8b
    call 0x96a7
; 00B1B: e87c47
    call 0x529a
; 00B1E: e8c68a
    call 0x95e7
; 00B21: 51
    push cx
; 00B22: e8718e
    call 0x9996
; 00B25: 58
    pop ax
; 00B26: 50
    push ax
; 00B27: f6e0
    mul al
; 00B29: d1e8
    shr ax, 1
; 00B2B: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 00B2D: f7da
    neg dx
; 00B2F: 52
    push dx
; 00B30: 33db
    db 0x33, 0xDB    ; xor bx, bx [raw: NASM encoding differs]
; 00B32: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 00B34: e82e8d
    call 0x9865
; 00B37: b80100
    mov ax, 1
; 00B3A: 81c23001
    add dx, 0x130
; 00B3E: e8248d
    call 0x9865
; 00B41: b80200
    mov ax, 2
; 00B44: 81c23001
    add dx, 0x130
; 00B48: e8228d
    call 0x986d
; 00B4B: 5a
    pop dx
; 00B4C: 52
    push dx
; 00B4D: d1e2
    shl dx, 1
; 00B4F: 52
    push dx
; 00B50: d1e2
    shl dx, 1
; 00B52: 83c245
    add dx, 0x45
; 00B55: b82400
    mov ax, 0x24
; 00B58: bb4e00
    mov bx, 0x4e
; 00B5B: e8478d
    call 0x98a5
; 00B5E: 5a
    pop dx
; 00B5F: 59
    pop cx
; 00B60: 58
    pop ax
; 00B61: 50
    push ax
; 00B62: 51
    push cx
; 00B63: 81c2e203
    add dx, 0x3e2
; 00B67: 3d1400
    db 0x3D, 0x14, 0x00    ; cmp ax, 0x14 [raw: NASM encoding differs]
; 00B6A: 770a
    ja short 0xb76
; 00B6C: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 00B6E: d1e2
    shl dx, 1
; 00B70: d1e2
    shl dx, 1
; 00B72: 81c2f200
    add dx, 0xf2
; 00B76: d1e8
    shr ax, 1
; 00B78: d1e8
    shr ax, 1
; 00B7A: 052500
    db 0x05, 0x25, 0x00    ; add ax, 0x25 [raw: NASM encoding differs]
; 00B7D: bb6700
    mov bx, 0x67
; 00B80: e8228d
    call 0x98a5
; 00B83: 5a
    pop dx
; 00B84: 58
    pop ax
; 00B85: f7da
    neg dx
; 00B87: d1ea
    shr dx, 1
; 00B89: d1ea
    shr dx, 1
; 00B8B: d1ea
    shr dx, 1
; 00B8D: d1ea
    shr dx, 1
; 00B8F: 81c28000
    add dx, 0x80
; 00B93: 0403
    add al, 3
; 00B95: bb4f00
    mov bx, 0x4f
; 00B98: e80a8d
    call 0x98a5
; 00B9B: e9988e
    jmp near 0x9a36
sceneHelper099E:
; 00B9E: c706cf000200
    mov word [0xcf], 2
; 00BA4: e8fc20
    call 0x2ca3
; 00BA7: b82d00
    mov ax, 0x2d
; 00BAA: e8fa8a
    call 0x96a7
; 00BAD: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 00BAF: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 00BB1: bb3800
    mov bx, 0x38
; 00BB4: e8dd8b
    call 0x9794
; 00BB7: e9138e
    jmp near 0x99cd
sceneHelper09BA:
; 00BBA: b83000
    mov ax, 0x30
; 00BBD: e8e78a
    call 0x96a7
; 00BC0: be1615
    mov si, 0x1516
; 00BC3: e8ba8b
    call 0x9780
; 00BC6: b82f00
    mov ax, 0x2f
; 00BC9: e8db8a
    call 0x96a7
; 00BCC: bed614
    mov si, 0x14d6
; 00BCF: e9ae8b
    jmp near 0x9780
sceneHelper09D2:
; 00BD2: b308
    mov bl, 8
sceneHelper09D4:
; 00BD4: e81400
    call 0xbeb
; 00BD7: e8d121
    call 0x2dab
; 00BDA: c606e15100
    mov byte [0x51e1], 0
sceneHelper09DF:
; 00BDF: b82e00
    mov ax, 0x2e
; 00BE2: e8c28a
    call 0x96a7
; 00BE5: bef014
    mov si, 0x14f0
; 00BE8: e9958b
    jmp near 0x9780
tailJump2B97:
; 00BEB: b82e00
    mov ax, 0x2e
; 00BEE: e9a621
    jmp near 0x2d97
countdownRefresh:
; 00BF1: 803ee15100
    cmp byte [0x51e1], 0
; 00BF6: 7520
    jne short 0xc18
; 00BF8: a0e051
    mov al, byte [0x51e0]
; 00BFB: 40
    inc ax
; 00BFC: 3c0b
    cmp al, 0xb
; 00BFE: 741c
    je short 0xc1c
; 00C00: 3c0e
    cmp al, 0xe
; 00C02: 7417
    je short 0xc1b
; 00C04: b40a
    mov ah, 0xa
; 00C06: 3c0d
    cmp al, 0xd
; 00C08: 7402
    je short 0xc0c
; 00C0A: b41e
    mov ah, 0x1e
; 00C0C: 8826e151
    mov byte [0x51e1], ah
; 00C10: 8ad8
    db 0x8A, 0xD8    ; mov bl, al [raw: NASM encoding differs]
; 00C12: e8d6ff
    call 0xbeb
; 00C15: e8b321
    call 0x2dcb
; 00C18: e82d21
    call 0x2d48
; 00C1B: c3
    ret
; 00C1C: b80900
    mov ax, 9
; 00C1F: e9858a
    jmp near 0x96a7
registerCountdownCallback:
; 00C22: bef109
    mov si, 0x9f1
; 00C25: bd0d00
    mov bp, 0xd
; 00C28: e8659b
    call 0xa790
; 00C2B: f8
    clc
; 00C2C: c3
    ret

; ==========================================================================
; Indirect-dispatch code (file 0x00C2D..0x00FFF)  ??
; 017E:0A2D .. 017E:0DFF - code reached via indirect dispatch.
; Now decoded as instructions after listing-seeded reachability seeding.
; ==========================================================================

; 00C2D: 52
    push dx
; 00C2E: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 00C30: a3e253
    mov word [0x53e2], ax
; 00C33: e8c56c
    call 0x78fb
; 00C36: c606ca531e
    mov byte [0x53ca], 0x1e
; 00C3B: bfe933
    mov di, 0x33e9
; 00C3E: 58
    pop ax
; 00C3F: 3905
    cmp word [di], ax
; 00C41: 7305
    jae short 0xc48
; 00C43: 0105
    add word [di], ax
; 00C45: 014504
    add word [di + 4], ax
; 00C48: c3
    ret
; 00C49: e893ff
    call 0xbdf
; 00C4C: e8278d
    call 0x9976
; 00C4F: b007
    mov al, 7
; 00C51: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 00C53: e8d7ff
    call 0xc2d
; 00C56: e94571
    jmp near 0x7d9e
; 00C59: e8dd89
    call 0x9639
; 00C5C: c606fc5f06
    mov byte [0x5ffc], 6
; 00C61: e82491
    call 0x9d88
; 00C64: f8
    clc
; 00C65: c3
    ret
; 00C66: b82e00
    mov ax, 0x2e
; 00C69: e83b8a
    call 0x96a7
; 00C6C: bef014
    mov si, 0x14f0
; 00C6F: e80e8b
    call 0x9780
; 00C72: b80100
    mov ax, 1
; 00C75: ba5400
    mov dx, 0x54
; 00C78: bb0b00
    mov bx, 0xb
; 00C7B: e8168b
    call 0x9794
; 00C7E: e8f58c
    call 0x9976
; 00C81: b006
    mov al, 6
; 00C83: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 00C85: e8a5ff
    call 0xc2d
; 00C88: e91371
    jmp near 0x7d9e
; 00C8B: e81520
    call 0x2ca3
; 00C8E: b82d00
    mov ax, 0x2d
; 00C91: e8138a
    call 0x96a7
; 00C94: b80100
    mov ax, 1
; 00C97: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 00C99: bb2b00
    mov bx, 0x2b
; 00C9C: e9f58a
    jmp near 0x9794
; 00C9F: e8e9ff
    call 0xc8b
; 00CA2: e921ff
    jmp near 0xbc6
; 00CA5: c606940005
    mov byte [0x94], 5
; 00CAA: c70610002001
    mov word [0x10], 0x120
; 00CB0: ba0208
    mov dx, 0x802
; 00CB3: bb800f
    mov bx, 0xf80
; 00CB6: e82afa
    call 0x6e3
; 00CB9: e83d1f
    call 0x2bf9
; 00CBC: e9b78c
    jmp near 0x9976
; 00CBF: ba0408
    mov dx, 0x804
; 00CC2: bb800f
    mov bx, 0xf80
; 00CC5: ebef
    jmp short 0xcb6
; 00CC7: e8f5ff
    call 0xcbf
; 00CCA: b005
    mov al, 5
; 00CCC: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 00CCE: e85cff
    call 0xc2d
; 00CD1: e9ca70
    jmp near 0x7d9e
; 00CD4: c70602001519
    mov word [2], 0x1915
; 00CDA: c7060400fc01
    mov word [4], 0x1fc
; 00CE0: c6060600ff
    mov byte [6], 0xff
; 00CE5: e9111f
    jmp near 0x2bf9
; 00CE8: c70610000000
    mov word [0x10], 0
; 00CEE: ba0120
    mov dx, 0x2001
; 00CF1: bb8001
    mov bx, 0x180
; 00CF4: ebc0
    jmp short 0xcb6
; 00CF6: b81f00
    mov ax, 0x1f
; 00CF9: a31000
    mov word [0x10], ax
; 00CFC: b400
    mov ah, 0
; 00CFE: 88269400
    mov byte [0x94], ah
; 00D02: ba0520
    mov dx, 0x2005
; 00D05: ebea
    jmp short 0xcf1
; 00D07: e8ecff
    call 0xcf6
; 00D0A: b80100
    mov ax, 1
; 00D0D: eb07
    jmp short 0xd16
; 00D0F: 832e235426
    sub word [0x5423], 0x26
; 00D14: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 00D16: 33d2
    db 0x33, 0xD2    ; xor dx, dx [raw: NASM encoding differs]
; 00D18: e812ff
    call 0xc2d
; 00D1B: e8dd21
    call 0x2efb
; 00D1E: e97d70
    jmp near 0x7d9e
; 00D21: e97771
    jmp near 0x7e9b
; 00D24: b30b
    mov bl, 0xb
; 00D26: e8abfe
    call 0xbd4
; 00D29: b80700
    mov ax, 7
; 00D2C: ba1300
    mov dx, 0x13
; 00D2F: bb4a00
    mov bx, 0x4a
; 00D32: e85f8a
    call 0x9794
; 00D35: f8
    clc
; 00D36: c3
    ret
; 00D37: bef109
    mov si, 0x9f1
; 00D3A: bd1000
    mov bp, 0x10
; 00D3D: e8509a
    call 0xa790
; 00D40: f8
    clc
; 00D41: c3
    ret
; 00D42: b83000
    mov ax, 0x30
; 00D45: e85f89
    call 0x96a7
; 00D48: be2a15
    mov si, 0x152a
; 00D4B: e8328a
    call 0x9780
; 00D4E: e8258c
    call 0x9976
; 00D51: b009
    mov al, 9
; 00D53: ba5200
    mov dx, 0x52
; 00D56: e8d4fe
    call 0xc2d
; 00D59: e94270
    jmp near 0x7d9e
; 00D5C: b83000
    mov ax, 0x30
; 00D5F: e84589
    call 0x96a7
; 00D62: be4014
    mov si, 0x1440
; 00D65: b0de
    mov al, 0xde
; 00D67: 8e06f05f
    mov es, word [0x5ff0]
; 00D6B: ff1e2c44
    call far [0x442c]
; 00D6F: be3e15
    mov si, 0x153e
; 00D72: e80b8a
    call 0x9780
; 00D75: e82245
    call 0x529a
; 00D78: be4c15
    mov si, 0x154c
; 00D7B: e8138b
    call 0x9891
; 00D7E: e8f58b
    call 0x9976
; 00D81: b00a
    mov al, 0xa
; 00D83: ba3a00
    mov dx, 0x3a
; 00D86: e8a4fe
    call 0xc2d
; 00D89: e91270
    jmp near 0x7d9e
; 00D8C: b83000
    mov ax, 0x30
; 00D8F: e81589
    call 0x96a7
; 00D92: e8e18b
    call 0x9976
; 00D95: e80245
    call 0x529a
; 00D98: baa0ff
    mov dx, 0xffa0
; 00D9B: 52
    push dx
; 00D9C: e8038c
    call 0x99a2
; 00D9F: 5a
    pop dx
; 00DA0: bb0d00
    mov bx, 0xd
; 00DA3: b80500
    mov ax, 5
; 00DA6: e8bc8a
    call 0x9865
; 00DA9: b80600
    mov ax, 6
; 00DAC: e8b68a
    call 0x9865
; 00DAF: 52
    push dx
; 00DB0: e8838c
    call 0x9a36
; 00DB3: 5a
    pop dx
; 00DB4: 83c220
    add dx, 0x20
; 00DB7: 7ee2
    jle short 0xd9b
; 00DB9: f8
    clc
; 00DBA: c3
    ret
; 00DBB: c70602001419
    mov word [2], 0x1914
; 00DC1: c7060400fc03
    mov word [4], 0x3fc
; 00DC7: c6060600ff
    mov byte [6], 0xff
; 00DCC: c706cf000d00
    mov word [0xcf], 0xd
; 00DD2: e8241e
    call 0x2bf9
; 00DD5: e89e8b
    call 0x9976
; 00DD8: be843a
    mov si, 0x3a84
; 00DDB: b82700
    mov ax, 0x27
; 00DDE: e8c688
    call 0x96a7
; 00DE1: e99c89
    jmp near 0x9780
; 00DE4: c70610000000
    mov word [0x10], 0
; 00DEA: ba0100
    mov dx, 1
; 00DED: bb800d
    mov bx, 0xd80
; 00DF0: e8c3fe
    call 0xcb6
; 00DF3: c6067b5300
    mov byte [0x537b], 0
; 00DF8: b90100
    mov cx, 1
; 00DFB: e95520
    jmp near 0x2e53
; 00DFE: c606d21103
    mov byte [0x11d2], 3
; 00E03: c6060600ff
    mov byte [6], 0xff
; 00E08: c606c11f48
    mov byte [0x1fc1], 0x48
; 00E0D: c706be100000
    mov word [0x10be], 0
; 00E13: c606105300
    mov byte [0x5310], 0
; 00E18: e8de1d
    call 0x2bf9
; 00E1B: c606d21100
    mov byte [0x11d2], 0
; 00E20: c3
    ret
; 00E21: e86733
    call 0x418b
; 00E24: c606d011e2
    mov byte [0x11d0], 0xe2
; 00E29: 8b36be10
    mov si, word [0x10be]
; 00E2D: 8b5402
    mov dx, word [si + 2]
; 00E30: 8b5c04
    mov bx, word [si + 4]
; 00E33: e8303f
    call 0x4d66
; 00E36: 89160200
    mov word [2], dx
; 00E3A: 891e0400
    mov word [4], bx
; 00E3E: e8bdff
    call 0xdfe
; 00E41: e8f28b
    call 0x9a36
; 00E44: bd1000
    mov bp, 0x10
; 00E47: be4f0c
    mov si, 0xc4f
; 00E4A: e84399
    call 0xa790
; 00E4D: f8
    clc
; 00E4E: c3
    ret
; 00E4F: c70616c40100
    mov word [0xc416], 1
; 00E55: b82400
    mov ax, 0x24
; 00E58: e84c88
    call 0x96a7
; 00E5B: a1b71f
    mov ax, word [0x1fb7]
; 00E5E: e8dc39
    call 0x483d
; 00E61: e8cc38
    call 0x4730
; 00E64: e8cc3a
    call 0x4933
; 00E67: e8e938
    call 0x4753
; 00E6A: fe0e1053
    dec byte [0x5310]
; 00E6E: 7913
    jns short 0xe83
; 00E70: c606105307
    mov byte [0x5310], 7
; 00E75: e8a625
    call 0x341e
; 00E78: e8eb3e
    call 0x4d66
; 00E7B: 89160200
    mov word [2], dx
; 00E7F: 891e0400
    mov word [4], bx
; 00E83: f8
    clc
; 00E84: c3
    ret
    db 0x1E, 0x8C, 0xCB, 0x8E, 0xDB, 0xBB, 0x00, 0xA0, 0x8E, 0xC3, 0xB8, 0x17, 0x10, 0x33, 0xDB, 0xB9    ; 00E85:
    db 0x00, 0x01, 0xBA, 0x00, 0xFA, 0xCD, 0x10, 0x33, 0xF6, 0xB9, 0x00, 0xFD, 0xE8, 0x19, 0x00, 0xBE    ; 00E95:
    db 0xB7, 0x0C, 0xFE, 0x04, 0x80, 0x3C, 0x3A, 0x75, 0x03, 0x80, 0x04, 0x07, 0x1F, 0xC3, 0x54, 0x45    ; 00EA5:
    db 0x4D, 0x50, 0x31, 0x2E, 0x56, 0x47, 0x41, 0x00, 0xBA, 0xB3, 0x0C, 0xB8, 0x02, 0x3D, 0xCD, 0x21    ; 00EB5: "MP1.VGA......=.!"
    db 0x72, 0x0A, 0x8B, 0xD8, 0xB4, 0x3E, 0xCD, 0x21, 0xB4, 0x41, 0xCD, 0x21, 0x51, 0x33, 0xC9, 0xB4    ; 00EC5:
    db 0x3C, 0xCD, 0x21, 0x59, 0x72, 0x16, 0x8B, 0xD8, 0x1E, 0x8C, 0xC0, 0x8E, 0xD8, 0x8B, 0xD6, 0xB4    ; 00ED5:
    db 0x40, 0xCD, 0x21, 0x1F, 0x2B, 0xC1, 0x9C, 0xB4, 0x3E, 0xCD, 0x21, 0x9D, 0xC3    ; 00EE5:

; 00EF2: c7060e3e479b
    mov word [0x3e0e], 0x9b47
; 00EF8: 2ec606a5942b
    mov byte cs:[0x94a5], 0x2b
; 00EFE: e8a387
    call 0x96a4
; 00F01: e8e386
    call 0x95e7
; 00F04: be8015
    mov si, 0x1580
; 00F07: 8e06f05f
    mov es, word [0x5ff0]
; 00F0B: b80200
    mov ax, 2
; 00F0E: e8c389
    call 0x98d4
; 00F11: be8815
    mov si, 0x1588
; 00F14: b80300
    mov ax, 3
; 00F17: e8ba89
    call 0x98d4
; 00F1A: be9015
    mov si, 0x1590
; 00F1D: e86088
    call 0x9780
; 00F20: e86f43
    call 0x5292
; 00F23: bf7f54
    mov di, 0x547f
; 00F26: 33c0
    db 0x33, 0xC0    ; xor ax, ax [raw: NASM encoding differs]
; 00F28: 1e
    push ds
; 00F29: 07
    pop es
; 00F2A: b90800
    mov cx, 8
; 00F2D: f3aa
    rep stosb
; 00F2F: be5a0d
    mov si, 0xd5a
; 00F32: bd0300
    mov bp, 3
; 00F35: e85898
    call 0xa790
; 00F38: e93b8a
    jmp near 0x9976
; 00F3B: bdf20c
    mov bp, 0xcf2
; 00F3E: e80c87
    call 0x964d
; 00F41: b8ffff
    mov ax, 0xffff
; 00F44: e88f9b
    call 0xaad6
; 00F47: 2ec606a59425
    mov byte cs:[0x94a5], 0x25
; 00F4D: c706c8470000
    mov word [0x47c8], 0
; 00F53: be5a0d
    mov si, 0xd5a
; 00F56: e87198
    call 0xa7ca
; 00F59: c3
    ret
; 00F5A: be7f54
    mov si, 0x547f
; 00F5D: fe4c07
    dec byte [si + 7]
; 00F60: 8a5c07
    mov bl, byte [si + 7]
; 00F63: 80fb10
    cmp bl, 0x10
; 00F66: 7705
    ja short 0xf6d
; 00F68: 56
    push si
; 00F69: e8bb01
    call 0x1127
; 00F6C: 5e
    pop si
; 00F6D: ff4c04
    dec word [si + 4]
; 00F70: 7947
    jns short 0xfb9
; 00F72: fe4c06
    dec byte [si + 6]
; 00F75: 7911
    jns short 0xf88
; 00F77: e878a2
    call 0xb1f2
; 00F7A: 247f
    and al, 0x7f
; 00F7C: 884406
    mov byte [si + 6], al
; 00F7F: 8ac4
    db 0x8A, 0xC4    ; mov al, ah [raw: NASM encoding differs]
; 00F81: 32e4
    db 0x32, 0xE4    ; xor ah, ah [raw: NASM encoding differs]
; 00F83: 894404
    mov word [si + 4], ax
; 00F86: eb31
    jmp short 0xfb9
; 00F88: e867a2
    call 0xb1f2
; 00F8B: 8bd8
    db 0x8B, 0xD8    ; mov bx, ax [raw: NASM encoding differs]
; 00F8D: 8bd0
    db 0x8B, 0xD0    ; mov dx, ax [raw: NASM encoding differs]
; 00F8F: 83e37f
    and bx, 0x7f
; 00F92: 80fb60
    cmp bl, 0x60
; 00F95: 7322
    jae short 0xfb9
; 00F97: 80fb30
    cmp bl, 0x30
; 00F9A: 721d
    jb short 0xfb9
; 00F9C: 86d6
    db 0x86, 0xD6    ; xchg dh, dl [raw: NASM encoding differs]
; 00F9E: d0c6
    rol dh, 1
; 00FA0: 81e2ff01
    and dx, 0x1ff
; 00FA4: 81fa4001
    cmp dx, 0x140
; 00FA8: 730f
    jae short 0xfb9
; 00FAA: 8bc3
    db 0x8B, 0xC3    ; mov ax, bx [raw: NASM encoding differs]
; 00FAC: 250700
    db 0x25, 0x07, 0x00    ; and ax, 7 [raw: NASM encoding differs]
; 00FAF: 051c00
    db 0x05, 0x1C, 0x00    ; add ax, 0x1c [raw: NASM encoding differs]
; 00FB2: 56
    push si
; 00FB3: 33f6
    db 0x33, 0xF6    ; xor si, si [raw: NASM encoding differs]
; 00FB5: e8a18b
    call 0x9b59
; 00FB8: 5e
    pop si
; 00FB9: fe0c
    dec byte [si]
; 00FBB: 7903
    jns short 0xfc0
; 00FBD: e88700
    call 0x1047
; 00FC0: bfca47
    mov di, 0x47ca
; 00FC3: 8b4dfe
    mov cx, word [di - 2]
; 00FC6: e37e
    jcxz short 0x1046
; 00FC8: 8b4508
    mov ax, word [di + 8]
; 00FCB: 8b550a
    mov dx, word [di + 0xa]
; 00FCE: 51
    push cx
; 00FCF: 3c14
    cmp al, 0x14
; 00FD1: 7232
    jb short 0x1005
; 00FD3: 3c1c
    cmp al, 0x1c
; 00FD5: 7207
    jb short 0xfde
; 00FD7: 40
    inc ax
; 00FD8: 3c2d
    cmp al, 0x2d
; 00FDA: 7639
    jbe short 0x1015
; 00FDC: eb5d
    jmp short 0x103b
; 00FDE: 8b5d0d
    mov bx, word [di + 0xd]
; 00FE1: e80901
    call 0x10ed
; 00FE4: 86df
    db 0x86, 0xDF    ; xchg bh, bl [raw: NASM encoding differs]
; 00FE6: 86d6
    db 0x86, 0xD6    ; xchg dh, dl [raw: NASM encoding differs]
; 00FE8: e80201
    call 0x10ed
; 00FEB: 86df
    db 0x86, 0xDF    ; xchg bh, bl [raw: NASM encoding differs]
; 00FED: 86d6
    db 0x86, 0xD6    ; xchg dh, dl [raw: NASM encoding differs]
; 00FEF: 895d0d
    mov word [di + 0xd], bx
; 00FF2: a10000
    mov ax, word [0]
; 00FF5: d1c0
    rol ax, 1
; 00FF7: d1c0
    rol ax, 1
; 00FF9: d1c0
    rol ax, 1
; 00FFB: a30000
    mov word [0], ax
; 00FFE: 250700
    db 0x25, 0x07    ; and ax, 7 [raw: NASM encoding differs]
