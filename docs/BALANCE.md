# Balance

Every tunable game-rule number, where it lives and its starting value. Numbers are starting values, tuned by
playtest. Values marked `// TUNE` in code are listed here.

## Rules (`GameConfig`)

| Number | Lives in | Start | Notes |
|---|---|---|---|
| `baseWadeDepth` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 1 | Deepest snow walkable without boots; deeper is a wall |
| `wallTopGap` | `GameConfig` | 0.25 tiles | How early a snow or ice wall stops a player walking down onto it (matches the drawn lift, 4 px) |
| `lootPickupRange` | `GameConfig` | 0.8 tiles | How close a player walks to a valuable to pick it up |
| `bankRange` | `GameConfig` | 1.5 tiles | Reach of the bank and shop spots (E) |
| `boardRange` | `GameConfig` | 1.5 tiles | How close to a driving plow truck a player climbs in as the passenger (E) |
| `boardStepOut` | `GameConfig` | 1 tile | How far a passenger steps out beside the plow truck when getting out |
| `cornerNudge` | `GameConfig` | 0.3 tiles | How far a walk is steered round a snow or ice wall it only grazes (a corner, the wall above a one-tile corridor) instead of stopping |
| `machineRange` | `GameConfig` | 3 tiles | How close to the weather machine a player chooses the ending (E) |
| `sprinklerReach` | `GameConfig` | 2.5 tiles | How close to a sprinkler a player turns it on (E) |
| `snowballAimAngle` | `GameConfig` | 35° | How far from the aim a friend may stand and still be hit by a snowball |
| `botStart` | `GameConfig` | (1.5, -1) tiles | Where the plow bots start, from the van |
| `iceBlockHits` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 6 | Hits to break an ice block (most 7); flamethrower melts it at once |
| `playerWalkSpeed` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 4 | |
| `snowSlowPerDepth` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 0.12 | |
| `iceSlideSpeed` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 6 | |
| `snowballKnockback` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 6 | |
| `strugglePerPress` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 0.35 | |
| `maxDepth` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 4 | |
| `reSnowMax` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 2 | |
| `clearBonusCash` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 100 | |
| `handCapacity` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 1 | |
| `sledCapacity` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 4 | |
| `pickupRange` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 1.5 | |
| `vanRange` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 3 | |
| `gateRange` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 2.5 | |
| `saltMeltSeconds` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 5 | |
| `iceSeconds` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 20 | |
| `sprinklerRadius` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 3 | |
| `heaterSeconds` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 120 | |
| `botCount` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 2 | |
| `botStepSeconds` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 1.5 | |
| `botSpeed` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 2 | |
| `boosterRange` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 8 | |
| `detectorRange` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 3 | |
| `laptopEase` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 0.25 | Van mini-games: easier with the laptop |
| `thawEase` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 0.2 | Easier for a thawed device |
| `failEase` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 0.15 | Easier after each failed try |
| `minEase` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 0.4 | Easiest a mini-game gets (share of normal) |
| `droneSeconds` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 20 | One snow drone flight |
| `droneSpeed` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 3 | Tiles per second |
| `droneStepSeconds` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 0.6 | Seconds per snow layer cleared |
| `droneLeash` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 4 | Tiles from its owner it looks for snow |
| `snowballCooldown` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 1 | |
| `snowballRange` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 8 | |
| `burySeconds` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 2 | |
| `buryImmuneSeconds` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 5 | |
| `popupCooldown` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 30 | |
| `ringtoneCooldown` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 30 | |
| `ringtoneSeconds` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 2 | |
| `scrambleCooldown` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 60 | |
| `scrambleSeconds` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 5 | |
| `stateSendRate` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 10 | |
| `positionSendRate` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 15 | |
| `snowBatchCap` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 256 | |
| `gridCheckSeconds` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 3 | Snow checksum from the host; a client that differs gets the whole grid again |
| `localPort` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 7777 | |

## Tools (`Assets/Data/Tools/`)

