# Architecture

## Current shape

The `aurum` repository contains one playable Unity project starring Boxwrench. Existing asset names such as `Aurum.fbx` and `Aurum Rig` identify Boxwrench in the pipeline. Blender supplies versioned assets. The gallery, sprite viewer and mesh experiments have independent entry points. [ADR-0001](decisions/ADR-0001-independent-workflows.md) records why those workflows stay separate.

```text
golden_knight/                 Blender character source, generated exports, Unity project
  v6/, v7/                     versioned Blender source/build scripts and FBX/GLB handoffs
  environment/                 Blender environment generators
  Courtyard/                   Unity scene, runtime scripts, resources, editor/build helpers
audio/                         selected takes, prep, tests, provenance and route recording
avatar/                        image/model iterations, reference material, sprite-stack workflow
tools/                         Blender and mesh/image helper scripts
lookdev/                       shader and lighting studies, Blender targets and Unity captures
native/, node_modules/         local CLI tools and installed JS packages
lore/                          visual reference sheets
docs/                          repository architecture and decisions
```

## Asset flow

```mermaid
flowchart LR
  V7["v7/build.py · Blender 5.3"] --> Scene["Aurum.blend"]
  V7 --> Model["Aurum.fbx + Weave.png"]
  V7 --> Portable["Aurum.glb · standalone export"]
  V6["v6/Aurum.fbx"] --> Baseline["Knight/Baseline.fbx"]
  Model --> Knight["Assets/Knight"]
  Baseline --> Setup["AurumSetup.Create"]
  Knight --> Setup
  Setup --> Foundry["Assets/Foundry.unity"]
  Foundry --> Game["Courtyard.Start"]
  Game --> Player["Animator + Playables + CharacterController"]
  Game --> Yard["Yard.Build"]
  Yard --> Weather["Storm + Resources shaders"]
```

The arrows from the versioned folders into Unity represent **manual file copies**. The generator writes files beside itself. The editor uses the copies under [Assets/Knight](../golden_knight/Courtyard/Assets/Knight/). A new export only reaches the game after promotion.

| Producer | Unity destination under Assets/Knight | Consumer expectation |
| --- | --- | --- |
| `v6/Aurum.fbx` | `Baseline.fbx` | At least 21 bones, Scan and Draw. Used during setup. |
| `v7/Aurum.fbx` | `Aurum.fbx` | At least 39 bones, Scan, Draw, Walk and Run. Clip lookup matches name suffixes. |
| `v7/Weave.png` | `Weave.png` | Mantle material on the player. |

Compare files with [check_aurum.py](../tools/check_aurum.py). It checks byte equality. Regenerated FBXs can change even when the poses look identical. Review the export, preserve destination metadata and copy the approved files together. See the [rig notes](../golden_knight/v7/README.md) for scale, frame ranges and keyed attachments.

## Runtime boundaries

All paths below start at [Courtyard/Assets](../golden_knight/Courtyard/Assets/).

