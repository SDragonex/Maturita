import assert from 'node:assert/strict';
import { after, before, test } from 'node:test';
import { chromium } from 'playwright';

const base = new URL(process.env.MATURITA_PREVIEW_URL || 'http://127.0.0.1:8765/Maturita/');
const littlePrince = new URL('cjl/60-maly-princ/', base);
let browser;

before(async () => { browser = await chromium.launch(); });
after(async () => { await browser?.close(); });

test('přímý odkaz vede ke skutečnému zadání i bez JavaScriptu', async () => {
  const page = await browser.newPage({ javaScriptEnabled: false, viewport: { width: 390, height: 844 } });
  try {
    for (const [path, anchor, heading] of [
      ['cjl/60-maly-princ/', 'cvicny-pracovni-list', 'Cvičný pracovní list'],
      ['cjl/01-dekameron/', 'otazky-k-ustni-odpovedi', 'Otázky k ústní odpovědi'],
      ['asw/18-internet-sluzby/', 'otazky-k-procviceni', 'Otázky k procvičení'],
      ['psp/21-kolekce/', 'otazky-k-procviceni', 'Otázky k procvičení'],
      ['aj/19-new-technologies-in-my-life/', 'obrazek-a-dialog-mini-ukol', 'Obrázek a dialog: mini úkol']
    ]) {
      await page.goto(new URL(path, base).href);
      const link = page.getByRole('link', { name: 'Procvičit na webu' });
      await link.waitFor({ timeout: 5000 });
      await link.press('Enter');
      assert.equal(new URL(page.url()).hash, `#${anchor}`);
      assert.equal(await page.locator(`#${anchor}`).innerText(), heading);
    }
  } finally {
    await page.close();
  }
});

test('obsah nabízí hlavní části a podkapitoly odkrývá na vyžádání', async () => {
  const titles = ['Rozbor díla', 'Literárněhistorický kontext', 'Cvičný pracovní list', 'Zdroje a metodika'];
  for (const [width, mobile] of [[1440, false], [390, true]]) {
    const page = await browser.newPage({ viewport: { width, height: 844 } });
    try {
      await page.goto(littlePrince.href);
      const container = page.locator(mobile ? '.inline-toc' : '.right-rail');
      if (mobile) await container.locator('summary').first().press('Enter');
      const mainLinks = await container.getByRole('link').allTextContents();
      assert.deepEqual(mainLinks.map(text => text.trim()), titles);
      const subchapter = container.getByRole('link', { name: 'Jazyk a styl', exact: true });
      assert.equal(await subchapter.isVisible(), false);
      await container.getByText('Podkapitoly', { exact: true }).press('Enter');
      await subchapter.press('Enter');
      assert.equal(new URL(page.url()).hash, '#jazyk-a-styl');
    } finally {
      await page.close();
    }
  }
});

test('u otázek lze přejít na obě ukázky a řešení se samo neotevře', async () => {
  const page = await browser.newPage();
  try {
    await page.goto(`${littlePrince.href}#otazky`);
    const excerpts = page.getByRole('navigation', { name: 'Ukázky k otázkám' });
    const literature = excerpts.getByRole('link', { name: 'Umělecký výňatek', exact: true });
    const nonfiction = excerpts.getByRole('link', { name: 'Neumělecká ukázka', exact: true });
    assert.equal(await literature.getAttribute('href', { timeout: 5000 }), '#umelecky-vynatek');
    assert.equal(await nonfiction.getAttribute('href', { timeout: 5000 }), '#neumelecka-ukazka');
    assert.equal(await page.locator('details.solution-toggle').getAttribute('open'), null);
    assert.equal(await page.locator('[data-analysis-pdf], [data-worksheet-pdf]').count(), 2);
  } finally {
    await page.close();
  }
});