| Tool | Price | Currency | Depth per hit | Cooldown (s) | Shape and extras |
|---|---|---|---|---|---|
| Bare hands | 0 | cash | 1 | 0.9 | 1 tile |
| Dustpan | 0 | cash | 1 | 0.45 | 1 tile |
| Shovel | 120 | cash | 2 | 0.45 | 1 tile |
| Sled | 240 | cash | 0 | 0.5 | carries 4 |
| Snowblower | 800 | cash | 2 | 0.2 | 3 wide, throws 4 |
| Salt spreader | 1100 | cash | 0 | 0.5 | 3 wide, salts |
| Plow truck | 3000 | cash | 4 | 0.12 | 3 wide, pushes 3, speed x1.6 |
| Flamethrower | 4000 | cash | 4 | 0.25 | cone, reach 3 |
| Cracked phone | 0 | data | 0 | 0 | 1 cracking slot |
| Laptop | 40 | data | 0 | 0 | 3 cracking slots; mini-games easier |
| Metal detector | 70 | data | 0 | 0 | range in config |
| Drone | 250 | data | 0 | 30 | snow drone; flight in config |
| Signal booster | 350 | data | 0 | 2 | range in config |
| Street heaters hack | 900 | data | 0 | 0 | heaterSeconds |
| Plow bots hack | 1200 | data | 0 | 0 | botCount |
| Sprinkler hack | 600 | data | 0 | 0 | sprinklerRadius |
| Tall Boots | 300 | cash | 0 | 0 | wade depth 2 |
| Snowshoes | 1400 | cash | 0 | 0 | wade depth 3 |

## Valuables (`Assets/Data/Loot/`)

| Valuable | Value | Placement weight |
|---|---|---|
| Coin | 3 | 50 |
| Banknote | 10 | 30 |
| Wallet | 40 | 14 |
| Gold ring | 120 | 6 |

Placed by the temporary importer (`MapImporter.PlaceLoot`): 70 per district plus 12 per later district (Suburb 70 =
$916 … Data Center 130 = $2,493; about $9,700 in all), at least two tiles apart, only on snowy tiles; the first four
(coin, coin, banknote, coin) at the edge of the start pad. Cash in the whole game: valuables ~$9,700 + devices $1,820 + clear bonuses $600; all cash tools cost
$10,960.

## Van mini-games (`Assets/Data/Config/MinigameConfig.asset`)

Difficulty = device `crackFactor` x ease (laptop, thaw, failed tries; never below `minEase`). Counts scale with
difficulty inside their limits. Clean play at difficulty 1 takes about 20-30 s; a first try with mistakes 30-60 s.

