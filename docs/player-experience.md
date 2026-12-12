# Aegis Goes Quiet · Player experience

**Target** — A 10–15 minute first playthrough in the Foundry, relay hall and optional archive overlook. The player should feel the weight of a machine built to maintain a civilization and discover what it means when nobody answers. Earn the time through observation, decisions and consequences. Let experienced players move faster.

**Playable today** — Build 487d599 uses a hilt seal. Read both amber stations with F. Press F at the right altar to imprint the hilt. Stop at the central lock with the sword stowed and press F to connect. Space skips the shot. It includes a return past spawn and a two-way lift to a memory of the Schiltron Sovereign. It supports both station orders, a two-record lock, a reply from Earth and a link that stays open until restart. The following design expands that route. The scanner, engineering puzzle, introduction and save system are proposals. Dialogue and diagnostics are game interpretations. See the [story guide](boxwrench.md) for published lore.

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

Sample phosphor terminal copy for the opening, subject to playtest.

```text
> BX-77 // SYSTEM ONLINE
> AEGIS NETWORK ........ OFFLINE
> POLLING KEEPS ........
> RESPONSES ............ 0
```

## First diagnostic vision prototype

Try one broken feed in the existing hall. Scanning reveals direction of flow, the last powered junction and a break. The player follows the conduit and uses the existing interaction to reroute power. A moving pulse reaches the station, its mechanism engages and its status changes. Scanning again confirms continuity. Keep both station orders possible and preserve a working route for comparison.

Use green for diagnostic text and keep BX-77’s optic crimson. Pair color with symbols, labels and motion. Offer a toggle alongside hold, support reduced motion and leave the center of the view clear. Test whether a player can locate and explain the break before adding historical signal overlays or more puzzle types.

## First-time playtest

Start a fresh session without a walkthrough. Keep the review page and its spoilers closed. Observe the first run silently. Note where the player pauses, backtracks, misses a cue or needs help. Record elapsed time at the arch, first recovery, lock and reply. Separate time spent investigating from time lost to unclear input.

Afterward ask what failed, what the two records revealed, what BX-77 sent, who answered and what the player wants to know next. Then test the opposite order, doorway camera, text readability and sound balance deliberately. Replay the route after changes.

| Build and settings | Station order and times | Observed action or quote | Intervention | Change to test | Retest result |
| --- | --- | --- | --- | --- | --- |
| Pending first observation | | | | | |

## Before expanding beyond the hall

- A new player can complete the chapter unaided and describe the discovery in their own words. Record confusion even on successful runs.
- Movement stays responsive, the camera clears both jambs and the sound of steps remains distinct through the opening. Review the planted turn, cape settling and lens against approved captures.
- Test adjusted text size, camera sensitivity, reduced motion, independent audio levels and non-color cues. A restored checkpoint should preserve recovered records and link state without repeating completed one-shot cues. A new game clears that state.
- Repeat both scripted orders, physical controls and an idle-desktop performance pass. Include the moving lock and doorway transition. Record frame-time outliers alongside medians and compare identical settings. Keep the previous package available.

Track delivery in the [roadmap](../golden_knight/ROADMAP.md) and reproduction steps in the [implementation guide](IMPLEMENTATION.md).
