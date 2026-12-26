#!/usr/bin/env python3
"""The music of Spellgrave. Written for the game, played by band.py. python3 score.py [names] writes Resources/Audio/music_<name>_1.ogg
Melodies: half tones above the key note, and beats. Chords: root above the key note, m or M."""
import sys, subprocess
from band import *
QUAL = dict(m=(0, 3, 7), M=(0, 4, 7), d=(0, 3, 6), p=(0, 7, 12))
MAGE = [[(0,1.5),(2,.5),(3,1),(7,1)], [(8,1.5),(7,.5),(5,1),(2,1)], [(3,1),(5,1),(7,1),(12,1)], [(11,2),(7,2)], [(12,1.5),(10,.5),(8,1),(7,1)], [(5,1.5),(7,.5),(8,1),(12,1)], [(7,1.5),(5,.5),(3,1),(2,1)], [(0,4)]]   # the First Mage
MAGE_C = [(0,'m'),(5,'m'),(0,'m'),(7,'M'),(8,'M'),(5,'m'),(7,'M'),(0,'m')]
LIGHT = [[(7,2),(10,1),(8,1)], [(7,3),(5,1)], [(5,2),(8,1),(7,1)], [(3,4)], [(3,1),(5,1),(7,1),(8,1)], [(10,3),(7,1)], [(8,1),(7,1),(5,1),(3,1)], [(2,4)]]; LIGHT_C = [(3,'M'),(10,'M'),(5,'m'),(0,'m'),(8,'M'),(3,'M'),(5,'m'),(7,'M')]
DANCE = [[(0,1),(3,1),(7,1)], [(8,2),(7,1)], [(5,1),(3,1),(2,1)], [(0,2),(-5,1)], [(0,1),(3,1),(7,1)], [(12,2),(10,1)], [(11,1),(7,1),(5,1)], [(7,3)], [(0,1),(3,1),(7,1)], [(8,2),(7,1)], [(5,1),(3,1),(2,1)], [(0,2),(-5,1)], [(12,1),(11,1),(12,1)], [(8,1),(7,1),(5,1)], [(3,1),(2,1),(-1,1)], [(0,3)]]
DANCE_C = [(0,'m'),(8,'M'),(5,'m'),(0,'m'),(0,'m'),(8,'M'),(7,'M'),(7,'M'),(0,'m'),(8,'M'),(5,'m'),(0,'m'),(0,'m'),(5,'m'),(7,'M'),(0,'m')]
MOON = [[(7,2),(8,1)], [(10,3)], [(12,2),(10,1)], [(8,3)], [(8,1),(7,1),(5,1)], [(7,2),(3,1)], [(2,3)], [(-1,1),(2,1),(7,1)], [(15,2),(14,1)], [(10,3)], [(12,2),(7,1)], [(8,3)], [(5,1),(7,1),(8,1)], [(11,2),(14,1)], [(12,3)], [(12,3)]]; MOON_C = [(3,'M'),(10,'M'),(0,'m'),(8,'M'),(5,'m'),(0,'m'),(7,'M'),(7,'M'),(3,'M'),(10,'M'),(0,'m'),(8,'M'),(5,'m'),(7,'M'),(0,'m'),(0,'m')]
SNOW = [[(7,1),(12,1),(14,1),(15,1)], [(15,2),(12,1),(8,1)], [(10,1.5),(7,.5),(3,1),(7,1)], [(10,3),(8,1)], [(7,1),(12,1),(14,1),(15,1)], [(17,2),(15,1),(12,1)], [(14,1),(11,1),(14,1),(17,1)], [(14,4)]]; SNOW_C = [(0,'m'),(8,'M'),(3,'M'),(10,'M'),(0,'m'),(5,'m'),(7,'M'),(7,'M')]
HEARTH = [[(15,2),(12,2)], [(14,2),(10,2)], [(12,3),(14,1)], [(7,4)], [(8,2),(12,2)], [(10,2),(14,2)], [(15,4)], [(15,2),(14,2)]]; HEARTH_C = [(8,'M'),(10,'M'),(0,'m'),(0,'m'),(8,'M'),(10,'M'),(3,'M'),(3,'M')]
IRON = [[(0,3),(1,1)], [(0,2),(-2,2)], [(3,3),(1,1)], [(0,4)], [(7,3),(8,1)], [(7,2),(5,2)], [(3,1),(5,1),(3,1),(1,1)], [(0,4)]]; IRON_C = [(0,'m'),(10,'m'),(8,'M'),(0,'m'),(0,'m'),(5,'m'),(1,'M'),(0,'m')]
BOOKS = [[(12,2),(11,2)], [(10,2),(9,2)], [(8,1),(7,1),(8,1),(12,1)], [(11,4)], [(7,2),(6,2)], [(5,2),(8,2)], [(7,1),(5,1),(3,1),(2,1)], [(2,2),(-1,2)]]; BOOKS_C = [(0,'m'),(0,'m'),(8,'M'),(7,'M'),(0,'m'),(5,'m'),(2,'d'),(7,'M')]

