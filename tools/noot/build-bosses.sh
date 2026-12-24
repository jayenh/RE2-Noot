#!/usr/bin/env bash
# Regenerates the Noot boss skins; see docs/noot/batch-bosses.md.
set -euo pipefail
cd "$(dirname "$0")/../.."

xmas="Christmas Files/DATAPACKS/XmasEdition/data/re2/emd"
pingu="$xmas/[XMAS] Pingu"
noot="Noot Files/DATAPACKS/NootEdition/data/re2/emd"

dotnet build tools/NootFit -c Release
dotnet build tools/NootBoss -c Release

fit() { # <tool> <group folder> <id> <target EMD under the Christmas emd folder>
    dotnet run --project "tools/$1" -c Release --no-build -- \
        --pingu "$pingu/EM020.EMD" --pingu-tim "$pingu/EM020.TIM" \
        --target "$xmas/$4" --out "$noot/[NOOT] Pingu $2" --id "$3"
}

# Birkin uses the unchanged Christmas EMDs, so it is not fitted. This only tells the EMD
# comparison which reference goes with which form.
christmas() { :; }

fit NootFit "G Embryo" 27 "[XMAS] Presents/EM027.EMD"
fit NootFit "G Adult" 28 "[XMAS] G Santa/em028.EMD"
fit NootFit "Tyrant 1" 2A "[XMAS] Giga Santa/em02a.EMD"
fit NootFit "Tyrant 2" 2B "[XMAS] Super Santa/EM02B.EMD"
fit NootFit "Tyrant 3" 2C "[XMAS] Super Santa/em02c.EMD"
christmas "Birkin 1" 30 "[XMAS] Mutant Santa 1/em030.EMD"
christmas "Birkin 2" 31 "[XMAS] Mutant Santa 2/em031.EMD"
christmas "Birkin 4" 33 "[XMAS] Mutant Santa 3/EM033.EMD"
christmas "Birkin 5" 34 "[XMAS] Mutant Santa 4/em034.EMD"
fit NootBoss "G5" 36 "[XMAS] Mutant Santa 5/em036.EMD"
fit NootFit "G5 Tentacle" 37 "[XMAS] Mutant Santa 5/em037.EMD"
