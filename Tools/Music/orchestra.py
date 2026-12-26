"""Plays a written score with recorded instruments: Versilian Studios Chamber Orchestra 2, Community Edition (CC0), https://github.com/sgossner/VSCO-2-CE
Every recording is trimmed, its real pitch is measured, and notes in between are made by playing the nearest one a little faster or slower."""
import os, re, glob, pickle, numpy as np
from scipy.io import wavfile
from scipy.signal import fftconvolve, butter, sosfilt, resample_poly
ROOT = os.environ.get('VSCO', '/home/claude/sgossner/vsco-2-ce'); SR = 44100; rng = np.random.default_rng(3)
N = dict(C=0, D=2, E=4, F=5, G=7, A=9, B=11)
def load(p):
    sr, x = wavfile.read(p); d = {np.dtype('int16'): 32768., np.dtype('int32'): 2147483648., np.dtype('uint8'): 128.}.get(x.dtype, 1.); x = x.astype(np.float32) / d
    x = x.mean(1) if x.ndim > 1 else x
    if sr != SR: x = resample_poly(x, SR // 100, sr // 100).astype(np.float32)
    a = np.abs(x); e = np.convolve(a, np.ones(256) / 256, 'same'); on = np.argmax(e > e.max() * .06); return x[max(0, on - 200):]
def pitch(x, near):
    """The measured pitch (midi, with fractions) close to one of the octaves of the name."""
    s = x[int(.12 * SR):int(.12 * SR) + 32768]
    if len(s) < 8192: s = x[:32768]
    s = s * np.hanning(len(s)); F = np.abs(np.fft.rfft(s, 1 << 18)); f = np.arange(len(F)) * SR / (1 << 18); best = (-1, near)
    for o in (-24, -12, 0, 12, 24):
        for c in np.arange(-.7, .71, .05):
            m = near + o + c; h = 440 * 2 ** ((m - 69) / 12)
            if not 25 < h < 5000: continue
            k = [int(round(h * i * (1 << 18) / SR)) for i in range(1, 9) if h * i < 12000]; v = sum(np.sqrt(F[max(0, j - 3):j + 4].max()) / (i + 1) ** .35 for i, j in enumerate(k)); w = [int(round(h * (i + .5) * (1 << 18) / SR)) for i in range(0, 8) if h * (i + .5) < 12000]; v -= .9 * sum(np.sqrt(F[max(0, j - 3):j + 4].max()) / (i + 1) ** .35 for i, j in enumerate(w))
            if v > best[0]: best = (v, m)
    return best[1]
class Inst:
    def __init__(s, path, pat, layer=None, gain=1., pan=0., atk=.005, rel=.25, wet=.35, sus=True, octave=0, lead=0.):
        s.gain, s.pan, s.atk, s.rel, s.wet, s.sus, s.lead = gain, pan, atk, rel, wet, sus, lead; s.z = {}; s.turn = 0; files = [f for f in sorted(glob.glob(os.path.join(ROOT, glob.escape(path) if '[' in path else path, '*.wav'))) if re.search(pat, os.path.basename(f))]
        if layer: files = [f for f in files if re.search(layer, os.path.basename(f))] or files
        got = {}
        for f in files:
            m = re.search(r'_([A-G]#?)(-?\d)[_.]', os.path.basename(f)); n = N[m[1][0]] + (1 if '#' in m[1] else 0) + 12 * (int(m[2]) + 1); got.setdefault(n, []).append(load(f))
        off = []
        for n, xs in got.items(): p = pitch(xs[0], n + 12 * octave); off.append(p - n); s.z[n] = [p, xs]
        o = 12 * int(round(np.median(off) / 12)); s.octave = o // 12; z = {}
        for n, (p, xs) in s.z.items(): t = n + o; p = p if abs(p - t) < .75 else t; z[t] = (p, [x / (np.sqrt(np.mean(x[:int(.6 * SR)] ** 2)) + 1e-6) * .1 for x in xs])
        s.z = z
    def note(s, m, dur, vel):
        t = min(s.z, key=lambda k: abs(k - m)); p, xs = s.z[t]; s.turn += 1; x = xs[s.turn % len(xs)]; r = 2 ** ((m - p) / 12); n = int((dur + s.rel) * SR); need = int(n * r) + 4
        if s.sus and len(x) < need:   # long notes: go round in the middle of the recording
            a, b = int(len(x) * .3), int(len(x) * .72); f = min(int(.25 * SR), (b - a) // 3); y = x[:b].copy(); w = np.linspace(0, 1, f)
            while len(y) < need: y[-f:] = y[-f:] * np.sqrt(1 - w) + x[a - f:a] * np.sqrt(w); y = np.concatenate([y, x[a:b]])
            x = y
        n = min(n, int((len(x) - 4) / r)); q = np.arange(n) * r; i = q.astype(int); y = x[i] + (x[i + 1] - x[i]) * (q - i); e = np.ones(n); k = min(n, int(s.atk * SR)); e[:k] = np.linspace(0, 1, k) ** .7; d = int(dur * SR)
        if d < n: e[d:] = np.exp(-np.arange(n - d) / (s.rel * SR) * 5)
        k = min(n, 600); e[-k:] *= np.linspace(1, 0, k); return y * e * vel * s.gain
class Drum:
    def __init__(s, pats, gain=1., pan=0., wet=.3): s.gain, s.pan, s.wet, s.lead = gain, pan, wet, 0; s.x = []; s.turn = 0; [s.x.append(load(f)) for p in pats for f in sorted(glob.glob(os.path.join(ROOT, p)))]; assert s.x, pats; s.x = [x / (np.abs(x).max() + 1e-6) * .5 for x in s.x]
    def note(s, m, dur, vel): s.turn += 1; x = s.x[s.turn % len(s.x)]; r = 2 ** (m / 12); q = np.arange(int((len(x) - 2) / r)) * r; i = q.astype(int); return (x[i] + (x[i + 1] - x[i]) * (q - i)) * vel * s.gain
def room(sec=2.4, dark=3800):
    n = int(sec * SR); t = np.arange(n) / SR; o = []
    for c in range(2):
        x = rng.standard_normal(n) * np.exp(-t * 6.9 / sec); x = sosfilt(butter(1, dark, fs=SR, output='sos'), x); x = sosfilt(butter(1, 160, 'high', fs=SR, output='sos'), x); x[:int(.018 * SR)] = 0; o.append(x / np.sqrt((x ** 2).sum()))
    return o
class Score:
    """bpm, beats in a bar, bars. The end of the last notes and of the room runs into the beginning, so the piece can go round for ever."""
    def __init__(s, bpm, beats, bars): s.b = 60 / bpm; s.beats = beats; s.bars = bars; s.n = int(round(bars * beats * s.b * SR)); s.dry = np.zeros((2, s.n + 12 * SR)); s.wet = np.zeros((2, s.n + 12 * SR)); s.count = 0
    def put(s, inst, bar, beat, m, dur, vel, tight=False):
        at = (bar * s.beats + beat) * s.b - inst.lead + (0 if tight else rng.normal(0, .006)); at = max(0, at); y = inst.note(m, dur * s.b, vel * rng.uniform(.93, 1.05)); i = int(at * SR); y = y[:s.dry.shape[1] - i]; p = (inst.pan + 1) * np.pi / 4; s.count += 1
        for c, g in enumerate((np.cos(p), np.sin(p))): s.dry[c, i:i + len(y)] += y * g * (1 - inst.wet * .5); s.wet[c, i:i + len(y)] += y * (g * .6 + .28) * inst.wet
    def render(s, sec=2.4, dark=3800, loud=.105):
        ir = room(sec, dark); o = np.zeros((2, s.n))
        for c in range(2):
            y = s.dry[c] + fftconvolve(s.wet[c], ir[c])[:s.dry.shape[1]] * 1.1; k = s.n
            for i in range(0, len(y), k): q = y[i:i + k]; o[c, :len(q)] += q
        o = sosfilt(butter(2, 32, 'high', fs=SR, output='sos'), np.concatenate([o, o], 1))[:, s.n:]; g = loud / np.sqrt((o ** 2).mean()); o *= g; return np.tanh(o * 1.15) / 1.15
