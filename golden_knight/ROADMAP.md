# Aurum roadmap

**Current milestone — Aegis Goes Quiet.** Boxwrench recovers two records and opens a signal path to the past. Each chapter should let players discover a part of the lore through an action. This is a playable interpretation of chapter 04. The [story and style guide](../docs/boxwrench.md) distinguishes published events from our choices.

## Candidate a5a33af

Use `Aurum-a5a33af-Linux.tar.gz` to play or `Courtyard-a5a33af-source.zip` to edit. Local archives are optional in Git checkouts. See [build and test instructions](../docs/development.md) and [runtime ownership](../docs/architecture.md).

| Area | Evidence | Limits |
| --- | --- | --- |
| [Boxwrench V7](v7/README.md) | 39 bones, four clips, [procedural turns](validation/BX77-turn.mp4) | Flat-floor foot placement. No cloth collision solver. |
| [Foundry](Courtyard/README.md) | Arrival, return, obstacles, three camera orbits and pose transitions passed. | Hands-on movement and listening review remain open. |
| [Relay hall](validation/phosphor-hall.jpg) | [Route checks](validation/phosphor.txt) cover failed activation, both records, the dais and return. | The reply is provisional. No save across sessions. |
| [Performance](validation/README.md) | Recorded 1080p and 1440p window timings for the earlier courtyard. | Repeat for this build before drawing conclusions about the second room. |

## Next review

1. Walk from spawn to the dais and back. Orbit at both jambs and check for camera clipping, cape intersections and foot sliding. Compare Lore and Rain from inside the hall.
2. Measure window intervals at the arch and inside the chamber on the R9700. Compare p95 with the earlier 60 Hz courtyard baseline.
3. Coordinate the indoor sound transition with the audio workstream. Listen across the threshold in both directions.
4. Review the chapter 04 interpretation before adding reactor synchronization. Review whether players understand who answered and what the signal carries.

## Later work

Test crouching and long strides. Compare the Blender column against procedural geometry before wider adoption. Extract shared layout data when additional rooms need the same lamps, collision or weather boundaries. Keep source checks in CI and GPU timing on known hardware.
