# Aurum implementation guide

See the [roadmap](../golden_knight/ROADMAP.md), [story guide](boxwrench.md) and [contributing guide](../CONTRIBUTING.md). Start the game from [the Unity project](../golden_knight/Courtyard/README.md) or open `golden_knight/review.html` locally for captured footage.

## Next implementation steps

1. Record a baseline using the [first-time playtest sheet](player-experience.md). Keep the scripted route as regression evidence. It cannot establish comprehension or physical input quality.
2. Film walking starts, braking, 180° reversals and the doorway from both sides. Keep floor seams visible. Compare input response, boot sliding and shoulder and cape settling with the approved planted turn. Try independent helmet tracking toward a station without steering the camera.
3. The failed poll, a failing lamp and a stalled motor are in. Check immediate movement and readable cues with hints hidden. Observe a fresh player before adding prompts.
4. Follow the [roadmap](../golden_knight/ROADMAP.md) through a single diagnostic fault and its repair. Diagnostic vision (V) already shows feeds, breaks and the lock ring from `RelaySignal.Records`. The fault state, reroute and settings screen are listed in the [diagnostic vision notes](diagnostic-vision.md). Preserve the existing lock and story order checks.

## Regression and release procedure

### 1. Verify both story routes

Run `PY=python3 tools/verify_chapter.sh` from the project root with the audio dependencies installed. The runner prints its temporary evidence directory first. It builds once, then runs independent west-first and east-first players. [RelayRoute](../golden_knight/Courtyard/Assets/FoundryBench.cs) walks from spawn and calls `RelaySignal.Read()` directly. Check the order marker in each log before comparing the WAV and JSON files. Keep the GPU free during captures.

Check that a distant read does nothing, duplicate reads leave the same count, the lock rejects zero and one record, both orders unlock it, and the reply survives long enough to read. Verify the open link persists outside and resets on restart. Play once from spawn using physical F input. Check the camera against both doorway edges and toggle H and L. Record which checks were manual.

### 2. Measure the hall

`WindowPacing` samples z = −10, 0 and 8. Keep those controls. It also measures hall and dais views around z = 19.7 and 25 facing forward. Capture the dormant and linked states separately. Reach the linked state through normal interactions. Stabilize the view before sampling. Use the same 30 warmups and 180 samples as the existing test.

Follow the [timing procedure](development.md#live-window-timing). Report device, build, resolution, palette, vsync, state, median, p95, maximum and count above 25 ms. At 60 Hz the nominal interval is 16.67 ms. Compare with the same hardware and settings. Keep offscreen readback costs separate from window intervals. Investigate regressions before simplifying the approved optics.

### 3. Review the combined soundscape

Use the [audio primer](primer/audio.md) and [sound library](../audio/README.md) to review boot contacts, roll call, narration and the reply. Keep a reference mix for comparison.

### 4. Prepare the next candidate

Use [development.md](development.md) for Unity commands and [architecture.md](architecture.md) for file ownership. Run `python3 tools/check_aurum.py` and `git diff --check`. Build from a known source revision. Run the affected tests, inspect logs and captures, and extract the Linux archive into a fresh directory for a smoke test. Check the source ZIP and record SHA-256 hashes. Keep the previous candidate available. Update the HTML page, release evidence and roadmap together.

End the session with a short record of the tested revision, local archive names, passed and outstanding checks, decisions made without explicit direction, and the next concrete action.
