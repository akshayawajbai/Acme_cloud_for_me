# Phase HeadOffice 01: Log

- **Status:** code built and tested (2026-12-01). The database operations wait for the owner's confirmation, and the live sign-in is not tested yet (section 5).
- **Decisions:** `DECISIONS.md` D-HO01.1 to D-HO01.4; ADR-020, ADR-021, ADR-022 (Accepted). Contract: `API.md`.

## 1. What was built

### Shared backend

| Project | File | What |
|---|---|---|
| `AcMECloud.Unified` | `Constant.cs` | Claim `SessionField.Portal`; `PortalName` (Admin, HeadOffice, BranchOffice) |
| | `Models/UserContextData.cs` | `Portal` and `HeadOfficeCode` from the token; `UserDetails.Portal` |
| | `HeadOffice/HeadOfficeDatabaseSetting.cs` | Section `HeadOfficeDatabase` (Server, Port, User, Password, SslMode); a placeholder value counts as not configured |
| | `MessageCatalog.cs` | `PortalAccessMessages` |
| `AcMECloud.Core` | `JwtTokenGenerator.cs` | Writes the `Portal` claim |
| | `PortalAccessAttribute.cs` | Authorization filter: 401 without a known portal claim, 403 for another portal; skipped for `[AllowAnonymous]`; an action-level declaration replaces the controller's |
| | `PortalAccessInspector.cs` | Lists the actions that are neither anonymous nor portal-declared |
| `AcMECloud.Persistence` | `Handlers/DapperHandler.cs` | `GetConnectionString()` is now protected virtual (behaviour unchanged) |
| | `HeadOffice/HeadOfficeDapperHandler(Factory).cs` | One head-office database per request: `DB_NAME` validated against `^[A-Za-z0-9_]{1,64}$`; the connection is built with `MySqlConnectionStringBuilder` from the settings; null when the settings are not configured; never `ConnString` |

### Auth service

**Infrastructure:**
- `QueryText.HeadOfficeFetchDatabase`: the legacy `HeadOffice.FetchDatabase` without HOST_NAME, USERNAME, PASSWORD and DB_CONNECTION.
- `QueryText.RightsFetchUserRightsForMenu`: the legacy text, with its optional block kept.
- `QueryText.HeadOfficeMenuFetch`: AcMECloud's own; a recursive CTE with the visibility rules.
- `HeadOfficeSignInUserSource`: the existing user queries on the head office's database, the PORTAL 1 menu with the legacy rights filter, and the legacy rights.
- `HeadOfficeSignInSourceFactory`: NotFound, NotActivated, NotAvailable or Ready.
- Models: `HeadOfficeResult`, `HeadOfficeDatabaseResult`, `HeadOfficeMenuRowResult`, `LegacyRightResult`, `HeadOfficeSourceResult`, `HeadOfficeSourceState`; `HeadOfficeStatus`.
- `AcmeMenuCodes`: head-office constants. `SessionResult.Portal` and `SessionUserResult.OrganizationCode` added.

**Application:**
- `AuthenticationService`: the head-office sign-in; the exchange with Portal, organization and AllRights for roles 1 and 2; Change Password, SwitchRole and GetMyAccess on the token's database. A `DbException` on a head-office path gives 503.
- Both `AccessRightService`s (Auth and Administration) answer 403 to any portal other than Admin, before any lookup.
- `AuthenticationLimits.BranchAdminRoleId`; `SsoPortals` now refer to `Constant.PortalName`; new log templates.

**API:**
- `[PortalAccess]` on every controller or action that takes a token (`API.md`).
- `ServiceExtension` registrations.
- `HeadOfficeDatabase` placeholders in the four `appsettings` files.
- `<UserSecretsId>` in `AcMECloud.Auth.API.csproj`.

### Tests

| Project | New or changed |
|---|---|
| `Auth.Application.Tests` | 17 head-office cases in `AuthenticationServiceTests`: the sign-in, unknown and not-activated head offices, not configured (no fallback), database down (503), wrong password, an admin user name used with a head-office code, a branch user, the exchange (portal, organization, AllRights, MustChangePassword false, token claims), a head-office code presented as Admin, the role-2 bypass, the legacy rights path, missing or other portal, a head office deactivated after sign-in, Change Password on the head office's own database (the admin user with the same id is untouched), database down. Fakes `FakeHeadOfficeSignInSourceFactory`, `DbFailingSignInUserSource`. Existing contexts now carry `Portal = "Admin"`. `AccessRightServiceTests`: other portal answers 403 |
| `Administration.Application.Tests` | `AccessRightServiceTests`: a head-office role 1, or no portal, answers 403 without a right check |
| `Core.Tests` | `PortalAccessAttributeTests` (8), `PortalAccessInspectorTests` (2); `JwtTokenGeneratorTests` asserts the Portal round trip |
| `Persistence.Tests` | `HeadOfficeDapperHandlerFactoryTests`: unsafe names, missing or placeholder settings, the handler never using `ConnString` |
| All 16 `*.API.Tests` | `*PortalAccessTests`: every action is anonymous or declares its portals |

### Frontend

**Shared (all four apps, byte-identical, `admin` the reference):**
- `navTree.ts`: a top menu collects every page under it, up to four levels; folders become the link's `trail`.
- `TopNavBar.tsx` and `AppLayout.tsx`: sub-headings for the trail.
- `session.ts` and `authService.ts`: `portal` and `organizationCode`.

**`sso-login`:**
- The Login page has Head Office Code, User Name and Password (the `admin` pattern) and hands over to the portal's `/sso`.
- The old e-mail Forgot and Reset pages are removed; they did not match the API.