FERRY = [[(0,2),(7,1)], [(8,2),(7,1)], [(5,2),(3,1)], [(2,3)], [(3,2),(5,1)], [(7,2),(3,1)], [(2,1),(3,1),(-1,1)], [(0,3)], [(12,2),(10,1)], [(8,2),(7,1)], [(5,1),(7,1),(8,1)], [(10,3)], [(8,2),(5,1)], [(7,2),(3,1)], [(2,1),(5,1),(2,1)], [(0,3)]]   # rowing: the oar goes in on the long note
FERRY_C = [(0,'m'),(8,'M'),(5,'m'),(7,'M'),(8,'M'),(3,'M'),(7,'M'),(0,'m'),(0,'m'),(8,'M'),(5,'m'),(3,'M'),(5,'m'),(0,'m'),(7,'M'),(0,'m')]
LULL = [[(7,1),(12,1),(14,1)], [(15,3)], [(14,1),(12,1),(10,1)], [(12,3)], [(8,1),(12,1),(15,1)], [(14,2),(10,1)], [(12,1),(10,1),(8,1)], [(7,3)]]; LULL_C = [(3,'M'),(8,'M'),(10,'M'),(5,'m'),(8,'M'),(3,'M'),(5,'m'),(7,'M')]   # the girl's song

class Piece(Score):
    def __init__(s, key, bpm, beats, bars): super().__init__(bpm, beats, bars); s.key = key
    def sing(s, who, bar, tune, octave=0, vel=.8, legato=.98, add=0):
        w = get(who)
        for i, ms in enumerate(tune):
            at = 0
            for n, (d, l) in enumerate(ms): s.put(w, bar + i, at, s.key + d + 12 * octave + add, l * legato, vel * (1.06 if at == 0 else .94 + .03 * n)); at += l
    def near(s, c, low, k=3):
        """The notes of a chord from this height upwards."""
        o = []; m = low
        while len(o) < k:
            if (m - s.key - c[0]) % 12 in [q % 12 for q in QUAL[c[1]]]: o.append(m)
            m += 1
        return o
    def pad(s, who, bar, chords, low, vel=.45, k=3, bars=1):
        for i, c in enumerate(chords):
            for m in s.near(c, low, k): s.put(get(who), bar + i, 0, m, s.beats * bars * .99, vel)
    def bass(s, who, bar, chords, low, vel=.7, beats=None, part=.95):
        for i, c in enumerate(chords):
            r = low + (s.key + c[0] - low) % 12
            for b, d, l in beats or [(0, 0, s.beats * part)]: s.put(get(who), bar + i, b, r + d, l, vel * (1 if b == 0 else .85))
    def run(s, who, bar, chords, low, steps, l=.5, vel=.5, k=5, part=1.0):
        """Broken chords: which note of the chord at every step (None = rest)."""
        for i, c in enumerate(chords):
            q = s.near(c, low, k)
            for j, p in enumerate(steps):
                if p is not None: s.put(get(who), bar + i, j * l, q[p], l * part, vel * (1.12 if j % int(1 / l) == 0 else .88))
    def hit(s, who, bar, bars, beats, vel=.7, every=1):
        for i in range(0, bars, every):
            for q in beats: b, v = q if isinstance(q, tuple) else (q, 1); s.put(get(who), bar + i, b, 0, 1, vel * v)
    def drum(s, bar, chords, beats, vel=.7):
        for i, c in enumerate(chords):
            for q in beats: b, v = q if isinstance(q, tuple) else (q, 1); s.put(get('timp'), bar + i, b, s.key + c[0], 1, vel * v)

