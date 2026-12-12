# Slice sound and scan · design

Three pieces of the vertical slice (`docs/player-experience.md`, roadmap items 3, 4 and 6) that sit in the sound-and-look lane. None of them edits runtime-owned files (Courtyard, FoundryBench, RelayHall, RelaySignal, Yard, Storm, UpperWorks). Each follows the existing pattern: a bootstrap adds components, which read the runtime's public state.

## 1 · Checkpoint-safe cues and audio levels

**Why:** the brief says a restored checkpoint must keep the records and link "without repeating completed one-shot cues", and asks for independent audio levels.

- **Cues.** RelayVoice adopts RelaySignal's `Records` and `Linked` silently the first time it sees them. Only changes after that are voiced. A save system that restores state before the first frame then gets no replayed reads, opening or reply.
- **Levels.** Four buses, each a volume set in code:
  - **Steps:** footfalls, armour, draw.
  - **World:** beds, rain, emitters, pipes, neglect.
  - **Signal:** reactor, relay, boom, stations, opening, reply, terminal, poll.
  - **Scan:** scan sounds.

  `AudioLevels.Set(bus, 0..1)` persists in PlayerPrefs, alongside the existing master and mute in AudioBoot. Each source carries its bus and base volume, and the scripts multiply the bus level in. There is no settings screen: that belongs to the runtime/UI work for item 6, which calls this API.
- **My call: buses in code, not an AudioMixer asset.** Unity has no public API to create a mixer outside the Editor, and code buses are testable in batch runs. *Cost if wrong: moving to a mixer later is a mechanical change.*

## 2 · Diagnostic vision prototype (look and sound layer)

**Why:** brief item 4 asks for one traceable fault with readable power flow and a non-colour cue. It must be tested before adding puzzle types.

- **Input:** tap **V** to toggle the scan, or hold **V** to scan while held, as the brief asks. V is unused.
- **What the scan shows.** The two existing feeds are drawn as world-space overlays just above the floor conduits, along the path RelayHall already lays: station (±3, 22) → (±3, 25.38) → (0, 25.38) → lock.
  - **Unrecovered feed:** a dashed dim line and a pulsing **✕** break glyph at the station head. That is the last junction before the fault.
  - **Recovered feed:** bright chevrons moving from the station to the lock.
  - **At the lock:** a ring with one notch per live feed.
  - **Colour:** green diagnostic colour against BX-77's crimson optic.
  - **Non-colour cues:** glyph shape (✕ against chevrons), motion and sound.
  - **Screen treatment:** a light green tint, scanlines and a vignette, with the centre of the view kept clear.
  - **Reduced motion:** chevrons hold still and the break glyph stops pulsing.
- **What the scan sounds like:** synthesis, since it won on electrical sounds.
  - A rising sweep on and a falling sweep off.
  - A soft tone travelling along each live feed with its chevrons, placed in 3D, so a feed can be followed by ear.
  - An intermittent crackle at each break.
- **My call: no new mechanics.** The scan visualises the state that exists today (which station is recovered). The "reroute power" interaction belongs to the runtime owner. I'll write a handoff note with the API the scan would read from a real fault. *Cost if wrong: the prototype shows the look and sound, but not the puzzle.*
- **My call: the path coordinates are copied from RelayHall** into one constant table, with a comment pointing at the source. The roadmap already lists extracting shared layout data. *Cost if wrong: the overlay drifts if the hall layout changes.*

## 3 · Opening poll and neglected machinery

**Why:** brief item 3 and the Isolation principle ("what makes the player expect a response?"), plus the arrival beat: "the failed roll call… leave space after the failed poll".

- **The poll.** About 1.5 s into a new session, BX-77 sends a roll call: a row of outgoing pings, each followed by a short listening window of open line hiss. Nothing answers. The rain swells slightly afterwards and the beds return. It plays once per session (a new game), never after a restored checkpoint. It is synthesised.
- **Neglected machinery,** chosen to be quiet rather than busy:
  - **A failing lamp:** one of the far-row lamps (z = −6), not the arch lamps, which guide the player. It flickers at irregular intervals, and an electrical crackle is synced to each dip in its light.
  - **A stalled line:** a heavy motor at the courtyard's side wall tries to turn over every 25–45 s, groans and dies with a clunk. I'll generate SA3 candidates (physical sound, which suited the model) and pick one by measurement. You choose by ear.

## Verification

Each piece gets AudioCheck assertions in the existing `ASSERT` format, run by `audio/check.sh`:

- **Late join:** a second RelayVoice added after the lock opens voices nothing.
- **Levels:** setting a bus to 0 silences exactly its sources and restoring brings them back. Automated runs never write preferences.
- **Scan:** toggled at fixed route points, the scan shows two breaks before any record, one after the first and none after both, with chevrons on the live feeds. It sounds on and off once each. Captures go to `/tmp/aurum-scan-*.png` for review.
- **Poll:** the idle run hears the expected ping count within the first 5 s, once.
- **Lamp:** crackles match light dips one for one.
- **Existing checks** still pass. A new route recording is made.

Not covered: whether a first-time player understands the scan. That's the playtest sheet's job.
