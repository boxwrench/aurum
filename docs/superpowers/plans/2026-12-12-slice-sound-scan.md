# Slice Sound and Scan Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Checkpoint-safe story cues with four audio level buses, the opening roll-call poll and neglected machinery, and a look-and-sound prototype of diagnostic vision.

**Architecture:** New components are added by `AudioBoot.Runner` after the scene is built. They read only public runtime state: `RelaySignal.Records`, `Linked`, `Node(i)`, and the scene objects `Amber`/`Halo`. Pure decision logic (`CueLatch`, `ScanInput`, `Poll.ShouldPoll`) is kept apart so AudioCheck can test it directly. Every check runs through `audio/check.sh`.

**Tech Stack:** Unity 6000.0.85f2 built-in pipeline (CGPROGRAM, OnRenderImage), C#, Python 3.12 with numpy and scipy (`PY=/ai/environments/comfyui-rocm714/bin/python`), ComfyUI with Stable Audio 3 Small-SFX via `audio/spike/run_sa3.sh`.

**Spec:** `docs/superpowers/specs/2026-12-12-slice-sound-scan-design.md`

## Global Constraints

- Never edit runtime-owned files: `Courtyard.cs`, `FoundryBench.cs`, `RelayHall.cs`, `RelaySignal.cs`, `Yard.cs`, `Storm.cs`, `UpperWorks.cs`, `PivotMotion.cs`. Another agent has uncommitted edits in this worktree, so stage only this plan's files by path, never `git add -A`.
- The four buses are exactly `Steps`, `World`, `Signal` and `Scan`, persisted as PlayerPrefs `Aurum.Level.<Bus>` (0–100, default 100). Nothing is written in automated runs (`AudioBoot.Automated`).
- Scan input is **V**: a tap (released within 0.35 s) toggles the scan, and a hold shows it only while held. Diagnostic colour is green. BX-77's optic stays crimson. The centre of the view stays clear. Reduced motion stops chevrons and glyph pulsing.
- Feed paths, copied from `RelayHall.cs:84-85`: feed i runs station `(Node(i).x, 0.02, 22)` → `(Node(i).x, 0.02, 25.38)` → `(0, 0.02, 25.38)`. Feed 0 is west (x = −3) and feed 1 is east (x = 3). Feed i is live when `(Records & (1<<i)) != 0`.
- The poll plays once, about 1.5 s into a session, and only if `Records == 0 && !Linked`: 6 pings, each followed by a 0.55 s listening window.
- The failing lamp is the `Amber` light nearest (−6, 2.26, −7.43). The stalled motor sits at (13.3, 1.2, 3) and fires every 25–45 s.
- Electrical sounds are synthesised in `audio/electrical.py`. The motor is an SA3 take, credited in `audio/NOTICE`.

## Review Focus

- **Restoring with partial progress.** A save with one record must not voice that record, and the second read must still sound once. Pinned by the `cue latch partial restore` assertion (Task 1).
- **Tap vs hold on V at the 0.35 s boundary,** including a hold that starts while the scan is already toggled on. Pinned by the `scan input` assertions (Task 3).
- **Scan left on while state changes.** The break count must drop from 1 to 0 when the second record is read without re-toggling. Pinned by `scan updates while visible` (Task 3).
- **A session that starts with progress** (restored or debug) must not play the poll. Pinned by `poll skipped with progress` (Task 2).
- **A bus at 0 must silence its one-shots as well as its loops,** and automated runs must not overwrite a player's saved levels. Pinned by `levels silence bus` and `levels not persisted in tests` (Task 1).

## Progress (kept current so anyone can take over)

