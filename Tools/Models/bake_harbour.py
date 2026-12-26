# Makes the models and textures of the harbour (map 5). Needs the free model packs and three.js in the folder given as the first argument.
import base64,colorsys,os,struct,sys,time,subprocess,shutil
import numpy as np
from PIL import Image
from playwright.sync_api import sync_playwright
B=sys.argv[1];H=os.path.dirname(os.path.abspath(__file__));R=H+'/../../Assets/Spellgrave/Resources/'
def hue(src,fn):
    a=np.asarray(Image.open(src).convert('RGB').convert('HSV')).astype(float);h,s,v=fn(a[...,0]/255*360,a[...,1]/255,a[...,2]/255);o=np.stack([(h%360)/360*255,np.clip(s,0,1)*255,np.clip(v,0,1)*255],-1).round().astype(np.uint8);return Image.fromarray(o,'HSV').convert('RGB')
shutil.copy(H+'/bake_harbour.html',B);S=subprocess.Popen(['python3','-m','http.server','8124','--bind','127.0.0.1'],stdout=-3,stderr=-3,cwd=B);time.sleep(1)
try:
    with sync_playwright() as p:
        b=p.chromium.launch(executable_path='/usr/bin/google-chrome');g=b.new_page();g.on('console',lambda m:print(m.text[:400]));g.on('pageerror',lambda e:(print('ERR',e,(e.stack or '')[:400],flush=True),os._exit(1)));g.goto('http://localhost:8124/bake_harbour.html');g.wait_for_function("document.title=='ok'",timeout=200000);O=g.evaluate('OUT');n=g.evaluate('NP');b.close()
finally: S.kill()
for k,v in O.items():
    d=base64.b64decode(v)
    if k=='newprops':
        f=R+'Models/props.bytes';a=open(f,'rb').read();old=struct.unpack('<i',a[:4])[0];q=4;ends=[];names=[]
        for _ in range(old):
            s=q;l=struct.unpack('<i',a[q:q+4])[0];names.append(a[q+4:q+4+l].decode());q+=4+l+4;c=struct.unpack('<i',a[q:q+4])[0];q+=4+c*32;t=struct.unpack('<i',a[q:q+4])[0];q+=4+t*4;ends.append((s,q))
        keep=[i for i,x in enumerate(names) if not(x.startswith(('pier_','bollard','rope_fence','harbour_lantern','lighthouse','big_anchor','net_pile','rowboat','shipwreck','fish_','ferry_','ferryboat','hand_lantern','dead_hand')))]
        open(f,'wb').write(struct.pack('<i',len(keep)+n)+b''.join(a[ends[i][0]:ends[i][1]] for i in keep)+d);print('props',old,'->',len(keep)+n)
    elif k.startswith('TEX'): open(R+'Tex/'+k[3:]+'.png','wb').write(d)
    else: open(R+'Models/'+k+'.bytes','wb').write(d)
