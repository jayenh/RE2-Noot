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
with open("tools/noot/zombie-sap-slots.json", encoding="utf-8") as f:
    zombie_slots = json.load(f)
with open("tools/noot/boss-sap-slots.json", encoding="utf-8") as f:
    boss_slots = json.load(f)
with open("tools/noot/creature-sound-banks.json", encoding="utf-8") as f:
    creature_slots = json.load(f)["saps"]

for folder, saps in sound_map["folders"].items():
    out = os.path.join(noot, folder)
    # Remove the last run's files, so that slots dropped from the map do not linger.
    for stale in glob.glob(os.path.join(glob.escape(out), "enemy*.wav")):
        os.remove(stale)
    for sap in saps:
        for slot, entry in sound_map["saps"].get(sap, {}).items():
            shutil.copyfile(f"{pingu}/enemy06_{entry['clip']}.wav", f"{out}/{sap}_{slot}.wav")
    # Boss saps also get every slot the map leaves out, cycling through the 12 clips.
    for sap in saps:
        for slot in range(boss_slots.get(sap, {}).get("slots", 0)):
            path = f"{out}/{sap}_{slot}.wav"
            if not os.path.exists(path):
                shutil.copyfile(f"{pingu}/enemy06_{slot % 12}.wav", path)
    # Creature saps in the audit table (Arms and Alligator) also get every slot the map leaves out.
    for sap in saps:
        for slot in range(creature_slots.get(sap, {}).get("slots", 0)):
            path = f"{out}/{sap}_{slot}.wav"
            if not os.path.exists(path):
                shutil.copyfile(f"{pingu}/enemy06_{slot % 12}.wav", path)
    # Zombie folders (EM010 to EM01F) also get every slot the map leaves out.
    if glob.glob(os.path.join(glob.escape(out), "EM01[0-9A-F].EMD")):
        for sap, table in zombie_slots.items():
            for slot in range(table["slots"]):
                path = f"{out}/{sap}_{slot}.wav"
                if not os.path.exists(path):
                    shutil.copyfile(f"{pingu}/enemy06_{slot % 12}.wav", path)
PY
