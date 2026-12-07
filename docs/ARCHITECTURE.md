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
B = salt), and hands it to the `Snow-Den/Snow Layer` shader (`Assets/Art/Shaders/SnowLayer.shader`,
`Assets/Art/Materials/SnowLayer.mat`) on one quad that covers the district (one extra row on top for lifted snow).

- Each depth 1-4 is a raised layer drawn on a tile-corner (dual) grid: 16 edge shapes from
  `Assets/Art/Snow/SnowEdgeMasks.png`, tops from `SnowSurface.png`, a shaded front face and rim, all palette colours
  on the material. Deeper snow is lifted higher (`_LiftBase + _LiftPerLevel x depth` pixels).
- Ice and salt are overlays from the G and B channels; cleared ground shows the tiles underneath with a light frost.
- The minimap reads the same texture through `Assets/Art/Materials/Minimap.mat` (`Snow-Den/Minimap`).
- The old `Snow-Den/Pixel Snow` shader stays for snow caps on props (visual only).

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
