# Aurum handoff

Start with the [implementation plan and working method](IMPLEMENTATION.md). First review the [recorded mix](../audio/chapter-route.ogg). Next, observe a first-time player using F and ask what BX-77 sent and why. Check both doorway edges by hand.

## Current build · 487d599

[Review the seal and throne](../golden_knight/review.html#throne) · [Checks](../golden_knight/validation/throne-checks.txt). E draws or stows. Read both amber stations with F. Press F at the right altar to imprint the hilt. Stop at the central lock with the sword stowed and press F to connect. Space skips the shot. Return through the rain past spawn to board the lift. Both record orders passed, including the packaged west-first skip. Next, watch a new player find the altar and check whether the connection reads clearly without hints. Review mouse recapture and the mix by hand.

## Earlier preview · 91a883a

[Latest review and H3 first frames](../golden_knight/review.html#keep). Mouse look is captured by default. Tab releases or recaptures, left click recaptures. Read both records with F. Stop at the dais, E to present the key, F to connect and Space to skip the shot. E also stows a key presented elsewhere. Walk through the automatic doors after returning through the rain. At the rail F opens the original memory. F closes it. Walk back and press F to ascend.

East-first passed the cutscene and west-first skipped it in the extracted build. Check actual mouse capture after switching windows, stopping at the dais, off-axis boarding, the speed of the drop, and the new depth layers by hand. The H3 pack has shot notes. No local video generation has run. Audio timing and performance results below predate this candidate.

## Earlier build · 1c626af

[The Schiltron Sovereign](../golden_knight/review.html#sovereign) adds an optional return through the rain after activation. Follow the chevrons at the far end, F to descend, walk to the rail, F to inspect the illustration, F to close it and F at the car to return. Both station orders passed scripted round trips, including the extracted west-first run. Test discoverability, the camera when boarding from the side, and the quieter lift audio by ear. The lower gallery uses a still memory behind a 3D overlook. Its location and depth are staging choices.

## Previous build · 7035d87

Use the [upper hall preview](../golden_knight/review.html#vault). Hold RMB and move up to inspect the overhead rigging and the two indexed rings. The volume keys are minus, plus and M. Confirm the quieter default and saved volume by ear, check orbit return near a wall and observe whether the player follows the pulse unaided. Automated gain and route checks passed. Earlier audio recordings and frame intervals predate the new overhead geometry. Browser delivery on the lore site is deferred.

## Motion preview · bc38a4b

Open [the movement comparison](../golden_knight/review.html#movement). Extract `Aurum-bc38a4b-Linux.tar.gz` and run the player inside. Check whether braking before the planted half turn feels responsive, whether the cape settles naturally, and whether orbit recovery through the arch feels smooth. Test a pause beside an unread console. Both station orders and the extracted west-first route passed offscreen. Audio and live timing evidence below still belongs to b2056c1. Obtain first-play observations before revising onboarding.

## Current state

The current playable study is **Aegis Goes Quiet**, a chapter 04 interpretation. Walk from the Foundry through the arch, recover both records in either order in the relay hall, then activate the dais and wait for the reply. The link remains open until restart. Walk back through the same arch to return. The approved dais design is in the playable build and the local review page.

The user likes the planted turns for their deliberate, RoboCop-like weight, with the helmet leading the turn and the mass following. Keep that movement reference. Audio is a separate workstream on `feature/audio-environment`. Coordinate with its agent before integrating any sound changes.

## Review and reproduction

Codex CLI links are unreliable for this user. Update this local HTML page with new previews and open it directly.

```sh
xdg-open /ai/wrong-stack/golden_knight/review.html
```

It includes a 67.2-second recording with five listening cues, room states, relay optics, march and turn studies, material comparisons, and links to the playable Linux build and Unity source. Play with WASD, Shift, and right mouse. Press F at both amber stations in either order, then F at the dais and wait. L compares palettes, H hides hints, and Esc exits.

The Linux archive is `golden_knight/Aurum-b2056c1-Linux.tar.gz`. Extract it, then run `Aurum-b2056c1/Aurum.x86_64`. The R9700 build passed both station orders from spawn ([evidence](../golden_knight/validation/chapter.txt)). The extracted archive passed a separate windowed smoke check. The relay route can be repeated in a visible window with `-aurumRelay`. See [development instructions](development.md#verify-the-relay-hall). The build also has a courtyard smoke check and window-pacing mode. Use the exact build and notes recorded in validation before treating timing data as current.

## Worktree and shared changes

The combined worktree is `/ai/wrong-stack/.worktrees/audio`, branch `feature/audio-environment`. It includes the narrative branch through a9525c5. Use the combined branch for follow-ups. The playable build is `b2056c1`. The shared `/ai/wrong-stack` `main` checkout has many dirty, uncommitted feature and documentation changes, including the relay room, review page, validation captures, and current docs. Do not reset, checkout over, or replace those files. Inspect `git status` before editing. Use `git worktree list` and `git log -1 feature/audio-environment` to locate the latest snapshot. Keep local archives beside the review page in the shared checkout.

## Next steps

Work toward the [10–15 minute vertical slice](player-experience.md) in the existing two spaces. Capture a first-play baseline before changing the introduction. The first movement and camera pass awaits hands-on review. Onboarding follows. Defer another room until the chapter review. The diagnostic scanner and checkpoints remain proposals.

1. Read the local review page and play the extracted build end to end. Manually check west-first and east-first activation, the threshold from both directions, both jamb camera orbits, foot placement, cape intersections, and the Lore/Rain comparison in the hall.
2. Review whether the reply and record prompts communicate the chapter clearly. Treat story details as a playable interpretation. Keep the published lore separate.
3. Coordinate the audio agent on the indoor transition. Listen while crossing the threshold both ways and through a rain loop boundary.
4. Work in an isolated worktree based on `feature/audio-environment`. Keep the b2056c1 candidate available for comparison. Use a new archive name for the next build.

See [the roadmap](../golden_knight/ROADMAP.md), [validation notes](../golden_knight/validation/README.md), and [Boxwrench direction](boxwrench.md) for more context.
