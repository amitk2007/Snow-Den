# Status

**Milestones 1-8 built; ready for the owner's first full MVP playtest.** Milestone 9 (Steam app and store) is the
owner's.

## Works (checked in Play Mode through the MCP)

- Boot → main menu → new game, continue (save and load), settings (display, audio, screen shake, key rebinding).
- The Suburb loads with its tiles, van, gate, sprinklers and the Snow Layer shader; HUD (wallet, district, cleared %,
  keys, cracking, minimap, toolbar, prompt, toasts, district banner).
- The loop: dig a tile to 0 → the device pops out (key devices glow) → pick up → deposit at the van → E at the van
  opens the device's mini-game; winning it → cash, data, file unlocked, key counted → second key opens the gate → travel to Main Street.
- Van mini-games (M10): all 11 games (Phone arrows, USB plug, Laptop typing, Tablet find the X, Watch rhythm,
  Controller flap, Hard drive spin lock, Server blade cables, Fridge catch, Vacuum maze, Snowman lights) were won in
  Play Mode with a virtual keyboard and mouse; Esc leaves (device waits), a loss retries easier, two players crack at
  once with the laptop. Protocol 5: friends need a new zip next time one is made. After review (M10.6): E opens the
  van screen when every cracking slot is busy, the window has an "Open the van instead" button, old saves free a
  device left mid-crack, clicks off the board are ignored.
- Van screen: shop (buy the shovel), files (read a file), hacks.
- Snowblower, salt spreader, flamethrower and drone used once each; Data Center weather machine and the "Off" ending
  (town melts, credits, back to menu).
- Deep snow and ice blocks stop the player (checked through the controller's own movement step), Tall Boots let them
  through depth 2; buildings and props have their colliders after a district loads; footprints stay in the snow;
  ice blocks crack and break; Tall Boots in the shop; Kenney Mini font on every screen.
- No hints: buried valuables show nothing until their tile is dug clear (Loot prefab has no sparkle any more).
- Two-window test: Windows build in `Builds/Windows/` (gitignored) and `tools/TwoPlayers.ps1`; the auto host/join
  switches compile and the join path was checked in Play Mode (not launched here: the owner runs the windows).
- Money loop: coins under the snow at the start pad edge, picking up into the pocket, banking at the $, buying the shovel at the SHOP
  (pocket first, then bank); pockets and collected valuables sync over the network message.
- Steam: hosting opens a friends-only lobby; the Crew window lists online friends with Invite buttons, the Join page
  lists friends with Join buttons (no invite was sent: that would message a real friend).
- Bigger menus (Kenney Blocks title, Kenney Future buttons); tree tops drawn over the player; the shovel turns with
  the facing; tools reach only the tile in front.
- Save round trip (on a test file, the owner's save untouched): district, snow, pockets, bank, data, valuables
  taken, tools, files, keys and devices all come back.
- Screen sizes 1280 x 720, 1280 x 800, 1920 x 1200 and 2560 x 1440: menu, HUD, pause and shop fit. Fixed on the
  way: the controls hint now has a dark outline (it was hard to read on snow), and the HUD lays itself out again
  when the resolution changes mid-game (the top-left panel's lines overlapped).
- Network: the snow sync check (a client put out of step on purpose got the whole grid back and matched), the
  same-build check (an old build is refused with the reason), and the plow truck passenger seat (in Play Mode with a
  second player).
- Every district has its own music loop.
- Friend test zip: `Builds/Snow-Den-test-1.0.zip` (menu Snow-Den › Build For Testing With Friends).
- EditMode tests: 39 of 39 pass. Console clean apart from the editor's own "Access version should be odd when
  acquiring lock" assert (see below).

- Test cases (`docs/TEST_CASES.md`) and a recorded playtest through real input (virtual keyboard and mouse,
  `tools/playtest/`): normal play from the menu to Main Street and the edge cases. Results, eight bugs and video
  times in `docs/PLAYTEST_REPORT.md`. Map data checks pass for all six districts.
- All nine playtest bugs fixed (report table): travel start spot, found devices go to the van on travel, corridors
  steer round grazed walls, E at the shop door, aim at the tile shown, two-handed toast, sled holds four, rule
  numbers in `GameConfig`, one cooldown timer per tool. A newly bought snow tool goes into the buyer's hands.
- An effect for every tool (fire, thrown snow chunks, exhaust, salt, ice shards, radar, booster waves, heat shimmer,
  water, bot puffs), each seen in the recorded trailer run.
- Trailer: `Recordings/trailer3/trailer.mp4` (55 s), made by `Bot.RunTrailer` and `tools/playtest/make_trailer.py`.

## Not checked yet

- How real hands feel: the playtest bot now drives the game through a virtual keyboard and mouse (it works with the
  editor unfocused), but whether walking, aiming and digging feel good needs a person.
- Hosting and joining (Steam and local network) with two machines; a real Steam invite accepted by a friend; pranks
  between two players.
- Plow truck driving, sled pulling, signal booster cracking, heaters, plow bots and sprinklers with real controls
  (each was run once in Play Mode through the same requests the controls send, and works).
- How walls of deep snow feel with real controls: digging a way out of the start area, corridors between houses,
  getting snow thrown onto you. Tune `baseWadeDepth`, boots prices and `iceBlockHits` after the playtest.

## Known issues

- The editor keeps logging "Access version should be odd when acquiring lock" (a Unity-internal assert, about 10
  per second, also with an empty scene). It has grown `%LOCALAPPDATA%\Unity\Editor\Editor.log` to about 14 GB.
  Restarting the editor should clear it; the log file is rewritten on the next start.

## Next

- Owner playtest (see `TODO.md`), then tune `docs/BALANCE.md` numbers and the made assets.
- After the owner approves the six districts: delete `Assets/Scripts/Editor/MapImporter.cs` (temporary).
- Decided: name Snow-Den: Shovel Crew (the owner's USPTO/EUIPO search comes before the Steam fee), $6.99, English
  only, no demo for now. The snow drone is built (replaces the device scan);
  friends need a new zip (message version 4).
