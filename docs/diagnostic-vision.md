# Diagnostic vision and audio levels

Tap V to toggle diagnostic vision or hold it for a quick look. Trace the dead east feed with V at the console or wall junction. Press F at the altar to the right of the dais to imprint the hilt. With the sword stowed, stand still at the junction near the entrance and press F. Follow the amber pulse to the console. Read both stations in either order with F, then connect at the dais.

`RelaySignal.East` progresses from Offline to Traced only while scanning near the east console or junction. A distant scan leaves it offline. The altar can be visited before scanning. Closing rotates the contact and runs a pulse back toward the console. Repeated input during Closing cannot restart it. Online persists for the visit and the imprinted hilt still works at the dais.

The cross marks the fault. Once power returns, a continuous line runs to the console. Reading it is a separate action tracked by `RelaySignal.Records`. Use `-aurumVault` for rejection and recovery checks. Set `AURUM_REPAIR=1` and point `AURUM_STUDY` at a capture directory to record the switch sequence.

When adding an audio source, register it through `AudioLevels.Tag` and change its `LeveledSource.Base` level. The player applies the bus gain each frame.

## Settings API

| Call | Range | Persisted as |
| --- | --- | --- |
| `AudioLevels.Set(Bus.Steps / World / Signal / Scan, level)` | 0–1, default 1 (values above 1 clamp to full) | PlayerPrefs `Aurum.Level.<Bus>`, whole percent |
| `AudioLevels.Level(bus)` | Read back as 0–1 | — |
| `DiagnosticScan.ReducedMotion = true/false` | bool | PlayerPrefs `Aurum.ReducedMotion` |
| Master volume, M, minus and plus | Already in AudioBoot | `Aurum.MasterPercent` |

`Set` saves PlayerPrefs on every call, so call it when a slider is released rather than every frame of a drag. Automated runs (`AudioBoot.Automated`) never write PlayerPrefs. ChapterFilm narration currently uses Signal. If narration needs its own slider, add `Bus.Voice` to the enum: everything else follows.