| Task | Status | Evidence |
| --- | --- | --- |
| 1 Levels and cue latch | **done** | `audio/check.sh`: `cue latch adopts restore`, `cue latch partial restore`, `levels silence bus`, `levels not persisted in tests`, `every source has a bus` all True. `AUDIO_FAILURES 0` (idle and route), `FOUNDRY_FAILURES 0`. |
| 2 Poll and neglected machinery | **done** | test_prep PASS. Idle: `poll plays once` True, `POLL pings=6 started=1.62s done=6.02s`. Route: `NEGLECT dips=31 crackles=31 stalls=2`, lamp, motor and poll asserts True, `AUDIO_FAILURES 0`, `FOUNDRY_FAILURES 0`. Motor take: `motor_stall_c_s707` (alternatives `b_s707`, `c_s77` in `audio/spike/out_ai4`, untracked). |
| 3 Diagnostic vision prototype | **done** (96c79c0) | test_prep PASS. Self-test: three `scan input` asserts True. Route: `scan shows two breaks`, `scan shows one break`, `scan updates while visible`, `reduced motion stills chevrons`, `scan sounds once per toggle` True. `SCAN on=2 off=2 breaks=0 live=2`, `AUDIO_FAILURES 0`, `FOUNDRY_FAILURES 0`. Captures `/tmp/aurum-scan-{0,1,2}.png` checked by eye: dashed feeds and ✕ glyphs; one chevron feed; two chevron feeds and two lit notches; the centre is clear. |
| 4 Docs, handoff, recording | **done** (2824504) | `tools/check_aurum.py` passed, `git diff --check` clean, `test_prep --route audio/slice-route.ogg` PASS. |
| Final review | **done** | Fresh reviewer (Opus 5.5), audio commits only: no Critical findings, 2 Important. Fixed in one pass, each with a check watched failing then passing (below). Suite: AUDIO_FAILURES 0, FOUNDRY_FAILURES 0 on two runs; test_prep PASS; check_aurum passed. |

