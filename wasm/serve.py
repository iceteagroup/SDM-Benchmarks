# Copyright (c) Ice Tea Group LLC.
# A static file server for the published wwwroot: python serve.py <port> <dir>. The MIME types are set here because on
# Windows Python takes them from the registry, which may map .js to text/plain (the browser then refuses the module).
import functools, http.server, sys

handler = http.server.SimpleHTTPRequestHandler
handler.extensions_map.update({'.js': 'text/javascript', '.mjs': 'text/javascript', '.wasm': 'application/wasm', '.json': 'application/json'})
http.server.test(HandlerClass=functools.partial(handler, directory=sys.argv[2]), port=int(sys.argv[1]), bind='127.0.0.1')
