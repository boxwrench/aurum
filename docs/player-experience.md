# Aegis Goes Quiet · Player experience

**Target** — A 10–15 minute first playthrough through the Foundry, relay hall, processional bridge and lower archive. The player should feel the weight of a machine built to maintain a civilization and discover what it means when nobody answers. Earn the time through observation, decisions and consequences. Let experienced players move faster.

**Playable route** — Trace the dead east feed with V at the console or wall junction. Press F at the altar to the right of the dais to imprint the hilt. With the sword stowed, stand still at the junction near the entrance and press F. Follow the amber pulse to the console. Read both stations in either order with F, then connect at the dais. After the reply, return past spawn to the lift and descend. Cross the processional bridge and arch to the rail. Press F for six spatial echoes and lights. The end memory film follows, then a giant recessed red scanner passes across the Sovereign monument. Press F while still to inspect the supplied memory image. F closes it and returns control for the ride back. Films are silent picture with separate H3 FX and optional narration WAV stems in StreamingAssets. Space skips; H toggles captions. The packaged Linux player decoded all three films with ambience and narration in [the automated route](../golden_knight/validation/repair-checks.txt). Review sync and mix by ear. Story dialogue and visual interpretation remain provisional; published lore is recorded separately in [the story guide](boxwrench.md).

## Five principles for design reviews

| Principle | What the player should experience | What to observe |
| --- | --- | --- |
| Inevitability | BX-77 commits his weight to each step and stops with purpose. | Does the player feel in control while braking and reversing? |
| Scale | The relay dwarfs even an armored machine. | Can the player read the mechanism from the arch and still see the boots near the dais? |
| Isolation | A normally busy network has gone quiet. | What makes the player expect a response before they see the first record? |
| Intelligence | The player traces a fault and predicts what a repair will do. | Can they explain why they chose that control? |
| Consequence | A restored path changes light, motion and sound across the room. | On returning, can they identify which parts are still running? |

## Proposed first playthrough

| Approximate time | Player action | Direction and feedback |
| --- | --- | --- |
| 0–1 min · Arrival | Take control as BX-77 comes online. | Start with rain, a reactor pulse and the crimson scanner. Reveal the lit arch and accept movement promptly. Teach one input at a time. |
| 1–3 min · Silence | Follow the arch and investigate the missing roll call. | Show an abandoned maintenance post, numbered equipment and a stopped assembly line. Let the rain recede under cover. Leave space after the failed poll. |
| 3–7 min · Investigation | Explore either side of the hall. Recover the failed roll call and the surviving path into the past. | Give each station a distinct fault. Route light and sound down its conduit after recovery. Keep the remaining feed legible from the center. |
| 7–10 min · Restoration | Diagnose a break, restore continuity and operate the dais. | Let the player predict the result. Show a mechanical response, then carry power to the lock. A failed attempt should reveal what is missing and allow a retry. |
| 10–15 min · Contact | Send the warning, hear the reply and revisit the changed hall. | Build from moving sectors to the illuminated lens. Preserve the current 5.5 s reply delay as a comparison. Leave the camera under player control and allow time to read. |
| 10–15 min · Archive | Return through rain, descend, call the Keeps and inspect the Sovereign memory. | Shape a quiet transition from six echo lights to the end film, then scanner pass. Keep the still image a distinct player-controlled memory. Validate captions, optional voice and skip behavior. |

Sample phosphor terminal copy for the opening, subject to playtest.

```text
> BX-77 // SYSTEM ONLINE
> AEGIS NETWORK ........ OFFLINE
> POLLING KEEPS ........
> RESPONSES ............ 0
```

## East feed playtest

Start a new player at the arch without explaining the repair. Watch whether they notice the dark station beside the lit west one. When they scan, ask where they expect power to go. After the switch closes, do they follow the pulse and read the console? Record the first place they stop or retrace their steps. Repeat with a player who finds the altar first.

Use green for diagnostic text and keep BX-77’s optic crimson. Pair color with symbols, labels and motion. Offer a toggle alongside hold, support reduced motion and leave the center of the view clear. Test whether a player can locate and explain the break before adding historical signal overlays or more puzzle types.

## First-time playtest

Start a fresh session without a walkthrough. Keep the review page and its spoilers closed. Observe the first run silently. Note where the player pauses, backtracks, misses a cue or needs help. Record elapsed time at the arch, first recovery, lock and reply. Separate time spent investigating from time lost to unclear input.

Afterward ask what failed, what the two records revealed, what BX-77 sent, who answered and what the player wants to know next. Then test the opposite order, doorway camera, text readability and sound balance deliberately. Replay the route after changes.

| Build and settings | Station order and times | Observed action or quote | Intervention | Change to test | Retest result |
| --- | --- | --- | --- | --- | --- |
| Pending first observation | | | | | |

## Before expanding beyond the current route

- A new player can complete the chapter unaided and describe the discovery in their own words. Record confusion even on successful runs.
- Movement stays responsive, the camera clears both jambs and the sound of steps remains distinct through the opening. Review the planted turn, cape settling and lens against approved captures.
- Test adjusted text size, camera sensitivity, reduced motion, independent audio levels and non-color cues. A restored checkpoint should preserve recovered records and link state without repeating completed one-shot cues. A new game clears that state.
- Repeat both scripted orders, physical controls and an idle-desktop performance pass. Include the moving lock and doorway transition. Record frame-time outliers alongside medians and compare identical settings. Keep the previous package available.
- Validate all three silent WebM films in the packaged Linux player, including H captions, Space skip, timeout, optional `*.fx.wav` H3 stems and optional narration (`open.wav`, `send.wav`, `end.wav`). Confirm missing stems do not block play and listen for masking or abrupt transitions.

Track delivery in the [roadmap](../golden_knight/ROADMAP.md) and reproduction steps in the [implementation guide](IMPLEMENTATION.md).
