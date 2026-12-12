"""Parse MZ header + relocation table of an EXE and report segment structure."""
import sys, struct

def analyze(path):
    d = open(path, 'rb').read()
    print(f"== {path} ({len(d)} bytes)")
    assert d[:2] == b'MZ'
    e_cbytes, e_cpages, e_crlc, e_cparhdr, e_minalloc, e_maxalloc, e_ss, e_sp, e_csum, e_ip, e_cs, e_lfarlc, e_ovno = struct.unpack_from('<13H', d, 2)
    print(f"e_cbytes={e_cbytes:#06x} e_cpages={e_cpages:#06x} e_crlc={e_crlc} e_cparhdr={e_cparhdr:#04x} "
          f"e_minalloc={e_minalloc:#06x} e_maxalloc={e_maxalloc:#06x} e_ss={e_ss:#06x} e_sp={e_sp:#04x} "
          f"e_csum={e_csum:#06x} e_ip={e_ip:#06x} e_cs={e_cs:#06x} e_lfarlc={e_lfarlc:#06x} e_ovno={e_ovno}")
    hdr_len = e_cparhdr * 16
    print(f"header {hdr_len} bytes; bytes {hdr_len:#x}..{len(d):#x} are program image ({len(d)-hdr_len} bytes)")
    # reloc table at e_lfarlc
    off = e_lfarlc
    print(f"reloc table @ {e_lfarlc:#x}:")
    segs = {}
    for i in range(e_crlc):
        r_off, r_seg = struct.unpack_from('<HH', d, off)
        off += 4
        # file offset of the relocated word = hdr_len + r_off (approx, for non-overlay)
        file_pos = hdr_len + r_off
        val = struct.unpack_from('<H', d, file_pos) if file_pos + 2 <= len(d) else None
        print(f"  [{i:2d}] offset={r_off:#06x} seg={r_seg:#06x} -> file {file_pos:#07x} word={val[0] if val else None:#06x}" if val else f"  [{i:2d}] offset={r_off:#06x} seg={r_seg:#06x} (out of range)")
        segs.setdefault(r_seg, []).append(r_off)
    print("distinct reloc segments:", {f"{s:#06x}": len(v) for s, v in sorted(segs.items())})
    # show first 0x40 bytes after header
    print("image start:", d[hdr_len:hdr_len+32].hex(' '))

for p in sys.argv[1:]:
    analyze(p)