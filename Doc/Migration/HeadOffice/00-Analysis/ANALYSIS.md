# Head Office Portal: Analysis of the Legacy Source and Migration Plan

- **Status:** Draft for the owner (input to phase HeadOffice 01; not a phase itself, nothing here is implemented)
- **Date:** 2026-12-01
- **Legacy source analysed:** `D:\Bharath\Source\Back up\Sept\git portal\git portal 10-09` (solution `AcMeERPPortal.sln`, projects `AcMeERP`, `Bosco.Model`, `Bosco.SQL`, `Bosco.DAO`, `Bosco.Utility`, `Bosco.Report`, `AcMESynch`). **The owner named this copy the primary source on 2026-12-01 (HO-Q1, answered).** Every path and line number below is in this copy. The first draft used `D:\Bharath\Source\Portal source\PortalSource new`; all its findings were rechecked against the owner's copy (section 8). The copy used by the Admin analysis (`D:\25-11-Source\...`) is no longer on the machine.
- **Scope:** the **head-office portal** of the legacy site (`headofficemenu.sitemap`). The branch-office portal is a later project.
- **Documents in this folder:**
  - this analysis;
  - `DATABASE-CHECK.md`: the local `admin_portal` / `sdbinm` check and the gap analysis;
  - `MENU.md`: the complete head-office menu inventory;
  - `SERVICES.md`: **maintained**. Per service, the menus, processes and endpoints, with their status.

## 1. Summary for the owner

1. **The database is ready for the `sdbinm` Admin to sign in.** No row has to be added in `sdbinm` or `admin_portal`.
   - The user `sdbinm` exists, is active, has role 1 (Admin), password status 1, and no branch code.
   - `admin_portal.head_office` registers `sdbinm` with its database name.
2. **Empty `rights_user` / `rights_activities` are expected.**
   - In the legacy, role 1 (Admin) and role 2 (BranchAdmin) skip every rights check for head-office and branch users, in any tier.
   - The tables only matter for other roles.
3. **What is missing is in AcMECloud:**
   - (a) a per-request head-office database connection, from a server-side setting, not from `head_office.PASSWORD`;
   - (b) a head-office user source in Auth;
   - (c) a portal identity in the token, and checks that keep head-office tokens out of the admin services;
   - (d) the head-office menu;
   - (e) the `sso-login` sign-in form.
4. **A security gap must be closed before any head-office token exists.**
   - Administration lets `RoleId = 1` from the token through every check (`AccessRightService.cs:44`).
   - Auth's access check re-reads `admin_portal.user_info` by the token's `UserId`.
   - A head-office Admin (role 1, user id 1 in `sdbinm`) would otherwise be treated as the admin-portal Admin (section 6.3).
5. **The `acme_` tables were created in `sdbinm` by mistake** (the earlier run of the ADR-016 script). Their removal is proposed in `DATABASE-CHECK.md` section 7 and has not been run.

## 2. Legacy solution (head-office part)

Same solution as the Admin analysis (`Doc/Migration/Admin/00-Analysis/ANALYSIS.md` section 1): the `AcMeERP` WebForms site, plus `Bosco.Model`, `Bosco.SQL`, `Bosco.DAO` and `Bosco.Utility`. All three portals run in one site; the head-office pages sit in the same `Module/*` and `Report/*` folders.

## 3. How the legacy head-office sign-in works

Paths and lines are in the owner's copy (`git portal 10-09`).

