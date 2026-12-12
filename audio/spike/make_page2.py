"""Throwaway spike: round-2 listening page (Stable Audio 3 only, grouped by prompt)."""
import json, os
r2 = json.load(open("round2.json"))
notes = {
 "footfall_metal": "Footfall, more metallic: hollow riveted deck, sustained clang, long tail.",
 "footfall_echo": "Footfall, more echo: cathedral-sized hall, booming impact, distant decay.",
 "armour_dense": "Armour shift, dialled back: thick plates, dull thunk, explicitly no tinny rattle.",
 "armour_creak": "Armour shift, creak: low grind and a soft deep clunk, damped.",
 "draw_grind": "Draw, same prompt as your pick (s1977), four new seeds.",
 "draw_switch": "Draw, pushed toward the mechanical switch: clacking latches, ratchet, locking clunk.",
 "march": "March, same prompt as your pick (s77), four new seeds.",
}
def clip(path):
    return f'<div class="clip"><span>{os.path.basename(path)}</span><audio controls preload="none" src="{path}"></audio></div>'
KEEP = [("Hex-Lock reactor (synth)", "out_synth/reactor_pulse_loop.wav"), ("March", "out_ai/march_s77.wav"),
        ("Draw", "out_ai/draw_grind_s1977.wav"), ("Rain, sheltered", "out_ai/rain_steel_s77.wav"),
        ("Keep ambience", "out_ai/keep_ambience_s1977.wav"), ("Steam vent", "out_ai/steam_vent_s1977.wav"),
        ("Lamp (synth)", "out_synth/lamp_buzz_loop.wav"), ("Pipes cooling", "out_ai/pipe_ticks_s1977.wav"),
        ("Terminal / dial-up (synth, repurposed rain)", "out_synth/rain_near_loop.wav"),
        ("Relay answer (layered, synth-heavy)", "out_mix/relay_layer_synth_heavy.wav"), ("Rain, open", "out_ai3/rain_open_s707.wav")]
keep = "".join(f'<div><b style="color:#c9d1dc;font-size:13px">{t}</b>{clip(p)}</div>' for t, p in KEEP)
r3 = json.load(open("round3.json"))
notes.update({"rain_open": "Open-air rain: a dense wall of rainfall on plates, pipes and puddles, gutters gushing.",
              "rain_downpour": "Downpour on steel decking: drumming, splashing, streaming off ledges."})
relay = "".join(clip(f"out_mix/{n}.wav") for n in ["relay_layer_synth_heavy", "relay_layer_even", "relay_layer_sa3_heavy"])
rows3 = "".join(f'<tr><th>{k}<p>{notes[k]}</p></th><td class="grid">' + "".join(clip(f"out_ai3/{k}_s{s}.wav") for s in v["seeds"]) + "</td></tr>" for k, v in r3.items())
rows = "".join(f'<tr><th>{k}<p>{notes[k]}</p></th><td class="grid">' + "".join(clip(f"out_ai2/{k}_s{s}.wav") for s in v["seeds"]) + "</td></tr>" for k, v in r2.items())
open("index.html", "w").write(f"""<!DOCTYPE html><html><head><meta charset="utf-8"><title>Foundry sound spike · round 2</title>
<style>body{{background:#0d0f13;color:#c9d1dc;font:15px/1.45 system-ui;margin:28px;max-width:1300px}} h1,h2{{color:#fff;font-weight:600}} h2{{font-size:18px;margin-top:30px}}
table{{border-collapse:collapse;width:100%}} th,td{{border-top:1px solid #262c36;padding:12px;vertical-align:top}} th{{width:22%;text-align:left;color:#f0c27a}}
th p{{color:#8b95a3;font-weight:400;margin:4px 0 0}} .grid{{display:grid;grid-template-columns:repeat(3,1fr);gap:8px 14px}}
.clip span{{display:block;font-size:12px;color:#8b95a3}} audio{{width:100%}} .keep{{background:#151922;padding:16px;border-radius:8px;margin:16px 0}} a{{color:#f0c27a}}</style>
</head><body><h1>Foundry sound spike · round 2 (Stable Audio 3 Small-SFX)</h1>
<p>Synth is retired. Each row is one prompt, six seeds (four where the prompt already produced a keeper). Name the takes you would keep. <a href="round1.html">Round 1</a></p>
<div class="keep"><b>Keepers so far</b><div class="grid">{keep}</div></div>
<h2>Round 3 · open-air rain and the layered relay</h2><table>
<tr><th>Relay answer, layered<p>Synth hall body + SA3 s77 boom at three balances: synth-heavy, even, SA3-heavy.</p></th><td class="grid">{relay}</td></tr>{rows3}</table>
<h2>Round 2 · footfall, armour, draw, march</h2>
<table>{rows}</table></body></html>""")
