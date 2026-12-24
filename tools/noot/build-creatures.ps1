# Regenerates the Noot creature skins; see docs/noot/batch-creatures.md.
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path

$xmas = 'Christmas Files/DATAPACKS/XmasEdition/data/re2/emd'
$pingu = "$xmas/[XMAS] Pingu"
$noot = 'Noot Files/DATAPACKS/NootEdition/data/re2/emd'

function Fit($group, $id, $target, $source = "$pingu/EM020.EMD") {
    $budget = if ($group -in 'Alligator', 'Ivy') { 'on' } else { 'off' }
    dotnet run --project tools/NootFit -c Release --no-build -- --budget $budget `
        --pingu $source --pingu-tim "$pingu/EM020.TIM" `
        --target "$xmas/$target" --out "$noot/[NOOT] Pingu $group" --id $id
    if ($LASTEXITCODE -ne 0) { throw "NootFit failed for 0x$id." }
}

# The folder names contain [ ], which PowerShell reads as wildcards without -LiteralPath.
Push-Location -LiteralPath $root
try {
    # The dog already has a hand-made Pingu model.
    $dog = "$noot/[NOOT] Pingu Quadruped"
    [System.IO.Directory]::CreateDirectory((Join-Path $root $dog)) | Out-Null
    foreach ($file in 'EM020.EMD', 'EM020.TIM') {
        Copy-Item -LiteralPath "$pingu/$file" -Destination "$dog/$file"
    }

    dotnet build tools/NootFit -c Release
    if ($LASTEXITCODE -ne 0) { throw 'NootFit failed to build.' }

    # The crow's long wings leave too little orange showing, so it gets a larger beak.
    $beaky = Join-Path ([System.IO.Path]::GetTempPath()) "noot-beak-$PID.EMD"
    python tools/noot/enlarge-beak.py "$pingu/EM020.EMD" $beaky 1.2
    if ($LASTEXITCODE -ne 0) { throw 'enlarge-beak.py failed.' }
    Fit Crow 21 '[XMAS] Robin/em021.EMD' $beaky
    Remove-Item -LiteralPath $beaky
    Fit Licker 22 '[XMAS] Yeti/EM022.EMD'
    Fit Licker 24 '[XMAS] Elf 2/em024.emd'
    Fit Alligator 23 '[XMAS] Pigs In Blankets/EM023.EMD'
    Fit Spider 25 '[XMAS] Turkey/EM025.EMD'
    Fit Arms 2D '[XMAS] Arms/EM02D.EMD'
    Fit Ivy 2E '[XMAS] Christmas Tree/EM02E.EMD'
    Fit Ivy 39 '[XMAS] Christmas Tree/EM039.EMD'
    Fit Vines 2F '[XMAS] Elf 1/EM02F.EMD'
    Fit Moth 3A '[XMAS] Fairy/EM03A.EMD'
}
finally {
    Pop-Location
}
