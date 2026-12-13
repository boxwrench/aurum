# Aurum handoff

Start with the [implementation plan and working method](IMPLEMENTATION.md). The current follow-up is the archive descent: cross the processional bridge and arch, call six echoes from the lower rail, watch the end film, see the red scanner sweep, then inspect the supplied memory while still.

## Playable build · e1ca020

[Open the local review page](../golden_knight/review.html#echo) with `xdg-open /ai/wrong-stack/golden_knight/review.html`. The route follows the linked relay chapter back through rain to the lift. The new bridge and arch frame the descent. At the lower rail, F starts six spatial replies. The `end.webm` memory film follows the sixth echo; then the giant recessed red scanner sweeps across the monument. Press F at the rail while still to open the original memory image; F closes it. Return to the car and press F to ascend. Space skips films; H toggles captions. Optional narration and H3 soundscape are separate stems, so absence of a stem should not block play.

### Narration cues

- `open.wav`: “At this hour, six Keeps used to answer.”
- `send.wav`: “Earth. This is Aegis. You still have time.”
- `end.wav`: “Six echoes. All of them mine.”

These are now rendered in BX-77's vocoded narrator voice ([narrator](../audio/README.md#narrator-voice)); the player loads all three. Change a line in `audio/narration.json` and rerun `audio/narrator.py render`. Keep them short, with space around the H3 effects. The [Linux route log](../golden_knight/validation/echo-checks.txt) shows each film decoded through frame 123 with both stems loaded. Run the player with `-aurumDescent -aurumCinema -westFirst` to repeat that check. Review the audible balance, captions, skips and scanner timing by hand.

### Audio, look and diagnostic vision

Unified into `main` with the archive work. The game sound sits on four level buses (steps, world, signal, scan) under the master volume. A restored game starts quiet and voices only new progress. A new game opens with the failed roll call after the opening film. A far lamp fails in crackling bursts and a wall motor stalls. V taps on or holds diagnostic vision: dashed feeds with ✕ where power stops, chevrons and a travelling tone where it flows, and a lock ring notch per live feed. The ink and punch pass draws depth-normal contours ([look development](../lookdev/README.md)). Runtime follow-ups are in the [scan handoff](handoff-scan.md); listen to the [slice recording](../audio/slice-route.ogg).

## Earlier preview · 91a883a

[Latest review and H3 first frames](../golden_knight/review.html#keep). Mouse look is captured by default. Tab releases or recaptures, left click recaptures. Read both records with F. Stop at the dais, E to present the key, F to connect and Space to skip the shot. E also stows a key presented elsewhere. Walk through the automatic doors after returning through the rain. At the rail F opens the original memory. F closes it. Walk back and press F to ascend.

East-first passed the cutscene and west-first skipped it in the extracted build. Check actual mouse capture after switching windows, stopping at the dais, off-axis boarding, the speed of the drop, and the new depth layers by hand. The H3 pack has shot notes. No local video generation has run. Audio timing and performance results below predate this candidate.

## Earlier build · 1c626af

[The Schiltron Sovereign](../golden_knight/review.html#sovereign) adds an optional return through the rain after activation. Follow the chevrons at the far end, F to descend, walk to the rail, F to inspect the illustration, F to close it and F at the car to return. Both station orders passed scripted round trips, including the extracted west-first run. Test discoverability, the camera when boarding from the side, and the quieter lift audio by ear. The lower gallery uses a still memory behind a 3D overlook. Its location and depth are staging choices.

## Previous build · 7035d87

Use the [upper hall preview](../golden_knight/review.html#vault). Hold RMB and move up to inspect the overhead rigging and the two indexed rings. The volume keys are minus, plus and M. Confirm the quieter default and saved volume by ear, check orbit return near a wall and observe whether the player follows the pulse unaided. Automated gain and route checks passed. Earlier audio recordings and frame intervals predate the new overhead geometry. Browser delivery on the lore site is deferred.

## Motion preview · bc38a4b

Open [the movement comparison](../golden_knight/review.html#movement). Extract `Aurum-bc38a4b-Linux.tar.gz` and run the player inside. Check whether braking before the planted half turn feels responsive, whether the cape settles naturally, and whether orbit recovery through the arch feels smooth. Test a pause beside an unread console. Both station orders and the extracted west-first route passed offscreen. Audio and live timing evidence below still belongs to b2056c1. Obtain first-play observations before revising onboarding.

## Retained direction

The user likes planted turns for their deliberate, RoboCop-like weight, with the helmet leading and the mass following. Preserve that reference and the approved relay dais. Keep the Sovereign image as a separate supplied memory, distinct from the playable monument and film.

## Review and reproduction

Codex CLI links are unreliable for this user. Update this local HTML page with new previews and open it directly.

```sh
xdg-open /ai/wrong-stack/golden_knight/review.html
```

It includes the echo sequence and local comparison media. Play with WASD, Shift, and right mouse. F is context-sensitive at relay stations, altar, lift and lower rail. H toggles hints and film captions; Space skips a film; Esc exits.

Use the candidate archive linked from the review page. Its final build identifier, route checks, film-decoder result and audio review are pending owner validation. Current code loads three silent-picture WebM clips and matching optional `*.fx.wav` H3 stems, plus optional `open.wav`, `send.wav`, and `end.wav` narration from `StreamingAssets`. Films have a 15-second timeout and Space skip. Actual movie rendering is still pending final validation; do not infer a pass from source or archive presence.

## Worktree and shared changes

`main` now holds the unified audio, look and archive work. Start new work from `main` in a worktree. Inspect `git status` before editing; preserve other work. Do not copy builds or report final checks until the owner finishes media validation and supplies the candidate hash.

## Next steps

1. Validate silent WebM decoding and visible playback for open, send and end films in the target Linux player. Confirm H captions, Space skip, audio stem timing, missing-stem fallback and the 15-second timeout.
2. Play the full round trip. Check the six call responses, scanner pass, film-to-still-memory handoff, F interaction while moving versus still, and lift return. Review the new bridge silhouette and arch approach.
3. Have a first-time player explain the six echoes, the scanner event and memory. Listen for narration clarity and masking against H3, lift, and rain beds; review creative wording before recording final voice stems.
4. Record the final build hash and exact checks only after these validations. Keep previous candidate archives for comparison.

See [the roadmap](../golden_knight/ROADMAP.md), [validation notes](../golden_knight/validation/README.md), and [Boxwrench direction](boxwrench.md) for more context.
