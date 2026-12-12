# Aurum | Foundry courtyard

Open with Unity 6000.0.85f2. Load Assets/Foundry.unity and press Play. The scene spawns Boxwrench and architecture at runtime. The project uses the built-in renderer and classic input. The local Linux player is in Build when built from source.

WASD moves relative to the camera. Hold Left Shift to run and right mouse to orbit. While still, E plays Draw and a second press reverses it. Movement pauses until the prop is returned. L switches between Lore v3 and Rain. H toggles the controls. Escape exits the standalone player.

AurumSetup.Create creates the scene and checks V6 and V7 imports. It replaces the demo scene and build scene list. LocalBuild.Test runs the editor smoke test when invoked with -aurumSmoke in batch mode without -quit. LocalBuild.Linux builds the standalone player. Passing -aurumSmoke to the player drives a short automatic route and exits. Omit this flag for interactive use.

The automated route tests forward movement, animation and camera proximity. It does not verify manual controls, all animation transitions, collision at every obstacle, or target hardware performance. The courtyard uses procedural meshes, a low-resolution planar reflection, procedural rain and steam, and a synthesized rain loop. The arch marks the end of the route.

## Related documentation

- [Architecture and asset contracts](../../docs/architecture.md)
- [Batch commands and release checks](../../docs/development.md)
- [V7 rig and clip timing](../v7/README.md)
- [Remaining validation and milestones](../ROADMAP.md)

## Lore palette v3

The player starts in Lore v3. Press L to compare Rain from the same camera. The preset changes the knight and masonry materials, sky color, floor and camera effects. The existing rain, steam and reflection systems stay active in both modes.

The Blender experiment used V6. This real-time adaptation shades the V7 rig. LoreCel uses three light bands at 0.10 and 0.401, a white specular cutoff of 0.55, amber rim at 0.80 and distance haze from 4 to 22 metres. LoreGlow draws ink from the camera depth-normals texture: full-strength silhouettes at depth jumps and lighter creases at sharp normal turns. It also adds bloom in screen space. Masonry takes its light bands from the lamp pools only, and each facet gets one of three flat tones from a raking key, so ribbed columns step cleanly instead of tearing. Shaders need the `RenderType=Opaque` tag to receive outlines. [Look development](../../lookdev/README.md) records the values, captures and timings. The red highlight tracks the Optic bone and is hidden when facing away. LorePlates simplifies wet reflections and follows the character with an overhead light pool.

LorePalette.cs selects renderers when the scene starts. Register additional runtime meshes there if the scene starts streaming geometry. The smoke route switches to Rain for capture 40, returns to Lore and checks that it is active at the end.
