# TODO

Everything left before Snow-Den is on Steam, in order of priority. **Who:** Owner = only a person can do it (play,
judge, pay, accounts); Claude = Claude can do it; Both = the owner plays or decides, Claude fixes.

Priorities: **P0** blocks everything after it · **P1** needed for release · **P2** polish and suggestions ·
**Last** the Steam upload.

## P0 · Play it now (this week)

- [ ] **Owner · Restart the Unity editor.** It is stuck logging an internal assert ("Access version should be
      odd…"). After the restart the old 14 GB log becomes
      `%LOCALAPPDATA%\Unity\Editor\Editor-prev.log`; delete it to get the space back.
- [ ] **Owner · MVP playtest, solo.** Open `Assets/Scenes/Boot.unity`, Play, New game. Walk (WASD), aim and dig
      (mouse), carry, the van (E), buy, travel through the gate, the ending.
      Notes to take: is digging fun for 15 minutes? Too slow or too fast? Prices too high? Valuables too rare?
- [ ] **Owner · Walls and tools.** Bump into houses, trees and cars. Deep snow should stop you until it is dug to one
      layer, and footprints should stay. Buy Tall Boots and wade through two-layer snow. Break an ice block (six hits
      or one flamethrower blast). Walk behind a tree. The shovel should turn with you. Tools should hit only the tile
      in front, also when facing down.
- [ ] **Owner · Money loop.** No hints: dig to find the coin between the bank and the shop and the others around the
      start. Bank them at the $ (E), buy the shovel at the SHOP.
- [ ] **Owner · Two players on this PC.** Run `powershell -ExecutionPolicy Bypass -File tools\TwoPlayers.ps1`.
      - Window 1 (Player 1, monitor 1) hosts; window 2 (Player 2, monitor 2) joins.
      - Click a window to control that player. `-Fullscreen` for full screens, `-Players 4` for four.
      - Windows Firewall may ask once: allow private networks. The test does not save.
      - Try pranks too: snowball, bury, pop-up, ringtone, scrambled controls.
- [ ] **Both · Fun check (plan rule).** If clearing snow is not fun after 15 minutes, fix that before anything else
      on this list. Suggestions if it drags: faster first shovel, more valuables near the start, a stronger crunch
      and screen shake, a short combo sound for clearing a whole driveway.

## P1 · Make it right for release

**Tuning and checks after the playtest**

- [ ] **Claude · Tune `docs/BALANCE.md`** from your notes: prices, valuables per district, wade depth, ice hits,
      cracking times.
- [ ] **Owner · Tools with real controls:** plow truck driving (and a friend riding along), sled pulling, signal
      booster, street heaters, plow bots, sprinklers. Claude ran each once in Play Mode and they all work; what is
      left is how they feel in your hands.
- [x] **Claude · Save round trip:** everything comes back (checked on a test file; your save was untouched).
- [x] **Claude · Screen sizes** 1280 × 720, 1280 × 800, 1920 × 1200, 2560 × 1440. Fixed: the controls hint was hard
      to read on snow, and the HUD panel overlapped after changing resolution mid-game.
- [ ] **Both · Full-run length.** One run from the first tile to the weather machine should take four to six hours
      for one or two players. Suggestion: play one district per session and note the minutes. Claude then adjusts.

**Multiplayer that holds up**

- [x] **Claude · Grid sync check** (every 3 s; an out-of-step player gets the whole grid again) and a same-build check
      (a friend with an older zip is told so instead of seeing a broken game).
- [ ] **Owner · Play with friends (no Steam upload needed).** Send them `Builds\Snow-Den-test-1.0.zip` (42 MB, by
      Google Drive, WeTransfer, Discord Nitro...). It has `HOW TO PLAY.txt` inside. Everyone has Steam open; you
      Host a crew › Host on Steam, then Esc › Invite friends (Steam) › Invite. They start Snow-Den first, then
      accept, or use Join a crew › Steam friends › Join. Play 20 minutes; say if anything drifts.
      After any change, make a new zip with Unity's menu **Snow-Den › Build For Testing With Friends** and send it
      to everyone again (older zips are refused).
- [ ] **Owner · Late join.** A friend joins a game that is already halfway through a district.

**Content and looks**

- [ ] **Owner · Approve the six maps** (`docs/maps/<District>/preview.png` and the scenes in
      `Assets/Scenes/Districts/`). **Claude** then deletes the temporary map importer (plan rule).
- [ ] **Owner · Check the made art and sounds** in `docs/MADE_ASSETS.md`. Say which to redraw, keep or replace with
      a paid pack (see Placeholder swaps below). The plan's "done" bar is no placeholder art.
- [x] **Claude · Music per district:** five new loops (Main Street, School, Office, Industrial, Data Center). Listen
      and say which to redo.
- [x] **Claude · Read through all 48 device files:** three small fixes.
- [x] **Owner · Metal Detector:** keep it.
- [ ] **Owner · The Drone** (still open). When used, it scans 10 tiles around you and marks every buried device on screen for 12
      seconds. It is a paid tool (data) from the middle of the game, so it is a "find things faster" upgrade, not a
      free hint. Options: keep it as is; make it find only devices (never coins and valuables, as now); or swap it
      for a different upgrade (for example, a drone that clears snow by itself for a while).

**Open decisions from the plan (Owner)**

- [ ] **Name check.** *What it is:* before paying for store art, make sure no other game or company already owns the
      name, and that players can find it by searching.
      *Claude searched (web search, Dec 2026):* no game called "Snow-Den" or "Snow Den" on Steam, and no trademark for
      it turned up. Two problems: (1) it reads and sounds like "Snowden", so a web or Steam search fills with Edward
      Snowden results and old Snowden parody games; (2) Steam already has several snow-digging games (SnowJob, Snowed
      Under, Snowbound Town, a snow-shoveling sim), so the name must stand out.
      *Claude's suggestion:* keep Snow-Den as the working name, and pick the final name before the store page. If you
      keep it, write it always with the hyphen and a subtitle (for example "Snow-Den: Shovel Crew") so it searches
      apart from Snowden. A web search cannot replace a real trademark search: before paying the $100 fee, search the
      name yourself at tmsearch.uspto.gov and euipo.europa.eu (free, 10 minutes).
      *You decide:* keep "Snow-Den" (with or without a subtitle), or a new name (Claude can suggest a list).
- [ ] **Price and demo.** *Claude searched (Steam prices, Dec 2026):* the closest small co-op hits sell for $7.99-$9.99
      (PEAK $7.99; R.E.P.O. $9.99; Lethal Company $9.99; Pixel Troopers $4.99; Isles of Arcana, 4-player pixel co-op,
      about €10).
      *Claude's suggestion:* **$9.99** with a 10 % launch discount ($8.99). Low enough that one friend can talk three
      others into buying it, which is how these co-op games spread. Do release the **Suburb as a free demo** before
      launch (it can join a Steam Next Fest); the demo is a second Steam app, made from the same project.
      *You decide:* the price, and demo yes or no.
- [ ] **Languages at launch.** Which languages the game's text is in on day one. Suggestion: English only first;
      the text is short and can be translated later.
- [x] **Plow truck passenger seat:** yes, built (E next to a driving friend to ride along).

## P2 · Polish and suggestions

- [ ] **Claude · First five minutes.** Suggested: a short guided start. The goal line points at the snow next to
      the bank; a toast after the first coin says "Bank it at the $"; another after the first device says "Take it
      to the van".
- [ ] **Claude · Juice.** Suggested: a small coin burst when a valuable comes out, the van light blinking while it
      cracks, and a cleared-percentage milestone sound at 25 / 50 / 75 / 100 %.
- [ ] **Claude · Achievements (about 12), written in code now** and hooked to Steam once the real app exists. Ideas:
      first coin, first bank deposit, first device cracked, each district cleared, all files read, snowball 10 hits,
      bury a friend, buy every snow tool, finish solo, finish with four players.
- [ ] **Claude · Steam rich presence:** "Clearing Main Street, 63 %" in the friends list. Cheap to add, and it helps
      friends find the game.
- [ ] **Owner · Cleanup.** The template's `Assets/Scenes/SampleScene.unity` is unused. Keep
      `Assets/InputSystem_Actions.inputactions`: the build lists it as project-wide input actions.
- [ ] **Owner · Downloads.** Two identical copies are still in Downloads: `kenney_particle-pack.zip` and
      `kenney_pixel-ui-pack (1).zip`. Delete them when convenient.
- [ ] After launch (plan): gamepad support, Steam Deck check, an optional cracking minigame.

## Placeholder swaps

Trial art in `Assets/Art/Trial/` (our own drawings). Swap it for the paid packs, or keep it if good enough:

- [ ] `Trial/WinterTown/` → Winter Town Pixel Art Tileset (Box Robot Studios, $3)
- [ ] `Trial/SnowFX/` → Particle FX - Ice/Snow (RagnaPixel, $1.99; note it is 64 px)
- [ ] `Trial/Characters/` → 2D Retro Pixel NPC Pack (PixelFight, $4; get the licence in writing first)

## Last · Plan and implement uploading the game to Steam (milestone 9)

Starts when P0 and P1 are done. Paying and accounts are the owner's; Claude prepares everything else. Guidelines
`12` › Steam has the order.

**Plan**

1. **Owner · Steamworks account.** Sign up as a Steamworks partner. Pay the $100 app fee, then fill in tax and bank
   details. Steam gives the game its real App ID.
2. **Owner, same day · Playtest app.** App Admin › All Associated Packages, DLC, Demos and Tools › Playtest › Add
   Playtest app. It has its own reviews (up to two weeks for the build), so start it at once.
3. **Claude · Release build setup.**
   - A Windows release build into `Builds/Steam/content/`.
   - Leave out the test-only parts: no `steam_appid.txt` (the launcher copies one in only for local tests) and no
     `*_BurstDebugInformation_DoNotShip`.
   - The game never hard-codes its App ID; Steam tells it whether it is the game or the Playtest.
4. **Claude · SteamPipe scripts in `tools/steam/`.** One app build script and one depot script each for the game and
   the Playtest, plus one `tools/steam/Upload.ps1` that builds and uploads with `steamcmd`.
5. **Owner · First upload.** Log in to `steamcmd` yourself (password and Steam Guard code are yours), then run
   `Upload.ps1`.
6. **Owner · Settings and live build.**
   - Fill in the launch option (`Snow-Den.exe`), the depot OS (Windows 64-bit), Common Redistributables (none) and
     the supported OS, for the game and the Playtest.
   - Set the build live on a private beta branch first, then on `default`.
7. **Claude · Store and library art** in every size Steam asks for (capsules, header, library hero and logo,
   screenshots). **Owner** checks it, writes or approves the text, and uploads it in Steamworks.
8. **Claude · Achievements and rich presence** registered under the real App ID (from P2).
9. **Both · Release test (the plan's "done when").** Four players play a two-hour session on a build downloaded from
   Steam, without the grid or bank going out of sync.
10. **Owner · Submit for review.** Store page and build checklists for the game and the Playtest. Then Coming Soon,
    Playtest invites, and launch.
