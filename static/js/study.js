"use strict";

const catalogFilterKeys = ['q', 'cat', 'worksheet'];

// 1. Study subject and return links
(() => {
  const article = document.querySelector('[data-subject-catalog]');
  const subjectUrl = article?.dataset.subjectCatalog;
  const current = new URL(location.href);
  document.querySelectorAll('.sidebar-nav a').forEach(link => {
    if (link.href === current.origin + current.pathname) {
      link.setAttribute('aria-current', 'page');
    } else if (link.href === subjectUrl) {
      link.setAttribute('aria-current', 'true');
    }
  });
  const filters = catalogFilterKeys.filter(key => current.searchParams.has(key));
  if (!article || !filters.length) return;
  article.querySelectorAll('a[href]').forEach(link => {
    if (link.href !== subjectUrl && !link.matches('.topic-pagination a')) return;
    const url = new URL(link.href);
    filters.forEach(key => url.searchParams.set(key, current.searchParams.get(key)));
    link.href = url.href;
  });
})();

// 2. Active Chapter Tracking (Scroll Spy)
(() => {
  const tocLinks = document.querySelectorAll('.right-rail .toc-links > a, .inline-toc .toc-links > a');
  if (!tocLinks.length) return;

  const headings = [];
  const linkMap = new Map();

  tocLinks.forEach(link => {
    try {
      const hash = new URL(link.href, window.location.href).hash;
      if (hash && hash.length > 1) {
        const id = decodeURIComponent(hash.slice(1));
        const el = document.getElementById(id);
        if (el) {
          if (!linkMap.has(el)) {
            headings.push(el);
            linkMap.set(el, []);
          }
          linkMap.get(el).push(link);
        }
      }
    } catch (_) {}
  });

  if (!headings.length) return;

  let activeEl = null;
  function setActive(targetEl) {
    if (activeEl === targetEl) return;
    activeEl = targetEl;
    tocLinks.forEach(link => {
      link.classList.remove('active');
      link.removeAttribute('aria-current');
    });
    if (targetEl && linkMap.has(targetEl)) {
      linkMap.get(targetEl).forEach(link => {
        link.classList.add('active');
        link.setAttribute('aria-current', 'location');
      });
    }
  }

  let isManualScroll = false;
  let manualTimer = null;

  const sectionLinks = [...tocLinks, ...document.querySelectorAll('a.study-practice-link')];
  sectionLinks.forEach(link => {
    link.addEventListener('click', () => {
      try {
        const hash = new URL(link.href, window.location.href).hash;
        if (hash && hash.length > 1) {
          const id = decodeURIComponent(hash.slice(1));
          const el = document.getElementById(id);
          if (el) {
            setActive(el);
            isManualScroll = true;
            clearTimeout(manualTimer);
            manualTimer = setTimeout(() => {
              isManualScroll = false;
            }, 800);
          }
        }
      } catch (_) {}
    });
  });

  if (window.location.hash && window.location.hash.length > 1) {
    try {
      const initId = decodeURIComponent(window.location.hash.slice(1));
      const initEl = document.getElementById(initId);
      if (initEl && linkMap.has(initEl)) {
        setActive(initEl);
        isManualScroll = true;
        manualTimer = setTimeout(() => {
          isManualScroll = false;
        }, 800);
      }
    } catch (_) {}
  }

  let ticking = false;
  function updateScrollSpy() {
    const visibleHeadings = headings.filter(heading => heading.getClientRects().length &&
      !heading.closest('details:not([open])'));
    if (isManualScroll && visibleHeadings.includes(activeEl)) {
      ticking = false;
      return;
    }

    const docHeight = document.documentElement.scrollHeight;
    const winHeight = window.innerHeight;
    const scrollY = window.scrollY;
    const maxScroll = docHeight - winHeight;

    if (!visibleHeadings.length || maxScroll <= 10) {
      setActive(visibleHeadings[0] ?? null);
      ticking = false;
      return;
    }

    // When scrolled to the bottom of the page, activate the last heading
    if (winHeight + scrollY >= docHeight - 35) {
      setActive(visibleHeadings.at(-1));
      ticking = false;
      return;
    }

    // Dynamic threshold: normally 130px from top.
    // When near the bottom of the page (remaining scroll < 350px),
    // expand threshold down so headings that cannot scroll to 130px can activate.
    const baseThreshold = 130;
    const remainingScroll = Math.max(0, maxScroll - scrollY);
    let threshold = baseThreshold;
    if (remainingScroll < 350) {
      const factor = (350 - remainingScroll) / 350;
      threshold = baseThreshold + factor * (winHeight * 0.7 - baseThreshold);
    }

    let current = null;
    for (const heading of visibleHeadings) {
      const rect = heading.getBoundingClientRect();
      if (rect.top <= threshold) {
        current = heading;
      } else {
        break;
      }
    }
    setActive(current || visibleHeadings[0]);
    ticking = false;
  }

  function scheduleScrollSpy() {
    if (!ticking) {
      window.requestAnimationFrame(updateScrollSpy);
      ticking = true;
    }
  }

  window.addEventListener('scroll', scheduleScrollSpy, { passive: true });
  document.querySelector('[data-catalog-prefix]')?.addEventListener('catalog-filtered', scheduleScrollSpy);

  if (!isManualScroll) {
    updateScrollSpy();
  }
})();

