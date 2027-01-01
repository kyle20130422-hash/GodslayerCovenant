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


## Weekly task tracking protocol

- Weekly assignments are stored under `Documentation/Development/Weekly/`.
- The current assignment is identified by `AGENT_PROGRESS.md` and the current cycle file.
- Cursor and Codex must execute only their named tasks and update the Markdown checkboxes after actual completion.
- A checkbox may be checked only when the report includes evidence: exact command/output, relevant file path, commit SHA, and test result where applicable.
- If blocked, do not check the task. Change the status to BLOCKED and record the exact blocker and evidence.
- Cursor must finish and push its report before Codex starts if the cycle defines that order.
- Both agents must work on the explicitly named weekly branch; do not push these task changes directly to main.
- The agents must push their report and progress-board updates to GitHub. Local-only checkboxes are invisible to ChatGPT.
- At the end of each cycle, ChatGPT reads the remote progress board, both reports, and branch diff; it then updates the task state and prepares the next cycle according to the actual evidence.
- ChatGPT does not silently monitor the repository in the background. The user can ask for a progress review at any time; the next weekly plan is based on the latest pushed state.

### Current cycle

- Cycle: `CYCLE-01_2027-01-01_to_01-07.md`
- Shared branch: `agents/week-01-foundation`
- Cursor first: static review only, no runtime code edits.
- Codex second: UE 5.7.4 local Editor-target build; minimal scaffold fixes only if an actual compile error proves they are needed.
- Status board: `AGENT_PROGRESS.md`
