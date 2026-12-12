# Build and verify Aurum

Use a shell at the workspace root. The project pins [Unity 6000.0.85f2](../golden_knight/Courtyard/ProjectSettings/ProjectVersion.txt), the built-in renderer and classic input. Use an activated editor with Linux Standalone support for the player. Close any interactive editor using this project before running batch commands. The editor and batch process cannot hold the same project lock.

## Fast check

```sh
python3 tools/check_aurum.py
```

This reads the source tree with Python 3 and no third-party dependencies. It checks local documentation links, Unity metadata and the asset handoff. The root npm test script is a placeholder. Use the runtime checks below for animation and rendering.

## Open and rebuild

The existing [scene](../golden_knight/Courtyard/Assets/Foundry.unity) is ready to play. Set the editor path once in the same shell. Adjust it if Unity is installed elsewhere.

```sh
UNITY="$HOME/Unity/Hub/Editor/6000.0.85f2/Editor/Unity"
PROJECT="$PWD/golden_knight/Courtyard"
LOGS="$(mktemp -d)"
echo "$LOGS"
```

**Only for intentional scene regeneration**, save a backup or work in a clean copy. [AurumSetup.Create](../golden_knight/Courtyard/Assets/Editor/AurumSetup.cs) checks both FBXs, writes Foundry and replaces the build scene list. Look for `AURUM_SCENE_READY` in the log.

```sh
"$UNITY" -batchmode -nographics -projectPath "$PROJECT" -quit \
  -executeMethod AurumSetup.Create -logFile "$LOGS/setup.log"
```

## Test the route

```sh
timeout -k 5 120 "$UNITY" -batchmode -nographics -projectPath "$PROJECT" \
  -executeMethod LocalBuild.Test -aurumSmoke -logFile "$LOGS/play.log" &&
  grep -F 'PLAY_CHECK True' "$LOGS/play.log"
```

Leave off `-quit` for this command. [RouteCheck](../golden_knight/Courtyard/Assets/RouteCheck.cs) exits after the simulated walk, run, stop and orbit. It checks relative foot movement, forward distance, player height, camera proximity and the camera's final side. A failed assertion returns 2. A timeout or missing marker needs investigation. Read the first exception in the log before diagnosing later errors.

## Build and run on Linux

```sh
"$UNITY" -batchmode -nographics -projectPath "$PROJECT" -quit \
  -executeMethod LocalBuild.Linux -logFile "$LOGS/build.log" &&
  grep -F 'BUILD_RESULT Succeeded' "$LOGS/build.log"
```

Use a graphical session for the standalone test. The player overwrites four captures at `/tmp/aurum15.png`, `/tmp/aurum40.png`, `/tmp/aurum70.png` and `/tmp/aurum95.png`. Run one test at a time. Check timestamps before using the images.

```sh
"$PROJECT/Build/Aurum.x86_64" -aurumSmoke -screen-fullscreen 0 \
  -screen-width 960 -screen-height 540 -logFile "$LOGS/player.log" &&
  grep -F 'PLAY_CHECK True' "$LOGS/player.log"
```

Launch `"$PROJECT/Build/Aurum.x86_64"` without flags to play. Check [the controls](../golden_knight/Courtyard/README.md), turn close to a pillar, cross the arch, approach the relay, return, toggle hints, stop and reverse Draw. Confirm the camera clears walls, the cape stays readable, reflections follow the camera and the sound loops cleanly. The automated route does not cover these checks. Software rendering is useful for visual inspection. Measure target performance on the intended GPU.

## Publish a local candidate

Choose a fresh output filename. Include the executable, shared libraries and data directory together. Include current controls in the release notes. For a source archive, include Assets with metadata, Packages, ProjectSettings, the project README and its ignore file. The player archive alone cannot recreate the source.

```sh
tar -czf "$LOGS/Aurum-Lore-v3-Linux.tar.gz" --transform='s,^Build,Aurum-Lore-v3,' -C "$PROJECT" Build
tar -tzf "$LOGS/Aurum-Lore-v3-Linux.tar.gz" > "$LOGS/contents.txt"
sha256sum "$LOGS/Aurum-Lore-v3-Linux.tar.gz"
```

Extract into an empty directory and rerun the player check there before distributing. Record the build revision, editor version, checksum and test outcomes with the release.

## Extended Foundry validation

Run these separately from the extracted player directory. Each writes a log. The capture paths in /tmp are shared across runs.

```sh
./Aurum.x86_64 -batchmode -nographics -aurumTraverse -logFile traverse.log
./Aurum.x86_64 -screen-fullscreen 0 -aurumReview -logFile review.log
./Aurum.x86_64 -batchmode -force-vulkan -aurumBench -logFile bench.log
```

Check the renderer in the log before reporting hardware results. For the [December measurements](../golden_knight/validation/README.md), the test host required a process-local prefix on the benchmark command, `LD_PRELOAD=/usr/lib/x86_64-linux-gnu/libdrm.so.2:/usr/lib/x86_64-linux-gnu/libdrm_amdgpu.so.1`. Leave it off on a working host. Repeat the route in a live window for presentation timing and listen through a rain loop boundary.

## Live window timing

Run the extracted player with a visible window on the test monitor.