| Step | Legacy behaviour | Evidence |
|---|---|---|
| Entry | The external page `https://acmeerp.org/login` posts `hocode`, `username`, `password` to `/portal` (`Account/portal/Default.aspx`). `/{code}` routes exist for every head office with STATUS 2 (built at start-up) | `Global.asax.cs:25,104-123`; `Account/portal/Default.aspx.cs:99-101` |
| Validation | Only "not all three empty". No trim. The code is lower-cased when stored | `Default.aspx.cs:103-110` |
| Head-office code | `HeadOffice.FetchByCode` on `admin_portal`, parameterised. One row means accepted. **`STATUS` is read but never checked** (Created / Activated / De-activated all sign in). The `head_office` branch runs **before** the `portal` branch | `Default.aspx.cs:107,148,358-383`; `OfficeSQL/HeadOfficeSQL.cs:181-203` |
| Database selection | `SettingSystem.GetHeadOfficeDBConnection` on `admin_portal` builds `CONCAT('server=',HOST_NAME,';database=',DB_NAME,';uid=',USERNAME,';pwd=',PASSWORD,';pooling=false')`. It is kept in `Session["DATABASE_CONNECTION"]`. Every query sets the **static singleton** `ConfigurationHandler.Instance.ConnectionString` (`DataBaseType.Portal` / `HeadOffice`) | `UIBase.cs:438-479`; `SettingSystem.cs:63-80`; `HeadOfficeSQL.cs:250-255`; `DataDrivenBase.cs:224-236` |
| Authentication | `User.Authenticate` on the **head-office database**: `WHERE UI.USER_NAME = ? AND UI.PASSWORD = ? AND UI.STATUS = 1`, with LEFT JOINs to `USER_ROLE` and `BRANCH_OFFICE`. The double-encrypted password is tried first, then the single-encrypted one. Exactly one row is required. **No filter on HEAD_OFFICE_CODE, BRANCH_CODE or USER_TYPE**. Values are spliced into the text (injection) | `UserSystem.cs:79-134`; `UserManagement/UserSQL.cs:165-173` |
| Password scheme | `CommonMember.EncryptValue` (SimpleEncrypt, AES-256-CBC), the same key for every database, as in ADR-011 | Admin 01 |
| Failure | Redirect `acmeerp.org/login?msg=3` for an unknown code, unknown user, wrong password or inactive user (one message). `msg=4` when the database is down | `Default.aspx.cs:119,157,179,240` |
| Status | `STATUS <> 1` gives no row, so it is "invalid". The `PASSWORD_STATUS = 0` redirect to Change Password is **commented out** on the live path. No lockout | `Default.aspx.cs:124-128,162-166` |
| Tier | `IsHeadOfficeUser` = code in the session and `BRANCH_CODE` empty. `IsBranchOfficeUser` = code and `BRANCH_CODE` set. The tier picks the sitemap | `UserProperty.cs:551-569`; `UIBase.cs:402-436` |
| Session | The code and name of the head office (the code comes from the form, not from `user_info`), the head-office row (`HeadOfficeInformation`, also set at the POST sign-in since 30/06/2026, for report headers), the connection string, the whole Authenticate row **including PASSWORD**, settings (`MASTER_SETTING WHERE USER_ID=1`), currency (`head_office JOIN country`, cached per head office by `EnsureCurrencyFormatForCurrentHeadOffice`). No write | `Default.aspx.cs:109-111,344`; `UIBase.cs:584-650` |
| Accounting year | At sign-in `ApplyAccPeriod` keeps the active years: `AccountingPeriod.FetchActiveTransactionperiod` = `SELECT ACC_YEAR_ID, YEAR_FROM, YEAR_TO, (SELECT BOOKS_BEGINNING_FROM FROM ACCOUNTING_YEAR ORDER BY ACC_YEAR_ID ASC LIMIT 1) AS BOOKS_BEGINNING_FROM FROM ACCOUNTING_YEAR WHERE STATUS=1` on the head-office database, in a **static** field. The home page takes the first active year into `Session["YEAR_FROM"]` / `["YEAR_TO"]`; **with no active year it falls back to 1 April of the current year to 31 March of the next**, so an empty `accounting_year` does not block the sign-in | `Default.aspx.cs:257-274`; `AccountingPeriodSQL.cs:166-173`; `HomeLogin.aspx.cs:644-674` |
| Menu | `headofficemenu.sitemap`, then hard-coded per-code hide rules (R1-R10), multi-currency hide rules, then the rights filter unless role 1 or 2 | `HomeLoginMaster.Master.cs:209-457,692` (`MENU.md`) |
| Rights | `Rights.FetchUserRightsForMenu` on the head-office database: `RIGHTS_ACTIVITIES LEFT JOIN RIGHTS_USER ... RA.ACCESSIBILITY IN(0,1)`. The page check is `FetchRightsByUserRole` (`ALLOW = 1`). Both are skipped for **ROLE_ID 1 or 2** | `HomeLoginMaster.Master.cs:416-457,524-582,657-690`; `MasterBase.cs:159-200`; `RightsSQL.cs:90-93,138-151` |
| Change / forgot password | The same pages as the portal, on the session's database (`User.CheckOldPassword`, `User.ResetPassword`, `User.FetchUserId`, `User.ResetPasswordByUserName`). The forgot-password page runs before sign-in, so it has no head-office code: it falls back to "Portal" | `Module/User/ChangePassword.aspx.cs`; `ForgotPassword.aspx.cs:73,132` |
| Logout | The link `~/{hocode}`: clears the user, codes and connection (no `Session.Abandon`), then redirects to `acmeerp.org/login?msg=2` | `HomeLoginMaster.Master.cs:128-137`; `Default.aspx.cs:188-252` |
| Home page | `HomeLogin.aspx` head-office panel: branches, projects, active year, data-sync status, recent voucher dates, monthly receipts and payments (all on the head-office database) | `HomeLogin.aspx.cs:228-249` |

