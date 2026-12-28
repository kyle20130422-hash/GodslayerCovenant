# Project Status

**Last updated:** 2026-12-28  
**Engine target:** Unreal Engine 5.7.4  
**Repository:** `kyle20130422-hash/GodslayerCovenant`

## Current status

Initial repository foundation and a minimal Unreal C++ project scaffold have been committed.

- [x] Dedicated GitHub repository confirmed.
- [x] Project README and root agent instructions committed.
- [x] Cursor always-on project rule committed.
- [x] Confirmed world/political facts and weapon rarity documented.
- [x] Old story outline summarized and clearly labeled LEGACY / UNCONFIRMED.
- [x] Original early project notes preserved verbatim in the archive folder.
- [x] AI role split, Codex escalation template, Cursor first-inspection task, asset workflow, and local setup documented.
- [x] Unreal 5.7 project descriptor, C++ module, Game target, Editor target, and basic config files committed.
- [ ] User confirms local UE 5.7.4 installation and Visual Studio toolchain.
- [ ] First clean C++ build on the user's PC.
- [ ] Initial playable vertical slice.
- [ ] Prototype binary asset pack uploaded through Git LFS.

**Important verification boundary:** GitHub source presence is confirmed. UnrealBuildTool compilation, Editor launch, content import, and gameplay are not yet verified. Do not describe the project as compiled or playable until the user/local agent provides actual test evidence.

## Engine and implementation baseline

- Unreal Engine 5.7.4.
- Project descriptor EngineAssociation: `5.7`.
- Target build settings: `BuildSettingsVersion.V6`.
- Include order: `EngineIncludeOrderVersion.Unreal5_7`.
- C++ owns reusable gameplay/runtime systems.
- Blueprint owns designer-facing configuration, Animation Blueprints, UI layout, and level assembly where sensible.
- Enhanced Input plugin is enabled; Input Actions and Mapping Context assets are not yet created.
- Data Assets / Data Tables should carry tunable weapon, enemy, item, class, and ability data where appropriate.
- Use Git LFS for large source assets and Unreal binary assets.

## Initial playable-slice target

The first meaningful vertical slice should prove the core game loop rather than attempt the whole open world at once:

1. Boot flow and main menu.
2. Character creation data flow (only confirmed options; unresolved choices remain configurable).
3. Third-person player movement and camera.
4. One weapon with light/heavy attacks, dodge, stamina, hit reactions, and lock-on.
5. One enemy with a readable telegraph/attack/recovery loop.
6. One checkpoint/resting point and death/respawn loop.
7. One small environment using replaceable art assets.
8. Save/load of character and checkpoint data.

The user may revise this order. This is a PROPOSAL roadmap, not fixed canon.

## Design authority

The user is the final authority. CONFIRMED rules are in:
- `Documentation/World/SPECIES_AND_POLITICS.md`
- `Documentation/Systems/WEAPON_RARITY.md`

Older material is preserved in:
- `Documentation/Archive/LEGACY_NOTES.md`
- `Documentation/Archive/ORIGINAL_EARLY_NOTES.txt`
- `Documentation/Story/MAIN_STORY_DRAFT.md`

Legacy materials must not silently override current confirmed decisions.
