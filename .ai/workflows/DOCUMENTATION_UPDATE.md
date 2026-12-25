# Workflow: Documentation Update

## When to use
After a change to a feature, business rule, architecture, database interaction, dependency, execution flow, build step or security control, or when a document is found to be wrong.
Do not use it for formatting, comment, typo or whitespace changes, or for a bug fix that restores documented behavior.

## 1. Required context
- Read: `git diff` of the change, `.ai/README.md` (status labels and file roles), and only the sections found through the table in section 2.
- Skip: every document that the table does not point to. Do not load all of `.ai`.
- Source files: only those needed to verify the statement you are writing.

## 2. Investigation steps
1. Describe the change in one sentence and pick the matching rows:

| Change | Update | Also check |
|---|---|---|
| File, class, screen, batch or job added, moved, renamed or removed | `.ai/CODE_MAP.md` | `.ai/PROJECT_OVERVIEW.md` for a new module |
| Validation, status, calculation or permission rule | `.ai/BUSINESS_RULES.md` | `.ai/SECURITY.md` for permissions |
| Layer, component, entry point or pattern | `.ai/ARCHITECTURE.md` | `AGENTS.md` if agents must act differently |
| Table, column, procedure, view, seed or migration | `.ai/DATABASE.md` | `.ai/CODE_MAP.md`, `.ai/DATA_FLOW.md` |
| Queue, schedule, interface, send flag or Talend job | `.ai/DATA_FLOW.md` | `.ai/CODE_MAP.md`, `.ai/ARCHITECTURE.md` |
| Package, DLL, framework or tool version | `.ai/DEPENDENCIES.md` | `.ai/BUILD_AND_TEST.md`, `AGENTS.md` constraints |
| Build, CI, test or deploy step | `.ai/BUILD_AND_TEST.md` | `.gitlab-ci.yml` for the actual behavior |
| Auth, input handling, file access or secret location | `.ai/SECURITY.md` | `.ai/KNOWN_ISSUES.md` |
| Naming or coding convention | `.ai/CODING_STANDARDS.md` | `Web/NSP/AGENTS.md` for conflicts |
| Defect or debt found or resolved | `.ai/KNOWN_ISSUES.md` | The document that describes the affected behavior |
| Working procedure for agents | The file in `.ai/workflows` | `AGENTS.md` routing table |
| New `.ai` document | `.ai/README.md` | `AGENTS.md` navigation table |

2. Search for old names across all documentation:
   `rg -n "<old name>" AGENTS.md CLAUDE.md .ai Web/NSP/AGENTS.md Web/NSP/AGENTS-SCREEN-PATTERNS.md`
3. Verify the new fact in source, SQL or configuration. Do not take it from another document or a commit message.
4. If source and document disagree beyond your change, source wins. Fix the statement if it is in your scope; otherwise report it.

## 3. Implementation rules
- Edit only the affected rows or paragraphs. Do not rewrite, reorder or restyle the rest of the file.
- Remove outdated references. Do not leave struck-through text or "previously" notes; history belongs in `.ai/CHANGELOG.md` and Git.
- Keep one fact in one file and refer to it from others.
- Keep `.ai/CODE_MAP.md` synchronized: every path it lists must exist, and every new screen, batch or job must have a row.
- Label what you cannot confirm: VERIFIED, ASSUMED, UNVERIFIED, CONFIRMED, SUSPECTED, EXECUTED, NOT EXECUTED, as defined in `.ai/README.md`.
- Never write a credential, host, username or connection value. Name the file and key only, and do not copy the login shown in `Web/NSP/SKILL-build-run.md`.
- Keep it short: tables and paths instead of prose, no source listings, `AGENTS.md` under 150 lines, each workflow file under 120 lines.
- Write in English and use repository-relative paths.
- Preserve existing valid instructions in `Web/NSP/AGENTS.md`, `Web/NSP/AGENTS-SCREEN-PATTERNS.md` and `Web/NSP/docs`. Merge; do not replace.
- Documentation work must not modify application source, project files or configuration.

### Changelog
Add an entry to `.ai/CHANGELOG.md` when the change is significant: new or removed feature, changed rule, schema, flow, dependency, security control or build step. Follow the format of the existing entries and include:
- the date;
- what changed and why, in one or two lines;
- the affected component and documents;
- anything still unverified.

Skip the entry for wording fixes and corrected paths.

## 4. Validation steps
All of these run without the build toolchain:
- Every path named in the changed text exists: check each with `test -e`. Quote paths that contain spaces, such as the `Stored Procedures` folder.
- Every class, method, procedure and table named is found with `rg` in source.
- The old name returns no hits in the documentation, except in the changelog.
- No contradiction between the edited file and `AGENTS.md`.
- `git diff` contains only documentation, with no secret and no unintended reformatting.
- Line limits still hold (`wc -l`).

Build, run and publish commands written in documentation need Windows. Mark each as EXECUTED only if you ran it and saw the result; otherwise NOT EXECUTED.

## 5. Completion criteria
- [ ] Every affected document from the table is updated, and no others
- [ ] Outdated references removed; paths and names verified
- [ ] `.ai/CODE_MAP.md` matches the source for the changed area
- [ ] `.ai/CHANGELOG.md` updated if the change is significant
- [ ] Unverified statements labelled; no secret included
- [ ] Unresolved conflicts between documents and code reported
- [ ] Nothing committed or pushed without explicit permission
