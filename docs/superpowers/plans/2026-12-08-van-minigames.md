# Van Mini-games Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Replace the van's cracking timer with one short mini-game per device type (11 games).

**Architecture:** Each game is a plain C# class in `Core/Minigames` (seeded, `Step(dt, input)`, EditMode-tested).
The host only tracks who is cracking which device and pays out when the cracker's client reports a win. A uGUI
window, built with the project's `UiKit` like the other in-game windows, draws the running game from its state with
sprites from a `MinigameArt` asset.

**Tech Stack:** Unity 6000.4, C#, uGUI (`UiKit`), Input System (`GameInput.Player`), NUnit EditMode tests.

**Spec:** `docs/superpowers/specs/2026-12-08-van-minigames-design.md`

## Global Constraints

- Core (`Assets/Scripts/Core`) never references Unity or networking (CLAUDE.md rule 1).
- Only the host changes game state; clients send requests (rule 2).
- No game-rule number in code: every count, speed and time limit is a field on `MinigameConfig` and listed in
  `docs/BALANCE.md` (rule 3).
- Every feature works with one player and with four (rule 6).
- Each game 30-60 s for a first-time player; failing never loses anything; one short instruction line at most.
- Art is our own pixel art (`Assets/Art/Made/Minigames/`), listed in `docs/MADE_ASSETS.md`.
- One task per commit, id first (`M10.1 ...`), pushed to `origin main`. No friend zip unless the owner asks.
- Checks after each task: compiles, EditMode tests pass, console clean (apart from the known editor assert), each
  new game played once in Play Mode.

## Review Focus

1. A cracker leaves the game, or the crew travels, while a device is being cracked: the device must go back to
   waiting, never stay locked. Test in Task 1 (`Leaving_OrTravel_ReturnsTheDeviceToWaiting`).
2. Two players press E at once with one slot: only one gets a device. Test in Task 1 (`OneSlot_OnlyOneCracker`).
3. A stale win (device already cracked, or cracked by someone else) must not pay twice. Test in Task 1
   (`Win_OnlyCountsOnceAndOnlyForTheCracker`).
4. Esc inside a game closes the game, not opens the pause menu on top. Play Mode check in Task 2.
5. A game must never be unwinnable at its easiest: each game's perfect-input test runs at difficulty 2 (hardest)
   and the fail-ease floor. Tests in each game task.

---

### Task 1: Crack flow without the timer (M10.1)

**Files:**
- Modify: `Assets/Scripts/Core/GameState.cs` (DeviceState: remove `CrackLeft`; add `int CrackedBy = -1`,
  `int Fails`; `EventKind.CrackStarted` comment becomes `A = device, B = player`; add `CrackFailed` at the end;
  `Cracker(out slots, out seconds)` becomes `int CrackSlots`)
- Modify: `Assets/Scripts/Core/Specs.cs` (ToolSpec: remove `CrackSeconds`; DeviceSpec: add `MinigameKind Minigame`;
  Rules: add `float LaptopEase = 0.25f, ThawEase = 0.2f, FailEase = 0.15f, MinEase = 0.4f`)
- Modify: `Assets/Scripts/Core/Host.cs` (remove `TickCracking`; add the functions below; `RemovePlayer` and the
  travel keep-list at the top of the file return cracking devices to `Queued`)
- Modify: `Assets/Scripts/Config/ToolDef.cs`, `DeviceDef.cs` (`public MinigameKind minigame`), `GameConfig.cs`
  (the four ease fields, `[Range(0,1)]`)
- Modify: `Assets/Scripts/Net/NetCodec.cs` (Protocol 5; `RequestKind.CrackStart, CrackWin, CrackFail, CrackStop`;
  device writes `(sbyte)CrackedBy, (byte)Fails` instead of `CrackLeft`)
