"""Hand-synthesised sounds for the Sovereign archive, 256 m under the Foundry, and the express lift down to it.

Its own random stream, so adding or changing these never shifts the Foundry renders in electrical.py.
Two one-shots play at a fixed pitch the runtime sets (lift_gate at 0.69, sovereign_lock at 0.52); they are
rendered sped up by the inverse, so they sound as designed when Unity slows them back down.
"""
import numpy as np
from scipy.signal import butter, fftconvolve, sosfilt

SR = 48000
rng = np.random.default_rng(256)


def t(sec):
    return np.arange(int(round(sec * SR))) / SR


def filt(x, kind, f, order=2):
    return sosfilt(butter(order, f, btype=kind, fs=SR, output="sos"), x)


def norm(x):
    return x / (np.abs(x).max() + 1e-12)


def noise(sec):
    return rng.standard_normal(len(t(sec)))


def lock(f, period):
    """Nearest frequency with a whole number of cycles per loop."""
    return max(1, round(f * period)) / period


def fold(x, fade_sec):
    """Seamless loop: the overrun past the loop length is crossfaded back over its start."""
    f = int(fade_sec * SR)
    w = np.linspace(0, np.pi / 2, f)
    return np.concatenate([x[-f:] * np.cos(w) + x[:f] * np.sin(w), x[f:-f]])


def fade_out(x, sec):
    f = int(sec * SR)
    x = x.copy()
    x[-f:] *= np.cos(np.linspace(0, np.pi / 2, f)) ** 2
    return x


def hall(x, rt=6.0, lp=1400.0, pre=0.06, dry=0.35, tail_sec=None):
    """A long, dark stone hall: decaying noise IR, a pre-delay off the far wall. Extends the sound by its tail."""
    ir_t = t(rt * 0.8)
    ir = filt(rng.standard_normal(len(ir_t)) * np.exp(-ir_t * 6.9 / rt), "lowpass", lp)
    ir = np.concatenate([np.zeros(int(pre * SR)), ir])
    y = np.concatenate([x, np.zeros(len(ir))])
    wet = fftconvolve(y, ir)[:len(y)]
    out = dry * norm(y) + norm(wet)
    if tail_sec is not None:
        out = out[:int(tail_sec * SR)]
    return fade_out(out, min(1.0, len(out) / SR / 3))


def at_pitch(x, pitch):
    """Speed a render up by 1/pitch, so Unity playing it at `pitch` restores the designed sound."""
    pos = np.arange(0, len(x) - 1, 1 / pitch)
    return np.interp(pos, np.arange(len(x)), x)


def archive_air(sec=24.0, fade=3.0):
    """The archive's room: earth-deep rumble, slow moving air high in the vault, and the faint drone of something
    very large still running. No events; the settle one-shots supply those."""
    n = sec + fade
    tt = t(n)
    rumble = norm(filt(noise(n), "lowpass", 42, 4)) * (0.8 + 0.2 * np.sin(2 * np.pi * tt / 9.0))
    gust = filt(np.abs(filt(noise(n), "lowpass", 0.15, 2)), "lowpass", 0.1, 1)
    air = norm(filt(noise(n), "bandpass", [140, 650])) * (0.25 + norm(gust))
    drone = sum(a * np.sin(2 * np.pi * f * tt + rng.uniform(0, 6.28)) for f, a in [(36.5, 1), (54.8, .5), (73.1, .25)])
    return fold(0.9 * rumble + 0.3 * air + 0.12 * norm(drone), fade)


def _knock(depth):
    tk = t(0.5)
    thud = norm(filt(rng.standard_normal(len(tk)), "lowpass", 160 * depth, 4)) * np.exp(-tk / 0.05)
    ring = sum(a * np.sin(2 * np.pi * f * depth * tk + rng.uniform(0, 6.28)) * np.exp(-tk / d)
               for f, d, a in [(47, .25, 1), (83, .18, .6), (131, .1, .35), (219, .05, .2)])
    return thud + 0.5 * norm(ring)


def _groan():
    tg = t(1.6)
    env = np.sin(np.pi * np.clip(tg / 1.6, 0, 1)) ** 2
    bend = 68 - 14 * tg / 1.6 + 2.5 * filt(rng.standard_normal(len(tg)), "lowpass", 3)
    phase = 2 * np.pi * np.cumsum(bend) / SR
    tone = sum(np.sin(k * phase) / k for k in range(1, 5))
    grit = filt(rng.standard_normal(len(tg)), "bandpass", [90, 420])
    return (0.6 * norm(tone) + 0.4 * norm(grit)) * env


def _tick():
    tc = t(0.06)
    return norm(filt(rng.standard_normal(len(tc)), "bandpass", [1500, 5000])) * np.exp(-tc / 0.004)


