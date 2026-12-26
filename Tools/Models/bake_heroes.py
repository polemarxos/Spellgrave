# Makes the models and textures of the Druid, the Monk, the Engineer and the Bard. Needs the free model packs and three.js in the folder given as the first argument.
import base64,io,os,struct,sys,time,subprocess,shutil
from PIL import Image
from playwright.sync_api import sync_playwright
B=sys.argv[1];H=os.path.dirname(os.path.abspath(__file__));R=H+'/../../Assets/Spellgrave/Resources/'
shutil.copy(H+'/bake_heroes.html',B);S=subprocess.Popen(['python3','-m','http.server','8124','--bind','127.0.0.1'],stdout=-3,stderr=-3,cwd=B);time.sleep(1)
try:
    with sync_playwright() as p:
        b=p.chromium.launch(executable_path='/usr/bin/google-chrome');g=b.new_page();g.on('console',lambda m:print(m.text[:300]));g.on('pageerror',lambda e:(print('ERR',e,flush=True),os._exit(1)));g.goto('http://localhost:8124/bake_heroes.html');g.wait_for_function("document.title=='ok'",timeout=120000);O=g.evaluate('OUT');b.close()
finally: S.kill()
def clips(d):
    q=4;names=[]
    for _ in range(struct.unpack_from('<i',d)[0]): l=struct.unpack_from('<i',d,q)[0];names.append(d[q+4:q+4+l].decode());q+=4+l+4+40
    at=q;n=struct.unpack_from('<i',d,q)[0];q+=4;out=[]
    for _ in range(n): s=q;l=struct.unpack_from('<i',d,q)[0];nm=d[q+4:q+4+l].decode();q+=4+l;f=struct.unpack_from('<i',d,q)[0];q+=12+f*len(names)*40;out.append((nm,d[s:q]))
    assert q==len(d);return names,d[:at],out
for k,v in O.items():
    d=base64.b64decode(v)
    if k=='kaymore_skel':
        f=R+'Models/kay_skel.bytes';n0,h0,c0=clips(open(f,'rb').read());n1,_,c1=clips(d);assert n0==n1,(n0,n1);have={c[0] for c in c1};c0=[c for c in c0 if c[0] not in have]+c1;open(f,'wb').write(h0+struct.pack('<i',len(c0))+b''.join(c[1] for c in c0));print('kay clips',len(c0))
    elif k.startswith('TEX'): Image.open(io.BytesIO(d)).convert('RGB').save(R+'Tex/'+k[3:]+'.png')
    else: open(R+'Models/'+k+'.bytes','wb').write(d)
