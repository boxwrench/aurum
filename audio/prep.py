"""Turn the approved picks in audio/source into game-ready clips under Resources/Audio.

usage: python -I prep.py <audio/source dir> <Assets/Resources/Audio dir>
Re-running replaces the generated clips. Source picks and seeds are listed in audio/NOTICE.
"""
import glob, os, subprocess, sys
import numpy as np
from scipy.io import wavfile

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import electrical as el
import archive as ar

SR = 48000
BED_RMS_DB = -26.0


def load(path):
    raw = subprocess.run(["ffmpeg", "-loglevel", "error", "-i", path, "-f", "f32le", "-ac", "2", "-ar", str(SR), "-"],
                         capture_output=True, check=True).stdout
    return np.frombuffer(raw, np.float32).reshape(-1, 2).astype(np.float64)


def mono(x):
    return x.mean(1) if x.ndim == 2 else x


def trim_lead(x, floor_db=-50):
    m = np.abs(mono(x))
    above = np.nonzero(m > 10 ** (floor_db / 20))[0]
    return x[max(0, above[0] - SR // 200):] if len(above) else x


def fade_out(x, sec=0.05):
    n = min(len(x), int(sec * SR))
    w = np.linspace(1, 0, n)
    x = x.copy()
    x[-n:] *= w[:, None] if x.ndim == 2 else w
    return x


def tail_to(x, sec=2.0, fade=0.8):
    """Cap a one-shot at sec, fading over its last fade seconds. Running steps fall 0.33 s apart."""
    n = int(sec * SR)
    if len(x) <= n:
        return x
    x = x[:n].copy()
    f = int(fade * SR)
    x[-f:] *= np.linspace(1, 0, f) ** 2
    return x


def peak_to(x, db):
    return x * (10 ** (db / 20) / max(np.abs(x).max(), 1e-12))


def rms_to(x, db):
    return x * (10 ** (db / 20) / max(np.sqrt((x ** 2).mean()), 1e-12))


def loop_crossfade(x, sec=2.0):
    f = int(sec * SR)
    w = np.linspace(0, np.pi / 2, f)
    if x.ndim == 2:
        w = w[:, None]
    return np.concatenate([x[-f:] * np.cos(w) + x[:f] * np.sin(w), x[f:-f]])


def onsets(x, min_gap=0.5):
    """Sample indices where a 10 ms envelope jumps above 4x its median, at least min_gap apart."""
    m = np.abs(mono(x))
    win = SR // 100
    env = np.convolve(m, np.ones(win) / win, "same")
    thr = 4 * np.median(env)
    out, last = [], -10 * SR
    rising = np.nonzero((env[1:] > thr) & (env[:-1] <= thr))[0]
    for i in rising:
        if i - last >= min_gap * SR:
            out.append(i)
            last = i
    return out


def slices(x, max_sec, min_next=0.6, min_gap=0.5):
    """Cut a take into single events; keep only events with a clear gap before the next one."""
    on = onsets(x, min_gap)
    out = []
    for a, b in zip(on, on[1:] + [len(x)]):
        if (b - a) / SR < min_next:
            continue
        start = max(0, a - SR // 50)
        out.append(fade_out(x[start:min(b - SR // 50, start + int(max_sec * SR))], 0.08))
    return out


def write(out_dir, name, x, wav=False):
    """One-shots under 3 s (and any wav=True clip) as 16-bit WAV, everything else as Vorbis q6."""
    path = os.path.join(out_dir, name)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    x = np.clip(x, -1, 1)
    if wav or len(x) / SR < 3:
        wavfile.write(path + ".wav", SR, (x * 32767).astype(np.int16))
    else:
        tmp = path + ".tmp.wav"
        wavfile.write(tmp, SR, (x * 32767).astype(np.int16))
        subprocess.run(["ffmpeg", "-loglevel", "error", "-y", "-i", tmp, "-c:a", "libvorbis", "-q:a", "6", "-serial_offset", "77", "-fflags", "+bitexact", path + ".ogg"], check=True)
        os.remove(tmp)


def main(src, out):
    # Replace audio files only. Unity .meta files stay, so asset GUIDs are stable across re-runs.
    for f in glob.glob(os.path.join(out, "**", "*.wav"), recursive=True) + glob.glob(os.path.join(out, "**", "*.ogg"), recursive=True):
        os.remove(f)
    S = lambda pattern: sorted(glob.glob(os.path.join(src, pattern)))

    # Footfalls: every metal and echo take, then single steps mined from the two march takes.
    feet = [mono(trim_lead(load(p))) for p in S("footfall_metal_*") + S("footfall_echo_*")]
    for p in S("march_*"):
        feet += [mono(s) for s in slices(load(p), 2.5)]
    for i, x in enumerate(feet):
        write(out, f"foot/foot_{i:02d}", peak_to(tail_to(fade_out(x, 0.1)), -3.0), wav=True)
    armour = [mono(trim_lead(load(p))) for p in S("armour_dense_*") + S("armour_creak_*")]
    for i, x in enumerate(armour):
        write(out, f"armour/armour_{i:02d}", peak_to(fade_out(x, 0.1), -3.0), wav=True)
    write(out, "draw/draw", peak_to(mono(trim_lead(load(S("draw_switch_*")[0]))), -3.0))
    write(out, "draw/stow", peak_to(mono(trim_lead(load(S("draw_grind_*")[0]))), -3.0))
    for i, x in enumerate(slices(load(S("pipe_ticks_*")[0]), 1.5, min_next=0.3, min_gap=0.25)):
        write(out, f"pipes/pipe_{i:02d}", peak_to(mono(x), -6.0))
    write(out, "relay_boom", peak_to(mono(trim_lead(load(S("relay_answer_*")[0]))), -3.0))

    # Beds: seamless loops at one shared loudness.
    for name, pattern in [("rain_open", "rain_open_*"), ("rain_sheltered", "rain_steel_*"),
                          ("keep", "keep_ambience_*"), ("steam", "steam_vent_*")]:
        x = loop_crossfade(load(S(pattern)[0]))
        if name == "steam":
            x = mono(x)
        write(out, name, rms_to(x, BED_RMS_DB))

    # The stalled motor in the courtyard: an SA3 take, one-shot.
    write(out, "motor_stall", peak_to(mono(trim_lead(load(S("motor_stall_*")[0]))), -3.0))

    # Electrical: hand synthesis, already loop-locked.
    write(out, "reactor", peak_to(el.reactor(), -3.0))
    write(out, "relay_body", peak_to(el.relay_body(), -3.0))
    write(out, "lamp", peak_to(el.lamp(), -6.0))
    write(out, "terminal", peak_to(el.terminal(), -6.0))
    write(out, "poll_ping", peak_to(el.poll_ping(), -6.0))
    write(out, "poll_listen", peak_to(el.poll_listen(), -20.0))
    write(out, "lamp_crackle", peak_to(el.lamp_crackle(), -6.0))
    write(out, "scan_on", peak_to(el.scan_on(), -8.0))
    write(out, "scan_off", peak_to(el.scan_off(), -8.0))
    write(out, "scan_flow", peak_to(el.scan_flow(), -12.0), wav=True)
    write(out, "scan_break", peak_to(el.scan_break(), -8.0))
    write(out, "echo_lamp", peak_to(el.echo_lamp(), -6.0))

    # The Sovereign archive and its express lift: hand synthesis on its own random stream (archive.py).
    write(out, "archive_air", rms_to(ar.archive_air(), BED_RMS_DB))
    for i, x in enumerate(ar.settles()):
        write(out, f"archive/settle_{i:02d}", peak_to(x, -6.0))
    write(out, "lift_run", peak_to(ar.lift_run(), -6.0), wav=True)
    write(out, "lift_clack", peak_to(ar.lift_clack(), -6.0))
    write(out, "lift_gate", peak_to(ar.lift_gate(), -3.0))
    write(out, "sovereign_scan", peak_to(ar.sovereign_scan(), -6.0), wav=True)
    write(out, "sovereign_lock", peak_to(ar.sovereign_lock(), -3.0))


if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2])
