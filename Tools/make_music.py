"""Render Neon Swing, a sixteen-bar arcade loop at 120 BPM."""
import math
import random
import wave
from array import array
from pathlib import Path

rate = 24000
mix = [0.] * (32 * rate)
rng = random.Random(812)
tau = math.tau


def play(step, note, length, gain, voice="keys"):
    start = round(step * rate / 8)
    freq = 440 * 2 ** ((note - 69) / 12)
    for i in range(round(length * rate)):
        t = i / rate
        phase = tau * freq * t
        env = min(1, t * 220, (length - t) * 60)
        if voice == "kick":
            sample = math.sin(tau * (54*t + 2.1*(1-math.exp(-45*t)))) * math.exp(-15*t)
        elif voice == "hat":
            sample = rng.uniform(-1, 1) * math.exp(-5*t/length)
        elif voice == "bass":
            sample = math.sin(phase) + .26*math.sin(2*phase)
        else:
            sample = math.sin(phase + .65*math.sin(2*phase)*math.exp(-12*t))
            sample *= math.exp(-4*t)
        mix[(start+i) % len(mix)] += gain * env * sample


chords = [(38, 65, 69, 72, 76), (43, 65, 69, 71, 76),
          (36, 64, 67, 71, 74), (41, 64, 67, 69, 72),
          (35, 62, 65, 69, 74), (40, 62, 68, 71, 77),
          (33, 60, 64, 67, 71), (45, 61, 64, 67, 70)]
for bar in range(16):
    root, *chord = chords[bar % 8]
    b = bar * 16
    for beat in range(4):
        play(b+4*beat, 0, .26, .43, "kick")
        play(b+4*beat+2, 0, .14 if beat == 3 else .07, .095, "hat")
        if beat % 2:
            play(b+4*beat, 0, .16, .2, "hat")
            play(b+4*beat, 52, .13, .13)
    for step, interval in [(0,0), (3,12), (6,7), (8,0), (11,12), (14,7)]:
        play(b+step, root+interval, .21, .225, "bass")
    for step in (2, 7, 10):
        for note in chord:
            play(b+step, note, .24, .075)
    phrase = [(0,2),(3,1),(5,3),(8,2),(11,0)] if bar%2 == 0 else [(2,1),(4,2),(7,3),(12,1)]
    for step, degree in phrase:
        pitch = chord[(degree + (bar//4)%2)%4] + 12
        play(b+step, pitch, .32, .14)
        play(b+step+3, pitch, .24, .036)

target = Path(__file__).resolve().parents[1] / "Assets/Sounds/Resources/Arcade/NeonSwing.wav"
with wave.open(str(target), "wb") as out:
    out.setparams((1, 2, rate, 0, "NONE", ""))
    out.writeframes(array("h", (int(31000*math.tanh(v)) for v in mix)).tobytes())
