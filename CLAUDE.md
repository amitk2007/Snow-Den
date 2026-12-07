# Snow-Den

## Unity work goes through the Unity MCP

Every session starts with the editor status (`unity status`, then the MCP's editor status). Look and check in the live
editor (hierarchy, components, console, tests, Play Mode) rather than reading scene or prefab YAML. Play Mode runs
unfocused; never open a build or a standalone player unless the owner says it is a good time.

## Rules

- **Shared Unity guidelines:** `C:\Users\Kalan\Desktop\New folder (2)\_UnityGameMakingGuidlines\`. Read its
  `README.md` and the topic files that touch the task before starting. They win on Unity matters, except where
  `docs/DECISIONS.md` records a Snow-Den exception.
- **Order of who wins:** the guidelines (minus recorded exceptions) → `docs/DECISIONS.md` → the Decisions log in
  `docs/PLAN.md` → the rest of `docs/PLAN.md` → the defaults under "Working without stopping" in the plan.
- **Autonomy:** full autonomy inside the project (owner's decision). Stop and ask only for the list under "Stop and ask
  only for these" in `docs/PLAN.md` (money, accounts, anything public, importing packs, deleting committed work,
  changing the owner's hand edits, out-of-scope systems, a failed fun check, opening windows).
- **One task per commit**, task id first (`M1.3 Snow depth tiles`), pushed to `origin main`.
- **Checks after each task:** compiles, EditMode tests pass, console clean, no empty required reference, every changed
  button, tool and effect used once in Play Mode.

### Snow-Den's own rules

1. Game rules go in `Core` (`Assets/Scripts/Core`) as plain C# with EditMode tests. `Core` never references Unity or
   networking.
2. Only the host changes game state. Client code sends a request and waits for the result. In milestones 1-4 every
   state change already goes through one host-style "apply" function.
3. No game-rule number is written in code. Every price, timer, range and cap is a field on `GameConfig` or a data
   asset, listed in `docs/BALANCE.md`.
4. Looks live in prefabs and materials, not in code. Spawned things are prefabs.
5. Scenes, prefabs, Tilemaps and data assets are hand-owned. Nothing builds them on its own; the only generator is
   the temporary map importer (milestones 1-7, then deleted).
6. Every feature must work with one player and with four.
7. Do not add systems that the plan lists as out of scope. Ask before adding any new system.

## Docs

| File | What |
|---|---|
| `docs/PLAN.md` | The build plan: scope, systems, milestones |
| `docs/DECISIONS.md` | Every owner decision and Claude's calls, dated |
| `docs/ARCHITECTURE.md` | How the systems fit together |
| `docs/STATUS.md` | Where the build is now; update at the end of each session |
| `docs/BALANCE.md` | Every tunable number and where it lives |
| `docs/asset-intake-checklist.md` | Art and sound packs: found, picked, imported |
| `docs/TEMPLATE_CHANGES.md` | Packs the game needs and any change to template or pack files |
| `TODO.md` | Checks only a person can do, ideas, placeholder swaps |

## Commands

- Editor status: `unity status` · `unity pipeline editors`
- Recompile and show errors: `unity recompile "<project path>"`
- EditMode tests: `unity test "<project path>" --platform editmode` (or the MCP test tool when the editor is open)
- Unity version: 6000.4.0f1 (`ProjectSettings/ProjectVersion.txt`)
