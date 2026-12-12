# Handoff · diagnostic vision, levels and restore

For the runtime owner. The audio branch added four level buses, restore-safe story cues, the opening roll call, a failing lamp and motor, and a look-and-sound prototype of diagnostic vision. Each piece reads runtime state and writes nothing back. This page lists what the runtime side needs to supply or call to finish them. The [experience brief](player-experience.md#first-diagnostic-vision-prototype) sets the goal.

## What exists

Press V to tap-toggle diagnostic vision, or hold it for as long as you need. In the relay hall, each station feed is traced from the station front, along the floor conduit, to the lock. A dead feed shows a dim dashed line and a pulsing ✕ above its station, with a short digital stutter every 1.5–3 s. A live feed carries chevrons and a quiet tone toward the lock at 1.2 m/s. A ring on the lock's face lights one notch per live feed. The screen tints green and gains scanlines outside the central quarter of the view; BX-77's optic stays crimson. Shape, motion and sound carry the state as well as colour. Reduced motion stills the chevrons and the pulse.

It changes nothing in the world. It shows `RelaySignal.Records` and nothing else.

## Next for runtime

1. **A real fault.** Today a feed is "dead" only because its record is unread. A real fault needs a source of truth for the scan to read. Suggested API on RelaySignal: `public int Breaks` (a bitmask like Records) and `public Vector3 BreakAt(int feed)`, the last powered junction. DiagnosticScan places its ✕ at the station today. Once `BreakAt` exists it should move to that junction.
2. **Reroute.** The brief's loop: the player follows the conduit to the break and uses the existing F interaction there to reroute power. Then a pulse travels to the station, its mechanism engages and its status changes. The scan already draws the travelling pulse and plays its tone. A reroute only needs to clear the bit in `Breaks`.
3. **Which route is power?** DiagnosticScan follows the floor conduits in RelayHall.cs (station front at z = 22.45 → (x, 25.38) → centre), copied from there. The record pulse the player sees, though, rises along `RelaySignal.circuits`: the overhead cable from the station crest to the ceiling hub (UpperWorks.cs), which never reaches the lock. Choose the canonical route. If it is the floor, expose the conduit points from RelayHall so the scan reads rather than copies them. If it is overhead, the scan should follow `circuits` and the lock ring moves to the hub.
4. **The altar step.** After both reads, the lock still waits for the hilt (`HasKey`). A third scan state could mark the right altar as the missing link. Ask before adding it, because it could give the puzzle away.
5. **Tag new sources.** Every AudioSource must go through `AudioLevels.Tag(source, bus, baseVolume)`. Then write `GetComponent<LeveledSource>().Base`, never `volume`. ChapterFilm already does this. The audio check allowlists two untagged runtime sources, `Aurum` and `Counterweight` in SovereignLift. Tag them on `Bus.World` (or Signal for the echo voices) and delete `RuntimeSources` in AudioCheck.cs.

6. **Controls line and gating.** Add "V scan" to the in-game controls line (Phosphor.cs). V works everywhere today, including during films and lift transit; tell the audio side if it should be gated like F (`!Film.Playing`).

## Settings screen

| Call | Range | Persisted as |
| --- | --- | --- |
| `AudioLevels.Set(Bus.Steps / World / Signal / Scan, level)` | 0–1, default 1 (values above 1 clamp to full) | PlayerPrefs `Aurum.Level.<Bus>`, whole percent |
| `AudioLevels.Level(bus)` | Read back as 0–1 | — |
| `DiagnosticScan.ReducedMotion = true/false` | bool | PlayerPrefs `Aurum.ReducedMotion` |
| Master volume, M, minus and plus | Already in AudioBoot | `Aurum.MasterPercent` |

`Set` saves PlayerPrefs on every call, so call it when a slider is released rather than every frame of a drag. Automated runs (`AudioBoot.Automated`) never write PlayerPrefs. ChapterFilm narration currently uses Signal. If narration needs its own slider, add `Bus.Voice` to the enum: everything else follows.

## Checkpoint restore order

Restore `RelaySignal` (Records, Linked, HasKey) **before the first frame** that the audio components run. CueLatch adopts whatever state it first sees, without a sound. So a restored game starts linked and quiet, and only later changes are voiced. Poll also skips the roll call when any progress exists. If restore happens later, after a loading screen for instance, the latch voices the restored records as new reads. In that case call a reset hook before restoring. RelayVoice has none yet; ask the audio side.

## Narration and the beds

The handoff asks for narration clarity against H3, the lift and rain. Soundscape already exposes `Soundscape.Swell` (a decaying rain multiplier the roll call uses). Ducking the World bus by about 6 dB while `ChapterFilm` narration plays would be a small change on the audio side. Say if you want it.
