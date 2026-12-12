# Aurum implementation and working method

Start with [the handoff](HANDOFF.md) for the current build, [the roadmap](../golden_knight/ROADMAP.md) for priorities and [the style guide](boxwrench.md) for creative decisions. The project is a playable narrative about BX-77. A chapter should give the player something to discover through an action.

## How to work with the creator

1. State the player-visible change in plain language. Make routine implementation decisions independently, and flag assumptions that would change the story or an approved design.
2. Keep progress updates brief. Show what changed, how it was checked and what remains uncertain. Preserve approved work for direct comparison. Keep the planted pivot, deliberate gait, green terminal and glass relay as references.
3. Work on one reviewable change at a time. Check the result in the actual player. For visuals, match the camera, palette and resolution. For motion, include a clip with the boots and floor visible. Record negative results when they affect the next decision.
4. Codex CLI links are unreliable here. Put review material in `golden_knight/review.html` with relative paths. Keep old and new views easy to compare. Verify the local images, videos, controls and archive targets, then open the page for the creator. Include the launch command in chat.
5. Update the [handoff](HANDOFF.md) when ownership or the next task changes. Record creator feedback in the style guide. Distinguish verified behavior, proposed lore and subjective review. Report the branch and build separately. A local commit does not establish publication on GitHub.

## Start a session

From the shared repository, inspect before editing.

```sh
cd /ai/wrong-stack
git status --short
git worktree list
git log -1 --oneline feature/window-pacing
git log -1 --oneline feature/audio-environment
xdg-open /ai/wrong-stack/golden_knight/review.html
```

Use the combined audio and narrative branch as the base. The shared main checkout contains concurrent edits. For an isolated follow-up, choose a fresh branch and directory, for example `git worktree add -b feature/relay-validation .worktrees/relay-validation feature/audio-environment`. Run checks in the worktree you actually changed. Keep other agents’ changes intact. Coordinate shared files and compare the current worktree with the shared copy before updating local review artifacts. Avoid simultaneous capture jobs writing the same temporary filenames.

## Next implementation steps

1. Record a baseline using the [first-time playtest sheet](player-experience.md). Keep the scripted route as regression evidence. It cannot establish comprehension or physical input quality.
2. Film walking starts, braking, 180° reversals and the doorway from both sides. Keep floor seams visible. Compare input response, boot sliding and shoulder and cape settling with the approved planted turn. Try independent helmet tracking toward a station without steering the camera.
3. The failed poll, a failing lamp and a stalled motor are in. Check immediate movement and readable cues with hints hidden. Observe a fresh player before adding prompts.
4. Follow the [roadmap](../golden_knight/ROADMAP.md) through a single diagnostic fault and its repair. Diagnostic vision (V) already shows feeds, breaks and the lock ring from `RelaySignal.Records`. The fault state, reroute and settings screen are listed in the [scan handoff](handoff-scan.md). Preserve the existing lock and story order checks.

## Regression and release procedure

### 1. Verify both story routes

Run `PY=/ai/environments/comfyui-rocm714/bin/python tools/verify_chapter.sh` on Nautilus. The runner prints its temporary evidence directory first. It builds once, then runs independent west-first and east-first players. [RelayRoute](../golden_knight/Courtyard/Assets/FoundryBench.cs) walks from spawn and calls `RelaySignal.Read()` directly. Check the order marker in each log before comparing the WAV and JSON files. Keep the GPU free during captures.

Check that a distant read does nothing, duplicate reads leave the same count, the lock rejects zero and one record, both orders unlock it, and the reply survives long enough to read. Verify the open link persists outside and resets on restart. Play once from spawn using physical F input. Check the camera against both doorway edges and toggle H and L. Record which checks were manual.

### 2. Measure the hall

`WindowPacing` samples z = −10, 0 and 8. Keep those controls. It also measures hall and dais views around z = 19.7 and 25 facing forward. Capture the dormant and linked states separately. Reach the linked state through normal interactions. Stabilize the view before sampling. Use the same 30 warmups and 180 samples as the existing test.

Follow the [timing procedure](development.md#live-window-timing). Report device, build, resolution, palette, vsync, state, median, p95, maximum and count above 25 ms. At 60 Hz the nominal interval is 16.67 ms. Compare with the same hardware and settings. Keep offscreen readback costs separate from window intervals. Investigate regressions before simplifying the approved optics.

### 3. Review the combined soundscape

The combined branch includes the narrative work through a9525c5, the ink and punch look pass, and the slice audio: level buses, restore-safe cues, the roll call, neglect and diagnostic vision ([plan and rulings](superpowers/plans/2026-12-12-slice-sound-scan.md)). See [audio checks](development.md#combined-audio-checks) and the [recording](../audio/chapter-route.ogg). The relay stays faintly audible outside after linking. First reads, opening and reply have dedicated cues. Listen for buried steps, abrupt changes in rain, excessive reverb and masking at the reply. Coordinate any gain changes with the sound agent. Keep the measured mix for comparison.

### 4. Prepare the next candidate

Use [development.md](development.md) for Unity commands and [architecture.md](architecture.md) for file ownership. Run `python3 tools/check_aurum.py` and `git diff --check`. Build from a known source revision. Run the affected tests, inspect logs and captures, and extract the Linux archive into a fresh directory for a smoke test. Check the source ZIP and record SHA-256 hashes. Keep the previous candidate available. Update the HTML page, release evidence and roadmap together.

End the session with a short record of the tested revision, local archive names, passed and outstanding checks, decisions made without explicit direction, and the next concrete action.
