"""Throwaway spike: hand-synthesised candidates for the Foundry soundscape.

Every sound is built from physics-flavoured layers (sub thump, modal metal ring,
filtered noise) so it can be compared with the Stable Audio 3 candidates by ear.
Dry files are what Unity would play; *_hall previews add the synthetic hall reverb.

usage: python synth.py <out_dir>
"""
import sys, os
import numpy as np
from scipy.io import wavfile
from scipy.signal import butter, sosfilt, fftconvolve

SR = 48000
PULSE = 2 * np.pi / 2.5          # RelaySignal pulses with cos(2.5 t): 2.513 s period
rng = np.random.default_rng(77)  # BX-77


def lock(f):
    """Nearest frequency with a whole number of cycles per relay period, so loops never click."""
    return round(f * PULSE) / PULSE


def t(sec):
    return np.arange(int(sec * SR)) / SR


def filt(x, kind, f, order=4):
    return sosfilt(butter(order, f, btype=kind, fs=SR, output="sos"), x)


def modal(freqs, decays, amps, sec, detune=1.0):
    tt = t(sec)
    out = np.zeros_like(tt)
    for f, d, a in zip(freqs, decays, amps):
        out += a * np.sin(2 * np.pi * f * detune * tt + rng.uniform(0, 6.28)) * np.exp(-tt / d)
    return out


def place(dst, src, at):
    i = int(at * SR)
    n = min(len(src), len(dst) - i)
    if n > 0:
        dst[i:i + n] += src[:n]


def norm(x, peak=0.9):
    m = np.max(np.abs(x))
    return x * (peak / m) if m > 0 else x


def loop_crossfade(x, fade_sec):
    """Make a seamless loop: fold the tail over the head with an equal-power fade."""
    f = int(fade_sec * SR)
    head, body, tail = x[:f], x[f:-f], x[-f:]
    w = np.linspace(0, np.pi / 2, f)
    return np.concatenate([tail * np.cos(w) + head * np.sin(w), body])


def wrap(x):
    """Fold a 3-period render into one period: the steady state of a pulse that repeats forever.
    Tones are locked to whole cycles, so the folded tile loops without a click."""
    n = int(PULSE * SR)
    out = np.zeros(n)
    for k in range(0, len(x), n):
        seg = x[k:k + n]
        out[:len(seg)] += seg
    return out


def stereo(x, width=0.0):
    if x.ndim == 2:
        return x
    if width <= 0:
        return np.stack([x, x], 1)
    d = int(0.011 * SR)
    side = filt(np.concatenate([np.zeros(d), x])[:len(x)], "highpass", 300)
    return np.stack([x + width * side, x - width * side], 1)


def save(path, x, peak=0.9):
    x = stereo(x)
    x = norm(x, peak)
    wavfile.write(path, SR, (x * 32767).astype(np.int16))


# --- the space ----------------------------------------------------------------

def hall_ir(rt60=4.8, sec=6.0):
    """Huge stone/steel hall: sparse early reflections, dense dark tail."""
    tt = t(sec)
    ir = np.zeros((len(tt), 2))
    for ch in range(2):
        tail = rng.standard_normal(len(tt)) * np.exp(-6.91 * tt / rt60)
        tail = filt(tail, "lowpass", 3800) + 0.4 * filt(tail, "lowpass", 900)
        tail *= np.clip(tt / 0.06, 0, 1)            # pre-delay into the tail
        for _ in range(14):                          # far walls, pillars
            at = rng.uniform(0.018, 0.16)
            place(tail, np.array([rng.uniform(.3, .8) * rng.choice([-1, 1])]), at)
        ir[:, ch] = tail
    ir[0, :] = 0
    return ir / np.max(np.abs(ir))


IR = None


def hall(x, wet=0.55):
    x = stereo(x)
    out = np.zeros((len(x) + len(IR) - 1, 2))
    for ch in range(2):
        out[:, ch] = fftconvolve(x[:, ch], IR[:, ch])
    out = norm(out, 1.0) * wet
    out[:len(x)] += x / max(np.max(np.abs(x)), 1e-9) * (1 - wet)
    return out


# --- Boxwrench -------------------------------------------------------------------

