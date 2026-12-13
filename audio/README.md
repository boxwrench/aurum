# Foundry sound library

[Listen to the relay route](chapter-route.ogg) · [Recording marks, seconds](chapter-route.json) · [Slice route with diagnostic vision](slice-route.ogg) ([marks](slice-route.json)) · [How it was made](../docs/primer/audio.md) · [Credits and source names](NOTICE)

The player loads prepared audio from [Resources/Audio](../golden_knight/Courtyard/Assets/Resources/Audio). A normal Unity build needs neither Python nor ComfyUI. The [source folder](source/) holds 35 selected takes. The generated audition pages and rejected takes are outside the source tree.

## Keepers

| Role | Source | Prepared result |
| --- | --- | --- |
| Boots | Metal and echo takes plus two marches | 21 mono steps with tails capped at 2 s |
| Armour | Dense and creak groups | 12 variations |
| Equipment | Switch and grind | Separate draw and stow |
| Machinery | Three pipe slices, vent and Keep ambience | One-shots, placed steam and a continuous bed |
| Rain | Open and steel takes | Two loops blended over the arch |
| Relay | Selected answer plus synthesized body | Opening impact and recurring response |
| Electrical | [Hand synthesis](electrical.py) | Reactor, relay body, lamp hum and terminal data |
| Neglect | One stalled-motor take plus synthesis | Motor stall, lamp crackle |
| Roll call | Synthesis | Six pings, each followed by line hiss |
| Diagnostic vision | Synthesis | Rising open, falling close, a flow tone locked to 2 s, a fault stutter |

## Reproduce the library

Run from the repository root with Python 3.12, NumPy, SciPy and FFmpeg with libvorbis. This example builds an isolated copy first. Activate the Python environment first.

```sh
PY=python3
clips=golden_knight/Courtyard/Assets/Resources/Audio
fresh=$(mktemp -d)
"$PY" -I audio/prep.py audio/source "$fresh"
"$PY" -I audio/test_prep.py "$fresh"
diff -qr -x '*.meta' "$clips" "$fresh"
"$PY" -I audio/test_prep.py --route audio/chapter-route.ogg
```

