#!/usr/bin/env python3
"""Writes Resources/Text/el.txt. names.tsv, paths.tsv, menus.tsv, heroes.tsv, feats.tsv: English, tab, Greek. dump.tsv: every text of the rules, written by Program.cs.
The sentences about gear powers and the names of items are put together here by rules. Says what is missing."""
import re, os, sys
here = os.path.dirname(os.path.abspath(__file__)); rd = lambda n: open(os.path.join(here, n), encoding='utf-8').read().split('\n')
dump = [l.split('\t', 1) for l in rd('dump.tsv') if l]; el = {}; order = {}; bad = []
for f in ('names.tsv', 'paths.tsv', 'menus.tsv', 'heroes.tsv', 'feats.tsv'):
    for l in rd(f):
        if l: a, g = l.split('\t'); el[a] = g
T = lambda s: el[s]
when = [(r'Every (#) enemies defeated ', 'Κάθε # εχθρούς που νικάς: '), (r'Every (#) critical hits ', 'Κάθε # κρίσιμα χτυπήματα: '), (r'Your dash ', 'Ο ελιγμός σου φέρνει: '), (r'Getting hit ', 'Όταν σε χτυπούν: '), (r'Every (#) seconds, your gear ', 'Κάθε # δευτερόλεπτα: '), (r'Finishing an event ', 'Σε κάθε αποστολή που τελειώνεις: '), (r'A new level ', 'Σε κάθε νέο επίπεδο: '), (r'Every blocked hit ', 'Κάθε φορά που αποκρούεις: ')]
does = {r'bursts? around you': 'έκρηξη γύρω σου', r'calls? lightning': 'κεραυνός', r'freezes? everyone near you': 'όλοι κοντά σου παγώνουν', r'heals? # health': '+# ζωή', r'gives? you a shield of #': 'ασπίδα που αντέχει # ζημιά', r'makes? your attacks #% faster for # seconds': '#% πιο γρήγορες επιθέσεις για # δευτερόλεπτα', r'makes? you hit #% harder for # seconds': '#% πιο δυνατά χτυπήματα για # δευτερόλεπτα', r'leaves? a poison cloud': 'σύννεφο δηλητηρίου', r'calls? a meteor': 'μετεωρίτης', r'calls? # meteors': '# μετεωρίτες', r'curses? # enemies': 'κατάρα σε # εχθρούς', r'splits? the ground around you': 'το έδαφος σκίζεται γύρω σου', r'throws? # blades outward': '# λεπίδες πετάγονται προς τα έξω', r'raises? a skeleton that fights for you': 'ένας σκελετός πολεμά για σένα', r'calls? # ghostly knights': '# ιππότες-φαντάσματα', r'drops? # exploding traps': '# εκρηκτικές παγίδες', r'sends? out # golden feathers': '# χρυσά φτερά', r'slows? everyone near you by half': 'όλοι κοντά σου πάνε στη μισή ταχύτητα', r'(?:finds?|brings?|gives?) # souls': '+# ψυχές', r'leaves? burning ground': 'φλεγόμενο έδαφος'}
def effect(t):
    m = re.fullmatch(r'makes? (.+) ready at once', t)
    if m: return 'αμέσως έτοιμη ικανότητα: ' + T(m[1])
    for k, g in does.items():
        if re.fullmatch(k, t): return g
def perk(t):
    for k, g in when:
        m = re.match(k, t)
        if m: e = effect(t[m.end():]); return e and g + e
    for s in skills:
        m = re.match(r'Every (?:(#th|second|third|fourth) )?' + re.escape(s) + ' ', t)
        if m: e = effect(t[m.end():]); return e and T(s) + ', κάθε ' + {None: '', '#th': '#η ', 'second': '2η ', 'third': '3η ', 'fourth': '4η '}[m[1]] + 'φορά: ' + e
skills = sorted([t for k, t in dump if k == 'skill'], key=len, reverse=True)
el.update({'Every cursed enemy that dies explodes, even without Hellfire Plague': 'Κάθε καταραμένος εχθρός που πεθαίνει σκάει, ακόμα και χωρίς την Πανούκλα της Κόλασης',
 'Every minute you turn into a demon for # seconds: you hit #% harder and spells cost no health': 'Κάθε λεπτό γίνεσαι δαίμονας για # δευτερόλεπτα: χτυπάς #% πιο δυνατά και τα ξόρκια δεν κοστίζουν ζωή',
 'Every skill has a #% chance to come again at once': 'Κάθε ικανότητα έχει #% πιθανότητα να ξανάρθει αμέσως'})
