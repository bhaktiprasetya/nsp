# .ai - Repository Knowledge Index

Project knowledge for AI agents and developers. Start from `/AGENTS.md`, then open only the file you need.

## Files

| File | Purpose |
|---|---|
| `PROJECT_OVERVIEW.md` | What NSP does, its modules, stack, entry points and boundaries |
| `ARCHITECTURE.md` | Components, layers, responsibilities, patterns, constraints |
| `CODE_MAP.md` | Where features, classes and SQL live |
| `BUSINESS_RULES.md` | Rules found in code and SQL, with sources |
| `DATABASE.md` | Databases, tables, procedures, relationships |
| `DATA_FLOW.md` | How records move between components and partners |
| `CODING_STANDARDS.md` | Conventions per component |
| `DEPENDENCIES.md` | Packages, versions, legacy and compatibility limits |
| `BUILD_AND_TEST.md` | Toolchain, build, validation and deployment |
| `SECURITY.md` | Controls, weaknesses, secret handling |
| `KNOWN_ISSUES.md` | Defects, risks and technical debt |
| `CHANGELOG.md` | Significant changes to this knowledge base |
| `workflows/BUGFIX.md` | Steps for a bug fix |
| `workflows/FEATURE.md` | Steps for a feature, screen or job |
| `workflows/REFACTOR.md` | Steps for a behavior-preserving refactor |
| `workflows/CODE_REVIEW.md` | Review checklist |
| `workflows/DATABASE_CHANGE.md` | Steps for schema, procedure and seed changes |
| `workflows/DOCUMENTATION_UPDATE.md` | Steps for keeping these files correct |

## Status labels

| Label | Meaning |
|---|---|
| VERIFIED | Read directly in source, SQL or configuration |
| ASSUMED | Inferred from names or context; check before relying on it |
| UNVERIFIED | Cannot be determined from this repository |
| CONFIRMED | An issue that is visible in the code; not necessarily reproduced |
| SUSPECTED | A possible issue that depends on runtime or closed-source behavior |
| EXECUTED | The command was run, with a known result |
| NOT EXECUTED | The command is documented but was not run |

Unlabelled statements are VERIFIED by static reading. The initial analysis built, ran and connected to nothing.

## Maintenance

- Source code wins over these files. Correct the document when they differ.
- Keep each fact in one file and link to it from the others.
- Update only the affected sections, and remove references to deleted code.
- Update `CODE_MAP.md` when files are added, moved or removed.
- Record significant changes in `CHANGELOG.md`; skip formatting-only edits.
- Never write credentials, hosts or connection values here. Use file and key names.
