# Zombie sound audit

Slot counts are the expected ones from `tools/noot/zombie-sap-slots.json` and `boss-sap-slots.json` (boss counts are minimums), not measured from a game install.

## Sound banks

| Bank | Zombies | Sap | Slots in sap | Written by a [NOOT] skin |
|---|---|---|---|---|
| 1 | ZOMBIE BRAD | `enemy37` | 28 | yes |
| 9 | ZOMBIE COP, ZOMBIE GUY1, ZOMBIE GUY2, ZOMBIE GUY3, ZOMBIE RANDOM | `enemy50` | 28 | yes |
| 45 | ZOMBIE GIRL | `enemy52` | 28 | yes |
| 46 | ZOMBIE NAKED | `enemy05` | 14 | yes |
| 47 | ZOMBIE TESTSUBJECT, ZOMBIE SCIENTIST | `enemy04` | 14 | yes |

## Uncovered banks

None.

## Bosses

Bank `room` means the code leaves the room's own bank. See [boss-sounds.md](boss-sounds.md) for how sure each sap is.

| ID | Boss | Bank | Sap | Slots in sap | Slots written by [NOOT] skins | Slots missing |
|---|---|---|---|---|---|---|
| 0x27 | G EMBRYO | 20 | `enemy16` | 2 | `enemy16`: 0-1 | none |
| 0x28 | G ADULT | 21 | `enemy59` | 20 | `enemy59`: 0-19 | none |
| 0x2A | TYRANT 1 | 18 | `enemy12` | 28 | `enemy12`: 0-27 | none |
| 0x2B | TYRANT 2 | room | `enemy12` | 28 | `enemy12`: 0-27 | none |
| 0x2C | 2C | room | `enemy12` | 28 | `enemy12`: 0-27 | none |
| 0x30 | BIRKIN 1 | 24 | `enemy19` | 3 | `enemy19`: 0-2; `enemy20`: 0-7 | none |
| 0x31 | BIRKIN 2 | room | `enemy20` | 8 | `enemy20`: 0-7 | none |
| 0x32 | BIRKIN 3 | room | `enemy23` | 15 | none | no [NOOT] skin |
| 0x33 | BIRKIN 4 | room | `enemy23` | 15 | `enemy23`: 0-14 | none |
| 0x34 | BIRKIN 5 | room | `enemy23` | 15 | `enemy23`: 0-14 | none |
| 0x36 | 36 | room | `enemy59` | 20 | `enemy59`: 0-19 | none |
| 0x37 | 37 | room | `enemy59` | 20 | `enemy59`: 0-19 | none |

## [NOOT] Pingu Zombie

| Sap | Slots in sap | Slots written | Slots missing |
|---|---|---|---|
| `enemy04` | 14 | 0-13 | none |
| `enemy05` | 14 | 0-13 | none |
| `enemy37` | 28 | 0-27 | none |
| `enemy50` | 28 | 0-27 | none |
| `enemy52` | 28 | 0-27 | none |

## Creature sound banks

| Bank | Creatures | Sap in code | Sap checked | Slots in sap | Slots written | Slots unreplaced |
|---|---|---|---|---|---|---|
| 12 | ZOMBIE DOG | **MISSING** | `enemy06` | 12 (unconfirmed) | 0-11 | none |
| 13 | CROW | **MISSING** | `enemy07` | 7 (unconfirmed) | 0-6 | none |
| 14 | LICKER GREY | `enemy08` | `enemy08` | 11 (unconfirmed) | 0-10 | none |
| 15 | COCKROACH | **MISSING** | unknown | unknown | none | unknown |
| 16 | SPIDER, BABY SPIDER | **MISSING** | `enemy11` | 11 (unconfirmed) | 0-10 | none |
| 17 | ZOMBIE ARMS | **MISSING** | unknown | unknown | none | unknown |
| 19 | IVY | `enemy13` | `enemy13` | 14 (unconfirmed) | 0-13 | none |
| 23 | GIANT MOTH | **MISSING** | `enemy18` | 8 (unconfirmed) | 0-7 | none |
| 48 | IVY PURPLE | `enemy13` | `enemy13` | 14 (unconfirmed) | 0-13 | none |
| 51 | LICKER RED | `enemy09` | `enemy09` | 11 (unconfirmed) | 0-10 | none |
| none | ALLIGATOR | **MISSING** | unknown | unknown | none | unknown |
| none | VINES | **MISSING** | `enemy13` | 14 (unconfirmed) | 0-13 | none |
| none | VINES | **MISSING** | `enemy14` | 14 (unconfirmed) | 0-13 | none |
