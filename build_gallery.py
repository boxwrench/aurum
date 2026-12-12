import glob, os, html, sys
root = sys.argv[1]
pngs = sorted(glob.glob(os.path.join(root, "out", "knight_v*.png")), key=lambda p: int(os.path.basename(p)[8:-4]), reverse=True)
cards = []
for p in pngs:
    n = os.path.basename(p)[:-4]
    note_path = os.path.join(root, "out", n + ".txt")
    note = open(note_path).read() if os.path.exists(note_path) else ""
    mt = int(os.path.getmtime(p))
    v = n.split("_")[1]
    diffs = sorted(glob.glob(os.path.join(root, "out", f"diff_{v}_*.png")))
    dh = "".join(f'<div style="text-align:center"><img src="out/{os.path.basename(d)}?{int(os.path.getmtime(d))}" style="height:220px"><br><small>{os.path.basename(d)[len("diff_"+v+"_"):-4]}</small></div>' for d in diffs)
    dh = f'<div style="display:flex;gap:8px;margin-top:6px">{dh}</div>' if dh else ""
    sc = ""
    sp = os.path.join(root, "out", f"score_{v}.txt")
    if os.path.exists(sp): sc = "<pre>" + html.escape(open(sp).read()) + "</pre>"
    cards.append(f'<section><h2>{n}</h2><img src="out/{n}.png?{mt}">{dh}{sc}<pre>{html.escape(note)}</pre></section>')
tr = ""
notes = {"front":"front crop only: 224 s, one R9700",
         "threequarter":"3/4 crop: 215 s",
         "side":"side crop: 358 s",
         "back":"back crop: 264 s"}
for n, (inp, sheet) in [("front",("trellis_input.png","trellis_sheet.png")),
                        ("threequarter",("tr_threequarter_input.png","tr_threequarter_sheet.png")),
                        ("side",("tr_side_input.png","tr_side_sheet.png")),
                        ("back",("tr_back_input.png","tr_back_sheet.png"))]:
    sp = os.path.join(root, "out", sheet)
    if not os.path.exists(sp): continue
    mt = int(os.path.getmtime(sp))
    tr += f'<section><h2>TRELLIS from {n} view</h2><div style="display:flex;gap:8px;align-items:flex-start"><img src="out/{inp}" style="width:16%"><img src="out/{sheet}?{mt}" style="width:82%"></div><pre>renders: front, right, back, left. {notes[n]}. Full-precision models, res 1024, Blender Workbench.</pre></section>'
dc = ""
for n, title in [("cmp_head","Detail check: head (reference crop left, current mesh right)"),("cmp_torso","Detail check: torso (reference crop left, current mesh right)")]:
    sp = os.path.join(root, "out", n + ".png")
    if os.path.exists(sp): dc += f'<section><h2>{title}</h2><img src="out/{n}.png?{int(os.path.getmtime(sp))}"><pre>DETAILCMP</pre></section>'
au = ""
if os.path.exists(os.path.join(root, "out", "aurum_v5_sheet.jpg")):
    dh = "".join(f'<div style="text-align:center"><img src="out/diff_aurum_v5_{v}.png" style="height:220px"><br><small>{v}</small></div>' for v in ["front","back","side"])
    au = f'<section><h2>Aurum v5 (built by another model in Blender; rigged, 2 animations)</h2><img src="out/aurum_v5_sheet.jpg"><div style="display:flex;gap:8px;margin-top:6px">{dh}</div><pre>Silhouette IoU: front 0.904, back 0.899, side 0.765. (My Sculta v5: 0.816 / 0.832 / 0.669.) AURUM</pre></section>'
hy = ""
for n, title, note in [("tq_hull_v1_tex","Hullyeah light cleanup + original TRELLIS texture re-attached (Blender)","Same geometry as the next entry, with the colour texture put back. Best-looking result so far. Not watertight."),
                       ("tq_hull_v1","Hullyeah: light cleanup (weld, repair, fill holes)","285K faces, 1 component, still NOT watertight (3,045 open edges). 1.6 s. Texture was DROPPED (UVs kept)."),
                       ("tq_c","Hullyeah: voxel remesh, 120K faces","Watertight and manifold, 1 component. Surface fuzzy, texture lost. 5.6 s."),
                       ("uv_10k_ang45","Hullyeah: voxel remesh + 10K faces + UV pack","Watertight, UV-packed (13 s) but only 10K faces and no texture bake. uv_pack does not finish above ~30K faces.")]:
    sp = os.path.join(root, "out", f"hy_{n}_sheet.png")
    if os.path.exists(sp):
        hy += f'<section><h2>{title}</h2><img src="out/hy_{n}_sheet.png?{int(os.path.getmtime(sp))}"><pre>{note} (HULLYEAH, from the three-quarter TRELLIS mesh)</pre></section>'
open(os.path.join(root, "index.html"), "w").write(f"""<!doctype html><meta charset=utf-8><meta http-equiv=refresh content=4>
<title>Knight iterations</title>
<style>body{{font:14px system-ui;background:#16161a;color:#ddd;margin:0;display:flex;gap:16px;padding:16px}}
.ref{{position:sticky;top:16px;align-self:flex-start;width:42%}}.ref img{{width:100%;border-radius:6px}}
.it{{flex:1}}section{{margin-bottom:28px}}h2{{margin:0 0 6px}}img{{max-width:100%;border-radius:6px;background:#fff}}pre{{white-space:pre-wrap;color:#aab}}</style>
<div class=ref><h2>Reference</h2><img src="ref/turnaround.png"></div>
<div class=it>{tr}{au}{dc}{hy}{''.join(cards)}</div>""")
