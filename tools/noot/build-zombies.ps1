# Regenerates the Noot zombie skins (IDs 0x10-0x1F); see docs/noot/batch-zombies.md.
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path

$xmas = 'Christmas Files/DATAPACKS/XmasEdition/data/re2/emd'
$pingu = "$xmas/[XMAS] Pingu"
$targets = "$xmas/[XMAS] Zombies.Jumpers"
$out = 'Noot Files/DATAPACKS/NootEdition/data/re2/emd/[NOOT] Pingu Zombie'

# The folder names contain [ ], which PowerShell reads as wildcards without -LiteralPath.
Push-Location -LiteralPath $root
try {
    dotnet build tools/NootFit -c Release
    if ($LASTEXITCODE -ne 0) { throw 'NootFit failed to build.' }
    foreach ($id in '10', '11', '12', '13', '15', '16', '17', '18', '1E', '1F') {
        dotnet run --project tools/NootFit -c Release --no-build -- `
            --pingu "$pingu/EM020.EMD" --pingu-tim "$pingu/EM020.TIM" `
            --target "$targets/EM0$id.EMD" --out $out --id $id
        if ($LASTEXITCODE -ne 0) { throw "NootFit failed for 0x$id." }
    }

    # These IDs have no zombie model of their own, so they share the one fitted for 0x10.
    foreach ($id in '14', '19', '1A', '1B', '1C', '1D') {
        Copy-Item -LiteralPath "$out/EM010.EMD" -Destination "$out/EM0$id.EMD"
        Copy-Item -LiteralPath "$out/EM010.TIM" -Destination "$out/EM0$id.TIM"
    }
}
finally {
    Pop-Location
}
