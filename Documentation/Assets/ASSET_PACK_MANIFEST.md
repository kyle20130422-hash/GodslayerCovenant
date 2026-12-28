# Existing Prototype Asset Pack — Manifest

**Source archive:** `GodslayerCovenant_GameData_v0.1.zip`  
**Archive size in the prior workspace:** approximately 51.6 MB  
**Status in this repository:** inventory documented; binary assets have **not** yet been committed to GitHub.

## Inventory

| Category | Count | Status |
|---|---:|---|
| World-map / political concept images | 2 | One is an explicitly non-final world-map exploration draft; one illustrates confirmed political facts |
| Faction-emblem visual concepts | 6 | Visual proposals only |
| Weapon-rarity UI icons | 6 | Prototype icons |
| PBR texture sets | 8 sets / 32 maps | 2048×2048 per source README; BaseColor, DirectX Normal, ORM, Height |
| GLB models | 11 | Six weapon prototypes and five environment prop prototypes |
| WAV audio | 6 | Three ambience loops and three action sounds |
| Preview sheets | 2 | Model and PBR overviews |
| Design data | JSON + legacy text | Confirmed facts and archived old notes |

## PBR set names

- WeatheredStone
- AshGround
- AgedIron
- CharredWood
- WornCloth
- DarkBasalt
- DragonScale
- EmberMetal

## GLB prototypes

Weapons:
- Common sword
- Uncommon spear
- Rare dagger
- Epic hammer
- Legendary greatsword
- Mythic dragon blade

Environment props:
- Ancient altar
- Ancient bell
- Dwarven anvil
- Resting fire
- Ruined stone arch

## Audio prototypes

- Ashland wind ambience loop
- Bonfire loop
- Ancient low drone loop
- Weapon slash
- Metal strike
- Heavy ancient bell strike

## Upload plan

The original binary pack is not silently assumed to be in GitHub. When ready:
1. Extract the original GameData ZIP locally.
2. Install Git LFS (`git lfs install`).
3. Copy the source assets into a versioned folder such as `SourceAssets/GameData_v0.1/`.
4. Verify `.gitattributes` tracks the relevant binary formats.
5. Run `git lfs track` only if an additional file format is required.
6. Commit and push using Git LFS.
7. Confirm LFS objects are downloadable after push.

Do not convert these prototypes into final canon. All maps, badges, prototypes, materials, and sounds are replaceable draft assets.
