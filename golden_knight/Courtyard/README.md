# Aurum | Foundry courtyard

Open with Unity 6000.0.85f2. Load Assets/Foundry.unity and press Play. The scene spawns Boxwrench and architecture at runtime. The project uses the built-in renderer and classic input. The local Linux player is in Build when built from source.

WASD moves relative to the camera. Hold Left Shift to run and right mouse to orbit. While still, E plays Draw and a second press reverses it. Movement pauses until the prop is returned. H toggles the controls. Escape exits the standalone player.

AurumSetup.Create creates the scene and checks V6 and V7 imports. It replaces the demo scene and build scene list. LocalBuild.Test runs the editor smoke test when invoked with -aurumSmoke in batch mode without -quit. LocalBuild.Linux builds the standalone player. Passing -aurumSmoke to the player drives a short automatic route and exits. Omit this flag for interactive use.

The automated route tests forward movement, animation and camera proximity. It does not verify manual controls, all animation transitions, collision at every obstacle, or target hardware performance. The courtyard uses procedural meshes, a low-resolution planar reflection, procedural rain and steam, and a synthesized rain loop. The arch marks the end of the route.

## Related documentation

- [Architecture and asset contracts](../../docs/architecture.md)
- [Batch commands and release checks](../../docs/development.md)
- [V7 rig and clip timing](../v7/README.md)
- [Remaining validation and milestones](../ROADMAP.md)
