
import { chromium } from 'playwright-core';
const browser = await chromium.connectOverCDP('http://127.0.0.1:9334');
const ctxs = browser.contexts();
console.log('contexts:', ctxs.length);
for (let ci=0; ci<ctxs.length; ci++) {
  const pages = ctxs[ci].pages();
  console.log('ctx', ci, 'pages:', pages.length);
  for (const p of pages) {
    let url='?'; try { url = p.url(); } catch {}
    console.log('  page url:', url);
    let count=0; const kinds={};
    p.on('console', m => { count++; const k=m.type(); kinds[k]=(kinds[k]||0)+1; });
    p.on('pageerror', e => { count++; kinds['pageerror']=(kinds['pageerror']||0)+1; });
    await new Promise(r=>setTimeout(r,5000));
    console.log('  msgs in 5s:', count, JSON.stringify(kinds));
  }
}
await browser.close();
