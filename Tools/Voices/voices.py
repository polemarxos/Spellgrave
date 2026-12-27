"""Makes the spoken lines. All voices are invented by VoxCPM2 (Apache 2.0); nobody was copied.
voices.py hero <name> <en|el> <outdir>   |   voices.py story - <en|el> <outdir>
Every line is made again with another seed until a speech recogniser hears the words that were written."""
import sys,os,subprocess,unicodedata,re,difflib,shutil,numpy as np,warnings
warnings.filterwarnings('ignore')
HERE=os.path.dirname(os.path.abspath(__file__));BIN=os.environ['TTS'];M=os.environ['MODELS']
from faster_whisper import WhisperModel
ear=WhisperModel('small',device='cpu',compute_type='int8',cpu_threads=4,download_root=M)
SR=24000
def load(f,sr=SR): return np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',f,'-ac','1','-ar',str(sr),'-f','f32le','-'],capture_output=True).stdout,np.float32).copy()
def hear(f,lang): return ' '.join(x.text.strip() for x in ear.transcribe(load(f,16000),language=lang,beam_size=5)[0])
def norm(s,lang):
    s=s.lower().replace('robot','ρομποτ') if lang=='el' else s.lower().replace('armor','armour').replace('anymore','any more')
    s=''.join(c for c in unicodedata.normalize('NFD',s) if unicodedata.category(c)!='Mn');return re.sub(r'[\W_]','',s)
def tts(out,seed,text,ref):
    a=[BIN,'-m',f'{M}/VoxCPM2-Q8_0.gguf','-mm',f'{M}/mmproj-VoxCPM2-BF16.gguf','-p',text,'-c','1024','--seed',str(seed),'-t','4','--output',out]
    if ref: a+=['--tts-speaker-file',ref]
    
    for n in range(3):
        r=subprocess.run(a,stdout=subprocess.DEVNULL,stderr=subprocess.PIPE,text=True)
        if os.path.exists(out): return True
        print('no sound, exit',r.returncode,r.stderr[-600:],flush=True)
    return False
def pitch(f):
    import parselmouth;p=parselmouth.Sound(f).to_pitch(None,60,500).selected_array['frequency'];p=p[p>0];return float(np.median(p)) if len(p)>8 else 0
def make(out,lang,text,style,ref=None,seeds=(4,7,11,12,21),want=.93,near=0):
    best=None
    for s in seeds:
        t=out+f'.{s}.wav'
        if not tts(t,s,f'({style}){text}',ref): continue
        h=hear(t,lang);r=difflib.SequenceMatcher(None,norm(h,lang),norm(text,lang),autojunk=False).ratio();x=load(t);d=len(x)/SR;cps=len(text)/max(d,.1)
        if cps<4 or cps>27: r-=.2
        if near:
            p=pitch(t);r-=.25*min(1,abs(np.log2(p/near))) if p else 0
        if best is None or r>best[0]: best=(r,t,h,s,d)
        if r>=want: break
    shutil.copy(best[1],out)
    for s in seeds:
        if os.path.exists(out+f'.{s}.wav'): os.remove(out+f'.{s}.wav')
    print(f'{best[0]:.2f}\t{best[3]}\t{best[4]:.1f}\t{os.path.basename(out)}\t{text}\t{best[2]}',flush=True);return out
def clean(x,rms=-20.):
    """Cuts the silence at both ends and brings every line to the same loudness."""
    n=SR//50;e=np.array([np.sqrt((x[i:i+n]**2).mean()) for i in range(0,max(1,len(x)-n),n)]);on=np.where(e>max(e.max()*.02,1e-4))[0]
    if len(on): x=x[max(0,on[0]*n-n):min(len(x),(on[-1]+4)*n)]
    loud=e[e>e.max()*.12];x=x*(10**(rms/20)/max(np.sqrt((loud**2).mean()),1e-5));x=np.where(np.abs(x)>.6,np.sign(x)*(.6+.35*np.tanh((np.abs(x)-.6)/.35)),x)
    f=min(len(x)//4,SR//80);x[:f]*=np.linspace(0,1,f);x[-f:]*=np.linspace(1,0,f);return x.astype(np.float32)
def save(x,f): subprocess.run(['ffmpeg','-v','error','-y','-f','f32le','-ar',str(SR),'-ac','1','-i','-','-c:a','libvorbis','-q:a','4',f],input=x.tobytes(),check=True)
kind,name,lang,out=sys.argv[1:5];os.makedirs(out,exist_ok=True);W='work';os.makedirs(W,exist_ok=True);col=0 if lang=='en' else 1
if kind=='hero':
    L=open(f'{HERE}/lines/{name}.txt').read().strip().split('\n');voice=L[0][2:];K={};k=None
    for l in L[1:]:
        if l[0]=='#': k=l[2:];K[k]=[]
        else: K[k].append(l.split('|'))
    FEEL={'pick':('confident, ready','ready for the night'),'boss':('shouting in battle, very excited, loud','battle'),'fall':('hurt and dying, weak, breathless, slow','last words')}
    # One voice, three moods: the mood samples are invented with the same description, and the one closest to the main voice is kept.
    main=f'{HERE}/refs/{name}.wav'
    if not os.path.exists(main): main=make(f'{W}/main.wav','en',' '.join(p[0] for p in K['pick'][:2]),voice)
    base=pitch(main);R={'pick':main}
    R['boss']=make(f'{W}/boss.wav','en',' '.join(p[0] for p in K['boss'][:2]),voice+', '+FEEL['boss'][0],near=base*1.15,want=.95)
    R['fall']=make(f'{W}/fall.wav','en',' '.join(p[0] for p in K['fall'][:2]),voice+', '+FEEL['fall'][0],near=base,want=.95)
    print('pitch',round(base),{k:round(pitch(v)) for k,v in R.items()},flush=True)
    for k in K:
        for i,p in enumerate(K[k]): save(clean(load(make(f'{W}/{k}{i}.wav',lang,p[col],FEEL[k][0],R[k])),-20 if k!='fall' else -22),f'{out}/{name}_{k}_{i:02}.ogg')
    for l in open(f'{HERE}/dawn.txt'):
        q=l.strip().split('|')
        if q[0]==name: save(clean(load(make(f'{W}/dawn.wav',lang,q[1+col],'relieved, warm, quiet smile, slow',R['pick']))),f'{out}/dawn_{name}.ogg')
else:
    FEEL={'s':'warm grandfather telling a dark fairy tale, slow','caller':'whispering, sad','king':'cold, proud, tired','forge':'deep, rough, slow','mage1':'old, moved, trembling','girl':'little girl, soft, a bit sad','runaway':'furious, shouting'};pages={}
    for l in open(f'{HERE}/story.txt'):
        q=l.rstrip('\n').split('|');pages.setdefault(q[0],[]).append((q[1],q[2+col]))
    for pg,S in pages.items():
        parts=[]
        for i,(who,t) in enumerate(S):
            r=f'{HERE}/ready_{lang}/{pg}_{i}.wav'
            if not os.path.exists(r): r=make(f'{W}/{pg}_{i}.wav',lang,t,FEEL[who],f'{HERE}/refs/{"storyteller" if who=="s" else who}.wav',want=.96)
            if parts: parts.append(np.zeros(int(SR*.45),np.float32))
            parts.append(clean(load(r)))
        save(np.concatenate(parts),f'{out}/story_{pg}.ogg')
