# AutoPauseIncluded — Oxygen Not Included Focus-Pause Mod

## Overview
Create an ONI mod named `AutoPauseIncluded` that pauses the game when it loses focus. Default behavior is simulation pause (method 1, via `Time.timeScale`), with a full-game pause fallback (method 2) that resumes via click-resume. Uses the template's .NET 4.0 + ILMerge build pipeline.

## Build & Verify
Build command: VS2019 → `.NET 4.0` class library, ILMerge, copy DLL to `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\Dev/AutoPauseIncluded`
Test command: build succeeds; focus hooks fire via `OnApplicationFocus`/`OnApplicationPause`; simulation pause stops simulation; click-resume resumes.

## Worker
Host: config
Model: config
Fallbacks: config

## Steps
- [x] Step 1: Setup project structure and build pipeline (template mirror)
  - Depends on: none
  - Provides: AutoPauseIncluded project with Loader.cs, PauseManager.cs, mod_info.yaml
  - Result: done — AutoPauseIncluded.csproj (ModPauseIncluded, v4.0), AutoPauseIncluded.cs (Engine/Loader), PauseManager.cs (stub, Application.Pause calls invalid; see Step 2), mod_info.yaml. Builds in scratch workspace /private/tmp/opencode/ws/ModsGuide (Ony + SharedLib compile; ILRepack merge to Debug.Mod.ModPauseIncluded.dll works). Dev-folder copy deferred by user until end.
  - Complexity: Medium
  
- [x] Step 2: Implement focus detection and pause logic (PauseManager)
  - Depends on: Step 1 — project files exist
  - Provides: PauseManager class handling both methods; OnApplicationFocus/OnApplicationPause hooks
  - Result: done — PauseManager.cs: OnApplicationFocus/OnApplicationPause hooks; Method 1 Time.timeScale 0/1.0; Method 2 SpeedControlScreen.Instance.Pause(false,false)/Unpause(false) (bool args unverified); Resume() is a no-op under fullGamePause (click-resume only); fullGamePause=false and resumeOnFocusGain=true are in-code defaults (mod_info.yaml read deferred to Step 3). Compiles clean in scratch workspace.
  - Complexity: Medium
  
- [x] Step 3: Wire config checkboxes and build verification
  - Depends on: Step 2 — PauseManager implemented
  - Provides: mod_info.yaml with "Full Game Pause" (unchecked); click-resume UI
  - Result: done — mod_info.yaml adds flat key `Full Game Pause: false` (no separate "Resume on regained focus" toggle, per user); PauseManager.ReadFullGamePause reads mod_info.yaml beside the DLL (Assembly location), line-by-line key match, fallback false. Scratch build: 0 CS errors/warnings; YAML parses. In-game focus behavior not verified (manual).
  - Complexity: Low

## Success Criteria
- [ ] Mod compiles as a .NET 4.0 library DLL via ILMerge
- [ ] Focus hooks (`OnApplicationFocus`/`OnApplicationPause`) fire on focus loss/gain
- [ ] Simulation pause sets `Time.timeScale = 0`; resume sets it back to 1.0
- [ ] Full-game pause triggers native game pause; click-resume resumes
- [ ] mod_info.yaml contains both checkboxes wired correctly
- [ ] Build copies DLL to dev mods folder

## Notes
- User confirmed: simulation pause is default, auto-resume on focus regain (unconditional); full-game pause via click-resume; config via mod_info.yaml with checkboxes
- User rejected ESC/simulated ESC as a resume option — click-resume only
- Pause mechanism final answer: "Timescale + native"
- Source location: top-level folder, not inside ModsGuide
- Engine base: StartUp<Engine, TranslationMod> with localization
- Single PauseManager class; MonoBehaviour registered by Engine via Unity API

---
*Created: 2026-12-13*
