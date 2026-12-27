#!/bin/bash
# measure.sh Hero: wins of the bot in typical nights, all sets deep in the Abyss, all paths
cd "$(dirname "$0")"; export ONLY=$1 C=$1; what=$(cat measure.txt); for t in Balance Sets Paths Audit; do for n in 1 2 3; do (cd $t; dotnet build -c Release -v q 2>&1 | grep -q ' 0 Error') && break; echo "build of $t failed, again"; sleep 5; done; done
a() { echo "== audit $*"; (cd Audit; dotnet run -c Release --no-build -- $*); }
if [[ $what == *audit* ]]; then a 16 $C; a 8 $C strong; fi; [[ $what == *nights* ]] || exit 0
b() { echo "== $*"; (cd Balance; dotnet run -c Release --no-build -- $*); }
b 96 0 0 0; b 128 0 0 0.5; b 96 1 1 0.5; b 64 2 1 0.6; b 64 3 1 0.6 25 epic; b 64 0 4 1 25 epic; b 64 0 14 1 50 epic6
echo "== sets"; (cd Sets; K=2,3,4,5,8,9,10,11,12,13,6,7,14,15 dotnet run -c Release --no-build -- 24 14 50)
echo "== paths"; (cd Paths; dotnet run -c Release --no-build -- 6 hero:$1)