def footfall(seed_detune=1.0, splash=1.0, run=False):
    sec = 2.2
    tt = t(sec)
    # Sub thump: a tonne of brass arriving. Pitch falls as the plate absorbs it.
    f = 64 * seed_detune * np.exp(-tt / 0.09) + 34
    thump = np.sin(2 * np.pi * np.cumsum(f) / SR) * np.exp(-tt / (0.16 if run else 0.22))
    # Body: the deck plate flexing.
    body = filt(rng.standard_normal(len(tt)), "lowpass", 260) * np.exp(-tt / 0.05)
    # Steel ring: inharmonic plate modes, low in the mix, long decay.
    ring = modal([212, 517, 893, 1361, 1934, 2611], [0.9, 0.6, 0.45, 0.3, 0.2, 0.12],
                 [0.10, 0.07, 0.05, 0.035, 0.02, 0.012], sec, seed_detune)
    # Splash: standing water on the plating.
    sp = filt(rng.standard_normal(len(tt)), "bandpass", [900, 6500], 2)
    sp *= np.exp(-tt / 0.07) * np.clip(tt / 0.004, 0, 1) * 0.22 * splash
    # Armour answering the impact a beat later: small clanks.
    clank = np.zeros_like(tt)
    for at in rng.uniform(0.035, 0.14, 3 if run else 2):
        place(clank, modal([1810, 2730, 4120], [0.05, 0.035, 0.02], [0.05, 0.035, 0.02], 0.25,
                           rng.uniform(0.95, 1.06)), at)
    tail = np.clip((sec - tt) / 0.6, 0, 1) ** 2                # let the ring die, no cut
    return (thump * 0.8 + body * 1.1 + ring * 2.2 + sp * 1.5 + clank * 1.4) * tail


def armour_shift():
    sec = 1.2
    tt = t(sec)
    scrape = filt(rng.standard_normal(len(tt)), "bandpass", [1400, 5200], 2)
    scrape *= np.sin(np.pi * np.clip(tt / 0.45, 0, 1)) ** 2 * 0.12
    out = scrape
    for at in (0.08, 0.38):
        place(out, modal([930, 1520, 2380], [0.12, 0.08, 0.05], [0.12, 0.08, 0.05], 0.8,
                         rng.uniform(.95, 1.05)), at)
    place(out, 0.5 * np.sin(2 * np.pi * 48 * t(0.4)) * np.exp(-t(0.4) / 0.08), 0.38)
    return out


def draw_grind():
    sec = 3.0
    tt = t(sec)
    motor = np.sin(2 * np.pi * np.cumsum(55 + 12 * tt / sec) / SR)
    motor += 0.4 * np.sin(2 * np.pi * np.cumsum(110 + 24 * tt / sec) / SR)
    teeth = filt(rng.standard_normal(len(tt)), "bandpass", [600, 2400], 2)
    teeth *= 0.5 + 0.5 * np.sign(np.sin(2 * np.pi * 19 * tt))   # ratchet
    env = np.clip(tt / 0.3, 0, 1) * np.clip((sec - tt) / 0.5, 0, 1)
    out = (motor * 0.5 + teeth * 0.18) * env
    place(out, footfall(0.8, 0.0) * 0.6, sec - 0.45)            # locks home
    return out


# --- the reactor and the relay -----------------------------------------------------

def reactor_pulse():
    """Hex-Lock: one slow sub pulse per relay period, felt more than heard."""
    sec = 3 * PULSE
    tt = t(sec)
    env = np.clip(tt / 0.12, 0, 1) * np.exp(-tt / 0.75)
    sub = np.sin(2 * np.pi * lock(41) * tt) + 0.35 * np.sin(2 * np.pi * lock(82) * tt)
    breath = filt(rng.standard_normal(len(tt)), "lowpass", 140) * 0.25
    hum = 0.12 * np.sin(2 * np.pi * lock(123) * tt)                   # always on, very low
    return wrap((sub + breath) * env) + hum[:int(PULSE * SR)]