def ambient():
    p = Piece(62, 70, 4, 32); up = [0, 1, 2, 3, 4, 3, 2, 1]
    p.run('harp', 0, MAGE_C[:4], 50, up, .5, .5); p.pad('vla', 0, MAGE_C[:4], 53, .3); p.pad('vtrem', 0, MAGE_C[:4], 74, .16, 2)
    p.run('harp', 4, MAGE_C, 50, up, .5, .5); p.pad('vc', 4, MAGE_C, 48, .34, 2); p.pad('vla', 4, MAGE_C, 57, .3, 2); p.bass('cb', 4, MAGE_C, 34, .4); p.sing('cl', 4, MAGE, 0, .75)
    p.run('harp', 12, LIGHT_C, 53, [0, 2, 4, 2, 3, 2, 1, 2], .5, .5); p.pad('vln', 12, LIGHT_C, 69, .3, 2); p.pad('vla', 12, LIGHT_C, 57, .36, 2); p.bass('vc', 12, LIGHT_C, 41, .5); p.bass('cb', 12, LIGHT_C, 34, .4); p.sing('fl', 12, LIGHT, 1, .75); p.sing('horn', 16, LIGHT[4:], 0, .3)
    p.run('harp', 20, MAGE_C, 50, up, .5, .55); p.pad('vla', 20, MAGE_C, 57, .42); p.bass('vc', 20, MAGE_C, 38, .6); p.bass('cb', 20, MAGE_C, 34, .5); p.sing('vln', 20, MAGE, 1, .75); p.sing('ob', 20, MAGE, 0, .5); p.sing('glock', 20, MAGE, 2, .3); p.hit('tree', 19, 1, [2], .5)
    p.run('harp', 28, [(0, 'm'), (8, 'M'), (5, 'm'), (7, 'M')], 50, up, .5, .45); p.pad('vla', 28, [(0, 'm'), (8, 'M'), (5, 'm'), (7, 'M')], 53, .32); p.sing('cl', 28, [[(7, 4)], [(8, 4)], [(5, 2), (3, 2)], [(2, 4)]], 0, .5)
    return p, 3.4, 3200, .075

def graveyard():
    p = Piece(62, 138, 3, 80); two = [(1, 1), (2, .9)]; vamp = [(0, 'm'), (0, 'm'), (8, 'M'), (7, 'M')]
    def dance(b, ch, harp=.45):
        p.bass('cbpizz', b, ch, 33, .85, [(0, 0, 1)]); p.bass('vcpizz', b, ch, 40, .6, [(0, 0, 1)])
        for i, c in enumerate(ch):
            for q in (1, 2): [p.put(get('vlapizz'), b + i, q, m, .5, .42) for m in p.near(c, 55, 3)]
        p.hit('tapd', b, len(ch), [(0, .7), (1.5, .35), (2, .5)], .5); p.hit('tamb', b, len(ch), [(1, 1), (2, .7)], .4)
    dance(0, vamp * 2); p.sing('xylo', 4, [[(12, .5), (7, .5), (3, .5), (7, .5), (12, 1)], [(12, 1), (11, 1), (12, 1)], [(8, .5), (12, .5), (15, .5), (12, .5), (8, 1)], [(7, 1), (11, 1), (14, 1)]], 1, .6)
    dance(8, DANCE_C); p.sing('bnstac', 8, DANCE, -1, 1, .9); p.sing('clstac', 8, DANCE, 0, .6, .9); p.run('xylo', 14, [(7, 'M'), (7, 'M')], 79, [0, 1, 2, 3, 2, 1], .5, .4)
    dance(24, DANCE_C); p.sing('ob', 24, DANCE, 1, .8, .9); p.sing('xylo', 24, DANCE, 1, .6); p.pad('vtrem', 24, DANCE_C, 69, .22, 2); p.bass('bn', 24, DANCE_C, 38, .5, [(0, 0, 1.6)]); p.hit('bd', 24, 16, [0], .4, 4)
    ch = MOON_C; p.run('harp', 40, ch, 50, [0, 1, 2, 3, 2, 1], .5, .5); p.bass('cb', 40, ch, 33, .5); p.pad('vc', 40, ch, 45, .36, 2); p.pad('vla', 40, ch, 57, .34, 2); p.sing('solo', 40, MOON, 1, .8, 1.02); p.hit('tapd', 40, 16, [(0, .6), (2, .4)], .4); p.hit('tri', 40, 16, [0], .5, 4); p.sing('horn', 48, MOON[8:], -1, .3)
    dance(56, DANCE_C); p.sing('vspic', 56, DANCE, 1, .85, .8); p.sing('vlaspic', 56, DANCE, 0, .8, .8); p.sing('xylo', 56, DANCE, 1, .55); p.bass('tuba', 56, DANCE_C, 34, .45, [(0, 0, .8)]); p.pad('hstac', 56, [DANCE_C[i] for i in range(16)], 53, .28, 2); p.drum(56, DANCE_C, [0], .5); p.hit('bd', 56, 16, [0], .5, 2); p.hit('cym', 56, 1, [0], .5)
    dance(72, vamp * 2); p.sing('bnstac', 72, [[(0, 1), (3, 1), (7, 1)], [(6, 1), (7, 1), (0, 1)], [(8, 1), (7, 1), (3, 1)], [(2, 1), (-1, 1), (-5, 1)]] * 2, -1, .8, .9); p.sing('clstac', 76, [[(12, 1), (7, 1), (3, 1)], [(6, 1), (7, 2)], [(8, 1), (7, 1), (3, 1)], [(2, 3)]], 0, .5, .9)
    return p, 2.2, 3800, .09

