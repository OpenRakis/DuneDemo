# frame_blackness.py — how many [frame] lines carry non-black pixels, and at which engine t.
import json, re, sys, base64, collections

def load(path):
    with open(path, encoding='utf-8') as f:
        for line in f:
            line = line.strip()
            if line:
                try:
                    yield json.loads(line)
                except Exception:
                    pass

def main(path):
    frames = []  # (t, nonblack_bytes, total)
    for x in load(path):
        t = x.get('text', '')
        if not t.startswith('[frame]'):
            continue
        m = re.match(r'\[frame\] t=(\d+) (\S+)', t)
        if not m:
            continue
        tt = int(m.group(1))
        b64 = m.group(2)
        try:
            raw = base64.b64decode(b64 + '=' * ((-len(b64)) % 4))
        except Exception:
            continue
        nb = sum(1 for b in raw if b != 0)
        frames.append((tt, nb, len(raw)))
    print(f"total frame lines with data: {len(frames)}")
    if not frames:
        return
    # t range
    ts = [f[0] for f in frames]
    print("engine t range:", min(ts), "..", max(ts))
    # black vs nonblack
    black = [f for f in frames if f[1] == 0]
    nonblack = [f for f in frames if f[1] > 0]
    print("black frames:", len(black), "non-black frames:", len(nonblack))
    # size distribution
    sizes = collections.Counter(f[2] for f in frames)
    print("frame byte sizes:", dict(list(sizes.items())[:5]))
    # Show non-black t buckets and their nonblack counts
    if nonblack:
        nts = [f[0] for f in nonblack]
        print("non-black t range:", min(nts), "..", max(nts))
        # histogram by 5s bucket
        buck = collections.Counter((f[0]//5000)*5 for f in nonblack)
        for k in sorted(buck):
            print(f"  t={k}-{k+5}s : {buck[k]} non-black frames")
    else:
        print("ALL FRAMES BLACK")

main(sys.argv[1])