#!/usr/bin/env node
const fs = require('fs');
const path = require('path');
const { spawnSync } = require('child_process');

const projectRoot = process.cwd();
const projectVersionPath = path.join(projectRoot, 'ProjectSettings', 'ProjectVersion.txt');
const visualSettingsPath = path.join(projectRoot, 'ProjectSettings', 'BlackLedgerVisualTests.json');
const cliArgs = process.argv.slice(2);

function getProjectUnityVersion() {
  if (!fs.existsSync(projectVersionPath)) {
    return '';
  }

  const content = fs.readFileSync(projectVersionPath, 'utf8');
  const match = content.match(/^m_EditorVersion:\s*(.+)$/m);
  return match ? match[1].trim() : '';
}

function isExecutable(filePath) {
  try {
    fs.accessSync(filePath, fs.constants.X_OK);
    return true;
  } catch {
    return false;
  }
}

function tryResolveUnityFromHubFolder(preferredVersion) {
  const hubRoot = '/Applications/Unity/Hub/Editor';
  if (!fs.existsSync(hubRoot)) {
    return '';
  }

  if (preferredVersion) {
    const exact = path.join(hubRoot, preferredVersion, 'Unity.app', 'Contents', 'MacOS', 'Unity');
    if (isExecutable(exact)) {
      return exact;
    }
  }

  const dirs = fs.readdirSync(hubRoot).sort().reverse();
  const preferredMajor = preferredVersion.split('.')[0];

  for (const dir of dirs) {
    if (preferredMajor && !dir.startsWith(preferredMajor + '.')) {
      continue;
    }

    const candidate = path.join(hubRoot, dir, 'Unity.app', 'Contents', 'MacOS', 'Unity');
    if (isExecutable(candidate)) {
      return candidate;
    }
  }

  for (const dir of dirs) {
    const candidate = path.join(hubRoot, dir, 'Unity.app', 'Contents', 'MacOS', 'Unity');
    if (isExecutable(candidate)) {
      return candidate;
    }
  }

  return '';
}

function tryResolveUnityFromPath() {
  const probe = spawnSync('/bin/zsh', ['-lc', 'command -v unity || command -v Unity || true'], {
    encoding: 'utf8',
  });

  const candidate = (probe.stdout || '').trim();
  if (candidate && isExecutable(candidate)) {
    return candidate;
  }

  return '';
}

function resolveUnityBinary() {
  const fromEnv = process.env.UNITY_EDITOR_PATH;
  if (fromEnv && isExecutable(fromEnv)) {
    return fromEnv;
  }

  const fromProjectSettings = readUnityPathFromProjectSettings();
  if (fromProjectSettings && isExecutable(fromProjectSettings)) {
    return fromProjectSettings;
  }

  const preferredVersion = getProjectUnityVersion();
  const fromHub = tryResolveUnityFromHubFolder(preferredVersion);
  if (fromHub) {
    return fromHub;
  }

  const fromPath = tryResolveUnityFromPath();
  if (fromPath) {
    return fromPath;
  }

  return '';
}

function hasArg(name) {
  return cliArgs.includes(name);
}

function readVisualSettings() {
  if (!fs.existsSync(visualSettingsPath)) {
    return {};
  }

  try {
    const raw = fs.readFileSync(visualSettingsPath, 'utf8');
    const parsed = JSON.parse(raw);
    return parsed && typeof parsed === 'object' ? parsed : {};
  } catch {
    return {};
  }
}

function readUnityPathFromProjectSettings() {
  const settings = readVisualSettings();
  if (settings && typeof settings.unityEditorPath === 'string') {
    return settings.unityEditorPath.trim();
  }

  return '';
}

function runBuild(unityBinary) {
  const settings = readVisualSettings();
  const isFast = hasArg('--fast') || !!settings.preferFastWebGlBuild;
  const isHubOnly = hasArg('--hub-only');

  const args = [
    '-batchmode',
    '-quit',
    '-nographics',
    '-projectPath',
    projectRoot,
    '-executeMethod',
    'BlackLedger.Editor.WebGlBuildAutomation.BuildWebGlForVisualTestsBatch',
    '-logFile',
    '-',
  ];

  if (isFast) {
    args.push('-blFastVisualBuild', '1');
  }

  if (isHubOnly) {
    args.push('-blHubOnlyVisualBuild', '1');
  }

  console.log(`[visual:build] Mode: ${isFast ? 'FAST' : 'STANDARD'}${isHubOnly ? ' + HUB_ONLY' : ''}`);

  const result = spawnSync(unityBinary, args, {
    cwd: projectRoot,
    stdio: 'inherit',
    env: process.env,
  });

  return typeof result.status === 'number' ? result.status : 1;
}

const unityBinary = resolveUnityBinary();
if (!unityBinary) {
  console.error('[visual:build] Could not find Unity editor executable.');
  console.error('[visual:build] Fix one of these:');
  console.error('  1) In Unity: Tools > Black Ledger > Visual Tests > Settings, choose Unity Editor Path, then Save');
  console.error('  2) Install Unity via Unity Hub');
  console.error('  3) Set UNITY_EDITOR_PATH to your Unity binary');
  console.error('     Example: export UNITY_EDITOR_PATH="/Applications/Unity/Hub/Editor/2023.2.20f1/Unity.app/Contents/MacOS/Unity"');
  process.exit(2);
}

console.log(`[visual:build] Using Unity: ${unityBinary}`);
const exitCode = runBuild(unityBinary);
if (exitCode !== 0) {
  console.error(`[visual:build] Unity WebGL build failed with exit code ${exitCode}`);
  process.exit(exitCode);
}

const indexPath = path.join(projectRoot, 'Build', 'WebGL', 'index.html');
if (!fs.existsSync(indexPath)) {
  console.error('[visual:build] Build completed but index.html is missing at Build/WebGL/index.html');
  process.exit(3);
}

console.log('[visual:build] Build completed successfully.');
process.exit(0);
