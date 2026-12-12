#!/bin/bash
# usage: score.sh vN   -> exports glb, writes diffs + out/score_vN.txt
cd /ai/wrong-stack; v=$1
npx sculta eval --scene --out avatar/out/knight_$v.glb --render avatar/out/knight_$v.png --size 900 avatar/knight_$v.sculta 2>&1 | head -1
: > avatar/out/score_$v.txt
for view in front back side; do
  c=avatar/trellis/${view}_1024_cutout.png; [ -f $c ] || continue
  /ai/environments/triposg/bin/python -I tools/overlay.py avatar/out/knight_$v.glb $c $view avatar/out/diff_${v}_$view.png | head -1 | tee -a avatar/out/score_$v.txt
done
python3 -I build_gallery.py /ai/wrong-stack/avatar