**`head-office`:**
- The `account` module with Change Password only (My Profile is Admin-only).
- `passwordPath` is `/change-password`.
- Unbuilt menu pages fall to the existing `NotFoundPage`, which shows "Under Development" with the menu title.
- The header shows the session's `organizationName` (ADR-017).

## 2. Existing objects used (unchanged)

| Database | Object | Use |
|---|---|---|
| `admin_portal` | `head_office` (HEAD_OFFICE_CODE, HEAD_OFFICE_NAME, STATUS, DB_NAME) through `HeadOffice.FetchByCode` and the trimmed `HeadOffice.FetchDatabase` | resolver, organization name |
| `admin_portal` | `acme_menu` PORTAL 1 and `acme_menu_visibility` (AcMECloud's, after the approved SQL) | menu |
| head-office database | `user_info`, `user_role`, `branch_office` (`User.Authenticate`, `User.Fetch`, `User.CheckOldPassword`, `User.ResetPassword`, `User.FetchUserId`), `rights_activities`, `rights_user` (`Rights.FetchUserRightsForMenu`) | sign-in, session, rights, Change Password |

## 3. Checks run

| Check | Result |
|---|---|
| Baseline before the change | build 0 warnings, 0 errors |
| `dotnet build AcMECloud.slnx --no-incremental` | **0 warnings, 0 errors** |
| `dotnet test AcMECloud.slnx` | **1 801 passed, 0 failed** (after the review fixes) |
| `grep inheritdoc` | none |
| `npm run check` | **passes** in `admin`, `sso-login`, `head-office`, `branch-office`. `head-office` and `branch-office` first had no `node_modules`; `npm ci` installed the locked versions and changed no lock file |
| Shared files F-15 | identical to `admin` in all apps; only `nav.ts`, `app.config.ts` and `routes/index.tsx` differ, as allowed |
| Frontend review greps (F section) | clean; the one hit is an untouched Component Library line |
| SQL dry run (`PROPOSED-SQL.md`) | passed, including a node-by-node comparison with the legacy sitemap and both rollbacks |
| Menu query on the dry-run data | SDBINM 124 entries (INMPDO 83) |
| Security review | No weakness in the portal isolation, the database choice, SQL, SSO codes or passwords. Fixed: reserved database names (`admin_portal`, `AcmeCloud_SDB`, `AcmeCloud_AuditLog`, `mysql`, system schemas) and SslMode None refused by the factory (8 tests). For the owner: (1) the local secrets in `appsettings.Development.json`, which must not be committed; (2) 503 against 401 lets anyone tell an active head office (rate limiting of SignIn is an open item) |
| Standards review | Fixed: test summaries, log templates, SwitchRole head-office tests, the unused `HeadOfficeExistsAsync` removed, `002-acme-menu-head-office.sql` in the repository, the notes (doc-sync). Kept and reported: the legacy rights rule is evaluated in `HeadOfficeSignInUserSource` (the data layer, as the admin portal evaluates its rights in SQL); the sign-in page has no invalid-submit toast (the same as the admin login, F-21) |

## 4. Deviations reported to the owner

- `HeadOffice.FetchDatabase` is used without its credential columns (accepted in `PHASE.md` section 3).
- A head office must be activated (HO-Q2), which is an improvement on the legacy.
- A branch user is refused at the head-office sign-in (HO-Q12).
- Tokens issued before this phase are refused (HO-Q15).
- **Incident:** during the dry run, two rollback statements were sent to the real `admin_portal`. Both failed harmlessly (the objects did not exist), and nothing changed (`PROPOSED-SQL.md`, "Dry run results").

## 5. Database operations and live checks (2026-12-01, D-HO01.5)

- **Database operations:**
  - Operations 1 to 3 and the account ran one by one, each with its pre-checks and validation (`PROPOSED-SQL.md`, "Executed").
  - The user secrets were written; the password was generated and never shown.
  - The temporary databases were dropped.
- **One sign-in error:** every head-office refusal at sign-in now answers 401 "Invalid User Name And Password.". The tests were changed with it.
- **Build and tests:** `dotnet build --no-incremental` gives 0 warnings and 0 errors; **1 801 tests passed**.
- **Live, through the gateway** (Auth on https 5205, gateway on https 5200; stopped afterwards):

  | Check | Result |
  |---|---|
  | `sdbinm` / `sdbinm` / wrong password | 401 generic. The log says "Sign-in refused", so the head office was resolved and `sdbinm` reached through `acme_ho_auth` |
  | Unknown head-office code | 401 generic |
  | `portal` / `admin` / wrong password | 401 generic (the admin path on `admin_portal` works) |
  | User name `' OR '1'='1` | 401 |
  | `GetMyAccess` without a token | 401 |
  | A made-up one-time code | 401 "Sign-In Code Is Not Valid Or Has Expired. Sign In Again." |

## 6. Not run yet (needs the owner's password)

The sign-in with the real `sdbinm` password, the landing on 5203 with the organization and the 124-entry menu, Change Password, Sign Out, the admin sign-in regression with the real admin password, and a 403 from an Admin endpoint with a head-office token: `SUMMARY.md`, "How to test".

## 7. Earlier: not run (superseded by section 5)

- **Database operations 1 to 3 of `PROPOSED-SQL.md`, and the `acme_ho_auth` account:** waiting for confirmation.
- **The user secrets:** the owner sets them.
- **The live acceptance checks of `PHASE.md` section 6:** they need the above plus the services and apps running. These include the sign-in at 5201, the landing at 5203, the 124-entry menu, the 403 from Administration with a head-office token, and the admin regression.
- **The non-admin legacy rights path:** covered by a unit test only; `sdbinm` has no other role.
