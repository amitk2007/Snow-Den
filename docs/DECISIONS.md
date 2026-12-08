# Decisions

Every owner decision for Snow-Den, with the date, the owner's words and the reason. Newest first. These override
`docs/PLAN.md` where they differ. Design decisions made while planning are in the Decisions log in `docs/PLAN.md`.

## 2026-12-08 · Van mini-games replace the cracking timer

| Topic | Owner's words / call | What it means | Why |
|---|---|---|---|
| Mini-games | "we need to create mini-games for every type of thing that we want to put in the van… simple… like the ones we have in Deep Rock Galactic, or the DDR type with errors that we have in Helldivers" | Each of the 11 device types opens its own short game at the van: Phone arrows, USB plug, Laptop typing, Tablet find the X, Watch rhythm, Controller flap, Hard drive spin lock, Server blade cables, Fridge catch, Vacuum maze, Snowman lights. Design: `docs/superpowers/specs/2026-12-08-van-minigames-design.md` | Owner: the van wait was dead time |
| Timer | "We need to replace the timer with the minigames" | The cracking countdown is gone; every device needs its game won | Owner |
| Total time | "Minigames taking 30 to 45 minutes in a 4 to 6 hour run is good" | Each game is about 20-30 s of clean play at normal difficulty, so a first try with mistakes takes 30-60 s; 48 devices ≈ 25-45 minutes | Owner |
| Failing (Claude's call) | | No loss: "Try again" after a second, and each failed try makes the next one easier down to a floor (`failEase`, `minEase`); Esc leaves and the device waits | Nobody gets stuck behind a game they find hard |
| Van slots, laptop, thaw (Claude's calls) | | The cracker's slots are how many players can crack at once (phone 1, laptop 3); the laptop and a thawed device make every game easier | Keeps the tools meaningful without the timer |
| Who plays (Claude's call) | | E at the van takes the next waiting device; the game runs on that player's computer and the host checks the win is theirs | Co-op: cheating is not a concern; no lag inside the games |
| Pranks (Claude's call) | | A stuck or frozen player cannot start a game; scrambled controls reverse directions inside one | Funny, and costs only a retry |
| Simon and the watch (Claude's call) | | The snowman's lights sit up/right/down/left, so arrow keys work as well as clicks | Same keys as the phone game |
| E at the van (Claude's call) | | E cracks the next device when a slot is free; otherwise it opens the van screen (with a "slots busy" note). The game window has an "Open the van instead" button, so the shop and files are always reachable | The spec's E flow, without locking the van screen while devices wait |
| Window built in code (Claude's call) | | The mini-game window and its 11 views are built in code with `UiKit`, like the other in-game windows, not as prefabs; their pictures and colours live in `MinigameArt`, their numbers in `MinigameConfig` | Same pattern as every other `UiRoot` window; one place to restyle |

## 2026-12-08 · Playtest bugs fixed, tool effects, trailer

| Topic | Owner's words / call | What it means | Why |
|---|---|---|---|
| Bugs | "fix all the bugs" | The nine bugs in `docs/PLAYTEST_REPORT.md` are fixed, each with a test or a recorded check | Owner |
| Found devices on travel (Claude's call, the owner left it open) | | A found device still on the ground goes into the van's queue on travel, like a carried one, with no warning needed | The plan: devices are never lost; a warning would still lose it if ignored |
| New tool in hand (Claude's call, the owner left it open) | | Buying a shovel, snowblower, salt spreader or flamethrower puts it in the buyer's hands; the plow truck waits for the player | The first use is the fun; the truck would start driving on its own |
| Corridors (Claude's call) | | A walk that only grazes a wall is steered round it by up to `cornerNudge` (0.3 tiles) instead of stopping | Walls stay walls, but nothing catches on a corner or the wall above a corridor |
| Tool effects | "we need other effects for every tool that fits this tool" | Fire for the flamethrower, thrown snow chunks for the blower and plow (plus exhaust), salt grains, ice shards, drone radar, booster waves, heat shimmer on heated streets, water for sprinklers, puffs and chunks for plow bots, a scoop toss for dig tools. Steam stays only where snow melts. Drawn by `tools/art/draw_tool_fx.py`, listed in `docs/MADE_ASSETS.md` | Owner |
| Trailer | "recreate the small, let's say 1 minute video, and make it look like a trailer" | `Bot.RunTrailer` records every tool at real speed; `tools/playtest/make_trailer.py` cuts it with title, labels, district music and tool sounds: `Recordings/trailer3/trailer.mp4` (55 s, git-ignored). The end card says "Coming soon"; it is for the owner, not published | Owner |

## 2026-12-08 · Test cases and recorded playtest

| Topic | Owner's words / call | What it means | Why |
|---|---|---|---|
| Testing | "write the cases for testing … run on a normal gameplay and record screen … remember what times you recorded what action" | `docs/TEST_CASES.md`; recorded runs with timelines; results and bugs in `docs/PLAYTEST_REPORT.md` | Owner, to fix from |
| Playtest bot (Claude's call) | | `tools/playtest/Bot.cs` plays through a virtual keyboard and mouse in Play Mode, records a frame every 0.1 s (videos at 2x) and logs each step. Lives outside `Assets/`, never in a build. Videos stay in the git-ignored `Recordings/`. | Real input checks the controls themselves, not just the `Session` calls |
| Save during tests (Claude's call) | | The bot switches the save off for its runs. | Never touch the owner's save |

## 2026-12-08 · Drone, price, demo, languages

| Topic | Owner's words | What it means | Why |
|---|---|---|---|
| Drone | "B" | The drone no longer marks buried devices. It follows the player who used it and clears snow by itself for 20 seconds, then returns to the toolbar (cooldown). It still unlocks the scrambled-controls prank. | The owner's rule: no hints, clear the snow to find things |
| Price | "$6.99" | Steam price $6.99; a launch discount of about 15 % is Claude's suggestion. | A small game to play with friends |
| Demo | "demo not now - maybe later" | No demo for launch planning. | |
| Languages | "English only - for now" | Text stays English; no localization work before launch. | |

## 2026-12-08 · Name and price

| Topic | Owner's words | What it means | Why |
|---|---|---|---|
| Name | "like the snow-den snow shoveling crew that you suggested" | Store name **Snow-Den: Shovel Crew**. In-game title and build names change when the store page is made. | Searches apart from "Snowden" |
| Price | "the price should be lower because it's a small indie game. Maybe $5.99 … or $6.99" | $5.99 or $6.99, not $9.99. Claude suggests $6.99 with a 15 % launch discount. | "a fun game to play with friends", not a big pixel-art game |

## 2026-12-08 · Name and price research (suggestions, owner decides)

| Topic | Found | Claude's suggestion | Status |
|---|---|---|---|
| Name | No Steam game or trademark named "Snow-Den" / "Snow Den" in a web search. Searches fill with Edward Snowden results; Steam has several snow-digging games (SnowJob, Snowed Under, Snowbound Town). | Keep it as the working name; decide before store art. If kept: always hyphenated, with a subtitle, and the owner runs the free USPTO and EUIPO searches first. | Open (owner) |
| Price | PEAK $7.99, R.E.P.O. $9.99, Lethal Company $9.99, Pixel Troopers $4.99, Isles of Arcana about €10. | $9.99, 10 % launch discount. | Open (owner) |
| Demo | | Free Suburb demo before launch, for Next Fest. | Open (owner) |

## 2026-12-08 · Ready for friends; detector and plow seat

| Topic | Owner's words / call | What it means | Why |
|---|---|---|---|
| Testing with friends before Steam | "Is sending them a full build exe file will work, or do I need to upload this to Steam?" | A zipped Windows build is enough: everyone runs it with Steam open, and the crew meets through Steam's test app 480 (shown as "Spacewar"). Menu **Snow-Den › Build For Testing With Friends** makes `Builds/Snow-Den-test-<version>.zip` with `steam_appid.txt` and `HOW TO PLAY.txt`. The Steam upload waits until the game is ready. | Owner has no time for a Steam upload now |
| Sync check (Claude's call) | | Every 3 s the host sends a fingerprint of the snow; a client whose snow differs asks for the whole grid again. | The plan's risk table |
| Same build only (Claude's call) | | Joining sends the message version and build id; a different build is refused with "The host has a different version of the game". The editor may join any build. | Friends with an older zip would otherwise see a broken world |
| Other test games on app 480 (Claude's call) | | A Steam lobby without `game = snow-den` is left at once with a message. | App 480 is shared with every Steamworks test game |
| Metal Detector | "I like the idea of the metal detector." | Keeps marking buried devices near the player. | Owner |
| Plow truck passenger | "plow [truck] passenger seat also sounds good" | A second player can ride in the plow truck. | Owner |

## 2026-12-08 · No hints; two-window multiplayer test

| Topic | Owner's words / call | What it means | Why |
|---|---|---|---|
| No hints | "No sparkle should show. There are no hints. They need to clear all the snow in order to find the stuff." | Nothing shows where a valuable is buried: no sparkle, no minimap mark. It appears only when its tile is dug to 0. Buried devices also show nothing until dug up, except with the Metal Detector and Drone, which are bought late-game tools. | Owner: clearing snow to find things is the core of the game |
| Two players on one PC | "have a way for me to test it in a multiplayer mode ... test them both on my PC with 2 screens" | `tools/TwoPlayers.ps1` starts two windows of the Windows build: one hosts on the local network, the other joins `127.0.0.1`, each on its own monitor. Test switches: `-snowden-host`, `-snowden-join <address>`, `-snowden-name <name>`, `-snowden-nosave` (the test never touches the real save). | Owner |
| Detector and drone stay (Claude's call) | | The Metal Detector and Drone still mark buried devices; they cost data and come mid to late game. | They are paid tools in the plan, not free hints; say if they should go too |

## 2026-12-08 · Valuables are always under snow

| Topic | Owner's words | What it means | Why |
|---|---|---|---|
| Buried valuables | "The coins or tools or things we have in the beginning should be below the snow, not just in the open. There never gets something without [clearing] snow first." | Valuables are placed only on snowy tiles and come out only when their tile is dug to 0 (wading over one layer does not pick it up). Nothing marks where one is buried (see "No hints" above). The first four lie in the snow at the edge of the start pad, one dig from it (in the Suburb, the first coin is between the bank and the shop). | Owner |

## 2026-12-08 · Playtest notes: money loop, Steam crew, menus, trees, tools

| Topic | Owner's words / call | What it means | Why |
|---|---|---|---|
| Things to collect | "it should be very clear from the start that I need to collect stuff and buy stuff. The first thing … really close … many things to collect, so the price of stuff will not be cheap" | Every district has **valuables** (coin $3, banknote $10, wallet $40, gold ring $120; `Assets/Data/Loot/`): 70 in the Suburb up to 130 in the Data Center, about $9,700 in all. The first four lie in the snow at the edge of the start pad (changed the same day: all valuables are under snow, see above). Cash prices doubled (shovel 120 … flamethrower 4000). | Owner |
| Pocket and bank | "You can deposit it … that way everyone can use what you collected. If you're not depositing it, no one can use it except you. And instead of the shop, deposit in the bank" | Each player has a **pocket**; pressing E at the **Bank** moves it into the crew's shared cash. This replaces the plan's "one shared wallet" for found cash (device payouts still go straight to the crew). | Owner |
| Shop and bank buildings | "there should be a clear shop … and the bank … use also text or … symbols … the $ sign and for the shop, just say shop" | Two made pixel-art buildings on the row above every van pad: a bank with a gold **$**, a shop with a **SHOP** sign. E at the shop opens the tool list; the van keeps files and hacks. | Owner |
| Bigger menu text | "The menus text looks too small … Use the biggest font we have" | Title in **Kenney Blocks** (the boldest Kenney font), main-menu buttons in **Kenney Future** (big clean capitals), every other label 1.35× larger (`UiKit.textScale`). | Owner |
| Steam multiplayer | "we show that this is multiplayer via Steam … I need the ability to check it … I can see the window for the multiplayer" | Steam hosting was already built (friends-only lobby, AppID 480 for testing). Added a **Crew** window: online Steam friends with **Invite** buttons (pause menu while hosting) and **Join** buttons for friends hosting (Join › Steam friends). Works without the Steam overlay, which does not open inside the editor. Launching from an invite (`+connect_lobby`) joins too. | Owner |
| Trees | "The trees are cut at their top … they should be in a new layer above everything so we can walk behind" | Trees now have their top half (Tiny Town tile 4) on a **Canopy** tilemap drawn over players; lamp heads moved there too. | Owner |
| Tool reach | "it should be only the thing that is in front of me … I can shovel the one that is 2 spots in front of me … when I'm going down" | A tool hits only the tile next to the player's own tile in the aimed direction. The old rule allowed any tile within 1.7 of the feet, which reached two tiles down. | Owner |
| Stepping onto deep snow | "I'm stepping on a tile that I should not be able to step on" | A snow or ice wall now stops the feet `wallTopGap` (0.25 tiles) before its edge, because its raised top is drawn that far into the row above. | Owner |
| Shovel in hand | "for every other direction, the shovel should rotate and … the brown part, should be towards me" | The tool sprite turns with the facing so the head points away and the handle back to the player. | Owner |
| Library copies | "why did you not move them to the guidelines assets folder" | Kenney Fonts and monogram moved from Downloads into the shared library (`Assets/Fonts/`), index updated. | Guidelines `03` |

### Claude's calls

| Call | Why |
|---|---|
| Buying takes the buyer's own pocket first, then the bank | The finder's money is theirs to spend; the bank tops it up |
| A player who leaves the game has their pocket banked | "Never destroy progress" pillar; nobody's finds vanish |
| The crew spawns between the bank and the shop (not under the van) | Both buildings and the first coins are in view at the start |
| E picks the nearest of van, bank and shop | All three stand on the small start pad |

## 2026-12-08 · Playtest notes: walls, deep snow, footprints, ice blocks, font

| Topic | Owner's words / call | What it means | Why |
|---|---|---|---|
| Font | "Used the Kenney because let's just use Kenney assets" | All UI text uses **Kenney Mini** (Kenney Fonts, CC0) through the `Label`, `Button` and `Input` prefabs and `UiKit`. Kenney Mini Square, Pixel, High, Blocks and the rest of the pack sit next to it for titles later. `SnowDenPixel.ttf` stays in the project, unused. Claude compared six Kenney fonts with SnowDenPixel at game size: Kenney Mini reads best and matches the Kenney tiles' rounded pixel style; SnowDenPixel was a little cramped; monogram (also downloaded) is monospace and looks like a terminal next to the tiles. | Owner's choice of Kenney; Kenney Mini by comparison. |
| Walking through things | "we can walk inside buildings, car, trees … We should not be able to do that" | Fixed: the district scenes held their tile colliders without shapes. `DistrictLoader` now rebuilds the building and prop colliders whenever a district loads, and the importer builds them before it saves a scene. | Bug. |
| Deep snow is a wall | "we should not be able to walk on high snow. It should block us, like walls in Core Keeper … on one layer of snow, we can walk" | A tile deeper than the crew's **wade depth** blocks walking like a wall until it is dug down. Start wade depth 1 (`GameConfig.baseWadeDepth`). The player can always walk *out* of snow that lands on them. One-layer snow slows the player as before. Rule in `Core` (`SnowGrid.CanWalk`, `SnowGrid.BlocksMove`), tested. | Owner's design. |
| Boots | "upgrades for, let's say, high boots … step on higher level of snow" | Two shop items (behaviour `Boots`, owned like the sled): **Tall Boots**, 150 cash, wade 2; **Snowshoes**, 700 cash, wade 3. Depth 4 always needs digging. (Claude's call on names, prices and steps.) | Owner's idea; two steps match the four snow depths. |
| Footprints | "on one layer of snow … we need to make footsteps … Hopefully they will be able to stay there if possible" | Every player leaves prints on snowy tiles. **They stay** until that tile's snow changes (dug, thrown on, melted) or the crew leaves the district. Look only, not game state: each computer draws them from the players' positions. Cost: one byte per pixel mask (a 64 x 64 district is 1 MB) uploaded at most once a frame; drawn by the Snow Layer shader. | Owner's wish to keep them; the mask keeps it cheap. |
| Ice blocks | "we can create ice blocks, which will be harder for the player to break" | An ice block is a tile that holds no snow and blocks walking. Every hit takes **one** hit point off it whatever the tool (`GameConfig.iceBlockHits`, start 6), so the shovel's double dig does not help; the flamethrower melts it at once; the blower does nothing to it. Breaking it counts towards cleared %, and a device under it pops out. Placed in the maps as `#9fe8ff` (9 to 25 per district, more in later districts). Drawn by the Snow Layer shader as square ice that cracks as it is hit. (Claude's calls on the hit rule, flame and blower.) | Owner's idea; "one hit per hit" makes them harder than snow without a new tool. |

## 2026-12-07 · Claude's calls while finishing the MVP

| Topic | Call | Why |
|---|---|---|
| District sizes | Suburb 48x48, Main Street 64x48, School 64x64, Office Park 72x64, Industrial Yard 80x64, Data Center 64x64 (plan said ~96x96) | Smaller maps reach the plan's 30-60 minutes per district with today's tool speeds; easy to grow in the editor |
| Devices and files | 8 devices per district, 48 files (plan said ~90) | Enough for the story and every key; more can be added as data |
| Keys per district | 2, 3, 3, 4, 4, then 1 to unlock the weather machine (plan's table) | Plan |
| Local network play | TCP on port 7777 (`LocalTransport`) next to Steam | Simple, reliable for LAN tests without Steam |
| UI | Screens built at runtime from widget prefabs through one `UiKit` asset | One place for the look of every widget; screens stay data-light |
| Fake popup prank | A harmless in-game popup panel, never a real OS window | Pranks must stay slapstick (plan) |
| Lighting | One Global Light 2D in the Game scene instead of switching every material to unlit | Kenney tiles and prefabs use the default lit sprite material; one light keeps them at full colour |

## 2026-12-07 · Shader again, finish the game

| Topic | Owner's answer / call | What it means | Why |
|---|---|---|---|
| Snow look | "try to think about another shader … try 2 or 3 different kinds … use the shader to implement everything" | Three kinds were tried (`docs/images/snow-styles/`): A blocks, B organic contours, C tiered layers on a tile-corner grid. **C is used** (Claude's call): `Snow-Den/Snow Layer` draws every depth as a raised layer with rounded edges and a shaded front face (Core Keeper style). Its look lives in two small pictures, `Assets/Art/Snow/SnowEdgeMasks.png` (16 edge pieces) and `SnowSurface.png` (4 tops), plus palette colours on the material, so the art can be redrawn without code. Replaces the earlier "hand-drawn tiles" note. | Owner wants a shader rather than drawing every tile, and art that can be replaced later. C reads clearly per tile and shows depth as height. |
| Finish the game | "from now on, you automatically need to go throughout all of the steps and make sure the game is finished … ready for a full MVP playtest" | Claude builds milestones 1-8 without stopping, makes any missing assets itself and lists them in `docs/MADE_ASSETS.md` for the owner to check or replace. Milestone 9 (Steam app, store) stays with the owner. | Owner's instruction. |
| Prop snow | (earlier) only visual | Props keep the `Snow-Den/Pixel Snow` shader with caps only; it never counts. | |

## 2026-12-07 · Only tile snow counts; shader look rejected

| Topic | Owner's answer | What it means | Why |
|---|---|---|---|
| What snow counts | "the snow on things like trees, houses, cars, etc. does not count. It's only visual, and the only snow that counts is on the tiles" | Only ground tiles have depth in `SnowGrid`; only they can be cleared, hide devices and count towards progress and the cleared percentage. Snow on trees, roofs, cars and other props is decoration: never in `SnowGrid`, never sent over the network, never cleared by tools. | Tile snow is what uncovers things, and one kind of game snow is simpler to build and sync. |
| Snow look | "The shaders right now do not look good. Think about stuff like the grass or tiles in Core Keeper … or Stardew Valley" | The Pixel Snow shader look is rejected. Core Keeper and Stardew Valley are the style reference: snow drawn by hand as flat 16 px pixel-art files, one tile or object at a time, each approved by the owner. How the tiles are drawn (an overlay set with edges and corners, winter copies of props) is still being settled. | The procedural look did not read as hand-drawn pixel art. |

## 2026-12-07 · Art style and the snow shader

| Topic | Owner's answer | What it means | Why |
|---|---|---|---|
| Base art style | "Yes" (to Claude's proposal) | Kenney **Tiny City + Tiny Town** set the style: 16 px, dark plum outline, their 46-colour palette (`Assets/Art/Palette/Palette.png`). Everything we draw uses only that palette. Roguelike Modern City (a different style) is not mixed in. | Owner: "make sure the images that we are creating fits the style of the [Kenney] assets". Tiny City is modern and comes with matching people. |
| Snow look | "I think adding a shader for this will give us the best results" — then "Yes" | Snow is drawn by one shader, `Snow-Den/Pixel Snow`, over any Kenney art: from a snow map (one pixel per tile, written from the snow grid) for the ground, or a flat amount plus top caps for props. This replaces the four snow-depth overlay tiles in the plan. Like the moss-near-water idea, a mask decides where snow may settle. | Owner's idea; it fills the one art gap no pack covered and lets shovelled snow thin out smoothly. |
| Shader rules (Claude's call) | Whole world pixels only, palette colours only, no smooth blending; every look value is a material setting | Keeps the shader's output looking like hand-drawn pixel art. | A smooth filter over pixel art breaks the style. |

## 2026-12-07 · First packs

| Topic | Owner's answer | What it means | Why |
|---|---|---|---|
| City Pack - Top Down - Pixel Art | Added to the owner's Asset Store library: "download and use it" | Claude imports it into `Assets/ThirdParty/` (overrides "packs no" for this pack). It downloads through the editor's Package Manager, so it waits for the editor to be open. | Owner's instruction. |
| Kenney packs | Downloaded by the owner: "move them into our main assets folder and then import them to the project" | The 20 Kenney zips from 2026-12-07 moved into the shared library (`Assets/Sprites/Kenney`, `Assets/UI/Kenney`) and unzipped into `Assets/ThirdParty/Kenney/<Pack>/`. All CC0. | Owner's instruction. |
| Paid packs | "I'm not ready to invest yet money in the game. So try to recreate [them] … that I will know that it's try" | No paid packs for now. Claude draws original trial art in their spirit in `Assets/Art/Trial/` (Winter Town → `WinterTown/`, Ice/Snow FX → `SnowFX/`, NPC Pack → `Characters/`), never copying them, and lists each as a swap in `TODO.md`. | No spending yet; the game can be built and tested now. |

## 2026-12-07 · Plan approved, milestone 0 started

| Topic | Owner's answer / call | What it means | Why |
|---|---|---|---|
| Plan | "Start implementing the plan" | The updated `docs/PLAN.md` and Claude's calls below are approved; milestone 0 starts. | |
| Editor version (Claude's call) | Unity 6000.4.0f1 | The project uses the Unity 6 editor already installed on the owner's PC instead of downloading a 6.3 LTS editor. Move to the next LTS when one is installed. | Unity 6 is what the guidelines require; installing another editor costs gigabytes and time for no gain at this stage. |
| Project location (Claude's call) | Created by the Unity CLI in a scratch folder, then moved into the repo | The CLI refuses an existing folder; the move keeps the repo's history and docs. | |

## 2026-12-07 · Planning against the Unity guidelines

The plan says the team's Unity guidelines win on Unity matters. These are the owner's answers where the plan and the
guidelines disagreed, plus project setup.

| Topic | Owner's answer | What it means | Why |
|---|---|---|---|
| Repo | "Everything should be in one place, including the plan, copy it. The repo is https://github.com/amitk2007/Snow-Den" | This repo is the one home for the plan, the decisions and the game. `docs/PLAN.md` is a copy of the planning doc; the doc is no longer the source of truth. | One place to look, for the owner and every session. |
| Maps | One-off importer | Claude draws each district as PNG layers; a temporary importer turns them into Unity Tilemaps (ground, snow depth, objects) once. After the owner approves the result, the importer is deleted and the tilemaps are hand-owned. | Keeps the speed of text-made maps while following guidelines `03` (no rebuilders; generators are temporary). |
| Autonomy | Full autonomy | Claude creates and changes anything in the project without asking per write. Claude still stops for the plan's list: money, accounts, anything public, scope. | Owner's choice: keep the work moving. Replaces `01` › Ask first for this game. |
| Imports | Registry yes, packs no | Claude adds Unity registry packages (Input System, 2D Pixel Perfect, Test Framework) and Steamworks.NET by git URL. The owner gets and imports Asset Store and downloaded art and sound packs. | Packs use the owner's account and licences. |
| Art | "Pack first any size up to 32x32" | Search ready packs first and write `docs/asset-intake-checklist.md`; the owner picks. Tile and character size follow the chosen pack, up to 32 x 32. The plan's 16 x 16 tiles, 16 x 24 characters and 320 x 180 camera change to fit. AI art only fills gaps. | Guidelines `02`/`03`: a game planned around packs that exist gets built. |
| Controls | Follow guidelines | Keyboard and mouse only, with key rebinding saved as overrides, and on-screen hints showing the current key. Gamepad support and the Steam Deck check move to an after-launch list. | Guidelines `12`; gamepad was already on the plan's cut list. |
| Project | Claude creates it | Claude creates a Unity 6 project with the Universal 2D (URP) template in this folder and adds the Pipeline package; the owner opens it once so the MCP connects. | Guidelines `10` step 1. |
| Plan home | Repo is master | Superseded by the Repo answer above: the repo is the only home. | |

### Claude's calls in the updated plan (approved with the plan)

| Topic | Call | Why |
|---|---|---|
| Decision log | Choices go in this file, not `docs/CHANGELOG.md`; session notes go in `docs/STATUS.md` and `TODO.md` | Guidelines `01` › The docs every project has |
| Scenes | Boot, MainMenu, Game, and one additive scene per district, all hand-owned; no bootstrap script builds them | Guidelines `03`/`04`; a district made by the importer lands as its own scene |
| Importer lifetime | The map importer lives from milestone 1 to the end of milestone 7, only creates new scenes, then is deleted | It is needed for the test map and all six districts; never overwriting keeps hand edits safe |
| Map PNGs | Kept in `docs/maps/`, outside `Assets/`, for reference only | After import the scene is the source; PNGs inside `Assets/` would look like live data |
| Folders | Guidelines `06` layout directly under `Assets/`, no `SnowDen/` root | Guidelines `06` |
| Steam App ID | Test ID 480 only in the editor; no App ID built into the game; Playtest the same day the app exists | Guidelines `12` › Steam |
| Camera | One camera per computer, no split-screen; pixel camera resolution follows the tile size | The plan's "one camera per local player" read as one per machine; co-op is online |
| UI | uGUI at 1920 x 1080 reference with the PC settings screen | Guidelines `07` and `12` |
| Saves | Temp file then swap, keep a `.bak`, versioned format | A lost save is the worst bug a player can meet |
| Guidelines | Linked from `CLAUDE.md` by path, not copied into this repo | A copy would drift from the shared guidelines repo |