def relay_answer():
    """The relay answers half a period later: deeper, larger, a structure ringing."""
    sec = 3 * PULSE
    tt = t(sec)
    env = np.clip(tt / 0.25, 0, 1) * np.exp(-tt / 1.1)
    sub = np.sin(2 * np.pi * lock(30.8) * tt) + 0.6 * np.sin(2 * np.pi * lock(46.2) * tt)
    bloom = modal([118, 183, 262, 341, 517], [1.6, 1.3, 1.0, 0.8, 0.5],
                  [0.22, 0.16, 0.12, 0.08, 0.05], sec)
    carrier = 0.05 * np.sin(2 * np.pi * lock(1975) * tt) * env       # thin crimson line
    out = sub * env + bloom * np.clip(tt / 0.25, 0, 1) + carrier
    return np.roll(wrap(out), int(PULSE * SR) // 2)


# --- the keep ------------------------------------------------------------------

def lamp_buzz(sec=4.0):
    tt = t(sec)                                                 # 100 Hz: whole cycles in 4 s
    out = sum(a * np.sin(2 * np.pi * 100 * k * tt) for k, a in [(1, .5), (2, .3), (3, .18), (5, .08), (7, .05)])
    crackle = (rng.random(len(tt)) < 0.0008) * rng.standard_normal(len(tt))
    return out * 0.3 + filt(crackle, "highpass", 2000) * 0.4


def steam_vent(sec=14.0):
    tt = t(sec + 2)
    hiss = filt(rng.standard_normal(len(tt)), "bandpass", [700, 7000], 2)
    breath = 0.35 + 0.65 * np.clip(np.sin(2 * np.pi * tt / 7.0), 0, 1) ** 1.5
    rumble = filt(rng.standard_normal(len(tt)), "lowpass", 120) * 0.5
    return loop_crossfade((hiss * 0.5 + rumble) * breath, 2.0)


def pipe_tick():
    f = rng.uniform(1700, 3400)
    return modal([f, f * 2.76, f * 5.4], [0.09, 0.05, 0.03], [0.3, 0.12, 0.06], 0.4)


def rain_near(sec=10.0):
    tt = t(sec + 2)
    out = filt(rng.standard_normal(len(tt)), "bandpass", [1500, 11000], 2) * 0.18
    drops = int(sec * 420)
    for _ in range(drops):                                      # drops on steel
        f = rng.uniform(2200, 7800)
        d = modal([f, f * 2.3], [0.012, 0.007], [rng.uniform(.04, .16), .03], 0.05)
        place(out, d, rng.uniform(0, sec + 1.9))
    for _ in range(int(sec * 6)):                               # fat drips off ledges
        place(out, modal([rng.uniform(380, 900)], [0.03], [0.35], 0.12), rng.uniform(0, sec + 1.9))
    return loop_crossfade(out, 2.0)


def rain_far(sec=10.0):
    tt = t(sec + 2)
    roar = filt(rng.standard_normal(len(tt)), "lowpass", 1400) + 0.5 * filt(rng.standard_normal(len(tt)), "lowpass", 300)
    swell = 0.8 + 0.2 * np.sin(2 * np.pi * tt / 11.0)
    return loop_crossfade(roar * swell, 2.0)


# --- a 24 s walk to the relay, for listening ------------------------------------------

def scene(feet):
    sec = 24.0
    n = int(sec * SR)
    mix = np.zeros((n, 2))
    far = np.tile(rain_far(), (4, 1))[:n] if rain_far().ndim == 2 else np.tile(rain_far(), 4)[:n]
    near = np.tile(rain_near(), 4)[:n]
    mix += stereo(far, 0.6) * 0.30 + stereo(near, 0.8) * 0.22
    # Measured march: one footfall every 0.92 s, left and right slightly apart.
    dry = np.zeros(n)
    at, k = 1.0, 0
    while at < sec - 2.5:
        place(dry, feet[k % len(feet)] * 0.9, at)
        if k % 5 == 2:
            place(dry, armour_shift() * 0.6, at + 0.3)
        at += 0.92 + rng.uniform(-0.02, 0.02)
        k += 1
    for _ in range(9):
        place(dry, pipe_tick() * 0.25, rng.uniform(0, sec - 1))
    walk = hall(dry, 0.45)[:n]
    mix += walk * 0.95
    # Reactor always; the relay fades in as the knight closes on it, then falls in step.
    tt = np.arange(n) / SR
    rp = np.tile(reactor_pulse(), int(sec / PULSE) + 2)[:n]
    ra = np.tile(relay_answer(), int(sec / PULSE) + 2)[:n]
    approach = np.clip((tt - 6) / 14, 0, 1) ** 1.6
    mix += stereo(rp * 0.55) + hall(ra * approach * 0.9, 0.6)[:n]
    mix += stereo(np.tile(lamp_buzz(), 7)[:n] * 0.04 * (1 - approach * 0.6), 0.3)
    fade = np.clip(tt / 1.5, 0, 1) * np.clip((sec - tt) / 2.0, 0, 1)
    return mix * fade[:, None]


def main(out):
    global IR
    os.makedirs(out, exist_ok=True)
    IR = hall_ir()
    feet = [footfall(d, s) for d, s in [(1.0, 1.0), (0.96, 0.7), (1.04, 1.2), (0.98, 0.9)]]
    for i, f in enumerate(feet, 1):
        save(f"{out}/footfall_{i}.wav", f)
    save(f"{out}/footfall_1_hall.wav", hall(feet[0], 0.45))
    save(f"{out}/footfall_run.wav", footfall(1.02, 1.1, run=True))
    save(f"{out}/armour_shift.wav", armour_shift())
    save(f"{out}/draw_grind_hall.wav", hall(draw_grind(), 0.4))
    save(f"{out}/reactor_pulse_loop.wav", np.tile(reactor_pulse(), 4), 0.8)
    save(f"{out}/relay_answer_hall.wav", hall(np.tile(relay_answer(), 4), 0.6))
    save(f"{out}/lamp_buzz_loop.wav", lamp_buzz(), 0.5)
    save(f"{out}/steam_vent_loop.wav", steam_vent(), 0.6)
    save(f"{out}/rain_near_loop.wav", stereo(rain_near(), 0.8), 0.6)
    save(f"{out}/rain_far_loop.wav", stereo(rain_far(), 0.6), 0.6)
    save(f"{out}/hall_ir.wav", IR, 0.7)
    save(f"{out}/scene_walk_to_relay.wav", scene(feet), 0.85)


if __name__ == "__main__":
    main(sys.argv[1])
