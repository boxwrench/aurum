# Contributing to Aurum

Start with the [architecture](docs/architecture.md) and pick a small, observable change from the [roadmap](golden_knight/ROADMAP.md). Include the player-visible result, the paths changed, test evidence and any remaining uncertainty in the handoff.

## Source boundaries

- **Runtime and editor.** Keep gameplay under `golden_knight/Courtyard/Assets` and editor automation in its `Editor/` directory. Preserve Unity `.meta` files when moving or renaming assets. Include `Packages` and `ProjectSettings` changes with an explanation of any version change.
- **Scene.** Edit the existing Foundry scene deliberately. The setup command rewrites it and replaces the build scene list. Check the [development guide](docs/development.md) before regenerating.
- **Character.** V7 is the current handoff. Its Python generator creates a new scene and overwrites exports. Do experiments in a separate directory. Record any manual Blender edits the generator cannot reproduce. Keep V6 frozen. When promoting a revision, change the source mapping in [the check script](tools/check_aurum.py), update the rig notes and verify both imports.
- **Research.** Keep experiments, vendor notices and reference provenance with their source. Document dependencies and usage rights before promoting an asset into the player.
- **Workspace layout.** Keep one checkout at the project root. Put extra Git worktrees in `.worktrees/<branch>`, which Git ignores, and never in `/tmp`, which is cleared at reboot. Put local player and source archives in `golden_knight/releases/` and keep only the latest unless a release note links an older one. Put review captures in `golden_knight/validation/` or beside the README that cites them.
- **Outputs.** Keep generated caches, local logs, editor preferences and standalone builds out of changes. Distribute release archives separately. Keep small review images when they explain a visible change. Review large binary additions before committing them.

## Review checklist

1. Run `python3 tools/check_aurum.py`. For runtime changes, run the [Unity route check](docs/development.md) and exercise the affected interaction manually.
2. Compare the same camera position before and after visual changes. For performance claims, give the hardware, resolution, graphics settings and measured frame time.
3. Update the closest README for changes to commands, controls or asset contracts. Update the architecture diagram when dependencies change. Record consequential choices and alternatives in [decisions](docs/decisions/).
4. Label proposed work clearly. Move a roadmap item to verified only with a repeatable test or linked evidence.