def settles():
    """Far-off structure settling, heard through the hall: two knocks, a groan of metal under load, a tick."""
    return [hall(_knock(1.0), rt=7.0, lp=1100, dry=0.25),
            hall(_groan(), rt=6.5, lp=1300, dry=0.3),
            hall(_knock(0.8), rt=7.5, lp=900, dry=0.2),
            hall(_tick(), rt=5.5, lp=2500, dry=0.15, tail_sec=4.0)]


def lift_run(sec=4.0, fade=0.8):
    """An express car in a 256 m shaft: wind roar with turbulence, a low structural rumble and the cable singing.
    SovereignLift bends the pitch with the car's speed (0.47 to 0.81)."""
    n = sec + fade
    tt = t(n)
    flutter = 0.6 + 0.4 * norm(filt(noise(n), "lowpass", 9))
    roar = norm(filt(noise(n), "bandpass", [70, 2600])) * flutter
    rumble = norm(filt(noise(n), "lowpass", 60, 4))
    jitter = 1 + 0.004 * norm(filt(noise(n), "lowpass", 2))
    cable = sum(a * np.sin(2 * np.pi * f * np.cumsum(jitter) / SR) for f, a in [(415, 1), (622, .5), (931, .2)])
    return fold(0.8 * roar + 0.6 * rumble + 0.05 * norm(cable), fade)


def lift_clack():
    """One rail joint passing under the car's guide shoes: two quick metal knocks."""
    tc = t(0.18)
    one = norm(filt(rng.standard_normal(len(tc)), "highpass", 900)) * np.exp(-tc / 0.003)
    one += 0.6 * norm(sum(np.sin(2 * np.pi * f * tc) * np.exp(-tc / 0.02) for f in [310, 520, 870]))
    second = np.concatenate([np.zeros(int(0.028 * SR)), 0.7 * one])[:len(tc)]
    return fade_out(one + second, 0.05)


def lift_gate():
    """The car's gates: a geared motor drives them across, then a heavy latch seats. Played at pitch 0.69."""
    tt = t(1.25)
    run = np.clip(tt / 0.15, 0, 1) * np.clip((1.0 - tt) / 0.1, 0, 1)
    motor = norm(filt(noise(1.25), "bandpass", [180, 700])) * (0.7 + 0.3 * np.sin(2 * np.pi * 31 * tt)) * run
    slide = norm(filt(noise(1.25), "lowpass", 220, 4)) * run
    x = 0.25 * motor + 0.35 * slide
    tk = t(0.25)
    seat = norm(filt(rng.standard_normal(len(tk)), "lowpass", 180, 4)) * np.exp(-tk / 0.035)
    seat += 0.4 * norm(sum(np.sin(2 * np.pi * f * tk) * np.exp(-tk / d) for f, d in [(72, .12), (118, .08), (187, .05)]))
    seat += 0.3 * norm(filt(rng.standard_normal(len(tk)), "highpass", 2500)) * np.exp(-tk / 0.003)
    s = int(1.02 * SR)
    x = np.concatenate([x, np.zeros(len(tk))])
    x[s:s + len(tk)] += seat
    return at_pitch(hall(x, rt=1.4, lp=2200, dry=0.7), 0.69)


def sovereign_scan(sec=3.0, fade=0.5):
    """The red scanner's beam: a deep electrical thrum with a fast tremor and fizz along the beam's edge.
    ArchiveSound follows the beam: brightness sets the level, the sweep sets the pan."""
    n = sec + fade
    tt = t(n)
    f0 = lock(55, sec)
    thrum = sum(np.sin(2 * np.pi * f0 * k * tt) / k for k in range(1, 9))
    thrum = filt(thrum, "lowpass", 700) * (0.75 + 0.25 * np.sin(2 * np.pi * lock(7.5, sec) * tt))
    fizz = filt(noise(n), "bandpass", [2200, 6500]) * (rng.random(len(tt)) < 0.08)
    return fold(norm(thrum) + 0.12 * norm(fizz), fade)


def sovereign_lock():
    """The eye stops and turns toward BX-77: a servo clunk and a deep resonance falling away. Played at pitch 0.52."""
    tt = t(2.2)
    sweep = 150 * np.exp(-tt / 0.6) + 42
    phase = 2 * np.pi * np.cumsum(sweep) / SR
    body = sum(np.sin(k * phase) / k ** 1.3 for k in range(1, 6)) * np.exp(-tt / 0.7) * np.clip(tt / 0.02, 0, 1)
    tk = t(0.3)
    clunk = norm(filt(rng.standard_normal(len(tk)), "lowpass", 260, 4)) * np.exp(-tk / 0.04)
    clunk += 0.3 * norm(filt(rng.standard_normal(len(tk)), "highpass", 2000)) * np.exp(-tk / 0.004)
    x = 0.8 * norm(filt(body, "lowpass", 900))
    x[:len(tk)] += clunk
    return at_pitch(hall(x, rt=5.0, lp=1200, dry=0.5), 0.52)
