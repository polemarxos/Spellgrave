# Makes every voice file loud and even, so that words are heard over a fight: even out, a little more of the clear part of the voice, -13.5 LUFS, peaks at -1.5 dB.
# python3 Tools/Voices/louder.py [folder]   (always from the copy in git before the first time, or the sound is worked on twice)
import subprocess, glob, sys, re, os
from concurrent.futures import ThreadPoolExecutor
root = sys.argv[1] if len(sys.argv) > 1 else 'Assets/Spellgrave/Resources/Voice'
A = 'highpass=f=85,equalizer=f=250:t=q:w=1:g=-1.5,equalizer=f=3200:t=q:w=.9:g=3.5,acompressor=threshold=-26dB:ratio=3.5:attack=4:release=90:makeup=1'
def loud(f, af):
    t = subprocess.run(['ffmpeg', '-hide_banner', '-nostats', '-i', f, '-af', af + ',apad=pad_dur=1,ebur128', '-f', 'null', '-'], capture_output=True, text=True).stderr; return float(re.findall(r'I:\s+(-?[\d.]+) LUFS', t)[-1])
def one(f):
    g, af = 0, A
    for _ in range(3):
        g += -13.5 - loud(f, af); af = A + f',volume={g:.2f}dB,alimiter=limit=.84:attack=2:release=40:level=0:latency=1'
        if g > 26: break
    t = f[:-4] + '.new.ogg'; subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', f, '-af', af, '-ac', '1', '-ar', '24000', '-c:a', 'libvorbis', '-q:a', '4', t], check=True); r = loud(t, 'anull'); os.replace(t, f); return r, f
with ThreadPoolExecutor(3) as p: r = sorted(p.map(one, glob.glob(root + '/*/*.ogg')))
print(len(r), 'files,', 'softest', r[:4], 'loudest', r[-2:])
