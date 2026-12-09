import { mkdir, readFile, readdir } from 'node:fs/promises';
import { isAbsolute, join, relative, resolve, sep } from 'node:path';
import { chromium } from 'playwright';

const [output, baseUrl] = process.argv.slice(2);
const site = resolve(output);
const base = new URL(baseUrl.replace(/\/+$/, '') + '/');
const publications = [
  { kind: 'analysis', folder: 'rozbory', selector: 'a[data-analysis-pdf]' },
  { kind: 'worksheet', folder: 'pracovni-listy', selector: 'a[data-worksheet-pdf]' },
];

const literature = join(site, 'cjl');
const folders = await readdir(literature, { withFileTypes: true });
const articles = [];
for (const folder of folders.filter(entry => entry.isDirectory())) {
  const html = await readFile(join(literature, folder.name, 'index.html'), 'utf8');
  const match = html.match(/\bdata-analysis-pdf="([a-z0-9][a-z0-9_-]*\.pdf)"/);
  if (match) articles.push({ route: 'cjl/' + encodeURIComponent(folder.name) + '/', filename: match[1] });
}
if (new Set(articles.map(article => article.filename)).size !== articles.length) {
  throw new Error('Duplicate download filenames in literature pages.');
}
if (articles.length === 0) {
  console.log('No marked literature pages to export.');
  process.exit(0);
}

await Promise.all(publications.map(item => mkdir(join(site, 'pdf', item.folder), { recursive: true })));
const browser = await chromium.launch();
try {
  const context = await browser.newContext({ colorScheme: 'light', serviceWorkers: 'block' });
  await context.route('**/*', async route => {
    const url = new URL(route.request().url());
    // Resolve the configured origin against this build on disk.
    if (url.origin !== base.origin || !url.pathname.startsWith(base.pathname)) {
      await route.abort();
      return;
    }
    const pathname = decodeURIComponent(url.pathname.slice(base.pathname.length));
    const file = resolve(site, pathname, ...(url.pathname.endsWith('/') ? ['index.html'] : []));
    const localPath = relative(site, file);
    if (isAbsolute(localPath) || localPath === '..' || localPath.startsWith('..' + sep)) {
      await route.fulfill({ status: 404 });
      return;
    }
    try {
      await route.fulfill({ path: file });
    } catch (error) {
      if (error.code !== 'ENOENT') throw error;
      await route.fulfill({ status: 404 });
    }
  });

  const page = await context.newPage();
  await page.emulateMedia({ media: 'print' });
  for (const article of articles) {
    const url = new URL(article.route, base);
    const response = await page.goto(url.href, { waitUntil: 'load' });
    if (!response?.ok()) throw new Error('Could not render ' + url.href);

    for (const publication of publications) {
      const expected = new URL('pdf/' + publication.folder + '/' + article.filename, base);
      if (await page.locator(publication.selector).getAttribute('href') !== expected.href) {
        throw new Error('Unexpected PDF download link on ' + url.href + ': ' + publication.folder);
      }
    }

    await page.evaluate(async cssUrl => {
      if (![...document.styleSheets].some(sheet => sheet.href === cssUrl)) {
        throw new Error('Could not load the site stylesheet.');
      }
      document.documentElement.dataset.analysisExport = 'true';
      // The reading-area entrance animation must not carry opacity into a PDF.
      if (getComputedStyle(document.getElementById('main-content')).opacity !== '1') {
        throw new Error('Article is not fully visible in print.');
      }
      for (const details of document.querySelectorAll('.article-content details:not(.inline-toc)')) {
        details.open = true;
      }
      await document.fonts.ready;
    }, new URL('style.css', base).href);

    for (const publication of publications) {
      await page.evaluate(kind => {
        const article = document.querySelector('main.article-content');
        const parts = [...article.children];
        const intro = parts.findIndex(element => element.classList.contains('article-intro-container'));
        const analysis = parts.findIndex(element => element.id === 'rozbor-dila');
        const worksheet = parts.findIndex(element => element.id === 'cvicny-pracovni-list');
        const sources = parts.findIndex(element => element.id === 'zdroje-a-metodika');
        if (intro < 0 || analysis <= intro || worksheet <= analysis || sources <= worksheet) {
          throw new Error('Unexpected section order on ' + location.pathname);
        }
        const worksheetParts = parts.slice(worksheet + 1, sources);
        const excerpt = worksheetParts.findIndex(element => element.id === 'umelecky-vynatek');
        const nonfiction = worksheetParts.findIndex(element => element.id === 'neumelecka-ukazka');
        const questions = worksheetParts.findIndex(element => element.id === 'otazky');
        const solution = worksheetParts.findIndex(element => element.id === 'vzorove-reseni');
        if (excerpt < 0 || nonfiction <= excerpt || questions <= nonfiction || solution <= questions) {
          throw new Error('Unexpected worksheet section order on ' + location.pathname);
        }
        const hasExcerpt = (start, end) => worksheetParts.slice(start + 1, end).some(element => {
          const quote = element.matches('blockquote') ? element : element.querySelector('blockquote');
          return Boolean(quote?.textContent.trim());
        });
        if (!hasExcerpt(excerpt, nonfiction) || !hasExcerpt(nonfiction, questions)) {
          throw new Error('Both source texts must be embedded on ' + location.pathname);
        }
        const modelAnswer = worksheetParts.slice(solution + 1).find(element => element.matches('details.solution-toggle[open]'));
        if (!modelAnswer || !modelAnswer.querySelector('p, li')?.textContent.trim()) {
          throw new Error('Missing model answer on ' + location.pathname);
        }
        for (const [index, element] of parts.entries()) {
          const omit = kind === 'analysis'
            ? index >= worksheet && index < sources
            : index > intro && index < worksheet;
          element.toggleAttribute('data-pdf-excluded', omit);
        }
        const title = kind === 'analysis' ? 'Rozbor' : 'Pracovní list';
        document.title = article.querySelector('h1.heading').textContent.trim() + ' – ' + title;
      }, publication.kind);

      await page.pdf({
        path: join(site, 'pdf', publication.folder, article.filename),
        format: 'A4',
        margin: { top: '13mm', right: '15mm', bottom: '16mm', left: '15mm' },
        displayHeaderFooter: true,
        headerTemplate: '<span></span>',
        footerTemplate: '<div style="width:100%;text-align:center;font:9px sans-serif;color:#555"><span class="pageNumber"></span> / <span class="totalPages"></span></div>',
        outline: true,
        tagged: true,
      });
    }
    console.log('Exported analysis and worksheet: ' + article.filename);
  }
} finally {
  await browser.close();
}

