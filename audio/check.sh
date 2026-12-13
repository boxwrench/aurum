#!/usr/bin/env bash
# Build the Courtyard player and run the idle and relay-route audio checks.
# The idle check runs in batch mode. The route needs a window, because FoundryBench reads the screen for
# its captures, so it opens a small one; -aurumAudio keeps the player running when it is not focused.
# usage: audio/check.sh [extra player args]   (set NOBUILD=1 to reuse the last build)
# Prints the ASSERT lines and both failure counts; the full log is in $LOGS.
set -eu
ROOT=$(cd "$(dirname "$0")/.." && pwd)
PROJECT=$ROOT/golden_knight/Courtyard
UNITY=${UNITY:-$HOME/Unity/Hub/Editor/6000.0.85f2/Editor/Unity}
LOGS=${LOGS:-${TMPDIR:-/tmp}/aurum-audio-logs}
mkdir -p "$LOGS"
echo "Audio logs: $LOGS"
trap 'rc=$?; if ((rc)); then grep -hE "error CS|Shader error|False at|FAILURES|Exception" "$LOGS"/*.log 2>/dev/null | tail -12; fi' EXIT
if [ -z "${NOBUILD:-}" ]; then
  "$UNITY" -batchmode -nographics -projectPath "$PROJECT" -quit -executeMethod LocalBuild.Linux -logFile "$LOGS/build.log" >/dev/null 2>&1
  grep -q "BUILD_RESULT Succeeded" "$LOGS/build.log" || { grep -E "error CS|BUILD_RESULT" "$LOGS/build.log" | head; exit 1; }
  if grep -m5 -E "error CS|Shader error" "$LOGS/build.log"; then exit 1; fi
fi
# 1. BX-77 stands at spawn: no footsteps may sound.
"$PROJECT/Build/Aurum.x86_64" -batchmode -force-vulkan -screen-width 960 -screen-height 540 \
  -aurumAudio "$@" -logFile "$LOGS/idle.log" >/dev/null 2>&1
sed 's/^/idle: /' <(grep -E "^(ASSERT|POLL|AUDIO_FAILURES)" "$LOGS/idle.log")
# 2. The relay route, out to the dais and back.
"$PROJECT/Build/Aurum.x86_64" -force-vulkan -screen-fullscreen 0 -screen-width 640 -screen-height 360 \
  -aurumRelay -aurumAudio "$@" -logFile "$LOGS/route.log" >/dev/null 2>&1
grep -E "^(ASSERT|SOUNDSCAPE|RELAYVOICE|LINEVOICE|FOOTFALLS|MIX|LEVELS|UNTAGGED|NEGLECT|SCAN|SCANSCREEN|AUDIO_FAILURES|FOUNDRY_FAILURES)" "$LOGS/route.log"
grep -q "AUDIO_FAILURES 0" "$LOGS/idle.log" && grep -q "FOUNDRY_FAILURES 0" "$LOGS/route.log" && grep -q "AUDIO_FAILURES 0" "$LOGS/route.log"
