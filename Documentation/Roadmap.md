# Development Roadmap

This roadmap is a proposal for implementation order. The user can reprioritize it at any time.

## Phase 0 — Project foundation
- [x] Create dedicated GitHub repository.
- [x] Add project README, AI instructions, design status labels, story archive, confirmed world facts, weapon rarity, asset pipeline, and AI role split.
- [ ] Confirm local UE 5.7.4 installation and Visual Studio toolchain.
- [ ] Add Unreal project descriptor and C++ module scaffold.
- [ ] Confirm clean local compile.
- [ ] Configure Git LFS on the user's local machine and verify a small test asset.

## Phase 1 — First playable vertical slice
- [ ] Third-person character movement, camera, ground detection, sprint, jump, dodge.
- [ ] Stamina and health components.
- [ ] Basic lock-on targeting.
- [ ] One test weapon and hit detection.
- [ ] One basic enemy with telegraph, attack, recovery, hit reaction, and death.
- [ ] One checkpoint/rest point with respawn.
- [ ] Temporary greybox test arena.
- [ ] Keyboard/mouse input remapping.

## Phase 2 — Main menu and character foundation
- [ ] Main menu and settings.
- [ ] Character profile and save slots.
- [ ] Character creation flow.
- [ ] Race/origin/class choices only after the user re-confirms current design.
- [ ] Character model, body/head customization, material variation, and animation integration.

## Phase 3 — Combat depth
- [ ] Weapon data assets and six rarity tiers.
- [ ] Weapon movesets, stamina costs, hit reactions, poise/stagger, guard and parry if approved.
- [ ] Attributes and build progression after balancing decisions.
- [ ] Weapon upgrades, crafting, drops, and inventory.
- [ ] Magic, racial skills, elemental effects after current specifications are confirmed.

## Phase 4 — Enemies, bosses, and encounters
- [ ] Enemy archetypes and behavior framework.
- [ ] Boss framework with phases, telegraphs, arenas, rewards, and lore hooks.
- [ ] First fully animated boss encounter.
- [ ] Boss and enemy encounter tuning.

## Phase 5 — World and narrative
- [ ] Confirm world timeline and geography.
- [ ] Define human realm, Hell/underworld, and Dragon Clan territories.
- [ ] Region streaming / World Partition strategy.
- [ ] NPC, faction reputation, dialogue, quests, and consequences.
- [ ] Main story and ending structure approved by the user.

## Phase 6 — Production and shipping
- [ ] Art direction lock and asset quality targets.
- [ ] Animation, VFX, audio, UI polish.
- [ ] Performance, memory, save integrity, accessibility, and localization.
- [ ] Packaging, installer, crash reporting, and release pipeline.

## Scope rule

Do not build the entire open world before the combat loop is fun and robust. Do not fill the project with placeholder assets merely to make it appear large.