| Owner | Responsibility | If changing it |
| --- | --- | --- |
| `Editor/AurumSetup.cs` | Generic import settings, clip references and scene generation | Preserve the saved scene and build list before regeneration. Update the validator and both consumers when names change. |
| `Courtyard.cs` | Character setup, material mapping, input, in-place clip mixing and movement | Keep movement speeds aligned with the gait. The camera follows in LateUpdate and checks layer 8 for obstructions. |
| `Yard.cs` | Architecture, collision, lights and material batches | Camera blockers belong to layer 8. Combined visual meshes and colliders are separate. Check both when moving a pillar. |
| `PivotMotion.cs` | Stationary turns and cape follow-through | Review boot contact on level ground with `-aurumMarch`. |
| `RelayHall.cs` | Second room constructed by Yard before mesh batching | Keep the doorway centered on x = 0 at z = 15. Match the floor at y = 0. The rain boundary is in Downpour.shader. |
| `Phosphor.cs` | Green terminal UI for prompts, captions and controls | Keep the bundled DejaVu font and license together. Verify at 720 × 540. |
| `Resources/RelayOptics.shader` | Glass window, recessed filaments and brass highlights | RelaySignal sets global power for optics and LoreCel spill. RelayHall supplies the lens geometry and center. |
| `RelaySignal.cs` | Two record flags, two rotating dial sectors, relay response and chapter captions | F reads a nearby station or opens the lock with both records. Linked state survives leaving the hall, then resets on scene restart. |
| `SovereignYard.cs` and `Vanguard.cs` | Builds the lower lift, processional bridge, arch, six-Keep overlook and monument | Preserve the scanner sightline from the lower rail across the hall. Keep the supplied memory artwork separate from the 3D monument. |
| `SovereignLift.cs` | Owns lift transit, rail interaction, six echo timing and scanner motion | Sequence is six lit replies, end film, then scanner pass. Preserve the upper relay state while the lower scene is active. |
| `ChapterFilm.cs` | Loads optional silent WebM picture and separate H3 FX and narration WAV stems from StreamingAssets | Missing media/stems must leave gameplay available. Space skips; H toggles captions. Movie rendering and media playback require final player validation. |
| `FoundryBench.cs` | Automated traversal, display, timing and motion tests | Run `-aurumRelay` after geometry changes. |
| `Storm.cs` | Rain visuals and a 480 × 270 reflection camera | Runs after the follow camera. The mirror excludes layer 9 to avoid reflecting the floor and rain. |
| `LorePalette.cs` | Switches character and set materials, wet floor, ink and glow at runtime. Enables the camera depth-normals texture for ink. | Preserve the Rain fallback and compare the two modes at the same camera position. |
| `Resources/*.shader` | Wet floor, patina, vapor, rain and the Lore cel, plates and glow passes | Keep resource names synchronized with runtime lookups. Keep the hall lamp positions in Patina and LoreCel aligned with RelayHall. Opaque shaders need `RenderType=Opaque` to receive ink. See [look development](../lookdev/README.md). |
| `Editor/LocalBuild.cs` and `RouteCheck.cs` | Editor entry points, Linux packaging and automated movement assertions | Update the scripted route and final position checks when changing spawn, layout or camera. |

The [development guide](development.md) covers the build and smoke tests. The [roadmap](../golden_knight/ROADMAP.md) separates completed checks from proposed work.

## Independent tools

[Sprite stacking](../avatar/sprite-stack/README.md) has a browser viewer and its own reconstruction tests. [Mesh experiments](../avatar/NOTES.md) include native tools and machine-specific paths. The [gallery script](../build_gallery.py) generates HTML from existing outputs. These workflows can supply candidate assets through a documented export step.

## Staged scaling plan

1. **Make today's handoffs repeatable.** Document the authoritative source, tool versions, generated outputs and local verification command per workflow. Keep large generated renders and archives out of routine source changes where practical.
2. **Stabilize asset contracts.** Extend the existing copy check with clip duration and scale assertions when another rig is introduced.
3. **Automate only repeated work.** Once a workflow has a deterministic command and known inputs, add a script or CI job for that workflow. Begin with cheap checks for file presence, import and movement. Reserve render/player performance checks for controlled environments.
4. **Extract shared infrastructure when duplication appears.** If multiple projects share a real runtime or asset contract, create a versioned reusable package and migrate consumers deliberately. Avoid consolidating the currently independent experiments preemptively.

## Decision records

See [decisions](decisions/README.md) for accepted decisions and the lightweight record template.

## Foundry audio

