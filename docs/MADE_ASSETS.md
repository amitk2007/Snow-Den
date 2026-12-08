# Made assets

Everything Claude made for Snow-Den because no pack covered it. Each one is a stand-in the owner can check and
replace: swap the file in place (same name, same size) and every prefab and data asset that uses it picks it up.

Art uses the Kenney Tiny Town / Tiny City palette with the dark plum outline (`#3f2631`), 16 px per tile, Point
filter, no compression. The tool effect strips in `Art/Made/FX/` are drawn by `tools/art/draw_tool_fx.py` (rerun it
to redraw them; the prefabs in `Prefabs/FX/` keep their frames). Sounds are synthesised 44.1 kHz mono WAVs; music is eight calm chiptune loops (menu, ending, and one per district).

| Look at | What |
|---|---|
| `docs/maps/<District>/preview.png` | One picture per district map (6) |
| `docs/images/snow-styles/` | The three snow shader styles tried; C was chosen |

## Shaders and materials

| File | What | Replace by |
|---|---|---|
| `Assets/Art/Shaders/SnowLayer.shader`, `Assets/Art/Materials/SnowLayer.mat` | The ground snow: tiered layers, rounded edges, shaded faces, ice and salt | Tune colours and lift on the material; swap `Assets/Art/Snow/SnowEdgeMasks.png` (edge shapes) and `SnowSurface.png` (top texture) |
| `Assets/Art/Shaders/Minimap.shader`, `Assets/Art/Materials/Minimap.mat` | Colours the snow map for the HUD minimap | Colours on the material |
| `Assets/Art/Snow/SnowEdgeMasks.png`, `SnowSurface.png`, `White16.png` | Snow edge shapes, snow surface texture, the white quad the snow is drawn on | Same size PNGs |

## Sprites

