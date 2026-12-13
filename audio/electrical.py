"""Hand-synthesised electrical and signal sounds for the Foundry (the parts synthesis won in the spike).

Each render loops seamlessly: tones are locked to whole cycles and pulse tails are folded back
over their start, so a tile repeated forever has no seam. Moved from audio/spike/synth.py.
"""
import numpy as np
from scipy.signal import butter, sosfilt

SR = 48000
PULSE = 2 * np.pi / 2.5          # RelaySignal brightens with cos(2.5 t): one peak every 2.513 s
rng = np.random.default_rng(77)


def lock(f, period=PULSE):
    """Nearest frequency with a whole number of cycles per period."""
    return round(f * period) / period


def t(sec):
    return np.arange(int(round(sec * SR))) / SR


def filt(x, kind, f, order=4):
    return sosfilt(butter(order, f, btype=kind, fs=SR, output="sos"), x)


def modal(freqs, decays, amps, sec):
    tt = t(sec)
    return sum(a * np.sin(2 * np.pi * f * tt + rng.uniform(0, 6.28)) * np.exp(-tt / d)
               for f, d, a in zip(freqs, decays, amps))


def wrap(x, n):
    """Fold a multi-period render into one period: the steady state of a pulse that repeats forever."""
    out = np.zeros(n)
    for k in range(0, len(x), n):
        seg = x[k:k + n]
        out[:len(seg)] += seg
    return out


def loop_crossfade(x, fade_sec):
    f = int(fade_sec * SR)
    w = np.linspace(0, np.pi / 2, f)
    return np.concatenate([x[-f:] * np.cos(w) + x[:f] * np.sin(w), x[f:-f]])


def reactor():
    """Hex-Lock: one slow sub pulse per relay period, felt more than heard, over a faint steady hum."""
    n = int(round(PULSE * SR))
    tt = np.arange(3 * n) / SR
    env = np.clip(tt / 0.12, 0, 1) * np.exp(-tt / 0.75)
    sub = np.sin(2 * np.pi * lock(41) * tt) + 0.35 * np.sin(2 * np.pi * lock(82) * tt)
    breath = filt(rng.standard_normal(len(tt)), "lowpass", 140) * 0.25
    hum = 0.12 * np.sin(2 * np.pi * lock(123) * tt[:n])
    return wrap((sub + breath) * env, n) + hum


def relay_body():
    """The relay's answer: deeper and larger, a structure ringing. Unity schedules it half a period late."""
    n = int(round(PULSE * SR))
    tt = np.arange(3 * n) / SR
    env = np.clip(tt / 0.25, 0, 1) * np.exp(-tt / 1.1)
    sub = np.sin(2 * np.pi * lock(30.8) * tt) + 0.6 * np.sin(2 * np.pi * lock(46.2) * tt)
    bloom = sum(a * np.sin(2 * np.pi * lock(f) * tt) * np.exp(-tt / d) for f, d, a in
                [(118, 1.6, .22), (183, 1.3, .16), (262, 1.0, .12), (341, .8, .08), (517, .5, .05)])
    carrier = 0.05 * np.sin(2 * np.pi * lock(1975) * tt) * env
    return wrap(sub * env + bloom * np.clip(tt / 0.25, 0, 1) + carrier, n)


