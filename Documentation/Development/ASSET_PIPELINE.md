# Asset Pipeline and External Asset Requests

## Principle

Ask the user to search for or generate external assets only when the current feature has a concrete asset requirement. Do not ask for a random collection of models in advance.

Meshy AI is available as an optional 3D asset-generation tool. It is not assumed to be suitable for every asset; check output topology, UVs, materials, skeleton, animation compatibility, scale, and license before use.

## Asset request template

Every request to the user should specify:
- Asset name and intended in-game use.
- Required format (for example FBX, GLB, PNG, WAV); Unreal import target.
- Scale and orientation (centimeters, forward axis, origin/pivot).
- Polygon/LOD expectations.
- UV layout and material slots.
- Texture maps and target resolutions.
- Skeleton and retargeting expectations for animated characters.
- Required animations and naming.
- Collision requirements.
- Whether source project files are required.
- Licensing and attribution requirements.
- Acceptance checks before the asset is integrated.

## Unreal import discipline

- Preserve source files in a clearly named source-art location until imported and verified.
- Import to organized `Content/` folders; do not mix raw sources with generated `.uasset` files.
- Use consistent asset prefixes where practical (for example SM_, SK_, T_, M_, MI_, ABP_, AN_, SFX_).
- Check scale, orientation, normals, materials, skeleton compatibility, LODs, collision, and animation retargeting.
- Keep licensed source and attribution records in `Documentation/Assets/ATTRIBUTION.md` when needed.

## Existing prototype asset pack

An earlier asset package exists as `GodslayerCovenant_GameData_v0.1.zip` outside this repository. It contains:
- 2 concept maps (one political-relationship graphic and one explicitly non-final world-map exploration draft).
- 6 visual faction-emblem proposals.
- 6 weapon-rarity UI icons.
- 8 PBR material sets (BaseColor, DirectX normal, ORM, Height; 32 texture images total; source README describes 2048×2048 maps).
- 11 GLB low-poly prototypes (6 weapon prototypes and 5 environment props).
- 6 WAV prototypes (environment and action sounds).
- JSON for confirmed species/political relations and weapon rarity.
- An archive of old, unconfirmed notes.

These are prototypes, not final AAA assets. Their current binary files have **not yet been uploaded to this repository**. Upload them through a local Git LFS workflow after confirming storage/quota. Do not recreate or pretend the files are already in GitHub.
