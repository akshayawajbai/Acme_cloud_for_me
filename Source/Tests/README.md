# Source/Tests

Test assets that are not xUnit projects. The xUnit tests stay in `Source/Backend/tests/`, mirroring the source folders (backend-api-standards 0.23). The frontend has no tests.

| Folder | Holds | Run |
|---|---|---|
| `E2E/{Service}/{feature}/` | PowerShell end-to-end scripts (`e2e-*.ps1`) and their fixtures (none yet; create the folder with the first script) | Against a running API (usually through the gateway, `http://localhost:5200`) and a development database; each script's header says what it needs |
| `Database/{Service}/{feature}/` | `db-check-*.sql`: **read-only** checks of the existing objects a feature uses (`SELECT`, `EXPLAIN` of an existing query or of a procedure's statement, `SHOW CREATE PROCEDURE` to compare parameters) (none yet); never DDL, never seed rows, never a write to `admin_portal` / `AcmeCloud_SDB` | `mysql --login-path=... --default-character-set=utf8mb4 --execute="source {file}"` against the development copy the owner named |
| `Performance/` | Load-test plans and their thresholds | Not started (`Performance/README.md`) |

- A script finds the repository root with `$PSScriptRoot` and four levels up (`Source/Tests/E2E/{Service}/{feature}`). Keep that depth when you add one, or fix the path.
- Test data is fictional, created by the test and removed by the test. A test that was not run is reported as not run.
- Never commit a password, token or connection string in a script here; read them from the environment.
