# Step 3: Wire config checkboxes and verify build

## Objective
Wire the two configuration checkboxes in mod_info.yaml ("Full Game Pause" unchecked by default, "Resume on regained focus" gated behind Method 1), and verify the build produces a working DLL.

## Files to Create/Modify
- `mod_info.yaml` — config with supportedContent and lastWorkingBuild; checkbox entries
- Build verification: compile the project and confirm DLL output

## Implementation Instructions
1. Update `mod_info.yaml`:
   - supportedContent: VANILLA_ID,EXPANSION1_ID (matching template)
   - lastWorkingBuild: 449549
   - Add config entries for checkboxes:
     - "Full Game Pause" — unchecked by default
     - "Resume on regained focus" — unavailable when Full Game Pause is selected
2. Verify build:
   - Compile AutoPauseIncluded project via VS2019 / .NET 4.0 toolchain
   - Confirm ILMerge produces merged DLL in dev mods folder: %USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\Dev/AutoPauseIncluded/ModPauseIncluded.dll
   - Check that PauseManager compiles and registers correctly
3. Test focus detection:
   - Simulate focus loss (alt-tab / window switch) — verify simulation pause via Time.timeScale = 0
   - Simulate focus regain — verify auto-resume (unconditional for Method 1)
   - Full-game pause mode — verify native pause trigger and click-resume resume

## Code Structure (optional)
- mod_info.yaml: config keys for checkboxes
- PauseManager: reads config, manages pause methods

## Key Considerations
- User confirmed: "sounds simplest" → use mod_info.yaml for config
- Checkbox 1 selects pause method; Checkbox 2 is gated behind Method 1
- Click-resume only for full-game pause resume (user rejected ESC)
- Simulation auto-resume unconditional on focus regain

## Success Criteria
- [ ] mod_info.yaml has both checkboxes wired correctly
- [ ] Build succeeds and produces DLL in dev mods folder
- [ ] Focus detection hooks fire on focus loss/gain
- [ ] Simulation pause pauses simulation; click-resume resumes full-game pause

## Size Check (must pass)
- Files touched: 1 (mod_info.yaml)
- Reference files: 0
- New code: ~50 lines
- Step file: ~150 tokens est.
- Concern: mod_info.yaml format must be valid YAML
