#!/usr/bin/env bash
# Usage: TRELLIS_HOME=/path/to/trellis-studio tools/run_trellis.sh device name...
set -eu
: "${TRELLIS_HOME:?Set TRELLIS_HOME to the TRELLIS Studio installation}"
home=$(cd "$TRELLIS_HOME" && pwd)
dev=${1:?Specify a Vulkan device}
shift
cd "$(dirname "$0")/../avatar/trellis"
for n in "$@"; do
  GGML_VK_VISIBLE_DEVICES="$dev" "$home/runtime/trellis-cli" -i "$n.png" -o "${n}_1024.glb" \
    -m "$home/models" --gpu 0 --res 1024 --birefnet --dump-bg -v > "${n}_1024.log" 2>&1
done