// Refer back to both passages while working on the worksheet questions.
(() => {
  const worksheet = document.getElementById('cvicny-pracovni-list');
  const questions = document.getElementById('otazky');
  const excerpts = ['umelecky-vynatek', 'neumelecka-ukazka'].map(id => document.getElementById(id));
  if (!worksheet || !questions || excerpts.some(excerpt => !excerpt)) return;

  const nav = document.createElement('nav');
  nav.className = 'worksheet-excerpts';
  nav.setAttribute('aria-label', 'Ukázky k otázkám');
  excerpts.forEach(heading => {
    const link = document.createElement('a');
    link.href = `#${heading.id}`;
    link.textContent = heading.textContent.trim();
    nav.appendChild(link);
  });
  questions.after(nav);
})();

// 3. Mobile Navigation Drawer Behavior
(() => {
  const sidebar = document.getElementById('sidebar');
  const trigger = document.getElementById('sidebar-toggle');
  if (!sidebar || !trigger) return;

  const close = sidebar.querySelector('.sidebar-close');
  const mask = document.getElementById('sidebar-mask');
  const mobile = matchMedia('(max-width: 960px)');
  const background = document.querySelectorAll('.skip-link, .page-top, #main, .right-rail');
  const focusable = [...sidebar.querySelectorAll('button:not([disabled]), a[href]')];
  let open = false;

  function setOpen(nextOpen) {
    const wasOpen = open;
    const sidebarHadFocus = sidebar.contains(document.activeElement);
    open = nextOpen && mobile.matches;
    sidebar.classList.toggle('open', open);
    mask.classList.toggle('open', open);
    document.documentElement.classList.toggle('study-menu-open', open);
    trigger.setAttribute('aria-expanded', String(open));
    sidebar.inert = mobile.matches && !open;
    background.forEach(element => { element.inert = open; });

    if (open) {
      sidebar.setAttribute('role', 'dialog');
      sidebar.setAttribute('aria-modal', 'true');
      close.focus({ preventScroll: true });
    } else {
      sidebar.removeAttribute('role');
      sidebar.removeAttribute('aria-modal');
      if (mobile.matches && (wasOpen || sidebarHadFocus)) {
        trigger.focus({ preventScroll: true });
      } else if (wasOpen) {
        sidebar.querySelector('nav a[href]')?.focus({ preventScroll: true });
      }
    }
  }

  trigger.addEventListener('click', () => setOpen(!open));
  close.addEventListener('click', () => setOpen(false));
  mask.addEventListener('click', () => setOpen(false));
  sidebar.addEventListener('click', event => {
    if (open && event.target.closest('a[href]')) setOpen(false);
  });
  mobile.addEventListener('change', () => setOpen(false));
  document.addEventListener('keydown', event => {
    if (!open) return;
    if (event.key === 'Escape') {
      event.preventDefault();
      event.stopPropagation();
      setOpen(false);
    } else if (event.key === 'Tab') {
      const first = focusable[0];
      const last = focusable.at(-1);
      const active = document.activeElement;
      if (!sidebar.contains(active) || active === (event.shiftKey ? first : last)) {
        event.preventDefault();
        (event.shiftKey ? last : first).focus();
      }
    }
  }, true);
  setOpen(false);
})();

