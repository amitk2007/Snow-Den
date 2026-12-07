# Template and pack changes

Packs the game needs (so a fresh copy can get them back) and any change made to template, package or pack files.

## Packs the game needs

`Assets/ThirdParty/` is git-ignored. A fresh copy gets these back as follows:

- **Kenney (CC0), 20 packs** in `Assets/ThirdParty/Kenney/<Pack>/`: unzip each zip from the shared library
  (`_UnityGameMakingGuidlines/Assets/Sprites/Kenney/` and `.../UI/Kenney/`, the ones marked "Snow-Den" in its
  `INDEX.md`) into a folder named in TitleCase without `kenney_` (`kenney_tiny-town.zip` → `TinyTown`), leaving out
  the `.url` files.
- **Kenney Fonts (CC0)** in `Assets/ThirdParty/Kenney/Fonts/`: the twelve `.ttf` files and `License.txt` from
  `kenney_kenney-fonts.zip` (kenney.nl). The UI uses `Kenney Mini.ttf`, imported with **Hinted Raster** rendering and
  character padding 1 (redo on a fresh copy).
- **City Pack - Top Down - Pixel Art** (NYKNCK, Asset Store): Package Manager › My Assets › Download › Import, then
  move it under `Assets/ThirdParty/NYKNCK/`. *(Not imported yet.)*

Import settings changed on pack files (redo on a fresh copy): Sprite, 16 pixels per unit, Point filter, no
compression, no mipmaps, Full Rect mesh, Clamp:

- `Kenney/TinyCity/Sample.png` (pivot bottom-left; used by the snow shader test scene)
- `Kenney/TinyTown/Tiles/tile_0004.png`, `tile_0005.png`, `tile_0016.png`, `tile_0017.png`,
  `Kenney/TinyCity/Tiles/tile_0060.png`, `tile_0061.png` (pivot bottom-centre; test scene props)

Milestone 1 replaces this list with one import preset for all Kenney sprites.

## Changes to template files

- The Universal 2D template's `Assets/Scenes/SampleScene.unity` and `Assets/InputSystem_Actions.inputactions` are
  replaced by our own `Boot` scene and `Assets/Settings/Input/Controls.inputactions`.
