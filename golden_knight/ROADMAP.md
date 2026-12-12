# Aurum roadmap

**Current milestone — Foundry to Aegis.** Boxwrench can walk through the courtyard arch, approach the relay and return in one continuous Unity scene. This is a playable interpretation of chapter 04. The [story and style guide](../docs/boxwrench.md) distinguishes published events from our choices.

## Candidate 9e75b17

Use `Aurum-9e75b17-Linux.tar.gz` to play or `Courtyard-9e75b17-source.zip` to edit. Local archives are optional in Git checkouts. See [build and test instructions](../docs/development.md) and [runtime ownership](../docs/architecture.md).

| Area | Evidence | Limits |
| --- | --- | --- |
| [Boxwrench V7](v7/README.md) | 39 bones, four clips, [procedural turns](validation/BX77-turn.mp4) | Flat-floor foot placement. No cloth collision solver. |
| [Foundry](Courtyard/README.md) | Arrival, return, obstacles, three camera orbits and pose transitions passed. | Hands-on movement and listening review remain open. |
| [Relay hall](validation/relay.jpg) | [Seven route assertions](validation/relay.txt) cover entry, proximity, collision and return. | The signal reacts to distance. A chest response and a transmission sequence are still design ideas. |
| [Performance](validation/README.md) | Recorded 1080p and 1440p window timings for the earlier courtyard. | Repeat for this build before drawing conclusions about the second room. |

## Next review

1. Walk from spawn to the dais and back. Orbit at both jambs and check for camera clipping, cape intersections and foot sliding. Compare Lore and Rain from inside the hall.
2. Measure window intervals at the arch and inside the chamber on the R9700. Compare p95 with the earlier 60 Hz courtyard baseline.
3. Coordinate the indoor sound transition with the audio workstream. Listen across the threshold in both directions.
4. Review the chapter 04 interpretation before adding reactor synchronization. Decide whether the relay stays active when BX-77 leaves.

## Later work

Test crouching and long strides. Compare the Blender column against procedural geometry before wider adoption. Extract shared layout data when additional rooms need the same lamps, collision or weather boundaries. Keep source checks in CI and GPU timing on known hardware.
