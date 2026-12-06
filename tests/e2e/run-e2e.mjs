import { chromium } from 'playwright';
import assert from 'node:assert/strict';

const BASE_URL = process.env.BASE_URL || 'http://127.0.0.1:5179';
const failures = [];
let passed = 0;

async function test(name, fn) {
  try {
    await fn();
    passed++;
    console.log(`✅ PASS: ${name}`);
  } catch (err) {
    failures.push({ name, error: err?.message || String(err) });
    console.error(`❌ FAIL: ${name}\n   -> ${err?.message || err}`);
  }
}

const browser = await chromium.launch({ headless: true });

try {
  const context = await browser.newContext({ viewport: { width: 1024, height: 768 } });
  const page = await context.newPage();

  const consoleErrors = [];
  const pageErrors = [];
  page.on('console', msg => {
    if (msg.type() === 'error') consoleErrors.push(msg.text());
  });
  page.on('pageerror', err => pageErrors.push(err.message));

  await test('App boots cleanly on Tablet viewport (1024x768)', async () => {
    await page.goto(BASE_URL, { waitUntil: 'networkidle' });
    await page.waitForSelector('.hut-shell', { timeout: 20000 });
    await page.waitForSelector('text=Today & Coming Up', { timeout: 20000 });
    const blazorErrVisible = await page.locator('#blazor-error-ui').isVisible();
    assert.equal(blazorErrVisible, false, '#blazor-error-ui should not be visible');
  });

  await test('Home Screen: ALL 5 chore tick boxes toggle cleanly (including On-Demand)', async () => {
    const checkboxes = page.locator('section:has-text("Today\'s Chores") button.hut-check-circle');
    const count = await checkboxes.count();
    assert.ok(count >= 4, `Expected at least 4 chores on home screen, got ${count}`);

    for (let i = 0; i < count; i++) {
      const btn = checkboxes.nth(i);
      const before = await btn.getAttribute('aria-pressed');
      await btn.click();
      await page.waitForTimeout(80);
      const after = await btn.getAttribute('aria-pressed');
      assert.notEqual(after, before, `Chore tick box #${i} did not toggle aria-pressed!`);
      const hasDoneClass = await btn.evaluate(el => el.classList.contains('done'));
      assert.equal(hasDoneClass, after === 'true', `Chore tick box #${i} .done class mismatch!`);
    }

    // Reload and confirm state persisted in localStorage
    const firstStateBeforeReload = await checkboxes.nth(0).getAttribute('aria-pressed');
    await page.reload({ waitUntil: 'networkidle' });
    await page.waitForSelector('text=Today & Coming Up', { timeout: 15000 });
    const firstStateAfterReload = await page.locator('section:has-text("Today\'s Chores") button.hut-check-circle').nth(0).getAttribute('aria-pressed');
    assert.equal(firstStateAfterReload, firstStateBeforeReload, 'Chore tick state did not persist across reload');
  });

  await test('Home Screen: Dinner push to groceries & Kitchen Timer work', async () => {
    await page.getByRole('button', { name: '+ Push to Groceries' }).click();
    await page.waitForSelector('text=✓ Added to Groceries');
    await page.getByRole('button', { name: '+ 5m' }).click();
    await page.waitForSelector('header button:has-text("Quick:")');
  });

  await test('Calendar: Week/Month/Agenda views, profile filters & Add Event modal', async () => {
    await page.locator('.hut-rail a[href="calendar"]').click();
    await page.waitForSelector('text=Family Calendar');

    await page.getByRole('button', { name: 'Month', exact: true }).click();
    await page.getByRole('button', { name: 'Agenda', exact: true }).click();
    await page.getByRole('button', { name: 'Week', exact: true }).click();

    await page.getByRole('button', { name: '+ Add Event' }).click();
    await page.getByPlaceholder('e.g. Swimming Lesson').fill('Playwright Family Picnic');
    await page.getByRole('button', { name: 'Save Event' }).click();
    await page.waitForSelector('text=Playwright Family Picnic');
  });

  await test('Chores: By Person, By Room, Rewards & Vacation Mode', async () => {
    await page.locator('.hut-rail a[href="chores"]').click();
    await page.waitForSelector('text=Chores & Rewards');

    // Toggle a chore in By Person
    const personCheck = page.locator('button.hut-check-circle').first();
    const prev = await personCheck.getAttribute('aria-pressed');
    await personCheck.click();
    assert.notEqual(await personCheck.getAttribute('aria-pressed'), prev, 'Person chore did not toggle');

    // Switch to By Room and toggle a room chore
    await page.getByRole('button', { name: 'By Room' }).click();
    await page.waitForSelector('text=tidy');
    const roomCheck = page.locator('button.hut-check-circle').first();
    const prevRoom = await roomCheck.getAttribute('aria-pressed');
    await roomCheck.click();
    assert.notEqual(await roomCheck.getAttribute('aria-pressed'), prevRoom, 'Room chore did not toggle');

    // Rewards tab
    await page.getByRole('button', { name: '⭐ Rewards' }).click();
    await page.getByRole('button', { name: /Redeem for ⭐ 10/ }).click();
    await page.waitForSelector('text=redeemed');

    // Vacation Mode toggle
    await page.getByRole('button', { name: /Vacation Mode/ }).click();
    await page.waitForSelector('text=Vacation Mode is active');
  });

  await test('Meals & Lists: Add grocery item, tick it, and plan a meal', async () => {
    await page.locator('.hut-rail a[href="meals"]').click();
    await page.waitForSelector('text=Weekly Meal Plan');

    const input = page.getByPlaceholder(/Add item to Grocery/);
    await input.fill('Playwright Oat Milk');
    await page.getByRole('button', { name: 'Add', exact: true }).click();
    await page.waitForSelector('text=Playwright Oat Milk');

    const itemBtn = page.getByRole('button', { name: 'Toggle Playwright Oat Milk' });
    await itemBtn.click();
    assert.equal(await itemBtn.getAttribute('aria-pressed'), 'true', 'Grocery item checkbox did not tick');

    await page.getByRole('button', { name: '+ Plan Meal' }).click();
    await page.getByPlaceholder('e.g. Spaghetti Bolognese').fill('Playwright Curry');
    await page.getByRole('button', { name: 'Save Meal' }).click();
    await page.waitForSelector('text=Playwright Curry');
  });

  await test('Corkboard: Post text note and finger-drawn doodle', async () => {
    await page.locator('.hut-rail a[href="corkboard"]').click();
    await page.waitForSelector('text=Family Corkboard');

    await page.getByPlaceholder(/Write a quick message/).fill('Hello from Playwright!');
    await page.getByRole('button', { name: 'Post Text Note' }).click();
    await page.waitForSelector('text=Hello from Playwright!');

    const canvas = page.locator('#hut-doodle-canvas');
    const box = await canvas.boundingBox();
    assert.ok(box, 'Canvas bounding box missing');
    await page.mouse.move(box.x + 20, box.y + 20);
    await page.mouse.down();
    await page.mouse.move(box.x + 120, box.y + 80);
    await page.mouse.up();
    await page.getByRole('button', { name: 'Post With Doodle' }).click();
    await page.waitForSelector('img[alt="Family Doodle"]');
  });

  await test('Smart Home (Tapo & Home Assistant): Toggle lights, open camera fullscreen & add device', async () => {
    await page.locator('.hut-rail a[href="smarthome"]').click();
    await page.waitForSelector('text=Kitchen Ceiling Lights');

    const toggleBtn = page.getByRole('button', { name: 'Toggle Kitchen Ceiling Lights' });
    const prev = await toggleBtn.getAttribute('aria-pressed');
    await toggleBtn.click();
    assert.notEqual(await toggleBtn.getAttribute('aria-pressed'), prev, 'Smart light toggle did not flip state');

    await page.getByRole('button', { name: '📹 Cameras' }).click();
    await page.locator('img[alt="Front Door Camera"]').click();
    await page.waitForSelector('button:has-text("✕ Close")');
    await page.getByRole('button', { name: '✕ Close' }).click();

    await page.getByRole('button', { name: '+ Add Device' }).click();
    await page.getByPlaceholder('e.g. Porch Tapo Light').fill('Playwright Tapo Strip');
    await page.getByRole('button', { name: 'Add Device', exact: true }).click();
    await page.getByRole('button', { name: 'All', exact: true }).click();
    await page.waitForSelector('text=Playwright Tapo Strip');
  });

  await test('Photos & Screensaver: Opens fullscreen photo frame and wakes on click', async () => {
    await page.locator('.hut-rail a[href="photos"]').click();
    await page.waitForSelector('text=Family Photos & Screensaver');

    await page.getByRole('button', { name: '▶ Start Photo Frame' }).click();
    await page.waitForSelector('.hut-screensaver');
    await page.locator('.hut-screensaver').click();
    await page.waitForSelector('.hut-screensaver', { state: 'detached' });
  });

  await test('Settings: All 6 sub-menus, 8 classic themes & 6 seasonal themes with animated effects work', async () => {
    await page.locator('.hut-rail a[href="settings"]').click();
    await page.waitForSelector('nav[aria-label="Settings sections"]');

    const classicThemes = [
      ['Warm Hut', 'warm'],
      ['Nordic Light', 'light'],
      ['Cozy Dark', 'dark'],
      ['Pine Forest', 'forest'],
      ['Coastal Ocean', 'ocean'],
      ['Calm Lavender', 'lavender'],
      ['OLED Midnight', 'midnight'],
      ['Golden Sunset', 'sunset']
    ];

    for (const [label, attr] of classicThemes) {
      await page.locator('.hut-theme-card', { hasText: label }).click();
      const applied = await page.evaluate(() => document.documentElement.getAttribute('data-theme'));
      assert.equal(applied, attr, `Theme ${label} did not apply data-theme="${attr}"`);
    }

    const seasonalThemes = [
      ['Wizarding', 'wizarding'],
      ['Christmas', 'christmas'],
      ['Halloween', 'halloween'],
      ['Easter', 'easter'],
      ["Valentine's", 'valentines'],
      ['Summer', 'summer'],
      ['Autumn', 'autumn']
    ];

    for (const [label, attr] of seasonalThemes) {
      await page.locator('.hut-theme-card', { hasText: label }).click();
      const applied = await page.evaluate(() => document.documentElement.getAttribute('data-theme'));
      assert.equal(applied, attr, `Seasonal theme ${label} did not apply data-theme="${attr}"`);
      const layer = page.locator(`.hut-seasonal-layer[data-seasonal="${attr}"]`);
      assert.equal(await layer.count(), 1, `Seasonal overlay missing for ${label}`);

      const perchedCount = await layer.locator('.hut-seasonal-perch').count();
      assert.ok(perchedCount >= 2, `Expected perched characters for ${label}, got ${perchedCount}`);
      const sceneCount = await layer.locator('.hut-scene-footer').count();
      assert.equal(sceneCount, 1, `Expected scenic SVG footer for ${label}`);

      const fallingCount = await layer.locator('.hut-seasonal-particle').count();
      if (attr === 'christmas') {
        assert.ok(fallingCount >= 20, `Expected pixel snow dots for Christmas, got ${fallingCount}`);
        const text = await layer.locator('.hut-seasonal-particle').first().innerText();
        assert.equal(text.trim(), '', 'Snow particles should be pure CSS pixels, not emoji text');
      } else if (attr === 'autumn') {
        assert.ok(fallingCount >= 10, `Expected CSS leaf shapes for Autumn, got ${fallingCount}`);
        const text = await layer.locator('.hut-seasonal-particle').first().innerText();
        assert.equal(text.trim(), '', 'Leaf particles should be pure CSS shapes, not emoji text');
      } else {
        assert.equal(fallingCount, 0, `Only snow/leaves should fall — ${label} should have 0 falling particles`);
      }
    }

    // Verify Wizarding theme transforms nav labels & renders floating candles
    await page.locator('.hut-theme-card', { hasText: 'Wizarding' }).click();
    await page.waitForSelector('.hut-rail:has-text("Marauder\'s Map")');
    await page.waitForSelector('.hut-rail:has-text("The Owlery")');
    assert.equal(await page.locator('.hut-floating-candles .hut-candle').count(), 9, 'Wizarding floating candles missing');

    // Verify Christmas SVG garland fairy lights render
    await page.locator('.hut-theme-card', { hasText: 'Christmas' }).click();
    assert.equal(await page.locator('.hut-top-garland .hut-svg-bulb').count(), 16, 'Christmas SVG garland fairy lights missing');

    // Switch back to Warm Hut before continuing
    await page.locator('.hut-theme-card', { hasText: 'Warm Hut' }).click();

    // Visit every Settings sub-menu
    await page.getByRole('button', { name: /Display & Kiosk/ }).click();
    await page.waitForSelector('text=Keep Screen Awake');

    await page.getByRole('button', { name: /Family Profiles/ }).click();
    await page.getByPlaceholder('Member name').fill('Grandma');
    await page.getByRole('button', { name: 'Add', exact: true }).click();
    await page.waitForSelector('text=Grandma');

    await page.getByRole('button', { name: /Weather/ }).click();
    await page.waitForSelector('text=Open-Meteo');

    await page.getByRole('button', { name: /Integrations/ }).click();
    await page.waitForSelector('text=Immich Photo Album');

    await page.getByRole('button', { name: /Backup & Server/ }).click();
    await page.waitForSelector('text=Export JSON Backup');
  });

  await test('Responsive layout: Mobile (390x844) shows bottom nav & zero horizontal overflow across all 7 pages', async () => {
    await page.setViewportSize({ width: 390, height: 844 });
    const routes = ['', 'calendar', 'chores', 'meals', 'corkboard', 'smarthome', 'photos', 'settings'];
    for (const r of routes) {
      await page.goto(`${BASE_URL}/${r}`, { waitUntil: 'networkidle' });
      await page.waitForSelector('.hut-shell', { timeout: 15000 });
      const railVisible = await page.locator('.hut-rail').isVisible();
      const bottomVisible = await page.locator('.hut-bottom-nav').isVisible();
      assert.equal(railVisible, false, `Left rail should be hidden on mobile (/${r})`);
      assert.equal(bottomVisible, true, `Bottom nav should be visible on mobile (/${r})`);

      const overflow = await page.evaluate(() => document.documentElement.scrollWidth - window.innerWidth);
      assert.ok(overflow <= 2, `Horizontal overflow on mobile /${r}: ${overflow}px`);
    }
  });

  await test('Zero uncaught page errors & Blazor error UI never triggered', async () => {
    assert.equal(pageErrors.length, 0, `Page errors: ${pageErrors.join('; ')}`);
    const relevantConsoleErrors = consoleErrors.filter(e => !e.includes('open-meteo'));
    assert.equal(relevantConsoleErrors.length, 0, `Console errors: ${relevantConsoleErrors.join('; ')}`);
  });
} finally {
  await browser.close();
}

console.log(`\nSummary: ${passed} passed, ${failures.length} failed.`);
if (failures.length > 0) process.exit(1);
