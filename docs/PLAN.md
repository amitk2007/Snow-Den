# Snow-Den — Build Plan

This file is the single source of truth for building Snow-Den. It lives in the game's repo
(https://github.com/amitk2007/Snow-Den) next to the code; the planning doc it started from is no longer kept up to
date. Owner decisions, with their words and reasons, are in `docs/DECISIONS.md`.

## Overview

Snow-Den is a 4-6 hour, low-price, 1-4 player co-op job simulator for Steam. A crew of cheap snow shovelers clears a buried town, finds frozen devices under the snow, and cracks them for data that unlocks better tools and new districts.

**Pillars**

- **Satisfying cleanup:** every swing visibly lowers the snow, and a cleared street stays cleared.
- **Power growth:** the crew starts with a dustpan and ends by commanding the town's own machines.
- **Discovery:** every district hides devices, readable files and one password to the next district.
- **Chaos with friends:** players can prank each other, but never destroy progress.

**Look:** pixel art, top-down 2.5D with Y-sorting, in the style of Pokemon and Core Keeper.

## How we work

1. **Rules, in order of who wins:** the team's Unity guidelines
   (`C:\Users\Kalan\Desktop\New folder (2)\_UnityGameMakingGuidlines\`), except where `docs/DECISIONS.md` records a
   Snow-Den exception; then `docs/DECISIONS.md`; then the Decisions log below; then the rest of this plan; then the
   defaults under "Working without stopping".
2. **One milestone at a time,** in the order given in Milestones. A milestone starts only when the previous one passes
   its "Done when" check.
3. **Claude works with full autonomy** inside the project: it writes code, data, scenes, prefabs and settings without
   asking per change. It stops only for the list under "Stop and ask only for these".
4. **Unity work goes through the Unity MCP.** Every session starts with the editor status; Claude looks and checks in
   the live editor rather than reading scene files.
5. **One task per commit**, with the task id in the message (`M1.3 Snow depth tiles`), pushed to GitHub.
6. **Checks after each task:** the code compiles, EditMode tests pass, the console is clean, no required reference is
   empty, and in Play Mode every changed button, tool and effect is used once.
7. **Numbers are starting values.** Game-rule numbers live in the config asset and the per-item data assets, and are
   tuned by playtest (`docs/BALANCE.md`).

## Scope and non-goals

The game is one hand-built town of six districts, finished in four to six hours by one or two players playing efficiently and faster by larger crews, playable solo or with up to four players in co-op.

**In scope**

- Co-op only, 1-4 players, one shared bank for cash and data; cash a player picks up stays in their pocket until they bank it (owner, 2026-12-08).
- Six districts, each a single tile map of roughly 96 x 96 tiles.
- Four tiers of snow tools and four tiers of tech tools.
- About 90 device finds with readable joke files, and one ending.
- Pranks between players, limited to slapstick and small setbacks.
- Host save file, so a crew can stop and continue later.
- Keyboard and mouse, with key rebinding and a PC settings screen.

**Out of scope (do not build)**

- Traffic, cars with AI, traffic lights, or any road simulation.
- Competitive mode, stealing money, or wallets that can never be shared (pockets are always bankable).
- Anything shared with the other snow game: no shared code, assets, world or accounts.
- Procedural maps, falling-snow simulation that refills cleared areas, NPC schedules.
- Voice chat, dedicated servers, matchmaking with strangers.
- Gamepad support and split-screen (gamepad is on the after-launch list).
- Real hacking puzzles. Cracking a device is a timer, not a minigame, in the first version.

## Reference games

Snow-Den belongs to the short incremental job-simulator genre: start out doing one job badly, earn money, buy upgrades, and finish the job fast and clean.

| Reference | What Snow-Den takes from it |
| --- | --- |
| [A Game About Digging A Hole](https://nodal.gg/game/a-game-about-digging-a-hole-3244220) | The core model: one job, sell what you find, upgrade tools, a mystery at the bottom. Median playtime is about 2.4 hours, which shows players accept a short, cheap game |
| Leaf It Alone | Cleaning an area as the whole goal; tool upgrades that change how clearing feels |
| The moon-cleaning game | Cleanup as the main satisfaction; a big surface that visibly changes |
| The needle-in-a-haystack game | Searching through a mass of material for small valuable finds, like devices under snow |
| Librarian | Sorting and returning items to the right place as a job loop |
| [Digseum](https://nodal.gg/game/digseum-3361470) | Finds that are collectible and readable, not just currency |
| [Tidy Up Ltd.](https://outof.games/games/tidy-up-ltd/) | A co-op cleaning job sim over Steam for 1-8 players; proof that co-op cleanup sells |
| "How to fish" style party games | Silly ways to mess with friends that cause laughs, not loss |
| Pokemon and Core Keeper | The look: top-down pixel art with Y-sorted depth (2.5D) |

**The genre in one line:** the player must feel weak at the start and strong at the end, and every upgrade must be felt within seconds.

**Crowded themes to avoid copying:** digging, drilling, mining, fishing and garbage collecting already have many short incremental games on Steam ([examples](https://www.wasdland.com/game/big-dig-4304900/similar-games/)).

## Decisions log

The game-design answers from planning. Answers about how the game is built (Unity guidelines, tools, workflow) are
in `docs/DECISIONS.md`.

| Topic | Question | Answer |
| --- | --- | --- |
| Genre | What kind of game? | A pixel-art 2.5D job simulator in the style of A Game About Digging A Hole: do a job badly, then buy upgrades and tools to do it faster and cleaner |
| Length | How long from start to credits? | 4 to 6 hours for one or two players playing efficiently. Larger crews finish faster |
| Price | Price level? | Low price. Exact price is still open |
| Multiplayer | How do players relate to each other? | Co-op only, with ways to mess with friends. No competitive mode, no separate wallets |
| Networking | Which networking? | Steam networking, because the game ships on Steam |
| Engine | Which engine and rules? | Unity, following the team's own Unity guidelines, which override this plan on Unity matters |
| Trolling | How far can pranks go? | Harmless slapstick plus minor setbacks. No real sabotage |
| Feel | What should players feel? | All four: satisfying cleanup, power growth, discovery, chaos with friends |
| Theme | Which job? | Clearing snow from a buried town, mixed with technology: under the snow are devices holding data that unlocks new things |
| Name | What is it called? | Snow-Den |
| Story | What is the mystery? | The files reveal a weather machine in the Data Center caused the blizzard |
| Core loop | Keep the proposed loop? | Yes: clear, find, carry, crack, spend, unlock |
| Tiers | Keep the proposed tool tiers? | Yes: snow tools for cash, tech tools for data, merging in the late tier |
| Traffic | Hack traffic lights or cars? | No. Anything traffic-related is too much work for a small indie game |
| Other snow game | Share anything with the other snow game? | No code, assets or world are shared. The two may share promotion because both are about snow. Combining them may come later, not now |
| Lost Luggage | Include the airport luggage idea? | No. It is a separate future game and stays out of Snow-Den |

## Working without stopping

When this plan does not answer a question, Claude picks the default below, writes the choice in `docs/DECISIONS.md`
marked as Claude's call, and keeps going.

**Defaults for open choices**

- Decide by the reference games first, then by Unity best practice.
- Pick the simpler option that keeps the game playable today. A small feature that works beats a big one half done.
- If a choice changes how a feature feels to play, pick the option that gives clearer, faster feedback to the player.
- If a number is missing, add it as a field on the config or data asset with a sensible starting value and a `// TUNE`
  comment, and list it in `docs/BALANCE.md`.
- If art or sound is missing, check `docs/asset-intake-checklist.md` first. If nothing there covers it, use a
  placeholder (primitive sprite or a short beep) inside the thing's own prefab, so the real asset later replaces only
  the prefab's content, and list the swap in `TODO.md`.
- If a feature would need more than one milestone's worth of work and is not in this plan, skip it and list it under
  "Ideas" in `TODO.md`.
- If two players could act on the same thing at once, the host processes requests in arrival order and the second request fails quietly.
- If something could feel unfair to a friend, make it shorter or weaker. Pranks are for laughs.
- Text in the game (file contents, shop names, jokes) is original, light and avoids real people, real companies and real events.
- A harmless bug players could enjoy: ask the owner once; if it is fine, mark it in `docs/DECISIONS.md` and leave it.

**Stop and ask only for these**

- Anything that spends money, or creates or changes accounts (Steam, stores, services).
- Changing the Steam app ID, store page, or anything public. The owner presses every publish and release button.
- Importing Asset Store or downloaded art and sound packs: the owner gets and imports them.
- Deleting work that is already committed, or rewriting a finished milestone.
- Changing something the owner set by hand in the editor.
- Adding anything on the out-of-scope list, or changing a Decisions log answer.
- A milestone 4 fun check that fails: report what feels wrong and wait.
- Opening a new window on the owner's PC (a build, a standalone player): only when the owner says it is a good time.

**End of each session:** update `docs/STATUS.md` (what was built, what is next), `TODO.md` (checks only a person can
do) and `docs/DECISIONS.md` (calls made under these defaults).

## Tech stack

The game is built in Unity 6 with the 2D URP renderer and peer-to-peer networking over Steam, where one player hosts and no paid servers are needed.

| Area | Choice | Notes |
| --- | --- | --- |
| Engine | Unity 6 LTS, Universal 2D (URP) template | Connected to the Unity CLI and MCP (Pipeline package) |
| Packages | Input System, 2D Pixel Perfect, 2D Tilemap Extras, Test Framework, Steamworks.NET (git URL) | Claude adds these; art and sound packs are imported by the owner |
| Tiles | Unity Tilemap; 16 x 16 px Kenney Tiny City + Tiny Town, which set the art style and palette | Characters follow the same style |
| Snow look | `Snow-Den/Snow Layer` shader: each depth a raised layer with rounded edges and a shaded face, drawn from a snow map written from `SnowGrid`; art in `Assets/Art/Snow/` | Only ground-tile snow is game state; prop snow is visual (Pixel Snow caps) |
| Camera | Pixel Perfect Camera with integer scaling; one camera per computer | Reference resolution follows the tile size: 320 x 180 for 16 px tiles, 640 x 360 for 32 px tiles |
| Depth | Y-sorting on a single sorting layer | Gives the 2.5D look without 3D |
| UI | uGUI, Canvas Scaler Scale With Screen Size, reference 1920 x 1080, match 0.5 | Checked at 1280 x 720, 1920 x 1080, 2560 x 1440, 1920 x 1200 and 3440 x 1440 |
| Networking | Steam Networking Sockets through Steamworks.NET | Host-authoritative; Steam relay carries the traffic; no third-party netcode framework |
| Steam | Steam lobbies and friend invites | Test app ID 480 only in the editor; no App ID built into the game; Steam code switched off by a define in non-Steam builds |
| Local testing | A local transport behind the same interface as the Steam transport | Lets two editor instances connect on one computer without Steam |
| Input | Unity Input System, keyboard and mouse only | One `.inputactions` asset (Player and UI maps), used through a runtime copy; rebinds saved as overrides; key hints show the current binding |
| Data | One `GameConfig` ScriptableObject for game-rule numbers; one ScriptableObject asset per tool, device type, district and file | A new tool or device is a new asset, not a code change |
| Maps | District layouts drawn as PNG layers, turned into Tilemaps once by a temporary importer | After the owner approves a district, its Tilemaps are edited by hand; see "Map workflow" |
| Saves | One JSON file on the host, with a version number | Written at the van and on quit; written to a temp file then swapped in, keeping a `.bak` |
| Display settings | Resolution, window mode (default borderless fullscreen at desktop resolution), V-Sync or frame cap, quality, volumes | Saved and applied at start; Esc opens pause and closes the top dialog; alt-tab releases the cursor |

## Core loop and systems

The loop is: clear snow, find devices, carry them to the van, crack them for cash and data, spend both, open the next district.

1. **Clear snow.** Each tile has a snow depth from 0 to 4. A tool lowers the depth of the tiles it hits. Depth 0 is cleared ground.
2. **Find devices.** A device is hidden under a tile and appears when that tile reaches depth 0.
3. **Carry to the van.** A player carries one device by hand. The van is the crew's base at the edge of each district.
4. **Crack.** A device placed in the van's cracking slot thaws and decrypts on a timer, then pays out cash and data to the shared wallet.
5. **Spend.** The van shop sells snow tools for cash and tech tools for data.
6. **Unlock.** Key devices hold password fragments. Collecting all fragments in a district opens the gate to the next one.

**Systems to build**

| System | What it does | Key rules |
| --- | --- | --- |
| SnowGrid | Holds one byte of depth per tile for the active district | Pure C# in `Core`; only the host changes it; clients send requests. Only ground tiles have snow that counts; snow on props (trees, roofs, cars) is visual only and never in the grid. Its starting depths are read from the district's snow Tilemap |
| Tool use | Turns a player action into a list of affected tiles and a depth change | Shape, power, cooldown and stamina cost come from the tool's data asset |
| Snow displacement | Hand tools remove snow; blowers and plows move it to landing tiles | A landing tile gains depth, capped at 4 |
| Snow view | Shows each tile's depth on the snow Tilemap | Swaps tiles at runtime from the SnowGrid; the tiles themselves are hand-made assets |
| Devices | Buried pickups with a type, value and optional file text | Cannot be destroyed or lost; a dropped device stays where it falls. Spawn points are placed in the district scene |
| Carrying | One device in hands; the sled holds four | A carrying player cannot use a two-handed tool |
| Van | Cracking slots, shop, save point | Slots and crack speed improve with tech tools |
| Wallet | Shared cash and data | Host-owned, shown on every player's HUD |
| Gates | Password fragments per district | The gate opens for everyone at once |
| Files | Short readable text found on devices | One data asset per file, shown exactly as written in a simple reader panel |
| Progress | Percentage of each district cleared | Shown on the HUD; 100% gives a cash bonus |

**Tool data fields:** id, name, tier, price, currency, shape (single, line, cone, wide), reach in tiles, depth removed per hit, cooldown, whether it moves snow, throw distance, two-handed flag, sprite and sound references.

**Device data fields:** id, name, cash value, data value, crack time, whether it is a key device, file, sprite.

**Solo play:** every tool, carry and gate must work with one player. Nothing may require two players at once.

## Upgrade tiers

Snow tools cost cash and tech tools cost data, and the two trees merge in the last tier, where the best snow tools are town machines the crew has hacked.

**Snow tools (bought with cash)**

| Tier | Tool | Effect | Starting price |
| --- | --- | --- | --- |
| Start | Bare hands | 1 tile, removes 1 depth, slow | Free |
| Start | Dustpan | 1 tile, removes 1 depth, twice as fast as hands | Free |
| Early | Shovel | 1 tile, removes 2 depth | 60 cash |
| Early | Sled | Carries four devices; can be ridden and pushed | 120 cash |
| Mid | Snowblower | Clears a 3-tile-wide strip while walking; throws snow 4 tiles ahead | 400 cash |
| Mid | Salt spreader | Salted tiles melt 1 depth every 5 seconds until clear | 550 cash |
| Late | Plow truck | Drivable by one player, clears 3 tiles wide, pushes snow forward | 1,500 cash |
| Late | Flamethrower | Cone of 5 tiles, clears to depth 0 at once; thaws devices where they lie | 2,000 cash |

**Tech tools (bought with data)**

| Tier | Tool | Effect | Starting price |
| --- | --- | --- | --- |
| Start | Cracked phone | One cracking slot, 20 seconds per device | Free |
| Early | Laptop | Three cracking slots, 8 seconds per device | 40 data |
| Early | Metal detector | Beeps faster as the player nears a buried device, range 3 tiles | 70 data |
| Mid | Drone | Marks all devices within 10 tiles on the minimap, 30-second cooldown | 250 data |
| Mid | Signal booster | A placed antenna; devices within 8 tiles of it crack without being carried to the van | 350 data |
| Late | Street heaters hack | Turns on heaters that melt a district's main streets over two minutes | 900 data |
| Late | Plow bots hack | Two small bots that slowly clear tiles on their own | 1,200 data |
| Late | Sprinkler hack | Sprinklers the crew can trigger; used for the ice prank and to wash a street clear | 600 data |

**Pacing target:** early tier by minute 20, mid tier by minute 90, late tier by minute 200, credits between hour 4 and hour 6. Prices are tuned until one or two players playing efficiently hit these marks; larger crews finish sooner, which is intended.

**Rule for every upgrade:** the player must feel the difference within five seconds of buying it.

## World and discovery

The town is six districts played in a fixed order, each locked behind a password assembled from fragments found in the district before it.

| Order | District | New element | Key devices to find | Gate to the next | Target time, 1-2 players |
| --- | --- | --- | --- | --- | --- |
| 1 | Suburb | Teaches clearing, carrying, cracking | 2 | Password to the Main Street barrier | 30 min |
| 2 | Main Street | Shops to dig out; deep snow drifts of depth 4 | 3 | School gate code | 45 min |
| 3 | School | Indoor rooms reached by clearing doorways; a sports field as one huge open area | 3 | Office Park key card code | 45 min |
| 4 | Office Park | Sprinklers and street heaters; rooftops reached by clearing stairwells | 4 | Industrial Yard gate login | 60 min |
| 5 | Industrial Yard | Plow truck garage and plow bots; snow packed between container stacks | 4 | Data Center admin login | 60 min |
| 6 | Data Center | Server racks as the richest devices; the weather machine | 1 | Ending | 60 min |

**Devices by type**

| Device | Where | Pays mostly |
| --- | --- | --- |
| Phone | Everywhere | Cash |
| USB stick | Suburb, Main Street | Data |
| Laptop | Main Street, Office Park | Data |
| Hard drive | Office Park | Data, large |
| Server blade | Data Center | Data, very large |
| Oddities (frozen snowman with a webcam, a smart fridge, a robot vacuum) | One or two per district | Cash bonus and a joke file |

**Readable files:** each device may carry one short text, such as an email, a search history or a note. Files are jokes and world-building, two to four lines each. Key devices carry a password fragment as well. All file text is original and avoids real people and real companies.

**Story:** the files reveal, piece by piece, that the blizzard is not natural. A weather machine in the Data Center has been running since someone left it on.

**Ending:** the crew digs out the weather machine and picks one of two buttons. "Off" melts the town in a short scene. "Aim elsewhere" sends the storm to the next town and shows the crew's van driving after it for the next job. Credits roll after either.

## Pranks between players

Players can annoy each other for a few seconds, but no prank removes cash, data, tools, devices or more than a small patch of cleared snow.

| Prank | Available from | What happens to the target | Limit |
| --- | --- | --- | --- |
| Snowball | Start | Short knockback; a carried device drops at their feet | 1-second cooldown |
| Bury | Snowblower | A player hit by thrown snow is stuck in a snow pile for 2 seconds, or less if they mash a key | Cannot be re-buried for 5 seconds |
| Re-snow | Snowblower, plow | Thrown snow lands on cleared tiles | Adds at most 2 depth; never covers the van area or a gate |
| Sled shove | Sled | A player on a sled can be pushed and slides until they hit something | No damage |
| Ice slide | Sprinkler hack | Wet tiles freeze for 20 seconds; anyone walking on them slides in a straight line | Ice melts on its own |
| Fake pop-up | Laptop | A silly full-screen pop-up covers a friend's view until they click it away | 30-second cooldown per target |
| Ringtone | Laptop | A friend's character plays a loud ringtone and is frozen in an embarrassed pose for 2 seconds | 30-second cooldown per target |
| Scrambled controls | Drone | A friend's movement keys are reversed for 5 seconds | 60-second cooldown per target |

**Hard rules**

- No prank can delete or hide a device, change the wallet, or lock a player out of a tool.
- No player health and no death. The worst state is stuck or sliding for a few seconds.
- The host can turn all pranks off in the lobby settings.

## Networking

One player hosts and owns all game state; the other players send requests and receive results, with Steam's relay carrying the traffic at no server cost.

**Who owns what**

| State | Owner | How clients see it |
| --- | --- | --- |
| Snow grid | Host | Full grid on join, then batches of changed tiles 10 times a second |
| Devices, van, wallet, gates, upgrades | Host | Reliable state messages |
| Player position and animation | The player's own machine | Smoothed on other machines; the host checks speed limits |
| Tool use | Requested by the player, applied by the host | The player's machine plays the swing at once and the snow changes when the host confirms |
| Pranks | Requested by the player, checked and applied by the host | The host enforces cooldowns and limits |

**Transport and messages**

- All traffic uses Steam Networking Sockets through Steamworks.NET. There is no third-party netcode framework.
- A small `ITransport` interface (connect, send reliable, send unreliable, receive, disconnect) has two implementations: `SteamTransport` and `LocalTransport` for testing.
- Messages are small binary structs with a one-byte type ID. The whole game needs about 15 message types.
- State changes (grid, devices, wallet, gates, upgrades, pranks) go on the reliable channel. Player positions go on the unreliable channel 15 times a second.

**Snow grid sync**

- A district of 96 x 96 tiles is 9,216 bytes. It is sent once on join, compressed with run-length encoding.
- Changes are sent as a list of tile index and new depth. A batch is capped at 256 tiles; larger changes are split over several ticks.
- Clients never edit their copy directly. They draw what the host sends.

**Session flow**

1. Main menu: Host game, Join via Steam friend invite, or Continue from save.
2. Hosting creates a friends-only Steam lobby with room for four.
3. Friends join through the Steam overlay invite or the friends list.
4. Players can join mid-game and receive the current grid, wallet and upgrades.
5. If the host leaves, the session ends and the host's save keeps the progress. Host migration is not built.

**Testing without Steam:** the same game code runs over a plain local transport, selected by a setting, so two editor instances can connect on one computer.

## Project structure and conventions

Game rules are plain C# that can be tested without scenes; everything the game shows is a hand-owned asset (scene,
prefab, Tilemap, data asset) that can be opened and tuned in the editor. Folders follow guidelines `06`: by feature,
directly under `Assets/`, no project prefix in names.

```
Assets/
  Scenes/          Boot, MainMenu, Game, and one scene per district (District_Suburb, ...) loaded additively.
  Scripts/
    Core/          Pure C# rules: SnowGrid, tool shapes, economy, gates, save format. No UnityEngine, no network types.
    Boot/          The boot holder (GameBoot) and GameAssets.
    Config/        GameConfig and the per-item data asset types.
    Input/         GameInput, the static wrapper over the runtime copy of the input actions.
    Net/           Transport interface, Steam and local transports, messages, lobby, host "apply" layer.
    Gameplay/      One folder per feature: Player, Tools, Carrying, Van, Devices, Pranks.
    World/         District loading, snow view, Y-sort helpers.
    UI/            Core/, Components/, Menus/<Screen>/, InGame/<Part>/, Shared/ (guidelines 07).
    Consts/        Shared constants.
    Extensions/    Helper extension methods.
    Editor/        Editor tools, including the temporary map importer while it exists.
  Prefabs/         <Feature>/ for gameplay, UI/ (Menus, InGame, Components), FX/ and FX/Particles/.
  Data/            ScriptableObject assets: Config/, Tools/, Devices/, Districts/, Files/.
  Tiles/           Tile assets and palettes: Ground/, Snow/, Objects/.
  Art/  Audio/     Our own sprites and sounds, sorted by use.
  Settings/        Input/ (the .inputactions asset), URP and other settings assets.
  Mocks/           Mockups of each screen before it is built.
  ThirdParty/      Art and sound packs, one folder per publisher and pack; git-ignored, never edited.
  Tests/EditMode/  Tests for Core.
docs/
  PLAN.md  DECISIONS.md  ARCHITECTURE.md  STATUS.md  BALANCE.md  asset-intake-checklist.md  TEMPLATE_CHANGES.md
  maps/            District PNG layers (the importer's input; kept for reference after import).
CLAUDE.md          The Unity MCP rule, a pointer to the guidelines, commands, and Snow-Den's own rules.
TODO.md            Checks only a person can do, ideas, placeholder swaps.
```

**Boot scene:** a boot root holds the game-wide assets (input actions, `GameConfig`, audio library) and hands them to
the systems first thing; it also holds the effects pool prefab and the UI root prefab. Scenes are made and kept by
hand; no script assembles them at runtime.

**Map workflow**

1. Claude draws each district as three PNG layers in `docs/maps/<District>/`, one pixel per tile: `ground.png` (tile
   type by colour), `snow.png` (starting depth by brightness, five steps) and `objects.png` (device spawns, the van,
   gates, sprinklers by colour).
2. A temporary importer, run by hand, creates the district scene from them: a ground Tilemap, a snow Tilemap and
   placed prefabs for spawns, the van and gates. It only creates new scenes and never overwrites an existing one.
3. The owner looks at the result. Once approved, the district is a normal hand-owned scene; later changes are made in
   the editor, not by re-importing.
4. The importer is written in milestone 1 and deleted at the end of milestone 7, in the same commit that keeps the
   last district.

**Rules for Claude (copied into `CLAUDE.md`)**

1. Game rules go in `Core` as plain C# with EditMode tests. `Core` never references Unity or networking.
2. Only the host changes game state. Client code sends a request and waits for the result. In milestones 1-4 every
   state change already goes through one host-style "apply" function.
3. No game-rule number is written in code. Every price, timer, range and cap is a field on `GameConfig` or a data asset.
4. Looks live in prefabs and materials, not in code. Spawned things are prefabs.
5. Scenes, prefabs, Tilemaps and data assets are hand-owned. Nothing builds them on its own; the only generator is the
   temporary map importer.
6. Every feature must work with one player and with four.
7. Do not add systems that this plan lists as out of scope. Ask before adding any new system.

## Milestones

The build runs in ten milestones, each ending in something playable; the first four prove the game is fun solo before any networking is added to gameplay.

| # | Milestone | Build | Done when |
| --- | --- | --- | --- |
| 0 | Project setup | Unity 6 project (Universal 2D) in this repo; Pipeline package; Unity `.gitignore` (also ignoring `Assets/ThirdParty/`) and Git LFS `.gitattributes`; the docs set and `CLAUDE.md`; folders; packages; `.inputactions` with Player and UI maps and its wrapper; `GameConfig`; boot scene; `Core` assembly with one EditMode test; **asset search** written to `docs/asset-intake-checklist.md` | The project opens with the MCP connected, one EditMode test passes, the console is clean, and the owner has picked and imported the art and sound packs (or chosen placeholders) |
| 1 | Snow you can clear | 16 px tiles and a 320 x 180 pixel camera; `SnowGrid` in Core with tests; the temporary map importer; one 32 x 32 test district; player walks with Y-sorting; dustpan and shovel lower snow; the snow view writes `SnowGrid` into the Pixel Snow shader's snow map | A solo player can clear the test map and the cleared percentage reads 100% |
| 2 | The full loop, solo | Buried devices, carrying, van with cracking timer, wallet, shop, tool data assets, HUD | A solo player can find a device, crack it, buy the shovel, and feel faster |
| 3 | All tools | Sled, snowblower with snow displacement, salt spreader, flamethrower, plow truck; laptop, metal detector, drone, signal booster | Every tool in the tier tables works solo on the test map |
| 4 | Fun check | Tune prices on the test map; add swing, crunch and pickup sounds, screen shake, snow particles | 15 minutes on the test map is enjoyable for someone who has not seen the game. If not, fix this before continuing |
| 5 | Networking | Transport interface with Steam and local implementations, message layer, lobby, Steam invite, host-owned grid with delta sync, synced players, devices, van, wallet, upgrades; late join; local-transport test mode | Two machines play milestone 3 together for 20 minutes without the grid or wallet going out of sync |
| 6 | Pranks | Snowball, bury, re-snow caps, sled shove, ice slide, fake pop-up, ringtone, scrambled controls; lobby toggle | Each prank works between two players and every limit in the Pranks table holds |
| 7 | The town | Six district maps through the importer, then the importer deleted; gates and password fragments; late-tier hacks (heaters, plow bots, sprinklers); device files; save and continue | The game can be played from the first tile to the weather machine |
| 8 | Ending and polish | Ending choice and two short scenes, credits, menu, settings screen (display, audio, key rebinding), final art and audio swapped in, checks at every listed resolution | A full run takes four to six hours for one or two players playing efficiently and has no placeholder art |
| 9 | Steam release prep | Real app ID; the Steam Playtest set up the same day the app exists; store page assets; achievements (about 12); four-player soak test | A four-player session of two hours completes on a release build downloaded from Steam |

**Order rule:** milestones 1 to 4 use no networking code in gameplay, but all state changes already go through one host-style "apply" function. This makes milestone 5 a wrapping job, not a rewrite.

**Cut list, in order, if time runs short:** plow bots, salt spreader, scrambled controls, the second ending scene, the signal booster.

**After launch:** gamepad support, Steam Deck check, an optional cracking minigame.

## Art and audio

Art comes from ready packs first. Before anything is drawn or recorded, Claude searches for packs and writes
`docs/asset-intake-checklist.md`; the owner picks and imports them, and the art below is fitted to what was found.

**What we look for in a pack:** top-down pixel art at 32 x 32 px or smaller; a winter or snow set, or one that
recolours well to a cold palette; a licence that allows a commercial game. The look target stays: a limited cold
palette (blues, greys, white) with one warm orange, and teal, reserved for technology so devices and hacked machines
stand out against the snow, and one red for warnings.

**Art list**

| Asset | Amount | Notes |
| --- | --- | --- |
| Ground tiles | About 40 | Road, pavement, grass, building floor, walls, doorways |
| Snow | Drawn by the `Snow-Den/Snow Layer` shader from 16 edge pieces and 4 surface tops (`Assets/Art/Snow/`) | Only ground-tile snow counts for play; depth reads as height. Prop snow is visual only |
| Buildings and props | About 30 | Houses, shops, office blocks, server racks, fences, lamp posts, the van |
| Player character | 4 colour variants | Walk, swing, carry, stuck, slide, embarrassed; four directions; height follows the pack |
| Tools | 8 snow, 8 tech | In-hand sprite and shop icon each |
| Devices | 6 types plus about 6 oddities | Ground sprite and icon each |
| Effects | About 10 | Snow puff, thrown snow arc, melt steam, ice sheen, data sparkle, flame |
| UI | One set | HUD, shop, file reader styled as an old phone screen, pop-up pranks |

**Production:** what no pack covers starts as a placeholder inside its prefab. Anything we draw uses only the Tiny
City / Tiny Town palette (`Assets/Art/Palette/Palette.png`) and their dark outline, so it sits with the packs.

**Audio list**

- Snow: three crunch variations per tool, blower loop, flame loop, melt hiss.
- Devices: dig-up chime, pickup, cracking loop, payout jingle that rises with value.
- Pranks: snowball hit, bury thump, slide whoosh, ringtone, pop-up alert.
- Music: one calm loop per district and one ending track, each under two minutes.

## Risks and open decisions

The largest risk is that clearing snow is not fun on its own, which is why milestone 4 is a stop-or-go check before networking begins.

| Risk | Why it matters | Response |
| --- | --- | --- |
| Clearing feels like a chore | The whole game rests on this one action | Milestone 4 fun check; invest in sound, particles and tool feel before content |
| Writing our own message layer on Steam Networking takes longer than planned | Blocks milestone 5 | Keep the message set small and connect two machines in an empty scene before building gameplay sync |
| Snow grid goes out of sync | Players see different worlds | Host-only edits, capped delta batches, and a checksum sent every few seconds that triggers a full resend on mismatch |
| Pranks become griefing | Friends stop playing | Hard caps in the Pranks table and the lobby toggle |
| Solo play is slow or lonely | Many buyers play alone first | Tune pacing for one or two players; larger crews finishing faster is intended |
| Scope grows | The game is meant to be small | The out-of-scope list and the cut list are binding |
| No pack fits the cold look or the snow overlays | Art becomes the slow part | Pick packs that recolour well; plan the snow overlays as our own art from the start |
| Districts drift from their PNGs after hand edits | Re-importing would wipe hand work | The importer never overwrites; after approval the scene is the source, and the PNGs are kept only for reference |

**Open decisions**

- [ ] Name check: search Steam and trademark listings for "Snow-Den" and close variants before making store assets. The name plays on a real person's surname, so keep that person and real events out of the game's text and marketing. Web search done (no game or mark found; searches fill with "Snowden"); the owner's registry search and choice are open. See `TODO.md`.
- [ ] Price point and whether to publish a free demo of the Suburb district. Suggested: $9.99 with a 10 % launch discount, and a free Suburb demo. See `TODO.md`.
- [x] Whether the plow truck seats a second player as a passenger: yes, one passenger (owner, 2026-12-08).
- [ ] Languages at launch.
- [ ] Which art and sound packs to use (milestone 0, from the asset-intake checklist).
