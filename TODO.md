# TODO

Things only a person can do or check.

## Owner

- [ ] **Restart the Unity editor** (it is stuck logging an internal assert; see `docs/STATUS.md`).
- [ ] **MVP playtest:** open `Assets/Scenes/Boot.unity`, press Play, New game. Check walking (WASD), aiming and
      digging (mouse), carrying, the van (E), buying, travelling through the gate, and the ending.
- [ ] Playtest the new walls: bump into houses, trees and cars; deep snow should stop you until dug to one layer;
      footprints should stay behind you; buy Tall Boots (150 cash) and walk through two-layer snow; break an ice
      block (six hits, or one blast of the flamethrower). Say if digging out feels too slow or too fast.
- [ ] Playtest the money loop: dig up the coin between the bank and the shop (and the others around the start: no hints, dig to find them), bank them at the $ (E), buy the shovel at the SHOP.
      Say if prices feel too high or valuables too rare. Walk behind a tree; check the shovel turns; check tools hit
      only the tile in front of you, also facing down.
- [ ] **Two players on this PC:** after a Windows build (Claude made one in `Builds\Windows\`), run
      `powershell -ExecutionPolicy Bypass -File tools\TwoPlayers.ps1`. Window 1 (Player 1, monitor 1) hosts, window 2
      (Player 2, monitor 2) joins. Click a window to control that player. `-Fullscreen` for full screens,
      `-Players 4` for four windows. Windows Firewall may ask once: allow private networks. The test does not save.
- [ ] Steam crew test: Host a crew on Steam, Esc › Invite friends › Invite a friend; they accept and join. Or they
      host and you use Join a crew › Steam friends › Join.
- [ ] Check the made assets in `docs/MADE_ASSETS.md` and the six maps (`docs/maps/<District>/preview.png`, and the
      scenes in `Assets/Scenes/Districts/`). Say which to redraw or replace.
- [ ] Two-machine test: Host a crew on one PC, Join on another (Steam invite, or local network address, port 7777;
      Windows Firewall will ask the first time).
- [ ] When the districts are approved, tell Claude to delete the temporary map importer.
- [ ] Optional cleanup: the template's `Assets/Scenes/SampleScene.unity` and `Assets/InputSystem_Actions.inputactions`
      are unused (removed from the build list, not deleted).
- [ ] Open the project in Unity 6000.4.0f1 once (`unity open "C:\Users\Kalan\Desktop\New folder (2)\Snow-Den"`) so
      the Unity MCP connects, then restart the Claude session (`/mcp`).
- [ ] In the Game view, set the play dropdown to **Play Unfocused**.
- [ ] With the editor open: let Claude import **City Pack - Top Down - Pixel Art** from My Assets (or press
      Download then Import in Package Manager › My Assets).
- [ ] Two identical copies are still in Downloads: `kenney_particle-pack.zip` (27 Nov) and
      `kenney_pixel-ui-pack (1).zip`. The library already has both packs, so delete them when convenient.

## Placeholder swaps

Trial art in `Assets/Art/Trial/` (our own drawings) to swap when the paid packs are bought, or keep if good enough:

- [ ] `Trial/WinterTown/` → Winter Town Pixel Art Tileset (Box Robot Studios, $3)
- [ ] `Trial/SnowFX/` → Particle FX - Ice/Snow (RagnaPixel, $1.99; note it is 64 px)
- [ ] `Trial/Characters/` → 2D Retro Pixel NPC Pack (PixelFight, $4; get the licence in writing first)

## Ideas