**Verification for `sdbinm`:**
- `user_info` holds `sdbinm`: ROLE_ID 1, STATUS 1, BRANCH_CODE NULL. The legacy signs this user in as a **head-office Admin** and shows the whole head-office menu, minus the per-code rules.
- The R1 rule hides Data > Budget for SDBINM. The R9 rules show Budget > Budget Approved and Acme.erp Backup 2015-23 for SDBINM only.
- No `rights_user` or `rights_activities` row is read for this user.

## 4. Legacy defects relevant to the head-office sign-in (not copied)

1. **Cross-tenant race:** the database choice sits in a process-wide singleton, so concurrent users can query each other's head-office databases.
2. **Silent fallback:** an empty connection string falls back to `admin_portal`. Authentication would then run on the wrong database.
3. **SQL injection** in `User.Authenticate` (`IsDirectReplaceParameter`).
4. **Secrets:**
   - `head_office.PASSWORD` is plain text, and it is copied into the session.
   - `user_info.PASSWORD` is kept in the session.
   - Hard-coded credentials are present in `UserManagement/UserSQL.cs:168`, `UIBase.cs:457-470` and `Web.config`.
5. **Weak checks:**
   - No head-office STATUS check.
   - No tier filter in Authenticate.
   - No lockout.
   - The forced password change is disabled.
   - The forgot-password reset is not re-checked on the server.
6. **Static state** shared by all users (`SettingProperty.dvAccPeriod`), and `USER_ID = 1` hard-coded for settings.
7. **Rights quirks:**
   - The ACCESSIBILITY filter sits in the JOIN, not the WHERE.
   - `RightsType` is passed by value, so a task denial acts as a page denial.
   - Most menu codes have no catalogue row (`MENU.md` section 3).

## 5. The AcMECloud Auth service today

