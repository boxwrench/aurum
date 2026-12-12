#!/bin/bash
# usage: lookdev/tools/ubench.sh <tag>
# Builds this checkout's Courtyard player, runs the -aurumBench GPU stations and copies the
# three full-effect captures to lookdev/unity/<tag>. The captures in /tmp are shared: run one at a time.
set -e
UNITY="$HOME/Unity/Hub/Editor/6000.0.85f2/Editor/Unity"; W=$(cd "$(dirname "$0")/../.." && pwd); P=$W/golden_knight/Courtyard
L=${TMPDIR:-/tmp}/ubench-logs; O=$W/lookdev/unity/$1; mkdir -p $L $O
"$UNITY" -batchmode -nographics -projectPath "$P" -quit -executeMethod LocalBuild.Linux -logFile $L/build-$1.log || true
grep -E "BUILD_RESULT|error CS|Shader error|shader error" $L/build-$1.log | head -8
grep -q "BUILD_RESULT Succeeded" $L/build-$1.log || exit 1
stamp=$L/stamp-$1; touch $stamp
timeout -k 5 240 $P/Build/Aurum.x86_64 -batchmode -force-vulkan -aurumBench -logFile $L/bench-$1.log >/dev/null 2>&1 || true
grep -E "BENCH_MS [0-9] full|FOUNDRY_FAILURES|Shader.*(error|not supported)" $L/bench-$1.log | head
for f in /tmp/foundry-*-full.png; do [ $f -nt $stamp ] && cp $f $O/; done; ls $O
