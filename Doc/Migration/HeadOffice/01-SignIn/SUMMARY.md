# Phase HeadOffice 01: Summary

- **Status:** built and checked, **waiting for the owner's acceptance** (the sign-in with the real password is the owner's test). Not accepted yet.
- **Date:** 2026-12-01
- **Decisions:** `DECISIONS.md` D-HO01.1 to D-HO01.5; ADR-020, ADR-021, ADR-022 (Accepted). Contract: `API.md`. Details: `LOG.md`.

## What it delivers

- **Head-office sign-in** at `sso-login` (5201) with Head Office Code, User Name and Password:
  - the head office's own database is chosen per request from `admin_portal.head_office.DB_NAME`, with the dedicated `acme_ho_auth` account from the user secrets;
  - activated head offices only, with no fallback to `admin_portal`;
  - one generic error for every refusal;
  - branch users refused.
- **The hand-over** to the `head-office` portal (5203). The session carries the portal, the organization ("Salesian Province of Chennai") and the user.
- **The menu:** the legacy head-office menu (147 entries, four levels) after the legacy per-head-office rules. `sdbinm` sees 124 entries. Every page except Home says "Under Development".
- **Change Password** in the profile menu, on the head office's own database. **Sign Out** to `sso-login`.
- **Portal isolation:**
  - every protected endpoint declares its portals;
  - a head-office token, Admin role 1 included, gets 403 from every admin-portal endpoint;
  - a token without a portal gets 401.
- **Database:**
  - `002-acme-menu-head-office.sql` (AcMECloud's `acme_` objects only), run on the development `admin_portal`;
  - no legacy table or row changed; the `acme_` objects created in `sdbinm` by mistake are removed.

## Checks

| Check | Result |
|---|---|
| Backend build (`--no-incremental`) | 0 warnings, 0 errors |
| Backend tests | 1 801 passed, 0 failed (portal isolation, head-office sign-in, coverage tests in all 16 APIs) |
| `npm run check` | passes in `admin`, `sso-login`, `head-office`, `branch-office`; shared files identical (F-15) |
| Standards and security reviews | run; findings fixed or reported (`HISTORY.md`) |
| Database operations | each validated (`PROPOSED-SQL.md`, "Executed"); the menu equals the legacy sitemap |
| Live API checks | gateway -> Auth -> `sdbinm` through `acme_ho_auth` works; refusals generic (`LOG.md` section 5) |
| Real sign-in, 5203 landing, menu, Change Password, admin regression | **not run: needs the owner's passwords** (below) |

## How to test

**1. Start the backend.** Use one window per process, from `Source/Backend`, with the https profiles (ADR-015):

```powershell
dotnet run --project src/Services/Auth/AcMECloud.Auth.API --launch-profile https          # https://localhost:5205
dotnet run --project src/Gateway/AcMECloud.Gateway --launch-profile https                  # https://localhost:5200
dotnet run --project src/Services/Administration/AcMECloud.Administration.API --launch-profile https   # optional: admin Reply Ticket and the 403 check
```

**2. Start the apps.** Use one window each, from `Source/Frontend/{app}`:

```powershell
cd sso-login;   npm run dev     # http://localhost:5201
cd head-office; npm run dev     # http://localhost:5203
cd admin;       npm run dev     # http://localhost:5202 (admin regression)
```

**3. Head-office sign-in:**
1. Open `http://localhost:5201`.
2. Enter Head Office Code `sdbinm`, User Name `sdbinm` and your password, then Sign In.
3. Expected:
   - the browser lands on `http://localhost:5203`;
   - the header shows "Salesian Province of Chennai" and the user;
   - the menu shows Home, Users, Office, Data, Budget, Reports, Tools, Ticketing and Help, with the sub-headings of the deeper levels;
   - there is no Monitor menu and no Reports > Books of Accounts (the legacy rules for SDBINM);
   - any page except Home says "Under Development".

**4. Profile menu:**
- Change Password: enter the current and the new password. Then sign out and sign in again with the new one.
- The legacy portal accepts the same password, because the encryption is the same.
- Sign Out returns to 5201.

**5. Refusals:**
- A wrong password, an unknown code, or a deactivated head office all answer "Invalid User Name And Password.".

**6. Admin regression:** at `http://localhost:5202/login`, enter `portal` / `admin` / the admin password. The admin menu, Users, Roles, Rights and Reply Ticket work as before.

**7. Isolation** (optional, a developer check):
- While signed in to 5203, take the token from the browser's local storage (`acme-session`).
- Call `GET https://localhost:5200/administration/api/v1/Ticket/...` or `GET https://localhost:5200/auth/api/v1/User/...` with it. Expected: 403.

**Notes:**
- Users must sign in again once: tokens issued before this phase are refused (HO-Q15).
- The `AcmeCloud_AuditLog` database does not exist on the local 3307 server, so the services log to the console and to file only. This was there before this phase.
- **To rotate the head-office account password:**
  1. Run `ALTER USER 'acme_ho_auth'@'localhost' IDENTIFIED BY '<new>';` as root.
  2. From `src/Services/Auth/AcMECloud.Auth.API`, run `dotnet user-secrets set "HeadOfficeDatabase:Password" "<new>"`.
  3. Restart Auth.

## Open (not part of this phase)

- Rate limiting of the anonymous sign-in calls.
- Server-side token revocation and a shorter token lifetime, for both portals (HO-Q16).
- No fallback policy enforces `[Authorize]`; every controller sets it today, and the `[PortalAccess]` coverage test guards new actions.
- The head-office Forgot Password (HO-Q9), the business pages, and the Branch Office sign-in: later phases.
- **Not to be committed:** the local secrets in `Source/Backend/src/Services/Auth/AcMECloud.Auth.API/appsettings.Development.json` (database password, password key). Move them to user secrets.
