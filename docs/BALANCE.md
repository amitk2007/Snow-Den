# Balance

Every tunable game-rule number, where it lives and its starting value. Numbers are starting values, tuned by
playtest. Values marked `// TUNE` in code are listed here.

## Rules (`GameConfig`)

| Number | Lives in | Start | Notes |
|---|---|---|---|
| `baseWadeDepth` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 1 | Deepest snow walkable without boots; deeper is a wall |
| `wallTopGap` | `GameConfig` | 0.25 tiles | How early a snow or ice wall stops a player walking down onto it (matches the drawn lift, 4 px) |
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
| `droneRange` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 10 | |
| `detectorRange` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 3 | |
| `droneMarkSeconds` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 12 | |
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
| `localPort` | `GameConfig` (`Assets/Data/Config/GameConfig.asset`) | 7777 | |

## Tools (`Assets/Data/Tools/`)

| Tool | Price | Currency | Depth per hit | Cooldown (s) | Shape and extras |
|---|---|---|---|---|---|
| Bare hands | 0 | cash | 1 | 0.9 | 1 tile |
| Dustpan | 0 | cash | 1 | 0.45 | 1 tile |
| Shovel | 60 | cash | 2 | 0.45 | 1 tile |
| Sled | 120 | cash | 0 | 0.5 | carries 4 |
| Snowblower | 400 | cash | 2 | 0.2 | 3 wide, throws 4 |
| Salt spreader | 550 | cash | 0 | 0.5 | 3 wide, salts |
| Plow truck | 1500 | cash | 4 | 0.12 | 3 wide, pushes 3, speed x1.6 |
| Flamethrower | 2000 | cash | 4 | 0.25 | cone, reach 3 |
| Cracked phone | 0 | data | 0 | 0 | 1 slot, 20 s |
| Laptop | 40 | data | 0 | 0 | 3 slots, 8 s |
| Metal detector | 70 | data | 0 | 0 | range in config |
| Drone | 250 | data | 0 | 30 | range in config |
| Signal booster | 350 | data | 0 | 2 | range in config |
| Street heaters hack | 900 | data | 0 | 0 | heaterSeconds |
| Plow bots hack | 1200 | data | 0 | 0 | botCount |
| Sprinkler hack | 600 | data | 0 | 0 | sprinklerRadius |
| Tall Boots | 150 | cash | 0 | 0 | wade depth 2 |
| Snowshoes | 700 | cash | 0 | 0 | wade depth 3 |

## Devices (`Assets/Data/Devices/`)

| Device | Cash | Data | Crack time factor |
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
