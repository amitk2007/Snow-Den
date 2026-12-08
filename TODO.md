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

## P0 · Bugs from the recorded playtest (`docs/PLAYTEST_REPORT.md`, videos in `Recordings/`)

- [ ] **Claude · Travel puts the player at the old district's gate spot** (in deep snow, far from the van) instead
      of the new start spot. Report bug 1.
- [ ] **Claude · A found device left on the ground is lost on travel** (cash, data, file). Report bug 2. Owner
      decides: hand it in automatically like a carried one, or warn at the gate.
- [ ] **Claude · One-tile corridors under deep snow stop the player on clear ground** (feet circle pokes into the
      row above). Report bug 3.
- [ ] **Claude · E in front of the SHOP opens the van.** Report bug 4.
- [ ] **Claude · Aiming at your own tile digs a tile other than the one shown.** Report bug 5.
- [ ] **Claude · Smaller:** a message when a two-handed tool can't be used while carrying (bug 6); sled carries 5,
      not 4 (bug 7); rule numbers in code to `GameConfig` (bug 8); HUD panel covers the SHOP sign at the start.
- [ ] **Owner · After the buy, put the new tool in the hand?** Today the dustpan stays in the hand after buying the
      shovel (report case M8).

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
- [ ] **Owner · The Drone** (still open). A mid-game tool bought with data (250). It does two jobs today:
      1. **Scan:** press use and every buried *device* within 10 tiles shows as an outline for 12 seconds (30 s
         cooldown). Coins and valuables are never shown. It is the Metal Detector's big brother: the detector beeps
         for one device within 3 tiles; the drone shows all of them in a wide circle at once.
      2. **Prank key:** owning it unlocks the "scrambled controls" prank (a friend's keys reverse for 5 seconds).
      Why ask: your rule is "no hints, clear the snow to find things". The detector is a small hint you chose to keep;
      the drone is a much bigger one. Pick one:
      - **A · Keep as is.** A paid shortcut late in a district, when the last devices are hard to find.
      - **B · Snow drone instead (Claude's pick).** It flies along with you and clears snow by itself for 20 seconds.
        No hints at all, fits the rule, and it is fun to watch. The scramble prank stays on it.
      - **C · Remove it.** The scramble prank moves to the laptop.

**Open decisions from the plan (Owner)**

- [x] **Name:** **Snow-Den: Shovel Crew** (owner). Searched: no Steam game or trademark with this name; the subtitle
      keeps it apart from "Snowden" in searches. Left for you: before paying the $100 Steam fee, search the name at
      tmsearch.uspto.gov and euipo.europa.eu (free, about 10 minutes).
- [ ] **Price and demo.** Owner: lower than the big co-op hits ($7.99-$9.99), **$5.99 or $6.99**: "a fun game to
      play with friends", not a big pixel-art game. Claude's suggestion: **$6.99 with a 15 % launch discount** (about
      $5.94 in launch week), which gives both: under $6 at launch, room for later sales. Demo: a free Suburb demo
      before launch, for Steam Next Fest. Left for you: $5.99 or $6.99, and demo yes or no.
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
