# Architecture

How Snow-Den's systems fit together. Keep this in step with the code.

## Layers

```
Core (plain C#, no UnityEngine)      rules: SnowGrid, tool shapes, economy, gates, save format
  ▲
Gameplay / World (MonoBehaviours)    show Core state, read input, send requests to the host "apply" layer
  ▲
Net                                  ITransport (SteamTransport, LocalTransport), messages, lobby, host apply
UI                                   uGUI screens built from widget prefabs
```

- `Core` is the only assembly definition of our own (`Assets/Scripts/Core/Core.asmdef`, `noEngineReferences: true`,
  namespace `Core`), so the compiler keeps Unity out of the rules. It is tested by `Core.Tests`
  (`Assets/Tests/EditMode`).
- All other game code stays in the default assembly (guidelines `08` › Assemblies) and sees `Core` automatically.
- Only the host changes game state: every change goes through one "apply" function, even in single player.

## Boot

`Boot` scene → boot root with `GameBoot` (`[DefaultExecutionOrder(-10000)]`) holds the game-wide assets
(`GameConfig`, the input actions, the content and audio libraries, `Session`, `AudioManager`) and hands them to `GameAssets` and `GameInput` in `Awake`.
In the editor, `GameAssets` falls back to loading them by path, so any scene can be played alone. From milestone 1 the
boot scene loads `MainMenu`; `Game` loads district scenes additively.

## Input

`Assets/Settings/Input/Controls.inputactions` with two maps, `Player` and `UI`. `GameInput` (static) makes a runtime
copy of the asset, enables maps by context, and saves rebinds as overrides in PlayerPrefs.

## Snow look

**Only ground-tile snow is game state.** `SnowGrid` holds depth for ground tiles only; snow on props (trees, roofs,
cars) is part of their art and never counts, syncs or gets cleared.

`SnowView` (Game scene) writes the grid into a small runtime texture, one pixel per tile (R = depth x 60, G = ice,
B = salt, A = ice block hit points x 36), and hands it to the `Snow-Den/Snow Layer` shader (`Assets/Art/Shaders/SnowLayer.shader`,
`Assets/Art/Materials/SnowLayer.mat`) on one quad that covers the district (one extra row on top for lifted snow).

- Each depth 1-4 is a raised layer drawn on a tile-corner (dual) grid: 16 edge shapes from
  `Assets/Art/Snow/SnowEdgeMasks.png`, tops from `SnowSurface.png`, a shaded front face and rim, all palette colours
  on the material. Deeper snow is lifted higher (`_LiftBase + _LiftPerLevel x depth` pixels).
- Ice and salt are overlays from the G and B channels; cleared ground shows the tiles underneath with a light frost.
- Ice blocks are square raised blocks drawn before the snow layers; cracks grow as their hit points fall
  (`_BlockMax` comes from `GameConfig.iceBlockHits`).
- Footprints: `SnowPrints` (on the SnowView object) keeps a one-byte-per-pixel mask, 16 px per tile, stamps a print
  every `stepLength` tiles a player walks on snow, clears a tile's 16 x 16 square when its snow changes, and uploads
  the mask at most once a frame. The shader darkens snow-top pixels where the mask is set. Look only; never synced.
- The minimap reads the same texture through `Assets/Art/Materials/Minimap.mat` (`Snow-Den/Minimap`).
- The old `Snow-Den/Pixel Snow` shader stays for snow caps on props (visual only).

## Plow truck passenger

- `PlayerState.RidingWith` is the driver a passenger rides with (-1 on foot). `Host.Board` (E, `RequestKind.Board`)
  climbs into a driving player's truck within `boardRange` (one seat) or gets out beside it. `Host.SetPosition`
  ignores a passenger's own position and moves them with the driver. Putting the plow away, leaving and travelling
  let the passenger out. `PlayerController` parks a riding player's body on the truck; `PlayerView` draws them on the
  truck bed (`seatOffset`).

## Walking

- Buildings, trees, fences, cars and other props block through their tilemap colliders (merged by a
  `CompositeCollider2D`). `DistrictLoader` switches each tilemap collider off and on after a district loads so its
  shapes are built.
- Snow deeper than `GameState.WadeDepth` (the base, or the best boots owned) and ice blocks are walls:
  `PlayerController` stops each axis that would move the feet circle into such a tile (`SnowGrid.BlocksMove`), so
  the player slides along them. A move may never push the feet further into such a tile, but moving out of snow that
  landed on a player is always allowed. Each wall also reaches `wallTopGap` up into the row above, because its
  raised top is drawn there; that keeps the feet off it when walking down.
- Tools reach only the tile next to the player's own tile, in the aimed direction (four directions,
  `Host.UseTool`).
- Trees and lamp heads have a top half on the `Canopy` tilemap (sorting order 100, no collider), drawn over the
  players, so a player can walk behind them.
- Network and save: a tile packs into one byte, bits 0-2 depth, bits 3-5 ice block hit points, bit 6 ice, bit 7 salt
  (older saves load unchanged, depth never used bit 3).

## Money: valuables, pockets, bank, shop

- `DistrictDef.loot` lists valuables (`LootDef`: name, value, sprite). `Host.StartDistrict` turns them into
  `GameState.Loot`; `Host.TickLoot` gives one to a player who walks within `lootPickupRange` once its tile is dug to 0
  (valuables are only ever placed under snow). The value goes to `PlayerState.Pocket`.
