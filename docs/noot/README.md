# Noot mode documents

Index of the documents about Noot Noot mode, the `[NOOT]` skins and their sounds.

- [Noot Noot mode](mode.md): what the mode does with skins and sounds, on and off
- [Noot Noot bosses](bosses-mode.md): what the bosses setting does, alone and with the mode
- [Override check](override-check.md): what was verified about the mode overriding the Enemy Skins selection
- [Options panel and CLI toggle](ui.md): where the mode is switched on
- [Bosses setting](bosses-config.md): how `NootNootBosses` is stored in a config string
- [Bosses toggle](bosses-ui.md): the NOOT NOOT BOSSES checkbox, its row in the panel and the `--noot-bosses` flag
- [Sounds](sounds.md): how the Pingu clips are placed in `[NOOT]` skin folders
- [Brad's zombie sounds](brad-sounds.md): Brad's sap number and the sap slot guard
- [Creature saps](creature-saps.md): which sap each non-boss creature uses, and how sure that is
- [Boss sound banks and saps](boss-sounds.md): which sap each boss uses, and how sure that is
- [Boss sound files](boss-sound-files.md): the Pingu clips in each boss skin
- [Arms and Alligator sound files](arms-alligator-sounds.md): the Pingu clips and unmeasured slot count for Arms and Alligator
- [Creature sound coverage](creature-sound-coverage.md): the slots filled for each other non-boss creature
- [Zombie sound coverage](zombie-sound-coverage.md): the slot count of each zombie sap and which clips fill it
- [Known gaps](known-gaps.md): creature IDs with no `[NOOT]` skin
- [Enemy inventory](enemy-inventory.md): the enemies and their IDs (data in `enemy-inventory.json`)
- [Batch: creatures](batch-creatures.md), [batch: bosses](batch-bosses.md), [batch: zombies](batch-zombies.md): how each batch of skins was made
- [Fitter](fitter.md): how the models were fitted to the enemies
- [Boss fitter](boss-fitter.md): how the Tyrants, G and Birkin are fitted
- [Render check](render-check.md): render a skin in a posed frame and score how Pingu-like it is
- [UV coverage check](uv-coverage.md): find polygons and texture areas that could show something other than Pingu
- [Likeness gate](likeness-gate.md): the test that runs the render check on every `[NOOT]` skin
- [Boss UV coverage test](boss-test.md): the test that runs the UV coverage check on every boss `[NOOT]` skin
- [Boss likeness](likeness-bosses.md): render check results for the boss skins
- [Tyrant skin regeneration](regen-tyrant.md): check results and renders for the rebuilt Tyrants
- [G and Birkin skin regeneration](regen-g-birkin.md): check results and renders for the rebuilt G and Birkin skins
- [Creature likeness results](likeness-creatures.md): render check scores and before and after renders
- [Zombie likeness](likeness-zombies.md): render check results for the regenerated zombie skins
- [Texture](tim-uv.md): Pingu's texture regions, and how to check the colours of a skin
- [Zombie sound audit](sound-audit.md): find which zombie sounds the skins do not replace ([report](sound-audit-report.md))
- [Room zombie sound bank audit](zombie-room-bank-audit.md): the sound banks the zombies of your game rooms use
- [Zombie sound bank override](zombie-sound-override.md): how the mode sets zombie banks in every room, and how to check it in game
- [Boss sound bank override](boss-sound-bank-override.md): how Noot bosses sets boss banks, and what to check in game
- [Boss room sound bank audit](boss-room-bank-audit.md): the sound banks the bosses of your game rooms use
- [Tyrant sap check](tyrant-sap-check.md): test the Tyrant 2 and 3 sap guess against your game's saps
- [XMAS only when Random](xmas-random-player.md): how the random player option picks from `[XMAS]` characters, and how its seed digit is stored
