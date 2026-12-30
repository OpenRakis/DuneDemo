import re, pathlib
L = pathlib.Path(r'logs\captures\wasm-p2-console.log').read_text(encoding='utf-8', errors='replace').splitlines()

def g(l, k):
    m = re.search(r'\b' + k + r'=(\d+)', l)
    return m.group(1) if m else '-'

telem = [l for l in L if 'telem fetchSet' in l]
print(f'=== telem timeline ({len(telem)} lines) ===')
for i, l in enumerate(telem):
    m = re.search(r'fbw=\[([^\]]*)\]', l)
    fw = m.group(1) if m else ''
    def w(k):
        mm = re.search(r'\b' + k + r'=(\d+)', fw)
        return mm.group(1) if mm else '-'
    far = re.search(r'far=(\S+)', l)
    print(f'[{i:2d}] fb={g(l,"fb"):>6} | stosb={w("stosb"):>6} direct={w("direct"):>5} plot={w("plot"):>5} w16={w("w16"):>5} w32={w("w32"):>5} | scanRuns={g(l,"scanRuns"):>5} dac={g(l,"dac"):>6} swallow={g(l,"rleSwallow"):>4} pal={g(l,"pal"):>5} rleDisp={g(l,"rleDisp"):>4} walk={g(l,"walkWordList"):>4} disp={g(l,"dispatchPair"):>4} rleScr={g(l,"rleToScratch"):>4} | {far.group(1) if far else ""}')

tickl = [l for l in L if '] tick=' in l]
print(f'\n=== tick timeline ({len(tickl)} lines) ===')
for l in tickl:
    m = re.search(r'tick=(\d+).*?engineClock=(0x[0-9A-Fa-f]+)\s+clockTicks=(\d+)\s+phase=(.*)$', l)
    if m:
        print(f'tick={m.group(1):>5} engineClock={m.group(2):>8} clockTicks={m.group(3):>7} phase={m.group(4)[:70]}')