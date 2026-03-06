#!/bin/zsh
set -euo pipefail

PROJECT_PATH="/Users/dylandahl/Desktop/Game-1"
UNITY_BIN="/Applications/Unity/Hub/Editor/6000.3.8f1/Unity.app/Contents/MacOS/Unity"
LOG_FILE="/tmp/black_ledger_reset_open.log"

if [ ! -x "$UNITY_BIN" ]; then
  osascript -e 'display dialog "Unity 6 (6000.3.8f1) is not installed. Open Unity Hub > Installs and install 6000.3.8f1." buttons {"OK"} default button "OK" with icon caution'
  exit 1
fi

if [ ! -d "$PROJECT_PATH/Assets" ] || [ ! -f "$PROJECT_PATH/ProjectSettings/ProjectVersion.txt" ]; then
  osascript -e 'display dialog "Project folder is invalid. Expected /Users/dylandahl/Desktop/Game-1 with Assets and ProjectSettings." buttons {"OK"} default button "OK" with icon caution'
  exit 1
fi

pkill -f 'Unity.app/Contents/MacOS/Unity' || true
pkill -f 'UnityPackageManager' || true
pkill -f 'bee_backend' || true
sleep 1

rm -rf "$PROJECT_PATH/Library" "$PROJECT_PATH/Temp" "$PROJECT_PATH/obj" "$PROJECT_PATH/UserSettings"

nohup "$UNITY_BIN" -projectPath "$PROJECT_PATH" > "$LOG_FILE" 2>&1 &

echo "Reset done. Launching Black Ledger..."
echo "First boot may take 5-20 minutes while Unity rebuilds cache."
echo "Log: $LOG_FILE"
