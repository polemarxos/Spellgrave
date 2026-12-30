#!/bin/bash
cd "$(dirname "$0")"; export ONLY=$1 C=$1; cd Balance; dotnet build -c Release -v q | tail -1; for a in "96 0 0 0" "96 0 0 0.5" "96 0 0 1" "64 1 1 0.8 15 epic" "64 3 2 0.7 25 epic" "64 4 1 0.7 25 epic" "48 0 14 1 50 epic6"; do echo "== $a"; dotnet run -c Release --no-build -- $a; done
