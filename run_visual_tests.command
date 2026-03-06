#!/bin/zsh
set -e

cd "$(dirname "$0")"

echo "[Black Ledger] Visual test setup check..."
if ! npm run visual:doctor; then
  echo "[Black Ledger] WebGL build missing. Attempting fast hub-only Unity WebGL build..."
  npm run visual:build:hub
  npm run visual:doctor
fi

echo "[Black Ledger] Installing test dependencies (first run may take a minute)..."
npm run visual:deps

echo "[Black Ledger] Running quick hub visual test..."
npm run visual:test:quick

echo "[Black Ledger] Done. Opening report..."
npm run visual:report
