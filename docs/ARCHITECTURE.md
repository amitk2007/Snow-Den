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

## Data

- `GameConfig` (one asset, `Assets/Data/Config/`): every game-rule number.
- One ScriptableObject asset per tool, device type, district and file (`Assets/Data/<Kind>/`).
