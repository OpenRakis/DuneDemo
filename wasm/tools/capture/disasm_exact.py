"""disasm_exact.py — precise disasm at each BP-hit IP + far slot targets."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from mcp_oracle import Oracle
o = Oracle(url="http://127.0.0.1:3778/mcp")
out=[]
# exact windows at each writer IP
for segname, start, count in [("1CFC",0x1820,16),("1CFC",0x2C10,20),("017E",0x9826,20)]:
    seg=int(segname,16)
    r=o.call("read_disassembly",{"segment":seg,"offset":start,"instructionCount":count})
    sc=r.get("structuredContent",r) if isinstance(r,dict) else r
    out.append(f"==== {segname}:{start:04X} ====")
    for ins in sc.get("Instructions",[]):
        a=ins["Address"]; out.append("%s:%04X  %-12s %s"%(segname,a["Offset"],ins["Bytes"],ins["Assembly"]))
    out.append("")
# far slot targets in 017E data area (0x4400-0x44B0): read the pointers
# these are at DS:[0x44xx]; DS for 017E code is 0x17E? Actually 017E segment. Read via segment 0x17E offset 0x4400
for base in (0x4410,0x4414,0x4450,0x4470,0x4484,0x4494,0x4498,0x44A8,0x44AC):
    r=o.call("read_memory",{"segment":0x17E,"offset":base,"length":4})
    sc=r.get("structuredContent",r) if isinstance(r,dict) else r
    data=sc.get("Data") or sc.get("Bytes") or sc.get("Hex") or ""
    out.append("017E:%04X far slot bytes: %s"%(base,data))
txt="\n".join(out)
open(os.path.join(os.path.dirname(os.path.abspath(__file__)),"_tmp_exact.txt"),"w").write(txt)
o.call("resume_emulator")
print(txt)