noun = dict(Antlers="Κέρατα", Fists="Γροθιές", Headband="Κορδέλα", Sandals="Σανδάλια", Beads="Χάντρες", Wrench="Κλειδί", Goggles="Γυαλιά", Apron="Ποδιά", Lute="Λαούτο", Staff='Ραβδί', Hat='Καπέλο', Robe='Ρόμπα', Gloves='Γάντια', Boots='Μπότες', Ring='Δαχτυλίδι', Amulet='Φυλαχτό', Sword='Σπαθί', Helm='Κράνος', Plate='Θώρακας', Gauntlets='Σιδερένια Γάντια', Greaves='Περικνημίδες', Knives='Μαχαίρια', Hood='Κουκούλα', Jerkin='Γιλέκο', Tome='Τόμος', Axes='Τσεκούρια', Harness='Ζώνη Μάχης', Bracers='Περικάρπια', Crossbow='Βαλλίστρα', Coat='Πανωφόρι', Shroud='Σάβανο', Wraps='Επίδεσμοι', Hammer='Σφυρί'); noun['Bear Hood'] = 'Αρκουδοκουκούλα'
early = {"Mossy": "του Βρύου", "Novice's": "του Δόκιμου", "Rusty": "της Σκουριάς", "Street": "του Δρόμου", "Blooming": "της Άνθισης", "Temple": "του Ναού", "Polished": "της Λάμψης", "Festive": "της Γιορτής", "Apprentice's": 'του Μαθητευόμενου', 'Militia': 'της Πολιτοφυλακής', 'Alley': 'του Σοκακιού', 'Faded': 'του Παλαιοπώλη', 'Rough': 'του Πρωτάρη', 'Trail': 'του Μονοπατιού', 'Dusty': 'της Σκόνης', "Pilgrim's": 'του Προσκυνητή', 'Starlit': 'των Άστρων', 'Tempered': 'του Ατσαλιού', 'Silent': 'της Σιωπής', 'Ashen': 'της Στάχτης', 'Warband': 'της Ορδής', 'Keen': 'του Σκοπευτή', 'Gravebound': 'των Τάφων', 'Blessed': 'της Ευλογίας'}
sets = {t: T(t) for k, t in dump if k == 'set' and t in el}
def item(t):
    for a, g in early.items():
        if t.startswith(a + ' ') and t[len(a) + 1:] in noun: return noun[t[len(a) + 1:]] + ' ' + g
    for n, g in noun.items():
        for s, sg in sets.items():
            if t == s + ' ' + n or t == n + ' of ' + re.sub(r'^The ', 'the ', s): return g + ' «' + sg + '»'
for q, (n, f, pl, fp) in {'Common': ('Κοινό', 'Κοινή', 'Κοινά', 'Κοινές'), 'Rare': ('Σπάνιο', 'Σπάνια', 'Σπάνια', 'Σπάνιες'), 'Epic': ('Επικό', 'Επική', 'Επικά', 'Επικές'), 'Legendary': ('Θρυλικό', 'Θρυλική', 'Θρυλικά', 'Θρυλικές')}.items():
    for a, g, w in (('weapon', 'όπλο', n), ('helmet', 'κράνος', n), ('armour', 'πανοπλία', f), ('gloves', 'γάντια', pl), ('boots', 'μπότες', fp), ('ring', 'δαχτυλίδι', n), ('amulet', 'φυλαχτό', n)): el[q + ' ' + a] = w + ' ' + g
for a in [a for a in el if re.search(r'\d', a)]: el[re.sub(r'\d[\d,.]*\d|\d', '#', a)] = re.sub(r'\d[\d,.]*\d|\d', '#', el.pop(a))
form = [(re.compile('^' + re.escape(a).replace(r'\{a\}', '(.+)').replace(r'\#', '#') + '$'), a) for a in el if a.count('{a}') == 1 and '{b}' not in a and len(a) > 9]
for k, t in dump:
    if t in el: continue
    g = perk(t) if k == 'perk' else item(t) if k == 'item' else None
    if g: el[t] = g; continue
    if any(r.match(t) for r, _ in form): continue
    bad.append(k + '\t' + t)
m = 'Ιανουαρίου Φεβρουαρίου Μαρτίου Απριλίου Μαΐου Ιουνίου Ιουλίου Αυγούστου Σεπτεμβρίου Οκτωβρίου Νοεμβρίου Δεκεμβρίου'.split()
for a, g in zip('January February March April May June July August September October November December'.split(), m): el['# %s, #' % a] = '# %s, #' % g
for a, g in el.items():
    if sorted(re.findall(r'\{[a-d]\}', a)) != sorted(re.findall(r'\{[a-d]\}', g)) and 'gear here' not in a and 'on this {a}' not in a and 'Every run with' not in a: bad.append('holes\t%s -> %s' % (a, g))
    if a.count('#') != len(re.findall('#', g)): bad.append('numbers\t%s -> %s' % (a, g))
    if re.search(r'[A-Za-z][Α-ωά-ώ]|[Α-ωά-ώ][A-Za-z]', g): bad.append('mixed letters\t' + g)
    for w in re.findall('[Ά-ώ]+', g):
        if len(re.findall('[αεηιουωΑΕΗΙΟΥΩάέήίόύώϊϋΐΰΆΈΉΊΌΎΏ]', w)) >= 3 and not re.search('[άέήίόύώΐΰΆΈΉΊΌΎΏ]', w): bad.append('no accent\t%s in %s' % (w, g))
open(os.path.join(here, '../../Assets/Spellgrave/Resources/Text/el.txt'), 'w', encoding='utf-8').write(''.join('%s\t%s\n' % x for x in el.items()))
print(len(el), 'texts,', len(bad), 'to look at'); print('\n'.join(bad))
