# Mide los WAV que deja "Atmosfera.csproj -- audio <carpeta>": pico, RMS, sonoridad, centro del espectro y costura. Uso: python medir.py <carpeta> [filtro] [espectro.png]
import sys, os, wave, numpy as np
from PIL import Image, ImageDraw
d=sys.argv[1]; filtro=sys.argv[2] if len(sys.argv)>2 else ''
def leer(p):
    w=wave.open(p); n=w.getnframes(); c=w.getnchannels(); x=np.frombuffer(w.readframes(n),dtype=np.int16).astype(np.float32)/32768; return x.reshape(-1,c), w.getframerate()
def kw(x,sr):
    # ponderacion K aproximada en frecuencia
    X=np.fft.rfft(x,axis=0); f=np.fft.rfftfreq(len(x),1/sr); g=np.ones_like(f); g*= (f**2/(f**2+38.0**2)); g*=np.where(f>0, 1+0.58*(f**2/(f**2+1500.0**2)),0); return np.fft.irfft(X*g[:,None],len(x),axis=0)
def spec(x,sr,w=700,h=220,fmax=14000):
    m=x.mean(1); N=1024; hop=max(1,(len(m)-N)//w) if len(m)>N else 1; win=np.hanning(N); 
    if len(m)<N+w: m=np.pad(m,(0,N+w))
    cols=[]
    for i in range(0,min(w*hop,len(m)-N),hop): cols.append(np.abs(np.fft.rfft(m[i:i+N]*win)))
    S=20*np.log10(np.array(cols).T+1e-4); f=np.fft.rfftfreq(N,1/sr); fl=np.geomspace(40,fmax,h); idx=np.clip(np.searchsorted(f,fl),0,len(f)-1); S=S[idx][::-1]; S=np.clip((S+45)/80,0,1)
    r=np.clip(S*2.2,0,1); g=np.clip(S*2-0.7,0,1); b=np.clip(0.25+S*0.8-(S>0.75)*0.3,0,1)*(S>0.02); im=Image.fromarray((np.stack([r,g,b],-1)*255).astype(np.uint8)); return im
filas=[]; ims=[]
print('%-18s %5s %6s %6s %6s %6s %7s %7s %5s %7s'%('archivo','seg','pico','rms','LUFS','cresta','centro','DC','clip','costura'))
for a in sorted(os.listdir(d)):
    if not a.endswith('.wav') or filtro not in a: continue
    x,sr=leer(os.path.join(d,a)); p=np.abs(x).max(); r=np.sqrt((x**2).mean()); m=x.mean(1); X=np.abs(np.fft.rfft(m))**2; f=np.fft.rfftfreq(len(m),1/sr); cen=(X*f).sum()/max(X.sum(),1e-9)
    l=-0.691+10*np.log10((kw(x,sr)**2).mean(0).sum()+1e-12); clip=int((np.abs(x)>0.999).sum()); cost=np.abs(x[0]-x[-1]).max(); paso=np.abs(np.diff(x,axis=0)).max()
    print('%-18s %5.2f %6.3f %6.3f %6.1f %6.1f %7.0f %7.4f %5d %7.4f/%.3f'%(a[:-4],len(x)/sr,p,r,l,20*np.log10(p/r) if r>0 else 0,cen,m.mean(),clip,cost,paso))
    if len(sys.argv)>3: im=spec(x,sr); ImageDraw.Draw(im).text((4,4),a[:-4],fill=(255,255,255)); ims.append(im)
if ims:
    cols=2; W,H=ims[0].size; hoja=Image.new('RGB',(cols*W,((len(ims)+cols-1)//cols)*H))
    for i,im in enumerate(ims): hoja.paste(im,((i%cols)*W,(i//cols)*H))
    hoja.save(sys.argv[3])
