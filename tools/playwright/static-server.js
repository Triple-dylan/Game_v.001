#!/usr/bin/env node
const fs = require('fs');
const http = require('http');
const path = require('path');

function parseArg(flag, fallback) {
  const index = process.argv.indexOf(flag);
  if (index === -1) {
    return fallback;
  }

  return process.argv[index + 1] || fallback;
}

const rootDir = path.resolve(parseArg('--root', path.resolve(process.cwd(), 'Build', 'WebGL')));
const port = Number(parseArg('--port', '4173'));

if (!fs.existsSync(rootDir)) {
  console.error(`[playwright-server] Build folder not found: ${rootDir}`);
  console.error('[playwright-server] Build Unity WebGL first, then rerun visual tests.');
  process.exit(2);
}

function contentType(filePath) {
  const ext = path.extname(filePath).toLowerCase();
  switch (ext) {
    case '.html': return 'text/html; charset=utf-8';
    case '.js': return 'application/javascript; charset=utf-8';
    case '.css': return 'text/css; charset=utf-8';
    case '.json': return 'application/json; charset=utf-8';
    case '.wasm': return 'application/wasm';
    case '.data': return 'application/octet-stream';
    case '.png': return 'image/png';
    case '.jpg':
    case '.jpeg': return 'image/jpeg';
    case '.svg': return 'image/svg+xml';
    case '.ico': return 'image/x-icon';
    default: return 'application/octet-stream';
  }
}

function safeJoin(root, requestPath) {
  const normalized = path.normalize(requestPath).replace(/^([.][.][/\\])+/, '');
  return path.join(root, normalized);
}

const server = http.createServer((req, res) => {
  let requestPath = decodeURIComponent((req.url || '/').split('?')[0]);
  if (requestPath === '/') {
    requestPath = '/index.html';
  }

  let filePath = safeJoin(rootDir, requestPath);

  if (!filePath.startsWith(rootDir)) {
    res.writeHead(403);
    res.end('Forbidden');
    return;
  }

  if (fs.existsSync(filePath) && fs.statSync(filePath).isDirectory()) {
    filePath = path.join(filePath, 'index.html');
  }

  if (!fs.existsSync(filePath)) {
    const fallback = path.join(rootDir, 'index.html');
    if (fs.existsSync(fallback)) {
      filePath = fallback;
    } else {
      res.writeHead(404);
      res.end('Not found');
      return;
    }
  }

  try {
    const stream = fs.createReadStream(filePath);
    res.setHeader('Content-Type', contentType(filePath));
    res.setHeader('Cross-Origin-Opener-Policy', 'same-origin');
    res.setHeader('Cross-Origin-Embedder-Policy', 'require-corp');
    stream.pipe(res);
  } catch (err) {
    res.writeHead(500);
    res.end(`Server error: ${err.message}`);
  }
});

server.listen(port, '127.0.0.1', () => {
  console.log(`[playwright-server] Serving ${rootDir} at http://127.0.0.1:${port}`);
});