| Area | Today | File |
|---|---|---|
| Sign-in | `portal` only. A registered head-office code answers 503 "Sign-In Is Not Available Yet."; an unknown code answers 401. The portal is hard-coded to `SsoPortals.Admin` | `Auth.Application/Services/Authentication/AuthenticationService.cs:37-87` (L46-51, L70) |
| User source | `ISignInUserSource` abstracts "where sign-in users live". Its only implementation is `PortalSignInUserSource` (Dapper on `ConnString` = `admin_portal`); menu and rights are fixed to PORTAL 0 | `Auth.Infrastructure/Interfaces/Authentication/ISignInUserSource.cs`, `Repositories/Authentication/PortalSignInUserSource.cs:75,99,116`, `ServiceExtension.cs:29` |
| Queries | `UserAuthenticate` (legacy text, the credential column removed), `HeadOfficeFetchByCode` (does not select the connection columns), menu queries on the `acme_` tables | `Auth.Infrastructure/QueryText.cs:36,300` |
| Validator | headOfficeCode required and ≤ 6, userName ≤ 50, password ≤ 100; the exchange `portal` must be one of Admin / HeadOffice / BranchOffice | `Auth.API/Validators/Authentication/SignInDTOValidator.cs` |
| One-time code | In-memory, keyed by SHA-256, 120 s, single use, holds `{User, Portal}`; the exchange refuses a different portal. One Auth instance only | `MemorySsoCodeStore.cs` |
| Token | HMAC-SHA256. Claims: UserId, UserName, Email, FirstName, LastName, RoleId, HeadOfficeCode, BranchCode, jti. **No portal claim.** Lifetime 1440 min. Validated by every service with plain `[Authorize]` | `AcMECloud.Core/JwtTokenGenerator.cs:25-60`, `CommonServiceExtension.cs:109-125` |
| Session answer | token, user (OrganizationId / OrganizationName empty today), roles, menu, mustChangePassword, allRights (role 1), rights. **No `portal` field** | `AuthenticationService.cs:134-144` |
| After sign-in | `GetMyAccess`, `SwitchRole`, `ChangePassword` and the right checks all re-read `admin_portal` (PORTAL 0) | `AuthenticationService.cs:389-554`, `Services/Access/AccessRightService.cs` |
| Logout | Client only; no server endpoint | — |
| Connections | One `ConnString` per service (`DapperHandler.CreateConnection`, the EF Core context). **No per-request or per-head-office resolver exists anywhere** | `AcMECloud.Persistence/Handlers/DapperHandler.cs:156-161` |
| Gateway | Pass-through YARP. No authentication or per-portal policy | `Gateway/Program.cs`, `GatewayServiceCatalog.cs` |
| Tests | 18 controller tests, 59 service tests (one asserts the 503 for a real head-office code), 36 validator tests | `tests/Services/Auth/...` |

**Frontend today** (details in `SERVICES.md` section 3):
- `sso-login` still has the e-mail pages from before phase Admin 01 and cannot sign anyone in.
- `head-office` already has `/sso` (it exchanges the code with portal `HeadOffice`), `RequireAuth`, `AppLayout` (session menu with a static fallback that holds only "Dashboard"), and sign-out to `sso-login`.
- `head-office` has no Change Password page, so `mustChangePassword` is not enforced there.
- `useAccessRefresh` calls `GetMyAccess` every 2 minutes. For a head-office session this would replace the menu with the admin menu, or answer 401. It must be made portal-aware.

## 6. Architecture (the owner's direction of 2026-12-01; the ADRs await approval)

### 6.1 Head-office database connection: ADR-020 (HO-Q2, HO-Q3, HO-Q11 answered)

- **Resolver.**
  - `IHeadOfficeDapperHandlerFactory` (the resolver of ADR-020; with `HeadOfficeDatabaseSetting`) in `AcMECloud.Persistence`, registered scoped: never a singleton holding a current tenant.
  - It reads `HEAD_OFFICE_CODE`, `HEAD_OFFICE_NAME`, `STATUS` and `DB_NAME` from `admin_portal.head_office`, through the service's existing `admin_portal` connection. That connection is unchanged.
  - **Only registered head offices with STATUS 2 (Activated)** are resolved. This is an intentional security improvement on the legacy, which signs in any registered head office.
- **Account.** `HeadOfficeDatabase:{Server, Port, User, Password, SslMode}`:
  - from the Auth API user secrets in Development (commands in `01-SignIn/PHASE.md` section 7);
  - from environment variables in Pilot, Staging and Live.

  `DB_NAME` is validated (`^[A-Za-z0-9_]{1,64}$`) and set through `MySqlConnectionStringBuilder`. `head_office.HOST_NAME`, `USERNAME` and `PASSWORD` are **never read**.
- **No fallback.** If the setting is missing, the database is unreachable or the name is invalid, the answer is "not available", never `admin_portal`.
- **Where the code comes from.** The typed code at sign-in, then **only the token's `HeadOfficeCode`**. No endpoint takes a code or database name from a body, query or header.
- **Users.** Phase 01: Auth only. Later head-office phases move their services onto it.

### 6.2 Head-office sign-in in Auth

