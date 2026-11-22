// Chromium text-measuring probe (probe/README.md): measures, in headless Chromium through Playwright, the strings of
// the GDI+ probe (probe/cases.json) in the same fonts at the same CSS pixel sizes (pt * 96 / 72), and records through
// the DevTools protocol (CSS.getPlatformFontsForNode) which platform fonts rendered the script strings.
//
//   node probe.js <cases.json> <out.json> [label]
//
// Every string is measured as a span with white-space: pre; display: inline-block; line-height: normal;
// font-style: normal, by getBoundingClientRect (CSS pixels, deviceScaleFactor 1). Needs require('playwright').

'use strict';
const fs = require('fs');
const path = require('path');
const { chromium } = require('playwright');

const [casesPath, outPath, label = 'run'] = process.argv.slice(2);
if (!casesPath || !outPath) {
  console.error('usage: node probe.js <cases.json> <out.json> [label]');
  process.exit(2);
}
const cases = JSON.parse(fs.readFileSync(casesPath, 'utf8'));

function range(from, to) {
  const list = [];
  for (let c = from; c <= to; c++) list.push(String.fromCharCode(c));
  return list;
}
const textStrings = [...cases.strings, ...range(0x20, 0x7e)];
const symbolStrings = [...cases.strings, ...range(0x20, 0xff), ...range(0xf020, 0xf0ff)];
const bitmapStrings = [...range(0x20, 0x7e), ...Array.from(cases.bitmapExtraChars)];
const symbolFonts = new Set(cases.symbolFonts);
const pxOf = (pt) => (pt * 96) / 72;

// Measures one batch in the page: a list of {family, px, weight, strings}; returns per job {w: [], h: []}.
async function measureBatch(page, jobs) {
  return page.evaluate((jobs) => {
    const root = document.getElementById('root');
    const spans = [];
    const frag = document.createDocumentFragment();
    for (const job of jobs) {
      const list = [];
      for (const s of job.strings) {
        const span = document.createElement('span');
        span.className = 'm';
        span.style.fontFamily = JSON.stringify(job.family);
        span.style.fontSize = job.px + 'px';
        span.style.fontWeight = String(job.weight);
        span.textContent = s;
        frag.appendChild(span);
        frag.appendChild(document.createElement('br'));
        list.push(span);
      }
      spans.push(list);
    }
    root.appendChild(frag);
    const result = spans.map((list) => {
      const w = [], h = [];
      for (const span of list) {
        const r = span.getBoundingClientRect();
        w.push(r.width);
        h.push(r.height);
      }
      return { w, h };
    });
    root.textContent = '';
    return result;
  }, jobs);
}

const collapse = (h) => (h.length > 0 && h.every((v) => v === h[0]) ? h[0] : h);

