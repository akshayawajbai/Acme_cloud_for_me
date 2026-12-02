# Phase HeadOffice 01: Head Office Sign-In

- **Status:** Ready (approved by the owner 2026-12-01, D-HO01.4; the database operations and the account were confirmed and run, D-HO01.5). Built: `LOG.md`, `SUMMARY.md`.
- **Owner:** the owner
- **Owner goal (2026-12-01):** "successfully log in using the existing sdbinm Head Office credentials and display the authorized menus at localhost:5203". Do not break or replace the Admin authentication.
- **Decisions:**
  - `DECISIONS.md`: answered D-HO01.1 to D-HO01.3, plus the open questions.
  - ADR-020, ADR-021, ADR-022 (`Doc/Decisions/`, Proposed).
- **Analysis:** `../00-Analysis/ANALYSIS.md`, `DATABASE-CHECK.md`, `MENU.md`, `SERVICES.md`. Database changes: `PROPOSED-SQL.md`.

## 1. Source (legacy)

Legacy source: `D:\Bharath\Source\Back up\Sept\git portal\git portal 10-09` (the owner's copy).

| Legacy project | Page / module | Path | Notes |
|---|---|---|---|
| AcMeERP | Sign-in POST (`hocode`, `username`, `password`) | `AcMeERP/Account/portal/Default.aspx.cs` (`Page_Load` 99-240, `IsHeadOfficeCodeAvailable` 358, `ApplyAccPeriod` 257, `SetLogout` 245) | Head-office branch only |
| AcMeERP | Connection, tier, menu provider, settings | `AcMeERP/Base/UIBase.cs` (`HeadOfficeCode` 438, `SetMenuProvider` 402, `AssignSetting` 584) | |
| AcMeERP | Menu, per-code rules, rights, logout link | `AcMeERP/MasterPage/HomeLoginMaster.Master.cs` (logout 128-137, `IsMultiCurrencyHeadOffice` 178, `mnuTop_MenuItemDataBound` 209, `mnuTop_DataBound` 416, `LoadUserRights` 657, `HideMenusBasedOnSettings` 692); `AcMeERP/Base/MasterBase.cs` (`CheckUserRights` 159) | Roles 1 and 2 skip the rights |
| AcMeERP | Head-office menu | `AcMeERP/SiteMap/headofficemenu.sitemap` | `MENU.md` |
| AcMeERP | Home page (the shell only in this phase) | `AcMeERP/HomeLogin.aspx.cs` (228-249, `GetActiveFinancialYear` 644) | The panels belong to a later phase |
| AcMeERP | Change Password | `AcMeERP/Module/User/ChangePassword.aspx.cs` | |
| Bosco.Model / SQL / DAO / Utility | `UserSystem.AuthenticateUser`, `SettingSystem.GetHeadOfficeDBConnection` (replaced by ADR-020), `RightSystem.GetUserRightsForMenu`, `UserProperty` | `Bosco.Model/UIModel/UserSystem.cs:79-134`, `Bosco.SQL/UserManagement/{UserSQL,RightsSQL}.cs`, `Bosco.SQL/OfficeSQL/HeadOfficeSQL.cs`, `Bosco.Utility/ConfigSetting/UserProperty.cs:551-589` | No stored procedures |

## 2. Target

| Service / project | Frontend app | Scope |
|---|---|---|
| `AcMECloud.Persistence` | — | `IHeadOfficeDapperHandlerFactory` (the resolver of ADR-020; with `HeadOfficeDatabaseSetting`) (ADR-020) |
| `AcMECloud.Core`, `AcMECloud.Unified` | — | The `Portal` claim, `UserContextData.Portal`, the portal declaration on endpoints and its architecture test (ADR-021) |
| `Auth` | `sso-login` | Login: Head Office Code, User Name, Password; hand-over to `head-office` `/sso` |
| `Auth` | `head-office` | `/sso` (exists), Home (the existing dashboard page as the shell: organization name, user), the authorized PORTAL 1 menu up to four levels (pending pages marked), Change Password, Sign Out |
| `Auth` (Profile, Role, User, UserRights), `Administration` (Ticket) | `admin` | Admin only: a head-office token gets 403. No change for admin users |

## 3. Existing database objects (used as they are)

| Database | Kind | Exact name | Used by |
|---|---|---|---|
| `admin_portal` | table | `head_office`: HEAD_OFFICE_CODE, HEAD_OFFICE_NAME, STATUS, DB_NAME (never HOST_NAME, USERNAME, PASSWORD) | resolver, organization name |
| `admin_portal` | query | `HeadOffice.FetchByCode` (already in Auth `QueryText.cs`; the resolver needs `DB_NAME` too, see note) | sign-in |
| `admin_portal` | AcMECloud tables (ADR-016, ADR-022) | `acme_menu` (PORTAL 1, `LEGACY_MODULE_CODE`, `LEGACY_ACTIVITY_CODE`), `acme_menu_visibility` | menu |
| head-office database (`sdbinm`) | table | `user_info`, `user_role`, `branch_office` (the Authenticate join), `rights_activities`, `rights_user` | sign-in, rights |
| head-office database | query | `User.Authenticate` (in `QueryText.cs` without the hard-coded credential column), `Rights.FetchUserRightsForMenu`, `Rights.FetchRightsByUserRole`, `User.CheckOldPassword`, `User.ResetPassword` | sign-in, menu rights, change password |

**Note:**
- The legacy `HeadOffice.FetchByCode` does not select `DB_NAME`. The legacy reads it with the connection query (`HeadOfficeSQL.cs:250-255`), which also selects `USERNAME` and `PASSWORD`.
- The resolver uses that query's text **without** the `HOST_NAME`, `USERNAME`, `PASSWORD` and `DB_CONNECTION` columns: a removal of columns, as was done for `User.Authenticate`. This is reported here as a change of the legacy query.

## 4. Behaviour

The legacy behaviour applies, except where marked **(differs)**.

- **Head Office Code:**
  - Lower-cased.
  - `portal` keeps the existing admin path, unchanged.
  - Any other code goes through the resolver (ADR-020).
  - Unknown code: 401 "Invalid User Name And Password.".
  - **(differs, HO-Q2)** A head office whose STATUS is not 2 (Activated) gets the same 401. The legacy signs in any registered head office.
- **Head-office database:**
  - Selected per request from `head_office.DB_NAME`, with the account from the server settings.
  - Never from a browser value, never from `head_office.USERNAME/PASSWORD`.
  - **No fallback** to `admin_portal`.
  - Not configured, not reachable, or a `DB_NAME` that fails validation: 503 "Sign-In Is Not Available Yet.".
- **User:**
  - `User.Authenticate` in that database: USER_NAME, the password (double-encrypted first, then single-encrypted; ADR-011, the same key), STATUS 1.
  - Wrong or inactive: 401 "Invalid User Name And Password.".
- **Tier:**
  - `BRANCH_CODE` empty means **Head Office**.
  - **(owner, HO-Q12)** A user with a branch code is refused (the message is HO-Q12a) and never gets a head-office session.
- **Session:**
  - One-time code (120 s, single use, portal `HeadOffice`, holding the code), exchanged by `head-office` `/sso`.
  - **Token:** `Portal = HeadOffice`, `HeadOfficeCode` = the resolved code, the user id, the role id and the branch code.
  - **Session answer:** `portal`, `organizationCode`, `organizationName` (HEAD_OFFICE_NAME), the user, the role, `mustChangePassword = false`, `allRights` (role 1 or 2), the menu and the rights.
- **Menu (ADR-022):**
  - The PORTAL 1 entries, minus the entries the visibility rules hide for this code (with their children).
  - Roles 1 and 2: all of the rest.
  - Other roles: by `rights_user` of the head-office database, as the legacy.
  - Pages not built show "Under Development".
  - For `sdbinm`: 124 of 147 entries.
- **Password status (HO-Q8):**
  - As the legacy, `PASSWORD_STATUS = 0` does **not** force a change. The risk is in `ANALYSIS.md` 6.6.
  - Change Password (signed in, head-office database): `User.CheckOldPassword`, then `User.ResetPassword` with `PASSWORD_STATUS = 1`, the legacy password rule and messages.
- **Logout (HO-Q16 (a)):** clears the session in the browser and returns to `sso-login`.
- **Accounting year:** not used by this phase (the legacy default is recorded for Finance and Reports).
- **Isolation (ADR-021):**
  - Every authorized endpoint declares its portals. A token of another portal gets 403.
  - Roles and users are looked up only in the token's own database.
  - A token without a `Portal` claim is refused (HO-Q15).

**Kept from the platform:** the one-time-code hand-over (ADR-002), the JWT, typed parameters, every call through the gateway at `https://localhost:5200` (ADR-014, ADR-015), the shared components and design system.

## 5. Out of scope

- Head Office Forgot Password (HO-Q9: a later phase). The admin forgot password is unchanged.
- Every head-office business page (Users, Office, Data, Budget, Monitor, Reports, Tools, Ticketing, Help). Their menu entries are shown as pending; no fake pages.
- The home page panels (branches, projects, data-sync status, receipts and payments).
- Branch Office sign-in and the PORTAL 2 menu.
- Head-office activities (`acme_menu_right` for PORTAL 1); they come with each page's phase.
- Moving the other services onto the resolver.
- Server-side token revocation (HO-Q16 (b)).
- The legacy `/{code}` URLs and the external acmeerp.org page.
- Any change to the admin sign-in, or to any legacy table, row, procedure or function.

## 6. Acceptance checks

- [ ] **Admin, no regression:** `portal` / `admin` signs in at `localhost:5202/login`; the admin menu, Users, Roles, Rights, Profile, Reply Ticket and the admin forgot password work as before.
- [ ] **Head Office sign-in:**
  - At `localhost:5201`, `sdbinm` / `sdbinm` / the real password signs in. The browser lands on `localhost:5203`.
  - The header shows "Salesian Province of Chennai" and the user.
  - The token has `Portal = HeadOffice` and `HeadOfficeCode = sdbinm`.
- [ ] **The correct database:** the resolver opens `sdbinm` (log line with the code and database name, no password), never `admin_portal`.
- [ ] **The menu:** 124 entries of PORTAL 1 are shown, up to four levels, for the `sdbinm` Admin. Data > Budget, Monitor, Reports > Books of Accounts and Annual Reports are absent. Every page except Home says "Under Development".
- [ ] **Refusals:**
  - A wrong password, an unknown user name, an inactive user, an unknown head-office code and a deactivated head office are refused with "Invalid User Name And Password.".
  - The user name `' OR '1'='1` is refused.
  - No password appears in a response, token, log or URL.
- [ ] **No fallback:** a head office without a server setting, or with an unreachable database, answers "Sign-In Is Not Available Yet." and never falls back.
- [ ] **Branch users:** a user with a `BRANCH_CODE` cannot sign in with the head-office code. Tested with a unit test, since `sdbinm` has no branch user.
- [ ] **Isolation:**
  - A head-office token gets 403 from every Admin-only action (Auth Profile, Role, User, UserRights; Administration Ticket).
  - An admin token still works there.
  - A token without `Portal` gets 401 or 403.
  - The architecture test passes.
- [ ] **No cross-tenant access:** no endpoint takes a head-office code or database name from the request.
- [ ] **One-time codes:** an expired code (after 120 s), a reused code and a code exchanged for another portal are refused.
- [ ] **Change Password:** works on `sdbinm`, sets `PASSWORD_STATUS = 1`, and the new password is accepted by the legacy portal.
- [ ] **Sign Out:** clears the session and returns to `sso-login`; the back button does not reopen the portal.
- [ ] **No legacy object changed:** the `admin_portal` and `sdbinm` table lists and row counts are the same before and after, except the approved `acme_` changes.
- [ ] **Build and reviews:**
  - `dotnet build AcMECloud.slnx --no-incremental`: 0 warnings, 0 errors.
  - `dotnet test` passes.
  - `npm run check` passes in `sso-login`, `head-office`, `admin` and `branch-office` (shared files).
  - The standards-reviewer and security-reviewer have no open finding. doc-sync has been run.

## 7. Configuration (Development): Auth API user secrets

The Auth API has no user-secrets ID yet (ADR-013). `init` adds one line, `<UserSecretsId>`, to `AcMECloud.Auth.API.csproj`; that line is part of the implementation change. Run these from your own PowerShell window. Each `set` stores the value on your machine (under `%APPDATA%\Microsoft\UserSecrets\`), never in the repository:

```powershell
cd "D:\Bharath\A New development\A Git AcMe\B 2\AcME-MicroSaaS\Source\Backend\src\Services\Auth\AcMECloud.Auth.API"
dotnet user-secrets init
dotnet user-secrets set "HeadOfficeDatabase:Server" "localhost"
dotnet user-secrets set "HeadOfficeDatabase:Port" "3307"
dotnet user-secrets set "HeadOfficeDatabase:User" "<the head-office account, HO-Q18>"
dotnet user-secrets set "HeadOfficeDatabase:Password" "<its password>"
dotnet user-secrets set "HeadOfficeDatabase:SslMode" "Required"
dotnet user-secrets list
```

- **Database name:** `HeadOfficeDatabase` holds no database name. The database is `head_office.DB_NAME` (`sdbinm`).
- **The existing connection:** `ConnectionStrings:ConnString` (`admin_portal`) is not touched.
- **To remove the values:** `dotnet user-secrets clear`.

If HO-Q18 (a) is chosen, the owner creates the account once in MySQL (a server account, not an object in a legacy database). For example, for `sdbinm`:

```sql
CREATE USER 'acme_ho'@'localhost' IDENTIFIED BY '<a new password>';
GRANT SELECT ON sdbinm.user_info TO 'acme_ho'@'localhost';
GRANT SELECT ON sdbinm.user_role TO 'acme_ho'@'localhost';
GRANT SELECT ON sdbinm.branch_office TO 'acme_ho'@'localhost';
GRANT SELECT ON sdbinm.rights_activities TO 'acme_ho'@'localhost';
GRANT SELECT ON sdbinm.rights_user TO 'acme_ho'@'localhost';
GRANT UPDATE (PASSWORD, PASSWORD_STATUS) ON sdbinm.user_info TO 'acme_ho'@'localhost';
```

## 8. Implementation order (after Ready)

1. **Shared code:** the resolver, the `Portal` claim, `UserContextData`, the portal declaration and its architecture test. Tests.
2. **Auth:** the head-office user source and the source selection by portal; `SignIn`, `ExchangeSsoCode`, `GetMyAccess`, `SwitchRole` and `ChangePassword` for HeadOffice; the PORTAL 1 menu with the visibility rules and the legacy rights. Admin-only declarations on Profile, Role, User and UserRights. Tests.
3. **Administration:** the Admin-only declaration on Ticket (`AccessRightService` runs only for Admin tokens). Tests.
4. **Database:** the owner runs the approved `PROPOSED-SQL.md` operations; the script `002-acme-menu-head-office.sql` is added.
5. **`sso-login`:** the Login page (Head Office Code, User Name, Password) and the hand-over.
6. **`head-office`, plus the shared files in all four apps:** session fields, a four-level menu, Under Development, Change Password, the organization in the header, Sign Out.
7. **Checks and records:** build, tests, `npm run check`, the reviews, doc-sync, `API.md`, `LOG.md`, `SUMMARY.md`, `SERVICES.md`; then the owner's acceptance checks.