- **`SignIn`:**
  1. `portal` keeps the existing admin path, unchanged.
  2. Any other code goes through the resolver. Unknown or not activated: 401 "Invalid User Name And Password.". Not configured or unreachable: 503 "Sign-In Is Not Available Yet.".
  3. `User.Authenticate` runs in that database: the existing text, double-encrypted value first, then single-encrypted (ADR-011).
  4. `BRANCH_CODE` empty means **HeadOffice**. A user with a branch code is refused (HO-Q12; the message is HO-Q12a).
- **One-time code:** portal `HeadOffice` plus the resolved code; single use, 120 s.
- **`ExchangeSsoCode`:**
  - The token carries `Portal = HeadOffice` and `HeadOfficeCode`.
  - The session answer carries `portal`, `organizationCode`, `organizationName` (`HEAD_OFFICE_NAME`), the PORTAL 1 menu (6.4), `allRights` (role 1 or 2), the rights, and `mustChangePassword = false` (6.6).
- **User sources.** `ISignInUserSource` gets `HeadOfficeSignInUserSource` on the resolved database. A factory picks it by portal: by the code at sign-in, by the token's `Portal` afterwards. `GetMyAccess`, `SwitchRole` and `ChangePassword` then serve both portals; the admin path is unchanged.
- **Queries**, copied unchanged into `QueryText.cs`:
  - `Rights.FetchUserRightsForMenu`, `Rights.FetchRightsByUserRole`, `User.CheckOldPassword`, `User.ResetPassword`.
  - The head-office lookup, which is the legacy connection query **without** its credential columns (reported as a change of the legacy text, as was done for `User.Authenticate`).
- **Forgot Password** for head-office users is not in this phase (HO-Q9). The admin forgot password is unchanged.

### 6.3 Portal isolation: ADR-021 (HO-Q4 answered in part)

**Inventory of the protected endpoints (2026-12-01).** These are every controller action with logic in the solution. The other 14 services (Assets, Budget, Common, Finance, Investments, Mapping, Masters, Migration, Office, Payroll, Reports, Tickets, Tools, Utilities) have empty skeleton controllers with no action.

| Service · controller | Actions | Today | Phase 01 |
|---|---|---|---|
| Auth · `Authentication` | 9: `SignIn`, `ExchangeSsoCode`, admin forgot-password steps (anonymous, 6); `ChangePassword`, `SwitchRole`, `GetMyAccess` (token) | any token | anonymous unchanged; the three token actions serve **Admin and HeadOffice**, each in its own database |
| Auth · `Profile` | 2 | any token; reads `admin_portal.user_info` by `UserId` | **Admin only** |
| Auth · `Role` | 5 | any token + `AccessRightService` (re-reads `admin_portal.user_info`) | **Admin only** |
| Auth · `User` | 9 | same | **Admin only** |
| Auth · `UserRights` | 4 | same | **Admin only** |
| Administration · `Ticket` | 7 | any token; `AccessRightService.cs:44` lets **`RoleId = 1` from the token** through | **Admin only** (the gap is closed) |

**Measures:**
- **Claims.** `Portal` and `HeadOfficeCode` are written only by Auth, after the resolver and the user check. A token without `Portal` is refused (HO-Q15).
- **Endpoints.** Every authorized endpoint declares its portals with a shared attribute or policy (`AcMECloud.Core`). Another portal gets **403** before any role, right or database check. An architecture test fails for any action without `[AllowAnonymous]` or a portal declaration, so the skeleton services are covered as soon as they get actions.
- **Ids.** User and role ids are looked up only in the database of the token's portal and organization:
  - The admin "role 1 everywhere" rule applies to Admin tokens only.
  - The head-office "roles 1 and 2 skip the rights" rule applies to HeadOffice tokens only, in their own database.
- **Tenants.** A head-office user reaches only the database of its signed token. A different organization would need a forged token.

### 6.4 Head-office menu and rights: ADR-022 (HO-Q5, HO-Q6, HO-Q7 answered)

