# Foundry validation · 12 December 2026

## Full chapter · b2056c1

[Checks and frame intervals](chapter.txt) · [Archive hashes](b2056c1.sha256) · [West-first recording](../../audio/chapter-route.ogg) · [Window timings](../review.html#pace)

Separate players walked from spawn in each order. Duplicate reads, empty and partial lock attempts, repeated activation and return all passed. Each run played two records and one opening. Reply delay was 5.50 s. West and east listener peaks were 0.579 and 0.651. The opening exceeded the walk by 3.08 and 3.10 dB respectively. The exported Ogg passed the same recording checks. Scripted reads bypass the physical F key. The camera swept 72 angles at each of five locations, including both sides of the doorway.

**Timing caveat.** Lore v3, Vulkan, vsync 1, 60 Hz desktop. Each stationary sample covers 180 intervals after 30 warmup frames. The display R9700 was at 98–99% utilization during spot checks while another graphics process was active. The second pass restricted Vulkan to the other R9700 using `DRI_PRIME=pci-0000_06_00_0!`. Both runs still presented through the same desktop. The samples cover settled views, excluding the opening animation. Repeat on an idle desktop before changing the approved optics.

A control run of the archived 0b30e79 build on this desktop measured 24.140 ms median at 1440p spawn, compared with 24.315 ms for b2056c1 and 16.658 ms in its historical test. The smaller control window was resized to 1920 × 1043 and cannot be compared directly with 1080p. The extracted chapter route used 1280 × 683 and 720 × 540 for screenshots. The four chapter timing runs used the requested dimensions.

## Combined sound candidate dc61498

[Check output](audio.txt) · [Archive hashes](dc61498.sha256) · [Route recording](../../audio/route-recording.ogg)

The Vulkan route on the R9700 passed 39 assertions, including 17 narrative checks. The largest estimated clock error over 19 pulses was 2.84 ms. Two records played once each, one lock opened and the reply fired after 5.50 s. The listener peak was 0.879. Both the captured WAV and review Ogg passed the recording test. Idle, display, movement and extracted-player smoke checks passed separately. These measurements do not establish playback latency or perceived balance. Listen before approving the mix.

## Phosphor and optics · a5a33af

[Windowed and batch checks](phosphor.txt) cover the relay, smoke route, traversal and display tests on the R9700. The extracted player passed the windowed Vulkan smoke test. See the [image comparison](../review.html#optics), [compact capture](phosphor-compact.jpg) and [archive hashes](a5a33af.sha256). The optics use an analytic glass approximation and modeled light sources. Performance timings below predate this pass.

## Playable chapter study · f5c3d1e

The extracted Linux player completed [17 relay checks](story.txt) on the R9700. The route begins at the arch, tests the sealed lock, walks east then west, opens the path and returns outside. The test invokes the interaction method directly. Physical F input and west-first play need manual review. See the [local review page](../review.html) and [archive hashes](f5c3d1e.sha256). The earlier candidates below predate the interactive chapter.

## Relay candidate 9e75b17

The [approach, hall and dais](relay.jpg) were captured with Lore enabled in a 1280 × 720 Vulkan window on the R9700. [Recorded assertions](relay.txt) cover the relay round trip and courtyard regression checks. All seven relay checks passed. The extracted player passed the windowed smoke check. The source ZIP passed its integrity check. Verify [both archives](9e75b17.sha256) from golden_knight with `sha256sum -c validation/9e75b17.sha256`.

The room is new. The timings below are historical courtyard measurements. Repeat the [manual and automated checks](../../docs/development.md) before accepting indoor performance or sound.

## Earlier courtyard baseline

**Candidate c64d8ae** passed the automated movement and camera route in the extracted Linux build. The rain sound passed a signal check. Windowed Vulkan passed after the host upgrade repair. Manual play and listening remain open.

## Release provenance

- Fresh Git worktree at `c64d8ae8120583c7718ba018de1314ad8ecb4951` with the LFS assets available. No pre-existing Unity Library or build cache in that worktree.
- Unity 6000.0.85f2, revision b028303d8e7d, Linux x86-64, built-in renderer. The player was built with LocalBuild.Linux. The source zip is the Unity project, excluding local caches.
- [Checksums](SHA256SUMS) cover the local archives. Verify from golden_knight with `sha256sum -c validation/SHA256SUMS`. Extract the player into an empty directory, then launch `./Aurum-c64d8ae/Aurum.x86_64`.
- [Selected log lines](checks.txt) include the checks and measurements. [Development instructions](../../docs/development.md) cover reproduction.

## Movement and visibility

The extended route reached the gate, reversed to spawn, hit and rounded a column, approached the pipe barrier and outer wall, sampled three 360° camera orbits at 5° intervals, checked the held and restored animation poses and resumed movement. The closest sampled camera distance was 0.72 m. No sampled pivot-to-camera ray crossed a layer 8 obstruction. These tests cannot rule out every visual intersection or foot slide.

[Four views at 4:3 and 16:9](angles.jpg) show the hint bar fitting at 720 × 540 and 960 × 540. Side views were captured with hints off. The audio loop now crossfades 100 ms across the wrap. Peak 0.2078 and RMS 0.0455 are raw sample amplitudes. Boundary change 0.0425 was below the automated threshold of six times mean adjacent change 0.0225. Confirm loudness and seam quality by ear.

## Radeon results

[Station captures](stations.jpg) show spawn, center columns and the gate. Each cell gives median / 95th percentile milliseconds for 120 frames after 24 warmup frames at 2560 × 1440 with 2× MSAA. Each row uses the same static camera and Lore palette with one effect disabled per comparison. The nominal 60 Hz budget is 16.67 ms.

| Location | All effects | No reflection | No rain streaks | No steam |
| --- | ---: | ---: | ---: | ---: |
| Spawn | 1.436 / 1.859 | 1.303 / 1.740 | 1.423 / 1.898 | 1.404 / 1.692 |
| Center | 1.439 / 2.325 | 1.282 / 1.588 | 1.394 / 1.825 | 1.374 / 1.659 |
| Gate | 1.312 / 1.590 | 1.203 / 1.433 | 1.315 / 1.789 | 1.335 / 1.695 |

**Scope.** AMD Radeon AI PRO R9700, RADV GFX1201, Mesa 26.2.4, Unity Vulkan in batch mode. Elapsed wall time includes a synchronized one-pixel readback and excludes desktop presentation. Frame simulation advances at a fixed 30 Hz. These numbers describe the benchmark workload, not delivered FPS. The test discarded an earlier blank-frame run and now checks image variation.

Removing planar reflections reduced median cost by 0.109–0.157 ms and lost the reflected arches and lamp streaks. Rain and steam differences were smaller and varied in sign. Keep all three effects for now. Repeat on a presentation-capable desktop before selecting quality tiers.

The desktop available for the original test lacks DRI3. Windowed checks used llvmpipe. The Radeon offscreen run used distribution libdrm libraries only for the player process. No host libraries or system settings changed.

The extracted build passed the offscreen Vulkan smoke check. A separate windowed OpenGL retry on llvmpipe timed out after 75 seconds before logging the first pose. Repeat the windowed smoke check after restoring desktop acceleration.

## After the reboot

On kernel 7.0.0-48 with Ubuntu libdrm 2.4.134, the extracted candidate opened a 1280 × 720 Vulkan swapchain on the R9700 without a process override. Focus the game window during automation. The smoke route passed after focus and all 12 benchmark image checks passed.

The windowed benchmark still renders to a 2560 × 1440 texture. Full effects took 1.444 / 2.360 ms at spawn, 1.429 / 2.297 ms at center and 1.338 / 1.415 ms at the gate (median / p95). These samples measure render work with readback. Displayed frame pacing remains unmeasured.

## Candidate 0b30e79 · live window

Same Unity version, R9700 Vulkan, 60 Hz with vsync enabled. The extracted player passed the smoke route. The automated traversal and audio signal checks passed. The [four angles at both aspect ratios](radeon.jpg) show a clear silhouette against the dark rear wall and a visible HUD in the front and rear views. Manual controls and listening still need review.

[Station captures](window.jpg) and [test output](window.txt) cover 180 end-of-frame intervals per station after 30 warmups. Values are median / p95 in milliseconds.

| Window | Spawn | Center | Gate |
| --- | ---: | ---: | ---: |
| 1920 × 1080 | 16.661 / 16.795 | 16.676 / 16.818 | 16.673 / 16.816 |
| 2560 × 1440 | 16.658 / 16.797 | 16.662 / 16.796 | 16.663 / 16.806 |

No sample exceeded 25 ms. The slowest was 23.905 ms at center. These short, stationary samples include vsync waiting and cannot detect every compositor drop or traversal hitch. Both real-time gate approaches passed. Check the [archive hashes](0b30e79.sha256) from golden_knight with `sha256sum -c validation/0b30e79.sha256`.
