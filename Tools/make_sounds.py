"""Generate the original mono arcade effects with Python's standard library."""
from math import exp, pi, sin
from pathlib import Path
from random import Random
from struct import pack
import wave

RATE = 22050
OUTPUT = Path(__file__).resolve().parents[1] / "Assets" / "Sounds" / "Resources" / "Arcade"
OUTPUT.mkdir(parents=True, exist_ok=True)


def render(name, length, sound):
    with wave.open(str(OUTPUT / (name + ".wav")), "wb") as track:
        track.setparams((1, 2, RATE, 0, "NONE", ""))
        frames = bytearray()
        for i in range(int(length * RATE)):
            t = i / RATE
            fade = min(1, t * 900, (length - t) * 80)
            sample = max(-1, min(1, sound(t) * fade))
            frames.extend(pack("<h", int(23000 * sample)))
        track.writeframes(frames)


def note(t, frequency, decay):
    if t < 0:
        return 0
    phase = 2 * pi * frequency * t
    return min(1, 400 * t) * exp(-decay * t) * (
        sin(phase) + .32 * sin(phase * 2.01) + .13 * sin(phase * 3.98))


def chime(name, notes, beat):
    render(name, beat * len(notes) + .52, lambda t: sum(
        .57 * note(t - i * beat, frequency, 7.4)
        for i, frequency in enumerate(notes)))


noise = Random(41)
render("Select", .12, lambda t: .55 * note(t, 880, 32))
render("Pull", .37, lambda t: .56 * note(t, 146, 21) +
       .54 * note(t - .09, 293, 22) + .36 * note(t - .14, 587, 19))
render("Stop", .16, lambda t: .6 * note(t, 196, 33) +
       .4 * note(t - .015, 495, 42) + noise.uniform(-.55, .55) * exp(-85 * t))
chime("Win", [523, 659, 784, 1047], .105)
chime("Sevens", [523, 659, 784, 1047, 784, 1047, 1319, 1568], .12)
