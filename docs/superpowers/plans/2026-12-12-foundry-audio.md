# Foundry Audio Environment Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Give the Foundry courtyard and relay hall the approved soundscape: weighted footfalls, the reactor and relay in step, shelter-aware rain, placed machinery and a long hall reverb.

**Architecture:** An offline Python step turns the user's picked clips into levelled, loop-safe assets in `Assets/Resources/Audio`. At runtime, a bootstrap adds four new components after `Courtyard` builds the scene. No existing runtime script is edited. Verification rides along with the existing `-aurumRelay` route, logs `ASSERT` lines in the bench's format and records the listener output to WAV for the user.

**Tech Stack:** Unity 6000.0.85f2 built-in audio (AudioSource, AudioReverbZone, PlayScheduled, OnAudioFilterRead), C#. Python 3.12 with numpy and scipy from `/ai/environments/comfyui-rocm714/bin/python` for asset prep. ffmpeg.

**Spec:** `docs/superpowers/specs/2026-12-12-foundry-audio-design.md`

## Progress (kept current so anyone can take over)

Resume rule: a task marked **done** has its commit on `feature/audio-environment`. Start at the first task not marked done; read its steps and the rulings below. Commands assume the worktree root `/ai/wrong-stack/.worktrees/audio`, `PY=/ai/environments/comfyui-rocm714/bin/python`, `UNITY=$HOME/Unity/Hub/Editor/6000.0.85f2/Editor/Unity`, `PROJECT=$PWD/golden_knight/Courtyard`.

| Task | Status | Evidence |
| --- | --- | --- |
| 1 Asset preparation | **done** | `$PY -I audio/test_prep.py golden_knight/Courtyard/Assets/Resources/Audio` → PASS. 21 footfalls (12 picks and 9 march slices), 12 armour clips, 3 pipe ticks, 11 MB. Unity build succeeds with import rules applied. |
| 2 Bootstrap, beds, zones, emitters, reverb | **done** | `audio/check.sh` → `SOUNDSCAPE emitters steam=10 lamp=10 pipes=3`, `FOUNDRY_FAILURES 0`. |
| 3 Reactor and relay in step | **done** | `audio/check.sh` → 5 relay asserts True, `RELAYVOICE pulses=9 maxPeakError≈0.32ms booms=2 terminalPeak=0.80` over 4 runs, `AUDIO_FAILURES 0`, `FOUNDRY_FAILURES 0`. |
| 4 Footfalls, armour, draw | **done** | `audio/check.sh`: idle → `idle silent True`. Route → `FOOTFALLS steps=61 walking=17 interval=0.33-0.33s alternate=16/16 turn=5`, `AUDIO_FAILURES 0`, `FOUNDRY_FAILURES 0`. |
| 4b Story beats on the narrative build (added) | **done** | Merged `feature/window-pacing` at a9525c5. `audio/check.sh` → `reads=2/2 opens=1 replyDelay=5.50s endGain=0.22 maxPeakError=1.04ms`, `AUDIO_FAILURES 0`, `FOUNDRY_FAILURES 0`. |
| 5 Audio check and route recording | **done** | `audio/check.sh` → `MIX peak=0.798 dsp/game=1.000 quietestSecond=-23.4dB shelter=0.00/1.00`, all ASSERT True. `$PY -I audio/test_prep.py --route /tmp/aurum-audio-route.wav` → PASS (footfall beat 14.1× at 3.00 Hz; silence 0×, noise 2.7×). Recording: `audio/route-recording.ogg` and `.json` marks. |
| 6 Docs, primer, credits | **done** | Library guide, primer, credits, runtime notes, local listening page and release evidence added. Generated auditions moved out of the worktree. |

