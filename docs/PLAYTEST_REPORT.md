# Playtest report: recorded runs

Test cases: `docs/TEST_CASES.md` (ids N = normal play, E = edge case, M = mistake a normal player makes, B = bug
suspected from the code). This report gives the result of each case, the bugs found, and where to see them in the
videos.

## How the runs were made

- **Real input.** `tools/playtest/Bot.cs` plays in Play Mode through a virtual keyboard and mouse added to the Input
  System, the same path a person's keys take (WASD, mouse aim, left button, E, Q, Esc, 1-9, clicks on the menus). It
  digs its own way with A* path finding, picks up, banks, buys in the shop and reads files.
- **Recording.** A frame every 0.1 s at 1920 x 1080, played back at 20 fps: **the videos run at 2x speed**. Every
  step is logged with its time in the video and in the game.
- **Nothing of the owner's touched.** The save file was switched off for the runs (`TestLaunch.NoSave`); no save was
  written. The editor's input settings and devices were put back afterwards.
- **Map data checks** for all six districts: `tools/playtest/MapChecks.cs` (`script_run` in the editor).

| Run | What | Video (2x speed) | Timeline |
|---|---|---|---|
| run2 | **Normal play**: new game → coins → bank → shop → first device → cracking → clearing the yard → read a file → shovel → both key devices → gate → Main Street | `Recordings/run2/playtest.mp4` (2:19) | `docs/playtest/run2-normal-play-timeline.md` |
| run5 | **Edge cases** (with $6000 of test money for the tools) | `Recordings/run5-edges/playtest.mp4` (0:36) | `docs/playtest/run5-edge-cases-timeline.md` |
| trailer3 | **Trailer run** after the fixes: every tool with its effect, a friend buried, both keys, the gate. Frames every 0.05 s (real speed), cut by `tools/playtest/make_trailer.py` (`Bot.RunTrailer`) | `Recordings/trailer3/trailer.mp4` (0:55) | `Recordings/trailer3/log.txt`, `shots.txt` |
| run1 | First try of normal play, stopped early: it shows the corridor stops (B7) | `Recordings/run1/playtest.mp4` (0:45) | `docs/playtest/run1-corridor-stops-timeline.md` |

Each folder also has `playtest_clean.mp4` (no captions), `playtest.srt` (captions on their own), `log.txt` (every
event and toast) and `results.txt`. `Recordings/` is git-ignored; the frames can be deleted once the videos are
kept.

To run again: open `Assets/Scenes/Boot.unity`, enter Play Mode, then `script_run tools/playtest/Bot.cs` with entry
`Bot.Run` (normal play) or `Bot.RunEdges` (edge cases) and a run name; then
`python tools/playtest/make_video.py Recordings/<run name>`. `Bot.Stop` gives the keyboard and mouse back if a run is
stopped half way.

## Bugs found

Times are **video time** in the named run. **All nine are fixed** (M9.7); each fix has an EditMode test in
`Assets/Tests/EditMode/PlaytestBugTests.cs` or was checked in the recorded trailer run (`Recordings/trailer3`).

| # | Fix |
|---|---|
| 1 | Every machine works out the new start spot itself (`Host.SpawnPoint`) and the controller moves its body there and reports it when the district changes |
| 2 | Found devices left on the ground go into the van's queue on travel, like carried ones (owner's rule: devices are never lost). Seen in trailer3: the two left behind cracked in Main Street |
| 3 | A walk that only grazes a wall (a corner, or the wall above a one-tile corridor) is steered round it (`SnowGrid.NudgeAround`, `GameConfig.cornerNudge`) |
| 4 | E uses the bank or shop when standing at its door; the van only otherwise |
| 5 | The tool is used on the tile shown in front (the facing), not the raw mouse point |
| 6 | Toast: "The Snowblower needs both hands. Put the device down first (Q) or take it to the van." |
| 7 | The sled carries four (`Rules.SledCapacity`), hands one |
| 8 | Sprinkler reach, weather machine reach, the step out of the plow truck, the bots' start spot and the snowball aim cone are `GameConfig` fields, listed in `docs/BALANCE.md` |
| 9 | Found while recording the trailer: after the drone or booster (long cooldowns), **no tool worked** until that cooldown ended, because the controls kept one timer for all tools. Each tool now has its own, like the host |

