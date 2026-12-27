"""collect.py <folder with en/ and el/>: puts the recordings into the game under the names that Talk.cs looks for."""
import sys,os,shutil,glob
PAGE=dict(l.split() for l in """01 spell
02 grave
03 pupils
04 boss0
05 boss1
06 boss2
07 seal0
08 seal1
09 seal2
10 open
11 free
12 dawn
13 away
14 reads
15 escape
16 still
17 told
18 sleep
19 wait
20 lantern
21 ferry
22 mask
23 late
24 cross
37 wait_early
38 lantern_early""".split('\n'))
out=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../Assets/Spellgrave/Resources/Voice')
for lang in('en','el'):
    os.makedirs(f'{out}/{lang}',exist_ok=True)
    for f in glob.glob(f'{sys.argv[1]}/{lang}/*.ogg'):
        n=os.path.basename(f)
        if n.startswith('story_'): n='story_'+PAGE[n[6:8]]+'.ogg'
        shutil.copy(f,f'{out}/{lang}/{n}')
    print(lang,len(os.listdir(f'{out}/{lang}')))
