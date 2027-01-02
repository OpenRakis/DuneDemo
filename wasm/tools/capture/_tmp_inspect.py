"""TEMP log inspector for harness runs. Cleanup before commit."""
import sys

path = sys.argv[1] if len(sys.argv) > 1 else r"wasm\tools\capture\harness_run15.log"
lines = open(path, encoding="utf-8", errors="replace").read().splitlines()
loads = [l for l in lines if "LoadResourceEntry #" in l]
miss = [l for l in lines if "open MISS" in l]
print("lines", len(lines), "loads", len(loads), "miss", len(miss))
print("--- last 10 load ids ---")
for l in loads[-10:]:
    print("  ", l[:140])
print("--- first miss ---")
for l in miss[:3]:
    print("  ", l[:140])
print("--- tail ---")
for l in lines[-3:]:
    print("  ", l[:140])