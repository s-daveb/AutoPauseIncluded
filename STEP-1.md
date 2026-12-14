# Step 1: Setup project structure and build pipeline

## Objective
Create the AutoPauseIncluded mod project mirroring the OxygenNotIncludedModTemplate template: .NET 4.0 class library, ILMerge post-build target, DLL copy to dev mods folder.

## Files to Create/Modify
- `AutoPauseIncluded.csproj` — VS2019 project, TargetFrameworkVersion v4.0, RootNamespace OxygenNotIncluded.Mods.AutoPauseIncluded, AssemblyName ModPauseIncluded, ILMerge AfterBuild target producing $(Configuration).Mod.$(TargetFileName) merging SharedLib.dll + Ony.OxygenNotIncluded.Lib.dll
- `AutoPauseIncluded.cs` — Engine class (StartUp<Engine, TranslationMod>), Loader.OnLoad() → Engine.Start
- `PauseManager.cs` — single manager handling both pause methods (simulation via Time.timeScale, native full-game pause)
- `mod_info.yaml` — supportedContent: VANILLA_ID,EXPANSION1_ID; lastWorkingBuild: 449549
- `References/ModsGuide/SharedLib/Loader.cs` — shared library loader (wires Ony.OxygenNotIncluded.Lib)
- `References/ModsGuide/ModTemplate/Loader.cs` — reference template for Engine pattern

## Implementation Instructions
1. Create project folder `/Users/sdavid/.opencode/projects/PauseOnFocusLoss/feature-plans/AutoPauseIncluded/`
2. Copy the template project files from `references/ModsGuide/ModTemplate/` into the new project, adapting names:
   - AssemblyName: ModPauseIncluded
   - RootNamespace: OxygenNotIncluded.Mods.AutoPauseIncluded
3. Add PauseManager.cs with:
   - A MonoBehaviour that implements OnApplicationFocus(bool) / OnApplicationPause(bool)
   - Simulation pause: set Time.timeScale = 0 on focus loss, restore to 1.0 on regain
   - Full-game pause: trigger native game pause (call game's pause mechanism)
   - Config checkboxes wired via mod_info.yaml
4. Add mod_info.yaml with supportedContent and lastWorkingBuild
5. Add ILMerge AfterBuild target pointing to SharedLib.dll + Ony.OxygenNotIncluded.Lib.dll
6. Build with VS2019 (or equivalent .NET 4.0 toolchain) and verify DLL output

## Code Structure (optional)
- PauseManager: handles focus detection, pause methods, config read
- Engine: StartUp<Engine, TranslationMod> + Loader.OnLoad()
- MonoBehaviour registered by Engine via Unity API

## Key Considerations
- Use ILMerge to merge SharedLib + Ony.OxygenNotIncluded.Lib into the final DLL
- Time.timeScale = 0 stops simulation but does not disable input; 1.0 = real time
- Native full-game pause must be triggered via game's own pause mechanism, not a Harmony patch
- Click-resume UI for Method 2 resume

## Success Criteria
- [ ] Project compiles as .NET 4.0 library
- [ ] ILMerge produces merged DLL
- [ ] Build copies DLL to dev mods folder

## Size Check (must pass)
- Files touched: 5 (csproj, cs, PauseManager.cs, mod_info.yaml, Loader.cs reference)
- Reference files: 2 (ModTemplate/Loader.cs, SharedLib/Loader.cs)
- New code: ~150 lines
- Step file: ~200 tokens est.
- Concern: ILMerge target paths must point to correct Steam game DLL location
