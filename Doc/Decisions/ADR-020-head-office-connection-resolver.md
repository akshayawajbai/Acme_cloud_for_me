# ADR-020: A per-request head-office database connection, from server-side settings

- **Date:** 2026-12-01
- **Decided by:** the owner (direction given 2026-12-01, D-HO01.3; approved 2026-12-01, D-HO01.4)
- **Status:** Accepted (2026-12-01, D-HO01.4)
- **Source:** `Doc/Migration/HeadOffice/01-SignIn/DECISIONS.md` (HO-Q2, HO-Q3, HO-Q11); analysis `Doc/Migration/HeadOffice/00-Analysis/ANALYSIS.md` section 6.1. Settles D2 of `Doc/Migration/Admin/00-Analysis/ANALYSIS.md` for the head-office sign-in.

## Context

- **The legacy model.** The legacy portal keeps one database per head office (`sdbinm`, `bsgrmg`, ...). It builds the connection string from `admin_portal.head_office` (`HOST_NAME`, `DB_NAME`, `USERNAME`, and `PASSWORD` in plain text), and stores it in a process-wide singleton. Concurrent users can then reach each other's databases.
- **AcMECloud today.** Every service has one fixed `ConnectionStrings:ConnString`, and nothing resolves a head-office database per request.
- **The owner's direction:**
  - keep the `admin_portal` connection unchanged;
  - take the head-office code and `DB_NAME` from `admin_portal.head_office`;
  - take the credentials from server-side settings (Auth API user secrets in Development), never from `head_office.PASSWORD`;
  - no hard-coded credentials and no fallback to `admin_portal`;
  - only registered **and activated** head offices.

## Decision

1. **The resolver.** `AcMECloud.Persistence` gets the resolver, registered **scoped** (built as `IHeadOfficeDapperHandlerFactory` / `HeadOfficeDapperHandlerFactory`, which hands out a `HeadOfficeDapperHandler` per database, and Auth's `HeadOfficeSignInSourceFactory`, which reads `head_office`; it also refuses reserved database names and an unencrypted connection, security review 2026-12-01). It never holds a "current tenant" in a static or singleton. `ResolveAsync(headOfficeCode)` works like this:
   - It reads the head office from `admin_portal.head_office` with the service's existing `admin_portal` connection: `HEAD_OFFICE_CODE`, `HEAD_OFFICE_NAME`, `STATUS`, `DB_NAME`. It never reads `HOST_NAME`, `USERNAME` or `PASSWORD`.
   - It refuses a code that is unknown, or whose `STATUS` is not 2 (Activated), with "not available". **This is a deliberate security improvement on the legacy, which signs in any registered head office.**
   - It checks `DB_NAME` against `^[A-Za-z0-9_]{1,64}$`.
   - It builds the connection with `MySqlConnectionStringBuilder`: `Server`, `Port`, `UserID`, `Password`, `SslMode` from the settings section `HeadOfficeDatabase`, and `Database` = `DB_NAME`. Nothing is concatenated.
   - When the setting is missing or the database cannot be reached, it answers "not available". There is **no fallback** to `admin_portal` or any other database.
2. **Settings.** `HeadOfficeDatabase:{Server, Port, User, Password, SslMode}` comes from user secrets in Development and from environment variables in Pilot, Staging and Live. The committed `appsettings*.json` files hold placeholders only. The section is one account for the head-office tier. A per-code override can be added later without changing callers.
3. **Where the code comes from.**
   - At sign-in: the head-office code typed by the user.
   - After sign-in: **only** the `HeadOfficeCode` claim of the token (ADR-021). No endpoint reads a head-office code or database name from a body, query string or header to select a database.
4. **Who uses it.** Phase HeadOffice 01: the Auth service only. Later head-office phases move their services onto it; each one updates `Platform/database.md`.

## Consequences

- **The account.** The head-office account in the settings needs only what the phases use. For phase 01: SELECT on `user_info`, `user_role`, `branch_office`, `rights_activities`, `rights_user`, and UPDATE on `user_info`, in each head-office database. A dedicated account is recommended over `root` (HO-Q18).
- The `head_office` row is read on every resolution. It may be cached for a short time (at most 5 minutes) per code.
- A head office that is deactivated after a user signed in keeps working until the token expires, as for ADR-018's session values.
- `Platform/database.md`, `Platform/backend.md` and the `existing-database` skill gain a "head-office database" section. Rules 0.24 and 0.25 are unchanged: the head-office databases are existing databases, used as they are.
