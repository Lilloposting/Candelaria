const {chromium}=require('playwright'),http=require('http'),fs=require('fs'),path=require('path');
const [,,sal,query,w,h]=process.argv;const raiz=__dirname;const tipos={'.html':'text/html','.js':'text/javascript','.json':'application/json'};
const s=http.createServer((q,r)=>{const f=path.join(raiz,decodeURIComponent(q.url.split('?')[0]));fs.readFile(f,(e,d)=>{if(e){r.writeHead(404);r.end();return}r.writeHead(200,{'content-type':tipos[path.extname(f)]||'application/octet-stream'});r.end(d)})}).listen(0,async()=>{
const b=await chromium.launch();const p=await b.newPage({viewport:{width:+(w||1500),height:+(h||850)}});p.on('console',m=>{if(m.type()!='warning')console.log(m.text().slice(0,600))});p.on('pageerror',e=>console.log('ERR',e.message));
await p.goto(`http://127.0.0.1:${s.address().port}/ver.html?${query||''}`);await p.waitForFunction('window.listo===true',{timeout:50000}).catch(e=>console.log('timeout'));await p.screenshot({path:sal});await b.close();s.close()});
