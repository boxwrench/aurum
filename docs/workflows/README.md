# From lore artwork to a playable chapter

[Watch the opening](../../golden_knight/validation/echo-open.mp4) or [inspect the final sequence](../../golden_knight/validation/echo-echo.mp4). The three films are pre-rendered. Unity draws the bridge, six banks of lights and the scanner live, so you can change their timing without generating another film.

## Reproduce a shot

Each JSON file is a ComfyUI API graph, including the exact prompt, seed, models and audio decoder. The graphs use a local MiniMax H3 installation. Supply your own licensed models and a compatible ComfyUI installation. The game needs neither to play.

| Moment | Starting frame from the [lore gallery](https://www.boxwrench.dev/lore/) | Input filename | Graph |
| --- | --- | --- | --- |
| Opening | [Last Citadel](https://www.boxwrench.dev/images/lore/last-citadel.webp) | `open.webp` | [open.json](open.json) |
| Dais transmission | [Call to Past](https://www.boxwrench.dev/images/lore/call-to-past-signal-acquired.webp) | `send.webp` | [send.json](send.json) |
| Sixth echo | [Schiltron Sovereign](https://www.boxwrench.dev/images/lore/schiltron-sovereign.webp) | `end.webp` | [end.json](end.json) |

1. Save the starting frame under the indicated name in the ComfyUI input directory. You can substitute your own artwork.
2. Check the local model names in nodes 1, 2, 3 and 16. Node 4 describes camera movement, physical sounds and ambience. It asks for no speech or score so the narrator can be recorded separately. Nodes 10 and 17 decode the picture and sound.
3. From the repository root, submit one graph to an already running local server. Adjust the port for your installation.

```sh
jq '{prompt: .}' docs/workflows/open.json | curl --fail-with-body -H 'Content-Type: application/json' --data-binary @- http://127.0.0.1:8188/prompt
```

4. Review the resulting MP4 at full speed. Check gauntlet contact, helmet shape and flicker. Listen for unintended words. Each shot runs for 124 frames at 24 fps, about 5.17 seconds. Preview resolution is 768 × 416.
5. For an opening take saved as `take.mp4`, make a clean picture and effects stem in a scratch directory. Review both before replacing the matching files in [StreamingAssets](../../golden_knight/Courtyard/Assets/StreamingAssets).

```sh
ffmpeg -i take.mp4 -an -c:v libvpx -b:v 4500k -crf 6 -pix_fmt yuv420p open.webm
ffmpeg -i take.mp4 -vn -af 'loudnorm=I=-23:TP=-3:LRA=9,afade=t=in:d=0.12,afade=t=out:st=4.70:d=0.45' -ar 48000 -c:a pcm_s16le open.fx.wav
```

## Keep the voice independent

The [narration recipe](../../audio/README.md#narrator-voice) turns [three lines](../../audio/narration.json) into vocoded WAVs with Kokoro. The narrator uses `open.wav`, `send.wav` and `end.wav`. Keep the caption text in [ChapterFilm.cs](../../golden_knight/Courtyard/Assets/ChapterFilm.cs) in sync. The player starts the ambience and narrator on the first decoded frame. The World and Signal buses control their levels independently.

## Check the result

Run `python3 audio/test_narrator.py` to check the speech windows. Build the [Unity project](../../golden_knight/Courtyard/README.md) and run the Linux player with `-aurumDescent -aurumCinema -westFirst -logFile /tmp/aurum-films.log`. Run `python3 audio/test_narrator.py --log /tmp/aurum-films.log` from the repository root. [Example route log](../../golden_knight/validation/echo-checks.txt).

See the [project license](../../LICENSE) and [audio notices](../../audio/NOTICE) before redistributing.
