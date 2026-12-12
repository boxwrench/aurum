# Aurum roadmap

**Current milestone — Aegis Goes Quiet.** Boxwrench recovers two records and opens a signal path to the past. Each chapter should let players discover a part of the lore through an action. This is a playable interpretation of chapter 04. The [story and style guide](../docs/boxwrench.md) distinguishes published events from our choices.

## Candidate dc61498

Use `Aurum-dc61498-Linux.tar.gz` to play or `Courtyard-dc61498-source.zip` to edit. Local archives are optional in Git checkouts. See [build and test instructions](../docs/development.md) and [runtime ownership](../docs/architecture.md).

| Area | Evidence | Limits |
| --- | --- | --- |
| [Boxwrench V7](v7/README.md) | 39 bones, four clips, [procedural turns](validation/BX77-turn.mp4) | Flat-floor foot placement. No cloth collision solver. |
| [Foundry](Courtyard/README.md) | Arrival, return, obstacles, three camera orbits and pose transitions passed. | Hands-on movement and listening review remain open. |
| [Relay hall](validation/phosphor-hall.jpg) | [Route checks](validation/phosphor.txt) cover failed activation, both records, the dais and return. | The reply is provisional. No save across sessions. |
| [Foundry audio](../audio/README.md) | [Combined checks](validation/audio.txt) cover live rain, boot contacts, relay timing and the mix. | First mix pending listening. |
| [Performance](validation/README.md) | Recorded 1080p and 1440p window timings for the earlier courtyard. | Repeat for this build before drawing conclusions about the second room. |

## Next milestone · Validate the full chapter

Use the [implementation plan and working method](../docs/IMPLEMENTATION.md) for specific files, checks and review delivery.

| Priority | Work | Completion evidence |
| --- | --- | --- |
| 1 | Exercise both record orders and the full walk from spawn | Fresh east-first and west-first runs, duplicate and premature reads checked, physical F input and doorway camera reviewed |
| 2 | Measure the hall and activated dais | R9700 window intervals at 1080p and 1440p with matching courtyard controls and captured scene states |
| 3 | Review the integrated soundscape | Confirm shelter, station feedback, lock activation and reply timing in the [recorded run](../audio/route-recording.ogg). Listen across the threshold in both directions. |
| 4 | Review story clarity | A first-time player can describe what failed, what BX-77 recovered and who answered. Record any confusing prompts and retest changes. |
| 5 | Package the reviewed chapter | Extracted Linux player passes smoke testing. Source archive, hashes and the offline review page agree on the candidate. |

Preserve the approved planted turns and updated dais. Compare motion against the floor seams and keep the optical highlights readable behind the phosphor terminal.

## Proposed narrative progression

Chapter 04 is the first playable study. The following directions are proposals for future work, ordered by story chronology. Choose the next playable scene after reviewing the current chapter.

| Chapter | Player action to explore |
| --- | --- |
| 01 · Awakening | Bring the scanner online and identify the first service task. |
| 02 · The Schiltron Sovereign | Survey the linked Keeps and decide where the line needs support. |
| 03 · The Convergence Wars | Respond to a failed prediction by restoring a damaged relay. |
| 04 · Aegis Goes Quiet | Recover both records and open the path. Review the provisional answer before expanding it. |
| 05 · The Call to the Past | Choose what knowledge to transmit through the surviving path. |
| 06 · Signal Acquired | Trace the signal into the present and discover how it was received. |

## Supporting work

Test crouching, long strides, braking and cape clearance against the approved gait. Compare the Blender column before wider adoption. Extract common layout data when another room needs the same lamp, collision or weather boundaries. Keep source checks in CI and measure GPU performance on known hardware.
