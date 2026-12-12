# What the stack experiments taught us (2026-12-11)

## Tools and setup
- Sculta/Hullyeah/BoneDry run via npm (`npx`, WASM) but the WASM build CANNOT read files (`load()` is sandboxed). Use the native binaries in `native/` (Sculta is called `forma` there, 0.4.6; Hullyeah 0.4.0; BoneDry 0.2.0; all sha256-verified from GitHub Releases, no Rust needed).
- Native Sculta caps imported meshes at 200K faces. Decimate first (`tools/blender_decimate.py`).
- Clipen needs Homebrew and Jolteon/Rootcause need Cargo: neither is installed.

## TRELLIS (image to 3D, `/ai/trellis-studio/runtime/trellis-cli`)
- Use the FULL-precision models in `/ai/trellis-studio/models` (q4 is not worth the speed loss, per the user).
- Pin the GPU with `GGML_VK_VISIBLE_DEVICES=<0|1>` and `--gpu 0`. Both are R9700s now; SETUP.md's map is stale.
- ~4 min per run at `--res 1024`. Helper: `tools/run_trellis.sh`.
- One crop in, one mesh out. It is right about the side it sees and invents the rest: front-only invents the back and a cleaver-shaped sword; back-only gives the backpack + wrench but invents the front. The 3/4 view is the best single input.
- Input crops are tiny (about 290x540 px), which is the main limit on fine detail (trim, rivets, ribs, pouches).

## Hullyeah on a TRELLIS mesh
- weld/repair/fill_holes: 1.6 s, one component, still not watertight, and the TEXTURE IS DROPPED (UVs are kept; re-attach with `tools/retexture.py`).
- voxel_remesh: watertight but fuzzy and untextured.
- uv_pack is the bottleneck: 10K faces 13 s, 30K+ faces did not finish in 120 s. bake_maps never ran. Not practical here.

## What worked best
- `tools/overlay.py` + `tools/score.sh`: silhouette IoU of a GLB against the sheet cutouts (front/back/side) plus a red/blue diff. It turned "does it look right" into a number. Cutouts come from TRELLIS `--dump-bg` (`avatar/trellis/*_cutout.png`).
- Scores: hand-built Sculta v5 = 0.816 / 0.832 / 0.669 (front/back/side); Aurum v5 = 0.904 / 0.899 / 0.765; Aurum v6 = 0.904 / 0.903 / 0.846.
- Blender headless (`tools/blender_views.py`, `blender_closeup.py`) renders any GLB for review.
