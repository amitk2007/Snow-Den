# Van mini-games (design)

## Intent

Cracking a device in the van stops being a wait and becomes a short, fun mini-game. Each of the 11 device types has
its own game. The games are simple and quick, in the spirit of the quick hacks in Deep Rock Galactic and the arrow
codes in Helldivers: easy to understand in two seconds, a little tense, funny when you fail.

**Why (owner):** the van wait is dead time; small games make cracking part of the fun with friends. 48 devices in a
run at 30-60 s each gives about 30-45 minutes of mini-games in a 4-6 hour run, which the owner wants.

## Goals

- Every device type opens its own mini-game at the van; winning it cracks the device (cash, data, file, key as now).
- Each game takes 30-60 s for a first-time player, and can be understood without reading text (one short line of
  instructions at most).
- Harder devices (Server Blade, Hard Drive, Smart Fridge) give longer or tougher games; the laptop upgrade and
  thawing a device with the flamethrower make games easier.
- Works with one player and with four: several players can each hack a different device at the same time.

## Non-goals

- No scores, stars, leaderboards or rewards for playing well; win or try again.
- No two players inside the same mini-game.
- No gamepad support (after launch, like the rest of the game).

## Anti-goals (failure even if it works)

- A game that feels like homework: long, repetitive, or needing reading.
- Losing anything on failure. Failing only means "try again".
- A game that copies another game's look, names or characters. The mechanics are common genres; the art is ours.

## Decisions

| Topic | Decision | Who |
|---|---|---|
| Timer | Removed. Mini-games replace it; every device needs its game | Owner |
| Total time | 30-45 minutes of mini-games in a full run is right | Owner |
| Failing | Try again at once, no loss; Esc leaves the game and the device waits in the van | Claude |
| Van slots | The cracker's slots become how many players can hack at the van at once (phone 1, laptop 3) | Claude |
| Laptop | Also makes every game easier ("ease"): more time and fewer steps | Claude |
| Thawed devices | Easier game, same as the laptop's ease (they stack) | Claude |
| Device difficulty | `CrackFactor` (0.8-2) becomes the game's length/toughness factor | Claude |
| Signal booster | Unchanged: loose devices near it go into the van's waiting list without carrying | Claude |
| Who plays | Any player standing at the van presses E: they get the next waiting device. Each device is hacked by one player at a time | Claude |
| Authority | The game runs only on the hacker's computer; when it is won the client asks the host to crack the device, and the host checks the device is that player's | Claude (co-op, cheating is not a concern) |
| Moving | The hacker stands still at the van while the window is open; snowballs and pranks do not close it | Claude |
| Losing | Every game has a time bar; running out loses. Some games also lose after too many mistakes (table below) | Claude |
| Never stuck | Each failed try on the same device makes the next try easier (one more ease step, up to a cap), so a slow typist or a player who finds a game hard always gets through. Nothing cracks by itself | Claude |
| Pranks | A stuck or frozen player cannot start a hack. Scrambled controls also reverse the direction keys inside a game (a fail costs nothing, and it is funny) | Claude |

## The flow

1. A device is in the van's waiting list (deposited, or queued by a booster). The HUD shows "N waiting".
2. A player at the van presses E (after the existing E actions: shop door, bank, gate). If a slot is free and a
   device waits, the host marks the device **Hacking** by that player. The mini-game window opens on that player's
   screen with the device's picture and name.
3. Won: the client sends "cracked"; the host pays out as today (payout jingle, file, key, gate).
4. Lost: the game says "Try again" and restarts with new randomness after a one-second pause.
5. Esc, the player leaving, or the district ending: the device goes back to waiting.
6. Other players see "<name> is hacking the <device>" in the HUD's van line.

## The 11 games