| File (under `Assets/Art/Made/`) | What |
|---|---|
| `Tools/Hands.png` | Bare hands: orange mitten |
| `Tools/Dustpan.png` | Dustpan: grey pan, brown handle |
| `Tools/Shovel.png` | Shovel: wooden shaft, steel blade |
| `Tools/Sled.png` | Sled: red wooden sled |
| `Tools/Snowblower.png` | Snowblower: orange body, chute |
| `Tools/SaltSpreader.png` | Salt spreader: green hopper on wheels |
| `Tools/PlowTruck.png` | Plow truck: yellow cab, steel plow |
| `Tools/Flamethrower.png` | Flamethrower: red tank, flame tip |
| `Tools/CrackedPhone.png` | Cracked phone: dark phone, cracked teal screen |
| `Tools/Laptop.png` | Laptop: grey laptop, teal screen |
| `Tools/MetalDetector.png` | Metal detector: grey pole, orange coil |
| `Tools/Drone.png` | Drone: grey quadcopter, teal eye |
| `Tools/SignalBooster.png` | Signal booster: antenna with teal signal |
| `Tools/StreetHeaters.png` | Street heaters hack: radiator with heat waves |
| `Tools/PlowBots.png` | Plow bots hack: small robot with plow |
| `Tools/Sprinklers.png` | Sprinkler hack: sprinkler head with water |
| `Loot/Coin.png`, `Banknote.png`, `Wallet.png`, `GoldRing.png` | Valuables in the snow |
| `Loot/Sparkle.png` | Unused now (no hints over buried valuables); kept until the owner says to delete it |
| `Buildings/Bank.png` | Bank: stone front, columns, gold $ on the roof (32 x 40) |
| `Buildings/Shop.png` | Shop: SHOP sign, striped awning, window and door (32 x 40) |
| `Minigames/Arrow.png`, `KeyCap.png` | Van mini-games: arrow and key cap for the Phone game (16 x 16) |
| `Minigames/Basket.png`, `Milk.png`, `Cheese.png`, `Drumstick.png`, `Apple.png`, `Snowball.png` | Van mini-games: basket, food and snowball for the Smart fridge game (16 x 16) |
| `Minigames/Plug.png`, `Port.png` | Van mini-games: USB plug and port (16 x 16) |
| `Minigames/XMark.png`, `SymbolPlus.png`, `SymbolRing.png`, `SymbolStar.png`, `SymbolDiamond.png` | Van mini-games: the X and the other symbols for the Tablet game (16 x 16) |
| `Minigames/Snowflake.png` | Van mini-games: the snowflake for the Game controller game (16 x 16) |
| `Minigames/Light.png` | Van mini-games: the snowman's light, tinted per colour (16 x 16) |
| `Minigames/Ring.png` | Van mini-games: a hard-drive ring with a gap at the top (32 x 32); the Smart watch game reuses `Arrow` and `KeyCap` |
| `Minigames/CablePlug.png`, `Socket.png` | Van mini-games: white cable plug and socket, tinted per cable colour (16 x 16) |
| `Minigames/Vacuum.png`, `Dust.png` | Van mini-games: the robot vacuum and a dust speck (16 x 16) |
| `Devices/Phone.png` | Phone |
| `Devices/UsbStick.png` | USB stick |
| `Devices/Laptop.png` | Laptop |
| `Devices/HardDrive.png` | Hard drive |
| `Devices/ServerBlade.png` | Server blade |
| `Devices/SmartFridge.png` | Smart fridge (oddity) |
| `Devices/RobotVacuum.png` | Robot vacuum (oddity) |
| `Devices/SnowmanCam.png` | Snowman with a webcam (oddity) |
| `Devices/GameController.png` | Game controller (oddity) |
| `Devices/SmartWatch.png` | Smart watch |
| `Devices/Tablet.png` | Tablet |
| `UI/Cash.png` | Cash coin |
| `UI/Data.png` | Data chip |
| `UI/Key.png` | Password fragment key |
| `World/Van.png` | The crew van (32x24): white van, teal stripe |
| `World/GateClosed.png` | District gate barrier, closed (48x24) |
| `World/GateOpen.png` | District gate barrier, open (48x24) |
| `World/WeatherMachine.png` | The weather machine (48x48) |
| `World/Sprinkler.png` | Town sprinkler |
| `World/PlowBot.png` | Plow bot |
| `World/Booster.png` | Signal booster antenna (16x32) |
| `World/Snowball.png` | Snowball |
| `World/BuriedMark.png` | Marker over a buried device (metal detector) |
| `World/KeyGlow.png` | Glow ring round a key device |
| `World/BuriedPile.png` | Snow pile over a buried player (24x16) |
| `World/RingNote.png` | Music note over a ringing player |
| `World/Scramble.png` | Question mark over a scrambled player |
| `World/SledBehind.png` | Sled behind a player (16x8) |
| `World/PlowTruck.png` | Plow truck while driving (32x24) |
| `FX/Steam.png` | Steam puff, 5 frames (melting snow: flamethrower, heaters) |
| `FX/Fire.png` | Flamethrower fire, 6 frames |
| `FX/Smoke.png` | Grey smoke, 5 frames (plow truck exhaust, idle plow bots) |
| `FX/SnowChunk.png` | Snow clump: frame 0 flies, frames 1-3 splat where it lands (blower, plow, shovel scoop, bots) |
| `FX/Salt.png` | Falling salt grains, 5 frames |
| `FX/Radar.png` | Ring when the snow drone takes off, 6 frames of 32 px |
| `FX/Signal.png` | Signal booster waves, 5 frames |
| `FX/Water.png` | Sprinkler water spray, 5 frames |
| `FX/HeatShimmer.png` | Heat rising off a street, 5 frames |
| `FX/IceShards.png` | Ice shards flying off a chipped or broken ice block, 5 frames |
| `Tools/TallBoots.png` | Tall Boots: brown boot with a white fur cuff |
| `Tools/Snowshoes.png` | Snowshoes: teal frame, criss-cross webbing, leather strap |

## Font

