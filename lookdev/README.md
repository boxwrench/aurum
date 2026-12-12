# Look development

Shader and lighting experiments for the Foundry, owned by the `feature/shader-lookdev` branch. Blender explores a look offline, then Unity reproduces it in the player. Gameplay, movement and performance work stays in [Courtyard](../golden_knight/Courtyard/README.md).

```text
blender/lookdev.py     offline look study of V6 in a small set (lore, gits, eva, realistic)
blender/out/           chosen renders; look_lore3.jpg is the Lore v3 target
unity/base/            player captures before the ink and stepped-architecture pass
unity/final/           the same three bench stations after it
unity/*.jpg            before/after and the A/B/C contrast comparison
tools/ubench.sh        build this checkout's player, run the GPU bench, keep the captures
tools/post_bloom.py    PIL glow pass for offline renders
```

## Run

```sh
cd lookdev/blender
blender -b -P lookdev.py -- lore /tmp/look_lore.png        # LD_SMALL=1 renders at 25 %
lookdev/tools/ubench.sh mytag                             # from the checkout root
```

`lookdev.py` reads `golden_knight/v6/Aurum.glb` relative to itself. Set `LD_RAY=1` to try EEVEE ray tracing. It crashed once, during a session with a broken GPU driver stack, and has not been retested. `ubench.sh` runs `-aurumBench` with Vulkan and copies the three full-effect captures to `unity/<tag>`. The player writes them to shared paths in `/tmp`, so run one bench at a time.

## December 2026 pass · ink and punch

Compared with the Lore v3 render, the first Unity port had no contour lines, and the ribbed columns showed torn, saw-toothed light bands. Changes:

- **Ink from geometry.** LoreGlow reads `_CameraDepthNormalsTexture` with a Roberts cross. Relative depth jumps over 5–11 % draw silhouettes at full strength. Normal turns above about 70° draw creases at 42 % strength, so ribs read without hatching the columns. Lines fade to 40 % between 7 and 26 m to sit inside the haze. Half-width is 1.1 texels at 1440p, scaled with height. The older colour-difference edge stays at 30 % for painted detail.
- **Tear-free architecture.** Light bands on masonry now come only from the lamp pools, which vary smoothly in space. Facet direction from a raking key at (0.55, 0.3, −0.78) picks one of three flat tones (0.14, 0.52, 1.2 at thresholds 0.28 and 0.70). Each rib has one normal, so the steps land on rib edges. This is option C in [the comparison](unity/compare_abc_center.jpg).
- **Depth-normals coverage.** Unity's replacement pass only draws shaders tagged `RenderType=Opaque`. LoreCel and LorePlates now carry the tag. A shader without it gets no outline.

[Before and after](unity/before_after_center.jpg) shows the center station.

| Station · 2560 × 1440, 2× MSAA, R9700 Vulkan offscreen | Before (median / p95 ms) | After |
| --- | ---: | ---: |
| Spawn | 1.394 / 1.435 | 1.612 / 1.765 |
| Center | 1.368 / 1.395 | 1.617 / 1.787 |
| Gate | 1.291 / 1.313 | 1.511 / 1.667 |

The bench checks pass with `FOUNDRY_FAILURES 0`. These are offscreen benchmark timings, not delivered frame rate. See [validation](../golden_knight/validation/README.md) for the method. Not yet checked: live play in a window, and the replacement fluted column mesh, whose smoother normals will change how the stepped tones fall.

## Notes

- `line` is reserved in HLSL. Unity reports the shader error but still marks the build `Succeeded`. The bench then fails its image checks. Read the build log for `Shader error`, not only `BUILD_RESULT`.
- The key light in LoreCel points almost straight down, so it barely reaches vertical walls. Architecture uses the separate raking direction above.
