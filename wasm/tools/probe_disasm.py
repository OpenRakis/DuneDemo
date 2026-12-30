import sys, json
sys.path.insert(0, r'C:\Users\noalm\source\repos\DuneDemo\wasm\tools')
from mcp_oracle import Oracle

o = Oracle()
o.call('pause_emulator')
off = int(sys.argv[1], 16) if len(sys.argv) > 1 else 0x94DC
cnt = int(sys.argv[2]) if len(sys.argv) > 2 else 30
seg = int(sys.argv[4], 16) if len(sys.argv) > 4 else 0x17E
r = o.call('read_disassembly', {'segment': seg, 'offset': off, 'instructionCount': cnt})
for ins in r['Instructions']:
    a = ins['Address']
    print('%04X  %-14s %s' % (a['Offset'], ins['Bytes'], ins['Assembly']))
if len(sys.argv) > 3 and sys.argv[3] == 'resume':
    print('resume:', o.call('resume_emulator'))