- **The menu.**
  - One head-office menu for every head office: PORTAL 1 rows in `admin_portal.acme_menu`, with the legacy hierarchy and order up to four levels.
  - Each row carries its legacy `ModuleCode` / `ActivityCode` in two new nullable columns.
  - No `acme_` table goes into any head-office database.
  - The SQL is `01-SignIn/PROPOSED-SQL.md` operations 2 and 3.
- **The per-code rules** (`MENU.md` section 2) become data in the new AcMECloud table `acme_menu_visibility`: 40 rules, 56 rows.
  - A rule hides an entry, or shows it only, for listed codes, listed first-three-letter prefixes, minus listed exceptions.
  - A hidden entry hides its children.
  - The rules apply to every role, before the rights, as in the legacy.
- **Rights.**
  - **Roles 1 and 2** of the head-office database see everything the rules leave, without rights rows (the legacy bypass).
  - **Other roles** use `rights_user` of their own head-office database by the legacy codes (`Rights.FetchUserRightsForMenu`):
    - an entry with no legacy row is hidden;
    - an entry without a code is shown;
    - a folder is shown while a child is visible.
  - `acme_role_menu(_right)` stay PORTAL 0 only. No rights row is inserted anywhere.
- **Conflicts with ADR-016**, resolved in ADR-022 point 4:
  - "AcMECloud no longer reads the legacy rights" now holds for PORTAL 0 only.
  - "Admin role 1 everywhere" means the `admin_portal` role, on Admin tokens.
  - A second script, `002-acme-menu-head-office.sql`, joins the exception.
- **For `sdbinm`:** 124 of 147 entries are visible (validation 3.3 f).
- **Legacy quirks kept, reported (HO-Q19):** the whole Books of Accounts folder is hidden for non-multi-currency SDB head offices, and the whole Reports > Budget for DIOMYS.

### 6.5 Logout

As in the admin portal: the browser forgets the session and returns to `sso-login`. A JWT cannot be revoked before it expires (1440 minutes). A server-side block list or a shorter lifetime is HO-Q16 (b) or (c).

### 6.6 PASSWORD_STATUS (HO-Q8 answered: legacy)

- **The values.** `user_info.PASSWORD_STATUS`:
  - 0 means the password was generated by the portal or an admin (the legacy e-mails it in plain text when a head office is activated or a password is reset);
  - 1 means the user chose it.
- **The legacy.** The redirect to Change Password for status 0 is commented out on the live sign-in (`Default.aspx.cs:124-128`). Only the Change Password page reacts to status 0, by hiding the menu and Cancel.
- **AcMECloud phase 01 (as the legacy):**
  - A head-office session has `mustChangePassword = false` whatever the status.
  - Change Password sets status 1, with the legacy password rule.
  - The admin portal keeps its forced change (phase Admin 01).
- **Security implication:**
  - A generated password, which travelled by e-mail in plain text, can stay in use indefinitely.
  - Passwords stay reversible with the shared key (ADR-011).
- **Mitigation, later and only if the owner asks:** force the change (as Admin 01), or show a non-blocking reminder.

## 7. Owner decisions

Answers are recorded in `01-SignIn/DECISIONS.md`.

| # | Decision | State |
|---|---|---|
| HO-Q1 | Legacy source copy | **Answered:** `git portal 10-09` |
| HO-Q2 | Head-office STATUS | **Answered:** activated (2) only; intentional improvement |
| HO-Q3 | Connection source | **Answered:** `DB_NAME` + one server-side account (user secrets) |
| HO-Q4 | Portal isolation | **Answered:** claim + per-endpoint portals. **Open:** HO-Q4a (audience), HO-Q15 (old tokens) |
| HO-Q5 | Menu and rights | **Answered:** option A |
| HO-Q6 | Per-code rules | **Answered:** handled, as data |
| HO-Q7 | Menu depth | **Answered:** four levels. The folder convention is in ADR-022 |
| HO-Q8 | Forced password change | **Answered:** legacy (not forced) |
| HO-Q9 | Forgot Password | **Answered:** not in this phase |
| HO-Q10 | `sdbinm` clean-up | Prepared with backup and rollback; **waiting for approval** of `PROPOSED-SQL.md` |
| HO-Q11 | Development values | **Answered:** Auth API user secrets |
| HO-Q12 | Branch users | **Answered:** refused. **Open:** HO-Q12a (message) |
| HO-Q13 to HO-Q20 | SQL approval, PHASE approval, logout, SQL dry run, database account, legacy quirks, Change Password in the menu | **Open** |

