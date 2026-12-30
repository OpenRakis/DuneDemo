# Compare engine framebuffer (frames.jsonl) vs oracle framebuffer ground truth.
# Engine frames are base64 of the 64000-byte FB; oracle dump is raw bytes.
import io, os, base64, collections, sys

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
FB_LEN = 64000
W, H = 320, 200

frames_path = os.path.join(ROOT, "logs", "captures", "sync-wasm", "frames.jsonl")
oracle_path = os.path.join(ROOT, "logs", "captures", "oraclefb_logo.bin")

oracle = open(oracle_path, "rb").read()
print("oracle bytes:", len(oracle))
oc = collections.Counter(oracle[:FB_LEN])
print("oracle FB distinct:", len(oc), "top:", oc.most_common(12))

engine = None
best = None
with io.open(frames_path, "r", encoding="utf-8", errors="replace") as f:
    for line in f:
        line = line.strip()
        if not line.startswith("[frame] "):
            continue
        rest = line[len("[frame] "):]
        sp = rest.find(" ", 0)
        # format: t=<n> <b64>
        parts = rest.split(" ", 1)
        if len(parts) != 2:
            continue
        t = parts[0]
        try:
            raw = base64.b64decode(parts[1])
        except Exception:
            continue
        if len(raw) < FB_LEN:
            raw = raw + bytes(FB_LEN - len(raw))
        cnt = collections.Counter(raw[:FB_LEN])
        score = len(cnt)
        if best is None or score > best[0]:
            best = (score, t, raw, cnt)

print("engine best frame t=%s distinct=%d" % (best[1], best[0]))
ec = best[3]
print("engine top:", ec.most_common(12))

# byte-level diff engine vs oracle
ebest = best[2]
diff = sum(1 for a, b in zip(ebest[:FB_LEN], oracle[:FB_LEN]) if a != b)
print("byte diffs engine-vs-oracle:", diff, "/", FB_LEN)

# row profile: for each row, count nonzero bytes in engine vs oracle
def rowprof(buf):
    prof = []
    for y in range(H):
        row = buf[y * W:(y + 1) * W]
        prof.append(sum(1 for b in row if b != 0))
    return prof

ep = rowprof(ebest)
op = rowprof(oracle[:FB_LEN])
print("engine row nonzero (every 8th):", ep[::8])
print("oracle row nonzero (every 8th):", op[::8])

# value mapping check: is engine value v present in oracle as some function?
# For each engine distinct value, oracle count of same-value bytes
print("\nvalue: engine_count vs oracle_count (engine values sorted)")
for v in sorted(ec):
    print("  %3d: eng=%6d orcl=%6d" % (v, ec[v], oc.get(v, 0)))