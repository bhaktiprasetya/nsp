# CLAUDE.md

Entry point for Claude Code. **Read `AGENTS.md` first and follow all of its rules**; they apply to Claude Code unchanged and are not repeated here.

## Loading order

1. `AGENTS.md`: rules, constraints, task routing.
2. The one workflow in `.ai/workflows/` that matches the task.
3. `.ai/CODE_MAP.md` to locate files.
4. Only the `.ai/*` docs that the task routing table names.
5. The affected source files and their direct dependencies.

For Web screens, also use `Web/NSP/AGENTS.md`. If it conflicts with source code or the root `AGENTS.md`, those win.

Do not load every document up front. Put shared guidance in `AGENTS.md` or `.ai/`, not in this file.
