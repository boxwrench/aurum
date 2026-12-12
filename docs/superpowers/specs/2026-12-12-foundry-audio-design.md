# Foundry audio environment · design

**Status:** proposed, awaiting approval · **Branch:** `feature/audio-environment` (from `feature/window-pacing` at 4b74940) · **Date:** 12 December 2026

## Intent

Make the courtyard and relay hall sound like chapter 04 of the lore, "Aegis goes quiet." BX-77 walks alone through a damaged, partly operational Citadel Keep, rain coming through breaches, most machinery dark, while a distant relay answers his chest reactor.

The user's brief: *everything about the character is mass. The mass of his mission, his determination, the weight of consequence. It is the solemn resignation of defiance in the face of ultimate failure, because this is the mission.*

## Goals

- Every footfall carries weight: a heavy metal impact in a large hall, varied so the march never repeats.
- The keep sounds huge, wet and mostly dead, with a few systems still running: lamps, a steam vent, cooling pipes.
- The Hex-Lock reactor and the relay are the emotional spine. The reactor pulses throughout. The relay answers faintly from the start, then fully and in step as BX-77 reaches it.
- Shelter is audible. Open courtyard rain is dense. The relay hall hears it through the structure.

## Non-goals

- No music. The pulse and the space do a score's work (lore: monumental, precise, lonely, restrained; "the loudest systems went quiet").
- No voice or dialogue, no UI sounds, no new gameplay.
- No Unity AudioMixer asset. Mixers cannot be created from code, and the project builds its scene at runtime.

## Anti-goals

These would count as failures even if the system works:

- Light, tinny, busy or triumphant sound.
- Gong-like rings. This is why hand-synthesised impacts were rejected.
- Audible loop seams.
- Footsteps out of step with the boots, or a reactor out of step with the visible relay pulse.

## Constraints

- Unity 6000.0.85f2, built-in renderer. The scene is built in code: `Yard.Build`, `RelayHall`, `Courtyard.Start`.
- `Storm.cs` owns the current synthesised rain AudioSource on the camera. `FoundryBench` reads that clip for its `RAIN_AUDIO` check. `Courtyard`, `Storm`, `FoundryBench` and `RelaySignal` belong to the runtime workflow, which another agent is changing in parallel. The audio work edits **none** of them. It only reads public state and named objects.
- Reviewing by ear is the user's job. Automated checks can only prove timing, levels, seams and wiring.
- Stable Audio 3 outputs are covered by the Stability AI Community License: outputs are owned by the user, commercial use is free under US $1M annual revenue with registration, and it asks for "Powered by Stability AI" attribution. Its outputs must not be used to train another foundation model.

## Approaches considered

| Approach | Trade-off | Outcome |
| --- | --- | --- |
| A. Generate all audio in code at startup | No assets, but hard to review, and impacts sounded synthetic | Rejected |
| B. Offline library, placed and mixed by Unity | Reviewable by ear before integration, small files, Unity adds space and timing | **Chosen** |
| C. Recorded CC0 libraries | Most realistic, but heavy sourcing and provenance work | Kept as a fallback for single layers |

Within B, the listening spike settled the sources:

- **Stable Audio 3 Small-SFX** for acoustic, physical sounds. It generates about 1 s per clip on the R9700.
- **Hand synthesis** for electrical and signal sounds. Synthesised impacts sounded like a gong. Synthesised hum and pulse sounded right.

## Sound set (user's picks)

| Role | Source files (spike) | Use |
| --- | --- | --- |
| Footfall pool | all `footfall_metal_*` and `footfall_echo_*` (12) | One per foot contact, random without immediate repeat |
| Armour pool | all `armour_dense_*` and `armour_creak_*` (12) | Layered on some steps, stops and turns |
| Draw | `draw_switch_s77077`, `draw_grind_s1977` | E: draw and stow |
| March | `march_s7`, `march_s77` | Mined for extra footfall variants (see builder calls) |
| Hex-Lock reactor | synth `reactor_pulse` (one 2.513 s period) | Always on, on the knight |
| Relay answer | synth relay pulse (body) + SA3 `relay_answer_s77` (boom), synth-heavy balance | At the hex lock, half a period after the reactor |
| Rain, open | SA3 `rain_open_s707` | Courtyard bed |
| Rain, sheltered | SA3 `rain_steel_s77` | Relay hall bed, and detail near walls |
| Keep ambience | SA3 `keep_ambience_s1977` | Everywhere, quiet |
| Steam vent | SA3 `steam_vent_s1977` | 3D, at each `Steam` flare |
| Lamp | synth `lamp_buzz` | 3D, at each `Amber` lamp light |
| Pipes cooling | SA3 `pipe_ticks_s1977` | Sparse 3D one-shots |
| Terminal | synth "dial-up" (spike `rain_near_loop`) | Relay hall console, only while the relay is active |

