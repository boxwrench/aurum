# Aurum roadmap

**Current milestone — Aegis Goes Quiet.** The playable route now continues from the relay through rain to a processional bridge and arch, down to six echoes and a memory of the Schiltron Sovereign. Each chapter should let players discover a part of the lore through an action. This remains a playable interpretation of chapter 04. The [story and style guide](../docs/boxwrench.md) distinguishes published events from our choices.

## Sovereign awakening · local build 0eedb3b

[Compare the awakening with the earlier galleries](review.html#awakening). Each strike turns one wheel and lights drifting dust behind the span. After the memory film the lamps fade, leaving a short pause before the eye wakes.

Playtest the reveal from an offset approach and listen to the film handoff. Check whether players follow the last wheel back to the eye. Next, review Boxwrench’s weight on starts and stops alongside the planted turns.

## Sovereign galleries · local build aeffb3f

[Watch the rail and galleries](review.html#galleries). Six brass indicators pair the near rail with the distant viaducts. A pulse travels out and back on each strike. After the memory film the lamps dim as the scanner turns.

For the next playtest, watch from both ends of the rail. Can a player follow the last reply across the gap and notice when the eye changes direction? Check the delay before the sixth strike with sound on.

## East feed · included from 592030b

[Watch the repair](review.html#repair) or [review the automated checks](validation/repair-checks.txt). BX-77 can now trace the east fault, imprint the hilt and close the wall switch. The pulse leads back to a newly readable station. The west record works before or after the repair.

Next, run the [blind playtest](../docs/player-experience.md#east-feed-playtest). Check whether the player notices the unlit console, finds the junction and returns to read the record without coaching. Listen for both new lines against the hall ambience before tuning the mix.

## Echo sequence · public preview

[Review the echo sequence](review.html#echo). After linking the relay, return past spawn and descend the lift. Cross the bridge and arch to the lower rail. F starts six echo lights; the end memory film follows, then a giant recessed red scanner passes across the monument. F while still opens the supplied image; F again closes it. The upper relay state persists through the trip. The [e1ca020 Linux checks](validation/echo-checks.txt) cover the extracted player, all three film decodes and both record orders.

Three silent-picture WebM clips use separate optional H3 `*.fx.wav` and narration `open.wav`, `send.wav`, `end.wav` stems in StreamingAssets. Space skips a film and H toggles captions. Review caption sync, missing-stem fallback and the mix by ear. Recorded lines — open — “At this hour, six Keeps used to answer.”; send — “Earth. This is Aegis. You still have time.”; end — “Six echoes. All of them mine.” Revise after story and audio review.

## Earlier preview · 487d599

[Review the seal and throne](review.html#throne) · [Checks](validation/throne-checks.txt). E draws or stows. Read both amber stations with F. Press F at the right altar to imprint the hilt. Stop at the central lock with the sword stowed and press F to connect. Space skips the shot. Return through the rain past spawn to board the lift. Both record orders passed, including the packaged west-first skip. Next, watch a new player find the altar and check whether the connection reads clearly without hints. Review mouse recapture and the mix by hand.

## Earlier preview · 91a883a

[Key, express lift and parallax](review.html#keep) · [Route evidence](validation/keep-checks.txt). Review the E then F prompt, cut and skip, automatic boarding, and the new matte from both sides of the railing. Compare the in-engine shots with local H3 tests before deciding whether to use rendered inserts.

## Earlier preview · 1c626af

[The Sovereign descent](review.html#sovereign) and [round-trip checks](validation/sovereign-checks.txt). The creator requested a post-link route to the chapter 02 image. The 256 m lift and an archive overlook now extend the slice. Observe whether players double back past spawn, notice the descending chevrons and recognize the view as a memory. Review this before adding another destination.

## Upper hall preview · 7035d87

[Upper gallery and quieter playback](review.html#vault) · [Validation log](validation/vault-checks.txt). Test whether the station pulse draws attention to the overhead dial during an uncoached run. Review the quieter mix and repeat live timings with the new geometry. The browser chapter concept for boxwrench.dev remains a future experiment.

## Movement preview bc38a4b

[Matched clips](review.html#movement) and [checks](validation/motion-bc38a4b.txt) cover braking, reversals, stationary visor tracking and orbit clearance. First-play review, listening and live window timing remain open for this preview.

## Candidate b2056c1

Use `Aurum-b2056c1-Linux.tar.gz` to play or `Courtyard-b2056c1-source.zip` to edit. Local archives are optional in Git checkouts. See [build and test instructions](../docs/development.md) and [runtime ownership](../docs/architecture.md).

| Area | Evidence | Limits |
| --- | --- | --- |
| [Boxwrench V7](v7/README.md) | 39 bones, four clips, [procedural turns](validation/BX77-turn.mp4) | Flat-floor foot placement. No cloth collision solver. |
| [Foundry](Courtyard/README.md) | Arrival, return, obstacles, five camera orbits and pose transitions passed. | Hands-on movement and listening review remain open. |
| [Relay hall](validation/chapter-hall.jpg) | [Route checks](validation/chapter.txt) cover failed activation, both records, the dais and return. | The reply is provisional. No save across sessions. |
| [Foundry audio](../audio/README.md) | [Combined checks](validation/chapter.txt) cover live rain, boot contacts, relay timing and the mix. | First mix pending listening. |
| [Performance](validation/README.md) | Seven views measured at 1080p and 1440p including the hall and dais before and after linking. | Both R9700s shared a busy desktop. Repeat on an idle host. |

## Next milestone · Validate the expanded vertical slice

Keep chapter 04 focused on the Foundry, relay hall, processional bridge and Sovereign archive until a first-time player can investigate the silence, restore the path and explain the reply and echoes without coaching. This is a target duration. See the [experience brief and playtest sheet](../docs/player-experience.md).

| Order | Work | Evidence for review |
| --- | --- | --- |
| 1 · Immediate | Weight, responsiveness and camera | Compare starts, braking, reversals and cape settling with the approved planted pivot. Check both doorway edges. |
| 2 · Immediate | Arrival and onboarding | Observe an uncoached player discovering the arch and noticing the failed roll call. The roll call now plays after the opening film in a new game: six pings, each followed by line hiss. |
| 3 | Environmental storytelling | Show the former purpose of the machinery and the effects of neglect before adding explanatory text. A far lamp now fails in crackling bursts and a wall motor stalls; judge them by ear. |
| 4 | Diagnostic vision | Test one traceable fault with readable power flow and a non-color cue. The look-and-sound prototype is on V; the real fault and reroute are runtime work ([diagnostic vision](../docs/diagnostic-vision.md)). |
| 5 | Engineering interaction | Restore one feed, show the change across the room and verify both station orders. |
| 6 | Accessibility and persistence | Exercise settings, checkpoint restore and a clean restart. Design cues for accessibility from phase one. Four audio level buses, reduced motion and restore-safe story cues exist in code; a settings screen and checkpoint save do not. |
| 7 · After review | Narrative expansion | Select the next location using first-play observations and the published story. |
| Continuous | Performance and distribution | Recheck frame pacing on idle hardware, test extracted builds and update the offline review page. |

## Current candidate review

Use the [implementation plan and working method](../docs/IMPLEMENTATION.md) for specific files, checks and review delivery.

| Priority | Work | Completion evidence |
| --- | --- | --- |
| 1 | Play both orders with physical controls | Both scripted routes passed. Check physical F input and doorway camera by hand |
| 2 | Recheck timing on an idle desktop and watch the transition in motion | Check for hitches during the opening itself. The [measurements](validation/chapter.txt) cover settled views |
| 3 | Review the integrated soundscape | Confirm shelter, station feedback, lock activation and reply timing in the [recorded run](../audio/chapter-route.ogg). Listen across the threshold in both directions. The [slice recording](../audio/slice-route.ogg) adds the failing lamp, the stalled motor and diagnostic vision. |
| 4 | Validate films and narration | Confirm all three WebM pictures render in the packaged player; check optional H3 and narration stems, Space skip, H captions, timeout and sync. The narrator stems now exist and load in the descent check; judge the voice by ear ([preview](../audio/narration-preview.ogg)). |
| 5 | Review story clarity | A first-time player can describe what failed, what BX-77 recovered, who answered and what the six echoes mean. Record confusing prompts and retest. |
| 6 | Sign off on the candidate | Record exact build hash and checks after final validation; preserve the previous package. |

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

The [ink and punch pass](../lookdev/README.md#december-2026-pass--ink-and-punch) draws depth-normal contour lines and stepped, tear-free shading on the masonry, for about 0.22 ms per frame on the R9700 bench.
