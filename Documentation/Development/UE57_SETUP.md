# Unreal Engine 5.7.4 Setup

## Project target

This repository targets Unreal Engine **5.7.4**. The `.uproject` EngineAssociation uses the 5.7 engine family identifier; verify that the local Launcher installation is the 5.7.4 hotfix.

## Required local tools

- Unreal Engine 5.7.4.
- Visual Studio 2022 with the C++ desktop development workload and Unreal-compatible components.
- Git for Windows.
- Git LFS (run `git lfs install` once).
- Cursor (optional local navigator/editor).
- Codex (reserve for complex local tasks only).

## First local setup

1. Clone `https://github.com/kyle20130422-hash/GodslayerCovenant.git`.
2. Run `git lfs install`.
3. Open `GodslayerCovenant.uproject` with Unreal Engine 5.7.4.
4. Generate Visual Studio project files if prompted.
5. Build the `GodslayerCovenantEditor` target in Development Editor / Win64.
6. Open the project in Unreal Editor.

## Build settings

The initial target files use:
- `BuildSettingsVersion.V6`
- `EngineIncludeOrderVersion.Unreal5_7`

These are aligned with UE 5.7 target settings. See Epic Developer Community migration/build reports: https://forums.unrealengine.com/t/project-update-with-ue-5-7-impossible/2698938

## Verification status

The project descriptor and initial source scaffold are committed, but this cloud environment does not have UnrealBuildTool or Unreal Editor. Therefore no successful C++ compilation or Editor launch is claimed yet. The first local compile is the next verification gate.
