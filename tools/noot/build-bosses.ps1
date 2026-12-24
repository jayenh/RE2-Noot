# Regenerates the Noot boss skins; see docs/noot/batch-bosses.md.
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path

$xmas = 'Christmas Files/DATAPACKS/XmasEdition/data/re2/emd'
$pingu = "$xmas/[XMAS] Pingu"
$noot = 'Noot Files/DATAPACKS/NootEdition/data/re2/emd'

function Fit($tool, $group, $id, $target) {
    $budget = if ($group -like 'Birkin*') { 'on' } else { 'off' }
    dotnet run --project "tools/$tool" -c Release --no-build -- --budget $budget `
        --pingu "$pingu/EM020.EMD" --pingu-tim "$pingu/EM020.TIM" `
        --target "$xmas/$target" --out "$noot/[NOOT] Pingu $group" --id $id
    if ($LASTEXITCODE -ne 0) { throw "$tool failed for 0x$id." }
}

# The folder names contain [ ], which PowerShell reads as wildcards without -LiteralPath.
Push-Location -LiteralPath $root
try {
    foreach ($tool in 'NootFit', 'NootBoss') {
        dotnet build "tools/$tool" -c Release
        if ($LASTEXITCODE -ne 0) { throw "$tool failed to build." }
    }

    Fit NootFit 'G Embryo' 27 '[XMAS] Presents/EM027.EMD'
    Fit NootFit 'G Adult' 28 '[XMAS] G Santa/em028.EMD'
    Fit NootFit 'Tyrant 1' 2A '[XMAS] Giga Santa/em02a.EMD'
    Fit NootFit 'Tyrant 2' 2B '[XMAS] Super Santa/EM02B.EMD'
    Fit NootFit 'Tyrant 3' 2C '[XMAS] Super Santa/em02c.EMD'
    Fit NootFit 'Birkin 1' 30 '[XMAS] Mutant Santa 1/em030.EMD'
    Fit NootFit 'Birkin 2' 31 '[XMAS] Mutant Santa 2/em031.EMD'
    Fit NootFit 'Birkin 4' 33 '[XMAS] Mutant Santa 3/EM033.EMD'
    Fit NootFit 'Birkin 5' 34 '[XMAS] Mutant Santa 4/em034.EMD'
    Fit NootBoss 'G5' 36 '[XMAS] Mutant Santa 5/em036.EMD'
    Fit NootFit 'G5 Tentacle' 37 '[XMAS] Mutant Santa 5/em037.EMD'
}
finally {
    Pop-Location
}
