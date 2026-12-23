# Upstream

Re2 Noot started as a plain copy of BioRand classic. There is no submodule, second
remote or merged history.

| | |
|---|---|
| Source | https://github.com/biorand/classic |
| Branch | `master` (the default branch; upstream has no `main`) |
| Commit | `1e6f5d75044675879aa1efd33da9a276f2664783` |
| Commit date | 2026-12-17T18:33:47Z |
| Imported | 2026-12-23 |
| License | MIT, Copyright (c) 2022-2026 Ted John (see `LICENSE`) |

## Former submodules

Upstream includes two git submodules. Their files are copied in as ordinary files,
at the commits upstream pinned:

| Folder | Source | Commit | Commit date | License |
|---|---|---|---|---|
| `biohazard-utils` | https://github.com/biorand/biohazard-utils | `6095aee3a9dd40576dece9c7598e37a003b5ab45` | 2026-10-25T22:13:25Z | MIT, Copyright (c) 2022-2023 Ted John (`biohazard-utils/LICENSE`) |
| `Ps2IsoTools` | https://github.com/IntelOrca/Ps2IsoTools | `187bed89504dab5bda6212bed7524be94001f3bb` | 2026-10-25T17:45:28Z | MIT text with the year and name left as `[year] [fullname]` (`Ps2IsoTools/LICENSE.txt`) |

## Excluded or moved

| Upstream file | What happened |
|---|---|
| `README.md` | Moved to `docs/UPSTREAM-README.md`, unchanged (its relative links are not adjusted) |
| `.github/workflows/ci.yml` | Not copied: agents cannot add workflows |
| `biohazard-utils/.github/workflows/ci.yml` | Not copied, for the same reason |
| `.github/ISSUE_TEMPLATE/bug_report.yml` | Not copied: `.github` was read-only during the import |
| `.gitmodules` | Not copied: the submodules are now plain folders |

No upstream `.git` folder is included. Upstream does not use Git LFS. `.gitignore`
is upstream's (this repo had none, so there was nothing to merge).

## Changes to imported files

None.

## CI

`biorand.sln` includes `biorandmod`, a Visual C++ project that needs Windows, so
`.agent/test_cmd` (new, not from upstream) tells `tests.yml` what to run: the
Python checks in `tests/` and `biorand-cli.Tests`.

CI does **not** cover:

- the Windows projects (`biorand` GUI, `biorandmod`)
- `IntelOrca.Biohazard.BioRand.Tests` (targets .NET Framework 4.7.2)
- `biohazard-utils/test` (many tests fail without the game files)
