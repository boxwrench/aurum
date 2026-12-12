"""Silhouette overlay: model GLB vs reference cutout (RGBA, BiRefNet) for one view.
usage: overlay.py model.glb ref_cutout.png view(front|side|back) out_diff.png
Prints IoU and silhouette width (as fraction of height) at several heights."""
import sys, numpy as np, trimesh
from PIL import Image, ImageDraw
glb, refp, view, outp = sys.argv[1:5]
CW, CH, PAD, TOP = 700, 900, 40, 30
FIT_H = CH - TOP - PAD

def load(path):
    m = trimesh.load(path, force='mesh')
    return np.asarray(m.vertices), np.asarray(m.faces)

def axes(v):
    ext = np.ptp(v, axis=0); up = int(np.argmax(ext))
    o = [a for a in range(3) if a != up]
    width, depth = (o[0], o[1]) if ext[o[0]] >= ext[o[1]] else (o[1], o[0])
    return up, width, depth

def model_mask(v, f, view, flip):
    up, w, d = axes(v)
    h = v[:, w] if view in ("front", "back") else v[:, d]
    if view == "back": h = -h
    if view == "side" and flip: h = -h
    z = v[:, up]
    s = FIT_H / np.ptp(z)
    x = (h - h.mean()) * s + CW/2          # rough centre; refined by centroid below
    y = TOP + (z.max() - z) * s
    img = Image.new("L", (CW*3, CH), 0); dr = ImageDraw.Draw(img)
    pts = np.stack([x + CW, y], 1)
    for tri in f: dr.polygon([tuple(pts[i]) for i in tri], fill=255)
    return np.asarray(img) > 0, CW

def ref_mask(path):
    a = np.asarray(Image.open(path).convert("RGBA"))[..., 3] > 128
    ys, xs = np.where(a); y0, y1 = ys.min(), ys.max()
    s = FIT_H / (y1 - y0 + 1)
    im = Image.fromarray((a[y0:y1+1] * 255).astype(np.uint8))
    im = im.resize((max(1, int(im.size[0]*s)), FIT_H), Image.NEAREST)
    m = np.zeros((CH, CW*3), bool)
    arr = np.asarray(im) > 0
    m[TOP:TOP+FIT_H, CW:CW+arr.shape[1]] = arr[:, :CW*2-CW+arr.shape[1]][:, :arr.shape[1]]
    return m

def centre(m):
    ys, xs = np.where(m); return xs.mean()

def shift_to(m, cx, target):
    return np.roll(m, int(round(target - cx)), axis=1)

v, f = load(glb)
r = ref_mask(refp); r = shift_to(r, centre(r), CW*1.5)
best = None
for flip in ([False, True] if view == "side" else [False]):
    m, _ = model_mask(v, f, view, flip); m = shift_to(m, centre(m), CW*1.5)
    iou = (m & r).sum() / (m | r).sum()
    if best is None or iou > best[0]: best = (iou, m, flip)
iou, m, flip = best
crop = slice(CW, CW*2)
rr, mm = r[:, crop], m[:, crop]
out = np.full((CH, CW, 3), 255, np.uint8)
out[rr & mm] = (170, 170, 170); out[rr & ~mm] = (225, 60, 60); out[mm & ~rr] = (60, 90, 225)
Image.fromarray(out).save(outp)
print(f"view={view} flip={flip} IoU={iou:.3f}  (red=reference only, blue=model only)")
rows = []
for fr in (0.02, 0.08, 0.15, 0.25, 0.35, 0.45, 0.50, 0.55, 0.65, 0.75, 0.82, 0.88, 0.93, 0.98):
    y = int(TOP + (1 - fr) * FIT_H)
    def wd(a):
        xs = np.where(a[y])[0]; return 0 if len(xs) == 0 else (xs.max() - xs.min()) / FIT_H
    rows.append(f"h={fr:.2f} ref={wd(rr):.2f} model={wd(mm):.2f}")
print("widths/height:", " | ".join(rows))
