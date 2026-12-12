"""Checks for the prepared Foundry audio assets (plan Task 1) and the route recording (Task 5).

usage: python -I test_prep.py <Resources/Audio dir>
       python -I test_prep.py --route <recording.wav> <route game seconds>
Exits non-zero with a list of failures.
"""
import glob, os, subprocess, sys
import numpy as np

SR = 48000
PULSE = 2 * np.pi / 2.5
REQUIRED = ["draw/draw", "draw/stow", "reactor", "relay_body", "relay_boom", "rain_open", "rain_sheltered",
            "keep", "steam", "lamp", "terminal"]
BEDS = ["rain_open", "rain_sheltered", "keep", "steam"]
LOOPS = ["reactor", "relay_body", "lamp", "terminal", "rain_open", "rain_sheltered", "keep", "steam"]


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
    return fails


def check_route(path, game_seconds):
    fails = []
    x = load(path).mean(1)
    dur = len(x) / SR
    if abs(dur - game_seconds) > 0.1 * game_seconds:
        fails.append(f"recording {dur:.1f}s vs route {game_seconds:.1f}s")
    win = SR // 2
    rms = np.sqrt(np.convolve(x ** 2, np.ones(win) / win, "valid")[::win])
    n = len(rms)
    if n >= 10:
        spawn, hall = rms[: n // 6].mean(), rms[n // 3: n // 2].mean()
        if hall <= spawn:
            fails.append(f"hall stretch RMS {hall:.4f} not above spawn {spawn:.4f}")
    # onsets in the forward walk: the second sixth of the route
    seg = x[len(x) // 6: len(x) // 3]
    env = np.convolve(np.abs(seg), np.ones(480) / 480, "same")
    peaks = [i for i in range(1, len(env) - 1, 240) if env[i] > 3 * np.median(env)]
    onsets = 1 + sum(1 for a, b in zip(peaks, peaks[1:]) if b - a > SR * 0.25)
    if onsets < 6:
        fails.append(f"only {onsets} onsets in the forward walk, need >= 6")
    return fails


if __name__ == "__main__":
    if sys.argv[1] == "--route":
        fails = check_route(sys.argv[2], float(sys.argv[3]))
    else:
        fails = check_assets(sys.argv[1])
    for f in fails:
        print("FAIL", f)
    print("PASS" if not fails else f"{len(fails)} failure(s)")
    sys.exit(1 if fails else 0)
