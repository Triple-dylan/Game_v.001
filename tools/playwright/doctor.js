#!/usr/bin/env node
const fs = require('fs');
const path = require('path');

const root = process.cwd();
const webglDir = process.env.WEBGL_BUILD_DIR || path.join(root, 'Build', 'WebGL');
const indexFile = path.join(webglDir, 'index.html');

console.log('Black Ledger Visual Test Doctor');
console.log(`Project: ${root}`);
console.log(`WebGL folder: ${webglDir}`);

if (!fs.existsSync(webglDir)) {
  console.log('Result: Missing WebGL build folder.');
  console.log('Auto-fix (quick): npm run visual:build:hub');
  console.log('Auto-fix (full): npm run visual:build:fast');
  console.log('Fix: In Unity open File > Build Profiles > WebGL > Build to Build/WebGL.');
  process.exit(2);
}

if (!fs.existsSync(indexFile)) {
  console.log('Result: WebGL folder exists, but index.html is missing.');
  console.log('Auto-fix (quick): npm run visual:build:hub');
  console.log('Auto-fix (full): npm run visual:build:fast');
  console.log('Fix: Rebuild WebGL output into Build/WebGL.');
  process.exit(2);
}

console.log('Result: WebGL build looks ready for Playwright tests.');
process.exit(0);