Also from the report: a newly bought snow tool (shovel, snowblower, salt spreader, flamethrower) goes straight into the
buyer's hands (case M8). The plow truck does not, because taking it out starts driving.

| # | Bug | Seen at | What happens | Likely cause |
|---|---|---|---|---|
| 1 | **Travel puts the player in the wrong place** (B5/B9) | run2 02:14-02:19 | After the gate, the player stands at (7.4, 45.4) in Main Street: the Suburb gate's spot, in depth-2 snow next to Main Street's own locked gate, far from the van and partly under the HUD panel. Should be the start spot between bank and shop (about 3.6, 29.1) | `PlayerController.Update`: E → `Travel` → `Host.StartDistrict` spawns the player, then `Report()` at the end of the same `Update` writes the body's old position back (`Host.SetPosition`); the `DistrictChanged` handler then moves the body to that old position |
| 2 | **A found device left on the ground is lost on travel** (M1/B1) | run2 01:04 (tablet left), 02:16 (gone) | The tablet the bot dug out and did not carry is gone after the gate: its $30, data and file are lost, with no warning. The plan says devices are never lost | `Host.StartDistrict` keeps only carried, queued and cracking devices |
| 3 | **Walking along a one-tile corridor stops on clear ground** (B7) | run1 00:20, 00:21, 00:22, 00:28; run5 00:06-00:09 | A player standing in the upper half of a tile cannot walk sideways in a one-tile corridor with deep snow above it: stopped at x 6.8 after 0.2 tiles (run5). Standing 0.15 lower walks straight through. With real keys this feels like getting stuck on nothing | The feet circle sits 0.25 above the body (radius 0.28 x 0.9), so from the tile's centre it already pokes into the row above; `BlocksMove` then blocks the sideways move because the overlap with the next wall tile grows |
| 4 | **E in front of the SHOP opens the van** (B8) | run2 00:11.5-00:12.3 | Standing at (5.5, 28.3), just below the shop door, E opened the van screen: the van's spot is 1.04 tiles away, the shop's 1.2 | `Host.NearestStation` picks the nearest spot; the van, bank and shop spots are close together |
| 5 | **Digging at your own tile digs a different tile than the one shown** (M10) | run2 00:05.8-00:06.1 | The shovel showed facing right; with the mouse on the player's own tile the game dug the tile below (6,25) | `PlayerController` keeps the old facing when the aim is within 0.1 of the tile's centre; `ToolShapes.Facing` on the host picks "down" for a zero aim |
| 6 | **Snowblower while carrying does nothing, silently** (E11/B3) | run5 00:13.8-00:15.8 | Correctly does not dig (two-handed), but no toast, sound or sign says why | `Host.UseTool` returns false with no event |
| 7 | **Sled carries 5, not 4** (M11/B2) | run5 00:30 | Carry capacity with the sled is 5 (hands 1 + sled 4); the plan and the shop text say four | `GameState.CarryCapacity` adds the hands to the sled |
| 8 | **Rule numbers written in code** (B4, rule 3) | code | Sprinkler reach 2.5 and weather machine reach 3 (each in both `Host` and `PlayerController`), the 1-tile step out of the plow truck, the bots' start offset, the snowball aim cone (35°) | Move them to `GameConfig` and `docs/BALANCE.md` |

### Smaller things seen in the videos

- The top-left HUD panel covers the SHOP sign and the bank's roof at the start spot (run2 00:00-00:12), and covers the
  player whenever they are near the top-left of the screen (run2 02:16, after bug 1).
- The bot did not get stuck anywhere else in run2: the Suburb's snow, paths, van, bank, shop and gate all worked.
- The shop list is rebuilt whenever anything in the game changes (a device cracking, a coin picked up). The bot's
  clicks missed once because of it. Not checked by hand: whether a person scrolling the list loses their place.

## Results by case

**PASS** = worked as expected · **FAIL** = a bug above · **NOTE** = works as built, worth a decision · **Not run** = see
the reason.

