# Build

## Pipeline

```mermaid
flowchart LR
    SRC["src/*.cs<br/>mod code"] --> MOD["AutoPauseIncluded.csproj<br/>compile net48"]
    SUB["lib/Ony.OxygenNotIncluded.Lib<br/>git submodule"] --> WRAP["lib/OnyLib/OnyLib.csproj<br/>compile net48"]
    WRAP -->|ProjectReference| MOD
    NUGET1["NuGet: PLib 4.26.0"] --> MOD
    NUGET2["NuGet: ILRepack 2.0.18"] --> MERGE
    NUGET3["NuGet: .NET 4.8 reference pack"] --> MOD
    GAME["Game Managed folder<br/>0Harmony, Assembly-CSharp,<br/>UnityEngine, Newtonsoft"] -.->|references, not copied| MOD

    MOD --> BIN["bin/Debug/net48/<br/>ModPauseIncluded.dll"]
    BIN --> MERGE{{"MergeMod target<br/>ILRepack"}}
    MERGE --> OUT["bin/Debug/net48/<br/>Debug.Mod.ModPauseIncluded.dll<br/>(mod + Ony + PLib)"]
    YAML["mod_info.yaml"] -->|copy| BINY["bin/Debug/net48/mod_info.yaml"]
```

## Steps

1. **Restore packages.** NuGet fetches ILRepack, PLib, and the .NET Framework 4.8 reference assemblies.
2. **Compile the wrapper.** `lib/OnyLib` compiles the Ony sources from the submodule. It adds `using HarmonyLib;` globally, since the Ony sources use the old `Harmony` namespace.
3. **Compile the mod.** `AutoPauseIncluded.csproj` compiles `src/**/*.cs` against the game's DLLs. Those DLLs are referenced but not copied (`Private=false`).
4. **Merge.** The `MergeMod` target runs after `Build`. ILRepack combines the mod DLL, the Ony DLL, and PLib into `Debug.Mod.ModPauseIncluded.dll`.
5. **Copy the manifest.** `mod_info.yaml` is copied next to the DLL. `PauseManager` no longer reads it, because PLib stores the setting.

## Install

The game loads mods from:

```
~/Library/Application Support/unity.Klei.Oxygen Not Included/mods/Dev/AutoPauseIncluded/
```

Copy both files into that folder:

- `bin/Debug/net48/Debug.Mod.ModPauseIncluded.dll`
- `bin/Debug/net48/mod_info.yaml`

PLib creates `config.json` in the same folder the first time the options are registered.

## Build commands

```sh
dotnet build AutoPauseIncluded.sln
dotnet build AutoPauseIncluded.sln --no-incremental   # clean rebuild
```

The output should show `0 errors`. Two warnings about unresolved references (`System.IO.Compression`, `System.Reflection.Emit.ILGeneration`) are harmless and come from the reference assemblies.

## Settings that differ by machine

`Directory.Build.props` sets `GameManagedDir`:

| Platform | Default path |
| --- | --- |
| macOS | `~/Library/Application Support/Steam/steamapps/common/OxygenNotIncluded/OxygenNotIncluded.app/Contents/Resources/Data/Managed` |
| Windows | `E:\Steam\steamapps\common\OxygenNotIncluded\OxygenNotIncluded_Data\Managed` |

Override it with `dotnet build -p:GameManagedDir="..."`.

## Submodule

`lib/Ony.OxygenNotIncluded.Lib` is pinned at commit `6ebb609` on upstream `main`. After cloning this repo, run:

```sh
git submodule update --init --recursive
```

## Known limitations

- The merge step runs ILRepack through `mono` with the Mono 4.0 API folder on macOS only. The Windows path is untested: the target sets no runner there, so it calls `ILRepack.exe` directly.
- `Docs/references/` is a local, untracked copy of the original ModsGuide template files. Nothing in the build depends on it.