**Rulings:**
- T1: no `LeveledSource.OneShot`. `PlayOneShot` output is already scaled by the source volume, which `LeveledSource` sets to `Base × Level` every LateUpdate, so one-shots follow the bus live, even mid-sound.
- T1: runtime-owned sources stay untagged. SovereignLift (runtime WIP) creates sources on `Aurum` and `Counterweight`. Wrapping them from outside would overwrite the runtime's own volume writes. AudioCheck allows those two names and fails on any other untagged source, listing it as `UNTAGGED`. The handoff note asks the runtime to call `AudioLevels.Tag(source, Bus.World, volume)`.
- T1: the level test compares volumes after `WaitForEndOfFrame`, because volumes are applied in LateUpdate. A coroutine resuming after `yield return null` saw last frame's volume against this frame's Base.
- T2: the roll call is scheduled on the DSP clock (12 `PlayScheduled` voices), not frame-timed waits. `WaitForSeconds` overshot by a frame per step: 4.60 s against 4.38 s, with uneven pings. `Pings`, `Started` and `Done` follow `AudioSettings.dspTime`.
- T2: the poll also skips scripted bench routes (`FoundryBench.Testing`), which are not sessions. It plays in the idle audio run and in normal play.
- T2: motor take chosen by measurement: wind-up +6.8 dB into the middle third, a 21 dB drop by the end, a late transient at 18× the median envelope, no clipping. The user picks by ear. Swap the FLAC in `audio/source/` and rerun prep.
- T1 (observed): the route now runs 77 s with the runtime's new content, and the worst pulse error is 7.2 ms (limit 10). This is the bench's frame-counted clock under hitches (see the audio plan's T5 note). Watch it.
- T2 (bug found and fixed): "reactor on beat" then failed outright (15.6 ms, later 136 ms at the bench's mid-route window resize).
  - Fix: RelayVoice re-aims every scheduled-but-unstarted voice each frame with `SetScheduledStartTime`, from a fresh prediction of the peak's DSP time. It stops 25 ms before a voice starts. This also tightens sync in normal play.
  - The check now asks for a median error under 5 ms over all pulses, and a worst error under 10 ms over "steady" pulses (no frame over 40 ms after the voice's last re-aim). At least 60 % of pulses must be steady. A long frame inside that final window cannot be corrected, so those pulses are counted rather than judged.
  - Result over 5 runs: median 0.06–0.07 ms, steady worst 0.5–5.3 ms, steady 29/29.
- T3 (names): the class is `DiagnosticScan`, the shaders are `Aurum/DiagnosticFlow` and `Hidden/Aurum/DiagnosticScreen`. The plan said `Scanner`, `ScanFlow` and `ScanScreen`. The updated docs use "scanner" for BX-77's crimson optic and for the runtime's red sweep over the Sovereign monument (`_Scanner` in SovereignLift), so this feature is "diagnostic vision" in code. Sound files and the bus keep `scan_*` and `Bus.Scan`.
- T3 (interface): the signature is `ScanInput.Next(bool latched,bool held,bool up,float heldFor,out bool latchedOut)`. The plan's `visible` and `down` parameters decided nothing and were dropped. The caller resets `heldFor` on key-down.
- T3 (look, from the captures): flat 0.12 m traces at 0.02 m could not be seen at the bench camera's grazing angle.
  - Feeds are now 0.22 m wide, plus an upright band 0.18 m tall. They are laid every 0.5 m, 3 cm above the floor found by a downward ray, and never below 4.5 cm, so they clear the hall's conduit strip.
  - The ✕ glyph sits 2 m above the station node (0.8 m was inside the station).
  - The lock ring stands on the lock's face at (0, 2.8, 27), radius 1.1 m, with one notch per feed on that feed's side. On the floor at 25.38 the dais hid it.
  - Captures are taken 6 frames after `Set(true)`, so the screen treatment has faded in.
- T3: the docs' "last powered junction" is shown as the ✕ at the station, where power stops in the current hall. Rerouting stays in the handoff.
- T4 (recording): the new route is in `audio/slice-route.ogg` and `.json` (76.3 s, route check PASS). `chapter-route.ogg` was not overwritten: the runtime owner's review page (uncommitted on their side) hard-codes its 67.2 s length and jump times, and the docs hold final media checks for the owner. Swap the file when the owner updates the page.
- T4 (handoff): `docs/handoff-scan.md` also notes the two things that changed in the runtime docs during this plan: `RelaySignal.circuits` (replaces DiagnosticScan's copied path once committed) and the altar step (`HasKey`), a possible third scan state. It also offers narration ducking, from the docs' masking concern.
- Final (fixed):
  - The roll call played under the opening film. Its 1.5 s delay now counts quiet time after `Courtyard.Film` stops (`poll waits for opening film`).
  - The handoff gave `AudioLevels.Set` as 0–100. It takes 0–1 and stores whole percent. Doc and comment fixed; no test (documentation).
  - Re-graded from Minor because players would notice:
    - The screen treatment's aspect was inverted, putting the tint on the top and bottom (`scan screen clears centre and tints sides`: side/top 1.05/1.72 → 2.74/1.72).
    - The first tap after the open hitch could read as a hold. `ScanInput.Step` now times from the press's timestamp (`scan tap after a hitch toggles`).
    - The motor, lamp crackle and scan sounds carried to the archive 256 m below. `AudioLevels.Fade` gives a custom rolloff that ends at silence (`far sounds fall silent`).
    - Handoff item 3 called `circuits` the floor path. It is the overhead cable, so the item now asks which route is canonical. V's controls line and gating were added to the handoff.
- Final (deferred minors): V not gated during films (handed off); overlays pop rather than fade; "lamp crackles match dips" can't fail; no scene-level late-join test; no cap on non-steady pulse errors; `Set` saves on every call (noted in the handoff); scan objects have no `OnDestroy`; the older Soundscape emitters still use Logarithmic rolloff (quiet beds, lower priority).

---

### Task 1: Audio level buses and checkpoint-safe cues

**Files:**
- Create: `golden_knight/Courtyard/Assets/AudioLevels.cs` (static `AudioLevels` and the `LeveledSource` component), `golden_knight/Courtyard/Assets/CueLatch.cs`
- Modify: `Soundscape.cs`, `Footfalls.cs`, `RelayVoice.cs`, `AudioBoot.cs` (make `Automated` public; call `AudioLevels.Load()` in `Begin`), `AudioCheck.cs`

**Interfaces:**
- Produces:
  - `public enum Bus{Steps,World,Signal,Scan}`
  - `public static class AudioLevels{ public static float Level(Bus b); public static void Set(Bus b,float level01); public static LeveledSource Tag(AudioSource s,Bus b,float baseVolume); public static void Load(); }`
  - `public sealed class LeveledSource:MonoBehaviour{ public Bus bus; public float Base; public void OneShot(AudioClip c,float scale); }`. `LateUpdate` sets `volume=Base*Level(bus)`, and `OneShot` scales by `Level(bus)`.
  - `public sealed class CueLatch{ public bool Seen; public int Records; public bool Linked; public (int freshRecords,bool opened) Observe(int records,bool linked); }`. The first call adopts state and returns `(0,false)`. Later calls return the newly set bits and whether `Linked` went false → true.

- [x] **Step 1: Write the failing assertions in AudioCheck** as a self-test that runs at `Start` in both the idle run and the route run:
  - `cue latch adopts restore`: `new CueLatch().Observe(3,true)` returns `(0,false)`.
  - `cue latch partial restore`: Observe(1,false) → (0,false), then Observe(3,false) → (2,false), then Observe(3,true) → (0,true), then Observe(3,true) → (0,false).
  - `levels silence bus`: on the route, 1 s after the opening, `Set(Signal,0)`. On the next frame every `LeveledSource` with bus Signal has `volume==0`, and the World sources' summed volume is > 0. Then `Set(Signal,1)`, and on the next frame every Signal source has `volume==Base`.
  - `every source has a bus`: every `AudioSource` in the scene has a `LeveledSource`, except objects named `Test ears` and those on the `Main Camera` object (runtime-owned).
  - `levels not persisted in tests`: `PlayerPrefs.GetInt("Aurum.Level.Signal",-1)` is the same before and after the Set calls.
- [x] **Step 2: Run** `audio/check.sh`. Expected: build fails with `error CS0246` (CueLatch, AudioLevels missing). This counts as RED here: the types do not exist.
- [x] **Step 3: Implement** `AudioLevels`, `LeveledSource` and `CueLatch`. Route every source through them:
  - Soundscape beds, rain, emitters and pipes → World.
  - Footfalls pool → Steps.
  - RelayVoice reactor, relay, boom, stations, opening, grind, reply and terminal → Signal.

  Scripts that set `volume` each frame set `Base` instead. One-shots use `LeveledSource.OneShot`. RelayVoice.Story uses a `CueLatch`, so the first sight of RelaySignal is silent.
- [x] **Step 4: Run** `audio/check.sh`. Expected: all five new asserts True, plus `AUDIO_FAILURES 0` (idle and route) and `FOUNDRY_FAILURES 0`.
- [x] **Step 5: Update the Progress table and rulings in this plan, then commit** with the message "Route audio through four level buses and keep story cues silent on restore".

### Task 2: Opening poll and neglected machinery

**Files:**
- Modify: `audio/electrical.py` (add `poll_ping()` 0.18 s, `poll_listen()` 0.55 s, `lamp_crackle()` 0.25 s), `audio/prep.py`, `audio/test_prep.py` (`REQUIRED` += `poll_ping`, `poll_listen`, `lamp_crackle`, `motor_stall`), `audio/NOTICE`
- Create: `audio/spike/round4.json` (motor prompts), `audio/source/motor_stall_s<seed>.flac` (the chosen take), `golden_knight/Courtyard/Assets/Poll.cs`, `golden_knight/Courtyard/Assets/Neglect.cs`
- Modify: `Soundscape.cs` (add `public float Swell`: rain gain multiplier `1+Swell`, decaying to 0 over 4 s), `AudioBoot.cs` (add Poll and Neglect), `AudioCheck.cs`

**Interfaces:**
- Consumes: Task 1 `AudioLevels.Tag`.
- Produces:
  - `Poll:MonoBehaviour{ public static bool ShouldPoll(int records,bool linked); public int Pings; public bool Started,Done; }`
  - `Neglect:MonoBehaviour{ public int Dips,Crackles,Stalls; public Light Lamp; }`

- [x] **Step 1: Generate motor candidates.** Write `round4.json` with 3 prompts × 3 seeds, for example "heavy industrial electric motor tries to start, groans and strains, then stalls with a deep clunk, large stone factory hall", 6 s each. Run `GPU=1 OUT=out_ai4 PROMPTS=round4.json audio/spike/run_sa3.sh`. Pick the take whose last 30 % has lower RMS than its middle third (the stall), that ends in a transient, and that has no peak clipping. Save it to `audio/source/` as FLAC and record the choice and seed in NOTICE.
- [x] **Step 2: Write the failing checks.**
  - In `test_prep.py`, add the four names to REQUIRED.
  - In AudioCheck (idle run):
    - `poll plays once`: `Started` is true within 5 s, and `Pings==6` and `Done` by 6.5 s.
    - `poll skipped with progress`: `ShouldPoll(1,false)==false && ShouldPoll(0,true)==false && ShouldPoll(0,false)`.
  - In AudioCheck (route run):
    - `lamp crackles match dips`: `Dips>0 && Crackles==Dips`.
    - `motor stalls`: `Stalls>=1`.
    - `failing lamp found`: `Lamp` is not null and lies within 0.6 m of (−6, 2.26, −7.43).
- [x] **Step 3: Run** `$PY -I audio/test_prep.py golden_knight/Courtyard/Assets/Resources/Audio` → FAIL (missing names). Run `audio/check.sh` → build error, missing `Poll`/`Neglect`.
- [x] **Step 4: Implement** the electrical renders, prep entries (`motor_stall` as a peak −3 dBFS one-shot, Vorbis), Poll, Neglect and `Soundscape.Swell`.
  - **Poll:** starts at 1.5 s. Each ping is followed by its listening window. All sounds are 2D on the Signal bus. When done, `Swell=.35`.
  - **Neglect, lamp:** a burst every 3–9 s of 2–5 dips, each 40–120 ms at 15–40 % of the lamp's intensity. The nearest `Halo` renderer is disabled during a dip. Each dip plays `lamp_crackle` 3D at the lamp on the World bus.
  - **Neglect, motor:** 3D at (13.3, 1.2, 3), minimum distance 3 m, maximum 30 m, World bus.
- [x] **Step 5: Run** both commands. Expected: test_prep PASS, all new asserts True, `AUDIO_FAILURES 0`, `FOUNDRY_FAILURES 0`.
- [x] **Step 6: Update Progress, then commit** with the message "Sound the failed roll call, a failing lamp and a stalled motor in the Foundry".

### Task 3: Diagnostic vision prototype

**Files:**
- Modify: `audio/electrical.py` (add `scan_on()` 0.6 s rising sweep, `scan_off()` 0.45 s falling, `scan_flow()` loop locked to a 2 s period, `scan_break()` 0.3 s crackle), `audio/prep.py`, `audio/test_prep.py` (REQUIRED and the loop check for `scan_flow`)
- Create:
  - `golden_knight/Courtyard/Assets/Resources/ScanFlow.shader`: additive. `_Mode` 0 = dashed, 1 = chevrons, 2 = glyph. `_Motion` 0/1. Colour `_Color`.
  - `golden_knight/Courtyard/Assets/Resources/ScanScreen.shader`: green tint, scanlines and a vignette, weighted by distance from the screen centre (nothing inside radius 0.25).
  - `golden_knight/Courtyard/Assets/Scanner.cs`
- Modify: `AudioBoot.cs` (add Scanner to `Camera.main`), `AudioCheck.cs`

**Interfaces:**
- Consumes: Task 1 `AudioLevels` (Scan bus), the RelaySignal public API.
- Produces:
  - `public static class ScanInput{ public static bool Next(bool visible,bool latched,bool down,bool held,bool up,float heldFor,out bool latchedOut); }`. Returns visibility.
  - `Scanner:MonoBehaviour{ public bool Visible{get;} public int Breaks,LiveFeeds,OnSounds,OffSounds; public void Set(bool on); public static bool ReducedMotion; }`. ReducedMotion is persisted as PlayerPrefs `Aurum.ReducedMotion`.

- [ ] **Step 1: Write the failing checks** in AudioCheck.
  - Self-test:
    - `scan input tap toggles`: down, then up after 0.2 s → visible flips and the latch is set.
    - `scan input hold is momentary`: down, then held 0.5 s → visible, then up → hidden, latch unchanged.
    - `scan input hold while latched`: latched on, hold 0.5 s, release → stays visible.
  - Route:
    - At the first frame with z > 19.6: `Set(true)`. On the next frame, `scan shows two breaks` (`Breaks==2 && LiveFeeds==0`). Capture `/tmp/aurum-scan-0.png`, then `Set(false)` 15 frames later.
    - At the first record: `Set(true)`, then `scan shows one break` (`Breaks==1 && LiveFeeds==1`). Capture `-1`. Leave the scan visible.
    - At the second record, without toggling: `scan updates while visible` (`Breaks==0 && LiveFeeds==2`). Capture `-2`. `Set(false)` 15 frames later.
    - At report: `scan sounds once per toggle` (`OnSounds==2 && OffSounds==2`).
    - `reduced motion stills chevrons`: with `ReducedMotion=true`, the chevron material's `_Motion==0`. Restore the flag afterwards and never persist it in tests.
  - In `test_prep.py`, add the four scan names to REQUIRED, with `scan_flow` in LOOPS.
- [ ] **Step 2: Run** test_prep → FAIL. Run `audio/check.sh` → build error, missing `Scanner`/`ScanInput`.
- [ ] **Step 3: Implement** the sounds and prep entries, both shaders, and `Scanner`. Scanner draws:
  - Per feed: quads along the three-point path (0.12 m wide, 0.02 m above the floor). Dashed when dead, chevrons moving at 1.2 m/s station→lock when live.
  - A ✕ glyph (two crossed quads, pulsing 2 Hz) 0.8 m above each dead station.
  - A ring at (0, 0.02, 25.38) with one lit notch per live feed.
  - `ScanScreen` via `OnRenderImage` while visible, fading in and out over 0.2 s.

  Its sound:
  - `scan_on` and `scan_off`, 2D.
  - Per live feed, a 3D `scan_flow` source moving along the path at 1.2 m/s, looping.
  - Per break, `scan_break` every 1.5–3 s at the glyph.

  Everything is on the Scan bus and only while visible. `Update` reads V via `ScanInput.Next` unless `AudioBoot.Automated`.
- [ ] **Step 4: Run** both commands. Expected: PASS, all scan asserts True, `AUDIO_FAILURES 0`, `FOUNDRY_FAILURES 0`. Open the three captures and confirm: two ✕ glyphs; one ✕ and one chevron feed; two chevron feeds and two ring notches; the centre of the view clear.
- [ ] **Step 5: Update Progress, then commit** with the message "Prototype diagnostic vision: traced feeds, break glyphs and a travelling tone".

### Task 4: Docs, handoff and recording

**Files:**
- Modify: `audio/README.md` (buses, poll, neglect, scan sounds), `docs/primer/audio.md` (a short lesson: pure decision logic makes audio cues testable; restore-safe latches), `docs/architecture.md` (rows for AudioLevels, CueLatch, Poll, Neglect, Scanner, ScanFlow, ScanScreen), `golden_knight/Courtyard/README.md` (V scan, controls), `audio/route-recording.*` (new recording, renamed in the roadmap as `audio/chapter-route.ogg`: update whichever file the roadmap links)
- Create: `docs/handoff-scan.md`: for the runtime owner. It covers the reroute interaction, the state the scan should read from a real fault (`public int Breaks`-style source of truth on RelaySignal), the settings-screen API (`AudioLevels.Set`, `Scanner.ReducedMotion`), and checkpoint restore order (restore before the first frame).
- [ ] **Step 1: Write the docs, and copy the new route recording** with `marks.json`.
- [ ] **Step 2: Run** `python3 tools/check_aurum.py` → "Aurum source checks passed". Run `git diff --check`.
- [ ] **Step 3: Update Progress, then commit** with the message "Document level buses, the roll call, neglect and the scan prototype".
