# Local Setup — Unreal Engine 5.7.4

## Clone repository

Use PowerShell or Windows Terminal:

```powershell
cd D:\UnrealProjects
git clone https://github.com/kyle20130422-hash/GodslayerCovenant.git
cd GodslayerCovenant
git lfs install
```

The source asset pack is not uploaded yet, so `git lfs pull` will have no project assets to retrieve until the LFS upload is completed.

## Open project

Open `GodslayerCovenant.uproject` with Unreal Engine 5.7.4. The project descriptor uses the UE 5.7 engine association.

The first open may require Visual Studio project generation and a C++ build. Build target files use the UE 5.7 build settings version and include order.

## First validation gate

- [ ] The .uproject opens in UE 5.7.4.
- [ ] UnrealBuildTool generates project files without errors.
- [ ] Development Editor / Win64 compiles.
- [ ] Unreal Editor launches.
- [ ] Output Log contains no project-module load failure.

Do not start gameplay implementation until the base C++ module is confirmed to compile.

## If build fails

Collect:
- Full first compiler error (not only the last MSBuild error).
- Unreal Engine version shown in the Editor or Launcher.
- Build configuration and platform.
- Relevant Output Log / Build log section.

Do not delete folders or change build settings blindly. Back up uncommitted files first. Generated folders such as Binaries and Intermediate may be regenerated, but only remove them when the error diagnosis supports that action.
