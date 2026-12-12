#!/usr/bin/env bash
# Build the Courtyard player and run the relay route with the audio check.
# usage: audio/check.sh [extra player args]   (set NOBUILD=1 to reuse the last build)
# Prints the ASSERT lines and both failure counts; the full log is in $LOGS.
set -u
ROOT=$(cd "$(dirname "$0")/.." && pwd)
PROJECT=$ROOT/golden_knight/Courtyard
UNITY=${UNITY:-$HOME/Unity/Hub/Editor/6000.0.85f2/Editor/Unity}
LOGS=${LOGS:-${TMPDIR:-/tmp}/aurum-audio-logs}
mkdir -p "$LOGS"
if [ -z "${NOBUILD:-}" ]; then
  "$UNITY" -batchmode -nographics -projectPath "$PROJECT" -quit -executeMethod LocalBuild.Linux -logFile "$LOGS/build.log" >/dev/null 2>&1
  grep -q "BUILD_RESULT Succeeded" "$LOGS/build.log" || { grep -E "error CS|BUILD_RESULT" "$LOGS/build.log" | head; exit 1; }
  # A Unity build reports success even when a shader fails; surface compile errors anyway.
  grep -E "error CS|Shader error" "$LOGS/build.log" | head -5
fi
"$PROJECT/Build/Aurum.x86_64" -force-vulkan -screen-fullscreen 0 -screen-width 960 -screen-height 540 \
  -aurumRelay -aurumAudio "$@" -logFile "$LOGS/route.log" >/dev/null 2>&1
grep -E "^(ASSERT|SOUNDSCAPE|RELAYVOICE|FOOTFALLS|AUDIO_FAILURES|FOUNDRY_FAILURES)" "$LOGS/route.log"
grep -q "FOUNDRY_FAILURES 0" "$LOGS/route.log" && ! grep -qE "AUDIO_FAILURES [1-9]" "$LOGS/route.log"
