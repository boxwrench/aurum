#!/bin/bash
# usage: run_trellis.sh <vk_device> <name> [<name>...]   (runs in avatar/trellis, full-precision models)
dev=$1; shift
cd /ai/wrong-stack/avatar/trellis
for n in "$@"; do
  GGML_VK_VISIBLE_DEVICES=$dev /ai/trellis-studio/runtime/trellis-cli -i $n.png -o ${n}_1024.glb \
    -m /ai/trellis-studio/models --gpu 0 --res 1024 --birefnet --dump-bg -v > ${n}_1024.log 2>&1
done
