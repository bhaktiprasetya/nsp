# Changelog

Significant changes to project knowledge: architecture, business rules, data flow, dependencies, build or deployment, and these documents. This is not a copy of the Git log.

Rules:

- Add an entry only when a change affects what a reader needs to know about the project. Skip formatting, typo fixes and routine bug fixes.
- Newest entry first. Use the date (YYYY-MM-DD), a short title, and the headings Added, Changed, Removed or Fixed.
- Name files or modules, not every line. Never include secrets.

## 2026-12-25 - AI-ready repository initialization

### Added

- `AGENTS.md` (primary entry point for AI agents) and `CLAUDE.md`
- `.ai/README.md`, `.ai/PROJECT_OVERVIEW.md`, `.ai/ARCHITECTURE.md`, `.ai/CODE_MAP.md`, `.ai/BUSINESS_RULES.md`, `.ai/DATABASE.md`, `.ai/DATA_FLOW.md`
- `.ai/CODING_STANDARDS.md`, `.ai/DEPENDENCIES.md`, `.ai/BUILD_AND_TEST.md`, `.ai/SECURITY.md`, `.ai/KNOWN_ISSUES.md`, `.ai/CHANGELOG.md`
- `.ai/workflows/BUGFIX.md`, `.ai/workflows/FEATURE.md`, `.ai/workflows/REFACTOR.md`, `.ai/workflows/CODE_REVIEW.md`, `.ai/workflows/DATABASE_CHANGE.md`, `.ai/workflows/DOCUMENTATION_UPDATE.md`

### Changed

- `Web/NSP/AGENTS.md`: header note that points to the root `AGENTS.md` and states which file takes precedence. Existing rules were kept.

### Notes

- No application source, SQL, project file or configuration was changed.
- The content comes from static reading only. Nothing was built, run or connected to a database.
