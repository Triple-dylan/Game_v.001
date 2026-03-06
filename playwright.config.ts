import { defineConfig } from '@playwright/test';
import path from 'path';

const webglDir = process.env.WEBGL_BUILD_DIR || path.resolve(__dirname, 'Build', 'WebGL');
const port = Number(process.env.WEBGL_TEST_PORT || 4173);

export default defineConfig({
  testDir: './tests/playwright',
  snapshotPathTemplate: '{testDir}/baselines/{testFilePath}/{arg}{ext}',
  timeout: 90_000,
  expect: {
    timeout: 10_000,
  },
  fullyParallel: false,
  retries: 0,
  workers: 1,
  reporter: [
    ['list'],
    ['html', { outputFolder: 'artifacts/playwright/report', open: 'never' }],
    ['json', { outputFile: 'artifacts/playwright/results.json' }],
  ],
  use: {
    baseURL: `http://127.0.0.1:${port}`,
    trace: 'on-first-retry',
    screenshot: 'only-on-failure',
    video: 'retain-on-failure',
    viewport: { width: 1920, height: 1080 },
  },
  webServer: {
    command: `node tools/playwright/static-server.js --root \"${webglDir}\" --port ${port}`,
    reuseExistingServer: true,
    timeout: 30_000,
    url: `http://127.0.0.1:${port}`,
  },
});
