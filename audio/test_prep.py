"""Checks for the prepared Foundry audio assets (plan Task 1) and the route recording (Task 5).

usage: python -I test_prep.py <Resources/Audio dir>
       python -I test_prep.py --route <recording.wav>   (reads the marks from recording.json)
Exits non-zero with a list of failures.
"""
import glob, os, subprocess, sys
import numpy as np

SR = 48000
PULSE = 2 * np.pi / 2.5
REQUIRED = ["draw/draw", "draw/stow", "scan_on", "scan_off", "scan_flow", "scan_break", "poll_ping", "poll_listen", "lamp_crackle", "motor_stall", "reactor", "relay_body", "relay_boom", "rain_open", "rain_sheltered",
            "keep", "steam", "lamp", "terminal", "echo_lamp",
            "archive_air", "lift_run", "lift_clack", "lift_gate", "sovereign_scan", "sovereign_lock"]
BEDS = ["rain_open", "rain_sheltered", "keep", "steam", "archive_air"]
LOOPS = ["archive_air", "lift_run", "sovereign_scan", "scan_flow", "reactor", "relay_body", "lamp", "terminal", "rain_open", "rain_sheltered", "keep", "steam"]


def load(path):
    """Decode any clip (wav or ogg) at its own channel count, 48 kHz. Up- or downmixing would shift levels."""
    ch = int(subprocess.run(["ffprobe", "-v", "error", "-select_streams", "a:0", "-show_entries", "stream=channels",
                             "-of", "csv=p=0", path], capture_output=True, text=True, check=True).stdout.strip())
    raw = subprocess.run(["ffmpeg", "-loglevel", "error", "-i", path, "-f", "f32le", "-ar", str(SR), "-"],
                         capture_output=True, check=True).stdout
    return np.frombuffer(raw, np.float32).reshape(-1, ch)


def find(root, name):
    hits = [p for p in glob.glob(os.path.join(root, name + ".*")) if not p.endswith(".meta")]
    return hits[0] if hits else None


def check_assets(root):
    fails = []
    for name in REQUIRED:
        if not find(root, name):
            fails.append(f"missing {name}")
    foot = [p for p in glob.glob(os.path.join(root, "foot", "foot_*")) if not p.endswith(".meta")]
    for p in foot:
        if len(load(p)) > 2.0 * SR + 1:
            fails.append(f"{os.path.relpath(p, root)} longer than 2 s; tails overlap at running pace")
    armour = [p for p in glob.glob(os.path.join(root, "armour", "armour_*")) if not p.endswith(".meta")]
    pipes = [p for p in glob.glob(os.path.join(root, "pipes", "pipe_*")) if not p.endswith(".meta")]
    if len(foot) < 14:
        fails.append(f"only {len(foot)} footfall clips, need >= 14")
    if len(armour) != 12:
        fails.append(f"{len(armour)} armour clips, need 12")
    if len(pipes) < 3:
        fails.append(f"only {len(pipes)} pipe ticks, need >= 3")
    for p in foot + armour:
        peak = 20 * np.log10(np.abs(load(p)).max() + 1e-12)
        if abs(peak + 3.0) > 0.2:
            fails.append(f"{os.path.relpath(p, root)} peaks at {peak:.2f} dBFS, want -3.0 +/- 0.2")
    rms = {}
    for name in BEDS:
        p = find(root, name)
        if p:
            x = load(p)
            rms[name] = 20 * np.log10(np.sqrt((x ** 2).mean()) + 1e-12)
    if rms and max(rms.values()) - min(rms.values()) > 1.0:
        fails.append(f"bed RMS spread {rms} exceeds 1 dB")
    for name in LOOPS:
        p = find(root, name)
        if not p:
            continue
        m = load(p).mean(1)
        # The wrap step must look like the signal's own local motion at both edges, not a jump.
        seam = abs(m[0] - m[-1])
        step = max(np.abs(np.diff(m)).mean(), abs(m[1] - m[0]), abs(m[-1] - m[-2]))
        if seam > 3 * step:
            fails.append(f"{name} loop seam {seam:.4f} > 3x local step {step:.4f}")
    for name in ["reactor", "relay_body"]:
        p = find(root, name)
        if p:
            n = len(load(p))
            if n != round(PULSE * SR):
                fails.append(f"{name} is {n} samples, want {round(PULSE * SR)}")
    settle = [p for p in glob.glob(os.path.join(root, "archive", "settle_*")) if not p.endswith(".meta")]
    if len(settle) < 3:
        fails.append(f"only {len(settle)} archive settle sounds, need >= 3")
    # One-shots heard in the archive: nothing may read as a beep or end on a cut tail.
    # Judge each as heard: Unity plays lift_gate and sovereign_lock slowed to a fixed pitch.
    heard_at = {"lift_gate": 0.69, "sovereign_lock": 0.52}
    for name in ["echo_lamp", "lift_gate", "sovereign_lock"] + [os.path.relpath(p, root)[:-4] for p in settle]:
        p = find(root, name)
        if p:
            x = load(p).mean(1)
            pitch = heard_at.get(name, 1.0)
            x = np.interp(np.arange(0, len(x) - 1, pitch), np.arange(len(x)), x)
            fails += strike_fails(x, name)
    return fails


