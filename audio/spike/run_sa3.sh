#!/bin/bash
# Throwaway spike: start a private headless ComfyUI on :8199, generate all candidates, stop it.
# ROCm ComfyUI must run with --disable-dynamic-vram --disable-mmap (silent corruption otherwise).
set -e
HERE=$(cd "$(dirname "$0")" && pwd)
LOG=${TMPDIR:-/tmp}/sa3-comfy.log
cd "${COMFYUI_HOME:?Set COMFYUI_HOME to the ComfyUI checkout}"
HIP_VISIBLE_DEVICES=${GPU:-1} "${COMFYUI_PYTHON:-python3}" main.py --listen 127.0.0.1 --port 8199 \
  --disable-dynamic-vram --disable-mmap --disable-auto-launch > "$LOG" 2>&1 &
PID=$!
trap 'kill $PID 2>/dev/null' EXIT
for i in $(seq 120); do curl -sf http://127.0.0.1:8199/system_stats >/dev/null && break; sleep 2; done
python3 -I "$HERE/sa3_run.py" http://127.0.0.1:8199 "$PWD/output" "$HERE/${OUT:-out_ai}" ${PROMPTS:+"$HERE/$PROMPTS"}
