import assert from 'node:assert/strict';
import { after, before, test } from 'node:test';
import { chromium } from 'playwright';

const base = new URL(process.env.MATURITA_PREVIEW_URL || 'http://127.0.0.1:8765/Maturita/');
const article = new URL('cjl/60-maly-princ/', base);
const mobile = { width: 390, height: 844 };
let browser;

before(async () => { browser = await chromium.launch(); });
after(async () => { await browser?.close(); });

const focused = locator => locator.evaluate(element => element === document.activeElement);

test('mobilní menu uzavře průchod Tab v obou směrech a Escape vrátí fokus', async () => {
  const page = await browser.newPage({ viewport: mobile });
  try {
    await page.goto(article.href);
    const trigger = page.locator('#sidebar-toggle');
    const sidebar = page.locator('#sidebar');
    const close = sidebar.getByRole('button', { name: 'Zavřít menu' });
    const links = sidebar.getByRole('link');

    await trigger.press('Enter');
    assert.equal(await trigger.getAttribute('aria-expanded'), 'true');
    assert.ok(await focused(close), 'Fokus po otevření patří tlačítku uvnitř menu.');
    const last = links.last();
    await page.keyboard.press('Shift+Tab');
    assert.ok(await focused(last), 'Z prvního prvku vede Shift+Tab na poslední odkaz.');
    await page.keyboard.press('Tab');
    assert.ok(await focused(close), 'Z posledního odkazu vede Tab na tlačítko uvnitř menu.');

    for (const link of await links.all()) {
      await page.keyboard.press('Tab');
      assert.ok(await focused(link), 'Každý odkaz v menu je dosažitelný v pořadí.');
    }
    const search = page.locator('.search-block input[role="combobox"]');
    assert.ok(await page.locator('.page-top').evaluate(element => element.inert));
    await search.evaluate(element => element.focus());
    assert.ok(await focused(last), 'Zakryté vyhledávání nemůže převzít fokus.');

    await page.keyboard.press('Escape');
    assert.equal(await trigger.getAttribute('aria-expanded'), 'false');
    assert.ok(await focused(trigger));
    await page.keyboard.press('Tab');
    assert.ok(await focused(page.getByRole('combobox', { name: 'Hledat na webu' })));
  } finally {
    await page.close();
  }
});

test('přepnutí na širší rozložení zavře překryv a uvolní stránku', async () => {
  const page = await browser.newPage({ viewport: mobile });
  try {
    await page.goto(article.href);
    const trigger = page.locator('#sidebar-toggle');
    await trigger.click();
    await page.setViewportSize({ width: 1440, height: 900 });
    await page.waitForFunction(() => document.getElementById('sidebar-toggle').getAttribute('aria-expanded') === 'false', null, { timeout: 5000 });
    assert.ok(await page.getByRole('combobox', { name: 'Hledat na webu' }).isVisible());
    assert.ok(await page.locator('#sidebar a').first().isVisible());
    await page.setViewportSize(mobile);
    await page.waitForFunction(() => document.getElementById('sidebar').inert, null, { timeout: 5000 });
    assert.equal(await trigger.getAttribute('aria-expanded'), 'false');
    await trigger.click();
    await page.mouse.click(350, 420);
    assert.equal(await trigger.getAttribute('aria-expanded'), 'false');
    assert.ok(await focused(trigger));
  } finally {
    await page.close();
  }
});
