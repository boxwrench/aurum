#!/usr/bin/env python3
"""BX-77's narrator voice: Kokoro TTS through a 16-band sawtooth channel vocoder.

Adapted from the user's vocoder workbench (Centurion preset). The voice, timing and vocoder settings live in
narration.json beside this file; '|' inside a line inserts pause_ms of silence.

  narrator.py say "Six echoes. | All of them mine." -o take.wav     audition any line
  narrator.py say "..." --carrier 70 --clarity .35 --dry             try settings, or hear the plain TTS
  narrator.py render                                                  write every film cue to StreamingAssets/<name>.wav
                                                                      and every message line to Resources/Voice/<name>.wav
  narrator.py render --only send

Runs in the Kokoro environment (see audio/README.md). Output is deterministic:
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
VOICE = HERE.parent / "golden_knight/Courtyard/Assets/Resources/Voice"   # outside Resources/Audio, which prep.py rewrites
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


def radio(speech, fs, band_hz, drive, hiss_db, seed):
    """Earth on the line: telephone band, a little overdrive, and a bed of line hiss under the voice."""
    x = signal.sosfilt(signal.butter(2, band_hz, btype="bandpass", fs=fs, output="sos"), speech)
    x = np.tanh(drive * x / (np.max(np.abs(x)) + 1e-9))
    hiss = signal.sosfilt(signal.butter(2, band_hz, btype="bandpass", fs=fs, output="sos"),
                          np.random.default_rng(seed).standard_normal(len(x)))
    x = x / (np.max(np.abs(x)) + 1e-9)
    return x + hiss / (np.sqrt(np.mean(hiss ** 2)) + 1e-9) * 10 ** (hiss_db / 20)


def to_pcm16(x):
    return np.round(np.clip(x, -1, 1) * 32767).astype("<i2")


def write_wav(path, x, rate=OUT_RATE):
    with wave.open(str(path), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(rate)
        w.writeframes(to_pcm16(x).tobytes())


AUDIO_META = """fileFormatVersion: 2
guid: {guid}
AudioImporter:
  externalObjects: {{}}
  serializedVersion: 8
  defaultSettings:
    serializedVersion: 2
    loadType: 0
    sampleRateSetting: 0
    sampleRateOverride: 44100
    compressionFormat: 0
    quality: 0.7
    conversionMode: 0
    preloadAudioData: 1
  platformSettingOverrides: {{}}
  forceToMono: 0
  normalize: 0
  loadInBackground: 0
  ambisonic: 0
  3D: 1
  userData:
  assetBundleName:
  assetBundleVariant:
"""


def write_resource_meta(path, importer):
    """Unity metadata for a Resources/Voice file. normalize: 0 keeps the loudness match. GUIDs come from the name."""
    meta = path.with_name(path.name + ".meta")
    if meta.exists():
        return
    guid = hashlib.md5(f"Aurum/Resources/Voice/{path.name}".encode()).hexdigest()
    if importer == "audio":
        meta.write_text(AUDIO_META.format(guid=guid))
    else:
        folder = "folderAsset: yes\n" if importer == "folder" else ""
        kind = "TextScriptImporter" if importer == "text" else "DefaultImporter"
        meta.write_text(f"fileFormatVersion: 2\nguid: {guid}\n{folder}{kind}:\n  externalObjects: {{}}\n"
                        "  userData:\n  assetBundleName:\n  assetBundleVariant:\n")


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
        self.pinned = pinned
        self.config = json.loads(CONFIG.read_text())

    def dry(self, text, voice=None, speed=None):
        """Plain TTS at 24 kHz, with pause_ms of silence at each '|'."""
        p = self.preset
        pack = self.pinned(f"voices/{voice or p['voice']}.pt")
        self.torch.manual_seed(p["seed"])
        np.random.seed(p["seed"])
        gap = np.zeros(int(TTS_RATE * p["pause_ms"] / 1000))
        parts = []
        for seg in filter(None, (normalize_text(s) for s in text.split("|"))):
            audio = [a.numpy() if hasattr(a, "numpy") else np.asarray(a) for _, _, a in
                     self.pipeline(seg, voice=pack, speed=speed or p["speed"]) if a is not None]
            if audio:
                parts += [trim(np.concatenate(audio)), gap]
        if not parts:
            raise ValueError(f"nothing to say in {text!r}")
        return np.concatenate(parts[:-1])

    def voice(self, text, vocoded=True, style=None):
        p = self.preset
        if style == "radio":
            r = self.config["radio"]
            x = radio(self.dry(text, r["voice"], r["speed"]), TTS_RATE, r["band_hz"], r["drive"], r["hiss_db"], p["seed"])
        else:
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

    def line(self, spec):
        """A message-box line: it voices as the text starts typing, so only a 50 ms lead."""
        p = self.preset
        lead = np.zeros(OUT_RATE // 20)
        x = np.concatenate([lead, self.voice(spec.get("say", spec["text"]), style=spec.get("style")), np.zeros(OUT_RATE // 10)])
        x = x * 10 ** ((p["loudness_db"] - loudness(x)) / 20)   # match on the finished clip, padding included
        return x * min(1.0, 10 ** (p["peak_dbfs"] / 20) / (np.max(np.abs(x)) + 1e-9))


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
    for name, text in voice.config["cues"].items():
        if args.only and name != args.only:
            continue
        path = STREAMING / f"{name}.wav"
        write_wav(path, voice.stem(text))
        write_meta(path)
        print(f"Wrote {path.relative_to(HERE.parent)}")
    lines = voice.config.get("lines", {})
    VOICE.mkdir(exist_ok=True)
    write_resource_meta(VOICE, "folder")
    for name, spec in lines.items():
        if args.only and name != args.only:
            continue
        path = VOICE / f"{name}.wav"
        write_wav(path, voice.line(spec))
        write_resource_meta(path, "audio")
        print(f"Wrote {path.relative_to(HERE.parent)}")
    # The game finds a line's clip by its on-screen text.
    manifest = VOICE / "lines.txt"
    manifest.write_text("".join(f"{name}\t{spec['text']}\n" for name, spec in lines.items()), encoding="utf-8")
    write_resource_meta(manifest, "text")


if __name__ == "__main__":
    main()