def strike_fails(x, name):
    """The Sovereign's gallery lamps strike: no single tone in the beep range may carry the sound (the old
    ping held 90 % of its energy within 25 Hz of 1.32 kHz, which read as a toy beep), and the hall tail must
    die out before the clip ends."""
    fails = []
    spec = np.abs(np.fft.rfft(x)) ** 2
    hz = np.fft.rfftfreq(len(x), 1 / SR)
    peak = hz[hz > 300][spec[hz > 300].argmax()]
    share = spec[np.abs(hz - peak) <= 25].sum() / spec.sum()
    if share > 0.15:
        fails.append(f"{name}: {100 * share:.0f} % of its energy within 25 Hz of {peak:.0f} Hz; it reads as a beep")
    tail = 20 * np.log10(np.abs(x[-int(0.05 * SR):]).max() / np.abs(x).max() + 1e-12)
    if tail > -45:
        fails.append(f"{name}: last 50 ms at {tail:.0f} dB re peak, want <= -45 (cut tail)")
    return fails


def check_route(path):
    """The route recording against the marks AudioCheck writes beside it (seconds into the recording)."""
    import json
    marks = json.load(open(os.path.splitext(path)[0] + ".json"))
    fails = []
    x = load(path).mean(1)
    dur = len(x) / SR
    if abs(dur - marks["end"]) > 0.1 * marks["end"]:
        fails.append(f"recording {dur:.1f}s vs route {marks['end']:.1f}s")
    if np.abs(x).max() >= 0.999:
        fails.append("recording reaches full scale")
    seg = lambda a, b: x[int(a * SR):int(b * SR)]
    rms = lambda v: 20 * np.log10(np.sqrt((v ** 2).mean()) + 1e-12)
    walk = seg(marks["leftSpawn"], marks["threshold"])
    # The body of a footfall: above the reactor's sub pulse, below the rain's hiss.
    from scipy.signal import butter, sosfilt
    body = sosfilt(butter(4, [90, 2000], "bandpass", fs=SR, output="sos"), walk)
    # Each step should stand out as a beat at the measured step rate: the 10 ms envelope (in dB) of the footfall
    # band has a spectral peak there. Peaks are not counted one by one, because the approved clips ring for
    # about half a second and overlap at the 0.33 s charge pace.
    hop = SR // 100
    env = np.sqrt(np.convolve(body ** 2, np.ones(960) / 960, "same"))[::hop]
    env = 20 * np.log10(env + 1e-9)
    env -= env.mean()
    power = np.abs(np.fft.rfft(env * np.hanning(len(env)))) ** 2
    freq = np.fft.rfftfreq(len(env), 1 / 100)
    f0 = 1 / marks.get("stepInterval", 1)
    beat = (freq > 0.85 * f0) & (freq < 1.15 * f0)
    rest = (freq > 0.5) & (freq < 10) & ~beat
    floor = np.median(power[rest]) if rest.any() else 0
    ratio = power[beat].max() / floor if beat.any() and floor > 0 else 0  # silence has no beat
    if "stepInterval" not in marks or ratio < 4:
        fails.append(f"footfall beat at {f0:.2f} Hz only {ratio:.1f}x the median envelope power, need >= 4")
    if "linked" in marks:
        opening, walking = rms(seg(marks["linked"], marks["linked"] + 1.5)), rms(walk)
        if opening <= walking + 1:
            fails.append(f"opening {opening:.1f} dB not above the walk {walking:.1f} dB")
    else:
        fails.append("route never opened the lock")
    return fails


if __name__ == "__main__":
    if sys.argv[1] == "--route":
        fails = check_route(sys.argv[2])
    else:
        fails = check_assets(sys.argv[1])
    for f in fails:
        print("FAIL", f)
    print("PASS" if not fails else f"{len(fails)} failure(s)")
    sys.exit(1 if fails else 0)
