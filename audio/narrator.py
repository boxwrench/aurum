#!/usr/bin/env python3
"""BX-77's narrator voice: Kokoro TTS through a 16-band sawtooth channel vocoder.

Adapted from the user's vocoder workbench (Centurion preset). The voice, timing and vocoder settings live in
narration.json beside this file; '|' inside a line inserts pause_ms of silence.

  narrator.py say "Six echoes. | All of them mine." -o take.wav     audition any line
  narrator.py say "..." --carrier 70 --clarity .35 --dry             try settings, or hear the plain TTS
  narrator.py render                                                  write every cue to StreamingAssets/<name>.wav
  narrator.py render --only send

Runs in the Kokoro environment (/ai/environments/kokoro; see audio/README.md). Output is deterministic:
fixed seed, pinned model revision and a single CPU thread.
"""

import argparse
import hashlib
import json
import re
import wave
from pathlib import Path

import numpy as np
from scipy import signal

HERE = Path(__file__).resolve().parent
CONFIG = HERE / "narration.json"
STREAMING = HERE.parent / "golden_knight/Courtyard/Assets/StreamingAssets"
MODEL = "hexgrad/Kokoro-82M"
REVISION = "f3ff3571791e39611d31c381e3a41a3af07b4987"
TTS_RATE, OUT_RATE = 24000, 48000
BANDS, LOW_HZ, HIGH_HZ = 16, 140.0, 4400.0


def normalize_text(text):
    text = text.replace("%", " percent").replace("&", " and ")
    return re.sub(r"\s+", " ", text).strip()


def vocode(speech, fs, carrier_hz, clarity, detune):
    """16 log-spaced bands from 140 to 4400 Hz. Each band's envelope (rectified, 35 Hz low-pass) shapes the same
    band of a sawtooth carrier. A second saw at carrier × detune (0.7/0.3 mix, as in the workbench's live
    engine) thickens the buzz. High-passed consonants are blended back by `clarity` so words stay crisp."""
    x = speech.astype(np.float64)
    t = np.arange(len(x)) / fs
    carrier = 0.7 * signal.sawtooth(2 * np.pi * carrier_hz * t) + 0.3 * signal.sawtooth(2 * np.pi * carrier_hz * detune * t)
    edges = np.geomspace(LOW_HZ, HIGH_HZ, BANDS + 1)
    envelope = signal.butter(2, 35.0, btype="low", fs=fs, output="sos")
    out = np.zeros_like(x)
    for lo, hi in zip(edges[:-1], edges[1:]):
        band = signal.butter(2, [lo, hi], btype="bandpass", fs=fs, output="sos")
        out += signal.sosfilt(band, carrier) * signal.sosfilt(envelope, np.abs(signal.sosfilt(band, x)))
    out /= np.max(np.abs(out)) + 1e-9
    consonants = signal.sosfilt(signal.butter(3, 2200.0, btype="highpass", fs=fs, output="sos"), x)
    consonants /= np.max(np.abs(consonants)) + 1e-9
    mixed = np.tanh(((1 - clarity) * out + clarity * consonants) * 1.5)
    return mixed / (np.max(np.abs(mixed)) + 1e-9)


def trim(x, threshold_db=-45.0, keep_s=0.03):
    """Drop Kokoro's own lead and tail silence (about 0.3 s each), so pause_ms alone sets the gaps."""
    loud = np.flatnonzero(np.abs(x) > np.max(np.abs(x)) * 10 ** (threshold_db / 20))
    if not len(loud):
        return x
    keep = int(TTS_RATE * keep_s)
    return x[max(0, loud[0] - keep):loud[-1] + keep]