async function main() {
  const started = Date.now();
  let browser, channel = 'chromium';
  try {
    browser = await chromium.launch({ channel: 'chromium' });
  } catch (e) {
    console.log(`channel chromium unavailable (${e.message.split('\n')[0]}), using the default headless shell`);
    channel = 'default';
    browser = await chromium.launch();
  }
  const context = await browser.newContext({ deviceScaleFactor: 1, viewport: { width: 1600, height: 1200 } });
  const page = await context.newPage();
  await page.setContent(`<!doctype html><html><head><meta charset="utf-8"><style>
    html, body { margin: 0; padding: 0; }
    span.m { white-space: pre; display: inline-block; line-height: normal; font-style: normal; margin: 0; padding: 0;
             border: 0; font-kerning: auto; font-variant-ligatures: normal; }
  </style></head><body><div id="root"></div><div id="cdp"></div></body></html>`);

  const cdp = await context.newCDPSession(page);
  await cdp.send('DOM.enable');
  await cdp.send('CSS.enable');

  // Creates spans in #cdp, then returns, per span, the platform fonts that rendered it.
  async function platformFonts(items) {
    await page.evaluate((items) => {
      const host = document.getElementById('cdp');
      host.textContent = '';
      items.forEach((it, i) => {
        const span = document.createElement('span');
        span.className = 'm';
        span.id = 'p' + i;
        span.style.fontFamily = JSON.stringify(it.family);
        span.style.fontSize = it.px + 'px';
        span.style.fontWeight = String(it.weight);
        span.textContent = it.text;
        host.appendChild(span);
        host.appendChild(document.createElement('br'));
      });
    }, items);
    const { root } = await cdp.send('DOM.getDocument', { depth: 1 });
    const result = [];
    for (let i = 0; i < items.length; i++) {
      const { nodeId } = await cdp.send('DOM.querySelector', { nodeId: root.nodeId, selector: '#p' + i });
      const rect = await page.evaluate((id) => {
        const r = document.getElementById(id).getBoundingClientRect();
        return [r.width, r.height];
      }, 'p' + i);
      let fonts;
      try {
        const res = await cdp.send('CSS.getPlatformFontsForNode', { nodeId });
        fonts = res.fonts.map((f) => ({
          familyName: f.familyName, postScriptName: f.postScriptName, isCustomFont: f.isCustomFont, glyphCount: f.glyphCount,
        }));
      } catch (e) {
        fonts = { error: e.message };
      }
      result.push({ w: rect[0], h: rect[1], fonts });
    }
    await page.evaluate(() => { document.getElementById('cdp').textContent = ''; });
    return result;
  }

  const out = {
    label,
    started: new Date(started).toISOString(),
    browserVersion: browser.version(),
    channel,
    userAgent: await page.evaluate(() => navigator.userAgent),
    platform: `${process.platform} ${process.arch}`,
    playwrightVersion: require('playwright/package.json').version,
    units: 'CSS pixels (deviceScaleFactor 1); px = pt * 96 / 72',
    css: 'white-space: pre; display: inline-block; line-height: normal; font-style: normal',
    strings: { text: textStrings, symbol: symbolStrings, bitmap: bitmapStrings },
  };

  // (b) the strings in each font, size and weight; one platform-font sample per font and weight.
  console.log('  strings...');
  out.measure = [];
  out.fontSamples = [];
  for (const family of cases.fonts) {
    const isSymbol = symbolFonts.has(family);
    const strings = isSymbol ? symbolStrings : textStrings;
    const jobs = [];
    for (const weight of [400, 700])
      for (const pt of cases.sizesPt) jobs.push({ family, px: pxOf(pt), pt, weight, strings });
    const results = await measureBatch(page, jobs);
    jobs.forEach((job, i) => out.measure.push({
      font: family, sizePt: job.pt, px: job.px, weight: job.weight, strings: isSymbol ? 'symbol' : 'text',
      w: results[i].w, h: collapse(results[i].h),
    }));
    const samples = [];
    for (const weight of [400, 700]) {
      samples.push({ family, px: 16, weight, text: 'Hello World', what: 'Hello World' });
      if (isSymbol) {
        samples.push({ family, px: 16, weight, text: range(0x21, 0x7e).join(''), what: '0x21-0x7E' });
        samples.push({ family, px: 16, weight, text: range(0xa1, 0xff).join(''), what: '0xA1-0xFF' });
        samples.push({ family, px: 16, weight, text: range(0xf021, 0xf0ff).join(''), what: 'U+F021-U+F0FF' });
      }
    }
    const pf = await platformFonts(samples);
    samples.forEach((s, i) => out.fontSamples.push({ font: family, weight: s.weight, px: 16, text: s.what, w: pf[i].w, h: pf[i].h, fonts: pf[i].fonts }));
  }

  // (e) the script strings in the base fonts and the candidate fallback fonts, with their platform fonts.
  console.log('  scripts...');
  const scriptPx = pxOf(cases.scriptSizePt);
  out.scripts = [];
  for (const [group, fonts] of [['base', cases.scriptBaseFonts], ['fallback', cases.fallbackFonts]]) {
    for (const family of fonts) {
      const items = [];
      for (const weight of [400, 700])
        for (const [key, text] of Object.entries(cases.scripts)) items.push({ family, px: scriptPx, weight, text, key });
      const pf = await platformFonts(items);
      items.forEach((it, i) => out.scripts.push({
        group, font: family, sizePt: cases.scriptSizePt, px: scriptPx, weight: it.weight, key: it.key,
        w: pf[i].w, h: pf[i].h, fonts: pf[i].fonts,
      }));
    }
  }

  // Bitmap strikes: per character of strings.bitmap in the fonts with embedded bitmaps, at whole pixel sizes.
  console.log('  bitmap...');
  out.bitmap = [];
  for (const family of cases.bitmapFonts) {
    const jobs = [];
    for (const weight of [400, 700])
      for (const px of cases.bitmapSizesPx) jobs.push({ family, px, weight, strings: bitmapStrings });
    const results = await measureBatch(page, jobs);
    jobs.forEach((job, i) => out.bitmap.push({
      font: family, px: job.px, weight: job.weight, w: results[i].w, h: collapse(results[i].h),
    }));
  }

  out.seconds = Math.round((Date.now() - started) / 100) / 10;
  await browser.close();
  fs.mkdirSync(path.dirname(path.resolve(outPath)), { recursive: true });
  const json = JSON.stringify(out);
  fs.writeFileSync(outPath, json);
  console.log(`${outPath}: ${(json.length / 1048576).toFixed(1)} MB, ${out.seconds} s, ${out.browserVersion} (${channel})`);
}

main().catch((e) => {
  console.error(e);
  process.exit(1);
});
