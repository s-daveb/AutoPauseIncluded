# Step 2: Implement focus detection and pause logic (PauseManager)

## Objective
Implement the PauseManager class that detects game focus loss/gain via Unity lifecycle callbacks and manages both pause methods: simulation pause (Time.timeScale) and native full-game pause.

## Files to Create/Modify
- `PauseManager.cs` — single manager class with focus hooks, simulation pause, native pause, config checkboxes
- `AutoPauseIncluded.csproj` — build pipeline (already created in Step 1)
- `Loader.cs` — Engine loader calling Engine.Start()

## Implementation Instructions
1. Create `PauseManager.cs` with:
   - MonoBehaviour registered via Engine (StartUp<Engine, TranslationMod>)
   - OnApplicationFocus(bool): if focus lost → pause simulation (Time.timeScale = 0) or trigger native full-game pause; if focus regained → resume
   - OnApplicationPause(bool): same logic for pause state
   - Simulation pause: set Time.timeScale = 0 on focus loss, restore to 1.0 on regain
   - Full-game pause: invoke game's native pause mechanism (e.g., call the game's pause handler)
   - Config checkboxes wired: Checkbox 1 "Full Game Pause" (unchecked by default), Checkbox 2 "Resume on regained focus" — Checkbox 2 gated behind Method 1
   - Read config from mod_info.yaml custom keys; fallback to in-code defaults if unsupported
2. Ensure the MonoBehaviour is registered by the Engine via Unity API (not scene/Harmony injection)
3. PauseManager must be a single class handling both methods — no separate handlers per method
4. Simulation pause: Time.timeScale = 0 stops FixedUpdate/simulation; resume sets it back to 1.0
5. Full-game pause: trigger native game pause, resume via click-resume (user rejected ESC)

## Code Structure (optional)
- PauseManager class:
  - OnApplicationFocus(bool) — focus loss → pause; focus gain → resume
  - OnApplicationPause(bool) — same
  - Config read: mod_info.yaml keys "Full Game Pause" and "Resume on regained focus"
  - Simulation pause logic: Time.timeScale manipulation
  - Native pause logic: game's pause mechanism call
- Engine class: StartUp<Engine, TranslationMod> + Loader.OnLoad() → Engine.Start

## Key Considerations
- User confirmed: simulation pause is default with unconditional auto-resume on focus regain; full-game pause via click-resume
- Method 1: simulation pause via Time.timeScale (method 1)
- Method 2: native full-game pause (method 2), resume via click resume
- Checkbox 2 "Resume on regained focus" is gated behind Checkbox 1 — only activates when Method 1 is selected
- User rejected ESC/simulated ESC as a resume option

## Success Criteria
- [ ] PauseManager implements OnApplicationFocus/OnApplicationPause hooks
- [ ] Simulation pause sets Time.timeScale = 0 on focus loss, restores to 1.0 on regain
- [ ] Full-game pause triggers native game pause mechanism
- [ ] Checkboxes wired in mod_info.yaml; Checkbox 2 gated behind Method 1
- [ ] MonoBehaviour registered by Engine via Unity API

## Size Check (must pass)
- Files touched: 1 (PauseManager.cs)
- Reference files: 0
- New code: ~150 lines
- Step file: ~200 tokens est.
- Concern: Time.timeScale must not disable input; native pause must use game's own mechanism
