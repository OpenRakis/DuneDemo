"""Serve the Release publish wwwroot on 5235 with correct wasm content types."""
import http.server, socketserver, sys, os, functools

ROOT = r'C:\Users\noalm\source\repos\DuneDemo\bldout\browserpub\wwwroot'
PORT = 5235

if not os.path.isdir(ROOT):
    print('missing', ROOT); sys.exit(1)

# Ensure .wasm gets application/wasm so mono can stream-compile.
import mimetypes
mimetypes.add_type('application/wasm', '.wasm')

class Handler(http.server.SimpleHTTPRequestHandler):
    def __init__(self, *a, **kw):
        super().__init__(*a, directory=ROOT, **kw)
    def end_headers(self):
        self.send_header('Cache-Control', 'no-store')
        super().end_headers()
    def log_message(self, fmt, *args):
        pass  # quiet

class Server(socketserver.ThreadingMixIn, http.server.HTTPServer):
    daemon_threads = True
    allow_reuse_address = True

srv = Server(('127.0.0.1', PORT), Handler)
print(f'serving {ROOT} on http://127.0.0.1:{PORT}/', flush=True)
srv.serve_forever()