// 4. Catalog Filtering (Literature and subject lists)
(() => {
  const toolbar = document.querySelector('[data-catalog-prefix]');
  if (!toolbar) return;
  const article = toolbar.closest('.article-content');
  const prefix = toolbar.dataset.catalogPrefix;
  const groups = [...article.querySelectorAll('table')].map(table => {
    const rows = [...table.querySelectorAll('tbody tr')].filter(row =>
      [...row.querySelectorAll('a[href]')].some(link => link.href.startsWith(prefix))
    );
    const previous = table.previousElementSibling;
    const next = table.nextElementSibling;
    return { table, rows,
      heading: previous && /^H[2-6]$/.test(previous.tagName) ? previous : null,
      separator: next?.tagName === 'HR' ? next : null
    };
  }).filter(group => group.rows.length);
  if (!groups.length) return;

  // Add .catalog-table to tables
  groups.forEach(group => group.table.classList.add('catalog-table'));

  // Split author and title in literature catalog for clear hierarchy
  if (prefix.includes('/cjl/')) {
    groups.forEach(group => {
      group.rows.forEach(row => {
        const link = row.querySelector('a');
        if (link && link.textContent.includes(': ') && !link.querySelector('.catalog-author')) {
          const parts = link.textContent.split(': ');
          link.innerHTML = `<span class="catalog-author">${parts[0]}:</span> <span class="catalog-title">${parts.slice(1).join(': ')}</span>`;
        }
      });
    });
  }

  // Identify first catalog heading
  const firstCatalogHeading = groups[0].heading || groups[0].table;

  // Find validity alert
  const validityAlert = article.querySelector('blockquote, aside.note');
  validityAlert?.classList.add('catalog-validity');

  // Wrap methodology / criteria elements between validity alert and firstCatalogHeading into details.catalog-rules
  const methodologyElements = [];
  let curr = validityAlert ? validityAlert.nextElementSibling : article.firstElementChild;
  while (curr && curr !== firstCatalogHeading) {
    const next = curr.nextElementSibling;
    if (curr !== toolbar && !curr.classList.contains('article-intro-container') && !curr.classList.contains('study-breadcrumb')) {
      methodologyElements.push(curr);
    }
    curr = next;
  }

  if (methodologyElements.length > 0) {
    const details = document.createElement('details');
    details.className = 'catalog-rules';
    const summary = document.createElement('summary');
    summary.className = 'catalog-rules-summary';
    summary.innerHTML = '<i class="fa-solid fa-file-lines" aria-hidden="true"></i> Pravidla a podklady';
    details.appendChild(summary);

    const innerDiv = document.createElement('div');
    innerDiv.className = 'catalog-rules-content';
    methodologyElements.forEach(el => innerDiv.appendChild(el));
    details.appendChild(innerDiv);

    firstCatalogHeading.parentNode.insertBefore(details, firstCatalogHeading);
  }

  // Move toolbar to the top (right after validity alert or before catalog-rules)
  if (validityAlert && validityAlert.parentNode === article) {
    validityAlert.after(toolbar);
  } else {
    article.insertBefore(toolbar, article.querySelector('.catalog-rules') || firstCatalogHeading);
  }
  toolbar.hidden = false;

  const normalize = text => text.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLocaleLowerCase('cs').trim();
  const metadata = new Map(Array.from(
    toolbar.querySelector('#catalog-metadata')?.content.querySelectorAll('[data-topic-url]') || [],
    entry => [entry.dataset.topicUrl, entry.dataset]
  ));
  groups.forEach(group => {
    group.entries = group.rows.map(row => {
      const link = [...row.querySelectorAll('a[href]')].find(item => item.href.startsWith(prefix));
      const url = link.href;
      const topic = metadata.get(url);
      const text = normalize(`${row.textContent} ${topic?.aliases || ''}`);
      const hasWorksheet = topic?.worksheet !== undefined;
      if (hasWorksheet) {
        const note = document.createElement('span');
        note.className = 'catalog-materials';
        note.textContent = 'Rozbor a pracovní list';
        link.appendChild(note);
      }
      return { row, link, url, text, hasWorksheet, number: row.cells[0].textContent.trim() };
    });
  });
  const total = groups.reduce((sum, group) => sum + group.rows.length, 0);
  const input = toolbar.querySelector('#catalog-query');
  const select = toolbar.querySelector('select');
  const worksheet = toolbar.querySelector('#catalog-worksheet');
  const status = toolbar.querySelector('[role="status"]');
  const clear = toolbar.querySelector('button');

  if (groups.length > 1) {
    groups.forEach((group, index) => {
      const option = document.createElement('option');
      option.value = String(index);
      option.textContent = group.heading?.textContent.trim() || `Část ${index + 1}`;
      select.appendChild(option);
    });
    toolbar.querySelector('.catalog-category').hidden = false;
  }

  function filter(updateHistory = true) {
    const searchText = input.value.trim();
    const query = normalize(searchText);
    const tokens = query.split(/\s+/).filter(Boolean);
    const byNumber = /^\d+$/.test(query) && groups.some(group =>
      group.entries.some(entry => Number(entry.number) === Number(query))
    );
    const params = new URLSearchParams();
    if (searchText) params.set('q', searchText);
    if (select.value) params.set('cat', select.value);
    if (worksheet?.checked) params.set('worksheet', '1');
    const topicSearch = params.size ? `?${params}` : '';
    let count = 0;
    groups.forEach((group, index) => {
      let matches = 0;
      group.entries.forEach(({ row, link, url, text, number, hasWorksheet }) => {
        const visible = (select.value === '' || select.value === String(index)) &&
          (!worksheet?.checked || hasWorksheet) &&
          (byNumber ? Number(number) === Number(query) : tokens.every(token => text.includes(token)));
        row.hidden = !visible;
        if (visible) {
          matches++;
          link.href = url + topicSearch;
        }
      });
      group.table.hidden = matches === 0;
      if (group.heading) group.heading.hidden = matches === 0;
      if (group.separator) group.separator.hidden = matches === 0;
      count += matches;
    });

    status.textContent = count ? `Zobrazeno ${count} z ${total}.` : 'Nic nenalezeno. Zkus jiný název, autora nebo zruš filtr.';
    clear.disabled = !input.value && !select.value && !worksheet?.checked;

    if (updateHistory) {
      const url = new URL(location.href);
      catalogFilterKeys.forEach(key => {
        if (params.has(key)) url.searchParams.set(key, params.get(key));
        else url.searchParams.delete(key);
      });
      history.replaceState(history.state, '', url);
    }
    toolbar.dispatchEvent(new Event('catalog-filtered'));
  }

  input.addEventListener('input', () => filter(true));
  select.addEventListener('change', () => filter(true));
  worksheet?.addEventListener('change', () => filter(true));

  function resetFilter() {
    input.value = '';
    select.value = '';
    if (worksheet) worksheet.checked = false;
    filter(true);
  }
  clear.addEventListener('click', () => {
    resetFilter();
    input.focus();
  });

  document.querySelectorAll('.intro-toc a[href], .right-rail a[href]').forEach(link => {
    link.addEventListener('click', () => {
      const target = decodeURIComponent(new URL(link.href).hash.slice(1));
      if (groups.some(group => group.heading?.id === target && group.heading.hidden)) {
        resetFilter();
      }
    });
  });

  function restoreFilters() {
    const params = new URLSearchParams(location.search);
    input.value = params.get('q') || '';
    select.value = params.get('cat') || '';
    if (select.selectedIndex === -1) select.value = '';
    if (worksheet) worksheet.checked = params.get('worksheet') === '1';
    filter(false);
  }

  window.addEventListener('popstate', restoreFilters);

  window.addEventListener('pageshow', (event) => {
    if (event.persisted) restoreFilters();
  });

  restoreFilters();
})();

// 5. Accessible Table Scroll Wrappers
(() => {
  document.querySelectorAll('.article-content table:not(.catalog-table)').forEach(table => {
    if (!table.parentElement.classList.contains('table-scroll')) {
      const wrapper = document.createElement('div');
      wrapper.className = 'table-scroll';
      wrapper.setAttribute('role', 'region');
      const caption = table.querySelector('caption')?.textContent?.trim();
      wrapper.setAttribute('aria-label', caption ? `Tabulka: ${caption}` : 'Tabulka; při přesahu lze posouvat vodorovně');
      wrapper.tabIndex = 0;
      table.parentNode.insertBefore(wrapper, table);
      wrapper.appendChild(table);
    }
  });
})();

// 6. Direct Print Mode Handling (Ctrl+P without dialog: expand all solutions, restore after print)
(() => {
  let printedDetails = [];
  window.addEventListener('beforeprint', () => {
    if (window.previousPrintState) return;
    printedDetails = [...document.querySelectorAll('.article-content details:not([open])')];
    printedDetails.forEach(item => item.open = true);
  });
  window.addEventListener('afterprint', () => {
    if (printedDetails.length) {
      printedDetails.forEach(item => item.open = false);
      printedDetails = [];
    }
  });
})();