```sh
./Aurum.x86_64 -force-vulkan -screen-fullscreen 0 -screen-width 2560 -screen-height 1440 -aurumPace -logFile pace.log
grep -E 'PACE_|ASSERT|FOUNDRY_FAILURES' pace.log
```

Verify the actual resolution, GPU and vsync setting in PACE_DEVICE. Leave the window visible. Automated modes continue when focus changes. At each station the test skips 30 frames and times 180 consecutive end-of-frame intervals with the normal HUD and simulation clock. Screenshots follow sampling. The final check runs toward the gate. Require seven PACE_MS lines (spawn, columns, arch, hall, dais, linked dais and linked hall) and FOUNDRY_FAILURES 0. Compare p95 and intervals longer than 25 ms at 60 Hz. These are application timings, not physical monitor scans.

## Verify the relay hall

From an extracted Linux player directory, run the graphical test separately from other capture jobs.

```sh
./Aurum.x86_64 -force-vulkan -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -aurumRelay -logFile relay.log
grep -E 'ASSERT|FOUNDRY_FAILURES' relay.log
```

Expect the route, record and link assertions to pass and `FOUNDRY_FAILURES 0`. The test walks from the courtyard spawn and writes `/tmp/aurum04-approach.png`, `/tmp/aurum04-hall.png` and `/tmp/aurum04-core.png`. Compare with the [recorded route](../golden_knight/validation/phosphor-hall.jpg). The test walks the east station first, invokes the same interaction method as F and checks the link after departure. Append `-westFirst` to reverse the order. Repeat manually from spawn using F at the west station first, orbit at both jambs, toggle the palette with L, and return through the arch. Check that the support columns do not hide the character and rain streaks stop inside.

## Combined audio checks

Run from the audio branch root. Close the Unity editor for this checkout and avoid simultaneous GPU-heavy games during timing measurements. The runner builds a player, checks idle in batch mode and opens a 640 × 360 Vulkan window for the route. It overwrites the previous WAV and JSON marks in /tmp. Run only one capture job at a time.

```sh
PY=/ai/environments/comfyui-rocm714/bin/python
"$PY" -I audio/test_prep.py golden_knight/Courtyard/Assets/Resources/Audio
LOGS="$(mktemp -d)"
LOGS="$LOGS" audio/check.sh
"$PY" -I audio/test_prep.py --route /tmp/aurum-audio-route.wav
```

Expect AUDIO_FAILURES 0 in idle and route logs plus FOUNDRY_FAILURES 0 in the route log. The idle run also checks the roll call and the pure cue and input logic. The route also checks level buses, the failing lamp, the motor, diagnostic vision (captures in `/tmp/aurum-scan-0.png` to `-2.png`) and that far sounds fade to silence. Check the renderer, a median beat error under 5 ms and steady pulses under 10 ms, detected boot contacts, 2/2 reads, one opening, 5.5 s reply delay, peak below full scale and a non-silent mix. Keep the log for any timing miss. Repeat under idle GPU conditions before attributing the cause. Use `NOBUILD=1` only with a known matching player. The [primer](primer/audio.md) explains what still needs listening.


### Full chapter regression on Linux

Run `PY=/ai/environments/comfyui-rocm714/bin/python tools/verify_chapter.sh` on Nautilus or point PY at a Python environment with the audio dependencies. Use a visible desktop. The script builds once and sequentially checks both station orders, recorded mixes, traversal, and live timings. Each run prints a private temporary directory containing the logs, paired WAV and JSON files, and timing screenshots. Inspect the reported GPU and long frames even on success. Avoid concurrent captures because the player reuses names in /tmp.

For a single reverse-order audio run use `audio/check.sh -westFirst`. The scripted interactions bypass keyboard input. Also play with F, H and L before signing off.


### Matched movement study

Run `AURUM_STUDY=$(mktemp -d) ./Aurum.x86_64 -batchmode -force-vulkan -aurumMarch -logFile motion.log` from an extracted preview. Set AURUM_STUDY to a known empty directory to keep the PNG sequences together. Offscreen captures use 800 × 600 at a simulated 30 Hz. Compare matching frame numbers and camera angles. REVERSE measures root travel from input reversal, MARCH samples contact slip and PIVOT measures boot support. Use `-aurumTraverse` for five orbit sweeps. The batch relay route skips screenshots and resizing. Keep using a visible player for display checks.


### Upper hall review

Run `AURUM_STUDY=/tmp/aurum-vault AURUM_TILT=1 ./Aurum.x86_64 -batchmode -force-vulkan -aurumVault -logFile vault.log` in the extracted directory. Check the master gain, pulse count, single-feed and linked states, and inspect the tilt frames for clipping. Omit AURUM_TILT for stills only. The movement, listening and live window checks remain separate.

## Sovereign descent

Run `AURUM_STUDY=/tmp/sovereign ./Aurum.x86_64 -batchmode -force-vulkan -aurumDescent -logFile descent.log`. Append `-westFirst` to reverse station order. Set AURUM_RIDE=1 to record boarding, the ride and a lateral camera study at a simulated 30 Hz. Add -skipKey to verify the skip path. Set AURUM_KEY=1 with -aurumVault for the key shot. Check the rail stop, picture dimensions and return state as well as the failure count.
