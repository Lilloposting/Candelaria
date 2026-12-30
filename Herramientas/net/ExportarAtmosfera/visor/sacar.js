// Saca capturas del ambiente sin Unity. Uso: node sacar.js <carpeta> <toma> [toma...]
// Las tomas "p_..." son del pueblo real: ademas necesitan <carpeta>/ciudad con lo que exporta VerCiudad, y en datos/ lo que deja "Atmosfera.csproj -- ciudad".
// <carpeta> tiene datos/ (lo que deja "Atmosfera.csproj -- visor <carpeta>/datos") y node_modules/three. Necesita playwright.
const {chromium}=require('playwright'),http=require('http'),fs=require('fs'),path=require('path');
const raiz=path.resolve(process.argv[2]), sombras=path.resolve(__dirname,'../../../../Assets/Candelaria/Resources/Shaders');
const tipos={'.js':'text/javascript','.html':'text/html','.json':'application/json'};
http.createServer((q,r)=>{const u=decodeURIComponent(q.url.split('?')[0]);const f=u.startsWith('/shaders/')?path.join(sombras,u.slice(9)):/^\/(datos|node_modules|ciudad)\//.test(u)?path.join(raiz,u):path.join(__dirname,u);const m=/\?a=(\d+)&b=(\d+)/.exec(q.url); if(m){const n=m[2]-m[1],d=Buffer.alloc(n),h=fs.openSync(f);fs.readSync(h,d,0,n,+m[1]);fs.closeSync(h);r.writeHead(200,{'content-type':'application/octet-stream'});return r.end(d);} fs.readFile(f,(e,d)=>{if(e){r.writeHead(404);r.end();}else{r.writeHead(200,{'content-type':tipos[path.extname(f)]||'application/octet-stream'});r.end(d);}})}).listen(0,async function(){
  const b=await chromium.launch();
  for(const n of process.argv.slice(3)){ const p=await b.newPage({viewport:{width:960,height:540}}); p.on('console',m=>{if(/ERROR/.test(m.text()))console.log(m.text().slice(0,900))}); p.on('pageerror',e=>console.log('ERR',e.message));
    try{ await p.goto('http://127.0.0.1:'+this.address().port+'/visor.html'); await p.waitForFunction('window.listo',null,{timeout:40000}); await p.evaluate(n=>window.render(n),n); await p.screenshot({path:path.join(raiz,'out_'+n+'.png')}); }catch(e){console.log(n,e.message.slice(0,200));} await p.close(); }
  await b.close(); process.exit(0);
});