def village():
    p = Piece(64, 96, 4, 40); ch = SNOW_C; bells = [0, 2, 4, 3, 2, 3, 4, 2]
    def frost(b, c, v=1): p.run('glock', b, c, 88, [0, None, 2, None, 1, None, 2, None], .5, .3 * v); p.run('harp', b, c, 59, bells, .5, .45 * v); p.hit('shaker', b, len(c), [0, (1, .5), (2, .8), (3, .5)], .5 * v)
    frost(0, ch[:4]); p.pad('vtrem', 0, ch[:4], 76, .3, 2); p.bass('cb', 2, ch[2:4], 33, .4)
    frost(4, ch); p.pad('vtrem', 4, ch, 76, .24, 2); p.bass('vcpizz', 4, ch, 40, .6, [(0, 0, 1), (2, 7, 1)]); p.pad('vla', 4, ch, 55, .28); p.sing('fl', 4, SNOW, 1, .85)
    frost(12, ch); p.run('vpizz', 12, ch, 67, [0, None, 1, 2, None, 1, 2, None], .5, .45); p.bass('cbpizz', 12, ch, 33, .7, [(0, 0, 1), (1.5, 0, .5), (2, 7, 1)]); p.pad('vc', 12, ch, 47, .34, 2); p.sing('ob', 12, SNOW, 0, .6); p.sing('fl', 12, SNOW, 1, .7); p.hit('tapd', 12, 8, [(0, .8), (1.5, .4), (2.5, .5), (3.5, .4)], .4)
    h = HEARTH_C; p.pad('vln', 20, h, 64, .42); p.pad('vla', 20, h, 55, .4, 2); p.bass('vc', 20, h, 40, .6); p.bass('cb', 20, h, 33, .5); p.sing('horn', 20, HEARTH, -1, .7); p.run('harp', 20, h, 55, [0, 1, 2, 3, 4, 3, 2, 1], .5, .4); p.sing('cl', 24, HEARTH[4:], 0, .4); p.hit('tri', 20, 8, [0], .4, 2)
    frost(28, ch, 1.1); p.sing('vln', 28, SNOW, 1, .7); p.sing('horn', 28, SNOW, -1, .45); p.pad('vla', 28, ch, 57, .4); p.bass('vc', 28, ch, 40, .6, [(0, 0, 1.9), (2, 7, 1.9)]); p.bass('cbpizz', 28, ch, 33, .7, [(0, 0, 1), (1.5, 0, .5), (2, 7, 1)]); p.hit('tapd', 28, 8, [0, (1.5, .5), (2.5, .6), (3.5, .5)], .5); p.hit('bd', 28, 8, [0], .4, 2); p.hit('swell', 27, 1, [1], .4)
    t = [(0, 'm'), (8, 'M'), (5, 'm'), (7, 'M')]; frost(36, t); p.pad('vtrem', 36, t, 76, .26, 2); p.sing('cl', 36, [[(7, 3), (3, 1)], [(3, 4)], [(5, 2), (8, 2)], [(7, 4)]], 0, .5); p.bass('cb', 36, t, 33, .4)
    return p, 2.8, 5200, .085

