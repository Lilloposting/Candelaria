// Mira las barras y textos de los minijuegos sin Unity: pinta en Chromium los mismos triángulos que SistemaMinis le pasa a UI Toolkit. El escenario 3D no sale aquí: para eso está FotosMinis.cs.
// 1) CANDE_CAPTURAS=<json> dotnet run --project ../net/Pruebas.csproj -- VerMinis    2) node ver.js <json> <salida> [fuente.ttf] [tipo...]
const { chromium } = require('playwright'), fs = require('fs'), path = require('path');
const pagina = `<body style="margin:0;background:#000"><canvas id=c width=1600 height=900></canvas><script>
const W=1600,H=900,OX=200,OY=112,gl=document.createElement('canvas');gl.width=W;gl.height=H;const g=gl.getContext('webgl',{premultipliedAlpha:true,preserveDrawingBuffer:true,antialias:false});
const sh=(t,s)=>{const o=g.createShader(t);g.shaderSource(o,s);g.compileShader(o);return o},pr=g.createProgram();
g.attachShader(pr,sh(g.VERTEX_SHADER,'attribute vec2 p;attribute vec4 c;uniform vec4 m;uniform vec2 e;varying vec4 k;void main(){vec2 q=vec2(m.x*p.x-m.y*p.y,m.y*p.x+m.x*p.y)+m.zw;gl_Position=vec4(q.x/800.-1.,1.-q.y/450.,0.,1.);k=vec4(c.rgb*c.a,c.a);}'));g.attachShader(pr,sh(g.FRAGMENT_SHADER,'precision mediump float;varying vec4 k;void main(){gl_FragColor=k;}'));g.linkProgram(pr);g.useProgram(pr);g.enable(g.BLEND);g.blendFunc(g.ONE,g.ONE_MINUS_SRC_ALPHA);
const bv=g.createBuffer(),bi=g.createBuffer(),d64=s=>Uint8Array.from(atob(s),c=>c.charCodeAt(0));
// recorte de triángulos mal orientados: UI Toolkit solo dibuja los que van en el sentido del reloj
g.enable(g.CULL_FACE);g.frontFace(g.CCW);g.cullFace(g.FRONT);
window.pinta=(f)=>{const c=document.getElementById('c').getContext('2d');c.setTransform(1,0,0,1,0,0);const f0=c.createLinearGradient(0,0,0,H);f0.addColorStop(0,'#31425e');f0.addColorStop(1,'#59615a');c.fillStyle=f0;c.fillRect(0,0,W,H);c.fillStyle='rgba(20,10,26,'+0.55*f.v+')';c.fillRect(0,0,W,H);
 const co=Math.cos(f.g)*f.z,se=Math.sin(f.g)*f.z,cx=OX+600+f.x,cy=OY+330+f.y,mx=cx-(co*600-se*330),my=cy-(se*600+co*330);
 f.c.forEach((q,k)=>{g.clearColor(0,0,0,0);g.clear(g.COLOR_BUFFER_BIT);const v=d64(q.v),i=d64(q.i);g.bindBuffer(g.ARRAY_BUFFER,bv);g.bufferData(g.ARRAY_BUFFER,v,g.STREAM_DRAW);g.bindBuffer(g.ELEMENT_ARRAY_BUFFER,bi);g.bufferData(g.ELEMENT_ARRAY_BUFFER,i,g.STREAM_DRAW);const p=g.getAttribLocation(pr,'p'),a=g.getAttribLocation(pr,'c');g.enableVertexAttribArray(p);g.enableVertexAttribArray(a);g.vertexAttribPointer(p,2,g.FLOAT,false,12,0);g.vertexAttribPointer(a,4,g.UNSIGNED_BYTE,true,12,8);g.uniform4f(g.getUniformLocation(pr,'m'),co,se,mx,my);g.drawElements(g.TRIANGLES,i.length/2,g.UNSIGNED_SHORT,0);
  c.save();c.setTransform(1,0,0,1,0,0);if(k==0){c.setTransform(co,se,-se,co,mx,my);c.beginPath();c.roundRect(0,0,1200,660,34);c.clip();c.setTransform(1,0,0,1,0,0);}c.drawImage(gl,0,0);
  for(const [s,x,y,tam,esc,gi,al,ali,col,filo] of q.t){c.setTransform(co,se,-se,co,mx,my);c.translate(x,y);c.rotate(gi);c.scale(esc,esc);c.globalAlpha=al;c.font='800 '+tam+'px Cande, "Baloo 2", "DejaVu Sans", sans-serif';c.textBaseline='middle';c.textAlign=ali<0?'left':ali>0?'right':'center';if(!filo.endsWith(',0)')){c.strokeStyle=filo;c.lineJoin='round';c.lineWidth=Math.max(4,tam*0.16);c.strokeText(s,0,tam*0.05);c.fillStyle=filo;c.fillText(s,0,tam*0.08+tam*0.05);}c.fillStyle=col;c.fillText(s,0,tam*0.05);}c.restore();});};
</script>`;
(async () => {
  const [, , ent, sal, fuente, ...tipos] = process.argv; fs.mkdirSync(sal, { recursive: true }); const b = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] }), p = await b.newPage({ viewport: { width: 1600, height: 900 } }); p.on('console', m => console.log(m.text())); p.on('pageerror', e => console.log('error', e.message));
  await p.setContent(pagina); if (fuente && fs.existsSync(fuente)) await p.evaluate(async s => { const f = new FontFace('Cande', 'url(data:font/ttf;base64,' + s + ')'); await f.load(); document.fonts.add(f); }, fs.readFileSync(fuente).toString('base64'));
  for (const f of fs.readdirSync(ent).filter(x => x.endsWith('.json'))) {
    const t = f.slice(0, -5); if (tipos.length && !tipos.includes(t)) continue; const c = JSON.parse(fs.readFileSync(path.join(ent, f), 'utf8')), fotos = [];
    for (let i = 0; i < c.length; i++) { await p.evaluate(q => window.pinta(q), c[i]); const a = path.join(sal, `${t}_${i}.png`); await p.screenshot({ path: a }); fotos.push(fs.readFileSync(a).toString('base64')); }
    const h = await b.newPage({ viewport: { width: 1640, height: Math.ceil(fotos.length / 2) * 468 } }); await h.setContent('<body style="margin:0;background:#111;display:flex;flex-wrap:wrap;gap:8px">' + fotos.map(s => `<img width=816 src="data:image/png;base64,${s}">`).join('')); await h.waitForTimeout(150); await h.screenshot({ path: path.join(sal, t + '.png') }); await h.close(); console.log(t, c.length);
  }
  await b.close();
})();