def loudness(x, rate=OUT_RATE, window=0.4):
    """Mean RMS of the 400 ms windows within 20 dB of the loudest, in dBFS: a simple speech level."""
    n = int(rate * window)
    rms = np.array([np.sqrt(np.mean(x[i:i + n] ** 2)) for i in range(0, len(x) - n, n // 4)])
    return 20 * np.log10(np.mean(rms[rms > rms.max() * 0.1]) + 1e-12)


def to_pcm16(x):
    return np.round(np.clip(x, -1, 1) * 32767).astype("<i2")


def write_wav(path, x, rate=OUT_RATE):
    with wave.open(str(path), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(rate)
        w.writeframes(to_pcm16(x).tobytes())


def write_meta(wav):
    """Unity metadata for a StreamingAssets file, with a GUID derived from its name so reruns don't churn it."""
    meta = wav.with_name(wav.name + ".meta")
    if meta.exists():
        return
    guid = hashlib.md5(f"Aurum/StreamingAssets/{wav.name}".encode()).hexdigest()
    meta.write_text(f"fileFormatVersion: 2\nguid: {guid}\nDefaultImporter:\n  externalObjects: {{}}\n"
                    "  userData:\n  assetBundleName:\n  assetBundleVariant:\n")


class Narrator:
    def __init__(self, preset=None):
        import torch
        from kokoro import KModel, KPipeline
        self.torch = torch
        torch.set_num_threads(1)  # thread count changes float summation order; one thread keeps renders identical
        self.preset = {**json.loads(CONFIG.read_text())["preset"], **(preset or {})}
        from huggingface_hub import hf_hub_download
        pinned = lambda name: hf_hub_download(MODEL, name, revision=REVISION)
        model = KModel(repo_id=MODEL, config=pinned("config.json"), model=pinned("kokoro-v1_0.pth"))
        self.pipeline = KPipeline(lang_code="a", repo_id=MODEL, model=model.eval())
        self.voice_pack = pinned(f"voices/{self.preset['voice']}.pt")

    def dry(self, text):
        """Plain TTS at 24 kHz, with pause_ms of silence at each '|'."""
        p = self.preset
        self.torch.manual_seed(p["seed"])
        np.random.seed(p["seed"])
        gap = np.zeros(int(TTS_RATE * p["pause_ms"] / 1000))
        parts = []
        for seg in filter(None, (normalize_text(s) for s in text.split("|"))):
            audio = [a.numpy() if hasattr(a, "numpy") else np.asarray(a) for _, _, a in
                     self.pipeline(seg, voice=self.voice_pack, speed=p["speed"]) if a is not None]
            if audio:
                parts += [trim(np.concatenate(audio)), gap]
        if not parts:
            raise ValueError(f"nothing to say in {text!r}")
        return np.concatenate(parts[:-1])

    def voice(self, text, vocoded=True):
        p = self.preset
        x = self.dry(text)
        if vocoded:
            x = vocode(x, TTS_RATE, p["carrier_hz"], p["clarity"], p["detune"])
        x = signal.resample_poly(x, OUT_RATE // TTS_RATE, 1)
        # Match lines by loudness, not peak: a dense line normalised to the same peak sounds louder.
        x = x * 10 ** ((p["loudness_db"] - loudness(x)) / 20)
        ceiling = 10 ** (p["peak_dbfs"] / 20)
        return x * min(1.0, ceiling / (np.max(np.abs(x)) + 1e-9))

    def stem(self, text):
        """A film stem: lead_s of silence, the vocoded line, a short tail."""
        lead = np.zeros(int(OUT_RATE * self.preset["lead_s"]))
        return np.concatenate([lead, self.voice(text), np.zeros(OUT_RATE // 10)])


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    sub = ap.add_subparsers(dest="cmd", required=True)
    say = sub.add_parser("say", help="render one line to a WAV")
    say.add_argument("text")
    say.add_argument("-o", "--out", default="narrator-take.wav")
    say.add_argument("--dry", action="store_true", help="plain TTS, no vocoder")
    for flag, key, kind in [("--carrier", "carrier_hz", float), ("--clarity", "clarity", float),
                            ("--speed", "speed", float), ("--pause", "pause_ms", int), ("--voice", "voice", str)]:
        say.add_argument(flag, dest=key, type=kind)
    render = sub.add_parser("render", help="write every cue in narration.json to StreamingAssets")
    render.add_argument("--only")
    args = ap.parse_args()

    if args.cmd == "say":
        overrides = {k: v for k, v in vars(args).items() if k in ("carrier_hz", "clarity", "speed", "pause_ms", "voice") and v is not None}
        voice = Narrator(overrides)
        write_wav(args.out, voice.voice(args.text, vocoded=not args.dry))
        print(f"Wrote {args.out}")
        return
    voice = Narrator()
    for name, text in json.loads(CONFIG.read_text())["cues"].items():
        if args.only and name != args.only:
            continue
        path = STREAMING / f"{name}.wav"
        write_wav(path, voice.stem(text))
        write_meta(path)
        print(f"Wrote {path.relative_to(HERE.parent)}")


if __name__ == "__main__":
    main()
