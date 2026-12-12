"""Throwaway spike: build index.html pairing synth and Stable Audio 3 candidates per sound."""
import os, sys

ROWS = [
    ("Footfall", "One heavy step on wet plating. Mass: sub thud, plate ring, splash, armour answering.",
     ["footfall_1.wav", "footfall_2.wav", "footfall_1_hall.wav", "footfall_run.wav"], ["footfall_s77.wav", "footfall_s1977.wav"]),
    ("March", "A measured walk in the hall (synth: the full scene below).",
     [], ["march_s77.wav", "march_s1977.wav"]),
    ("Armour shift", "Plates settling between steps.", ["armour_shift.wav"], ["armour_shift_s77.wav", "armour_shift_s1977.wav"]),
    ("Draw", "The slow mechanical draw, locking home.", ["draw_grind_hall.wav"], ["draw_grind_s77.wav", "draw_grind_s1977.wav"]),
    ("Hex-Lock reactor", "His chest reactor: one slow sub pulse per relay period (2.51 s). Use headphones or a sub.",
     ["reactor_pulse_loop.wav"], ["reactor_pulse_s77.wav", "reactor_pulse_s1977.wav"]),
    ("Relay answer", "The relay answering half a beat later, in the hall.", ["relay_answer_hall.wav"], ["relay_answer_s77.wav", "relay_answer_s1977.wav"]),
    ("Rain on steel", "Close rain on plating and pipes.", ["rain_near_loop.wav"], ["rain_steel_s77.wav", "rain_steel_s1977.wav"]),
    ("Keep ambience", "Distant rain through breaches, the size of the place.", ["rain_far_loop.wav"], ["keep_ambience_s77.wav", "keep_ambience_s1977.wav"]),
    ("Steam vent", "A vent still breathing.", ["steam_vent_loop.wav"], ["steam_vent_s77.wav", "steam_vent_s1977.wav"]),
    ("Lamp", "One of the few lit lamps.", ["lamp_buzz_loop.wav"], ["lamp_buzz_s77.wav", "lamp_buzz_s1977.wav"]),
    ("Pipes cooling", "Ticks and groans.", [], ["pipe_ticks_s77.wav", "pipe_ticks_s1977.wav"]),
]


def cell(folder, files):
    out = []
    for f in files:
        if os.path.exists(os.path.join(folder, f)):
            out.append(f'<div class="clip"><span>{f}</span><audio controls preload="none" src="{folder}/{f}"></audio></div>')
        else:
            out.append(f'<div class="clip missing">{f} (not generated)</div>')
    return "".join(out) or '<div class="clip missing">-</div>'


def main(root):
    os.chdir(root)
    rows = "".join(f"<tr><th>{t}<p>{d}</p></th><td>{cell('out_synth', s)}</td><td>{cell('out_ai', a)}</td></tr>"
                   for t, d, s, a in ROWS)
    scene = cell("out_synth", ["scene_walk_to_relay.wav"])
    html = f"""<!DOCTYPE html><html><head><meta charset="utf-8"><title>Foundry sound spike</title>
<style>body{{background:#0d0f13;color:#c9d1dc;font:15px/1.45 system-ui;margin:28px;max-width:1300px}}
h1{{font-weight:600;color:#fff}} table{{border-collapse:collapse;width:100%}} th,td{{border-top:1px solid #262c36;padding:12px;vertical-align:top}}
th{{width:24%;text-align:left;color:#f0c27a}} th p{{color:#8b95a3;font-weight:400;margin:4px 0 0}}
.clip{{margin:0 0 8px}} .clip span{{display:block;font-size:12px;color:#8b95a3}} audio{{width:100%}}
.missing{{color:#59616d;font-size:13px}} .lead{{color:#9aa4b2}} .scene{{background:#151922;padding:16px;border-radius:8px;margin:18px 0}}</style>
</head><body><h1>Foundry sound spike · synth vs Stable Audio 3 Small-SFX</h1>
<p class="lead">Throwaway candidates for the mass of BX-77 and the quiet keep. Listen on headphones or speakers with bass: the reactor and relay sit around 30–80 Hz.
For each row, note which column is closer and what is wrong (too light, too clean, too busy, wrong material).</p>
<div class="scene"><b>Synth scene · 24 s walk toward the relay</b><p class="lead">Measured march, armour, rain near and far, lamp, pipes. The reactor pulses throughout; the relay fades in and answers in step.</p>{scene}</div>
<table><tr><th>Sound</th><td><b>Hand synthesis</b> (Python, physical layers)</td><td><b>Stable Audio 3 Small-SFX</b> (two seeds)</td></tr>{rows}</table>
</body></html>"""
    open("index.html", "w").write(html)


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else ".")