## 8. Legacy source copies and the recheck

Four copies exist on the machine. The owner's reference is **`D:\Bharath\Source\Back up\Sept\git portal\git portal 10-09`** (README "Acme-Portal-Source-Testing", sitemaps dated 2026-07-14). It was compared file by file on 2026-12-01, ignoring whitespace, against `PortalSource new`, the copy first analysed:

| Files | Result |
|---|---|
| `headofficemenu.sitemap`, `branchofficemenu.sitemap`, `Global.asax.cs`, `ForgotPassword.aspx.cs`, `UserSystem.cs`, `SettingSystem.cs`, `HeadOfficeSystem.cs`, `RightSystem.cs`, `UserSQL.cs`, `RightsSQL.cs`, `HeadOfficeSQL.cs`, `UISettingSQL.cs`, `DataDrivenBase.cs`, `UserProperty.cs`, `EnumCommand.cs`, `CommonMember.cs`, `ACPERP_HO.sql` | **identical** |
| `HomeLoginMaster.Master.cs` | `mnuTop_DataBound` (role bypass), `LoadUserRights`, `IsValidUserAndAllowedMenu`, `IsAllowedMenu`, `ValidateAndConstructMenu`, `HideMenusBasedOnSettings`: **identical logic**; `mnuTop_MenuItemDataBound`: blank lines only. The rest is localisation and moved methods (line numbers shift) |
| `UIBase.cs` | `HeadOfficeCode` (connection), `SetMenuProvider`, `CheckUserRights`: identical. `AssignSetting`: the currency step is moved into `EnsureCurrencyFormatForCurrentHeadOffice` (runs per page, cached per head office in the session) |
| `Default.aspx.cs` | Identical, except that `Session["HeadOfficeInformation"]` is also set at the POST sign-in (30/06/2026) |
| `MasterBase.cs`, `ChangePassword.aspx.cs`, `HomeLogin.aspx.cs` | Localisation (French/English captions and messages) only |
| `AccountingPeriodSQL.cs` | A column alias in a list query (`'Year From'`); the sign-in query is identical |

**Conclusion:** every finding of the first draft holds for the owner's copy: the sign-in, the connection, the rights, the role bypass, the menu and the hide rules. The paths and line numbers in this folder are now the owner's copy.

The Git copy (`D:\Bharath\Git\Git portal acme\PortalSource`, 2025) is older:
- Its sitemap lacks Monitor > Project Details and Province Percentage.
- It still has Branch-Wise Cash Transactions and Reports > Budget > Budget Approved.
- It has no multi-currency or INMPDO menu rules.
- It is not used.

## 9. Phase plan (proposal)

| Phase | Folder | Content | Depends on |
|---|---|---|---|
| HeadOffice 01 | `01-SignIn` | Resolver, head-office sign-in, portal isolation, `sso-login` form, `/sso` hand-over, home shell with organization and user, authorized menu (pending items marked), Change Password, logout | the open questions of `01-SignIn/DECISIONS.md` |
| HeadOffice 02 | `02-Users-Roles-Rights` | Users, User Role, User Rights of the head-office database | 01 |
| HeadOffice 03+ | (owner) | Office, Data (Finance Masters, Statutory, Mapping, Vouchers, Budget, Settings), Reports, Tools, Ticketing, Help: one phase per module, as the owner writes them | 01, the menu decision |

Each later phase repeats its target service and app. `SERVICES.md` holds the proposal per menu.

## 10. What to do next

1. Answer the open questions of `01-SignIn/DECISIONS.md`.
2. Approve ADR-020, ADR-021 and ADR-022.
3. Approve `01-SignIn/PROPOSED-SQL.md`, one operation at a time, and say who runs it.
4. Set the Auth API user secrets (`01-SignIn/PHASE.md` section 7).
5. Set `01-SignIn/PHASE.md` to **Ready**.
