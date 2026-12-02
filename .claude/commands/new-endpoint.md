---
description: Add one backend endpoint to a service, with its tests and notes, on the existing database objects
argument-hint: <Service> <Feature> <Action>
---

Add the endpoint **$2** to the feature **$1** of the service **$0** (arguments: service, feature, action). If any of the three is missing, ask for it before you start. If the endpoint belongs to a migration phase, the phase document in `Doc/Migration/` sets its scope (`.claude/skills/migration/SKILL.md`).

Work in this order and stop to ask when a business rule is not written down:

1. **Find the nearest existing feature.** Query the graph (`graphify query "<feature words>" --budget 1500`, see `CLAUDE.md` "Finding code"); if there is no graph, grep `Source/Backend/src/Services/$0/**/Controllers`. Open the real controller, service, repository and validator of the closest feature and mirror them.
2. **Load only what applies:** `.claude/skills/backend-api-standards/SKILL.md` (checklist section 3 and the rules it names), `.claude/architecture/$0/backend.md` and `.claude/architecture/$0/database.md`. Read `references/templates.md` of the skill only if the feature is new from scratch.
3. **Existing database objects:** follow `.claude/skills/existing-database/SKILL.md`: find the existing table, procedure or query the endpoint needs (phase document, legacy source, scaffolded entities, or ask), use it exactly as it is, re-scaffold only if an entity is missing. Never create or alter anything in `admin_portal` / `AcmeCloud_SDB`; if an object is missing, wrong or slow, stop and report it.
4. **Code** in layer order: constants (`StoredProcedure.cs`, `Params.cs`, `QueryText.cs` with the existing names and text, the service message catalog, `ApiActionName`), input and output DTOs, repository interface and implementation (EF Core context for simple CRUD, Dapper for existing procedures and queries), service contract and implementation, validator, controller action (one return line), DI if needed.
5. **Tests in the same change**, in the mirrored folders (`API.Tests/Controllers`, `API.Tests/Validators`, `Application.Tests/Services`). Include the refusal cases.
6. **Prove it:** `dotnet build AcMECloud.slnx --no-incremental` (0 errors, 0 warnings) and `dotnet test AcMECloud.slnx` from `Source/Backend`.
7. **Review:** run the `standards-reviewer` agent on the diff, and the `security-reviewer` agent if the action reads or writes user data. Fix what they find.
8. **Notes:** run the `doc-sync` agent (service note including the existing objects used, Platform note, `Doc/`).

Do not commit. Report the files changed, the test counts before and after, and anything you could not settle.
