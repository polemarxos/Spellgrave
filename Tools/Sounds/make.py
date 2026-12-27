"""Our own sounds for skills that borrowed a wrong one. python3 make.py outdir  (needs numpy, scipy, ffmpeg)"""
import sys, subprocess, numpy as np
from scipy.signal import butter, sosfilt
from scipy.io import wavfile
SR = 44100; out = sys.argv[1]
def T(d): return np.arange(int(SR * d)) / SR
def band(x, lo, hi, o=2): return sosfilt(butter(o, [lo, hi], 'band', fs=SR, output='sos'), x)
def low(x, f, o=2): return sosfilt(butter(o, f, 'low', fs=SR, output='sos'), x)
def noise(r, d): return r.standard_normal(int(SR * d))
def osc(f, kind='sin'):
    p = 2 * np.pi * np.cumsum(f) / SR
    return np.sin(p) if kind == 'sin' else 2 * ((p / 2 / np.pi) % 1) - 1 if kind == 'saw' else np.sign(np.sin(p))
def env(t, a, d): return np.minimum(1, t / a) * np.exp(-np.maximum(0, t - a) / d)
def put(x, y, at): i = int(at * SR); n = min(len(y), len(x) - i); x[i:i + n] += y[:n]; return x
def sweep(t, a, b, k=1): return a * (b / a) ** ((t / t[-1]) ** k)
def room(x, r, wet=.25, d=.25):
    h = noise(r, d) * np.exp(-T(d) / (d / 5)); h /= np.sqrt((h ** 2).sum()); n = len(x) + len(h); y = np.fft.irfft(np.fft.rfft(x, n) * np.fft.rfft(h, n), n); return np.concatenate([x, np.zeros(len(h))]) + wet * y
def pluck(r, f, d, soft=.5, damp=.995):
    n = int(SR / f); buf = low(r.uniform(-1, 1, n * 4), 1500 + 6000 * (1 - soft))[-n:]; y = np.empty(int(SR * d))
    for i in range(0, len(y), n): m = min(n, len(y) - i); y[i:i + m] = buf[:m]; buf = damp * .5 * (buf + np.roll(buf, 1))
    return y
def grains(r, d, n, lo, hi, dec, dist=None):
    x = np.zeros(int(SR * d))
    for i in range(n):
        at = (r.random() if dist is None else dist(r)) * d * .85; g = noise(r, .06) * np.exp(-T(.06) / r.uniform(dec * .5, dec)); f = r.uniform(lo, hi); put(x, band(g, f * .7, min(f * 1.4, 20000)) * r.uniform(.3, 1), at)
    return x
def holy(r, v):
    t = T(.75); x = sum(a * osc(np.full(len(t), f * (1 + .001 * v))) * env(t, .012, q) for f, a, q in ((587, .5, .25), (880, .5, .3), (1174, .35, .25), (1760, .2, .18), (2349, .12, .12))); x += band(noise(r, .75), 2500, 9000) * env(t, .03, .12) * .25 + osc(sweep(t, 160, 70)) * env(t, .005, .09) * .8; return room(x, r, .35, .4)
def twang(r, v):
    x = np.zeros(int(SR * .4)); put(x, pluck(r, 105 + 12 * v, .3, .2, .97), 0); put(x, pluck(r, 214 + 20 * v, .2, .1, .95) * .5, .002); t = T(.4); x += band(noise(r, .4), 900, 5000) * env(t, .002, .015) * .8; x += band(noise(r, .4), 1500, 7000) * env(t, .05, .06) * .35; return x
def arrows(r, v):
    x = np.zeros(int(SR * .45))
    for i in range(7): at = r.uniform(0, .3); g = T(.12); put(x, (osc(sweep(g, 190 + r.uniform(-30, 60), 80)) * np.exp(-g / .02) + band(noise(r, .12), 500, 2500) * np.exp(-g / .012) * .7) * r.uniform(.4, 1), at)
    t = T(.45); return x + band(noise(r, .45), 3000, 9000) * np.sin(np.pi * t / .45) * .12
def ghost(r, v):
    d = .8; t = T(d); f = (420 + 45 * v) * (1 + .25 * np.sin(np.pi * t / d)) * (1 + .02 * np.sin(2 * np.pi * 6 * t)); x = (osc(f) + .4 * osc(f * 2.01) + .2 * osc(f * 3.02)) * np.sin(np.pi * t / d) ** 1.3; x = x * .6 + band(noise(r, d), 500, 1600) * np.sin(np.pi * t / d) ** 2 * .7; return room(x, r, .6, .5)
def dread(r, v):
    d = .7; t = T(d); f = sweep(t, 150 - 8 * v, 62, .6); x = low(osc(f, 'saw') + osc(f * 1.014, 'saw') + osc(f * .5, 'saw'), 900) * np.sin(np.pi * np.minimum(1, t / d) ** .6) * .7; x += band(noise(r, d), 200, 900) * np.sin(np.pi * t / d) ** 2 * .5; return room(x, r, .5, .4)
def screech(r, v):
    d = .42; t = T(d); f = sweep(t, 2900 + 150 * v, 1900, 1.6) * (1 + .03 * np.sin(2 * np.pi * 34 * t)); x = (osc(f) + .5 * osc(f * 2) + .25 * osc(f * 3)) * env(t, .03, .16); x += band(noise(r, d), 2000, 6000) * env(t, .03, .12) * .5; return room(x, r, .3, .3)
def buzz(r, v):
    d = .55; t = T(d); x = np.zeros(len(t))
    for i in range(6): f = r.uniform(170, 250) * (1 + .06 * np.sin(2 * np.pi * r.uniform(4, 11) * t + r.uniform(0, 6))); x += band(osc(f, 'saw'), 200, 3800) * (.6 + .4 * np.sin(2 * np.pi * r.uniform(5, 14) * t + r.uniform(0, 6)))
    return x * np.sin(np.pi * t / d) ** .7
def whip(r, v):
    d = .32; t = T(d); u = .13 + .01 * v; x = band(noise(r, d), 700, 3500) * np.clip(t / u, 0, 1) ** 2 * (t < u) * .5; c = T(.15); put(x, band(noise(r, .15), 1200, 12000) * np.exp(-c / .012) * 2.2 + osc(sweep(c, 420, 120)) * np.exp(-c / .02), u); return room(x, r, .25, .2)
def tree(r, v):
    x = np.zeros(int(SR * 1.0)); g = grains(r, .5, 34 + 6 * v, 300, 1800, .02, lambda q: q.random() ** .6); put(x, g * 1.2, 0); c = T(.5); put(x, (osc(sweep(c, 95, 38)) * np.exp(-c / .12) * 2.2 + low(noise(r, .5), 700) * np.exp(-c / .09) * 1.6), .42); put(x, grains(r, .5, 40, 2500, 8000, .02) * .5, .45); return x
def steam(r, v):
    d = .75; t = T(d); n = noise(r, d); x = band(n, 1800, 9500) * env(t, .02, .22) + band(n, 500, 1400) * env(t, .01, .1) * .8; return x * (1 + .15 * np.sin(2 * np.pi * 27 * t))
def saw(r, v):
    d = .55; t = T(d); f = sweep(t, 520 + 40 * v, 900, .7); x = band(osc(f, 'saw') * (1 + .8 * osc(np.full(len(t), 63.))), 700, 6500) * np.sin(np.pi * t / d) ** .8 * .7; x += band(noise(r, d), 3500, 9000) * np.sin(np.pi * t / d) * .45; return x
def shot(r, v):
    d = .22; t = T(d); x = band(noise(r, d), 300, 7000) * np.exp(-t / .018) * 1.6 + osc(sweep(t, 260 - 15 * v, 70)) * np.exp(-t / .035) * 1.1; return x + osc(np.full(len(t), 2100. + 130 * v)) * np.exp(-t / .03) * .18
def lull(r, v):
    x = np.zeros(int(SR * 1.5)); s = ((784, 659, 523, 587), (880, 784, 587, 659), (659, 784, 880, 523))[v]
    for i, f in enumerate(s): g = T(.8); put(x, (osc(np.full(len(g), float(f * 2))) + .35 * osc(np.full(len(g), f * 5.4)) * np.exp(-g / .06)) * env(g, .003, .28) * .6, i * .17)
    return room(x, r, .35, .5)
def magic(r, v):
    d = .75; t = T(d); f = sweep(t, 190 + 15 * v, 760, 1.4); x = (osc(f) + .5 * osc(f * 1.5) + .35 * osc(f * 2.02)) * np.sin(np.pi * t / d) ** 1.2 * .6; x += band(noise(r, d), 1500, 6500) * (t / d) ** 2 * np.minimum(1, (d - t) / .08) * .6; return room(x, r, .45, .4)
def punch(r, v):
    d = .2; t = T(d); return osc(sweep(t, 170 - 12 * v, 55, .5)) * np.exp(-t / .045) * 1.5 + band(noise(r, d), 400, 2600) * np.exp(-t / .014) * 1.2 + band(noise(r, d), 900, 3500) * np.sin(np.pi * np.minimum(1, t / .08)) * .12
if __name__ == '__main__':
    for i, fn in enumerate((holy, twang, arrows, ghost, dread, screech, buzz, whip, tree, steam, saw, shot, lull, magic, punch)):
        for v in range(3):
            x = fn(np.random.default_rng(100 * i + v), v); x = np.tanh(x / np.abs(x).max() * 1.6); n = int(.02 * SR); x[-n:] *= np.linspace(1, 0, n); x = x * min(.9 / np.abs(x).max(), .1 / np.sqrt((x ** 2).mean())); f = f'{out}/{fn.__name__}_{v + 1}'; wavfile.write(f + '.wav', SR, (x * 32767).astype(np.int16)); subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', f + '.wav', '-c:a', 'libvorbis', '-q:a', '4', f + '.ogg'], check=True)