## Design

**Asset preparation** (offline, scripted, repeatable). This step trims silence and normalises loudness per role. Footfalls and armour peak at -3 dBFS, the round-1 footfall clip is fixed, and beds sit at a common RMS. Beds and the steam vent loop with an equal-power crossfade. Electrical sounds are rendered locked to the relay period. The output is 48 kHz WAV under `Assets/Resources/Audio/`, with an `AssetPostprocessor`: short SFX decompress on load, beds stream as Vorbis. The prep script and its inputs stay in `audio/`, so the set can be regenerated.

**Runtime.** Three new scripts beside the existing ones. A `[RuntimeInitializeOnLoadMethod]` bootstrap waits until `Courtyard` has built the knight, camera and yard, then adds the components. No existing script has to call it.

- `Footfalls.cs`, on the knight.
  - Each frame it measures the height of the `Boot.L` and `Boot.R` bones above the floor. A contact fires when a boot comes down below a low threshold after having risen above a lift threshold. The hysteresis stops it double-firing.
  - This works the same for the walk and run clips and for `PivotMotion` turn steps, because it reads the final pose.
  - Gain follows speed. Running plays shorter and slightly brighter variants.
  - An armour clip layers on about one step in three, on every stop and on turn starts.
  - Draw and stow play their two takes.
- `Soundscape.cs`, on the camera.
  - It builds the beds: keep ambience, plus open and sheltered rain crossfaded by position. Open covers the courtyard. Sheltered applies past the threshold at z ≈ 19.7, with a blend through the arch.
  - It attaches 3D emitters to every `Steam` flare and `Amber` light, and schedules pipe ticks at random nearby points.
  - It places the hall reverb with `AudioReverbZone`: a long decay, about 4–5 s, in the courtyard and longer in the relay hall.
  - It drives the reactor and relay (below) and the terminal.

**Reactor and relay sync.** `RelaySignal` brightens with `cos(Time.time * 2.5)`, which peaks every 2π/2.5 = 2.513 s.
- `Soundscape` schedules each reactor pulse with `AudioSource.PlayScheduled` at the DSP time of the next visual peak. It reschedules every period instead of looping, so it can't drift.
- The relay pulse plays half a period later at the hex lock (0, 2.8, 28.62). Its gain follows `RelaySignal.Response`, with a faint floor so the relay is heard answering from the courtyard.
- The SA3 boom marks the moment the relay wakes, when Response first passes about 0.05. While Response is near 1, it repeats every fourth pulse.
- The terminal fades in when Response passes 0.9, and out when BX-77 leaves.

**Old rain loop.** `Soundscape` mutes `Storm`'s synthesised rain source (volume 0) and puts all its own sources on child objects, so `FoundryBench`'s `RAIN_AUDIO` check still finds and passes on the old clip. Retargeting that check to the new rain bed is a handoff note for the runtime workflow, not an edit here.

**Credits.** Add `audio/NOTICE` with the Stability notice text, and a "Powered by Stability AI" credit in the README and the player README.

## Verification

- **Automated, in the existing bench style.** A new `AudioCheck.cs` activates with `-aurumAudio`. It rides along with the existing `-aurumRelay` route, which already walks spawn → hall → back, so `FoundryBench` needs no changes. It checks:
  - Clips load and sources play.
  - Footstep count over a scripted 10 m walk matches the cadence.
  - Each footstep fires within 1 frame of the boot reaching the floor.
  - Reactor pulses land within 10 ms of the visual peak, measured by DSP schedule against `Time.time`.
  - Rain zone weights are correct at spawn, the arch and the hall.
  - No clipping on the listener: an `OnAudioFilterRead` peak meter below 0 dBFS.
- **Route recording for the user.** The audio route writes the listener output to a WAV file covering spawn → arch → relay → back. The user reviews it and plays the build by ear.
- The existing route, relay and review checks still pass.

## Builder calls (settle without the user; listed for review)

- Extra footfall variants are sliced from `march_s7` and `march_s77` at their transients, because the user liked those takes. Slices that carry overlapping steps are dropped.
- Draw plays `draw_switch_s77077` and stow plays `draw_grind_s1977`.
- Exact levels, reverb decay and zone blend distances are tuned against the route recording.

## Open with the user

- Commercial intent. The licence asks for registration with Stability for commercial use. For now this only affects the README note.
