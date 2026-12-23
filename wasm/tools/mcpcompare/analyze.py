import sys, collections

def load(path, has_cycles):
    idx = []
    val = []
    cyc = []
    with open(path) as f:
        for line in f:
            line=line.strip()
            if not line: continue
            parts=line.split(':')
            idx.append(int(parts[0],16))
            val.append(int(parts[1],16))
            if has_cycles and len(parts)>2:
                cyc.append(int(parts[2]))
    return idx,val,cyc

def summarize(name, idx,val,cyc):
    n=len(idx)
    print(f"=== {name}: {n} writes ===")
    # per-voice frequency register writes (A0-A8 = voice 0-8 low byte)
    voice=collections.Counter()
    for i in idx:
        if 0xA0<=i<=0xA8:
            voice[i-0xA0]+=1
    print("  voice freq (A0-A8) writes:", dict(sorted(voice.items())))
    # index histogram top 20
    hc=collections.Counter(idx)
    print("  top indices:", [(hex(k),v) for k,v in hc.most_common(20)])
    # value diversity per dominant voice
    for v in range(9):
        vals=[val[j] for j in range(n) if 0xA0<=idx[j]<=0xA8 and idx[j]-0xA0==v]
        if vals:
            c=collections.Counter(vals)
            top=c.most_common(1)[0]
            print(f"    voice{v}: {len(vals)} writes, {len(c)} distinct, top={top[0]:02X}x{top[1]} ({100*top[1]/len(vals):.0f}%)")

o_idx,o_val,o_cyc=load(sys.argv[1] if len(sys.argv)>1 else 'oracle-capture-120.txt', True)
m_idx,m_val,m_cyc=load(sys.argv[2] if len(sys.argv)>2 else 'model-stream.txt', False)
summarize('ORACLE', o_idx,o_val,o_cyc)
summarize('MODEL', m_idx,m_val,m_cyc)

# Oracle timing structure: writes per 1-second cycle window, and the 0x50/51/52 pattern
print("\n=== ORACLE cycle range ===")
if o_cyc:
    print(f"  cycles {min(o_cyc)} -> {max(o_cyc)} span={max(o_cyc)-min(o_cyc)}")
# 0x50/51/52 values in oracle
print("\n=== ORACLE 0x50/51/52 value sets ===")
for reg in (0x50,0x51,0x52):
    vals=[o_val[j] for j in range(len(o_idx)) if o_idx[j]==reg]
    c=collections.Counter(vals)
    print(f"  {reg:02X}: {len(vals)} writes, distinct={sorted(hex(x) for x in c)}")
print("=== MODEL 0x50/51/52 value sets ===")
for reg in (0x50,0x51,0x52):
    vals=[m_val[j] for j in range(len(m_idx)) if m_idx[j]==reg]
    c=collections.Counter(vals)
    print(f"  {reg:02X}: {len(vals)} writes, distinct={sorted(hex(x) for x in c)}")

# Does the oracle repeat? autocorrelation of index sequence over lag
print("\n=== ORACLE self-similarity (index-seq match rate at lags) ===")
def match_rate(seq, lag, sample=2000):
    # fraction of positions where seq[i]==seq[i+lag]
    m=0; tot=0
    for i in range(0, len(seq)-lag, 7):
        tot+=1
        if seq[i]==seq[i+lag]: m+=1
    return m/max(tot,1)
for lag in (1,2,3,64,128,256,512,1024):
    if lag < len(o_idx):
        print(f"  lag {lag}: match {100*match_rate(o_idx,lag):.1f}%")