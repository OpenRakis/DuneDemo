"""Analyze the stale ExecutionFlow dump: call-edge distribution into 1CFC/209E.

CallsFromTo: callerLinear -> [ {Offset, Segment, Linear} callee ]. Groups
callees by segment; for the blitter segment (0x1CFC) groups by offset to
reveal which 1CFC functions the original executed calls into.
"""
import json
from collections import Counter

d = r'A43A6F7F6F825801A1C6A27DE142F7EFB2B9CF4D1D2DA568D9E9999FC4D31A89'
with open(d + r'\spice86dumpExecutionFlow.json') as f:
    flow = json.load(f)

calls = flow['CallsFromTo']
print(f"distinct caller linear addrs: {len(calls)}")

callee_segs = Counter()
callee_1cfc = Counter()
callee_209e = Counter()
for caller, cals in calls.items():
    for c in cals:
        seg = c['Segment']
        callee_segs[seg] += 1
        if seg == 0x1CFC:
            callee_1cfc[c['Offset']] += 1
        elif seg == 0x209E:
            callee_209e[c['Offset']] += 1

print("\ncallee segments (edge multiplicity):")
for seg, n in callee_segs.most_common(20):
    print(f"  seg 0x{seg:04X}: {n} edges")

print("\n1CFC callee offsets (distinct):", len(callee_1cfc))
for off, n in sorted(callee_1cfc.items()):
    print(f"  1CFC:{off:04X}  ({n} caller-edges)")

print("\n209E callee offsets:", dict(callee_209e))

# Who calls into 1CFC? Group callers by segment too.
caller_segs = Counter()
for caller, cals in calls.items():
    for c in cals:
        if c['Segment'] == 0x1CFC:
            # caller linear -> segment (caller is in 017E presumably)
            caller_segs[caller >> 4 if caller < 0x100000 else 0] += 1
print("\ncaller addrs calling 1CFC (top 20):")
top = sorted(((n, c) for c, n in ((c, sum(1 for x in cals if x['Segment'] == 0x1CFC)) for c, cals in calls.items() if any(x['Segment'] == 0x1CFC for x in cals))), reverse=True)[:20]
for n, c in top:
    print(f"  caller linear {c} (0x{c:X}): {n} edges into 1CFC")