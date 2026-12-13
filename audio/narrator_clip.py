#!/usr/bin/env python3
"""A narrated helmet clip for reviews and the demo: BX-77's crimson optic sweeps the visor slit and swells
with the narrator's voice. Adapted from the user's vocoder workbench MP4 tool.

  narrator_clip.py                                   all cues from narration.json -> audio/narrator-demo.mp4
  narrator_clip.py --wav a.wav -o a.mp4              any WAV
Needs Pillow, NumPy and ffmpeg (libx264, aac).
"""

import argparse
import json
import math
import subprocess
import tempfile
import wave
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent
HELMET = ROOT / "golden_knight/v7/helmet.png"
VISOR = (0.300, 0.488, 0.400, 0.062)  # normalised x, y, w, h of the dark slit in the v7 helmet
STREAMING = ROOT / "golden_knight/Courtyard/Assets/StreamingAssets"


def read_mono(path):
    with wave.open(str(path), "rb") as w:
        rate, channels = w.getframerate(), w.getnchannels()
        x = np.frombuffer(w.readframes(w.getnframes()), dtype="<i2").astype(np.float32) / 32768
    return rate, (x.reshape(-1, channels).mean(axis=1) if channels > 1 else x)


def join_cues(gap_s=1.2):
    """Every narration stem in cue order, separated by gap_s of silence, as one temporary WAV."""
    cues = json.loads((HERE / "narration.json").read_text())["cues"]
    parts = []
    for name in cues:
        rate, x = read_mono(STREAMING / f"{name}.wav")
        parts += [x, np.zeros(int(rate * gap_s), np.float32)]
    out = Path(tempfile.mkstemp(suffix=".wav")[1])
    with wave.open(str(out), "wb") as w:
        w.setnchannels(1), w.setsampwidth(2), w.setframerate(rate)
        w.writeframes(np.round(np.concatenate(parts) * 32767).astype("<i2").tobytes())
    return out


def envelope(samples, rate, fps, pad):
    frames = int(math.ceil((len(samples) / rate + 2 * pad) * fps))
    env = np.zeros(frames, np.float32)
    step = rate // fps
    for i in range(frames):
        s0 = int(((i / fps) - pad) * rate)
        if 0 <= s0 < len(samples):
            env[i] = float(np.sqrt(np.mean(samples[s0:s0 + step] ** 2)))
    return env


def erase_static_eye(img, box):
    """Paint the helmet's baked-in optic out of the slit so the animated one can replace it."""
    x0, y0, x1, y1 = box
    roi = img[y0:y1, x0:x1].astype(np.float32)
    r, g, b = roi[..., 0], roi[..., 1], roi[..., 2]
    eye = ((r > 42) & (r > np.maximum(g, b) * 1.32)) | ((r > 125) & (g > 75) & (b > 75) & (r >= g) & (r >= b))
    dark = ~eye & (r < 72) & (g < 72) & (b < 78)
    roi[eye] = np.median(roi[dark], axis=0) if dark.any() else (16, 18, 24)
    out = img.copy()
    out[y0:y1, x0:x1] = np.clip(roi, 0, 255).astype(np.uint8)
    return out


def render(wav, out, fps=30, scan_hz=0.75, pad=0.25, size=720):
    rate, samples = read_mono(wav)
    env = envelope(samples, rate, fps, pad)
    rgba = Image.open(HELMET).convert("RGBA").resize((size, size), Image.Resampling.LANCZOS)
    base = Image.new("RGB", rgba.size, (0, 0, 0))
    base.paste(rgba, mask=rgba.split()[3])
    w, h = base.size
    vx, vy, vw, vh = int(w * VISOR[0]), int(h * VISOR[1]), int(w * VISOR[2]), int(h * VISOR[3])
    clean = Image.fromarray(erase_static_eye(np.array(base), (vx, vy, vx + vw, vy + vh))).convert("RGBA")
    slit = Image.new("L", (w, h), 0)
    ImageDraw.Draw(slit).rounded_rectangle((vx + vw * .03, vy + vh * .12, vx + vw * .97, vy + vh * .88),
                                           radius=max(4, int(vh * .25)), fill=255)
    delay = int(pad * 1000)
    cmd = ["ffmpeg", "-v", "error", "-y", "-f", "rawvideo", "-pix_fmt", "rgb24", "-s", f"{w}x{h}", "-r", str(fps),
           "-i", "-", "-i", str(wav), "-af", f"adelay={delay}|{delay},apad=pad_dur={pad}",
           "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "20", "-c:a", "aac", "-b:a", "128k", "-ac", "2",
           "-ar", "48000", "-movflags", "+faststart", "-t", f"{len(env) / fps:.3f}", str(out)]
    proc = subprocess.Popen(cmd, stdin=subprocess.PIPE)
    for i, level in enumerate(env):
        phase = 2 * math.pi * scan_hz * i / fps
        ex, ey = vx + vw * (.5 + .37 * math.sin(phase)), vy + vh * .52
        scale = 1 + min(.28, float(level) * 2.2)  # the optic swells as BX-77 speaks
        rx, ry = max(8, vw * .14 * scale), max(4, vh * .36 * scale)
        glow = Image.new("RGBA", (w, h), (0, 0, 0, 0))
        d = ImageDraw.Draw(glow)
        tx = ex - math.cos(phase) * vw * .11  # afterglow trails the sweep
        d.ellipse((tx - rx * 1.4, ey - ry * .85, tx + rx * 1.4, ey + ry * .85), fill=(239, 30, 30, 115))
        d.ellipse((ex - rx, ey - ry, ex + rx, ey + ry), fill=(255, 45, 35, 225))
        glow = glow.filter(ImageFilter.GaussianBlur(max(3, vh * .18)))
        cx, cy = max(4, vw * .045 * scale), max(2, vh * .14 * scale)
        ImageDraw.Draw(glow).ellipse((ex - cx, ey - cy, ex + cx, ey + cy), fill=(255, 245, 245, 250))
        clipped = Image.new("RGBA", (w, h), (0, 0, 0, 0))
        clipped.paste(glow, (0, 0), slit)
        proc.stdin.write(Image.alpha_composite(clean, clipped).convert("RGB").tobytes())
    proc.stdin.close()
    if proc.wait():
        raise RuntimeError("ffmpeg failed")
    print(f"Wrote {out}")


if __name__ == "__main__":
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--wav", help="narration WAV (default: every cue in narration.json)")
    ap.add_argument("-o", "--out", default=str(HERE / "narrator-demo.mp4"))
    args = ap.parse_args()
    wav = Path(args.wav) if args.wav else join_cues()
    try:
        render(wav, Path(args.out))
    finally:
        if not args.wav:
            wav.unlink()
