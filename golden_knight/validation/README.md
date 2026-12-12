# Foundry validation · 12 December 2026

**Candidate c64d8ae** passed the automated movement and camera route in the extracted Linux build. The rain sound passed a signal check. Manual play, listening and hardware window presentation remain open.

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

The desktop available for this test lacks DRI3. Windowed checks used llvmpipe. The Radeon offscreen run used distribution libdrm libraries only for the player process. No host libraries or system settings changed.

The extracted build passed the offscreen Vulkan smoke check. A separate windowed OpenGL retry on llvmpipe timed out after 75 seconds before logging the first pose. Repeat the windowed smoke check after restoring desktop acceleration.