def lamp(sec=4.0):
    """Mains hum at 100 Hz with harmonics; whole cycles in 4 s. Crackles stay clear of the loop edges."""
    tt = t(sec)
    hum = sum(a * np.sin(2 * np.pi * 100 * k * tt) for k, a in [(1, .5), (2, .3), (3, .18), (5, .08), (7, .05)])
    crackle = (rng.random(len(tt)) < 0.0008) * rng.standard_normal(len(tt))
    crackle[: SR // 20] = 0
    crackle[-SR // 20:] = 0
    return hum * 0.3 + filt(crackle, "highpass", 2000) * 0.4 * np.hanning(len(tt)) ** 0.1


def terminal(sec=10.0):
    """The spike's synth rain, which the user heard as an old dial-up terminal: dense high pings over hiss."""
    tt = t(sec + 2)
    out = filt(rng.standard_normal(len(tt)), "bandpass", [1500, 11000], 2) * 0.18
    for _ in range(int(sec * 420)):
        f = rng.uniform(2200, 7800)
        d = modal([f, f * 2.3], [0.012, 0.007], [rng.uniform(.04, .16), .03], 0.05)
        i = int(rng.uniform(0, sec + 1.9) * SR)
        out[i:i + len(d)] += d[: len(out) - i]
    for _ in range(int(sec * 6)):
        d = modal([rng.uniform(380, 900)], [0.03], [0.35], 0.12)
        i = int(rng.uniform(0, sec + 1.9) * SR)
        out[i:i + len(d)] += d[: len(out) - i]
    return loop_crossfade(out, 2.0)


def line(x):
    """Telephone-band colour for anything that travels on the Keep network."""
    return filt(x, "bandpass", [300, 3400], 2)


def poll_ping(sec=0.18):
    """One outgoing roll-call ping: a clean 1.32 kHz blip on the line."""
    tt = t(sec)
    env = np.clip(tt / 0.002, 0, 1) * np.exp(-tt / 0.06)
    tone = np.sin(2 * np.pi * 1320 * tt) + 0.25 * np.sin(2 * np.pi * 2640 * tt)
    out = line(tone * env)
    out[-int(0.01 * SR):] *= np.linspace(1, 0, int(0.01 * SR))
    return out


def poll_listen(sec=0.55):
    """The listening window after a ping: open line hiss and nothing else. No answer comes."""
    tt = t(sec)
    hiss = line(rng.standard_normal(len(tt))) * 0.05
    ticks = (rng.random(len(tt)) < 0.0004) * rng.standard_normal(len(tt)) * 0.3
    f = int(0.03 * SR)
    env = np.ones(len(tt))
    env[:f] = np.linspace(0, 1, f)
    env[-f:] = np.linspace(1, 0, f)
    return (hiss + line(ticks)) * env


def lamp_crackle(sec=0.25):
    """A failing lamp arcing: a swell of mains buzz under a burst of crackle."""
    tt = t(sec)
    swell = np.sin(np.pi * tt / sec) ** 2
    buzz = sum(a * np.sin(2 * np.pi * 100 * k * tt) for k, a in [(1, .5), (2, .35), (3, .25), (5, .12)])
    crackle = (rng.random(len(tt)) < 0.02) * rng.standard_normal(len(tt))
    return buzz * swell * 0.4 + filt(crackle, "highpass", 1500) * swell


def sweep(f0, f1, sec):
    tt = t(sec)
    freq = f0 * (f1 / f0) ** (tt / sec)
    phase = 2 * np.pi * np.cumsum(freq) / SR
    env = np.sin(np.pi * np.clip(tt / sec, 0, 1)) ** 1.5
    return (np.sin(phase) + 0.3 * np.sin(2 * phase)) * env


def scan_on():
    """Diagnostic vision opens: a soft rising sweep with a faint grain."""
    return sweep(320, 1450, 0.6) + filt(rng.standard_normal(int(0.6 * SR)), "bandpass", [2000, 6000], 2) * 0.03


def scan_off():
    """Diagnostic vision closes: the sweep falling away."""
    return sweep(1300, 280, 0.45)


def scan_flow(period=2.0):
    """The tone that travels with power along a live feed: two quiet partials, breathing twice per period."""
    tt = t(period)
    tone = np.sin(2 * np.pi * lock(523, period) * tt) + 0.5 * np.sin(2 * np.pi * lock(784, period) * tt)
    return tone * (0.75 + 0.25 * np.cos(2 * np.pi * 2 / period * tt))


def scan_break(sec=0.3):
    """A dead feed's fault: a short digital stutter, distinct from the lamp's arc."""
    tt = t(sec)
    gate = (np.floor(tt * 40) % 3 != 1).astype(float) * np.exp(-tt / 0.12)
    buzz = np.sign(np.sin(2 * np.pi * 220 * tt)) * 0.3
    return filt(buzz + rng.standard_normal(len(tt)) * 0.4, "bandpass", [1200, 5000], 2) * gate


def echo_lamp(sec=2.8):
    """One far Sovereign gallery striking its lamps: a contactor's heavy clunk, a roll of arc tubes catching
    along the row over the shader's 0.58 s sweep, and their mains hum, a long way off in a stone hall.
    Nothing in it holds a pitch, so it never reads as a beep. Unity pitches it lower for each farther gallery."""
    from scipy.signal import fftconvolve
    tt = t(sec)
    n = len(tt)
    dry = np.zeros(n)
    k = int(0.4 * SR)
    tk = tt[:k]
    thud = filt(rng.standard_normal(k), "lowpass", 220) * np.exp(-tk / 0.03)
    body = modal([58, 97, 151, 233], [.09, .06, .035, .02], [1, .6, .35, .2], 0.4)
    click = filt(rng.standard_normal(k), "highpass", 2500) * np.exp(-tk / 0.004)
    dry[:k] += 1.3 * thud / np.abs(thud).max() + 0.45 * body / np.abs(body).max() + 0.6 * click / np.abs(click).max()
    m = int(0.14 * SR)
    tm = tt[:m]
    for i, at in enumerate(np.sort(rng.uniform(0.06, 0.58, 7))):
        s = int(at * SR)
        tick = filt(rng.standard_normal(m), "bandpass", [800, 4500], 2) * np.exp(-tm / 0.008)
        arc = filt(rng.standard_normal(m), "bandpass", [90, 400], 2) * np.exp(-tm / 0.05)
        dry[s:s + m] += (1.0 * tick / np.abs(tick).max() + 0.4 * arc / np.abs(arc).max()) * (0.55 - 0.05 * i)
    swell = np.clip((tt - 0.08) / 0.3, 0, 1) * np.exp(-np.maximum(tt - 0.4, 0) / 0.45)
    hum = np.tanh(1.8 * sum(a * np.sin(2 * np.pi * 100 * h * tt + rng.uniform(0, 6.28)) for h, a in [(1, .5), (2, .3), (3, .1)]))
    grit = filt(rng.standard_normal(n), "bandpass", [150, 1200], 2)
    dry += (0.06 * filt(hum, "lowpass", 500, 2) + 0.05 * grit / np.abs(grit).max()) * swell
    dry = filt(dry, "lowpass", 6500, 2)                      # air between BX-77 and the far galleries
    ir_t = t(2.4)
    ir = rng.standard_normal(len(ir_t)) * np.exp(-ir_t / 0.38)
    ir = filt(ir, "lowpass", 3200, 2)
    ir = np.concatenate([np.zeros(int(0.035 * SR)), ir])    # pre-delay off the far wall
    wet = fftconvolve(dry, ir)[:n]
    out = 0.55 * dry / np.abs(dry).max() + wet / np.abs(wet).max()
    f = int(0.5 * SR)
    out[-f:] *= np.cos(np.linspace(0, np.pi / 2, f)) ** 2
    return out