**Rulings** (decisions made during execution that differ from or settle the plan):
- T1: the test decodes each clip at its own channel count. Decoding as stereo upmixed mono files 3 dB low and made peak and loudness checks wrong. The test was wrong, not the assets.
- T1: the loop-seam rule compares the wrap step with the larger of the mean step and the local steps at both edges. Whole-cycle hum wraps at its steepest point, which an average-only rule flags falsely.
- T1: footfalls and armour are always WAV, even past 3 s, because Vorbis moved a peak by 0.3 dB. Beds and long clips stay Vorbis.
- T1: pipe ticks are sliced with min gap 0.25 s and min clearance 0.3 s, against 0.5 and 0.6 for march steps, because ticks are short and dense.
- T1: the importer sets load type by name, not duration (duration is unknown in `OnPreprocessAudio`). Beds stream. Everything else, including the reactor and relay, decompresses on load so `PlayScheduled` is sample-accurate.
- T1: prep deletes only audio files on re-run and keeps `.meta` files, so Unity GUIDs stay stable.
- T2: added `audio/check.sh`, which builds, runs the windowed route with `-aurumRelay -aurumAudio`, prints the ASSERT lines and fails if either failure count is non-zero. `NOBUILD=1` reuses the last build. Every later "build and run" step uses it.
- T2: reverb zones use min/max distance instead of one radius. The courtyard zone is full to 16 m and fades by 20 m. The hall zone is full to 8 m and fades by 12 m. This stops the courtyard zone covering the hall.
- T2: steam and lamp sources are placed per cluster (quads within 1.5 m or 1 m merged), because several quads make one vent.
- T3: `AudioCheck.cs` was created in Task 3 rather than Task 5, so each task's assertions run as a real failing test first. Task 4 adds footstep checks, and Task 5 adds the recorder, device, clock, zone and peak checks. AudioCheck reports when it sees FoundryBench log `FOUNDRY_FAILURES` (via `Application.logMessageReceived`), before the player quits.
- T3: peak error is measured at the frame the visual peak passes. It compares the scheduled DSP time with the DSP clock extrapolated by real time between mix buffers. This is the drift between game and audio clocks over the 0.3 s lookahead, not a value that is zero by construction. The first pulse is excluded because it can be scheduled late at startup.
- T3 (bug found and fixed): the first DSP clock estimate read `AudioSettings.dspTime` once per frame. That value only advances once per 20 ms mix buffer, so one run in two missed the beat by a whole buffer (20.00 ms). `DspNow()` now keeps a slowly leaking maximum of `dspTime − realtime`, which is accurate to under a millisecond. Peak error went from up to 20 ms to 0.31–0.34 ms over four runs.
- T3: "relay faint at spawn" and "relay quiet after return" also require gain > 0.02, so a silent voice cannot pass them.
- T3: RelayVoice is a component on the hero (reactor sources are its children). Relay, boom and terminal sources sit under a "Relay voice" object at fixed hall positions. The wake boom lands on the next relay answer, not immediately. It re-arms once Response drops below 0.01.
- T4: the plan's idle test (2 s standing at spawn) cannot happen inside the relay route, which only stands for 8 frames. `audio/check.sh` also runs the player with `-aurumAudio` alone. AudioCheck then watches BX-77 stand for 3 s, asserts no footsteps and quits.
- T4: contact detection uses a slowly rising floor per boot (the minimum height above the actor root, leaking up 2 cm/s), not a 10-frame idle calibration. The route gives no idle frames to calibrate from. A step fires when a boot that rose 3 cm above its floor comes back within 1.2 cm.
- T4: a turn step is any contact within 0.6 s of the root turning faster than 60°/s while planar speed is below 0.05. Courtyard's pivot state is private.
- T4 (environment): a windowed player stops updating when it loses focus. This froze a run while the user played another build. With `-aurumAudio`, AudioBoot sets `Application.runInBackground`. The idle run uses `-batchmode`. The route cannot, because FoundryBench's captures read the screen back buffer and crash in batch mode, so it uses a 640×360 window. Setting `QualitySettings.vSyncCount` in batch mode also crashes, so AudioCheck skips it there.
- T4b (added at the user's request "implement the sounds", following roadmap priority 3 and `docs/IMPLEMENTATION.md` §3): merged `feature/window-pacing` (records, lock, reply). RelayVoice follows RelaySignal's public state only:
  - distance → relay gain, with the floor raised from 0.08 to 0.22 once `Linked`, plus a surge at the opening that decays at 2/s;
  - each new `Records` bit → the switch clack (`draw/draw`) and a 1.6 s data burst at that station, so repeated F presses add no new bit and make no sound;
  - `Linked` turning on → the relay boom and the grind (`draw/stow`) at 0.7 pitch;
  - the reply → a terminal transmission 5.5 s after the opening, for 6 s, matching when RelaySignal shows the reply text.
  The lock's "needs both records" rejection has no public signal, so it stays silent. Beats are seen one frame after `Read()` at most (≤ 33 ms).
- T4b: the scheduling lookahead dropped from 0.3 s to 0.12 s. The longer narrative route has frame hitches (the mid-route resize), and the bench's frame-counted clock drifted 8.5 ms over 0.3 s. Error is now 1.04 ms.
- T4b: "relay quiet after return" became "relay recedes after return" (< 0.15 unlinked, < 0.3 linked) plus "open link heard outside" (≥ 0.15 when linked).
- T5 (bug found and fixed): the first recorder sat on the camera. Storm's AudioSource is also there, and on an object holding an AudioSource `OnAudioFilterRead` filters that source, not the listener. So it recorded only the muted rain, digital silence after 1 s. The new "mix never silent" check (quietest second > −60 dB) caught it. In test runs AudioCheck now disables the camera listener and listens from a child "Test ears" object.
- T5 (mix): the recording showed footfalls only ~7 dB above a floor dominated by the 20–90 Hz reactor and relay sub, and by long footfall tails overlapping at the 0.33 s charge pace. Changes: reactor volume 0.6→0.35; footfall source min distance 1.5→4 m (max 40); open and sheltered rain 0.9→0.55; keep 0.55→0.4; prep caps footfalls at 2 s with a 0.8 s fade (`tail_to`, tested by a clip-length check). These are first passes, to be tuned by listening.
- T5: the plan's "≥ 6 onset peaks on the walk" became a step-rhythm check. The 10 ms envelope of the 90–2000 Hz footfall band must have a spectral peak at the measured step rate (`stepInterval` in the marks) at least 4× the median envelope power. The approved SA3 footfalls ring for ~0.5 s and overlap at charge pace, so separate peaks never stand clear even when every step is audible.
- T5: the recording's marks (`leftSpawn`, `threshold`, `linked`, `stepInterval`, `end`, in seconds of recording) are written to `/tmp/aurum-audio-route.json` beside the WAV and copied to `audio/route-recording.json`.
- T5 (known flake): one run made while the user played another build on the same GPU missed the beat by 11.7 ms, with clocks 1.3 % apart. The bench counts game time in frames (`captureFramerate`), so hitches stretch it against the audio clock. In normal play `Time.time` follows real time and a hitch does not move a scheduled pulse. Rerun `audio/check.sh` on an idle GPU before treating "reactor on beat" as a regression.
- T2: AudioBoot adds only `Soundscape` for now. Tasks 3–5 each add their own `AddComponent` line to `AudioBoot.Runner.Start`.

## Global Constraints

- Do not edit `Courtyard.cs`, `Storm.cs`, `FoundryBench.cs`, `RelaySignal.cs`, `RelayHall.cs`, `Yard.cs` or `PivotMotion.cs`. Read only their public state and named scene objects (`Steam`, `Amber`, `Boot.L`, `Boot.R`).
- Relay period `P = 2π/2.5 = 2.5132741 s`. The visual peak occurs when `Time.time * 2.5` is a multiple of 2π.
- Hex lock position is `(0, 2.80, 28.62)`. The hall threshold is z ≈ 19.7, and `RelaySignal` sits at its centre, z = 28.
- Footfalls and armour peak at -3 dBFS. Beds share one RMS target. Loops use an equal-power crossfade. No music, no voice.
- Credit text: "Powered by Stability AI". Notice text: "This Stability AI Model is licensed under the Stability AI Community License, Copyright © Stability AI Ltd. All Rights Reserved".
- Tests print `ASSERT <name> <True|False> at <pos>` and a final `AUDIO_FAILURES <n>`, matching `FoundryBench`.

## Review Focus

- **Audio missing in batch mode.** The player may start with audio off in `-batchmode`. AudioCheck must assert that `AudioSettings.outputSampleRate > 0` and that its filter callback actually ran, so a silent run fails loudly. Owned by Task 5.
- **Game time vs real time.** The bench sets `Time.captureFramerate = 30`, so game time can run faster than the audio clock. AudioCheck sets `Application.targetFrameRate = 30` and asserts that game and DSP clocks advance within 5 % of each other. Owned by Task 5.
- **Standing still or turning in place.** No footfalls may fire while idle, and turn steps must still fire. Pinned by the idle-silence and turn-step assertions in Task 4.
- **Leaving the relay.** The relay gain and terminal must fall back when BX-77 walks back to the courtyard. Pinned by the "relay quiet after return" assertion in Task 3.
- **Clipping when everything plays at once.** In the hall, the relay, reactor, rain, steam and footfalls stack up. The listener peak must stay below 0 dBFS. Pinned by the listener-peak assertion in Task 5.

---

### Task 1: Asset preparation

**Files:**
- Create: `audio/electrical.py` (reactor, relay body, lamp and terminal renders, moved from `audio/spike/synth.py` with `lock()` and `wrap()`)
- Create: `audio/prep.py`, `audio/test_prep.py`, `audio/NOTICE`
- Create: `audio/source/*.flac` (the user's picks, converted from the spike WAVs)
- Create: `golden_knight/Courtyard/Assets/Resources/Audio/**` (generated) and `golden_knight/Courtyard/Assets/Editor/AudioImport.cs`

**Interfaces:**
- Produces clip names under `Resources/Audio/`, loaded with `Resources.Load<AudioClip>("Audio/<name>")`:
  - `foot/foot_00` … `foot/foot_NN`: 12 picks plus march slices
  - `armour/armour_00` … `armour/armour_11`
  - `draw/draw`, `draw/stow`
  - `reactor`, `relay_body`, `relay_boom`
  - `rain_open`, `rain_sheltered`, `keep`, `steam`, `lamp`, `terminal`
  - `pipes/pipe_00` … : individual ticks sliced from `pipe_ticks_s1977`

- [x] **Step 1: Write `audio/test_prep.py`.** It asserts against the generated folder:
  - Every interface name above exists.
  - `foot/*` and `armour/*` peak within -3.0 ± 0.2 dBFS.
  - `rain_open`, `rain_sheltered`, `keep` and `steam` RMS are within 1 dB of each other.
  - For `reactor`, `relay_body`, `lamp`, `terminal`, `rain_*`, `keep` and `steam`, the wrap discontinuity `|x[0] - x[-1]|` is ≤ 3× the mean absolute sample step.
  - `reactor` and `relay_body` are exactly `round(P * 48000)` samples long.
  - There are at least 14 footfall clips.
- [x] **Step 2: Run** `/ai/environments/comfyui-rocm714/bin/python -I audio/test_prep.py golden_knight/Courtyard/Assets/Resources/Audio`. Expected: FAIL, missing files.
- [x] **Step 3: Implement `audio/prep.py <source_dir> <out_dir>`.** It does the following:
  - Trims leading silence below -50 dBFS.
  - Normalises: one-shots by peak, beds by RMS.
  - Crossfade-loops beds over 2 s.
  - Slices `march_s7` and `march_s77` at onsets at least 0.5 s apart, keeping only slices whose next onset is ≥ 0.6 s away.
  - Slices single ticks from `pipe_ticks_s1977` the same way.
  - Renders the electrical loops via `electrical.py`.
  - Writes one-shots under 3 s as 48 kHz 16-bit WAV, and loops and beds as OGG Vorbis q6 via ffmpeg.
- [x] **Step 4: Implement `AudioImport : AssetPostprocessor`.** In `OnPreprocessAudio`, files under `Resources/Audio/` load as `DecompressOnLoad` if under 5 s, otherwise `Streaming`. Mono is forced for 3D sources (`foot`, `armour`, `draw`, `steam`, `lamp`, `pipes`, `relay_*`, `terminal`, `reactor`).
- [x] **Step 5: Run the test.** Expected: PASS. Also confirm that `du -sh Assets/Resources/Audio` is ≤ 25 MB.
- [x] **Step 6: Write `audio/NOTICE`** with the notice text and the source, model and seed of each clip, then commit with the message "Prepare Foundry audio assets from the approved picks".

### Task 2: Bootstrap, beds, zones, emitters and reverb

**Files:**
- Create: `golden_knight/Courtyard/Assets/AudioBoot.cs`, `golden_knight/Courtyard/Assets/Soundscape.cs`

**Interfaces:**
- Consumes the Task 1 clip names.
- Produces:
  - `public sealed class Soundscape : MonoBehaviour`, on `Camera.main`, with `public Transform hero` and `public float ShelterWeight { get; }`. ShelterWeight is 0 in the open, 1 in the hall, and blends through the arch over z 15 → 19.7 (smoothstep).
  - `static class AudioBoot` with `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]`. It spawns a runner that waits until `FindFirstObjectByType<Courtyard>()`, `Camera.main` and a `Boot.L` bone exist. It then adds `Soundscape` (camera), `RelayVoice` (Task 3), `Footfalls` (Task 4, on the Courtyard actor) and, with `-aurumAudio`, `AudioCheck` (Task 5).

- [x] **Step 1: Implement `Soundscape`.** It creates child sources and never touches the camera's existing `AudioSource`:
  - Beds: 2D looping `keep`, plus `rain_open` and `rain_sheltered` with gains `(1 - ShelterWeight)` and `ShelterWeight`.
  - 3D looping `steam` at every `Steam` object and `lamp` at every `Amber` light. Logarithmic rolloff, min 1 m, max 14 m, random start time.
  - Pipe ticks: every 2–7 s, one random `pipes/*` clip at a random point 4–12 m from the hero, 3D.
  - Two `AudioReverbZone`s. The courtyard zone is centred at (0, 3, -2) with radius 30 m and `decayTime` 4.2. The hall zone is centred at (0, 4, 26) with radius 12 m and `decayTime` 5.5. Both are dark: `roomHF` -1200.
  - Sets the old Storm rain source's `volume = 0` (the first `AudioSource` on the camera whose clip is named "Rain on steel").
- [x] **Step 2: Implement `AudioBoot`.** This is what makes Steps 3 and 4 observable.
- [x] **Step 3: Build and run.** `"$UNITY" -batchmode -nographics -projectPath "$PROJECT" -quit -executeMethod LocalBuild.Linux` → `BUILD_RESULT Succeeded`, then run the player with `-aurumRelay`. Expected: `FOUNDRY_FAILURES 0`, and the log shows `SOUNDSCAPE emitters steam=<n> lamp=<m>` with n and m > 0.
- [x] **Step 4: Commit** with the message "Add soundscape beds, shelter blend, emitters and hall reverb".

### Task 3: Reactor and relay in step

**Files:**
- Create: `golden_knight/Courtyard/Assets/RelayVoice.cs`

**Interfaces:**
- Consumes `RelaySignal.Response` (public getter) and the clips `reactor`, `relay_body`, `relay_boom` and `terminal`.
- Produces `public sealed class RelayVoice : MonoBehaviour`, with `public double LastReactorDsp`, `public double LastPeakError` (seconds, |scheduled DSP − predicted visual peak DSP|) and `public float RelayGain`.

- [x] **Step 1: Implement the scheduling.**
  - Two reactor sources alternate. The reactor plays 2D-ish on the hero: spatialBlend 0.3.
  - Each period, schedule the next pulse with `PlayScheduled(dspNow + (nextPeak - Time.time))`, where `nextPeak = 2π·ceil(Time.time·2.5/2π)/2.5`.
  - The relay body is 3D at the hex lock, scheduled `P/2` later. `RelayGain = 0.08 + 0.92·Response`, smoothed over 0.5 s.
  - The boom plays once when Response first exceeds 0.05, then on every fourth pulse while Response > 0.95.
  - The terminal is 3D at (0, 1.2, 26.2). It fades in over 1.5 s while Response > 0.9 and fades out otherwise.
- [x] **Step 2: Log the assertions.** These go to `AudioCheck` (Task 5), or are logged directly if it's absent:
  - `ASSERT reactor on beat` passes when `LastPeakError < 0.010`.
  - `ASSERT relay faint at spawn` passes when `RelayGain < 0.15` at z ≈ 8.
  - `ASSERT relay full at dais` passes when `RelayGain > 0.9`.
  - `ASSERT relay quiet after return` passes when `RelayGain < 0.15` after returning to z < 11.
- [x] **Step 3: Build and run** `-aurumRelay -aurumAudio`. Expected: all four pass, plus `FOUNDRY_FAILURES 0`.
- [x] **Step 4: Commit** with the message "Schedule the Hex-Lock reactor and relay answer on the visible relay beat".

### Task 4: Footfalls, armour and draw

**Files:**
- Create: `golden_knight/Courtyard/Assets/Footfalls.cs`

**Interfaces:**
- Consumes the bones `Boot.L` and `Boot.R` under the Courtyard actor, the actor's `CharacterController.velocity`, and the clips `foot/*`, `armour/*` and `draw/*`.
- Produces `public sealed class Footfalls : MonoBehaviour`, with `public int Steps`, `public int LeftSteps`, `public int TurnSteps`, `public System.Collections.Generic.List<float> StepTimes` and `public event System.Action<int> Stepped` (side: 0 = left, 1 = right).

- [x] **Step 1: Implement contact detection** per boot:
  - The rest height `h0` is the boot height above the actor root, captured over the first 10 idle frames.
  - A contact fires when the height falls below `h0 + 0.012` after having exceeded `h0 + 0.03`.
  - Each contact plays a random `foot/*` clip that isn't the previous pick. The source is 3D at the boot. Volume is `lerp(0.75, 1, speed / runSpeed)`. Pitch is 1 ± 0.03, plus 0.03 when running.
  - An armour clip plays when `Steps % 3 == 2`, when speed drops below 0.05 after moving, and on turn starts (rotation rate > 60°/s with planar speed < 0.05). `TurnSteps` counts contacts made while turning in place.
  - Draw: `Courtyard` exposes no event, so the "draw" clip plays on the same input condition: E pressed, or `FoundryBench.use` set in tests, while speed < 0.05. The "stow" clip plays on the next such press.
- [x] **Step 2: Log the assertions** (in AudioCheck):
  - `ASSERT idle silent`: zero steps over 2 s standing at spawn.
  - `ASSERT steps while walking`: ≥ 6 steps during the 185-frame forward move.
  - `ASSERT step interval`: every interval between consecutive walking steps is within 0.3–1.3 s.
  - `ASSERT feet alternate`: ≥ 80 % of consecutive steps change side.
  - `ASSERT turn steps`: the 180° turn before the return produces ≥ 1 turn step.
- [x] **Step 3: Build and run** `-aurumRelay -aurumAudio`. Expected: all pass.
- [x] **Step 4: Commit** with the message "Play weighted footfalls from boot contacts with armour and draw layers".

### Task 5: Audio check and route recording

**Files:**
- Create: `golden_knight/Courtyard/Assets/AudioCheck.cs`

**Interfaces:**
- Consumes `Soundscape`, `RelayVoice` and `Footfalls` (above), and `FoundryBench`'s public `transform` position over time. It does not call or edit `FoundryBench`.
- Produces `/tmp/aurum-audio-route.wav` (48 kHz stereo 16-bit) and log lines `ASSERT … ` plus `AUDIO_FAILURES <n>`.

- [x] **Step 1: Implement `AudioCheck`.** With `-aurumAudio` it:
  - Sets `Application.targetFrameRate = 30`.
  - Adds a recorder component on the `AudioListener` object, whose `OnAudioFilterRead` appends samples to a buffer and tracks peak and callback count.
  - Samples the hero position each frame to decide which route phase is active: spawn idle, forward, dais, turn, return.
  - Evaluates the assertions from Tasks 3 and 4, plus:
    - `audio device live`: `outputSampleRate > 0` and callbacks > 0.
    - `clocks agree`: elapsed DSP vs elapsed `Time.time` within 5 %.
    - `listener below full scale`: peak < 0.999.
    - `zone open at spawn`: ShelterWeight < 0.05 at z = 8.
    - `zone sheltered in hall`: ShelterWeight > 0.95 at z > 24.
  - When `FoundryBench` logs `FOUNDRY_FAILURES`, it writes the WAV, logs `AUDIO_FAILURES <n>`, and flushes in `OnApplicationQuit`.
- [x] **Step 2: Run the player** with `-aurumRelay -aurumAudio`, first in `-batchmode -force-vulkan`. If `audio device live` fails, rerun windowed with `-screen-fullscreen 0 -screen-width 960 -screen-height 540` and record that batch mode has no audio in the docs. Expected: `AUDIO_FAILURES 0` and `FOUNDRY_FAILURES 0`.
- [x] **Step 3: Verify the recording offline.** Run `python -I audio/test_prep.py --route /tmp/aurum-audio-route.wav`. It checks:
  - The duration is within 10 % of the route's game time.
  - RMS at the hall stretch exceeds RMS at spawn, because the relay is louder there.
  - There are ≥ 6 onset peaks in the forward-walk stretch.
- [x] **Step 4: Copy the recording** to `audio/route-recording.ogg` (≤ 2 MB) for the user's review, then commit with the message "Check audio timing, zones and levels on the relay route and record it".

### Task 6: Docs, primer and credits

**Files:**
- Create: `docs/primer/README.md` (game-demo primer index) and `docs/primer/audio.md` (chapter: brief → spike → why synthesis lost on impacts and won on electrical sounds → SA3 setup, speed and prompts → licence → integration → how the work was verified without ears)
- Create: `audio/README.md` (layout, the prep command, how to regenerate SA3 candidates with `spike/run_sa3.sh`, a keeper table)
- Modify:
  - `README.md`: add a primer row, and credits with "Powered by Stability AI"
  - `golden_knight/Courtyard/README.md`: add an Audio section
  - `docs/architecture.md`: add rows for `AudioBoot`, `Soundscape`, `RelayVoice`, `Footfalls` and `AudioCheck`, and an `audio/` line in the tree
  - `docs/development.md`: add the audio check command
  - `golden_knight/ROADMAP.md`: add an audio entry, with manual listening left open
  - `tools/check_aurum.py`: link-check `audio/README.md` and `docs/primer/*.md`
- Clean: remove `audio/spike/out_*`, `round1.html` and the generated `index.html` from the tree. Keep `synth.py`, `sa3_run.py`, `run_sa3.sh`, `make_page*.py` and the round JSONs as the record of the spike.

- [x] **Step 1: Write the docs.** The display check now samples the live open-rain source. The placeholder Storm audio was retired during the branch review.
- [x] **Step 2: Run** `python3 tools/check_aurum.py`. Expected: "Aurum source checks passed".
- [x] **Step 3: Commit** with the message "Document the Foundry soundscape and start the game-demo primer".

## Takeover review · dc61498

The merged branch now uses the accepted controller pose for equipment cues and samples the boot positions after the pivot. Step history is retained only during checks. The runner exits on command and shader compilation failures. Fresh preparation matched the checked-in audio byte for byte. The combined Vulkan route, display checks, recorded signal analysis and extracted smoke check passed. See [current results](../../../golden_knight/validation/audio.txt) and [the primer](../../primer/audio.md). The initial mix still needs listening. The earlier task notes describe the original implementation, including the now-retired Storm audio.
