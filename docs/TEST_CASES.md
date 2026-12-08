# Test cases

What normal play looks like, the edge cases around it, and the bugs most likely to happen. Each case has an id that
the playtest report (`docs/PLAYTEST_REPORT.md`) and its timelines (`docs/playtest/`) use. **How:** Auto = EditMode test or a script in the editor; Bot = the recorded
Play Mode run (`PlaytestBot`, real input through a virtual keyboard and mouse); Person = needs real hands.

Numbers come from `docs/BALANCE.md`; if they change, the expected values here change with them.

## 1. Normal play (one district, solo)

| Id | Step | Expected |
|---|---|---|
| N1 | Boot → main menu → New game | The Suburb loads; the player stands between the bank ($) and the SHOP; HUD shows bank $0, data 0, 0 % cleared, keys 0/2, the dustpan in the toolbar |
| N2 | Walk (WASD) on cleared ground and on depth-1 snow | Walks; slower on snow (12 % per depth); footprints stay in the snow |
| N3 | Walk into snow deeper than 1 | Stopped at its edge and slides along it; no getting stuck inside |
| N4 | Aim with the mouse and hold the mouse button with the dustpan | Only the tile in front (4 directions) loses 1 depth per hit, a hit every 0.45 s; the dustpan turns with the facing |
| N5 | Dig a tile to 0 where a valuable is | The valuable shows only after the tile is clear; walking over it puts its value in the pocket with a toast |
| N6 | E at the $ | Pocket moves to the bank; toast "banked $X for the crew"; HUD pocket 0 |
| N7 | E at the SHOP, buy the shovel ($120) | Pays from the pocket first, then the bank; "Owned"; the shovel is selected or selectable (1-9 / scroll); a hit now takes 2 depth |
| N8 | Dig until a device shows | Toast "Found: …"; key devices glow and say they hold a password fragment |
| N9 | E next to the device | Picked up; carried above the head |
| N10 | E at the van while carrying | Device goes into the cracking queue; the phone cracks it in 20 s × the device's factor; cash and data are paid into the bank; its file unlocks |
| N11 | Van screen: Files › Read | The file text shows exactly as written |
| N12 | Crack the second key device | Keys 2/2; the gate opens for everyone |
| N13 | E at the open gate | The crew travels to Main Street; the new district, music and banner show |
| N14 | Clear every snowy tile of a district | 100 %; the $100 clear bonus is paid once |
| N15 | Esc › Save, quit to the menu, Continue | Everything comes back (district, snow, pockets, bank, tools, devices, keys) |

## 2. Edge cases (on purpose)

| Id | Case | Expected |
|---|---|---|
| E1 | E at the $ with an empty pocket | Toast "Your pocket is empty…", nothing else |
| E2 | Shop: a tool you cannot afford | Button greyed and not clickable; a forced request fails quietly, money unchanged |
| E3 | Shop: pocket + bank together just reach the price | Bought; pocket empties first, the rest comes from the bank, never below 0 |
| E4 | Buy a tool you already own | Shows "Owned"; a forced request changes nothing |
| E5 | E at a device while already carrying one (no sled) | Nothing is picked up; the carried device stays |
| E6 | G (drop) a device on deep snow and pick it up again | It lies where dropped and can be picked up |
| E7 | E at the van with empty hands | Opens the van screen, no deposit |
| E8 | E at the locked gate | Toast "Locked. Password fragments: n/2" |
| E9 | Dig at the edge of the map / at a house / at the van | No error; nothing changes; protected tiles (van, gate) never gain snow |
| E10 | Hold the mouse button while the shop or pause menu is open | No digging behind the menu |
| E11 | Snowblower while carrying a device (two-handed) | Does not dig (rule) and should say why |
| E12 | Snowblower throws snow onto a found device or a dug-out valuable | The device is buried again and shows again when the tile is cleared; nothing is lost |
| E13 | Throw snow onto a player standing on cleared ground | That player is stuck 2 s (mash to get out), then can always walk out |
| E14 | Ice block: 6 hits with any dig tool, or one flamethrower blast; blower does nothing | Breaks; a device under it shows |
| E15 | Pick up the same valuable twice / two players on one valuable | Counted once |
| E16 | Leave the game with money in the pocket | It goes to the bank (multiplayer) or is saved in the pocket (solo) |

## 3. Mistakes that can happen in normal play (not really edge cases)

These are things a normal player will do without trying to break anything. Each is tested.

| Id | Mistake | Expected |
|---|---|---|
| M1 | Travel through the gate while a found device still lies on the ground (not carried) | Plan: "devices cannot be destroyed or lost". Must not vanish without a warning |
| M2 | Travel while carrying a device | It goes into the van queue and still pays |
| M3 | Every district: start spot, van, bank, shop and gate reachable; start spot not inside deep snow, for all four players | Yes for every district |
| M4 | Every district: every snowy tile can be reached and dug (a free tile next to it), so 100 % is possible | Yes for every district |
| M5 | Every district: every device and valuable on a tile that can be dug, not inside a building or the van | Yes |
| M6 | Every district: enough key devices for the keys needed | Yes |
| M7 | Pressing E near both the van and a loose device, or the bank and the shop | The most useful thing happens (hand in > pick up > nearest station) |
| M8 | Buying the shovel and not switching to it | The new dig tool should be easy to find (toolbar / toast) |
| M9 | Walking away with the shop open | The game cannot be played behind the menu, and the menu closes cleanly with Esc |
| M10 | Digging snow you stand on (aim at your own tile) | Digs the tile in front, never your own tile |
| M11 | Sled bought: how many devices fit | Plan says the sled holds four |
| M12 | Saving while a device is carried or cracking | Carried comes back on the ground next to where it was; cracking continues |
| M13 | Snow thrown onto your own path back to the van | You can always dig back; never trapped with no dig tool |

## 4. Likely bugs found by reading the code (checked in the run)

| Id | Where | Suspicion |
|---|---|---|
| B1 | `Host.StartDistrict` | Loose and buried devices of the old district are dropped on travel (case M1) |
| B2 | `GameState.CarryCapacity` | Hands (1) + sled (4) = 5, the plan says the sled holds four (case M11) |
| B3 | `Host.UseTool` | Two-handed tool while carrying fails with no message (case E11) |
| B4 | `Host.TriggerSprinkler`, `ChooseEnding`, `Board`, `PlayerController.Interact` | Ranges 2.5, 3 and the 1-tile step out are written in code, not `GameConfig` (rule 3) |
| B5 | `Host.Spawn` | The start spot is worked out from the bank and shop; may land in deep snow in a district (case M3) |
| B6 | Clear bonus | Needs 99.9 %; a snowy tile no one can reach would make it impossible (case M4) |
| B9 | `PlayerController` tool timer | One timer for every tool: a long cooldown (drone, booster) blocks all tools (found in the trailer run, fixed) |
