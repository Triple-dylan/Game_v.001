#!/usr/bin/env node
const fs = require('fs');
const path = require('path');
const { spawnSync } = require('child_process');

const root = process.cwd();
const nodeModules = path.join(root, 'node_modules');

if (fs.existsSync(nodeModules)) {
  console.log('[visual:deps] node_modules already present.');
  process.exit(0);
}

console.log('[visual:deps] Installing npm dependencies...');
const result = spawnSync('npm', ['install'], {
  cwd: root,
  stdio: 'inherit',
  shell: process.platform === 'win32',
  env: process.env,
});

const exitCode = typeof result.status === 'number' ? result.status : 1;
process.exit(exitCode);
