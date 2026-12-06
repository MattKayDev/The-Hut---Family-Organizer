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

  await test('App boots cleanly on Tablet viewport (1024x768) & shows First-Time Welcome', async () => {
    await page.goto(BASE_URL, { waitUntil: 'networkidle' });
    await page.waitForSelector('.hut-shell', { timeout: 20000 });
    await page.waitForSelector('text=Welcome to The Hut', { timeout: 20000 });
    await page.getByRole('button', { name: /Try Demo Mode/ }).click();
    await page.waitForSelector('text=Today & Coming Up', { timeout: 20000 });
    await page.waitForSelector('button:has-text("Exit Demo")');
    const blazorErrVisible = await page.locator('#blazor-error-ui').isVisible();
    assert.equal(blazorErrVisible, false, '#blazor-error-ui should not be visible');
  });

  await test('Home Screen: Chore tick boxes slide away cleanly when ticked off & persist across reload', async () => {
    const checkboxes = page.locator('section:has-text("Today\'s Chores") button.hut-check-circle');
    const initialCount = await checkboxes.count();
    assert.ok(initialCount >= 4, `Expected at least 4 active chores on home screen, got ${initialCount}`);

    // Tick first chore and verify it slides away & disappears
    const firstLabel = await checkboxes.nth(0).getAttribute('aria-label');
    await checkboxes.nth(0).click();
    await page.waitForTimeout(650);
    assert.equal(await page.getByRole('button', { name: firstLabel }).count(), 0, 'Ticked chore should slide away and disappear');

    // Also tick the On-Demand chore ("Empty the dishwasher")
    const onDemand = page.getByRole('button', { name: 'Toggle Empty the dishwasher' });
    if (await onDemand.count() > 0) {
      await onDemand.click();
      await page.waitForTimeout(650);
      assert.equal(await onDemand.count(), 0, 'On-Demand chore should slide away and disappear when ticked');
    }

    // Reload and confirm completed chore stays hidden until "Done (N)" is clicked
    await page.reload({ waitUntil: 'networkidle' });
    await page.waitForSelector('text=Today & Coming Up', { timeout: 15000 });
    assert.equal(await page.getByRole('button', { name: firstLabel }).count(), 0, 'Completed chore should remain hidden after reload');
  });

  await test('Life-Improvement Features: Bins, Pings, Wi-Fi QR, Night Clock, Routine Mode, Magic Import & Per-Person PIN Gift Vault', async () => {
    await page.locator('.hut-rail a.hut-nav-item[href=""]').click();
    await page.waitForSelector('text=Recycling & Food Waste Bins');

    // Quick Family Ping
    await page.getByRole('button', { name: '🛒 At the Store' }).click();
    await page.waitForSelector('text=At the store — need anything added to the list?');
    await page.getByRole('button', { name: 'Got it ✓' }).click();

    // Guest Wi-Fi Offline SVG QR Modal
    await page.getByRole('button', { name: '📶 Wi-Fi' }).click();
    await page.waitForSelector('.hut-modal svg');
    await page.getByRole('button', { name: 'Done', exact: true }).click();

    // Quiet Hours Night Dim Overlay
    await page.getByRole('button', { name: '🌙 Night' }).click();
    await page.waitForSelector('.hut-night-dim');
    await page.locator('.hut-night-dim').click();
    await page.waitForSelector('.hut-night-dim', { state: 'detached' });

    // Kids' Guided Routine Focus Mode
    await page.getByRole('button', { name: /Morning School Routine/ }).click();
    await page.waitForSelector('text=Brush teeth & wash face');
    await page.getByRole('button', { name: '✕ Exit' }).click();

    // Magic Import (Groceries)
    await page.getByRole('button', { name: '✨ Magic Import' }).click();
    await page.getByRole('button', { name: '🛒 Extract Groceries' }).click();
    await page.locator('.hut-modal textarea').fill('Strawberries, Greek Yogurt');
    await page.getByRole('button', { name: '✨ Extract Preview' }).click();
    await page.getByRole('button', { name: /Import 2 Items/ }).click();
    await page.getByRole('button', { name: '✕ Close' }).click();

    // Toddler & Kids Mode: open, check Draw & Play pad, test Not Enough Points popup & exit with Parent PIN
    await page.getByRole('button', { name: '🧒 Kids Mode' }).click();
    await page.waitForSelector('.hut-kids-overlay');
    await page.getByRole('button', { name: '🎨 Draw & Play' }).click();
    await page.waitForSelector('#hut-kids-canvas');
    await page.getByRole('button', { name: '🎁 Rewards' }).click();
    await page.waitForSelector('text=Ice Cream Trip');
    // Ice Cream Trip costs 20 -> tapping it should show Not Enough popup!
    await page.getByRole('button', { name: /Need \d+ more/ }).first().click();
    await page.waitForSelector('text=Not Enough');
    await page.getByRole('button', { name: /Keep Going/ }).click();
    await page.getByRole('button', { name: '🔒 Parent Exit' }).click();
    await page.getByPlaceholder('Parent PIN').fill('1111');
    await page.getByRole('button', { name: 'Exit', exact: true }).click();
    await page.waitForSelector('.hut-kids-overlay', { state: 'detached' });

    // Family AI Assistant ("Ask Hut"): starts a timer & adds groceries
    await page.getByRole('button', { name: '✨ Ask Hut' }).click();
    await page.waitForSelector('text=Assistant');
    await page.getByRole('button', { name: '⏱️ 10m timer' }).click();
    await page.waitForSelector('text=Started 10m Pasta timer');
    await page.getByRole('button', { name: '🛒 Add groceries' }).click();
    await page.waitForSelector('text=Added: milk, eggs, bread');
    await page.locator('.hut-modal button:has-text("✕")').click();

    // Home Screen Member Filter ("Leo" vs "Everyone") & Parent Customize Home
    await page.getByRole('button', { name: /🦊 Leo/ }).click();
    await page.waitForSelector('text=Leo\'s Schedule');
    await page.waitForSelector('text=Leo\'s Chores');
    await page.getByRole('button', { name: '🏡 Everyone' }).click();
    await page.waitForSelector('text=Today & Coming Up');

    await page.getByRole('button', { name: '⚙️ Customize Home' }).click();
    await page.getByPlaceholder('Parent PIN').fill('1111');
    await page.getByRole('button', { name: 'Unlock', exact: true }).click();
    const timersCheckbox = page.locator('.hut-modal label:has-text("Kitchen Timers") input[type="checkbox"]');
    await timersCheckbox.uncheck();
    await page.getByRole('button', { name: '✕ Close' }).click();
    assert.equal(await page.locator('h2:has-text("Kitchen Timers")').count(), 0, 'Kitchen Timers card should be hidden when unchecked');

    // Re-enable Kitchen Timers so subsequent test works
    await page.getByRole('button', { name: '⚙️ Customize Home' }).click();
    await page.getByPlaceholder('Parent PIN').fill('1111');
    await page.getByRole('button', { name: 'Unlock', exact: true }).click();
    await page.locator('.hut-modal label:has-text("Kitchen Timers") input[type="checkbox"]').check();
    await page.getByRole('button', { name: '✕ Close' }).click();
    await page.waitForSelector('h2:has-text("Kitchen Timers")');

    // Per-Person PIN-Locked Gift Vault: Matt (1111) sees Matt's secret gift for Sarah, NOT Sarah's secret gift for Matt
    await page.getByRole('button', { name: '🎁 Private Gift Vault (PIN)' }).click();
    await page.getByPlaceholder('Enter PIN').fill('1111');
    await page.getByRole('button', { name: 'Unlock 🔓' }).click();
    await page.waitForSelector('text=Spa day voucher');
    assert.equal(await page.locator('text=Raspberry Pi 5 case').count(), 0, 'Matt must NOT see Sarah\'s private gift idea for Matt!');
    await page.getByRole('button', { name: '✕ Close' }).click();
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

    // Toggle a chore in By Person and confirm it slides away
    const personCheck = page.locator('button.hut-check-circle').first();
    const personLabel = await personCheck.getAttribute('aria-label');
    await personCheck.click();
    await page.waitForTimeout(450);
    assert.equal(await page.getByRole('button', { name: personLabel }).count(), 0, 'Person chore should slide away after ticking');

    // Switch to By Room and toggle a room chore
    await page.getByRole('button', { name: 'By Room' }).click();
    await page.waitForSelector('text=tidy');
    const roomCheck = page.locator('button.hut-check-circle').first();
    const roomLabel = await roomCheck.getAttribute('aria-label');
    await roomCheck.click();
    await page.waitForTimeout(450);
    assert.equal(await page.getByRole('button', { name: roomLabel }).count(), 0, 'Room chore should slide away after ticking');

    // Rewards tab: redeem existing reward + parent PIN unlock to create a new reward
    await page.getByRole('button', { name: '⭐ Rewards' }).click();
    await page.getByRole('button', { name: /Redeem for .* 10/ }).click();
    await page.waitForSelector('text=redeemed');

    await page.getByRole('button', { name: /Parent: Manage Rewards/ }).click();
    await page.getByPlaceholder('Parent PIN').fill('1111');
    await page.getByRole('button', { name: 'Unlock', exact: true }).click();
    await page.getByRole('button', { name: '+ Add Reward' }).click();
    await page.getByPlaceholder('e.g. Trip to Bowling Alley').fill('Playwright Bowling Trip');
    await page.getByRole('button', { name: 'Save Reward' }).click();
    await page.waitForSelector('text=Playwright Bowling Trip');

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
    await page.waitForTimeout(450);
    assert.equal(await itemBtn.count(), 0, 'Grocery item should slide away after ticking');
    await page.waitForSelector('button:has-text("Completed (")');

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
    await page.getByRole('button', { name: '🔔 Test Pop-Up' }).first().click();
    await page.waitForSelector('text=Doorbell / Person Detected');
    await page.getByRole('button', { name: /Dismiss/ }).click();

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

  await test('Settings: Owner PIN gate, all 6 sub-menus, 8 classic themes & 7 full themes work', async () => {
    await page.locator('.hut-rail a[href="settings"]').click();
    await page.waitForSelector('text=Hut Owner Settings');
    await page.getByPlaceholder('Owner PIN').fill('1111');
    await page.getByRole('button', { name: 'Unlock', exact: true }).click();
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

    await page.getByRole('button', { name: /Updates & Backup/ }).click();
    await page.waitForSelector('text=Export JSON Backup');
    await page.getByRole('button', { name: '🔄 Check for Updates' }).click();
    await page.waitForSelector('text=latest version');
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
    const relevantConsoleErrors = consoleErrors.filter(e =>
      !e.includes('open-meteo') && !e.includes('status of 503'));
    assert.equal(relevantConsoleErrors.length, 0, `Console errors: ${relevantConsoleErrors.join('; ')}`);
  });
} finally {
  await browser.close();
}

console.log(`\nSummary: ${passed} passed, ${failures.length} failed.`);
if (failures.length > 0) process.exit(1);