| Owner under Courtyard/Assets | Responsibility | Integration check |
| --- | --- | --- |
| AudioBoot.cs | Waits for the court, camera, hero and boot bones before adding components | One bootstrap for the continuous scene |
| Soundscape.cs | Two streamed rain sources, Keep bed, placed steam and lamps, random pipe ticks and two reverb zones | Open at z = 15 m and sheltered by z = 19.7 m |
| Footfalls.cs | Samples boots after the pivot overlay, plays armour and observes accepted draw state | No idle contacts or sounds from rejected input |
| RelayVoice.cs | Schedules pulses and reads Response, Records and Linked | Two unique reads, one opening, reply after 5.5 seconds |
| AudioLevels.cs | Four buses; `Tag` adds a LeveledSource that applies `Base × level` each frame | Every AudioSource tagged; scripts never write `volume` |
| CueLatch.cs | Adopts the first records and link state silently, then reports fresh reads and the opening | A restored game starts quiet |
| Poll.cs | The opening roll call: six pings on the audio clock, then a rain swell | New game only; 4.4 s; skipped with progress |
| LineVoice.cs and Resources/Voice | Voices the green message-box lines; RelaySignal.Say passes its text, RelayVoice cues Earth, the scanner cues Aegis | Hints stay silent; lines wait out films; a double press does not restart a line |
| ArchiveSound.cs | The Sovereign archive: room tone by depth, far settling, rail clacks, the scanner's beam hum, a vault reverb; reads SovereignLift state and the scanner material | Self-check on descent runs (`ARCHIVE_FAILURES`); one clack per 12 m of shaft |
| Neglect.cs | The failing far-left lamp, its halo and crackles; the stalling motor | One crackle per dip |
| DiagnosticScan.cs, Resources/DiagnosticFlow.shader and DiagnosticScreen.shader | V tap/hold displays feeds and calls RelaySignal.Trace near the fault | RelaySignal owns east power state independently of Records. RelayHall builds the switch and conduit. See; [diagnostic vision](diagnostic-vision.md) |
| AudioCheck.cs and AudioRecorder.cs | Isolated test listener, idle and route assertions, WAV and timeline marks | Require audio callbacks and non-silent intervals |
| Editor/AudioImport.cs | Streams named beds and preloads timed one-shots | Preserve the name and folder conventions in the [library](../audio/README.md) |

Storm owns the rain image. Soundscape owns audible rain. The display check samples the live open-rain source, while offline tests decode both assets for loop checks. The test recorder uses a dedicated listener object so a filter on an individual source cannot masquerade as the combined mix.

## Sovereign descent

Each gallery in Vanguard shares its opaque lamp material with the moving rim inlays. It also has an additive halo material and a separate SovereignMist material. SovereignLift sends both the same age and intensity on the strike clock. Echo.shader uses distance along the gallery’s horizontal span to send a warm front outward in 620 ms and a softer reply back from 710 to 1170 ms. Keep each rail indicator inside its gallery’s starting offset so it lights on the first beat. The six wheels share a two-submesh rotor. Each wheel travels 101° and seats 5° back before the end film. After the film, the lights dim to 16% over 460 ms. The scanner starts 680 ms after the film returns control. Reduced motion holds the wheels still and stops the dust drift. The shafts are depth-tested translucent sheets with moving noise, so they can be occluded by the architecture but do not simulate volumetric shadows. To inspect occlusion, run `-aurumDescent` with `AURUM_RIDE=1` and a fresh `AURUM_STUDY` directory. Check both ends of the parallax sweep and the scanner close-up.

SovereignYard builds the surface beacon, car, grille, shaft, processional bridge, arch and overlook. Courtyard calls SovereignLift.Tick before locomotion; the motor is suspended during transit. The inactive court keeps its record bits. Storm stops reflections below and Soundscape fades the rain with depth. At the rail, F schedules six gallery strikes. The end film follows the sixth, then the red scanner sweeps across the Sovereign monument. Afterward, F while still opens the supplied Sovereign illustration as a separate full-screen memory; F closes it. Throne.png remains a separate distant painting behind Vanguard’s 3D spans, haze and ranks. Arrival doors slide on approach and crossing into the car triggers transit. AurumSetup retains V7. RelayKey replaces the solid cap on a private runtime mesh using V7 bind coordinates. Recheck this mask and socket scale if the rig changes. RelaySignal.HasKey tracks the altar imprint. RelayKey uses the animated socket, runs two camera angles and hands control back on completion or skip.

ChapterFilm reads `open.webm`, `send.webm`, and `end.webm` with optional same-stem `*.fx.wav` and narration `.wav` files under StreamingAssets. The picture is silent; H3 ambience/effects and narration play as separate stems. Missing optional media does not block gameplay, Space skips, and the film has a 15-second timeout. The extracted Linux player decoded all three films with both stems under `-aurumDescent -aurumCinema`. The scanner uses the throne painting’s own UV coordinates. Recheck the visor alignment if the painting changes.
