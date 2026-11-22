// Copyright (c) Ice Tea Group LLC.
// Runs the scenarios and shows each output with its times: this build, native .NET (native.txt) and GDI+ through
// System.Drawing.Common (gdiplus.txt), both written next to index.html by run.ps1.
import { dotnet } from './_framework/dotnet.js'
const parse = t => Object.fromEntries(t.trim().split('\n').filter(l => l.includes('\t')).map(l => { const c = l.split('\t'); return [c[0], c]; }));
const ms = v => v !== undefined && isFinite(+v) && v !== '';
const fmt = v => !ms(v) ? (v === 'n/a' ? 'n/a' : '–') : (+v < 10 ? (+v).toFixed(1) : Math.round(+v)) + ' ms';
const load = f => fetch(f).then(r => r.ok ? r.text() : '').catch(() => '').then(parse);
async function show(result, thumbsJson) {
  const mode = new URLSearchParams(location.search).get('mode') || 'build';
  const live = parse(result), native = await load('native.txt'), gdip = await load('gdiplus.txt');
  const thumbs = Object.fromEntries(JSON.parse(thumbsJson).map(t => [t.name, t.png]));
  const names = Object.keys(live), all3 = names.filter(n => ms(live[n][1]) && ms(native[n]?.[1]) && ms(gdip[n]?.[1]));
  const total = (t, ns) => ns.reduce((s, k) => s + +t[k][1], 0);
  document.getElementById('sum').innerHTML = all3.length
    ? `Total of the ${all3.length} cases all three ran: <b>${fmt(total(gdip, all3))}</b> GDI+ · <b>${fmt(total(native, all3))}</b> SDM native · <b>${fmt(total(live, all3))}</b> SDM in this browser (WebAssembly ${mode}, ${(total(live, all3) / total(gdip, all3)).toFixed(1)}× GDI+)`
    : `Total: <b>${fmt(total(live, names.filter(n => ms(live[n][1]))))}</b> in this browser (WebAssembly ${mode})`;
  const grid = document.getElementById('grid');
  for (const n of names) {
    const c = live[n], nat = native[n]?.[1], g = gdip[n]?.[1];
    const ratio = ms(c[1]) && ms(g) ? (+c[1] / +g).toFixed(1) + '× GDI+' : ms(c[1]) && ms(nat) ? (+c[1] / +nat).toFixed(1) + '× native' : '';
    const same = c[3] === '-' || !native[n] ? '' : native[n][3] === c[3] ? '<span class="ok">pixels identical to SDM native</span>' : '<span class="df">pixels differ from SDM native</span>';
    const img = thumbs[n] ? `<img src="data:image/png;base64,${thumbs[n]}">` : `<div class="noimg">encoder: no image output</div>`;
    grid.insertAdjacentHTML('beforeend', `<div class="t"><div class="n">${n}</div>${img}
      <div class="m"><span class="big">${fmt(c[1])}</span> <span class="lbl">WebAssembly ${mode}</span> <span class="r">${ratio}</span></div>
      <div class="s">GDI+ ${fmt(g)} · SDM native .NET ${fmt(nat)}</div><div class="s">${same}</div></div>`);
  }
}
const { setModuleImports } = await dotnet.create();
setModuleImports('main.js', { setTitle: t => { document.title = t; }, show });
await dotnet.run();
