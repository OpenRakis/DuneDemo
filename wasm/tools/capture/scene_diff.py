"""Pair oracle FB grabs with repro fbdump snapshots by index-space scene
signature, then byte-diff matched pairs to expose the writer's row math.

usage:
  python scene_diff.py collect [--port 3778] [--seconds 300] [--interval 5]
  python scene_diff.py diff
"""
import glob
import os
import re
import sys
from collections import defaultdict

import numpy as np

sys.path.insert(0, r"wasm\tools\capture")
import mcpcli  # noqa: E402

REPRO_FB = r"logs\captures\reproFB"
ORACLE_FB = r"logs\captures\oracleFB"
FBDUMP = r"logs\captures\wasm-rlefix2\fbdump.jsonl"


def call(tool, args, port):
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                     "params": {"name": tool, "arguments": args}}, port=port)
    if r is None:
        raise SystemExit(f"{tool} returned nothing")
    if "error" in r:
        raise SystemExit(f"{tool} error: {r['error']}")
    return r.get("result", {}).get("structuredContent") or {}


def grab_fb(port):
    out = bytearray(64000)
    for off in range(0, 64000, 4096):
        n = min(4096, 64000 - off)
        sc = call("read_memory", {"segment": 40960, "offset": off, "length": n}, port)
        if not sc.get("success", True):
            raise SystemExit(f"read_memory failed: {sc}")
        out[off:off + n] = bytes.fromhex(sc["Data"])
    call("resume_emulator", {}, port)
    return bytes(out)


def signature(fb):
    a = np.frombuffer(fb, dtype=np.uint8).reshape(200, 320)
    bands = a.reshape(10, 20, 320)
    sig = []
    for b in bands:
        h = np.bincount((b >> 4).reshape(-1), minlength=16).astype(float)
        sig.append(h)
    return np.concatenate(sig)


def load_repro():
    os.makedirs(REPRO_FB, exist_ok=True)
    parts = defaultdict(dict)
    for line in open(FBDUMP, encoding="utf-8", errors="replace"):
        m = re.search(r"clock=(\d+) sec=(\d+) part=(\d+)/16 ([0-9a-fA-F]+)", line)
        if not m:
            continue
        parts[int(m.group(2))][int(m.group(3))] = bytes.fromhex(m.group(4))
    out = {}
    for sec, v in parts.items():
        if len(v) == 16:
            fb = b"".join(v[p] for p in range(16))
            out[sec] = fb
            open(os.path.join(REPRO_FB, f"r{sec:03d}.bin"), "wb").write(fb)
    return out


def collect(port, seconds, interval):
    os.makedirs(ORACLE_FB, exist_ok=True)
    mcpcli.handshake(port)
    sigs = {}
    import time
    t0 = time.time()
    n = 0
    while time.time() - t0 < seconds:
        fb = grab_fb(port)
        n += 1
        s = signature(fb)
        best, bestd = None, 1e18
        for k, v in sigs.items():
            d = float(np.abs(v - s).sum())
            if d < bestd:
                best, bestd = k, d
        if bestd > 400:  # new scene cluster
            key = f"o{n:03d}"
            sigs[key] = s
            open(os.path.join(ORACLE_FB, f"{key}.bin"), "wb").write(fb)
            print(f"t={time.time()-t0:6.1f} new scene {key} sigdist={bestd:.0f}", flush=True)
        time.sleep(interval)
    print("clusters:", len(sigs))


def diff():
    rep = load_repro()
    ora = {}
    for f in sorted(glob.glob(os.path.join(ORACLE_FB, "o*.bin"))):
        key = os.path.basename(f)[:-4]
        ora[key] = open(f, "rb").read()
    rep_sig = {k: signature(v) for k, v in rep.items()}
    ora_sig = {k: signature(v) for k, v in ora.items()}
    pairs = []
    for ok, osig in ora_sig.items():
        best, bestd = None, 1e18
        for rk, rsig in rep_sig.items():
            d = float(np.abs(rsig - osig).sum())
            if d < bestd:
                best, bestd = rk, d
        pairs.append((bestd, ok, best))
    pairs.sort()
    print("oracle -> best repro (sigdist):")
    for d, ok, rk in pairs:
        print(f"  {ok} -> r{rk:03d}  {d:.0f}")
    print()
    for d, ok, rk in pairs:
        if d > 400:
            continue  # no confident match
        a = np.frombuffer(ora[ok], dtype=np.uint8).reshape(200, 320)
        b = np.frombuffer(rep[rk], dtype=np.uint8).reshape(200, 320)
        eq = (a == b)
        roweq = eq.mean(axis=1)
        badrows = [y for y in range(200) if roweq[y] < 0.9]
        # row-mapping hypothesis: for each repro row, does it appear exactly
        # elsewhere in the oracle frame?
        print(f"{ok} vs r{rk:03d}: sig={d:.0f} byte-eq={eq.mean():.3f} badrows={len(badrows)}")
        if badrows:
            ys = badrows
            # compress into runs
            runs = []
            s = ys[0]
            p = ys[0]
            for y in ys[1:]:
                if y == p + 1:
                    p = y
                else:
                    runs.append((s, p))
                    s = y
                    p = y
            runs.append((s, p))
            print("   bad-row runs:", runs[:24])


if __name__ == "__main__":
    mode = sys.argv[1] if len(sys.argv) > 1 else "diff"
    if mode == "collect":
        port = "3778"
        secs = 300
        interval = 5
        if "--port" in sys.argv:
            port = sys.argv[sys.argv.index("--port") + 1]
        if "--seconds" in sys.argv:
            secs = int(sys.argv[sys.argv.index("--seconds") + 1])
        if "--interval" in sys.argv:
            interval = int(sys.argv[sys.argv.index("--interval") + 1])
        collect(port, secs, interval)
    else:
        diff()