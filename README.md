# Aurum · Foundry courtyard

**[Explore the workflow](docs/workflows/README.md)** · [Watch the opening](golden_knight/validation/echo-open.mp4) · [Hear the narrator](audio/narration-preview.ogg)

A third-person playable story about BX-77 recovering the last signal from Aegis. Boxwrench, the playable knight, has four animation clips and a 39-bone rig. Walk through the lit arch, restore the east feed and recover both relay records. See the [repair walkthrough](golden_knight/review.html#repair) for the current source build. The downloadable preview predates this puzzle. Space skips the film. After the reply, return through the rain and descend the illuminated lift. At the lower rail, press F to call six echoes. The `end.webm` memory film follows, then a giant recessed red scanner sweeps across the Sovereign monument. Press F while still to inspect the supplied memory image, then F again to leave and return by the lift. All spaces share one scene.

[Chapter 04 experience goals and playtest guide](docs/player-experience.md) · [Roadmap](golden_knight/ROADMAP.md)

[Open the local review page](golden_knight/review.html)

[Release checks, screenshots and Radeon timings](golden_knight/validation/README.md)

## Start here

See the [implementation guide](docs/IMPLEMENTATION.md) for the development and testing workflow.

For source work, install Git LFS before cloning so Blender and Unity receive the model binaries.

```sh
git lfs install
git clone https://github.com/boxwrench/aurum.git
cd aurum
python3 tools/check_aurum.py
```

For an existing clone, run `git lfs pull` before opening Unity. GitHub Actions checks the LFS objects and source handoff on pushes to main and on pull requests.

- **Play on Linux x86-64.** [Download Six Echoes](https://github.com/boxwrench/aurum/releases/download/v0.1.0-preview.1/Aurum-v0.1.0-preview.1-Linux.tar.gz), extract the entire folder and run `./Aurum/Aurum.x86_64`. The [release page](https://github.com/boxwrench/aurum/releases/tag/v0.1.0-preview.1) includes checksums and a Unity source bundle.
- **Edit the game.** Open [Courtyard](golden_knight/Courtyard/README.md) with Unity **6000.0.85f2**. Load `Assets/Foundry.unity` and press Play. The knight and buildings appear at runtime.
- **Edit Boxwrench.** Start with [V7 in Blender](golden_knight/v7/README.md). Keep V6 available for the import comparison.

Move with WASD, run with Left Shift and move the mouse to look. Tab releases or recaptures the cursor. Click to resume. E draws or stows the sword while still. L compares Lore v3 and Rain. H toggles hints. Escape quits the player.

## Project map

| Question | Start here |
| --- | --- |
| Who is BX-77 and how should he move? | [Story and style guide](docs/boxwrench.md) |
| How was the soundscape made? | [Game demo primer](docs/primer/README.md) · [Audio library](audio/README.md) |
| How does the scene work? | [Architecture](docs/architecture.md) |
| How do I build, test and package it? | [Development guide](docs/development.md) |
| Where do changes belong? | [Contributing](CONTRIBUTING.md) |
| What is verified and what comes next? | [Roadmap](golden_knight/ROADMAP.md) |
| Why did we choose this structure? | [Decision records](docs/decisions/) |
| How is the look developed? | [Look development](lookdev/README.md) |

## Other work in this workspace

The workspace also covers character research. The [mesh experiments](avatar/NOTES.md), [sprite turntable](avatar/sprite-stack/README.md), [reference sheets](lore/) and [gallery generator](build_gallery.py) are independent of the Unity player. The root Node dependencies support those experiments. Unity does not require npm. Some [research tools](tools/) reference machine-local model directories.

For a quick source check, run `python3 tools/check_aurum.py` from this directory.

## Sound credits

Powered by Stability AI. Selected physical effects were generated with Stable Audio 3 Small-SFX. The reactor, relay body, lamp and terminal are synthesized locally. See the [source inventory and notice](audio/NOTICE) and [listen to the recorded route](audio/chapter-route.ogg).

## Reuse and credit

Aurum is source-available for noncommercial use. The [license](LICENSE) covers original software under [PolyForm Noncommercial 1.0.0](https://polyformproject.org/licenses/noncommercial/1.0.0) and original documentation and media under [CC BY-NC 4.0](https://creativecommons.org/licenses/by-nc/4.0/). Keep the required notice with software. Credit the project, link the license and describe changes when sharing creative work. Third-party terms still apply.

Suggested media credit — *Aurum by Boxwrench*, https://github.com/boxwrench/aurum, CC BY-NC 4.0. Add a note describing any changes.
