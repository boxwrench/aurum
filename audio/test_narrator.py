#!/usr/bin/env python3
"""Checks the narrator stems the chapter films load from StreamingAssets.

  test_narrator.py                 check the rendered WAVs against narration.json, the films and the message box
  test_narrator.py --rerender      also render every cue again and require identical samples
                                   (needs the Kokoro environment, see audio/README.md)
  test_narrator.py --log FILE      require "narration True" for every film in a -aurumCinema player log
"""

import argparse
import json
import re
import subprocess
import sys
import wave
from pathlib import Path

import numpy as np

ROOT = Path(__file__).resolve().parent.parent
STREAMING = ROOT / "golden_knight/Courtyard/Assets/StreamingAssets"
VOICE = ROOT / "golden_knight/Courtyard/Assets/Resources/Voice"
CONFIG = Path(__file__).resolve().parent / "narration.json"
RATE = 48000
PEAK_DBFS = -1.0
CAPTION_START = 0.4   # ChapterFilm shows the caption from 0.4 s ...
CAPTION_TAIL = 0.55   # ... until 0.55 s before the picture ends.
MESSAGE_S = 5.5       # RelaySignal keeps a spoken line in the message box for 5.5 s.
PROMPT_S = 0.15       # A line voices the moment its text starts typing.


def read_wav(path):
    with wave.open(str(path), "rb") as w:
        info = (w.getframerate(), w.getnchannels(), w.getsampwidth())
        data = np.frombuffer(w.readframes(w.getnframes()), dtype="<i2").astype(np.float64) / 32768
    return info, data


def film_length(name):
    out = subprocess.run(["ffprobe", "-v", "error", "-show_entries", "format=duration", "-of", "csv=p=0",
                          str(STREAMING / f"{name}.webm")], capture_output=True, text=True, check=True)
    return float(out.stdout)


def loudness(x, window=0.4):
    """Mean RMS of the windows within 20 dB of the loudest, in dBFS: a simple speech-level measure."""
    n = int(RATE * window)
    rms = np.array([np.sqrt(np.mean(x[i:i + n] ** 2)) for i in range(0, len(x) - n, n // 4)])
    return 20 * np.log10(np.mean(rms[rms > rms.max() * 0.1]) + 1e-12)


def speech_span(x, threshold_db=-40.0):
    """First and last sample above the threshold, in seconds."""
    loud = np.flatnonzero(np.abs(x) > 10 ** (threshold_db / 20))
    return (loud[0] / RATE, loud[-1] / RATE) if len(loud) else (None, None)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--rerender", action="store_true")
    ap.add_argument("--log")
    args = ap.parse_args()
    config = json.loads(CONFIG.read_text())
    cues, target = config["cues"], config["preset"]["loudness_db"]
    failures = []

    def check(ok, msg):
        if not ok:
            failures.append(msg)
            print("FAIL", msg)

    for name in cues:
        path = STREAMING / f"{name}.wav"
        if not path.is_file():
            check(False, f"missing {path.relative_to(ROOT)}")
            continue
        check(path.with_name(path.name + ".meta").is_file(), f"missing Unity metadata for {name}.wav")
        (rate, channels, width), x = read_wav(path)
        check((rate, channels, width) == (RATE, 1, 2), f"{name}: expected 48 kHz mono 16-bit, got {rate} Hz {channels} ch {width * 8}-bit")
        peak = 20 * np.log10(np.max(np.abs(x)) + 1e-12)
        check(peak <= PEAK_DBFS + 0.01, f"{name}: peak {peak:.2f} dBFS above {PEAK_DBFS}")
        start, end = speech_span(x)
        if start is None:
            check(False, f"{name}: silent")
            continue
        length = film_length(name)
        check(start >= CAPTION_START - 0.05, f"{name}: speech starts at {start:.2f} s, before the caption at {CAPTION_START} s")
        check(end <= length - CAPTION_TAIL, f"{name}: speech ends at {end:.2f} s, after the caption ends at {length - CAPTION_TAIL:.2f} s")
        level = loudness(x)
        check(abs(level - target) <= 0.5, f"{name}: loudness {level:.1f} dB, target {target} dB")
        print(f"{name}: speech {start:.2f}-{end:.2f} s of {length:.2f} s, peak {peak:.1f} dBFS, loudness {level:.1f} dB")

    lines = config.get("lines", {})
    check(len(lines) >= 7, f"narration.json has {len(lines)} message lines, want the 7 story lines")
    manifest = VOICE / "lines.txt"
    listed = dict(l.split("\t", 1) for l in manifest.read_text(encoding="utf-8").splitlines()) if manifest.is_file() else {}
    check(manifest.with_name("lines.txt.meta").is_file(), "missing Unity metadata for Voice/lines.txt")
    check(listed == {name: spec["text"] for name, spec in lines.items()}, "Voice/lines.txt does not match the lines in narration.json")
    for name, spec in lines.items():
        path = VOICE / f"{name}.wav"
        if not path.is_file():
            check(False, f"missing {path.relative_to(ROOT)}")
            continue
        meta = path.with_name(path.name + ".meta")
        check(meta.is_file() and "normalize: 0" in meta.read_text(), f"{name}.wav needs AudioImporter metadata with normalize: 0, or Unity undoes the loudness match")
        (rate, channels, width), x = read_wav(path)
        check((rate, channels, width) == (RATE, 1, 2), f"{name}: expected 48 kHz mono 16-bit, got {rate} Hz {channels} ch {width * 8}-bit")
        peak = 20 * np.log10(np.max(np.abs(x)) + 1e-12)
        check(peak <= PEAK_DBFS + 0.01, f"{name}: peak {peak:.2f} dBFS above {PEAK_DBFS}")
        start, end = speech_span(x)
        if start is None:
            check(False, f"{name}: silent")
            continue
        limit = spec.get("max_s", MESSAGE_S)
        check(start <= PROMPT_S, f"{name}: speech starts at {start:.2f} s, want <= {PROMPT_S} s")
        check(end <= limit, f"{name}: speech ends at {end:.2f} s, want <= {limit} s")
        level = loudness(x)
        check(abs(level - target) <= 0.5, f"{name}: loudness {level:.1f} dB, target {target} dB")
        print(f"{name}: speech {start:.2f}-{end:.2f} s (limit {limit} s), peak {peak:.1f} dBFS, loudness {level:.1f} dB")

    if args.rerender:
        sys.path.insert(0, str(Path(__file__).resolve().parent))
        import narrator
        voice = narrator.Narrator()
        for name, text in cues.items():
            path = STREAMING / f"{name}.wav"
            if path.is_file():
                check(np.array_equal(narrator.to_pcm16(voice.stem(text)), read_wav(path)[1] * 32768),
                      f"{name}: a fresh render differs from the stored WAV")
        for name, spec in lines.items():
            path = VOICE / f"{name}.wav"
            if path.is_file():
                check(np.array_equal(narrator.to_pcm16(voice.line(spec)), read_wav(path)[1] * 32768),
                      f"{name}: a fresh render differs from the stored WAV")

    if args.log:
        decoded = dict(re.findall(r"FILM decoded (\w+) ambience \w+ narration (\w+)", Path(args.log).read_text()))
        for name in cues:
            check(decoded.get(name) == "True", f"{name}: player log shows narration {decoded.get(name, 'never decoded')}")

    print("PASS" if not failures else f"{len(failures)} failure(s)")
    return 1 if failures else 0


if __name__ == "__main__":
    sys.exit(main())
