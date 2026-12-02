---
description: Run the manual pre-release checklist (build, tests, frontend checks, secrets, existing-database use) and report
disable-model-invocation: true
---

Run the pre-release checklist for the current branch. This project has no pipeline on this branch, so every check is run by hand. Report each item as pass, fail or not run, with the evidence.

1. **Working tree:** `git status --short` and `git log --oneline -10`. Say what is uncommitted.
2. **Backend** (from `Source/Backend`): `dotnet build AcMECloud.slnx --no-incremental` must show 0 errors and 0 warnings; `dotnet test AcMECloud.slnx` must pass. Give the test count.
3. **Frontend** (from `Source/Frontend/{app}`, each of the four apps `sso-login`, `admin`, `head-office`, `branch-office`): `npm ci` if needed, then `npm run check` with zero warnings. Run the apps one after another and report each.
4. **Shared frontend code:** the files under `src/app`, `src/designSystem` and the tooling of the four apps must still match `admin` (rule F-15). List any file that differs and say whether it is a known deviation.
5. **Secrets:** `git grep -n -i -E "password=|pwd=|BEGIN [A-Z ]*PRIVATE KEY|eyJ[A-Za-z0-9_-]{15,}\."` over tracked files. Report file and line only, never the value. Known: the committed development JWT key is by design.
6. **Dependencies:** `dotnet list package --vulnerable --include-transitive` (backend) and `npm audit --omit=dev` (each app).
7. **Existing databases untouched:** `git diff --name-only <base>..` must add no `.sql` file, and `git grep -n -i -E "(CREATE|ALTER|DROP|TRUNCATE|RENAME) +(TABLE|PROCEDURE|FUNCTION|VIEW|INDEX|DATABASE)" -- Source/Backend/src` must find only the log sink of `AcmeCloud_AuditLog` (`MySqlLogSink`). No EF Core migration exists. Scaffolded files under `Source/Backend/src/Shared/AcMECloud.Persistence/Entities` show no hand edit, and every existing object used since the base is recorded in its service's `.claude/architecture/{S}/database.md`.
8. **Environment files:** the Live and Pilot `appsettings` hold placeholders, not real secrets (`git diff <base>.. -- "**/appsettings.Live.json" "**/appsettings.Pilot.json"`).
9. **Notes:** `git status` shows the architecture notes and `Doc/` changed together with the code that needed it.

End with a go / no-go line and the list of failed or not-run items. Do not commit, tag or deploy.
