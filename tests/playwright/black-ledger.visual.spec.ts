import { expect, test } from '@playwright/test';
import fs from 'fs';
import path from 'path';

const shotsDir = path.resolve(process.cwd(), 'artifacts', 'playwright', 'screenshots');

function collectUnexpectedErrors(entries: string[]) {
  return entries.filter((entry) => {
    const text = entry.toLowerCase();
    return !text.includes('favicon') && !text.includes('webgl context lost');
  });
}

test.describe('Black Ledger WebGL visual regression', () => {
  test.beforeEach(async () => {
    fs.mkdirSync(shotsDir, { recursive: true });
  });

  test('hub scene baseline', async ({ page }, testInfo) => {
    const errors: string[] = [];
    page.on('console', (msg) => {
      if (msg.type() === 'error') {
        errors.push(msg.text());
      }
    });
    page.on('pageerror', (err) => errors.push(err.message));

    await page.goto('/?scene=Hub_Undercathedral');
    await page.waitForTimeout(3000);

    const canvas = page.locator('canvas').first();
    await expect(canvas).toBeVisible();

    await expect(page).toHaveScreenshot(['hub', 'hub-idle'], {
      fullPage: true,
      maxDiffPixelRatio: 0.03,
      animations: 'disabled',
    });

    await page.screenshot({
      path: path.join(shotsDir, `${testInfo.project.name}-hub-idle.png`),
      fullPage: true,
    });

    const unexpected = collectUnexpectedErrors(errors);
    expect(unexpected, `Unexpected browser/runtime errors:\n${unexpected.join('\n')}`).toEqual([]);
  });

  test('combat scene baseline', async ({ page }, testInfo) => {
    const errors: string[] = [];
    page.on('console', (msg) => {
      if (msg.type() === 'error') {
        errors.push(msg.text());
      }
    });
    page.on('pageerror', (err) => errors.push(err.message));

    await page.goto('/?scene=Combat_Sandbox');
    await page.waitForTimeout(3500);

    const canvas = page.locator('canvas').first();
    await expect(canvas).toBeVisible();

    await expect(page).toHaveScreenshot(['combat', 'combat-idle'], {
      fullPage: true,
      maxDiffPixelRatio: 0.035,
      animations: 'disabled',
    });

    await page.screenshot({
      path: path.join(shotsDir, `${testInfo.project.name}-combat-idle.png`),
      fullPage: true,
    });

    const unexpected = collectUnexpectedErrors(errors);
    expect(unexpected, `Unexpected browser/runtime errors:\n${unexpected.join('\n')}`).toEqual([]);
  });
});
