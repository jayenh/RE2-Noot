# Regenerates the Noot sounds from sound-map.json; see docs/noot/sounds.md.
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path

$pingu = 'Christmas Files/DATAPACKS/XmasEdition/data/re2/emd/[XMAS] Pingu'
$noot = 'Noot Files/DATAPACKS/NootEdition/data/re2/emd'

# The folder names contain [ ], which PowerShell reads as wildcards without -LiteralPath.
Push-Location -LiteralPath $root
try {
    $map = Get-Content -LiteralPath 'tools/noot/sound-map.json' -Raw | ConvertFrom-Json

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
    }
}
finally {
    Pop-Location
}
