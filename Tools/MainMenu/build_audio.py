"""Create the original looped score and synthesized Foley for Willowhaven."""
from pathlib import Path
import wave

import numpy as np


RATE = 24000
ROOT = Path(__file__).resolve().parents[2] / "Assets/_Game/Audio/MainMenu"
RNG = np.random.default_rng(174514)


def samples(seconds):
    return np.arange(round(RATE * seconds), dtype=np.float64) / RATE


def write(group, name, data):
    root = ROOT / group
    root.mkdir(parents=True, exist_ok=True)
    pcm = np.int16(np.clip(data, -.98, .98) * 32767)
    with wave.open(str(root / f"{name}.wav"), "wb") as sound:
        sound.setparams((data.shape[1] if data.ndim > 1 else 1, 2, RATE, 0, "NONE", "not compressed"))
        sound.writeframes(pcm.astype("<i2").tobytes())


def place(track, sample, at, pan=0.0, volume=1.0):
    first = round(at * RATE) % len(track)
    end = min(len(track), first + len(sample))
    left = volume * np.sqrt((1 - pan) / 2)
    right = volume * np.sqrt((1 + pan) / 2)
    stereo = sample[:, None] * np.array([left, right])
    count = end - first
    track[first:end] += stereo[:count]
    if count < len(sample):
        track[:len(sample) - count] += stereo[count:]


def pluck(note, decay, soft=False):
    t = samples(decay * 4.5)
    hz = 440 * 2 ** ((note - 69) / 12)
    out = np.zeros_like(t)
    partials = (1, .32, .16, .08, .027) if not soft else (1, .25, .03)
    for p, amount in enumerate(partials, 1):
        out += amount * np.sin(2*np.pi * hz * p * (1 + .00045*(p-1)) * t) * np.exp(-t/decay*(1+.45*(p-1)))
    click = RNG.uniform(-1, 1, len(t)) * np.exp(-t/.009) * (.017 if soft else .046)
    return (out + click) * (1 - np.exp(-t/(.009 if soft else .004))) * np.minimum(1,(t[-1]-t)/.06)


def score():
    beat = 60/76
    bars = 16
    track = np.zeros((round(bars*3*beat*RATE), 2))
    voicings = [
        (50,57,62,66,69), (49,57,61,64,71), (47,54,59,62,69), (43,55,62,66,71),
        (50,57,62,64,69), (52,59,62,67,71), (45,57,61,64,69), (43,55,59,62,66),
        (47,54,59,62,66), (57,61,64,69,73), (43,55,59,62,66), (50,57,62,66,69),
        (52,59,62,67,71), (43,55,62,67,74), (45,57,61,64,71), (50,57,62,66,69),
    ]
    phrases = [[(1.04,74),(1.99,76),(2.52,78)],[(.05,76),(1.04,73)],[(.51,71),(1.99,74)],
               [(0,71),(1.52,69)],[(.03,69),(1.08,74),(2.01,76)],[(.08,79),(1.63,78),(2.52,74)],
               [(0,73),(1.52,76)],[(.12,71),(2.13,69)],[(.05,66),(1.55,71),(2.52,74)],
               [(0,76),(1.5,81)],[(.06,78),(2.16,74)],[(0,76),(1.01,74)],[(.14,71),(1.74,74),(2.37,76)],
               [(0,79),(1.62,78)],[(.01,76),(1.04,73),(2,71)],[(0,74),(1.81,69)]]
    for bar, notes in enumerate(voicings):
        start = bar * 3 * beat
        for index, note_index in enumerate((0,1,2,3,4,2)):
            at = start + (.5 * index + (.026 if index % 2 else 0)) * beat
            place(track, pluck(notes[note_index], .51 if index==0 else .38), at,
                  -.27+.09*(index%3), .13 if index==0 else .073)
        for at, note in phrases[bar]:
            place(track, pluck(note, .58, soft=True), start + at*beat, .26, .122)
    wet = track.copy()
    for delay, gain in ((.041,.14),(.073,.08),(.113,.092),(.212,.074),(.349,.034)):
        wet += np.roll(track[:, ::-1], round(delay*RATE), axis=0) * gain
    write("Music","WillowAtDusk", wet)


def noise(t, low, high):
    hz = np.fft.rfftfreq(len(t), 1/RATE)
    fft = np.fft.rfft(RNG.normal(0, 1, len(t)))
    filter_curve = (1-np.exp(-(hz/low)**2)) * np.exp(-(hz/high)**2)
    out = np.fft.irfft(fft*filter_curve, n=len(t))
    return out/(np.std(out) or 1)


def ambience():
    t = samples(16)
    f = 2*np.pi*t/16
    def stereo(subject, amount):
        return np.column_stack((subject, subject*.80+np.roll(subject, 151)*.20)) * amount

    river = noise(t,290,1650)*(.45+.11*np.sin(3*f)+.07*np.sin(7*f)) + noise(t,88,490)*.40
    write("Ambient","River",stereo(river,.155))
    falls = noise(t,330,4100)*(.58+.09*np.sin(5*f)) + noise(t,130,470)*.5
    write("Ambient","Waterfall",stereo(falls,.115))
    wind = noise(t,35,500)*(.5+.23*np.sin(2*f)+.18*np.cos(3*f))
    write("Ambient","Wind",stereo(wind,.10))
    birds = np.zeros((len(t),2))
    bugs = np.zeros((len(t),2))
    for at, hz in [(2.61,2120),(2.83,2250),(3.08,1930),(8.32,2370),(8.61,2140),(13.44,2070),(13.69,2150)]:
        bt = samples(.21)
        phase = hz*bt + 560*bt**2 + 36*bt**3 + .12*np.sin(2*np.pi*18*bt)
        call = (np.sin(2*np.pi*phase)+.14*np.sin(4*np.pi*phase))*np.sin(np.pi*bt/.21)**2
        place(birds,call,at,np.sin(at)*.65,.116)
    for i in range(30):
        at = (i*.529 + .16*np.sin(i)) % 16
        bt = samples(.185)
        creak = (np.sin(2*np.pi*(3340 + (i%4)*118)*bt)*.7 + np.sin(2*np.pi*4820*bt)*.24)
        creak *= np.sin(np.pi*bt/.185)**2 * (.5+.5*np.cos(2*np.pi*33*bt))**2
        place(bugs,creak,at,np.sin(i*2)*.68,.085)
    write("Ambient","Birds",birds)
    write("Ambient","EveningInsects",bugs)


def sounds():
    cues = {
        "Hover":[(0,81,.082)], "Click":[(0,67,.16),(.038,74,.065)],
        "Open":[(0,62,.13),(.065,69,.12),(.129,74,.082)],
        "Close":[(0,74,.09),(.055,69,.09),(.113,62,.082)],
        "Confirm":[(0,74,.125),(.079,78,.14),(.16,81,.135)],
        "Error":[(0,57,.19),(.078,55,.15)],
    }
    for name,notes in cues.items():
        track = np.zeros((round(.96*RATE),2))
        for at,note,decay in notes:
            place(track, pluck(note,decay,True), at, 0, .44 if name!="Hover" else .295)
        write("SFX", name, track)
    t = samples(.47)
    splash = noise(t,450,3550) * (1 - np.exp(-t/.013))*np.exp(-t/.081)
    write("SFX","WaterSplash",splash*.13)


if __name__ == "__main__":
    score()
    ambience()
    sounds()
