#!/bin/zsh
set -e

cd "$(dirname "$0")"

echo "[Black Ledger] Baseline update check..."
if ! npm run visual:doctor; then
  echo "[Black Ledger] WebGL build missing. Attempting fast Unity WebGL build..."
  npm run visual:build:fast
  npm run visual:doctor
fi

echo "[Black Ledger] Installing test dependencies (first run may take a minute)..."
npm run visual:deps

echo "[Black Ledger] Updating screenshot baselines..."
npm run visual:baseline

echo "[Black Ledger] Done. Opening report..."
npm run visual:report