| Game | Field | Value | What |
|---|---|---|---|
| Arrows (Phone) | `Rows` | 5 | Rows of arrows to type |
| | `Length` / `MinLength` / `MaxLength` | 5 / 3 / 9 | Arrows per row at difficulty 1, and limits |
| | `Seconds` | 50 | Time bar |
| Catch (Smart fridge) | `Catches` / `MinCatches` / `MaxCatches` | 14 / 5 / 24 | Food to catch at difficulty 1, and limits |
| | `MaxBadCatches` | 3 | Snowballs caught before the try is lost |
| | `FallSpeed` / `SpeedPerDifficulty` | 0.35 / 0.25 | Board heights per second, extra per difficulty step |
| | `SpawnSeconds` | 0.8 | Time between falling things |
| | `SnowballShare` | 0.2 | Share of falling things that are snowballs |
| | `BasketSpeed` / `BasketHalfWidth` / `BasketY` | 1.3 / 0.09 / 0.1 | Basket speed with keys, catch width, height |
| | `Seconds` | 50 | Time bar |
| Plug (USB stick) | `Plugs` / `MinPlugs` / `MaxPlugs` | 5 / 2 / 8 | Plugs to push in at difficulty 1, and limits |
| | `Speed` / `SpeedPerDifficulty` | 0.8 / 0.3 | Board widths per second, extra per difficulty step |
| | `Window` | 0.08 | How close counts as lined up |
| | `MissLockout` | 0.3 | Seconds a press is ignored after a miss |
| | `Seconds` | 45 | Time bar |
| Find the X (Tablet) | `Rounds` / `MinRounds` / `MaxRounds` | 5 / 2 / 7 | Screens to clear at difficulty 1, and limits |
| | `StartGrid` / `GridStep` | 5 / 1 | Cells per side on the first screen, more per screen |
| | `Symbols` | 4 | Other symbols mixed in |
| | `MaxMistakes` | 3 | Wrong clicks before the try is lost |
| | `Seconds` | 50 | Time bar |
| Flap (Game controller) | `Gaps` / `MinGaps` / `MaxGaps` | 14 / 5 / 20 | Gaps to pass at difficulty 1, and limits |
| | `Gravity` / `FlapSpeed` | 2.2 / 0.9 | Fall and flap speed (board heights) |
| | `GapSize` / `ColumnSpacing` / `ColumnHalfWidth` | 0.32 / 0.5 / 0.04 | Gap height, space between columns, column width |
| | `ScrollSpeed` | 0.35 | Board widths per second |
| | `FlakeX` / `FlakeRadius` | 0.25 / 0.03 | Where the flake flies and how big it is |
| | `Seconds` | 50 | Time bar |
| Simon (Snowman) | `StartLength` | 3 | Lights in the first sequence |
| | `TargetLength` / `MinTarget` / `MaxTarget` | 7 / 4 / 9 | Longest sequence at difficulty 1, and limits |
| | `FlashSeconds` / `GapSeconds` / `PauseSeconds` | 0.45 / 0.15 / 0.6 | Light on, light off, wait before each show |
| | `Seconds` | 75 | Time bar |
| Rhythm (Smart watch) | `Notes` / `MinNotes` / `MaxNotes` | 40 / 12 / 60 | Notes at difficulty 1, and limits |
| | `NoteGap` / `MinNoteGap` | 0.6 / 0.35 | Seconds between notes at difficulty 1 (shorter when harder), and the floor |
| | `FallSeconds` | 1.6 | Seconds from the top to the line |
| | `HitWindow` | 0.12 | Seconds either side of the line that count |
| | `MaxMisses` | 5 | Misses before the try is lost |
| | `Seconds` | 50 | Time bar |
| Spin lock (Hard drive) | `Rings` / `MinRings` / `MaxRings` | 5 / 2 / 7 | Rings at difficulty 1, and limits |
| | `Speed` / `SpeedPerDifficulty` / `SpeedPerRing` | 140 / 0.3 / 0.1 | Degrees per second, extra per difficulty step, extra per outer ring |
| | `Window` | 14 | Degrees from the top that count |
| | `MissSpeedUp` / `MaxSpeed` | 1.15 / 400 | A miss makes the ring this much faster, up to this |
| | `Seconds` | 45 | Time bar |
| Typing (Laptop) | `Words` / `MinWords` / `MaxWords` | 10 / 3 / 14 | Words at difficulty 1, and limits |
| | `WordList` | 30 words | Winter and tech words, 4-6 letters |
| | `Seconds` | 45 | Time bar |
| Cables (Server blade) | `Boards` / `MinBoards` / `MaxBoards` | 3 / 1 / 5 | Boards to wire at difficulty 1, and limits |
| | `Cables` | 4 | Plugs per board (colours in `MinigameArt.cableColours`, 6) |
| | `MaxMistakes` | 3 | Wrong sockets before the try is lost |
| | `Seconds` | 50 | Time bar |
| Maze (Robot vacuum) | `Runs` / `MinRuns` / `MaxRuns` | 2 / 1 / 3 | Rooms to clean at difficulty 1, and limits |
| | `Layouts` | 5 mazes, 9 x 7 | Hand-made, `#` wall, `.` dust, `S` start |
| | `Seconds` | 55 | Time bar |
| Window (`MinigameWindow` on UiRoot) | `retryPause` | 1 | Seconds of "Try again" before a new try |

## Devices (`Assets/Data/Devices/`)

| Device | Cash | Data | Mini-game toughness (`crackFactor`) |
|---|---|---|---|
| Phone | 30 | 3 | 1 |
| USB stick | 6 | 8 | 0.8 |
| Laptop | 25 | 15 | 1.2 |
| Tablet | 30 | 6 | 1 |
| Smart watch | 20 | 5 | 0.8 |
| Game controller | 35 | 3 | 0.8 |
| Hard drive | 20 | 35 | 1.5 |
| Server blade | 60 | 80 | 2 |
| Smart fridge | 120 | 6 | 1.5 |
| Robot vacuum | 90 | 8 | 1.2 |
| Snowman with a webcam | 80 | 12 | 1 |

## Districts (`Assets/Data/Districts/`)

| District | Size | Keys needed | Devices |
|---|---|---|---|
| Suburb | 48x48 | 2 | 8 |
| Main Street | 64x48 | 3 | 8 |
| School | 64x64 | 3 | 8 |
| Office Park | 72x64 | 4 | 8 |
| Industrial Yard | 80x64 | 4 | 8 |
| Data Center | 64x64 | 1 | 8 |

Starting snow depth per tile comes from `docs/maps/<District>/snow.png` (2-4, streets one deeper).
