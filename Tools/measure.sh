#!/bin/bash
cd "$(dirname "$0")/Balance"; export ONLY=$1 FEATS=1; for n in 1 2 3; do dotnet build -c Release -v q 2>&1 | grep -q ' 0 Error' && break; sleep 5; done
b() { echo "== $*"; dotnet run -c Release --no-build -- $* | grep -E "FEAT ($ONLY|all)|wins"; }
b 40 0 0 0; b 40 0 0 0.5; b 40 0 0 1; b 40 2 1 0.6 25 epic; b 40 1 4 1 40 epic; b 40 0 4 1 50 leg; b 40 0 9 1 50 leg; b 40 0 14 1 50 leg