- `Host.Bank` (E at the bank spot) moves the pocket into `GameState.Cash`, the crew's bank. `Host.Buy(s, buyer, tool)`
  spends the buyer's pocket first, then the bank. Leaving the game banks the pocket. Device payouts go to the bank.
- The bank and shop are prefabs (`Assets/Prefabs/World/Bank.prefab`, `Shop.prefab`) in each district scene
  (`DistrictScene.bank`, `.shop`); their spots are `DistrictDef.bank` and `.shop`. `Host.NearestStation` picks the
  closest of van, bank and shop for E and the prompt.
- `LootView` (Game scene, "Valuables") shows one `Loot` prefab per valuable: nothing while it is under snow (no hint),
  the item, bobbing, once its tile is dug clear. Pockets and taken flags are in the network state and the save file.

## Steam crew

- `SteamService` hosts a friends-only lobby; `CrewWindow` lists online friends (`SteamFriends`) with Invite
  (`InviteUserToLobby`, no overlay needed) or Join (the friend's lobby from `GetFriendGamePlayed`). A game started from
  an invite joins through `+connect_lobby`.
- Joining: the client's Hello carries `Msg.Protocol` and `Session.BuildId` (version plus the build's id); the host
  refuses a different build with `WrongVersion` (the editor may join any build). Transports deliver a message sent
  just before a disconnect before the disconnect itself, so the refusal reason shows.
- Sync check: every `gridCheckSeconds` (once all snow changes are out) the host sends `GridCheck` (district and
  `SnowGrid.Checksum()`); a client that differs sends `Resync` and gets the whole grid.
- Steam test app 480 is shared with other test games, so a lobby without `game = snow-den` is left at once.
- Friends' test build: menu **Snow-Den › Build For Testing With Friends** (`Assets/Scripts/Editor/TestBuild.cs`).
- Two-window test on one PC: `TestLaunch` (`Assets/Scripts/Boot`) reads `-snowden-host`, `-snowden-join <address>`,
  `-snowden-name <name>` and `-snowden-nosave` from the command line. The main menu then hosts on the local network
  (`LocalTransport`, port 7777) or joins, retrying every 2 s for about a minute while the host starts.
  `tools/TwoPlayers.ps1` starts the build twice that way.

## Cracking at the van (mini-games)

- A device in the van waits (`Queued`). E at the van with empty hands sends `CrackStart`; `Host.StartCrack` gives
  that player the first waiting device (`Cracking`, `CrackedBy`) if a cracking slot is free (phone 1, laptop 3).
- The mini-game runs only on the cracker's computer. A win sends `CrackWin` (host pays out through `Finish`, once,
  only for that player); a loss sends `CrackFail` (`Fails++`, the next try is easier); Esc or leaving sends
  `CrackStop` (the device waits again). Travel and saves also put a cracking device back to waiting.
- `Host.CrackDifficulty` = device `CrackFactor` × ease (laptop, thawed, failed tries; floor `MinEase`).
- Each game is a plain class in `Core/Minigames/` (`Minigame`: `Step(dt, input)`, a time bar, a seed, `Won`/`Lost`),
  made by `Minigames.Create(kind, tuning, difficulty, seed)`; the device asset names its `MinigameKind`. Numbers are
  in `MinigameConfig` (`MinigameTuning`), pictures and colours in `MinigameArt`.
- `MinigameWindow` (on UiRoot, under the modal layer) opens while the local player has a cracking device, turns the
  Player actions into a `MinigameInput` (directions, Space/click, pointer on the board, typed letters from the
  keyboard in use) and hands the game to a view (`UI/Minigames/<Name>View.cs`) that draws it with uGUI Images.

## Snow drone

- `Host.UseTool` with the drone adds a `DroneState` (owner, position, time left) to `GameState.Drones`, one per player.
- `Host.TickDrones` clears the tile under a drone when it is within `DroneLeash` of its owner, else flies it to the snow
  nearest its owner, else back to the owner. It lands (`DroneLaunched` with B = 1) when the time runs out or the owner
  leaves. It never marks buried devices.
- Drones travel in the state message (protocol 4) and mark the state changed each tick, so friends see them fly.
  `WorldViews` shows `Prefabs/Hacks/SnowDrone`; `Feedback` adds the take-off ring and the snow puffs.

## Districts and maps

- Each district is an additive scene in `Assets/Scenes/Districts/` with a `DistrictScene` root: a `Grid` with the
  `Ground` (order -100), `Buildings` and `Props` tilemaps (Individual mode, Y-sorted, composite colliders), and the
  placed `Van`, `Gate`, `Sprinkler` and `WeatherMachine` prefabs.
- Its `DistrictDef` (`Assets/Data/Districts/`) holds the size, the starting depth and tile flags (solid, protected,
  street), device spawns with their files, the van, gate and machine positions and the keys needed.
- `DistrictLoader` (Game scene) loads the current district's scene and swaps it on travel.
- The six scenes and assets came from `docs/maps/` through the temporary `Assets/Scripts/Editor/MapImporter.cs`
  (menu **Snow-Den › Import District Maps**), which never overwrites. It is deleted once the owner approves the maps.

## Sorting

The 2D renderer sorts by the Y axis (`Assets/Settings/Renderer2D.asset`, custom axis 0,1,0). Ground at -100, the snow
quad at -50, everything else at 0 and Y-sorted; players and devices use a Sorting Group. One Global Light 2D in the
Game scene lights the lit sprite materials at full strength.

## Data

- `GameConfig` (one asset, `Assets/Data/Config/`): every game-rule number.
- One ScriptableObject asset per tool, device type, district and file (`Assets/Data/<Kind>/`).