- Modify: `Assets/Scripts/Net/Session.cs` (`StartCrack()`, `CrackWin(int device)`, `CrackFail(int device)`,
  `StopCrack()`, and their cases in the host's request switch)
- Modify: `Assets/Scripts/Gameplay/SaveSystem.cs` (stop saving `crackLeft`; a `Cracking` device loads as `Queued`)
- Modify: `Assets/Scripts/Gameplay/PlayerController.cs` (`Interact`: at the van with empty hands, if a device waits
  call `session.StartCrack()`, else open the van as now)
- Modify: `Assets/Scripts/UI/InGame/Hud.cs` (van line: `"{n} waiting · {name} cracking {device}"`, or
  `"Van slots: {slots}"`)
- Create: `Assets/Scripts/Core/Minigames/MinigameKind.cs`
  (`public enum MinigameKind : byte { Arrows, Plug, Typing, FindX, Rhythm, Flap, SpinLock, Cables, Catch, Maze, Simon }`)
- Modify: the 11 device assets (`minigame`: Phone Arrows, UsbStick Plug, Laptop Typing, Tablet FindX, SmartWatch
  Rhythm, GameController Flap, HardDrive SpinLock, ServerBlade Cables, SmartFridge Catch, RobotVacuum Maze,
  SnowmanCam Simon)
- Test: `Assets/Tests/EditMode/CrackFlowTests.cs`; update `HostTests.FullLoop_...` to crack through
  `StartCrack`/`WinCrack`.

**Interfaces (Produces):**
- `int Host.StartCrack(GameState s, int player)` → device id or -1. Needs: player active, near the van, not stuck,
  frozen or riding, not already cracking, a `Queued` device, `count(Cracking) < s.CrackSlots`. Sets
  `Status = Cracking, CrackedBy = player`, emits `CrackStarted(device, player)`.
- `bool Host.WinCrack(GameState s, int player, int device)` → pays out through the existing `Finish` only when
  `Status == Cracking && CrackedBy == player`.
- `void Host.FailCrack(GameState s, int player, int device)` → `Fails++` (same checks), emits `CrackFailed`.
- `void Host.StopCrack(GameState s, int player)` → that player's device back to `Queued`, `CrackedBy = -1`.
- `float Host.CrackDifficulty(GameState s, DeviceState d)` →
  `CrackFactor * max(MinEase, 1 - (laptop ? LaptopEase : 0) - (Thawed ? ThawEase : 0) - Fails * FailEase)`.
  "Laptop" = an owned cracker with more than one slot (existing `HasLaptop`).

- [ ] **Step 1: Write `CrackFlowTests`**: `Start_TakesTheFirstWaitingDevice`, `OneSlot_OnlyOneCracker` (players 0
  and 1 at the van, one slot: first gets the device, second gets -1), `NotAtTheVan_OrStuck_CannotStart`,
  `Win_PaysOnce_AndOnlyForTheCracker` (player 1 winning player 0's device pays nothing; a second win pays nothing),
  `Fail_KeepsTheDevice_AndMakesItEasier` (difficulty after a fail < before, never below `CrackFactor * MinEase`),
  `Laptop_AndThaw_MakeItEasier`, `Leaving_OrTravel_ReturnsTheDeviceToWaiting`, `Stop_ReturnsTheDevice`.
- [ ] **Step 2: Run** `unity test "<project>" --platform editmode` (or MCP `test_run`): the new tests fail to compile.
- [ ] **Step 3: Implement** the files above; delete `TickCracking` and every `CrackLeft`/`CrackSeconds` use.
- [ ] **Step 4: Run tests**: all pass.
- [ ] **Step 5: Play Mode**: deposit a device, press E: the device shows as cracking in the HUD (no window yet).
- [ ] **Step 6: Commit** `M10.1 Crack flow without the timer` with `BALANCE.md` (ease rows; remove the crack-seconds
  column) and `ARCHITECTURE.md` (crack flow).

### Task 2: Mini-game base, window, Phone and Fridge games (M10.2)

**Files:**
- Create: `Assets/Scripts/Core/Minigames/Minigame.cs`:
  - `public enum MinigameResult : byte { Playing, Won, Lost }`
  - `public struct MinigameInput { public int DirX, DirY; public bool DirPressed; public bool Confirm; public bool Click; public float PointerX, PointerY; public float AxisX; public string Typed; }`
    (pointer in board units 0..1, y up; `DirPressed` true only on the frame a direction is pressed)
  - `public abstract class Minigame { public MinigameResult Result; public float TimeLimit, TimeLeft; public abstract float Progress { get; } protected readonly System.Random Rng; protected Minigame(int seed); public void Step(float dt, MinigameInput input); protected abstract void Play(float dt, MinigameInput input); protected void Win(); protected void Lose(); }`
    (`Step` counts `TimeLeft` down, loses at 0, and does nothing once not `Playing`)
  - `public static class Minigames { public static Minigame Create(MinigameKind kind, MinigameTuning t, float difficulty, int seed) }`
    (kinds not built yet fall back to `Arrows`)
- Create: `Assets/Scripts/Core/Minigames/MinigameTuning.cs`: one nested class per game with its numbers
  (`ArrowsTuning { Rows = 3, MinLength = 4, MaxLength = 8, Seconds = 40 }`, `CatchTuning { Catches = 10,
  MaxBadCatches = 3, FallSpeed = 0.35f, SnowballShare = 0.25f, BasketSpeed = 1.2f, Seconds = 45 }`, later tasks add
  theirs). Difficulty scales counts and speeds between the tuning's base (difficulty 1) and ×difficulty, clamped.
- Create: `Assets/Scripts/Core/Minigames/ArrowsGame.cs`, `CatchGame.cs`
- Create: `Assets/Scripts/Config/MinigameConfig.cs` (ScriptableObject holding a `MinigameTuning`, `ToTuning()`),
  `Assets/Data/Config/MinigameConfig.asset`; `Session.Config`-style access through the existing config library.
- Create: `Assets/Scripts/Config/MinigameArt.cs` (sprites: arrow, basket, food[], snowball, panel, later tasks add)
  and `Assets/Data/Config/MinigameArt.asset`; sprites in `Assets/Art/Made/Minigames/` (16 or 32 px, palette from
  `Assets/Art/Palette`).
- Create: `Assets/Scripts/UI/Minigames/MinigameWindow.cs` (opens while the local player has a device with
  `CrackedBy == LocalId`; shows device icon and name, an instruction line, a time bar and the board; reads input
  from `GameInput.Player`: Move → dirs (reversed while `ScrambleLeft > 0`), Use → Click/Confirm, Struggle (Space) →
  Confirm, Aim → pointer, keyboard text → Typed; Esc → `StopCrack`; on Won → `CrackWin`, on Lost → `CrackFail`,
  "Try again" for 1 s, then a new game with the new difficulty and seed)
- Create: `Assets/Scripts/UI/Minigames/IMinigameView.cs` (`void Build(RectTransform board, Minigame game, MinigameArt art, UiKit kit); void Refresh();`),
  `ArrowsView.cs`, `CatchView.cs`
- Modify: `UiRoot.BlocksGameplay` (true while the window is open); `PlayerController` (Esc goes to the window first);
  `Feedback` (crack sounds: start, fail, win reuse existing clips).
- Test: `Assets/Tests/EditMode/MinigameTests.cs`

- [ ] **Step 1: Write tests**: `Arrows_PerfectInputWins_AtHardest`, `Arrows_WrongKeyResetsRow`,
  `Arrows_TimeRunsOut_Loses`, `Catch_PerfectBasketWins_AtHardest` (basket follows the lowest falling food),
  `Catch_ThreeSnowballs_Loses`, `Difficulty_MakesItLonger` (more arrows / more catches at 2 than at 0.5),
  `SameSeed_SameGame`.
- [ ] **Step 2: Run**: fail.
- [ ] **Step 3: Implement** base, the two games, config, art, window and views.
- [ ] **Step 4: Run tests**: pass.
- [ ] **Step 5: Play Mode** (saves off): crack a Phone and a Smart fridge to the payout; fail once; Esc out; two
  players each cracking a device with the laptop's slots.
- [ ] **Step 6: Commit** `M10.2 Mini-game window, Phone and Fridge games` with `BALANCE.md`, `MADE_ASSETS.md`.

### Task 3: USB stick, Tablet, Game controller, Snowman games (M10.3)

Same shape as Task 2 per game: `<Name>Game.cs` + tuning + `<Name>View.cs` + sprites + tests
`<Name>_PerfectInputWins_AtHardest` and `<Name>_<its losing rule>_Loses`.
- **Plug** (USB): plug x oscillates 0..1; Confirm when `|x - port| <= window` scores, a miss flips the plug (the
  next press within 0.3 s is ignored). Tuning: `Plugs = 3, Speed = 0.8f, Window = 0.08f, Seconds = 35`.
- **FindX** (Tablet): grid n×n of symbol ids, exactly one X; Click on the X's cell advances the round, a wrong cell
  is a mistake. Tuning: `Rounds = 3, StartGrid = 5, GridStep = 1, MaxMistakes = 3, Seconds = 40`.
- **Flap** (Controller): gravity, Confirm sets upward speed; columns scroll left with gaps; touching one loses.
  Tuning: `Gaps = 8, Gravity = 2.2f, FlapSpeed = 0.9f, GapSize = 0.32f, ScrollSpeed = 0.35f, Seconds = 50`.
- **Simon** (Snowman): 4 lights; show the sequence, then Click lights (board quadrants) in order; one wrong light
  loses; win at the target length. Tuning: `StartLength = 3, TargetLength = 6, FlashSeconds = 0.45f, Seconds = 60`.
- Commit `M10.3 USB, Tablet, Controller and Snowman games`.

### Task 4: Smart watch, Hard drive, Laptop games (M10.4)

- **Rhythm** (Watch): notes in 4 lanes fall to a hit line; a direction press in the lane within `HitWindow` hits;
  a note passing the line or a wrong press is a miss; `MaxMisses` misses lose. Tuning: `Notes = 24, FallSeconds =
  1.6f, HitWindow = 0.12f, MaxMisses = 5, Seconds = 45`.
- **SpinLock** (Hard drive): rings stop one by one on Confirm; stopping with the gap within `Window` of the top
  locks it, else the ring speeds up by `MissSpeedUp`. Tuning: `Rings = 3, Speed = 140f /*deg/s*/, Window = 14f,
  MissSpeedUp = 1.15f, Seconds = 40`.
- **Typing** (Laptop): words from a word list in `MinigameConfig` (winter and tech, 3-7 letters, family-friendly);
  `Typed` characters match case-insensitively; a wrong letter clears the word. Tuning: `Words = 5, Seconds = 40`.
- Commit `M10.4 Watch, Hard drive and Laptop games`.

### Task 5: Server blade and Robot vacuum games, tuning and docs (M10.5)

- **Cables** (Server blade): n coloured plugs left, sockets right shuffled; Click plug then socket; a wrong socket
  is a mistake. Tuning: `Boards = 2, Cables = 4, MaxMistakes = 3, Seconds = 45`.
- **Maze** (Vacuum): mazes as strings in `MinigameConfig` (5 hand-made, 9×7, `#` wall, `.` dust, `S` start); Move
  steps one cell per press; win when all dust is eaten. Tuning: `Seconds = 45`.
- Tuning pass: play each game once at difficulty 1 and note the seconds; adjust so each is 30-60 s.
- Remove the fallback to Arrows in `Minigames.Create`; a test checks every `MinigameKind` creates its own class.
- Docs: `STATUS.md`, `TODO.md` (owner: try the games), `DECISIONS.md`, `ARCHITECTURE.md`, `PLAN.md` (minigames
  in scope now; the out-of-scope line and the after-launch line updated).
- Commit `M10.5 Cables and Vacuum games, tuning, docs`.
