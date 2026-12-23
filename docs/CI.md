# CI

The workflow described here is proposed in `.ci-proposal/tests.yml`. It takes
effect once approved and added as `.github/workflows/tests.yml`.

The workflow it replaces runs `.agent/test_cmd` on Linux: the Python checks and
`biorand-cli.Tests`. It does not build `biorand.sln`.

## Jobs

| Job | Runner | What it does |
|---|---|---|
| `test` | `windows-latest` | Builds `biorandmod` and `biorand.sln`, runs all tests below, keeps the `build` artifact |
| `linux` | `ubuntu-latest` | Runs `.agent/test_cmd` |

Both run on `push` and `pull_request` to `main`.

Windows is needed because `biorandmod` is a Visual C++ (Win32) project, the
`biorand` GUI is WPF on .NET Framework 4.7.2, and
`IntelOrca.Biohazard.BioRand.Tests` targets `net472`. The SDK is .NET 10, the
target of `biorand-cli`, as in upstream's CI.

## Commands

On Windows, with Visual Studio's C++ tools, from a developer command prompt:

```
msbuild biorandmod\biorandmod.vcxproj /p:Configuration=Release /p:Platform=Win32
dotnet restore biorand.sln
msbuild biorand.sln /t:build /p:Configuration=Release
python -m pytest -q
dotnet test biorand-cli.Tests/biorand-cli.Tests.csproj -c Release
dotnet test IntelOrca.Biohazard.BioRand.Tests/IntelOrca.Biohazard.BioRand.Tests.csproj -c Release
dotnet test biohazard-utils/test/IntelOrca.Biohazard.Tests/IntelOrca.Biohazard.Tests.csproj -c Release
```

The workflow adds `--filter` to the last two commands (see Exclusions).

On Linux, run `bash .agent/test_cmd`. The solution does not build there.

`biohazard-utils/test` is not part of `biorand.sln`, so `dotnet test` builds it.
The tools in `biohazard-utils/biohazard-utils.sln` are not built.

## Exclusions

All of these need an installed copy of a game. Their `TestInfo.cs` looks for it
in fixed folders such as `D:\games\re2`, and without it they fail with
`Unable to find RE.` Game files cannot be put in CI.

### IntelOrca.Biohazard.BioRand.Tests (19 tests)

| Class | Tests | Reason |
|---|---|---|
| `TestRE1Rando` | `RandomizeBGM`, `RandomizeDoors`, `RandomizeItems_AlternativeRoutes`, `RandomizeItems_Shuffle`, `RandomizeNPCs`, `SwapPlayers` | Randomises an installed RE1 |
| `TestRE2Rando` | `RandomizeBGM`, `RandomizeDoors`, `RandomizeEnemyPlacements`, `RandomizeItems_AlternativeRoutes`, `RandomizeItems_Shuffle`, `RandomizeNPCs`, `SwapPlayers` | Randomises an installed RE2 |
| `TestRE3Rando` | `RandomizeBGM`, `RandomizeDoors`, `RandomizeEnemyPlacements`, `RandomizeItems_AlternativeRoutes`, `RandomizeItems_Shuffle`, `RandomizeNPCs` | Randomises an installed RE3 |

### biohazard-utils: IntelOrca.Biohazard.Tests (65 tests)

| Class | Tests | Reason |
|---|---|---|
| `TestCv` | `RDT_000`, `RDT_000_Rebuild`, `RDT_001`, `RDT_001_Rebuild`, `RDT_001_Rebuild_WithChange`, `RDT_006_Rebuild`, `RDT_010_Rebuild_Script`, `RDT_012_Rebuild`, `RDT_013_Rebuild`, `RDT_10C_Models_Rebuild`, `RDT_10C_Motion_Rebuild`, `RDT_208_Texture_Rebuild`, `RDT_All_Rebuild` | Reads game files |
| `TestModel` | `ReSaveEmd`, `ReSaveEmw`, `RebuildEdd`, `RebuildEddEmr_PLD`, `RebuildEddEmr_PLW`, `RebuildEmr1`, `RebuildEmr2`, `RebuildEmr3`, `RebuildMD1`, `RebuildMD2`, `RebuildMD2_Empty`, `RebuildMorphData`, `RebuildTMD` | Reads game files |
| `TestRE1EventStates` | `AllRooms_EventStreamsAreWellFormed`, `RE1_ActorMotionPayloadNames` | Reads game files |
| `TestRE3Archive` | `GetFileContents_EM54`, `GetFileContents_R100`, `GetFileContents_R10D` | Reads game files |
| `TestRdtFile` | `RE1_100`, `RE1_100_Rebuild`, `RE1_100_SCD_EVENTS`, `RE1_100_SCD_INIT_MAIN_EVENTS`, `RE1_106_Rebuild`, `RE1_10B_ESP`, `RE1_All_Rebuild`, `RE2_100_Rebuild`, `RE2_101_SCD`, `RE2_102_MSG`, `RE2_112_RBJ`, `RE2_112_SCD`, `RE2_200`, `RE2_200_Rebuild`, `RE2_201_MSG`, `RE2_20B_MSG`, `RE2_All_Rebuild`, `RE3_100`, `RE3_100_ETD`, `RE3_101`, `RE3_101_ETD`, `RE3_103_ETD`, `RE3_201_ETD`, `RE3_All_Rebuild`, `RE3_Rebuild_All_ETD` | Reads game files |
| `TestReassemble` | `RE1_100`, `RE1_Chris`, `RE1_Jill`, `RE2_Claire`, `RE2_Leon`, `RE3` | Reads game files |
| `TestRecompile` | `RE2_Claire`, `RE2_Leon` | Reads game files |
| `TestWaveformBuilder` | `TestMixedChannelResample` | Reads game files |

`TestCv.RDT_All_Rebuild` is also marked as skipped upstream.
