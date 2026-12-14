# AutoPauseIncluded

A mod for Oxygen Not Included that pauses the game when the game window loses focus.

- **Default:** the simulation pauses when focus is lost and resumes when focus returns. This uses the same call as the Space bar.
- **Full Game Pause (option):** when focus is lost, the game's pause menu opens (the same as pressing Escape). Focus returning does not resume the game. You resume by clicking the menu's resume button.

The option is set in the in-game mod options menu, provided by PLib.

## Documents

| File | Contents |
| --- | --- |
| [Architecture.md](Architecture.md) | Project layout, start-up, and the focus-to-pause flow |
| [Build.md](Build.md) | How the DLL is built, merged, and installed |

## Glossary

| Term | What it is |
| --- | --- |
| **Mod** | A DLL and a `mod_info.yaml` manifest in the game's `mods/` folder. The game loads it at start-up. |
| **UserMod2** | The game's base class for a mod's entry point. The game calls its `OnLoad(Harmony)` method once, when it loads the mod. |
| **Harmony** | A library the game ships as `0Harmony.dll`. It patches the game's own methods at runtime, so mods can change behaviour without editing game files. This mod passes Harmony through to the base `OnLoad` method, which patches the mod's own assembly. It doesn't add any patches of its own. |
| **PLib** | A library by PeterHan that builds the in-game options page from a settings class. It also saves the settings to `config.json`. |
| **Ony.OxygenNotIncluded.Lib** | A shared library by O-n-y for ONI mods. It provides start-up code (`StartUp<Engine, TranslationMod>`), mod-info reading, and translation support. Used as a git submodule. |
| **ILRepack** | A tool that merges several DLLs into one. The mod merges its dependencies in, so the game only loads one file. |
| **MonoBehaviour** | A Unity script attached to a GameObject. Unity calls its methods, such as `OnApplicationFocus`, when events happen. |
| **SpeedControlScreen** | The game's class for the simulation speed and pause state. The Space bar calls it. |
| **PauseScreen** | The game's Escape menu. |
| **net48** | .NET Framework 4.8, the runtime the game uses. The mod targets it so it matches the game. |

## Repository layout

```
PauseOnFocusLoss/
├── AutoPauseIncluded.sln        solution: mod project + wrapper library
├── AutoPauseIncluded.csproj     the mod (SDK-style, net48)
├── Directory.Build.props        game install path and net48 reference pack
├── mod_info.yaml                manifest copied next to the DLL
├── src/
│   ├── AutoPauseIncluded.cs     AutoPauseMod (UserMod2 entry point) and Engine
│   ├── AutoPauseOptions.cs      the "Full Game Pause" option
│   ├── PauseManager.cs          focus handling and pause/resume calls
│   ├── Localization/            TranslationMod (translation base)
│   └── Properties/AssemblyInfo.cs
├── lib/
│   ├── OnyLib/                  wrapper project that compiles the Ony sources
│   │   ├── OnyLib.csproj
│   │   └── HarmonyNamespace.cs  empty namespace for an old `using Harmony;` line
│   └── Ony.OxygenNotIncluded.Lib/  git submodule (upstream library)
├── Docs/
│   ├── markdown/                these documents
│   └── references/              untracked, gitignored reference copies
├── TODO.md, STEP-1..3.md        the feature plan
```
