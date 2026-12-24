#!/usr/bin/env bash
# Regenerates the Noot creature skins; see docs/noot/batch-creatures.md.
set -euo pipefail
cd "$(dirname "$0")/../.."

xmas="Christmas Files/DATAPACKS/XmasEdition/data/re2/emd"
pingu="$xmas/[XMAS] Pingu"
noot="Noot Files/DATAPACKS/NootEdition/data/re2/emd"

# The dog already has a hand-made Pingu model.
dog="$noot/[NOOT] Pingu Quadruped"
mkdir -p "$dog"
cp "$pingu/EM020.EMD" "$pingu/EM020.TIM" "$dog/"

dotnet build tools/NootFit -c Release

fit() { # <group folder> <id> <target EMD under the Christmas emd folder> [Pingu EMD]
    local budget=off
    case "$1" in Alligator | Ivy) budget=on ;; esac
    dotnet run --project tools/NootFit -c Release --no-build -- --budget "$budget" \
        --pingu "${4:-$pingu/EM020.EMD}" --pingu-tim "$pingu/EM020.TIM" \
        --target "$xmas/$3" --out "$noot/[NOOT] Pingu $1" --id "$2"
}

# The crow's long wings leave too little orange showing, so it gets a larger beak.
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
python3 tools/noot/enlarge-beak.py "$pingu/EM020.EMD" "$work/EM020.EMD" 1.2
fit Crow 21 "[XMAS] Robin/em021.EMD" "$work/EM020.EMD"
fit Licker 22 "[XMAS] Yeti/EM022.EMD"
fit Licker 24 "[XMAS] Elf 2/em024.emd"
fit Alligator 23 "[XMAS] Pigs In Blankets/EM023.EMD"
fit Spider 25 "[XMAS] Turkey/EM025.EMD"
fit Arms 2D "[XMAS] Arms/EM02D.EMD"
fit Ivy 2E "[XMAS] Christmas Tree/EM02E.EMD"
fit Ivy 39 "[XMAS] Christmas Tree/EM039.EMD"
fit Vines 2F "[XMAS] Elf 1/EM02F.EMD"
fit Moth 3A "[XMAS] Fairy/EM03A.EMD"
