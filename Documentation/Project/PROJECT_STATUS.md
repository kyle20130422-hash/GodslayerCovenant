# Project Status

**Last updated:** 2026-12-28  
**Engine target:** Unreal Engine 5.7.4  
**Repository:** `kyle20130422-hash/GodslayerCovenant`

## Current status

This is the initial repository foundation: project identity, collaboration rules, canon labels, story/lore records, asset workflow, and roadmap.

- [x] Dedicated GitHub repository confirmed.
- [x] Initial project README and agent instructions committed.
- [ ] Local Unreal Engine 5.7.4 installation confirmed by user.
- [ ] Unreal project scaffold and module targets created.
- [ ] First clean C++ build on the user's PC.
- [ ] Initial playable vertical slice.
- [ ] Final character/animation/assets pipeline.

No gameplay feature should be described as implemented until it exists in the repository and has been tested in Unreal 5.7.4.

## Engine and implementation baseline

- Unreal Engine 5.7.4.
- C++ owns reusable gameplay/runtime systems.
- Blueprint owns designer-facing configuration, Animation Blueprints, UI layout, and level assembly where sensible.
- Enhanced Input is the default input framework to evaluate.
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

Older material is preserved in `Documentation/Archive/LEGACY_NOTES.md` and must not silently override current confirmed decisions.
