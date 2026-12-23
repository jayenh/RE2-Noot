#!/usr/bin/env bash
# Regenerates the Noot sounds from sound-map.json; see docs/noot/sounds.md.
set -euo pipefail
cd "$(dirname "$0")/../.."

python3 - <<'PY'
import glob, json, os, shutil

pingu = "Christmas Files/DATAPACKS/XmasEdition/data/re2/emd/[XMAS] Pingu"
noot = "Noot Files/DATAPACKS/NootEdition/data/re2/emd"
with open("tools/noot/sound-map.json", encoding="utf-8") as f:
    sound_map = json.load(f)

for folder, saps in sound_map["folders"].items():
    out = os.path.join(noot, folder)
    # Remove the last run's files, so that slots dropped from the map do not linger.
    for stale in glob.glob(os.path.join(glob.escape(out), "enemy*.wav")):
        os.remove(stale)
    for sap in saps:
        for slot, entry in sound_map["saps"][sap].items():
            shutil.copyfile(f"{pingu}/enemy06_{entry['clip']}.wav", f"{out}/{sap}_{slot}.wav")
PY
