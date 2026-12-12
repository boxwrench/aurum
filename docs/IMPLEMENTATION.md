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

Use the latest confirmed narrative branch as the base. The shared main checkout contains concurrent edits. For an isolated follow-up, choose a fresh branch and directory, for example `git worktree add -b feature/relay-validation .worktrees/relay-validation feature/window-pacing`. Run checks in the worktree you actually changed. Keep other agents’ changes intact. Coordinate shared files and compare the current worktree with the shared copy before updating local review artifacts. Avoid simultaneous capture jobs writing the same temporary filenames.

## Next implementation steps

### 1. Verify both story routes

In [FoundryBench.cs](../golden_knight/Courtyard/Assets/FoundryBench.cs), `RelayRoute` starts at the arch and currently walks east first. It invokes `RelaySignal.Read()` directly. Add a west-first variant by parameterizing station order. Calculate expected record bits from the visited station indices. Start each route with fresh scene state. Keep the existing east-first run for regression coverage.

Check that a distant read does nothing, duplicate reads leave the same count, the lock rejects zero and one record, both orders unlock it, and the reply survives long enough to read. Verify the open link persists outside and resets on restart. Play once from spawn using physical F input. Check the camera against both doorway edges and toggle H and L. Record which checks were manual.

### 2. Measure the hall

`WindowPacing` currently samples z = −10, 0 and 8. Keep those controls. Add hall and dais views around z = 19.7 and 25 facing forward. Capture the dormant and linked states separately. Reach the linked state through normal interactions. Stabilize the view before sampling. Use the same 30 warmups and 180 samples as the existing test.

Follow the [timing procedure](development.md#live-window-timing). Report device, build, resolution, palette, vsync, state, median, p95, maximum and count above 25 ms. At 60 Hz the nominal interval is 16.67 ms. Compare with the same hardware and settings. Keep offscreen readback costs separate from window intervals. Investigate regressions before simplifying the approved optics.

### 3. Coordinate audio

The sound agent owns `feature/audio-environment`. At its reviewed revision `e26efee`, `RelayVoice.cs` reads proximity through `Response` and follows the visual pulse. In the narrative build, `Records` tracks the two stations and `Linked` persists after departure. Proximity alone cannot identify the moment the lock opens. Agree which sounds follow distance, each first read, opening and the delayed reply. Verify the pulse clock, prevent duplicate playback on repeated F presses, and listen while returning through the arch. Test in an integration worktree before claiming combined behavior.

### 4. Prepare the next candidate

Use [development.md](development.md) for Unity commands and [architecture.md](architecture.md) for file ownership. Run `python3 tools/check_aurum.py` and `git diff --check`. Build from a known source revision. Run the affected tests, inspect logs and captures, and extract the Linux archive into a fresh directory for a smoke test. Check the source ZIP and record SHA-256 hashes. Keep the previous candidate available. Update the HTML page, release evidence and roadmap together.

End the session with a short record of the tested revision, local archive names, passed and outstanding checks, decisions made without explicit direction, and the next concrete action.
