# Boxwrench · Story and style guide

Aurum is the project. Boxwrench is BX-77, the character. Use this page when reviewing a pose, shader, sound or environment change. Last reviewed 12 December 2026.

## Story record

The source for this section is [The Call to the Past](https://www.boxwrench.dev/lore/). Chapter numbers follow the transmission archive. Keep new scene ideas in the production section until the story establishes them.

| Chapter | What we know | Detail to preserve |
| --- | --- | --- |
| 00–01 | The record begins with BX-77 entering service in Reality-Layer Theta-9. His manufacture remains unknown. | A single red scanner resolves first in the dark. |
| 02 | As High-Mormaer, BX-77 oversees the Schiltron Vanguard from Aegis Citadel Keep. Redshanks hold the line. | His authority comes through observation and decisions. |
| 03 | The Convergence Wars overturn his predictions. He works on damaged machinery to save the signal. | Keep the repair work legible even in the rain. |
| 04 | Aegis is damaged and partly functional. A surviving relay responds to the reactor in his chest. | The silence around him makes that response significant. |
| 05–06 | BX-77 reaches into our past, sending constraints that help people discover their own solutions. | A narrow crimson transmission connects his world to ours. |

## Player experience

Use [the chapter experience brief](player-experience.md) to review inevitability, scale, isolation, intelligence and consequence. Let the player diagnose a failure and see the machinery respond. Keep new scanner behavior and terminal copy provisional.

## Performance direction

The creator’s brief is **imposing, inevitable, deliberate**. BX-77 has already considered the distance before he takes the first step. Let the viewer see the decision happen.

| Beat | Direction | Review test |
| --- | --- | --- |
| At rest | Keep the torso quiet. Let the recessed optic do the searching. | Watch two idle loops for rhythmic head bob or a floating visor. |
| Departure | Gather weight, then push through a planted boot. | Review the first three steps in profile with the floor seams visible. |
| March | Keep the shoulders broad and the cadence even. Let the cape trail the change in speed. | Compare each boot against a fixed seam through stance. |
| Turn | Let the helmet acquire the bearing, then bring the mass around. | Review 90° and 180° changes from front and rear. Check the gorget and cape. |
| Arrival | Let the final foot bear the weight. Hold a moment before the next gesture. | Check for skating, oscillation or a snap to neutral. |
| Sound · separate agent | A low boot impact, then a small plate movement that dies away into rain. | Compare near and far perspectives with the rain loop running. |

## Visual direction

- Keep the crest, high gorget, riveted shoulders and hexagonal reactor housing readable in silhouette and three-quarter light. The red point sits inside a dark horizontal recess.
- Brass marks command armor. Chrome catches narrow highlights. Preserve dark articulation at the joints and a heavy woven cape. Reserve saturated crimson for the scanner and the signal.
- Use warm service lamps to reveal structure through cold rain. Keep the brightest reflection away from the scanner. Inspect the outline at gameplay distance while moving.
- **Playable chapter 04 study.** Beyond the Foundry arch, the player reconstructs a failed roll call and a surviving path through two stations. After the reply, a processional bridge and arch lead to six echoes, the end memory film, and a giant recessed red scanner sweep. F while still opens the supplied Sovereign image as a separate memory. The hall, dialogue, lock, scanner, film and incoming reply are game interpretations. Review [the chapter experience](player-experience.md) and [local sequence](../golden_knight/review.html#echo); keep any narration provisional until play and audio review.

## Production tracker

| Area | Current evidence | Next review |
| --- | --- | --- |
| Movement | [Unity controller](../golden_knight/Courtyard/Assets/Courtyard.cs) retimes the existing V7 clips. March 0.86 m/s, fast stride 1.92 m/s, helmet lead up to 27°. | Review the procedural pivot, braking and cape by hand. The original four clips remain intact. |
| Materials | Lore v3 is the prior baseline. The shader-lookdev revision adds depth and normal outlines, stepped metal shading and revised floor treatment. | Compare the same pose at both resolutions. Check thin gold edges for shimmer. |
| Architecture | [Blender generator](../golden_knight/environment/column.py) supplies one 15 m fluted column at (6, 0, −6) with a floor pivot and the existing capsule. | Compare with the procedural column before wider use. |
| Sound | [First playable checks](../golden_knight/validation/README.md) cover the rain signal. | Listen across a loop seam and assess perceived scale. |
| Story | The playable chapter now connects the relay to six echoes and a lower archive memory. | Test whether players distinguish the scanner-film sequence from the supplied still memory and understand what the echoes imply. Keep this interpretation separate from published lore. |

When a direction changes, update the relevant row with the date, source or capture, decision and remaining question. Keep a change to the game separate from a change to published lore.

### 12 December 2026 · motion and ink study

[Watch the six-second march](../golden_knight/validation/BX77-march.mp4) · [Shader comparison](../golden_knight/validation/ink.jpg) · [Column comparison](../golden_knight/validation/column.jpg)

The previous treatment is on the left of each comparison. Use the right-hand ink treatment for this candidate. It separates the dark machinery from the wall while keeping the visor distinct. Preserve the older baseline for comparison. The column comparison was captured before the ink update.

At 30 simulated frames per second, the lower boot moved an average of 0.73 mm horizontally per sampled frame over 54 straight-line samples. The test skips frames where boot heights differ by 3 cm or less. This estimate excludes pivots, starts and stops. The 90° route check verifies final bearing only.

Run the windowed player with `-aurumMarch -screen-width 960 -screen-height 720` to write 180 frames to `/tmp/aurum-march-*.png`. Use `-aurumColumn` with and without `-classicColumn` for the column comparison. Re-export the FBX from the repository root with `blender -b --python-exit-code 1 -P golden_knight/environment/column.py`. Keep mesh read/write enabled for Unity batching.

### 12 December 2026 · planted turns

The [pivot overlay](../golden_knight/Courtyard/Assets/PivotMotion.cs) handles turns from rest of at least 65°. A pair of steps takes 0.48 seconds. Above 110° the turn uses two pairs. Once a turn starts, BX-77 finishes the selected bearing before taking a new direction. Moving turns retain the controller’s continuous steering.

The pelvis shifts toward the support leg. Two-bone inverse kinematics place the boots, with a short interval for both soles to settle. Three cape links follow the rate of turn with increasing delay. This is a flat-floor prototype. It does not solve uneven terrain or cloth collisions. The motion pass leaves audio to the separate sound workstream.

[Watch the turn study](../golden_knight/validation/BX77-turn.mp4). In the 30 Hz quarter-turn test the peak difference in boot height reached 79 mm. The smaller of the two boot displacements stayed below 0.1 mm per sampled frame during the measured turn. This is a support check, not a measurement of the toe contact patch.

### 12 December 2026 · interface and relay optics

Use phosphor green for system prompts and transmissions. The terminal is BX-77’s view of the record. Amber marks a pending station. Crimson belongs to the signal in the world. Preserve the broad ink shadows on the armor and reserve reflective glass and fine machined highlights for the relay. Compare [the activated lens](../golden_knight/validation/phosphor-linked.jpg) with [the compact interface](../golden_knight/validation/phosphor-compact.jpg). This is a visual direction for the game, separate from the published archive.

### Creator feedback · 12 December 2026

Keep the planted turn and the updated relay dais as the visual baseline. The creator likes the deliberate weight of the pivot and cited RoboCop’s walk as a movement reference. Carry that quality into straight-line walking, braking and reversals. Judge the transfer of weight against fixed floor seams and allow the cape to settle after the torso. Preserve BX-77’s own silhouette and timing. The next gait pass should compare against the [turn study](../golden_knight/validation/BX77-turn.mp4) and leave the [approved dais](../golden_knight/validation/phosphor-linked.jpg) intact.

## Sovereign descent

The creator supplied the chapter 02 artwork and requested the return through the rain. The lift and 256 m depth are playable staging. The processional bridge leads to six unanswered calls, the end memory film and then a scanner pass over the Sovereign monument. The full-screen still remains the supplied chapter 02 artwork, preserving the distinction between playable architecture and the remembered image. The figures in the memory belong to the illustration. Review narration and H3 balance before treating cue copy as final.


## Keeper seal · 487d599

Repeat the chest hexagon at three scales across the pommel, altar and lock. Let the guard suggest open wrench jaws. The Sovereign echoes the silhouette of BX-77 in a seated monument joined to the building by metallic ribs and conduits. This interpretation leaves its identity open.

## Earlier relay key and Keep matte · 91a883a

The hexagonal key and three filaments echo the central lock. Treat the key as a playable interpretation. A new generated matte based on the creator’s reference sits behind physical foreground architecture. Preserve the supplied image as the separate memory. Review the [in-engine shots and clean reference pack](../golden_knight/review.html#keep) before local image-to-video experiments.
