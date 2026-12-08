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
- [ ] **Both · Tools never used with real controls:** plow truck driving, sled pulling, signal booster cracking,
      street heaters, plow bots, sprinklers. You play each once; Claude fixes what is wrong.
- [ ] **Claude · Save round trip** (pockets, valuables taken, devices, district) on a copy, so your save is safe.
- [ ] **Claude · Screen sizes:** check every screen at 1280 × 720, 2560 × 1440, 1920 × 1200 and 1280 × 800
      (guidelines `12`).
- [ ] **Both · Full-run length.** One run from the first tile to the weather machine should take four to six hours
      for one or two players. Suggestion: play one district per session and note the minutes. Claude then adjusts.

**Multiplayer that holds up**

- [ ] **Claude · Grid sync check.** The plan's risk table asks for a checksum every few seconds that triggers a full
      resend on mismatch. It is not built yet. Suggested: add it before testing on two machines.
- [ ] **Owner · Two-machine test.** Host on one PC, join from another (local address, port 7777).
- [ ] **Owner · Steam crew test with a friend.** Host on Steam, then Esc › Invite friends › Invite. They accept and
      join. Or they host and you use Join a crew › Steam friends › Join. Play 20 minutes; say if anything drifts.
- [ ] **Owner · Late join.** A friend joins a game that is already halfway through a district.

**Content and looks**

- [ ] **Owner · Approve the six maps** (`docs/maps/<District>/preview.png` and the scenes in
      `Assets/Scenes/Districts/`). **Claude** then deletes the temporary map importer (plan rule).
- [ ] **Owner · Check the made art and sounds** in `docs/MADE_ASSETS.md`. Say which to redraw, keep or replace with
      a paid pack (see Placeholder swaps below). The plan's "done" bar is no placeholder art.
- [ ] **Claude · Music per district.** The plan wants one calm loop per district; there is one game theme for all
      six. Suggested: five more short loops, or one theme with a different instrument per district.
- [ ] **Claude · Read through all device files and banners** for typos and tone (about 90 files).
- [ ] **Owner · Decide on the Metal Detector and Drone.** They still mark buried devices (paid, late tools). Keep
      them, or remove the marks so every find needs digging?

**Open decisions from the plan (Owner)**

- [ ] Name check: search Steam and trademark listings for "Snow-Den" and close names before any store art.
- [ ] Price, and whether to publish a free demo of the Suburb.
- [ ] Languages at launch (suggestion: English only first; the text is short and could be translated later).
- [ ] Should the plow truck seat a second player as a passenger? (Suggestion: no, cut for now.)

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
