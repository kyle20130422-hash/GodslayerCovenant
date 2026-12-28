# Cursor: First Inspection Task

Cursor usage should remain small. Do not ask Cursor to rebuild the project or write a complete gameplay system for this task.

1. Open the repository root.
2. Read `AGENTS.md`, `.cursor/rules/godslayer-project.mdc`, and `Documentation/Development/UE57_SETUP.md`.
3. Inspect the project descriptor and the three initial C++ build files:
   - `GodslayerCovenant.uproject`
   - `Source/GodslayerCovenant.Target.cs`
   - `Source/GodslayerCovenantEditor.Target.cs`
   - `Source/GodslayerCovenant/GodslayerCovenant.Build.cs`
4. Check for obvious syntax or path/name mismatches only.
5. Do not rewrite the architecture or create gameplay classes.
6. Report findings in a concise list. Do not spend time on aesthetic refactoring.

If the user has not cloned the repository or installed UE 5.7.4, stop after static inspection and report that local build validation is not yet possible.
