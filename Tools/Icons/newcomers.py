# Paints the icons of the Druid, the Monk, the Engineer and the Bard: python3 newcomers.py <build folder> <out folder> [only=..&...]
# The page = brushes and frames of misc.html + the models of ../Models/bake_heroes.html + newcomers.js + newcomers_gear.js
import os,re,sys,subprocess
H=os.path.dirname(os.path.abspath(__file__)); B,O=sys.argv[1],sys.argv[2]; q=sys.argv[3] if len(sys.argv)>3 else ''
m=open(H+'/misc.html').read().split('\n'); a=lambda i,j:'\n'.join(m[i-1:j])
find=lambda t,s=0:next(i for i,l in enumerate(m) if i>=s and l.startswith(t))+1
page=a(1,43)+'\n'+a(find('const cv=()'),find('const OUT='))+'\n'+a(find('FRAME.common'),find('};',find('const M2='))) +'\n'+a(find('// ---- materials'),find('const gem='))+'\n'
g=open(H+'/gear.html').read().split('\n'); gf=lambda t,s=0:next(i for i,l in enumerate(g) if i>=s and l.startswith(t))
page+='//GEARDEF\n'
b=open(H+'/../Models/bake_heroes.html').read(); i=b.index('// ---------- the Druid, the Monk'); j=b.index("document.title='ok'"); s=b[i:j]
for x,y in [('const frame=(g,b,name,fill)=>{','const frame=(g,b,name,fill)=>{TH[name]=fill;'),('const held=(g,b,name,fill)=>{','const held=(g,b,name,fill)=>{TH[name]=fill;'),('const thing=(name,fill)=>{','const thing=(name,fill)=>{TH[name]=fill;'),("OUT['TEX'+name]=c.toDataURL('image/png').split(',')[1]",'TXX[name]=c'),("OUT.TEXwolf=c.toDataURL('image/png').split(',')[1]",'TXX.wolf=c')]:
    assert x in s,x; s=s.replace(x,y)
s=re.sub(r"\bmesh\('things'.*?\);",'',s)
bake="const TH={},MD={},TXX={};\nawait(async()=>{const nn=s=>s.replace(/[.\\[\\]:\\/]/g,'');const ld=async f=>{const g=await L.loadAsync(f);g.scene.updateMatrixWorld(true);return g};const OUT={};const skel=()=>{};const mesh=(n,p)=>{MD[n]=p};\n"+s+"\n})();\n"
gear='\n'.join(g[gf('const HERO='):gf('const LG=')+1]); gear=gear.replace("const LG=k=>k===6||k===7||k>13;","",1)
gear=gear.replace("const HERO=[0x5a4ac8,0x8a94a8,0x2f8a58,0x6a2a8a,0x9a5a30,0x5a8a34,0x2a7a78,0xe8dcc0]","const LG=k=>k===6||k===7||k>13;const HERO=[0x5a4ac8,0x8a94a8,0x2f8a58,0x6a2a8a,0x9a5a30,0x5a8a34,0x2a7a78,0xe8dcc0,0x7a7a30,0xc86a20,0x3a86a0,0xa82a50]")
gear=gear.replace("'robe','plate'];","'robe','plate','leather','robe','leather','leather'];",1).replace("h===6?d:base","h>5&&h<10?d:base").replace("if(h===6)for","if(h>5&&h<10)for").replace("const glove=(h,L)=>{const g=new T.Group(),t=KIND[h]","const glove=(h,L)=>{const g=new T.Group(),t=h===8?'robe':KIND[h]")
stuff=a(find('const hourglass='),find('const scrollO=')) if False else '\n'.join(l for l in m if re.match(r'const (bone|hourglass|heartO|target|vial|coin|magnifier|shroom|cust|halo|wings2|paw|clock|swordK|scrollO|openBook|beads|quiver)=',l) or l.startswith('const bone='))
page=page.replace('//GEARDEF',''); defs=re.sub(r'(?m)^const (HERO|LEATHER).*$','',page)
js=open(H+'/newcomers.js').read(); ge=open(H+'/newcomers_gear.js').read()
sets=ge[ge.index('//SETS')+6:ge.index('//END')]
out=defs+'\n'+sets+'\n'+gear+'\n'+stuff+'\n'+bake+js+ge[ge.index('//END')+5:]+"\ndocument.title='ok'</script>"
f='newcomers.html'; open(B+'/'+f,'w').write(out)
subprocess.run(['python3',H+'/shot.py',f+('?'+q if q else ''),O+'.png',O],check=True)
