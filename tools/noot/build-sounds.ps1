# Regenerates the Noot sounds from sound-map.json; see docs/noot/sounds.md.
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path

$pingu = 'Christmas Files/DATAPACKS/XmasEdition/data/re2/emd/[XMAS] Pingu'
$noot = 'Noot Files/DATAPACKS/NootEdition/data/re2/emd'

# The folder names contain [ ], which PowerShell reads as wildcards without -LiteralPath.
Push-Location -LiteralPath $root
try {
    $map = Get-Content -LiteralPath 'tools/noot/sound-map.json' -Raw | ConvertFrom-Json
    $zombieSlots = Get-Content -LiteralPath 'tools/noot/zombie-sap-slots.json' -Raw | ConvertFrom-Json
    $bossSlots = Get-Content -LiteralPath 'tools/noot/boss-sap-slots.json' -Raw | ConvertFrom-Json
    $creatureSlots = (Get-Content -LiteralPath 'tools/noot/creature-sound-banks.json' -Raw | ConvertFrom-Json).saps

    foreach ($folder in $map.folders.PSObject.Properties) {
        $out = "$noot/$($folder.Name)"
        # Remove the last run's files, so that slots dropped from the map do not linger.
        Get-ChildItem -LiteralPath $out -Filter 'enemy*.wav' |
            ForEach-Object { Remove-Item -LiteralPath $_.FullName }
        foreach ($sap in $folder.Value) {
            foreach ($slot in $map.saps.$sap.PSObject.Properties) {
                Copy-Item -LiteralPath "$pingu/enemy06_$($slot.Value.clip).wav" `
                    -Destination "$out/${sap}_$($slot.Name).wav"
            }
        }
        # Boss saps also get every slot the map leaves out, cycling through the 12 clips.
        foreach ($sap in $folder.Value) {
            for ($slot = 0; $slot -lt $bossSlots.$sap.slots; $slot++) {
                $path = "$out/${sap}_$slot.wav"
                if (-not (Test-Path -LiteralPath $path)) {
                    Copy-Item -LiteralPath "$pingu/enemy06_$($slot % 12).wav" -Destination $path
                }
            }
        }
        # Creature saps in the audit table (Arms and Alligator) also get every slot the map leaves out.
        foreach ($sap in $folder.Value) {
            $count = $creatureSlots.PSObject.Properties[$sap]
            if ($count) {
                for ($slot = 0; $slot -lt $count.Value.slots; $slot++) {
                    $path = "$out/${sap}_$slot.wav"
                    if (-not (Test-Path -LiteralPath $path)) {
                        Copy-Item -LiteralPath "$pingu/enemy06_$($slot % 12).wav" -Destination $path
                    }
                }
            }
        }
        # Zombie folders (EM010 to EM01F) also get every slot the map leaves out.
        if (Get-ChildItem -LiteralPath $out | Where-Object { $_.Name -match '^EM01[0-9A-F]\.EMD$' }) {
            foreach ($table in $zombieSlots.PSObject.Properties) {
                for ($slot = 0; $slot -lt $table.Value.slots; $slot++) {
                    $path = "$out/$($table.Name)_$slot.wav"
                    if (-not (Test-Path -LiteralPath $path)) {
                        Copy-Item -LiteralPath "$pingu/enemy06_$($slot % 12).wav" -Destination $path
                    }
                }
            }
        }
    }
}
finally {
    Pop-Location
}