def forge():
    p = Piece(60, 118, 4, 48); drive = [(0, 0, .4), (.5, 0, .4), (1, 12, .4), (1.5, 0, .4), (2, 1, .4), (2.5, 0, .4), (3, 7, .4), (3.5, 3, .4)]; i4 = [(0, 'm')] * 4
    def fire(b, c, v=1, full=True):
        p.bass('vcspic', b, c, 36, .85 * v, drive); p.hit('taiko', b, len(c), [0, (1.5, .6), (2, .8), (3.5, .5)], .75 * v); p.hit('anvil', b, len(c), [(1, 1), (3, .9)], .55 * v); p.hit('brake', b, len(c), [(2.5, .6), (3.75, .5)], .5 * v)
        if full: p.bass('cbspic', b, c, 29, .9 * v, [(0, 0, .4), (1, 0, .4), (2, 0, .4), (3, 0, .4)]); p.hit('bd', b, len(c), [0, (2, .7)], .5 * v)
    fire(0, i4, .85, False); ch = IRON_C
    fire(4, ch); p.sing('tbn', 4, IRON, -1, .8); p.sing('tuba', 4, IRON, -2, .6)
    fire(12, ch); p.sing('tbnf', 12, IRON, -1, .75); p.sing('horn', 12, IRON, 0, .6); p.run('vlaspic', 12, ch, 60, [0, 1, 2, 1, 0, 1, 2, 1], .5, .5); p.sing('tuba', 12, IRON, -2, .6)
    m = MAGE_C; fire(20, m, .8); p.pad('vtrem', 20, m, 72, .34, 2); p.sing('horn', 20, MAGE, -1, .8); p.pad('vc', 20, m, 48, .35, 2); p.drum(20, m, [0, (3, .6), (3.5, .7)], .5)
    p.hit('anvil', 28, 4, [0, (.75, .5), (1.5, .8), (2, 1), (2.75, .5), (3.5, .8)], .6); p.hit('taiko', 28, 4, [0, (.5, .5), (1, .7), (2, 1), (2.5, .5), (3, .7), (3.5, .6)], .7); p.pad('vctrem', 28, [(0, 'p'), (0, 'p'), (1, 'p'), (7, 'p')], 36, .45, 2); p.hit('swell', 31, 1, [1], .5)
    fire(32, ch, 1.05); p.sing('tbnf', 32, IRON, -1, .8); p.sing('vlnf', 32, IRON, 1, .6); p.sing('horn', 32, IRON, 0, .7); p.sing('tuba', 32, IRON, -2, .6); p.drum(32, ch, [0, (2, .7), (3.5, .6)], .6); p.hit('cym', 32, 1, [0], .6)
    fire(40, m, 1); p.sing('vlnf', 40, MAGE, 1, .65); p.sing('tbn', 40, MAGE, -1, .7); p.run('vlaspic', 40, m, 60, [0, 1, 2, 1, 0, 1, 2, 1], .5, .5); p.drum(40, m, [0, (3, .6), (3.5, .7)], .6)
    return p, 2.2, 3000, .11

