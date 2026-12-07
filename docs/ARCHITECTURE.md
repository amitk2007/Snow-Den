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
(`GameConfig`, the input actions, later the audio library) and hands them to `GameAssets` and `GameInput` in `Awake`.
In the editor, `GameAssets` falls back to loading them by path, so any scene can be played alone. From milestone 1 the
boot scene loads `MainMenu`; `Game` loads district scenes additively.

## Input

`Assets/Settings/Input/Controls.inputactions` with two maps, `Player` and `UI`. `GameInput` (static) makes a runtime
copy of the asset, enables maps by context, and saves rebinds as overrides in PlayerPrefs.

## Snow look

**Only ground-tile snow is game state.** `SnowGrid` holds depth for ground tiles only; snow on props (trees, roofs,
cars) is part of their art and never counts, syncs or gets cleared.

**The shader look below was rejected (2026-12-07).** The ground snow will be hand-drawn 16 px tiles (style reference
Core Keeper, Stardew Valley); this section is rewritten once that is settled. The shader stays as a test until then.

`Assets/Art/Shaders/PixelSnow.shader` (`Snow-Den/Pixel Snow`, 2D renderer pass) draws snow over any sprite or tilemap.

- **Ground:** "Use Snow Map" on. The snow map is a texture with one pixel per tile (red = depth 0..1), placed by
  "Snow Map Rect" (world origin, size in tiles). From milestone 1, a snow view writes `SnowGrid` into it (a runtime
  `Texture2D`, `R8`, point, no mips) whenever cells change; tiles that can't hold snow (walls, indoors) are written as
  0. Depth reads as coverage: ~30% at 0.25, ~65% at 0.5, full from 0.75, drift lines when full.
- **Props:** "Cover Surface" 0, a flat "Amount", "Top Caps" 1-4 px. Caps sit under the sprite's dark outline. Caps
  suit stand-alone sprites with transparent pixels above; buildings made of several tiles use the snow map instead.
- Works in whole world pixels (Pixels Per Unit 16) and paints only the material's palette colours.
- Materials: `Assets/Art/Materials/` (`Snow_Props`, and `Snow_Ground_Test` for the test scene
  `Assets/Scenes/Tests/SnowShaderTest.unity` with `Assets/Art/Shaders/TestSnowMap.png`).

## Data

- `GameConfig` (one asset, `Assets/Data/Config/`): every game-rule number.
- One ScriptableObject asset per tool, device type, district and file (`Assets/Data/<Kind>/`).
