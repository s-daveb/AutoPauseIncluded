# Architecture

## Components

```mermaid
flowchart LR
    subgraph Mod["AutoPauseIncluded (our code)"]
        A["AutoPauseMod<br/>UserMod2 entry point"]
        E["Engine<br/>StartUp of Ony"]
        P["PauseManager<br/>MonoBehaviour"]
        O["AutoPauseOptions<br/>Full Game Pause + Disable Autopause"]
        AH["AutoPauseActionHandler<br/>in-game toggle action"]
        T["TranslationMod"]
        I["AssemblyInfo<br/>name and version"]
    end

    subgraph Libs["Libraries (merged into one DLL)"]
        ONY["Ony.OxygenNotIncluded.Lib"]
        PLIB["PLib<br/>options UI"]
    end

    subgraph Game["Oxygen Not Included"]
        KMOD["KMod.UserMod2 / mod loader"]
        HARM["0Harmony (HarmonyLib)"]
        SPEED["SpeedControlScreen<br/>Space bar pause"]
        PAUSE["PauseScreen<br/>Escape menu"]
    end

    KMOD -->|calls OnLoad| A
    A --> E
    A --> P
    A -->|registers| O
    A -->|creates action| AH
    AH -->|toggles AutoPauseEnabled| O
    E --> ONY
    A --> PLIB
    O --> PLIB
    AH --> PLIB
    A -->|base.OnLoad PatchAll| HARM
    P -->|default mode| SPEED
    P -->|Full Game Pause on| PAUSE
    I -.->|read by Ony| ONY
    T --> ONY
```

## Start-up

The game loads the mod's DLL and looks for a class derived from `UserMod2`. The old static `Loader` class was never called by the game, so the mod now uses `AutoPauseMod`.

```mermaid
sequenceDiagram
    autonumber
    participant Game as Game mod loader
    participant Mod as AutoPauseMod (UserMod2)
    participant H as Harmony (base OnLoad)
    participant PL as PLib
    participant Ony as Ony Engine
    participant Scene as Unity scene

    Game->>Mod: OnLoad(harmony)
    Mod->>H: base.OnLoad(harmony) patches this assembly
    Mod->>PL: PUtil.InitLibrary()
    Mod->>PL: RegisterOptions(AutoPauseOptions)
    PL-->>Game: "Full Game Pause" appears in the options menu
    Mod->>PL: PActionManager.CreateAction("AutoPauseIncluded.AutoPauseToggle", ...)
    PL-->>Game: "Disable Autopause" appears in the game options (default Shift+Q)
    Mod->>PL: PPatchManager.RegisterPatchClass(AutoPauseActionHandler)
    Mod->>Ony: Engine.Start()
    Ony-->>Mod: ModInfo and translations ready
    Mod->>Scene: new GameObject("AutoPauseIncluded")
    Mod->>Scene: DontDestroyOnLoad(host)
    Mod->>Scene: AddComponent of PauseManager
    Note over Scene: PauseManager now receives focus events
```

Without the GameObject step, `PauseManager` never exists, so focus events never reach the mod.

## Focus to pause flow

Unity calls `OnApplicationFocus` and `OnApplicationPause` on every MonoBehaviour. `PauseManager` handles them and checks the `AutoPauseEnabled` setting first, then branches on Full Game Pause, both read from PLib's saved settings each time.

```mermaid
flowchart TD
    Start([Window focus or pause event]) --> Kind{Focus lost or paused?}
    Kind -- yes --> Pause["Pause()"]
    Kind -- no --> Resume["Resume()"]

    Pause --> En1{AutoPauseEnabled on?}
    En1 -- no --> Done0([mod disabled; do nothing])
    En1 -- yes --> FG1{Full Game Pause on?}
    FG1 -- yes --> Menu{PauseScreen already open?}
    Menu -- no --> Open["PauseScreen.Show(true)<br/>same as Escape"]
    Menu -- yes --> Done1([nothing to do])
    FG1 -- no --> Spd{SpeedControlScreen exists<br/>and not already paused?}
    Spd -- yes --> SetPause["speed.Pause(false, false)<br/>same as Space bar<br/>pausedByMod = true"]
    Spd -- no --> Done2([nothing to do])

    Resume --> En2{AutoPauseEnabled on?}
    En2 -- no --> Done4([mod disabled; do nothing])
    En2 -- yes --> FG2{Full Game Pause on?}
    FG2 -- yes --> Wait([no auto-resume; user clicks resume])
    FG2 -- no --> Mine{pausedByMod set?}
    Mine -- no --> Done3([leave the game alone])
    Mine -- yes --> Unpause["pausedByMod = false<br/>speed.Unpause(false)"]
```

The `pausedByMod` flag makes sure the mod only resumes a pause it started itself. A player who paused the game manually stays paused when focus returns.

## Options

```mermaid
flowchart LR
    Opt["AutoPauseOptions<br/>FullGamePause = false<br/>AutoPauseEnabled = true"] -->|PLib attribute Option| Menu["Mod options menu<br/>Full Game Pause, Enable Autopause"]
    Menu -->|player ticks| Save["PLib writes config.json<br/>in the mod folder"]
    Act["Game options<br/>action: Disable Autopause<br/>default Shift+Q"] -->|key pressed| Handler["AutoPauseActionHandler.Toggle()<br/>flips AutoPauseEnabled"]
    Handler -->|POptions.WriteSettings| Save
    Btn["Pause menu button<br/>AutoPause Settings"] -->|click| Dialog["POptions.ShowDialog(AutoPauseOptions)"]
    Dialog --> Menu
    Save -->|POptions.ReadSettings on each focus event| Check["IsEnabled() / IsFullGamePause()"]
    Check --> PauseManager
```

## Manifest

`mod_info.yaml` is read by the game, not by the DLL:

| Key | Value | Why |
| --- | --- | --- |
| `supportedContent` | `VANILLA_ID,EXPANSION1_ID` | Which game content the mod works with |
| `minimumSupportedBuild` | `766861` | The game build it was tested on. Lower builds show "out of date" |
| `APIVersion` | `2` | Harmony 2. The game skips loading the DLL unless this is `2` |

The game logs a warning for `supportedContent` because it is deprecated. It still works.
