# Aurum roadmap

**Current milestone** — The rain courtyard is playable on Linux x86-64. Keep one knight, one courtyard and one continuous route until movement and performance are measured. The [development guide](../docs/development.md) describes the checks and [architecture](../docs/architecture.md) identifies where changes belong.

## Delivered and verified

| Area | Evidence | Limits |
| --- | --- | --- |
| [Boxwrench V7](v7/README.md) | Blender reimported FBX and GLB with 39 bones and four actions. Unity imported V6 and V7. | Finger controls and in-place clips are first passes. |
| [Player and camera](Courtyard/README.md) | Unity Play Mode movement check and Linux automated route passed. | The route tests forward motion, foot displacement, height and camera position. |
| [Foundry rain pass](Rain.png) | [Gate](RainGate.png) and [orbit](RainOrbit.png) captures show wet plates, procedural architecture and weather. | Captured on software rendering. See the Lore v3 measurements below. |

Local release files are `Aurum-c64d8ae-Linux.tar.gz` and `Courtyard-c64d8ae-source.zip`. The older `Aurum-Linux.tar.gz` contains the blockout. Source checkouts can omit these archives.

[Candidate validation](validation/README.md) covers the automated route, R9700 offscreen timings, four camera angles, audio signal and clean build. Remaining checks include hands-on movement, listening, and windowed Radeon frame times at all three stations.

## Next milestone · Validate the first playable

1. **Movement and collision.** Walk the route in both directions, run around the center columns, move against the walls, orbit beside pipes and check stopping, reversing and Draw transitions. Record reproducible clipping, sliding and camera issues. Retest each fix.
2. **Performance.** Choose target GPU, resolution and frame-time budget. Measure the start, center columns and arch on the same route. Compare reflection, rain and steam costs individually. Record frame times and the visual tradeoff before optimizing.
3. **Audio and visibility.** Review rain balance, loop seams, controls at different aspect ratios, silhouette against dark walls and reflected light while moving. Include a fresh capture from each side.
4. **Delivery.** Build from a clean source copy, extract the release into an empty directory, run the player smoke check and record tool versions and checksums.

**Exit criteria** — A reviewer can reproduce the build, complete the manual route without losing sight of the knight or getting stuck, and compare the recorded frame times to the chosen budget.

## Following milestone · Make a second area affordable

- **Character.** Test a crouch and long stride, tune dedicated turns and material wear, and check prop alignment and cape intersections. Preserve clip names or migrate all consumers together.
- **Environment.** Prototype one interchangeable Blender module in metres, with shared pivots and simple collision. Compare it with the procedural kit in one finished corner before replacing more geometry.
- **Runtime.** Separate layout data from construction when the second layout needs it. Move lamp positions and their shader assumptions together. Verify both layouts against their own route checks.
- **Automation.** Run source checks on a clean checkout before adding licensed editor and graphical player jobs. Keep GPU measurements on known hardware.

Defer additional districts, new characters and broader gameplay systems until the first playable has a recorded baseline.

## Lore palette v3

The [default preset](Lore.png) adapts the V6 look study to the V7 player. [Gate](LoreGate.png) and [front view](LoreOrbit.png) were captured in the Linux build. The smoke check switched to Rain and back and passed movement and orbit checks. Press L for an interactive comparison. These captures still use software rendering.

The [ink and punch pass](../lookdev/README.md#december-2026-pass--ink-and-punch) adds depth-normal contour lines and stepped, tear-free shading on the masonry. R9700 bench captures show the change at all three stations for about 0.22 ms per frame. Live windowed play is still unchecked. The local packages are `Aurum-Lore-v3-Linux.tar.gz` and `Courtyard-Lore-v3-source.zip`.
