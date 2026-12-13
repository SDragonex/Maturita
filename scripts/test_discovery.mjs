import assert from 'node:assert/strict';
import { after, before, test } from 'node:test';
import { chromium } from 'playwright';

const base = new URL(process.env.MATURITA_PREVIEW_URL || 'http://127.0.0.1:8765/Maturita/');
const catalogUrl = new URL('posts/cesky-jazyk-literatura/', base);
let browser;

before(async () => { browser = await chromium.launch(); });
after(async () => { await browser?.close(); });

test('vzhled a velikost písma lze měnit i při blokovaném úložišti', async () => {
  const page = await browser.newPage({ colorScheme: 'dark' });
  const errors = [];
  page.on('pageerror', error => errors.push(error.message));
  try {
    await page.addInitScript(() => {
      Object.defineProperty(window, 'localStorage', {
        get() { throw new DOMException('Storage blocked', 'SecurityError'); },
      });
    });
    await page.goto(new URL('psp/07-ip-adresovani/', base).href);
    const readingToggle = page.getByRole('button', { name: 'Vzhled a čtení' });
    const dialog = page.locator('#reading-dialog');
    await readingToggle.click();
    assert.ok(await dialog.isVisible());
    await dialog.locator('#theme-choice-light').click();
    await dialog.locator('[data-size="22"]').click();
    await page.keyboard.press('Escape');
    assert.equal(await dialog.isVisible(), false);
    await readingToggle.click();
    assert.equal(await dialog.locator('#theme-choice-light').getAttribute('aria-pressed'), 'true');
    assert.equal(await dialog.locator('[data-size="22"]').getAttribute('aria-pressed'), 'true');
    assert.equal(await page.locator('html').evaluate(html => html.style.colorScheme), 'light');

    await dialog.locator('#theme-choice-system').click();
    assert.equal(await page.locator('html').evaluate(html => html.style.colorScheme), 'dark');
    await page.emulateMedia({ colorScheme: 'light' });
    await page.waitForFunction(() => document.documentElement.style.colorScheme === 'light');
    assert.deepEqual(errors, []);
  } finally {
    await page.close();
  }
});

test('vyhledávání najde díla i pojmy a odmítne nesouvisející shody', async () => {
  const page = await browser.newPage();
  try {
    for (const [query, expected, isBook] of [
      ['Kytici', /Kytice/, true],
      ['maly princ', /Malý princ/, true],
      ['DNS', /Internet a jeho služby|Adresování|servery/, false],
      ['C#', /C#/, false]
    ]) {
      await page.goto(base.href);
      const input = page.locator('pagefind-searchbox input[type="search"], pagefind-searchbox input[role="combobox"]');
      await input.fill(query);
      const result = page.getByRole('option').first();
      await result.waitFor();
      assert.match(await result.innerText(), expected);
      if (isBook) {
        await input.press('Enter');
        await page.waitForURL(/\/cjl\//);
        assert.match(await page.locator('h1').innerText(), expected);
      } else {
        assert.match(await result.innerText(), /Aplikační software|Sítě a programování/i);
      }
    }
    await page.goto(base.href);
    await page.locator('pagefind-searchbox input[role="combobox"]').fill('xyzq123456');
    await page.locator('.pf-searchbox-empty').waitFor({ timeout: 5000 });
    assert.equal(await page.getByRole('option').count(), 0);
  } finally {
    await page.close();
  }
});

test('na mobilu jsou předměty a první položka katalogu vidět bez posunu', async () => {
  const page = await browser.newPage({ viewport: { width: 390, height: 844 } });
  try {
    await page.goto(base.href);
    await page.evaluate(() => document.fonts.ready);
    const subjects = page.locator('.study-subjects a');
    assert.equal(await subjects.count(), 4);
    for (const subject of await subjects.all()) {
      const box = await subject.boundingBox();
      assert.ok(box && box.y + box.height <= 844, await subject.innerText());
    }
    await subjects.filter({ hasText: 'Český jazyk a literatura' }).click();
    await page.evaluate(() => document.fonts.ready);
    const first = await page.locator('.catalog-table tbody a').first().boundingBox();
    assert.ok(first && first.y + first.height <= 844, 'První kniha má být vidět v úvodním okně.');
  } finally {
    await page.close();
  }
});

test('návrat z knihy obnoví všechny filtry katalogu', async () => {
  const page = await browser.newPage({ viewport: { width: 390, height: 844 } });
  try {
    await page.goto(catalogUrl.href);
    const query = page.locator('#catalog-query');
    const category = page.locator('#catalog-category');
    assert.equal(await page.locator('#catalog-worksheet').count(), 0);
    const hamlet = page.getByRole('link', { name: /Hamlet/ });
    const romeo = page.getByRole('link', { name: /Romeo a Julie/ });
    await query.fill('shakespeare');
    await category.selectOption('0');
    assert.ok(await hamlet.isVisible());
    assert.ok(await romeo.isVisible());
    await romeo.press('Enter');
    await page.waitForURL(/\/cjl\/08-romeo-a-julie\//);
    await page.getByRole('link', { name: 'Procvičit na webu' }).press('Enter');
    assert.equal(new URL(page.url()).hash, '#cvicny-pracovni-list');
    assert.equal(new URL(page.url()).searchParams.get('q'), 'shakespeare');
    await page.locator('.inline-toc > summary').press('Enter');
    await page.locator('.inline-toc').getByRole('link', { name: 'Rozbor díla', exact: true }).press('Enter');
    assert.equal(new URL(page.url()).hash, '#rozbor-dila');
    assert.equal(new URL(page.url()).searchParams.get('cat'), '0');
    await page.getByRole('link', { name: /Školní seznam literatury/ }).click();
    assert.equal(await query.inputValue(), 'shakespeare');
    assert.equal(await category.inputValue(), '0');
    assert.ok(await romeo.isVisible());
    assert.ok(await hamlet.isVisible());

    const printed = await page.evaluate(() => new Promise(resolve => {
      window.print = () => {
        const status = document.getElementById('catalog-status').textContent;
        window.dispatchEvent(new Event('afterprint'));
        resolve(status);
      };
      window.executePrint('all');
    }));
    assert.match(printed, /Zobrazeno 97 z 97/);
    assert.equal(await query.inputValue(), 'shakespeare');
    assert.equal(await category.inputValue(), '0');
    assert.match(await page.locator('#catalog-status').innerText(), /Zobrazeno 2 z 97/);
  } finally {
    await page.close();
  }
});

test('filtrovaný katalog nezobrazuje prázdné tabulky ani neoznačuje skrytou část', async () => {
  const page = await browser.newPage({ viewport: { width: 1440, height: 900 } });
  try {
    await page.goto(catalogUrl.href);
    const filter = page.locator('#catalog-query');
    const tables = page.locator('.catalog-table:visible');
    const current = page.locator('.right-rail a[aria-current="location"]');
    await filter.fill('shakespeare');
    assert.equal(await tables.count(), 1);
    await current.filter({ hasText: 'Světová a česká literatura do konce 18. století' }).waitFor({ timeout: 5000 });

    await filter.fill('xyzq123456');
    assert.equal(await tables.count(), 0);
    await current.waitFor({ state: 'detached', timeout: 5000 });
    assert.match(await page.locator('#catalog-status').innerText(), /Nic nenalezeno/);
  } finally {
    await page.close();
  }
});