| Device | Game | How it plays | Inspired by (genre) |
|---|---|---|---|
| Phone | Unlock code | A row of 4-8 arrows; type them with WASD/arrow keys. A wrong key resets the row. Three rows | Arrow-code inputs |
| USB stick | Plug it in | A plug slides left and right; press Space when it lines up with the port. Every miss flips the plug upside down (the USB joke). Three plugs | Timing bar |
| Laptop | Type it | Short words appear; type them before the bar runs out. Five words | Typing games |
| Tablet | Find the X | A grid of small symbols; click the single X among them. Bigger grid each round; three rounds | Hidden object |
| Smart watch | Heartbeat | Arrows fall in four lanes; press the matching key in the zone. Up to 5 misses allowed | Dance-arrow rhythm |
| Game controller | Flap | A snowflake falls; Space flaps it up through gaps in icicle columns. Pass 8 gaps | One-button flyer |
| Hard drive | Spin lock | Three spinning rings with a gap each; press Space to stop each ring when its gap is at the top | Lock picking |
| Server blade | Patch cables | Coloured plugs on the left, sockets on the right in another order; click a plug, then its socket. Two boards | Wire matching |
| Smart fridge | Catch the food | Food falls; move the basket (A/D or mouse) to catch 10. Snowballs fall too: catching one loses a catch | Catch game |
| Robot vacuum | Vacuum run | Steer the vacuum (WASD) through a small maze and suck up all dust specks before time runs out | Maze |
| Snowman with a webcam | Simon snowman | Four lights flash a sequence; repeat it by clicking. The sequence grows to 4-7 | Memory game |

Length and toughness per game come from `CrackFactor` × ease, inside limits per game, so every game stays 30-60 s.

**How each game is lost** (besides the time bar running out): Phone, Laptop, USB stick, Hard drive: only the time
bar (mistakes cost time: a reset row, a flipped plug, a ring that speeds up). Tablet: three wrong clicks. Smart
watch: five misses. Game controller: hitting an icicle. Server blade: three wrong sockets. Smart fridge: three
snowballs caught. Robot vacuum: only the time bar. Snowman: one wrong light.

## How it is built

- **Core (plain C#, EditMode tests):** each game is a class with `Step(dt, input)`, a state (Playing, Won, Lost),
  and a seed, in `Assets/Scripts/Core/Minigames/`. Tests per game: perfect input wins, bad input loses, the factor
  changes length. Host gets `StartHack`, `FinishHack`, `CancelHack`; `DeviceState` gets `HackedBy`.
- **Numbers:** a `MinigameConfig` asset (`Assets/Data/Config/`) with one section per game (counts, speeds, time
  limits) plus `laptopEase` and `thawEase`. All listed in `docs/BALANCE.md`. Which game a device uses is a field on
  its device asset.
- **Looks:** a mini-game window prefab under the in-game UI root, and one view prefab per game made of uGUI
  Images. Sprites are our own small pixel art in `Assets/Art/Made/Minigames/` (arrows, plug, basket, food, rings,
  cables, vacuum, snowman lights), plus the existing device sprites; listed in `docs/MADE_ASSETS.md`.
- **Sound:** existing UI click, success and fail sounds; a short "hacked" sting.
- **Input:** existing actions (Move for directions, Use for click, Interact, Esc). Typing for the Laptop game reads
  the keyboard's text input. Hints show the current key binding.
- **Network:** new requests StartHack / FinishHack / CancelHack; `HackedBy` travels in the state; protocol 5.
  Saves store a hacking device as waiting.
- **Old timer:** `TickCracking`, `CrackLeft` and the cracker's `crackSeconds` go away; the HUD's countdown becomes
  "N waiting · <name> hacking <device>".

## Build order

1. Framework (flow, window, Core hooks, network, HUD) plus **Phone** and **Smart fridge** games: a playable slice for
   the owner to feel.
2. USB stick, Tablet, Game controller, Snowman.
3. Smart watch, Hard drive, Laptop.
4. Server blade, Robot vacuum.
5. Tuning pass so each game is 30-60 s; docs; friend zip only when the owner asks.

## Left to the builder

Exact layouts, colours and sprite sizes inside the approved pixel-art look; the word list for the Laptop game
(short, family-friendly, winter and tech words); maze layouts (a few hand-made ones picked at random).
