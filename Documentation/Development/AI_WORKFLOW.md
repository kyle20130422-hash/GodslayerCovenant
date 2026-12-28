# AI Collaboration Workflow

The user's goal is to conserve Cursor and especially Codex usage. ChatGPT should do the largest share of planning, code authoring, documentation, and GitHub integration that can be completed through available tools.

## Role split

### ChatGPT — Lead designer, architect, and GitHub contributor
- Own the system architecture and feature specifications.
- Write source code and documentation directly where possible.
- Commit text/source files to the GitHub repository using the connected GitHub integration.
- Review agent diffs and build logs.
- Prepare precise tasks for local tools.
- Identify assets needed and specify their technical requirements.
- Do not claim a local Unreal build or visual test was performed unless the user supplies evidence or an actual build tool ran.

### Cursor — Local development assistant
- Use for repository navigation, reference search, code understanding, targeted file edits, formatting, and collecting compiler/editor output.
- Conserve quota; avoid asking Cursor to generate entire systems already authored by ChatGPT.
- Prefer one focused inspection or small task at a time.
- Cursor instructions are in `.cursor/rules/godslayer-project.mdc`.

### Codex — Specialist for expensive local work
- Reserve for difficult multi-file changes, complicated Unreal C++ build failures, editor automation that needs autonomous local operations, or hard debugging that Cursor cannot reasonably complete.
- Do not spend Codex quota on routine documentation, simple code generation, renaming, or tasks that ChatGPT can commit directly.
- Codex must read `AGENTS.md` before acting.

### User — Product owner and asset provider
- Final authority over game design and lore.
- Finds or commissions external character/weapon/environment/animation/VFX/audio assets when requested.
- Runs the game in the local Unreal Editor and reports actual results.
- Meshy AI is an available optional asset-generation helper; request it only when a concrete asset requirement has been defined.

## Standard feature workflow

1. ChatGPT writes a brief design/technical spec and defines acceptance criteria.
2. ChatGPT creates/updates source and documentation on a feature branch where practical.
3. Cursor inspects relevant files and performs inexpensive local checks.
4. If local Unreal compilation or complex multi-file work is needed, Codex receives one complete, bounded task with exact files, constraints, commands, and expected report format.
5. User or local agent runs Unreal Engine 5.7.4 build/editor tests.
6. ChatGPT reviews results, fixes issues, updates docs, and records verification status.

## Branch and commit rules

- `main` is the stable baseline.
- Prefer branches such as `feature/player-controller`, `feature/character-creation`, `fix/input-mapping`, and `docs/story-bible`.
- Keep commits small and descriptive.
- Do not use force-push or destructive history rewrites.
- Never discard uncommitted local work.
- After a local agent changes files, inspect the diff before merging or committing.
- When using a pull request, include summary, test evidence, screenshots/logs if relevant, and remaining risks.

## Result report template

- Task:
- Files changed:
- Implementation summary:
- Commands run:
- Build/test result:
- Manual Unreal Editor test:
- Known issues:
- Commit / branch / PR:
