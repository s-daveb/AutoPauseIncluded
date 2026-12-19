# AGENTS.md

Oxygen Not Included mod "AutoPauseIncluded". It pauses the game when the window loses focus. C# on .NET Framework 4.8 (`net48`), built with the .NET 10 SDK. There are no automated tests, linters, formatters, or CI; verification is a build plus an in-game focus check.

## Commands

- Build: `dotnet build AutoPauseIncluded.sln` (add `--no-incremental` for a clean build). Pass = 0 errors. The two warnings about `System.IO.Compression` and `System.Reflection.Emit.ILGeneration` not resolving are expected.
- Output: `bin/Debug/net48/Debug.Mod.ModPauseIncluded.dll` (ILRepack-merged with Ony and PLib, about 350 KB) and `bin/Debug/net48/mod_info.yaml`. Install the merged DLL, not the plain `ModPauseIncluded.dll` beside it, which lacks Ony and PLib.
- Prerequisites:
  - `dotnet` on PATH. On this Mac it is Homebrew `dotnet@10`, keg-only, linked with `brew link --force dotnet@10`.
  - `mono` on PATH. The merge step runs ILRepack through it on macOS.
  - The Ony submodule checked out: `git submodule update --init`. `lib/OnyLib` compiles its sources, so the build fails without it.
- Game install path: `-p:GameManagedDir="<path>"` overrides the default in `Directory.Build.props`. The default on macOS is the Steam `OxygenNotIncluded.app/Contents/Resources/Data/Managed` folder.
- Install (copy both files together; the game, not the DLL, reads `mod_info.yaml` from that folder):
  `~/Library/Application Support/unity.Klei.Oxygen Not Included/mods/Dev/AutoPauseIncluded/`
- In-game check: alt-tab away. Default mode pauses on focus loss and resumes on return, but only if the mod did the pausing. With Full Game Pause on, the Escape menu opens and waits for a click to resume.
- Logs: `~/Library/Logs/Klei/Oxygen Not Included/Player.log`. Grep for `AutoPauseIncluded` and `Loading MOD dll`. A missing `Loading MOD dll: Debug.Mod.ModPauseIncluded.dll` line means the game skipped the DLL.

## Architecture

- `src/AutoPauseIncluded.cs`: `AutoPauseMod : UserMod2` is the only entry point. The game calls `OnLoad` only on `UserMod2` subclasses. A static `Loader.OnLoad` is silently never called, so don't copy the `Loader` pattern from `Docs/references/`. `base.OnLoad(harmony)` runs Harmony `PatchAll`. `OnLoad` also registers PLib options, calls `Engine.Start()`, and creates a `DontDestroyOnLoad` GameObject with `PauseManager`.
- `src/PauseManager.cs`: a `MonoBehaviour` that maps `OnApplicationFocus` / `OnApplicationPause` to `Pause()` / `Resume()`.
  - Default (Full Game Pause off): `SpeedControlScreen.Instance.Pause(false, false)`, the same call the Space bar makes. Resume is `Unpause(false)`.
  - Full Game Pause on: `PauseScreen.Instance.Show(true)`, the same call Escape makes. There is no auto-resume; the player resumes from the menu.
  - `pausedByMod` ensures the mod only resumes pauses it started itself. Both hooks call the same `Pause()` / `Resume()`, so keep them idempotent.
- `src/AutoPauseOptions.cs`: the PLib options class, with one bool `FullGamePause`. Read per call via `POptions.ReadSettings<AutoPauseOptions>()`. It is an in-game option that PLib saves to `config.json` in the mod folder, not a `mod_info.yaml` key.
- `src/Properties/AssemblyInfo.cs`: must keep `AssemblyTitle` and `AssemblyConfiguration`. Ony's `ModInfo` reads them, and without them it throws a NullReferenceException and the mod is disabled.
- `Engine : StartUp<Engine, TranslationMod>` comes from Ony. `src/Localization/TranslationMod.cs` is its translation base.
- `lib/OnyLib/OnyLib.csproj` is a wrapper project. It compiles the Ony submodule sources (`lib/Ony.OxygenNotIncluded.Lib/Ony.OxygenNotIncluded.Lib/{Core,Extensions,Localization,Log}`) and adds a global `using HarmonyLib;`. `HarmonyNamespace.cs` is an empty `namespace Harmony` stub that satisfies Ony's one `using Harmony;` line. Do not delete it.
- `AutoPauseIncluded.csproj` `MergeMod` target: ILRepack merges the mod DLL, OnyLib, and PLib into one DLL. Game assemblies (`Assembly-CSharp`, `0Harmony`, `UnityEngine*`) are referenced with `Private=false` and are not copied in.

## Gotchas

- Do not use `Time.timeScale` to pause. It froze the game in testing. Use the SpeedControl and PauseScreen calls above.
- `mod_info.yaml` must contain `APIVersion: 2`. Without it the game logs "DLLs found but not using the correct API version" and skips the DLL.
- `minimumSupportedBuild` must match the installed game build (currently `766861`). A stale value makes the mod show as out of date and cannot be enabled. `supportedContent` is deprecated but still works. `lastWorkingBuild` is also deprecated; don't use it.
- Unknown manifest keys only produce "Recoverable parse error" warnings. Don't add options as manifest keys; use PLib.
- The code uses the Harmony 2 namespace `HarmonyLib`. The game's `0Harmony.dll` is Harmony 2. Ony upstream still says `using Harmony;`, which is why the stub exists.
- The merge step is macOS-specific: `mono` and the Mono 4.0 API path (`/Library/Frameworks/Mono.framework/...`) are hard-coded in `AutoPauseIncluded.csproj`. On Windows `ILRepackRunner` is empty and the step runs `ILRepack.exe` directly, which is untested.
- `Docs/references/` is gitignored reference material: template copies, the ModsGuide `.sln`, and images. It is not part of the build; don't reference or build from it.
- `Docs/markdown/` contains the architecture, build, and README docs with mermaid diagrams. Keep them in sync with `src/` when behaviour changes.
- `TODO.md` is a superseded plan. It describes the `Time.timeScale` design and reading settings from `mod_info.yaml`, which the code does not do. Don't follow it. The `STEP-*.md` files were removed in commit `cf641c6`.
- `bin/`, `obj/`, and `.DS_Store` are gitignored.
