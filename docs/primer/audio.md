# Giving the Foundry a sound

BX-77 needs to sound heavy before the player sees his boots. His reactor supplies a slow beat. Across the courtyard, a second machine answers. Crossing the arch brings its response forward as the rain retreats. The player should hear the space change with eyes closed.

## Choosing the source

The first [experiment](../../audio/spike/synth.py) compared generated and synthesized takes. A boot landing has several events in quick succession. The initial thud excites the wet plate, then the armour moves and the room responds. The selected generated takes kept those events together. The electrical tones needed exact repeat periods and a consistent phase. Synthesis gave the team direct control of both. The final library uses each method where it worked best.

The [generation graph](../../audio/spike/sa3_run.py) pairs `stable_audio_3_small_sfx.safetensors` with `t5gemma_b_b_ul2.safetensors`. On the R9700 the original study reported roughly one second of generation per take. Its distilled preset used eight LCM steps, the simple scheduler and guidance 1. The local runner disables dynamic VRAM and memory mapping. The [library guide](../../audio/README.md) lists the replay commands.

For a new take, specify one action, the material, listener distance and the desired tail. For example, request one heavy boot hitting a wet hollow steel deck, a brief rattle above it and enough quiet time to hear the plate ring out. Compare several seeds against the same picture. Save the selection and provenance. See [NOTICE](../../audio/NOTICE) for the model notice and licensing notes. Check the applicable terms again before commercial distribution.

## Put each event on the right clock

- **Boots.** The controller changes the pose during turns. Sample each boot after that pose is applied. A lift above 3 cm arms the next contact. Landing within 1.2 cm of the tracked floor triggers it. No lift means no new step.
- **Shelter.** Between z = 15 and 19.7 m, crossfade the open and sheltered recordings. Steam and lamp sources follow object clusters. Courtyard and hall reverbs decay over 4.2 and 5.5 seconds.
- **Power.** A visual pulse repeats every 2π / 2.5 seconds. Schedule the reactor on the audio clock and its answer half a period later. The raw clock advances in buffers. Estimate its offset against elapsed time so the scheduler can plan between buffer boundaries. The measured alignment is a scheduling estimate. Speaker latency is separate.
- **Memory.** Each newly set bit in RelaySignal.Records sounds once. The opening triggers an impact and grind. The reply begins 5.5 seconds later and lasts six seconds. A linked hall retains a low response outside.

## Measure first, listen next

The first recorder sat beside an AudioSource and captured only a muted rain track. Moving the test listener to a child without sources and checking the quietest whole second caught that failure. The [asset tests](../../audio/test_prep.py) also check the rhythm of the footfall band. A low pulse and long overlapping tails can hide a clean attack. The initial mix reduced the beds and reactor and shortened footfall tails.

[Play the captured route](../../audio/chapter-route.ogg). Compare the first steady steps with the turn, listen for a discontinuity at shelter, then hear whether the opening leaves space for the reply. Repeat at low playback volume. The checks can detect silence, clock drift and overload. The balance still needs a listener.

## Decide in pure code, then listen

Two bugs shaped the second pass. First, a restored game would replay the opening impact, because "the records changed" looked the same as "the records loaded". Second, a tap and a hold of the same key had to mean different things. Both decisions now live in small pure functions: `CueLatch.Observe` and `ScanInput.Next`. A self-test runs them on every check without a scene, so they need no recording and no listening. Unity code then only feeds them state and plays what they return. The rule: put the decision where a test can reach it. Keep the sound where a listener can judge it.

Clocks still matter. The roll call first waited with `WaitForSeconds` and ran 0.2 s long, because each wait ends on a frame. It now schedules all six pings on the audio clock. A scheduled voice can be moved until it starts, so the relay pulse re-aims its next voice every frame. A frame hitch before the peak no longer knocks it off the glow.

The listener sits behind Boxwrench. A release cue mixed at the lock can sound too quiet from the camera. The opening has its own source so changing its audible range leaves the repeating pulse alone. Compare the recorded opening with the walk in both station orders.
