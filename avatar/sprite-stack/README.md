# Brass Knight sprite stack

Open `index.html` in a browser for the self-contained interactive turntable. `turntable.gif` is a 360-degree preview. `knight_slices.png` contains 176 ground-first horizontal slices, each 76 by 58 pixels. `stack.json` records the dimensions.

Rebuild: `python3 avatar/sprite-stack/build.py` from the workspace root (Python, Pillow, NumPy).

Uses Daniel White's MIT-licensed sprite-stacking slicer and viewer, vendored in `vendor/`, from https://github.com/danielwh2/sprite-stacking . Character preparation, rounded anatomical sections, and blended source coloring are in `build.py`.

The supplied six-view sheet provides front, back, and side silhouettes. There is no top view; the top footprint and hidden depth are inferred. This is a static approximation with rounded anatomical sections, a separate thin cape, and baked source shading. Limbs, cape, and equipment are not independently rigged. Source views differ slightly in pose and perspective, so transitions between surfaces remain visible.

`check.png` shows the source crops, eight rotation angles, and exploded slices for visual inspection.

Revision: replaced rectangular visual-hull extrusions with rounded body/limb sections and a thin rear cape; blended side/front/back colours at curved edges. Viewer and GIF use the same low camera (`squash=0.28`, `spacing=1`). `three-quarter.png` shows the revised 35-degree angle. Prior outputs are retained as `check-before.png` and `turntable-before.gif`.

Rear correction: skirt starts beneath the belt at Y=20..22, directly behind legs (rear edge Y=23), while backpack is Y=11..19. Skirt source crop excludes arms. Side-view arm projection is restricted to the head, removing duplicated arm imagery on the torso. `detail-check.png` shows eight angles with the delivery camera.

## Animated character

`index.html` / `animated.html` now open the animated character. `static.html` retains the static stack inspector. Default idle has a continuously scanning red visor; Draw sword reaches, unsheathes, and holds the weapon; Walk loops a regular gait. Drag to rotate, Pause freezes motion, Replay restarts the selected clip, and Speed changes playback rate.

The body is divided into head, torso, upper/lower arms, thighs/shins, separate boots, skirt, and backpack. A shared software depth buffer renders transformed voxel faces so overlapping parts remain correctly occluded. The sword and sheath are authored geometry, with the blade attached to the gripping hand. Foot targets alternate ground contact; boots stay level. Arm swing is restrained for a robot (about 5.5 degrees each way). Lower boot material is remapped to reduce the sole band to two slices, with a tapered toe box.

Rebuild and check:

```
python3 avatar/sprite-stack/build.py
python3 avatar/sprite-stack/build_animation.py
node avatar/sprite-stack/tests/check_animation.cjs --export
python3 avatar/sprite-stack/export_previews.py
```

The local renderer checks validate finite joint transforms, ground contact targets, and visor motion in idle and sword hold. `animation-check.png` contains front/three-quarter/rear samples; the three GIFs preview all clips. Browser UI verification was blocked by browser policy and automatic approval review; the actual rendering JavaScript was exercised locally with a canvas buffer adapter.

Toe/weapon refinement: the front half of each boot extends forward, tapering into the ankle while retaining the two-slice sole band. The sword finishes its draw pointing forward (+Y) and approximately 33 degrees upward rather than vertically; the sheath remains at the hip. Idle eye motion and restrained arm swing are unchanged.