[prep.py](prep.py) replaces **all WAV and Ogg files beneath its destination**. Keep that destination separate from the source picks. To promote a reviewed change, run `"$PY" -I audio/prep.py audio/source "$clips"`, inspect the diff and preserve Unity metadata. A fixed Ogg serial and bit-exact muxing stabilize output on the same toolchain. Run [the Unity checks](../docs/development.md#combined-audio-checks) after any promotion.

## Regenerate audition candidates

Optional. [run_sa3.sh](spike/run_sa3.sh) starts the workstation’s ROCm ComfyUI on loopback port 8199. Check the port is free first. Set `COMFYUI_HOME` to your ComfyUI checkout and `COMFYUI_PYTHON` to its Python executable. It needs the Stable Audio 3 Small-SFX checkpoint and the T5Gemma encoder described in the [primer](../docs/primer/audio.md). GPU defaults to 1. Each round uses distinct output paths.

```sh
GPU=1 OUT=out_ai audio/spike/run_sa3.sh
GPU=1 OUT=out_ai2 PROMPTS=round2.json audio/spike/run_sa3.sh
GPU=1 OUT=out_ai3 PROMPTS=round3.json audio/spike/run_sa3.sh
```

Listen before replacing any pick. Round one lives in [sa3_run.py](spike/sa3_run.py). Later prompt sets are [round two](spike/round2.json) and [round three](spike/round3.json). The synth and page scripts preserve the original experiment. Reproduction of the released clips starts from the selected FLACs.

Powered by Stability AI. See [NOTICE](NOTICE) for the model attribution, seed inventory and licensing notes.

The full recording starts at spawn. The legacy mark `leftSpawn` denotes leaving the arch approach near z = 8.3. Compare with the [earlier short run](route-recording.ogg). The current mix leaves headroom for overlapping cues and gives the lock release a separate source from the scheduled booms.


## Level buses

Every source is tagged with one of four buses: **Steps** (boots and armour), **World** (rain, beds, steam, pipes, lamp, motor), **Signal** (reactor, relay, station reads, the roll call, narration) and **Scan** (diagnostic vision). `AudioLevels.Tag` adds a `LeveledSource` that sets `volume = Base × bus level` each frame. Scripts write `Base`, never `volume`. The audio check fails on an untagged source. Levels persist as `Aurum.Level.<Bus>`; there is no settings screen yet ([diagnostic vision](../docs/diagnostic-vision.md)).

## Story cues survive a restore

`CueLatch` adopts the first state it sees without a sound, then voices only later changes. A checkpoint that restores two records and the link starts quiet. The roll call plays once, 1.5 s into a new game, and only when nothing has been recovered: six pings on the audio clock, each answered by line hiss, then the rain swells.

In the archive, each of the six galleries strikes its lamps with `echo_lamp`: a contactor clunk, a roll of arc tubes catching along the row, and mains hum in a long stone-hall tail. Each gallery is pitched a step lower and has its own source, so tails overlap rather than cut. It replaced a reused roll-call ping that read as a toy beep; `test_prep.py` fails any strike whose energy sits in one tone. [A/B: old ping, then the new strikes, each into the end film](sovereign-lamps-ab.ogg).

The archive has its own sound, from [archive.py](archive.py) on a separate random stream, so the Foundry renders never shift. `archive_air` is the room: deep rumble, slow air high in the vault and a faint drone. It fades in over the lower half of the shaft as the rain and the Keep's drone recede overhead. Foundry pipe ticks stop below; four far settling sounds (knocks, a groan of metal under load, a tick) play 15–40 m away every 5–12 s, inside a 7.5 s reverb zone around the overlook. The express lift runs on `lift_run` (wind roar, rumble, singing cable) with a rail-joint `lift_clack` for every 12 m of shaft, so the clacks speed up and slow down with the car. Its gates use `lift_gate`, a geared motor and a seated latch. The red scanner's beam hum, `sovereign_scan`, follows the scanner material: brightness sets the level, the sweep sets the pan. At the reversal, `sovereign_lock`, a servo clunk and falling resonance, replaces the reused roll-call ping. `lift_gate` and `sovereign_lock` play at the runtime's fixed pitches (0.69, 0.52), so they are rendered sped up by the inverse, and `test_prep.py` judges them as heard. [Hear the descent and the scanner](archive-preview.ogg): an offline mix from the game's own timings, without the reverb zone. Descent runs print `ARCHIVE` and `ARCHIVE_FAILURES` lines.

## Neglect

The far-left amber lamp fails in bursts of two to five dips. Its halo goes out during each dip, and every dip has its own crackle. A motor high on the east wall tries and stalls every 25–45 s. Both are World sources and run whatever the story state.

## Diagnostic vision

V toggles it on a tap and shows it while held. The open and close sounds are 2D. A flow tone rides each live feed toward the lock. A dead feed stutters every 1.5–3 s at its ✕. Everything is on the Scan bus and silent while the view is closed. In the [slice recording](slice-route.ogg) the view opens at `threshold`, and again at the first read. It stays open through the second read.

## Narrator voice

BX-77 narrates the three chapter films in a vocoded voice: [Kokoro](https://huggingface.co/hexgrad/Kokoro-82M) speech through a 16-band sawtooth channel vocoder, ported from the project owner's vocoder workbench with its Centurion preset: 80 Hz carrier, clarity 0.25, 0.86× speed, 350 ms pauses. [narration.json](narration.json) holds the lines and settings; `|` in a line inserts a pause. [Hear each film's sound with narration](narration-preview.ogg) at game levels, or watch [the helmet clip](narrator-demo.mp4).

```sh
K=.venv-kokoro/bin/python        # Python 3.12, kokoro 0.9.4, CPU PyTorch
"$K" -I audio/narrator.py say "Six echoes. | All of them mine." -o take.wav     # audition a line
"$K" -I audio/narrator.py say "..." --carrier 70 --clarity .35                  # try settings (or --dry)
"$K" -I audio/narrator.py render                                                # films to StreamingAssets, message lines to Resources/Voice
"$K" -I audio/test_narrator.py --rerender      # fits each caption and message window, matched loudness, renders identically
"$PY" -I audio/narrator_clip.py                 # helmet clip with the sweeping optic
```

The game loads `<film>.wav` beside each film. Each line starts after 0.5 s and must end before the caption does, 0.55 s before the picture ends. Lines are matched at −17 dB speech level, under a −1 dBFS peak, and sit 10–13 dB above the H3 stems. Renders are deterministic: seed 42, pinned model revision, one CPU thread. To recreate the environment: `python3.12 -m venv .venv-kokoro && source .venv-kokoro/bin/activate`, then `pip install torch --index-url https://download.pytorch.org/whl/cpu` and `pip install kokoro==0.9.4 soundfile scipy`. Kokoro fetches its weights and an English spaCy model on first use. To check the player loads them, run a descent with films (`-aurumDescent -aurumCinema`) and pass its log: `audio/test_narrator.py --log cinema.log`.

Nine green message lines have voice clips. BX-77 and Aegis share the vocoder voice. Earth replies through a telephone-band radio with line hiss using Kokoro `af_heart`. [Hear the original seven](lines-preview.ogg) or [watch the repair with the two new lines](../golden_knight/review.html#repair). Interacting with the dead console cues `fault` once. A player who goes straight to the junction can skip that line. The completed pulse cues `repair`. `render` writes them to `Resources/Voice/<name>.wav` with `Voice/lines.txt`, which maps each clip to its on-screen text. A line's `text` in narration.json must match the game's copy exactly; `say` is the spoken script when it adds pauses. Hints have no clip and stay silent. A line asked for during a film waits for it to end, or is dropped after 6 s, when its text has also gone. A film that starts mid-line fades the line, unless less than 0.4 s is left. "The line is open…" must end by 3.35 s, because the seal shot runs 3.1 s and the send film's narration begins 0.5 s into the film. A route log lists what played on `LINEVOICE` lines.

### Master volume

The game defaults to 50% of the former master gain (−6.02 dB). Press minus or plus (the equals key also works) for 5% steps. M toggles mute. Adjusting level clears mute. Both settings persist via PlayerPrefs. Automated checks use the default without changing player preferences. The offline review player starts at half volume. The original Ogg file retains its recorded level.