| File | What |
|---|---|
| `Assets/Art/Fonts/SnowDenPixel.ttf` | Pixel font, 5x7 glyphs, 97 characters. **No longer used**: replaced by Kenney Mini from the Kenney Fonts pack (owner's choice). Kept for comparison. |

## Sounds and music

| File (under `Assets/Audio/Made/`) | What |
|---|---|
| `Sfx/Crunch1.wav` | Snow crunch 1 (dig, footstep-like) |
| `Sfx/Crunch2.wav` | Snow crunch 2 (dig, footstep-like) |
| `Sfx/Crunch3.wav` | Snow crunch 3 (dig, footstep-like) |
| `Sfx/Crunch4.wav` | Snow crunch 4 (dig, footstep-like) |
| `Sfx/BlowerLoop.wav` | Snowblower engine loop (2 s) |
| `Sfx/FlameLoop.wav` | Flamethrower roar loop (2 s) |
| `Sfx/MeltHiss.wav` | Melt hiss (salt, heater, flame) |
| `Sfx/IceChip.wav` | Ice block chipped (one hit): glassy tick |
| `Sfx/Coin.wav` | Valuable picked up: two-note retro chime |
| `Sfx/IceBreak.wav` | Ice block shatters |
| `Sfx/DigUp.wav` | A device pops out of the snow |
| `Sfx/Pickup.wav` | Pick up a device |
| `Sfx/Drop.wav` | Drop a device |
| `Sfx/CrackLoop.wav` | Cracking a device: computer chirps loop (1 s) |
| `Sfx/Payout.wav` | Cash and data paid out |
| `Sfx/Buy.wav` | Bought a tool |
| `Sfx/GateOpen.wav` | District gate opens |
| `Sfx/FileUnlocked.wav` | A file was unlocked |
| `Sfx/DetectorBeep.wav` | Metal detector beep |
| `Sfx/SnowballThrow.wav` | Snowball whoosh |
| `Sfx/SnowballHit.wav` | Snowball splat |
| `Sfx/BuryThump.wav` | Buried under snow thump |
| `Sfx/Slide.wav` | Slide on ice |
| `Sfx/Ringtone.wav` | Prank ringtone |
| `Sfx/Popup.wav` | Prank popup on screen |
| `Sfx/Click.wav` | UI click |
| `Sfx/Error.wav` | UI error / cannot do that |
| `Music/MenuTheme.wav` | Main menu music loop (chiptune, 8 bars) |
| `Music/GameTheme.wav` | The Suburb's music loop (chiptune, 8 bars) |
| `Music/MainStreetTheme.wav` | Main Street: bright and bouncy, F major, 116 bpm, 33 s loop |
| `Music/SchoolTheme.wav` | School: playful bells, C major, 126 bpm, 31 s loop |
| `Music/OfficeTheme.wav` | Office: relaxed jazzy chords, B-flat major, 92 bpm, 31 s loop |
| `Music/IndustrialTheme.wav` | Industrial: low and steady, D minor, 104 bpm, 37 s loop |
| `Music/DataCenterTheme.wav` | Data Center: mysterious arpeggios, A minor, 98 bpm, 39 s loop |
| `Music/EndingTheme.wav` | Ending and credits music (chiptune, 8 bars) |

## Text

| Where | What |
|---|---|
| `Assets/Data/Files/<District>/` | 48 device files (8 per district): jokes, the weather-machine story, and password fragments on key devices |
| `docs/maps/districts.json` | District names, intro lines, device types per spawn, keys needed |
| `Assets/Data/Tools/`, `Assets/Data/Devices/` | Tool and device names and shop descriptions |

## Also from packs (not made, listed for the swap check)

- Characters: `Assets/Art/Trial/Characters/Player_*.png` (our trial art, 4 colours).
- Snow effects: `Assets/Art/Trial/SnowFX/` (puff, sparkle, burst; our trial art).
- Tiles: Kenney Tiny Town, Tiny City, Tiny Factory (CC0); UI 9-slices: Kenney Pixel UI Pack (CC0).
