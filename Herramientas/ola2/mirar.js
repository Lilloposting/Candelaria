// Saca fotos de las pantallas de la ola 2 sin Unity (corre el C# de verdad en Simulador/ y mide con Chromium).
// node mirar.js <salida> <proyecto con la interfaz> <personajes.json> <mapa.json> <ancho> <alto> escena[=fondo.png] [...]
const { chromium } = require('playwright'), { spawnSync } = require('child_process'), path = require('path'), fs = require('fs');
(async () => {
  const [, , sal, ui, per, mapa, W, H, ...esc] = process.argv, uss = path.join(__dirname, 'Ola2.uss'), dll = path.join(process.env.CANDE_OBJ || path.join(__dirname, 'Simulador/.obj'), 'Simulador/bin/Release/net8.0/SimuladorOla2.dll');
  const w = +W, h = +H, k = Math.min(w / 1600, h / 900), b = await chromium.launch(), p = await b.newPage({ viewport: { width: Math.round(w / k), height: Math.round(h / k) }, deviceScaleFactor: k }); p.on('console', m => console.log('   consola: ' + m.text().slice(0, 300))); fs.mkdirSync(sal, { recursive: true });
  for (const x of esc) {
    const [e, fondo] = x.split('='), n = e.replace(/[:.]/g, '_'), html = path.join(sal, `_${n}.html`), med = path.join(sal, `_${n}.txt`); let log = '';
    for (let v = 0; v < 3; v++) {
      const r = spawnSync('dotnet', [dll, e, W, H, html, ui, per, mapa, uss, v ? med : '-', ...(fondo ? [fondo] : [])], { encoding: 'utf8', maxBuffer: 1 << 28 }); log = r.stderr; if (r.status > 1 || !fs.existsSync(html)) { console.log(e, r.status, log.slice(0, 3000)); break; }
      await p.goto('file://' + html); await p.evaluate(() => document.fonts.ready); if (v == 2) break;
      fs.writeFileSync(med, (await p.evaluate(() => [...document.querySelectorAll('div[id]')].map(d => { const c = getComputedStyle(d), n = x => parseFloat(x) || 0, bl = n(c.borderLeftWidth), bt = n(c.borderTopWidth), x = bl + n(c.paddingLeft), y = bt + n(c.paddingTop); return [d.id, d.offsetLeft, d.offsetTop, d.offsetWidth, d.offsetHeight, x, y, d.offsetWidth - x - n(c.paddingRight) - n(c.borderRightWidth), d.offsetHeight - y - n(c.paddingBottom) - n(c.borderBottomWidth), bl, bt].join(' '); }))).join('\n'));
    }
    const fuera = await p.evaluate(() => { const r = []; for (const s of document.querySelectorAll('span._s')) { const d = s.parentElement; if (!d.offsetParent && getComputedStyle(d).position != 'fixed') continue; const c = getComputedStyle(d); if (s.scrollWidth > d.clientWidth + 2 && c.overflow != 'hidden') r.push(d.className + ' «' + s.textContent.slice(0, 40) + '» ' + s.scrollWidth + '>' + d.clientWidth); } return r.slice(0, 8); });
    await p.screenshot({ path: path.join(sal, n + '.png') }); console.log(e, log.trim().replace(/\n/g, ' | ').slice(0, 1200), fuera.length ? '\n   SE SALE: ' + fuera.join('\n            ') : '');
  }
  await b.close();
})();
