# AI Agent Instructions — Godslayer Covenant

Read this file before editing anything. Also read:
- `Documentation/Project/PROJECT_STATUS.md`
- `Documentation/World/SPECIES_AND_POLITICS.md`
- `Documentation/Systems/WEAPON_RARITY.md`
- `Documentation/Story/MAIN_STORY_DRAFT.md`
- `Documentation/Development/AI_WORKFLOW.md`

## Hard project constraints

1. Target **Unreal Engine 5.7.4**. Do not upgrade, downgrade, or change engine association without the user's explicit decision.
2. The project is a third-person dark-fantasy action RPG inspired by the broad Soulslike design space. Do not copy protected characters, locations, assets, dialogue, or proprietary content from other games.
3. This repository is the source of truth. Never claim that local work is in GitHub until the commit is visible in this repository.
4. Do not claim Unreal C++ compiles, assets import, or gameplay works unless an Unreal 5.7.4 build/editor test actually ran and its result is available.
5. Do not create fake placeholder binary files, empty giant files, or meaningless assets to inflate repository size.
6. Keep large binary assets in Git LFS. Do not commit `Binaries/`, `Intermediate/`, `Saved/`, or `DerivedDataCache/`.
7. Never overwrite or delete user-supplied assets without an explicit request. Keep source assets and imported Unreal assets distinguishable.
8. Do not expose API keys, credentials, tokens, private URLs, or personal data in source files or commits.

## Canonical design status

Use these labels in design and implementation:
- **CONFIRMED** — the user has explicitly approved this fact.
- **LEGACY / UNCONFIRMED** — preserved from older AI-generated notes; not current canon.
- **PROPOSAL** — a new suggestion awaiting user approval.
- **OPEN** — a decision is missing.

Never silently promote LEGACY or PROPOSAL to CONFIRMED. If a code/data implementation needs an OPEN decision, use a configurable placeholder and document the assumption, or ask the lead assistant/user before hard-coding it.

Important distinction: the confirmed **Dragon Clan** is not automatically the same as the old draft's **Dragonkin** race or Dragonkin sub-races.

## Collaboration roles

- ChatGPT: lead designer/architect; writes code and documentation; owns feature scope and GitHub integration.
- Cursor: local code navigation, targeted inspection, formatting, small focused edits, and collecting local test output. Conserve its quota.
- Codex: expensive specialist for complex multi-file local edits, Unreal build/debug tasks, or tasks requiring autonomous local tooling. Do not use it for routine code generation that the lead assistant can commit directly.
- User: product owner, final design authority, hands-on game testing, and source of external assets. Ask the user for generated/downloaded assets only when a precise asset requirement exists.

Do not duplicate another agent's work. Before editing, inspect current git status and recent changes. Do not discard uncommitted user work.

## Engineering practices

- Prefer C++ for reusable runtime systems; use Blueprint for designer-authored tuning, animation graphs, UI layout, and level assembly where appropriate.
- Use Unreal's Enhanced Input when setting up player controls unless a documented reason says otherwise.
- Keep gameplay systems modular and data-driven. Avoid a single monolithic character class.
- Use Unreal reflection correctly: UCLASS/USTRUCT/UENUM, UPROPERTY, UFUNCTION as required by serialization, editor exposure, and Blueprint integration.
- Use soft references / Asset Manager patterns for large optional content where appropriate.
- Do not make assumptions about third-party plugins. Verify availability in UE 5.7.4 before depending on one.
- Keep public headers minimal; do not include large engine headers unnecessarily.
- Every new system should include: purpose, ownership, public API, dependencies, setup steps, and test plan.
- Prefer small coherent commits. For large work, use a feature branch and a pull request rather than pushing unreviewed changes directly to `main`.

## Test and handoff requirements

For every code change, report:
1. Files changed.
2. What changed and why.
3. Build/test commands actually run.
4. Exact results and any failures.
5. What remains unverified.

Do not mark a task complete based only on source inspection. Never invent build logs or screenshots.
