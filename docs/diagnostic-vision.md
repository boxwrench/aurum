# Diagnostic vision and audio levels

Press V to trace the feeds to the lock. The display reads the recorded stations from `RelaySignal.Records`. The visible breaks illustrate the state of the line. A playable repair and a settings screen are future work.

When adding an audio source, register it through `AudioLevels.Tag` and change its `LeveledSource.Base` level. The player applies the bus gain each frame.

## Settings API

| Call | Range | Persisted as |
| --- | --- | --- |
| `AudioLevels.Set(Bus.Steps / World / Signal / Scan, level)` | 0–1, default 1 (values above 1 clamp to full) | PlayerPrefs `Aurum.Level.<Bus>`, whole percent |
| `AudioLevels.Level(bus)` | Read back as 0–1 | — |
| `DiagnosticScan.ReducedMotion = true/false` | bool | PlayerPrefs `Aurum.ReducedMotion` |
| Master volume, M, minus and plus | Already in AudioBoot | `Aurum.MasterPercent` |

`Set` saves PlayerPrefs on every call, so call it when a slider is released rather than every frame of a drag. Automated runs (`AudioBoot.Automated`) never write PlayerPrefs. ChapterFilm narration currently uses Signal. If narration needs its own slider, add `Bus.Voice` to the enum: everything else follows.