def tower():
    p = Piece(59, 104, 4, 44); clock = [0, 2, 3, 4, 3, 2, 3, 1]; t4 = [(0, 'm'), (8, 'M'), (2, 'd'), (7, 'M')]
    def tick(b, n, v=1): p.hit('wood', b, n, [0, (2, .8)], .32 * v); p.hit('woodlo', b, n, [1, (3, .8)], .28 * v)
    p.run('pno', 0, t4, 59, clock, .5, .5); tick(0, 4); p.pad('vtrem', 2, t4[2:], 74, .24, 2)
    m = MAGE_C; p.run('pno', 4, m, 59, clock, .5, .45); tick(4, 8); p.sing('cl', 4, MAGE, 0, .8); p.bass('vcpizz', 4, m, 36, .65, [(0, 0, 1), (2, 7, 1)]); p.pad('vla', 4, m, 54, .28, 2)
    p.run('harp', 12, m, 59, clock, .5, .5); tick(12, 8); p.sing('fl', 12, MAGE, 1, .75); p.sing('vln', 12, MAGE, 0, .45); p.bass('cbpizz', 12, m, 28, .75, [(0, 0, 1), (1.5, 0, .5), (2, 7, 1)]); p.run('vpizz', 12, m, 66, [None, 0, None, 1, None, 2, None, 1], .5, .4); p.pad('vc', 12, m, 45, .34, 2); p.hit('tapd', 12, 8, [(0, .8), (1.5, .5), (3, .5)], .4)
    c = BOOKS_C; p.pad('vtrem', 20, c, 71, .3, 2); p.pad('vctrem', 20, c, 47, .26, 2); p.sing('ob', 20, BOOKS, 0, .75); p.sing('bn', 20, BOOKS, -1, .6); p.run('glock', 20, c, 83, [0, 1, 2, None, 2, 1, 0, None], .5, .22); p.bass('cb', 20, c, 28, .55); tick(20, 8, .8); p.hit('gong', 20, 1, [0], .3)
    p.run('pno', 28, m, 59, clock, .5, .5); p.run('harp', 28, m, 66, [4, 3, 2, 1, 0, 1, 2, 3], .5, .4); p.sing('vlnf', 28, MAGE, 1, .6); p.sing('horn', 28, MAGE, 0, .55); p.pad('vla', 28, m, 54, .4); p.bass('vcspic', 28, m, 36, .7, [(0, 0, .4), (.5, 0, .4), (1.5, 0, .4), (2, 7, .4), (3, 0, .4)]); p.bass('cb', 28, m, 28, .6); p.drum(28, m, [0, (3.5, .6)], .5); p.hit('bd', 28, 8, [0], .5, 2); tick(28, 8); p.hit('swell', 27, 1, [1], .4)
    p.run('harp', 36, c, 59, clock, .5, .5); p.sing('cl', 36, BOOKS, 0, .6); p.sing('fl', 36, BOOKS, 1, .45); p.pad('vla', 36, c, 54, .3, 2); p.bass('vcpizz', 36, c, 36, .6, [(0, 0, 1), (2, 7, 1)]); tick(36, 8)
    return p, 3, 3400, .085

def harbour():
    p = Piece(57, 126, 3, 80); wave = [0, 2, 4, 3, 2, 1]; v = [(0, 'm'), (0, 'm'), (8, 'M'), (7, 'M')]
    def sea(b, ch, k=1): p.run('harp', b, ch, 50, wave, .5, .46 * k); p.bass('cb', b, ch, 28, .5 * k); p.hit('shaker', b, len(ch), [(0, .7), (1, .35), (2, .5)], .32 * k)
    def horn(b): p.put(get('tuba'), b, 0, p.key - 24, 5, .5); p.put(get('horn'), b, 0, p.key - 12, 5, .32)
    sea(0, v * 2, .9); p.pad('vtrem', 2, (v * 2)[2:], 74, .2, 2); horn(0); horn(4); p.hit('tri', 2, 1, [1], .35); p.hit('tri', 6, 1, [1], .35)
    c = FERRY_C; sea(8, c); p.pad('vla', 8, c, 54, .28, 2); p.sing('cl', 8, FERRY, 0, .8, 1); p.hit('wood', 8, 16, [0], .22, 2)
    sea(24, c); p.pad('vc', 24, c, 45, .36, 2); p.pad('vla', 24, c, 57, .3, 2); p.sing('solo', 24, FERRY, 1, .75, 1.02); p.sing('bn', 24, FERRY, -1, .5); p.hit('tapd', 24, 16, [(0, .8), (1.5, .35), (2, .5)], .42); p.bass('vcpizz', 24, c, 36, .5, [(0, 0, 1), (2, 7, 1)])
    l = LULL_C; p.run('glock', 40, l, 81, [0, None, 1, None, 2, None], .5, .3); p.run('harp', 40, l, 57, wave, .5, .42); p.pad('vtrem', 40, l, 72, .22, 2); p.bass('cb', 40, l, 28, .4); p.sing('fl', 40, LULL, 1, .8); p.sing('fl', 48, LULL, 1, .7); p.sing('ob', 48, LULL, 0, .55); p.run('harp', 48, l, 57, wave, .5, .46); p.pad('vla', 48, l, 57, .34, 2); p.bass('vc', 48, l, 40, .45); p.hit('tree', 47, 1, [1], .4)
    sea(56, c, 1.1); p.sing('vln', 56, FERRY, 1, .75); p.sing('horn', 56, FERRY, 0, .5); p.pad('vla', 56, c, 54, .42, 2); p.bass('vc', 56, c, 40, .6, [(0, 0, 1.9), (2, 7, .95)]); p.hit('tapd', 56, 16, [0, (1.5, .45), (2, .6)], .5); p.hit('bd', 56, 16, [0], .45, 2); p.drum(56, c, [(0, .8)], .4); p.hit('swell', 55, 1, [0], .4)
    sea(72, v * 2, .85); p.sing('cl', 72, [[(7, 2), (3, 1)], [(2, 1), (3, 1), (0, 1)], [(-4, 2), (0, 1)], [(-1, 3)]] * 2, 0, .5); horn(74); p.pad('vtrem', 72, v * 2, 74, .2, 2)
    return p, 3.2, 3600, .085

