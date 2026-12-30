import sys
sys.path.insert(0, r'C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture')
from mcpcli import post, handshake

PORT = '3778'
handshake(PORT)
print('resume:', post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                       "params": {"name": "resume_emulator", "arguments": {}}}, port=PORT))