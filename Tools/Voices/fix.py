"""Speaks single lines again: fix.py <outdir>. Reads fix.txt (hero|kind|number|language|text) and refs_fix/<hero>_<kind>_<number>_<language>.wav,
a piece of the hero's own older lines in the same mood. Keeps the best of eight tries: right words, same pitch, same pace."""
import sys, os
out = sys.argv[1]; os.makedirs(out, exist_ok=True); os.makedirs('work', exist_ok=True)
sys.argv = ['voices.py', 'none', '-', 'el', out]; HERE = os.path.dirname(os.path.abspath(__file__))
src = open(f'{HERE}/voices.py').read().split("kind,name,lang,out=sys.argv")[0].replace('os.path.abspath(__file__)', repr(f'{HERE}/voices.py')); exec(src)
only = os.environ.get('ONLYLINES', '').split()
FEEL = {'pick': 'confident, ready', 'boss': 'shouting in battle, very excited, loud', 'fall': 'hurt and dying, weak, breathless, slow', 'still': 'warm grandfather telling a dark fairy tale, slow'}
for l in open(f'{HERE}/fix.txt'):
    h, k, i, lang, text = l.rstrip('\n').split('|')
    if only and f'{h}_{k}' not in only: continue
    n = f'{h}_{k}_{i}'.replace('_--', ''); ref = f'{HERE}/refs_fix/{n}_{lang}.wav'; near = pitch(ref); C = []
    for s in (4, 7, 11, 12, 21, 33, 42, 58, 64, 77, 81, 93):
        t = f'work/{n}_{s}.wav'
        if not tts(t, s, f'({FEEL[k]}){text}', ref): continue
        g = hear(t, lang); r = difflib.SequenceMatcher(None, norm(g, lang), norm(text, lang), autojunk=False).ratio(); d = len(load(t)) / SR; p = pitch(t); o = abs(np.log2(p / near)) if p and near else 1; cps = len(text) / max(d, .1)
        C.append((r - .5 * min(1, o) - (.2 if cps < 4 or cps > 24 else 0), r, s, round(p), round(d, 1), g, t))
    C.sort(reverse=True); print(n, lang, text, '| voice', round(near), flush=True)
    for c in C[:4]: print('   ', [x if isinstance(x, str) else round(x, 2) for x in c[:6]], flush=True)
    for j, c in enumerate(C[:3]): save(clean(load(c[6]), -20 if k != 'fall' else -22), f'{out}/{n}_{lang}_{j}.ogg')
