; ============================================================================
; Segment 0D50 - tiny "copy memory backwards and far-jump" routine.
;
; Runtime segment 0x0D50. In the target file DUNEDEM.EXE this segment's bytes
; live near the END of the file (file offset 0xBD40 = runtime 0D50:0000),
; immediately followed by segment 11A6 (runtime 11A6:002B == file 0xBD6B).
;
; The disassembly listing (spice86dumpListing.asm) starts this segment at
; offset 000E - bytes 0000..000D are never executed so the disassembler did
; not emit them; they are reproduced verbatim from the file below.
;
; NOTE: the listing says "pop DS" (07) at 0010 but the FILE byte is 1F
; (push DS). The file is the byte authority, so we emit 1F here. This is one
; of the self-modifying / listing-vs-file discrepancies.
; ============================================================================

org 0x0000

; ---- 0000..000D: not covered by the listing; verbatim from the file ----
	db 0x00, 0x00, 0x00, 0x00, 0x00, 0x01, 0x8E, 0x1B, 0xD2, 0x0B, 0x56, 0x04, 0x77, 0x01

; ---- 000E onward: covered by the listing ----
segment_code:
	push es			; 0D50:000E  (06)
	push cs			; 0D50:000F  (0E)
; listing shows "pop DS" (07) here, but the file byte is 1F (push DS):
	db 0x1F			; 0D50:0010  (file=1F, listing=07)
	mov cx, [0x000C]		; 0D50:0011  (8B 0E 0C 00)
; mov si, cx -- file uses the 8B form (8B F1); NASM always emits 89 CE here,
; so the bytes are pinned. (The file mixes 8B/89 forms; it is the byte authority.)
	db 0x8B, 0xF1		; 0D50:0015  (file=8B F1)
	dec si			; 0D50:0017  (4E)
	mov di, si			; 0D50:0018  (89 F7)
	mov bx, ds			; 0D50:001A  (8C DB)
	add bx, [0x000A]		; 0D50:001C  (03 1E 0A 00)
	mov es, bx			; 0D50:0020  (8E C3)
	std				; 0D50:0022  (FD)
	rep movsb			; 0D50:0023  (F3 A4)
	push bx			; 0D50:0025  (53)
	mov ax, 0x002B		; 0D50:0026  (B8 2B 00)
	push ax			; 0D50:0029  (50)
	retf			; 0D50:002A  (CB)