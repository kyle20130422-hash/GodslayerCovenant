# Codex Escalation Template

Use Codex only when a task genuinely requires local autonomous work or complex multi-file debugging.

Copy and fill this template before invoking Codex:

---

Read `AGENTS.md` first. Work only in the checked-out `GodslayerCovenant` repository and preserve all unrelated user changes.

## Objective
[One bounded outcome.]

## Context
[Relevant system specification and exact existing files.]

## Allowed changes
[List exact files/directories that may be changed.]

## Must not change
[List unrelated systems and confirmed design decisions.]

## Commands to run
[Exact build/test/editor commands.]

## Acceptance criteria
[Observable conditions, not vague quality goals.]

## Report required
- Modified files
- Design/implementation summary
- Exact commands and exit codes
- Compiler errors or warnings
- Manual Editor test steps and observed result
- Commit/branch and uncommitted changes
- Remaining limitations

Do not report success unless the commands actually pass.