| Case | Result | Where / notes |
|---|---|---|
| N1 New game from the menu | PASS | run2 00:00-00:03, the virtual mouse clicked "New game (solo)" |
| N2 Walk; N3 deep snow stops you | PASS | run2 00:03-00:06 |
| N4 Dustpan digs the tile in front | PASS | run2 00:06 on |
| N5 Valuables only when dug clear, into the pocket | PASS | run2: 10 valuables picked up |
| N6 Bank at the $ | PASS | run2 00:10.8 |
| N7 Buy the shovel | PASS | run2 00:57 |
| N8 Device shows when its tile is clear | PASS | run2 00:22, 01:04, 01:10 |
| N9 Pick up with E | PASS | run2 00:22.8 |
| N10 Hand in at the van, crack, get paid | PASS | Phone 20 s, USB stick 16 s, as set (run2 00:25.7 → 00:35.7) |
| N11 Read a file in the van | PASS | run2 00:55 |
| N12 Two keys open the gate | PASS | run2 01:54 |
| N13 Travel to Main Street | PASS (but bug 1) | run2 02:14 |
| N14 Clear an area to 0 % snow | PASS | run2 00:27-00:52: the whole yard around the van, bank and shop cleared |
| N15 Save and continue | Not run | The save was off to protect the owner's file; the save round trip was checked in M9.3 |
| E1 Bank with an empty pocket | PASS | Toast "Your pocket is empty…" (run2 00:10.9) |
| E2 Shop button greyed when too poor; a forced buy refused | PASS | run1 00:12.4 (greyed); run2: refused |
| E3 Pocket first, then bank | PASS | $99 from the pocket, $21 from the bank (run2 00:57.8) |
| E4 Buy an owned tool again | PASS | run2 00:57.8 |
| E5 E at a device with full hands | PASS | run2 01:13 |
| E6 Drop (Q) and pick up again | PASS | run2 00:23 |
| E7 E at the van with empty hands opens the van | PASS | run2 00:26.7 |
| E8 Locked gate | PASS | Toast with the fragment count (run2 01:48.9) |
| E9 Dig at a wall: nothing, no errors | PASS | run2 00:14.3 |
| E10 No digging behind the open shop | PASS | run2 00:13.0 |
| E11 Snowblower does not dig while carrying | PASS, but silent (bug 6) | run5 00:15.8 |
| E12 Blown snow buries a found device; dig it out again | PASS | run5 00:16-00:19 |
| E13 A friend hit by thrown snow is stuck 2 s | PASS | run5 00:19.8 (the "walk out" check was set up wrong; the EditMode test covers it) |
| E14 Ice block: snowblower does nothing, flamethrower melts it | PASS | run5 00:24-00:25 |
| E14 Ice block: 6 shovel hits | Not confirmed by the bot (it counted 5 events and missed the last one by a frame) | The EditMode test `IceBlock_TakesOneHitPerHit_ThenBreaks` passes |
| E15, E16 Valuable taken once; leaving banks the pocket | PASS | EditMode tests |
| M1 Found device left behind on travel | FAIL (bug 2) | run2 |
| M2 Carried device through the gate | PASS | Went into the van queue and cracked |
| M3 Start spots | FAIL after travel (bug 1); PASS for a new game | `MapChecks`: every district's start spot is clear for four players |
| M4 Every snowy tile can be dug (100 % possible) | PASS, all six districts | `MapChecks` and the bot's collider scan |
| M5 Devices and valuables on diggable tiles | PASS, all six districts | `MapChecks` |
| M6 Enough key devices | PASS, all six districts | `MapChecks` |
| M7 E at the van with a device in hand hands it in | PASS | run5 00:33.8 |
| M8 The new tool is not put in the hand after buying | NOTE | Key 3 selects the shovel. Suggestion: put a new dig tool in the hand, or a toast "Press 3 for the shovel" |
| M9 Esc closes the shop | PASS | run2 00:13.3 |
| M10 Aim at your own tile | FAIL (bug 5) | run2 00:06.1 |
| M11 Sled holds four | FAIL (bug 7) | run5 00:30 |
| M12 Save while carrying | Not run | Save off (see N15); the code saves a carried device as on the ground |
| M13 Never trapped | PASS | The bot always dug its way back |

**Automated:** EditMode tests 32 of 32 pass. The console had no game errors in any run (only Unity's own "Access
version should be odd" assert).

## Not covered here (needs a person or two machines)

- How walking and digging *feel* with real hands (bug 3 is the first thing to try).
- Two or more players over the network: pranks, the plow truck seat, joining late.
- Districts 2-6 played through (only their data was checked).
