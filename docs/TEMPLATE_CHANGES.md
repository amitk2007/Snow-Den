# Template and pack changes

Packs the game needs (so a fresh copy can get them back) and any change made to template, package or pack files.

## Packs the game needs

`Assets/ThirdParty/` is git-ignored. A fresh copy gets these back as follows:

- **Kenney (CC0), 20 packs** in `Assets/ThirdParty/Kenney/<Pack>/`: unzip each zip from the shared library
  (`_UnityGameMakingGuidlines/Assets/Sprites/Kenney/` and `.../UI/Kenney/`, the ones marked "Snow-Den" in its
  `INDEX.md`) into a folder named in TitleCase without `kenney_` (`kenney_tiny-town.zip` → `TinyTown`), leaving out
  the `.url` files.
- **City Pack - Top Down - Pixel Art** (NYKNCK, Asset Store): Package Manager › My Assets › Download › Import, then
  move it under `Assets/ThirdParty/NYKNCK/`. *(Not imported yet.)*

Import settings changed on pack files: none yet (pixel sprites will need Point filter; list each change here).

## Changes to template files

- The Universal 2D template's `Assets/Scenes/SampleScene.unity` and `Assets/InputSystem_Actions.inputactions` are
  replaced by our own `Boot` scene and `Assets/Settings/Input/Controls.inputactions`.
