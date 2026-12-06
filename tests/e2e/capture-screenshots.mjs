import { chromium } from 'playwright';
import { mkdirSync } from 'node:fs';
import { resolve } from 'node:path';

const BASE_URL = process.env.BASE_URL || 'http://127.0.0.1:5188';
const OUT_DIR = resolve('../../docs/screenshots');
mkdirSync(OUT_DIR, { recursive: true });

const browser = await chromium.launch({ headless: true });
try {
  const ctx = await browser.newContext({ viewport: { width: 1280, height: 800 }, deviceScaleFactor: 2 });
  const page = await ctx.newPage();

  await page.goto(BASE_URL, { waitUntil: 'networkidle' });
  await page.waitForSelector('text=Welcome to The Hut', { timeout: 20000 });
  await page.getByRole('button', { name: /Try Demo Mode/ }).click();
  await page.waitForSelector('text=Today & Coming Up');
  await page.waitForTimeout(400);

  // 1. Warm Hut Dashboard (Tablet)
  await page.screenshot({ path: resolve(OUT_DIR, 'dashboard-warm.png') });
  console.log('Captured dashboard-warm.png');

  // 2. Smart Home (Tapo + Home Assistant)
  await page.locator('.hut-rail a[href="smarthome"]').click();
  await page.waitForSelector('text=Kitchen Ceiling Lights');
  await page.waitForTimeout(400);
  await page.screenshot({ path: resolve(OUT_DIR, 'smarthome.png') });
  console.log('Captured smarthome.png');

  // 3. Kids Mode (Toddler Picture Chores)
  await page.getByRole('button', { name: '🧒 Kids Mode' }).click();
  await page.waitForSelector('.hut-kids-overlay');
  await page.waitForTimeout(350);
  await page.screenshot({ path: resolve(OUT_DIR, 'kids-mode.png') });
  console.log('Captured kids-mode.png');
  await page.getByRole('button', { name: '🔒 Parent Exit' }).click();
  await page.getByPlaceholder('Parent PIN').fill('1111');
  await page.getByRole('button', { name: 'Exit', exact: true }).click();
  await page.waitForSelector('.hut-kids-overlay', { state: 'detached' });

  // 4. Full Christmas Theme on Today Dashboard
  await page.locator('.hut-rail a[href="settings"]').click();
  await page.getByPlaceholder('Owner PIN').fill('1111');
  await page.getByRole('button', { name: 'Unlock', exact: true }).click();
  await page.locator('.hut-theme-card', { hasText: 'Christmas' }).click();
  await page.locator('.hut-rail a.hut-nav-item[href=""]').click();
  await page.waitForSelector('.hut-seasonal-layer[data-seasonal="christmas"]');
  await page.waitForTimeout(500);
  await page.screenshot({ path: resolve(OUT_DIR, 'dashboard-christmas.png') });
  console.log('Captured dashboard-christmas.png');

  // 5. Full Wizarding Theme on Today Dashboard
  await page.locator('.hut-rail a[href="settings"]').click();
  await page.getByPlaceholder('Owner PIN').fill('1111');
  await page.getByRole('button', { name: 'Unlock', exact: true }).click();
  await page.locator('.hut-theme-card', { hasText: 'Wizarding' }).click();
  await page.locator('.hut-rail a.hut-nav-item[href=""]').click();
  await page.waitForSelector('.hut-seasonal-layer[data-seasonal="wizarding"]');
  await page.waitForTimeout(400);
  await page.screenshot({ path: resolve(OUT_DIR, 'dashboard-wizarding.png') });
  console.log('Captured dashboard-wizarding.png');

  // 6. Mobile Phone Responsive View (Warm Hut)
  await page.locator('.hut-rail a[href="settings"]').click();
  await page.getByPlaceholder('Owner PIN').fill('1111');
  await page.getByRole('button', { name: 'Unlock', exact: true }).click();
  await page.locator('.hut-theme-card', { hasText: 'Warm Hut' }).click();
  await page.setViewportSize({ width: 390, height: 844 });
  await page.locator('.hut-bottom-nav a[href=""]').click();
  await page.waitForSelector('text=Today & Coming Up');
  await page.waitForTimeout(350);
  await page.screenshot({ path: resolve(OUT_DIR, 'mobile-view.png') });
  console.log('Captured mobile-view.png');
} finally {
  await browser.close();
}
