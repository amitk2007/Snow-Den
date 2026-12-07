# Status

**Milestone 0 (project setup): in progress.**

## Done

- Unity 6 project (6000.4.0f1, Universal 2D URP) with the Pipeline package, Input System, Tilemap Extras, Test
  Framework and Steamworks.NET.
- Git: `.gitignore` (ignores `Assets/ThirdParty/`, `steam_appid.txt`), Git LFS for binaries.
- Docs: `CLAUDE.md`, `docs/ARCHITECTURE.md`, `docs/BALANCE.md`, `docs/STATUS.md`, `docs/TEMPLATE_CHANGES.md`,
  `TODO.md`, `docs/asset-intake-checklist.md`.
- Feature folders under `Assets/`.
- `Core` assembly (no Unity references) with `GridPos` and 5 EditMode tests, all passing (batch-mode run).
- Scripts: `GameConfig`, `GameBoot` (boot holder), `GameAssets` (editor fallback), `GameInput` (runtime copy, rebinds
  saved as overrides), `Controls.inputactions` (Player and UI maps, keyboard and mouse).
- Asset search written to `docs/asset-intake-checklist.md`.

- Editor open, MCP connected; tests pass through the MCP; console clean.
- Kenney packs imported (20, CC0); trial art recoloured to the Tiny City / Tiny Town palette.
- Snow shader `Snow-Den/Pixel Snow` with a test scene (`Assets/Scenes/Tests/SnowShaderTest.unity`, capture in
  `docs/images/snow-shader-test.png`).

## Next (needs the editor open with the MCP connected)

- Import City Pack - Top Down - Pixel Art from My Assets.

- Create `Assets/Data/Config/GameConfig.asset`.
- Make the `Boot` scene with the boot root (`GameBoot` wired to `GameConfig` and `Controls`), set it as the first
  scene in the build list; remove the template's `SampleScene` and `InputSystem_Actions`.
- Set Active Input Handling to the Input System only, the UI Input Module to use `Controls`.
- Check the console is clean and run the tests through the MCP.

## Waiting on the owner

See `TODO.md`: open the project once, Play Unfocused, pick and import packs.
