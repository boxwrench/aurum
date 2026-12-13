# Aurum | Foundry courtyard

Open with Unity 6000.0.85f2. Load Assets/Foundry.unity and press Play. The scene spawns Boxwrench and architecture at runtime. The project uses the built-in renderer and classic input. The local Linux player is in Build when built from source.

WASD moves relative to the camera. Hold Left Shift to run. Mouse look starts automatically. Tab releases or recaptures the cursor. Click to resume. E draws or stows the sword while still. Trace the dead east feed with V at the console or wall junction. Press F at the altar to the right of the dais to imprint the hilt. With the sword stowed, stand still at the junction near the entrance and press F. Follow the amber pulse to the console. Read both stations in either order with F, then connect at the dais. Movement pauses until the prop is returned. L switches between Lore v3 and Rain. V taps on or holds diagnostic vision, which traces each station feed to the lock and marks a break with ✕. H toggles the controls. Escape exits the standalone player.

AurumSetup.Create creates the scene and checks V6 and V7 imports. It replaces the demo scene and build scene list. LocalBuild.Test runs the editor smoke test when invoked with -aurumSmoke in batch mode without -quit. LocalBuild.Linux builds the standalone player. Passing -aurumSmoke to the player drives a short automatic route and exits. Omit this flag for interactive use.

The automated route tests forward movement, animation and camera proximity. It does not verify manual controls, all animation transitions, collision at every obstacle, or target hardware performance. The courtyard uses procedural meshes, a low-resolution planar reflection, procedural rain and steam, and streamed open and sheltered rain. Walk through the center of the lit arch to enter the relay hall. Press F near each amber station in either order, then stop at the center of the dais, press E to present the key and F to connect. Space skips the shot. Stay for the reply. Progress lasts until you restart. Walk back through the same opening to return. Run the windowed player with `-aurumRelay` to verify both directions.

## Related documentation

- [Architecture and asset contracts](../../docs/architecture.md)
- [Batch commands and release checks](../../docs/development.md)
- [V7 rig and clip timing](../v7/README.md)
- [Remaining validation and milestones](../ROADMAP.md)

## Lore palette v3

The player starts in Lore v3. Press L to compare Rain from the same camera. The preset changes the knight and masonry materials, sky color, floor and camera effects. The existing rain, steam and reflection systems stay active in both modes.

The Blender experiment used V6. This real-time adaptation shades the V7 rig. LoreCel uses three light bands at 0.10 and 0.401, a white specular cutoff of 0.55, amber rim at 0.80 and distance haze from 4 to 22 metres. LoreGlow draws ink from the camera depth-normals texture: full-strength silhouettes at depth jumps and lighter creases at sharp normal turns. It also adds bloom in screen space. Masonry takes its light bands from the lamp pools only, and each facet gets one of three flat tones from a raking key, so ribbed columns step cleanly instead of tearing. Shaders need the `RenderType=Opaque` tag to receive outlines. [Look development](../../lookdev/README.md) records the values, captures and timings. The red highlight tracks the Optic bone and is hidden when facing away. LorePlates simplifies wet reflections and follows the character with an overhead light pool.

LorePalette.cs selects renderers when the scene starts. Register additional runtime meshes there if the scene starts streaming geometry. The smoke route switches to Rain for capture 40, returns to Lore and checks that it is active at the end.

## Audio

The Linux player includes the prepared sounds. The boot contacts and equipment cues follow the character. The weather mix changes through the arch. Read each station and wait at the open lock to hear the response. The relay remains faintly audible outside. This is a first mix pending listening review.

Powered by Stability AI. See the [audio library and credits](../../audio/README.md) in the repository or the included audio NOTICE in the release.


### Master volume

The game defaults to 50% of the former master gain (−6.02 dB). Press minus or plus (the equals key also works) for 5% steps. M toggles mute. Adjusting level clears mute. Both settings persist via PlayerPrefs. Automated checks use the default without changing player preferences. The offline review player starts at half volume. The original Ogg file retains its recorded level.

## Sovereign descent

After linking the relay, walk back through the rain to the chevrons beyond spawn. Walk through the doors and into the car to ride down. Cross the processional bridge and arch to the lower rail. Press F to call six echoes; six lights answer in sequence. The end memory film plays next, then a giant recessed red scanner sweeps across the Sovereign monument. Press F while still to inspect the supplied Sovereign image. F closes the still; return to the lift and press F to ascend. Space skips films and H toggles captions.

The opening, send and end films use silent-picture WebM with separate optional H3 `*.fx.wav` ambience and `open.wav`, `send.wav`, `end.wav` narration under StreamingAssets. Missing optional stems do not block gameplay. The e1ca020 Linux player decoded each film with both stems loaded. For the clips and test log, see the [local sequence review](../review.html#echo).