def battle(key, bpm, tune, chords, bridge, bridge_c, colour, beats=4, grand=False):
    """All fights share the drums and the running strings. Each boss brings the melody of his map and his own colour."""
    n = len(tune); vamp = [(0, 'm'), (0, 'm'), (8, 'M'), (7, 'M')]; lead = 4 if beats == 4 else 8; V = vamp * (lead // 4); p = Piece(key, bpm, beats, lead + 2 * n + len(bridge) + n); e = beats * 2
    gallop = [(i * .5, 0 if i % 4 else 12 if i else 0, .4) for i in range(e)] if beats == 4 else [(0, 0, .4), (.5, 0, .4), (1, 7, .4), (1.5, 0, .4), (2, 12, .4), (2.5, 7, .4)]; back = [0, (beats / 2, .7), (beats - .5, .6)] if beats == 4 else [0, (2, .6), (2.5, .6)]; low = 36 + (key - 36) % 12 - (12 if (key - 36) % 12 > 7 else 0); low = max(36, low)
    def drive(b, c, v=1): p.bass('vcspic', b, c, 36, .85 * v, gallop); p.run('vlaspic', b, c, 57, [0, 1, 2, 1] * 2 if beats == 4 else [0, 1, 2, 1, 2, 1], .5, .5 * v); p.bass('cbspic', b, c, 28, .9 * v, [(i, 0, .4) for i in range(beats)]); p.hit('taiko', b, len(c), back, .65 * v); p.drum(b, c, back, .6 * v); p.hit('snare', b, len(c), [(1, 1), (beats - 1, 1), (beats - .5, .5)], .4 * v)
    def own(b, c, v=1):
        if colour == 'bones': p.run('xylo', b, c, 79, [0, 1, 2, 3, 2, 1], .5, .42 * v)
        if colour == 'ice': p.run('glock', b, c, 88, [0, 2, 1, 2] * 2, .5, .3 * v); p.pad('vtremf', b, c, 76, .28 * v, 2); p.hit('shaker', b, len(c), [0, 1, 2, 3], .4)
        if colour == 'iron': p.hit('anvil', b, len(c), [1, (2.5, .6), 3], .65 * v); p.hit('brake', b, len(c), [(1.5, .7), (3.5, .6)], .5)
        if colour == 'tide': p.run('harp', b, c, 62, [0, 1, 2, 3, 4, 3], .5, .5 * v); p.run('pnof', b, c, 45, [0, None, 1, None, 2, None], .5, .4 * v); p.hit('gong', b, len(c), [0], .3 * v, 8)
        if colour == 'paper': p.run('pnof', b, c, 59, [4, 2, 3, 1, 2, 0, 1, 2], .5, .42 * v); p.run('harp', b, c, 71, [0, 1, 2, 3, 4, 3, 2, 1], .5, .4 * v)
    drive(0, V, .85); own(lead // 2, V[lead // 2:], .8); p.pad('vctrem', 0, V, 43, .3, 2); p.hit('swell', lead - 1, 1, [max(0, beats - 3)], .5)
    a = lead; drive(a, chords); p.hit('cymf', a, 1, [0], .6); p.sing('hornf', a, tune, -1 if key > 58 else 0, .8); p.sing('tbn', a, tune, -1, .6); p.bass('tuba', a, chords, 34, .6); own(a, chords, .7)
    a += n; drive(a, chords); p.sing('vlnf', a, tune, 1, .7); p.sing('tpt', a, tune, 0, .5); p.sing('hornf', a, tune, -1, .6); p.pad('tbn', a, chords, 48, .42, 2); p.bass('tuba', a, chords, 34, .6); own(a, chords); p.hit('bdf', a, n, [0], .5, 2); p.hit('cym', a, 1, [0], .6)
    a += n; q = len(bridge); p.bass('vcspic', a, bridge_c, 36, .75, gallop); p.bass('cb', a, bridge_c, 28, .6); p.pad('vtremf', a, bridge_c, 71, .36, 2); p.pad('vla', a, bridge_c, 55, .4, 2); p.sing('horn', a, bridge, -1 if key > 58 else 0, .75); p.sing('ob', a, bridge, 0, .5); p.drum(a, bridge_c, [0, (beats - 1, .5)], .55); p.hit('taiko', a, q, [0, (beats - .5, .5)], .5); p.hit('snare', a + q - 2, 2, [i * .5 for i in range(e)], .45); p.hit('swell', a + q - 1, 1, [max(0, beats - 3)], .6)
    a += q; drive(a, chords, 1.1); own(a, chords); p.sing('vlnf', a, tune, 1, .8); p.sing('tpt', a, tune, 1 if grand else 0, .5); p.sing('hornf', a, tune, 0 if grand else -1, .75); p.sing('tbnf', a, tune, -1, .75); p.bass('tuba', a, chords, 34, .7); p.pad('vtremf', a, chords, 74, .26, 2); p.hit('cymf', a, n, [0], .6, 4 if beats == 4 else 8); p.hit('bdf', a, n, back[:2], .6); p.hit('snaref', a, n, [(1, 1), (beats - 1, 1)], .35)
    if grand: p.sing('glock', a, tune, 2, .3); p.run('harp', a, chords, 59, [0, 1, 2, 3, 4, 3, 2, 1], .5, .4)
    return p, 2.2, 3800, .175
boss0 = lambda: battle(62, 186, DANCE, DANCE_C, MOON, MOON_C, 'bones', 3); boss1 = lambda: battle(64, 144, SNOW, SNOW_C, HEARTH, HEARTH_C, 'ice'); boss2 = lambda: battle(60, 138, IRON, IRON_C, MAGE, MAGE_C, 'iron'); boss3 = lambda: battle(59, 150, BOOKS, BOOKS_C, MAGE, MAGE_C, 'paper'); boss4 = lambda: battle(57, 178, FERRY, FERRY_C, LULL, LULL_C, 'tide', 3); last = lambda: battle(62, 132, MAGE, MAGE_C, LIGHT, LIGHT_C, 'ice', grand=True)
ALL = dict(ambient=ambient, map0=graveyard, map1=village, map2=forge, map3=tower, map4=harbour, boss0=boss0, boss1=boss1, boss2=boss2, boss3=boss3, boss4=boss4, last=last)
def one(n, out):
    p, sec, dark, loud = ALL[n](); y = p.render(sec, dark, loud); w = os.path.join('/tmp', 'm_' + n + '.wav'); wavfile.write(w, SR, (np.clip(y.T, -1, 1) * 32000).astype(np.int16)); f = os.path.join(out, 'music_%s_1.ogg' % n); subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', w, '-c:a', 'libvorbis', '-q:a', '2', f], check=True)
    return '%s %.0f s, %d notes, loudest %.2f, %d KB' % (n, y.shape[1] / SR, p.count, np.abs(y).max(), os.path.getsize(f) // 1024)
if __name__ == '__main__':
    out = os.environ.get('OUT', os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets/Spellgrave/Resources/Audio')); [print(one(n, out), flush=True) for n in sys.argv[1:] or ALL]
