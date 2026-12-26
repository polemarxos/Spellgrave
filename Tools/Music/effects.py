# The short sounds of the Bard and the Monk: harp and drum from the CC0 recordings in $VSCO, the temple bell is computed.
import os,subprocess,numpy as np
V=os.environ.get('VSCO','/home/claude/sgossner/vsco-2-ce');O=os.path.dirname(os.path.abspath(__file__))+'/../../Assets/Spellgrave/Resources/Audio/';R=44100
def load(f): return np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',f,'-f','f32le','-ac','1','-ar',str(R),'-'],capture_output=True,check=True).stdout,np.float32).copy()
def shift(a,st): k=2**(st/12);n=int(len(a)/k);return np.interp(np.arange(n)*k,np.arange(len(a)),a)
def cut(a,sec,start=.012):
    p=np.argmax(np.abs(a)>.12*np.abs(a).max());a=a[max(0,p-int(start*R)):][:int(sec*R)].copy();n=len(a);f=int(n*.55);a[-f:]*=np.linspace(1,0,f)**2;a[:40]*=np.linspace(0,1,40);return a
def save(n,a,peak): a=a/np.abs(a).max()*peak;subprocess.run(['ffmpeg','-v','error','-y','-f','f32le','-ac','1','-ar',str(R),'-i','-','-c:a','libvorbis','-q:a','3',O+n+'.ogg'],input=a.astype(np.float32).tobytes(),check=True);print(n,round(len(a)/R,2),'s rms',round(float(np.sqrt((a**2).mean())),3))
H=V+'/Strings/Harp/KSHarp_%s_mf.wav';d4,f4,a4,c5,g5=[load(H%x) for x in('D4','F4','A4','C5','G5')]
for i,(a,s) in enumerate([(d4,12),(f4,12),(a4,5),(c5,2),(g5,-3)]): save(f'pluck_{i+1}',cut(shift(a,s),.75),.7)
def chord(notes,gap):
    o=np.zeros(int(1.5*R))
    for i,(a,s) in enumerate(notes): b=cut(shift(a,s),1.2);k=int(i*gap*R);o[k:k+len(b)]+=b/np.abs(b).max()
    return o
save('strum_1',chord([(d4,0),(a4,0),(d4,12),(f4,12),(a4,12)],.022),.75);save('strum_2',chord([(f4,0),(c5,0),(f4,12),(a4,12),(c5,12)],.022),.75)
for i,f in enumerate(['v4_rr1','v5_rr1','v5_rr2']): save(f'drum_{i+1}',cut(load(V+f'/Percussion/BDrumNewhit_{f}_Sum.wav'),.9),.8)
t=np.arange(int(2.2*R))/R
for i,f in enumerate([220,196]): save(f'bell_{i+1}',sum(g*np.exp(-t*d)*np.sin(2*np.pi*f*r*t+r) for r,g,d in[(.5,.45,1.1),(1,1,1.5),(1.19,.55,2),(1.5,.35,2.4),(2,.75,2.6),(2.51,.3,3.6),(2.66,.25,4),(3.01,.3,4.6),(4.1,.2,6.5),(5.4,.13,9)])*np.minimum(1,t*600)*np.clip((2.2-t)/.6,0,1),.7)
