#!/usr/bin/env bash
# Sequential Linux validation. The player shares temporary capture names across runs.
set -euo pipefail
cd "$(dirname "$0")/.."
logs=$(mktemp -d /tmp/aurum-chapter.XXXXXX)
echo "Logs and recordings: $logs"
player=golden_knight/Courtyard/Build/Aurum.x86_64
py=${PY:-python3}
python3 tools/check_aurum.py
"$py" -I audio/test_prep.py golden_knight/Courtyard/Assets/Resources/Audio

for order in west east; do
  flags=()
  if [[ $order == west ]]; then flags+=(-westFirst); fi
  LOGS="$logs/$order" timeout 300 audio/check.sh "${flags[@]}"
  grep -q "^RELAY_ORDER $order-" "$logs/$order/route.log"
  grep -q '^ASSERT one record rejected True' "$logs/$order/route.log"
  cp /tmp/aurum-audio-route.wav "$logs/$order.wav"
  cp /tmp/aurum-audio-route.json "$logs/$order.json"
  "$py" -I audio/test_prep.py --route "$logs/$order.wav"
  # Keep the timed audio recording comparable. Test the longer path independently.
  descent="$logs/$order/descent.log"
  AURUM_STUDY="$logs/$order/overlook" timeout 120 "$player" -batchmode -force-vulkan \
    -aurumDescent "${flags[@]}" -logFile "$descent" >/dev/null
  grep -q "^RELAY_ORDER $order-" "$descent"
  grep -q '^ASSERT memory True' "$descent"
  grep -q '^ASSERT return link True' "$descent"
  grep -q '^FOUNDRY_FAILURES 0' "$descent"
  export NOBUILD=1
done

timeout 100 "$player" -batchmode -force-vulkan -aurumTraverse -logFile "$logs/traverse.log" >/dev/null
grep '^ASSERT orbit near' "$logs/traverse.log"
grep -q '^FOUNDRY_FAILURES 0' "$logs/traverse.log"
for height in 1080 1440; do
  width=$((height*16/9))
  log="$logs/$height.log"
  timeout 150 "$player" -force-vulkan -screen-fullscreen 0 -screen-width "$width" -screen-height "$height" -aurumPace -logFile "$log" >/dev/null
  grep '^PACE_' "$log"
  grep -q "^PACE_DEVICE .* ${width}x${height} vsync=1" "$log"
  grep -q '^FOUNDRY_FAILURES 0' "$log"
  for view in spawn columns arch hall dais dais-linked hall-linked; do
    grep -q "^PACE_MS view=$view " "$log"
    cp "/tmp/aurum-pace-$height-$view.png" "$logs/"
  done
done
