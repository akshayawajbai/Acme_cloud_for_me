# Admin Portal: Services, Menus, Processes and Endpoints

**Maintained document.** It maps every admin menu to the AcMECloud service that serves it, and lists each process, its endpoint, the legacy query and tables, the right that guards it, and its phase.

- **Status** is `Planned` until the phase is implemented. The implementing change sets it to `Built` (or `Changed` / `Dropped`, with the reason) and writes the real action name.
- The built endpoint is also recorded in `.claude/architecture/{S}/backend.md` section 4 (rule "Updating together"). This file is the plan across services; the service note is the truth for what exists.
- Owner decisions referred to (D1 to D9) are in `ANALYSIS.md` section 5. The menu walk-through is in `MENU.md`.

## How to read the endpoint tables

- **Route:** relative to the gateway, `http://localhost:5200/{service}/api/v1/{Controller}/{Action}` (backend-api-standards: action names are `ApiActionName.{S}` constants; parameters in the query string, no `{id}` segments; lists take `PagedQueryDTO` and return `PagedResult<T>`).
- **DB:** `P` = `admin_portal` (AcMECloud name per D1); `HO` = the head office's database (per D2).
- **Legacy query:** the `Bosco.SQL` enum, copied unchanged into the service's `QueryText.cs`.
- **Right:** the legacy `ModuleCode/ActivityCode`. "Admin" means role 1 only. A right marked † is checked by the legacy pages but **is not a row in `admin_portal.rights_activities`** (`DATABASE-CHECK.md` section 4), so only role 1 could use it. **Since ADR-016 (2026-11-27)** the built rows of Auth name their right as AcMECloud's `MenuCode/RightCode` (tables `acme_menu`, `acme_menu_right`, `acme_role_menu`, `acme_role_menu_right` in `admin_portal`; `View` is the page's access level, any other code an activity on a Read/Write page), which any role can be given; the planned rows of the other services keep the legacy right until their phase.

## Summary

> **Owner decision D-07.6 (2026-11-27, ADR-018):** only **Auth, Administration and Masters** use `admin_portal`; every admin page that reads or writes `admin_portal` is served by one of them, mostly by **Administration**. The pages planned in Office, Reports and Tools, and Reply Ticket (built in Tickets), moved to Administration; the sections below keep their numbers, their routes are now `/administration/api/v1/...`. Office, Reports, Tools and Tickets stay on `AcmeCloud_SDB` and serve no admin page.

| Service | Port / prefix | Admin menus served | Phases | Planned endpoints | Admin app modules |
|---|---|---|---|---|---|
| `Auth` | 5205 `/auth` | Sign-in, Forgot Password, Logout, Change Password, My Account; User, User Role, User Rights (ADR-012) | 01, 02 | 12 (8 built in 01) + 17 user/role/rights rows of section 2 | `admin`: `authentication`, `account` (`sso-login` does not match the API, see section 1) |
| `Administration` | 5218 `/administration` | Home (Dashboard); Head Office; Branch Office + Generate License Key; Tools: Download Key, Import Branches, Branch Logged History, Branch Location Logged History, HO wise Branch List / Details / Count, Upload Product, Acme.erp Template, Upload Voucher and Status, Clear Log, Acme Service, Delete Voucher, (Execute Query); Ticketing: Reply Ticket (D-07.6) | 03, 04, 05, 07, 08, 09, 10 | 7 (section 2 rows 18-23 + export) + 35 (section 3) + 10 (section 4) + 7 (section 6, all built) + 21 (section 7) | `dashboard`, `head-office`, `branch-office`, `monitoring`, `tickets`, `software`, `data-sync`, `database-tools` |
| `Masters` | 5206 `/masters` | Tools: Country (State) | 06 (D7, see `DATABASE-CHECK.md`) | 5 | `country` |
| (static) | - | Help: Head Office Manual, Branch Office Manual | 08 | 0 | menu links |
| `Office`, `Reports`, `Tools`, `Tickets`, `Common`, `Finance`, `Investments`, `Budget`, `Assets`, `Payroll`, `Utilities`, `Migration`, `Mapping` | | not used by the admin portal (on `AcmeCloud_SDB`, D-07.6) | - | - | - |

---

## 1. Auth (phases 01, 02)

**Menus:** sign-in (before the menu), header My Account / Logout, User → Change Password.
**Processes:** sign in, forced password change, forgot password (request code, verify, reset), hand-over to the admin app, current user and rights for the menu, sign out, change own password, view and update own profile.

| # | Verb | Route | What it does | Legacy query → table (DB) | Right | Phase | Status |
|---|---|---|---|---|---|---|---|
| 1 | POST | `/auth/api/v1/Authentication/SignIn` | Head-office code (`portal`), user name, password → portal and one-time code | `User.Authenticate` (`QueryText.UserAuthenticate`) → `user_info`, `user_role`, `branch_office`; `HeadOffice.FetchByCode` → `head_office` (P) | anonymous | 01 | **Built** |
| 2 | POST | `/auth/api/v1/Authentication/ExchangeSsoCode` | One-time code → session in the `admin` app, with `menu`, `mustChangePassword`, `allRights` and `rights` | `acme_menu`, `acme_menu_right`, `acme_role_menu`, `acme_role_menu_right` (AcMECloud's menu queries, ADR-016; was `Rights.FetchUserRightsForMenu`) | anonymous | 01 | **Built** (existing action, extended) |
| 3 | - | (none) | Sign out | - | signed in | 01 | **Dropped:** as the legacy, logout clears the session in the app (shared Sign Out item); the token is not revoked on the server (platform open item) |
| 4 | - | (none) | Current user and rights | - | signed in | 01 | **Changed:** delivered in the ExchangeSsoCode session (row 2), no separate endpoint |
| 5 | POST | `/auth/api/v1/Authentication/ForgotPassword`, `.../SendResetCode` | Step 1: check the user name; step 2: send the 4-digit code by Email (SMS answers 503 until a gateway is configured) | `User.FetchUserId` → `user_info` (P) | anonymous | 01 | **Built** (two actions, as the two legacy steps) |
| 6 | POST | `/auth/api/v1/Authentication/VerifyResetCode` | Step 3: check the code | `User.FetchUserId` → `user_info` (P) | anonymous | 01 | **Built** (POST) |
| 7 | POST | `/auth/api/v1/Authentication/ResetPassword` | Step 4: new password after a verified code | `User.FetchUserId`, `User.ResetPassword` (by USER_ID; replaces `User.ResetPasswordByUserName`) → `user_info` (P) | anonymous | 01 | **Built** (POST) |
| 8 | POST | `/auth/api/v1/Authentication/ChangePassword` | Current + new password (also the forced change) | `User.Fetch`, `User.CheckOldPassword`, `User.ResetPassword` → `user_info` (P) | signed in | 01, 02 | **Built** (POST) |
| 9 | GET | `/auth/api/v1/Profile/GetMyProfile` | Own profile | `User.Fetch` → `user_info` (P) | signed in | 02 | **Built** |
| 10 | PUT | `/auth/api/v1/Profile/UpdateMyProfile` | First / Last Name, Address, Country Code, Mobile, Email, Notes | `User.Profile` → `user_info` (P) | signed in | 02 | **Built** |
| 11 | - | (none) | Renew the token | - | signed in | 01 | **Not built:** the legacy has no refresh; the token lasts its configured lifetime (platform open item) |
| 12 | POST | `/auth/api/v1/Authentication/SwitchRole` | New session for another role (a legacy user holds one role) | `User.Fetch` (P); the menu and rights from the `acme_` menu tables (ADR-016) | signed in | 01 | **Built** (existing action, now on the portal users) |

**Pages (built, phase 01):** `admin`: `authentication` module with Login (`/login`: Head Office Code, User Name, Password; ADR-012) and Forgot Password (`/forgot-password`, four steps), `account` module with Change Password (`/change-password`, forced while `mustChangePassword`), Sign Out in the shared layout. `admin` has no `sso` callback (removed). `sso-login` is back to its pages of before phase 01 (e-mail sign-in, reset link), which do not match rows 1 and 5 to 7: **open item** until the Head Office / Branch Office sign-in is rebuilt (`../01-SignIn/LOG.md` section 8). **Phase 02:** My Profile (`/my-profile`, in `admin` `account`).

## 2. Administration (phases 02, 05)

> **Moved by ADR-012 (2026-11-26):** rows 1 to 17 and 24 (User, Role, UserRights) are built in the **Auth** service, at `/auth/api/v1/{Controller}/{Action}` instead of `/administration/...`; the rows stay here so the plan reads in one place. Rows 18 to 23 (Dashboard) stay in Administration.
>
> **Built 2026-11-26 (phase Admin 02):** rows 1-17 and 24 are Built in Auth, with these action names (`/auth/api/v1/...`): User/GetUsers, GetUserById, CheckUserName, GetRoleOptions, SaveUser, UpdateUser, UpdateUserStatus, ResetUserPassword, DeleteUser; Role/GetRoles, GetRoleById, SaveRole, UpdateRole, DeleteRole; UserRights/GetRightsRoles (row 24), GetMenuRights (was GetModules until ADR-016), GetRightsByRole, SaveRightsByRole. Profile/GetMyProfile and UpdateMyProfile (section 1 rows 9-10) are Built too. Exact contract: `../02-Users-Roles-Rights/API.md`.

**Menus:** Home (Dashboard); User → User, User Role, User Rights.
**Processes:** dashboard panels; list / add / edit / activate / deactivate / reset password / delete user; list / add / edit / delete role; read and save rights per role.

| # | Verb | Route | What it does | Legacy query → table (DB) | Right | Phase | Status |
|---|---|---|---|---|---|---|---|
| 1 | GET | `/administration/api/v1/User/GetUsers` | Paged, searchable user list | `User.FetchAll` → `user_info` (P) | `User.Users/View` | 02 | **Built (Auth)** |
| 2 | GET | `/administration/api/v1/User/GetUserById` | One user (no password) | `User.Fetch` (P) | `User.Users/View` | 02 | **Built (Auth)** |
| 3 | GET | `/administration/api/v1/User/CheckUserName` | Is the user name free | `User.FetchUserByHeadOffice` (P) | `User.Users/View` | 02 | **Built (Auth)** |
| 4 | GET | `/administration/api/v1/User/GetRoleOptions` | Roles for the user form | `UserRole.FetchRole` / `FetchRoleByAdmin` → `user_role` (P) | `User.Users/View` | 02 | **Built (Auth)** |
| 5 | POST | `/administration/api/v1/User/SaveUser` | Add user with password | `User.Add` (P) | `User.Users/Add` | 02 | **Built (Auth)** |
| 6 | PUT | `/administration/api/v1/User/UpdateUser` | Edit user (no password) | `User.Update` (P) | `User.Users/Edit` | 02 | **Built (Auth)** |
| 7 | PUT | `/administration/api/v1/User/UpdateUserStatus` | Activate / deactivate | `User.UpdateUserStatus` (P) | `User.Users/Status` | 02 | **Built (Auth)** |
| 8 | PUT | `/administration/api/v1/User/ResetUserPassword` | Random password, must change at next sign-in, no password emailed (D4) | `User.ResetPassword` (P) | `User.Users/ResetPassword` | 02 | **Built (Auth)** |
| 9 | DELETE | `/administration/api/v1/User/DeleteUser` | Refused for user 1 and active users | `User.Delete` (P) | `User.Users/Delete` | 02 | **Built (Auth)** |
| 10 | GET | `/administration/api/v1/Role/GetRoles` | Role list | `UserRole.FetchAll` → `user_role` (P) | `User.UserRoles/View` | 02 | **Built (Auth)** |
| 11 | GET | `/administration/api/v1/Role/GetRoleById` | One role | `UserRole.Fetch` (P) | `User.UserRoles/View` | 02 | **Built (Auth)** |
| 12 | POST | `/administration/api/v1/Role/SaveRole` | Add role (name unique: index `Index_Unique_UserRole`) | `UserRole.Add` (P) | `User.UserRoles/Add` | 02 | **Built (Auth)** |
| 13 | PUT | `/administration/api/v1/Role/UpdateRole` | Rename role (Admin locked) | `UserRole.Edit` (P) | `User.UserRoles/Edit` | 02 | **Built (Auth)** |
| 14 | DELETE | `/administration/api/v1/Role/DeleteRole` | Delete role (Admin locked) | `UserRole.Delete` (P) | `User.UserRoles/Delete` | 02 | **Built (Auth)** |
| 15 | GET | `/administration/api/v1/UserRights/GetMenuRights` (was `GetModules`) | Modules, pages and their activities `{menus, rights}` | `acme_menu`, `acme_menu_right` (ADR-016; was `Rights.FetchModuleList`) | `User.UserRights/View` | 02 | **Built (Auth)** |
| 16 | GET | `/administration/api/v1/UserRights/GetRightsByRole` | A role's access levels and allowed activities `{menus: [{menuId, accessLevel}], menuRightIds}` | `acme_role_menu`, `acme_role_menu_right` (ADR-016; was `Rights.FetchAllRightsByUserGroup`) | `User.UserRights/View` | 02 | **Built (Auth)** |
| 17 | PUT | `/administration/api/v1/UserRights/SaveRightsByRole` | Replaces a role's rights `{roleId, menus: [{menuId, accessLevel}], menuRightIds}` in one transaction | `acme_role_menu`, `acme_role_menu_right` (ADR-016; was `Rights.CheckDuplicateUserRightsByUserRole`, `InsertRightsByUserRole`, `DeleteRightsByUserRole`) | `User.UserRights/Save` | 02 | **Built (Auth)** |
| 18 | GET | `/administration/api/v1/Dashboard/GetPendingHeadOffices` | Head offices with status 1 | `HeadOffice.FetchAllHeadOffice` → `head_office` (P) | signed in portal user | 05 | Planned |
| 19 | GET | `/administration/api/v1/Dashboard/GetPendingBranchOffices` | Branch offices with status 1 | `BranchOffice.FetchAllBranchOffice` → `branch_office`, `head_office` (P) | same | 05 | Planned |
| 20 | GET | `/administration/api/v1/Dashboard/GetNewUpdates` | Builds released this month (5) | `Software.FetchByCurrentMonth` → `software` (P) | same | 05 | Planned |
| 21 | GET | `/administration/api/v1/Dashboard/GetLicenseRenewals` | Licences expiring within 30 days | `BranchOffice.FetchRenewalBranchOfficeByDays` → `branch_license`, `branch_office`, `head_office` (P) | same | 05 | Planned |
| 22 | GET | `/administration/api/v1/Dashboard/GetMultiSystemBranches` | Branches signed in from more than one system | `BranchOffice.FetchBranchHistoryMoreThanOneSystemByBranch` → `branch_logged_history` (P) | same | 05 | Planned |
| 23 | GET | `/administration/api/v1/Dashboard/ExportMultiSystemBranches` | Excel of the above | same | same | 05 | Planned |
| 24 | GET | `/administration/api/v1/UserRights/GetMenuActivities` | The admin menu's activity list (for the rights tree labels) | `Rights.FetchRoleType` → `user_role` (P) | `User.UserRights/View` | 02 | **Built (Auth)** |

**Admin app pages:** `dashboard` (Home), `users` (User List, User Details, Role List, Role Details, User Rights).

## 3. Administration: Head Office and Branch Office (phases 03, 04; planned in Office until D-07.6)

**Menus:** Office → Head Office, Branch Office (Generate License Key); Tools → Download Key, Import Branches.
**Processes:**

- Head office: list / export / add (no database creation, D3) / edit / activate / deactivate (first activation creates the HO admin user and accounting year) / database connection / resend login / delete.
- Branch: list / export / add / edit / view / activate (first activation creates the branch admin user) / resend login / delete.
- Licence: generate and save.
- Key: download one or many.
- Import branches from Excel.

| # | Verb | Route | What it does | Legacy query → table (DB) | Right | Phase | Status |
|---|---|---|---|---|---|---|---|
| 1 | GET | `/administration/api/v1/HeadOffice/GetHeadOffices` | Paged list | `HeadOffice.FetchAll` → `head_office`, `head_office_type`, `country`, `state` (P) | `Office/HeadOfficeView` | 03 | Planned |
| 2 | GET | `/administration/api/v1/HeadOffice/ExportHeadOffices` | Excel | `HeadOffice.FetchAllToExport` (P) | `Office/HeadOfficeView` | 03 | Planned |
| 3 | GET | `/administration/api/v1/HeadOffice/GetHeadOfficeById` | One head office (no DB password) | `HeadOffice.Fetch` (P) | `Office/HeadOfficeView` | 03 | Planned |
| 4 | GET | `/administration/api/v1/HeadOffice/CheckHeadOfficeCode` | Is the code free | `HeadOffice.FetchByCode` (P) | `Office/HeadOfficeAdd`† | 03 | Planned |
| 5 | GET | `/administration/api/v1/Lookup/GetHeadOfficeTypes` | Religious / Diocese / NGO | `HeadOffice.FecthType` → `head_office_type` (P) | signed in | 03 | Planned |
| 6 | GET | `/administration/api/v1/Lookup/GetCountries` | Country combo | `HeadOffice.FetchCountry` → `country` (P) | signed in | 03 | Planned |
| 7 | GET | `/administration/api/v1/Lookup/GetStates` | State combo by country | `HeadOffice.FetchState` → `state` (P) | signed in | 03 | Planned |
| 8 | POST | `/administration/api/v1/HeadOffice/SaveHeadOffice` | Add (P then HO; HO DB must exist, D3); email "Waiting for Approval" | `HeadOffice.Add` (P, HO) | `Office/HeadOfficeAdd`† | 03 | Planned |
| 9 | PUT | `/administration/api/v1/HeadOffice/UpdateHeadOffice` | Edit (P then HO) | `HeadOffice.Update` (P, HO) | `Office/HeadOfficeEdit`† | 03 | Planned |
| 10 | PUT | `/administration/api/v1/HeadOffice/UpdateHeadOfficeStatus` | Activate / deactivate; first activation creates the HO admin user + accounting year (once) | `HeadOffice.FetchBranch`, `HeadOffice.Status`, `HeadOffice.FetchHOAUser`, `User.Add`, `HeadOffice.UpdateUserStatus`, `AccountingPeriod.FetchAccountingYearType`, `AccountingPeriod.InsertAccountingYear` (P, HO) | `Office/HeadOffficeApprove`† | 03 | Planned |
| 11 | GET | `/administration/api/v1/HeadOffice/GetHeadOfficeDatabase` | Host and DB name (never the password) | `HeadOffice.FetchDatabase` (P) | `Office/UpdateDatbaseConnection`† | 03 (D2) | Planned |
| 12 | PUT | `/administration/api/v1/HeadOffice/UpdateHeadOfficeDatabase` | Change the connection reference | `HeadOffice.UpdateDB` (P) | same | 03 (D2) | Planned |
| 13 | POST | `/administration/api/v1/HeadOffice/SendHeadOfficeLogin` | Email the HO admin a reset link | `HeadOffice.FetchByCode` (P), `user_info` (HO) | `Office/CommunicateLoginInfo`† | 03 | Planned |
| 14 | DELETE | `/administration/api/v1/HeadOffice/DeleteHeadOffice` | HO then P; refused while branches exist | `HeadOffice.Delete` (HO, P) | `Office/HeadOfficeDelete`† | 03 | Planned |
| 15 | GET | `/administration/api/v1/BranchOffice/GetBranchOffices` | Paged list (filter head office) | `BranchOffice.FetchAll` → `branch_office`, `country`, `state` (P) | `Office/BranchOfficeView` | 04 | Planned |
| 16 | GET | `/administration/api/v1/BranchOffice/ExportBranchOffices` | Excel | `BranchOffice.FetchAllToExport` (P) | `Office/BranchOfficeView` | 04 | Planned |
| 17 | GET | `/administration/api/v1/BranchOffice/GetBranchOfficeById` | View / edit | `BranchOffice.View` / `Fetch` (P) | `Office/BranchOfficeView` | 04 | Planned |
| 18 | GET | `/administration/api/v1/BranchOffice/GetActiveHeadOffices` | Head-office combo (status 2) | `HeadOffice.FetchActiveHeadOffice` (P) | `Office/BranchOfficeAdd`† | 04 | Planned |
| 19 | GET | `/administration/api/v1/BranchOffice/CheckBranchCode` | Is HO + part code free | `BranchOffice.FetchByBranchCodeAvailable` (P) | `Office/BranchOfficeAdd`† | 04 | Planned |
| 20 | POST | `/administration/api/v1/BranchOffice/SaveBranchOffice` | Add; key code = max + 1; P then HO; email | `License.NewBranchUniqueCodeFetch`, `BranchOffice.Add` (P, HO), `UpdateUserInfo` (HO) | `Office/BranchOfficeAdd`† | 04 | Planned |
| 21 | PUT | `/administration/api/v1/BranchOffice/UpdateBranchOffice` | Edit (P then HO) | `BranchOffice.Update` (P, HO), `UpdateUserInfo` (HO) | `Office/BranchOfficeEdit`† | 04 | Planned |
| 22 | PUT | `/administration/api/v1/BranchOffice/UpdateBranchOfficeStatus` | Activate / deactivate; first activation creates the branch admin user | `BranchOffice.Status`, `FetchBOAUser`, `User.Add`, `UpdateUserStatus` (P, HO) | `Office/BranchOfficeApprove`† | 04 | Planned |
| 23 | POST | `/administration/api/v1/BranchOffice/SendBranchOfficeLogin` | Email the branch admin a reset link | `BranchOffice.FetchByBranchCode` (P), `user_info` (HO) | `Office/CommunicateLoginInfo`† | 04 | Planned |
| 24 | DELETE | `/administration/api/v1/BranchOffice/DeleteBranchOffice` | HO, licences, P | `BranchOffice.Delete` (HO), `FetchBranchIdByBranchCode`, `License.DeleteLicenseByBranch`, `BranchOffice.Delete` (P) | `Office/BranchOfficeDelete`† | 04 | Planned |
| 25 | GET | `/administration/api/v1/License/GetLicenseByBranch` | Latest licence of a branch (or the branch) | `License.LicenseDetailsByBranchIdFetch` → `branch_license`, `branch_office`, `head_office`, `country`, `state` (P) | `Office/CreateLicenseKey` | 04 | Planned |
| 26 | POST | `/administration/api/v1/License/SaveLicense` | New `branch_license` row with the next identification number | `License.NewLicenseIdentificationNumberFetch`, `License.Add` (P) | `Office/CreateLicenseKey` | 04 | Planned |
| 27 | GET | `/administration/api/v1/License/GetLicenseHistory` | Earlier licences of a branch | `branch_license` (P) | `Office/CreateLicenseKey` | 04 | Planned |
| 28 | GET | `/administration/api/v1/LicenseKey/GetKeyBranches` | Approved branches with a licence (paged) | `BranchOffice.FetchBranchforKeyDownload` (P) | `Tools/DownloadLicenseKey` | 04 | Planned |
| 29 | GET | `/administration/api/v1/LicenseKey/DownloadLicenseKey` | One branch's encrypted key XML | `License.LicenseDetailsByBranchCodeFetch` (P), `BranchLocation.FetchBranchLocation` → `branch_location` (HO) | `Tools/DownloadLicenseKey` | 04 | Planned |
| 30 | POST | `/administration/api/v1/LicenseKey/DownloadLicenseKeys` | Zip of several keys | same | `Tools/DownloadLicenseKey` | 04 | Planned |
| 31 | GET | `/administration/api/v1/BranchImport/GetImportTemplate` | The Excel template | file | `Tools/ImportBranches`† | 04 | Planned |
| 32 | POST | `/administration/api/v1/BranchImport/ValidateImport` | Checks every row, returns errors per row | `BranchOffice.FetchByBranchCodeAvailable`, `FetchCountry`, `FetchState` (P) | `Tools/ImportBranches`† | 04 | Planned |
| 33 | POST | `/administration/api/v1/BranchImport/ImportBranches` | Creates branches (P, then the row's HO) and governing members, welcome emails | `License.NewBranchUniqueCodeFetch`, `BranchOffice.Add` (P, HO), `ExecutiveMembers.Add` → `master_executive_committee` (HO) | `Tools/ImportBranches`† | 04 | Planned |
| 34 | GET | `/administration/api/v1/BranchOffice/GetBranchImportBlankTemplate` | Empty branch template from the list page | file | `Office/BranchOfficeView` | 04 | Planned |
| 35 | GET | `/administration/api/v1/HeadOffice/GetHeadOfficeOptions` | Head-office combo for filters | `HeadOffice.FetchHeadOfficeforCombo` (P) | signed in | 03 | Planned |

**Admin app pages:** `head-office` (Head Office List, Head Office Details, Database Connection); `branch-office` (Branch Office List, Branch Office Details, License, Download Key, Import Branches).

## 4. Administration: monitoring (phase 05; planned in Reports until D-07.6)

**Menus:** Tools → Branch Logged History, Branch Location Logged History, HO wise Branch List, HO wise Branch Details, HO wise Branch Count.
**Processes:** filter, list (server paged), expand detail, export to Excel.

| # | Verb | Route | What it does | Legacy query → table (DB) | Right | Phase | Status |
|---|---|---|---|---|---|---|---|
| 1 | GET | `/administration/api/v1/BranchMonitor/GetBranchLoggedHistory` | By date and head office | `BranchOffice.FetchBranchLoggedInfoByHeadOfficeCode` → `branch_logged_history` (P) | `Tools/BranchLoggedHistory`† | 05 | Planned |
| 2 | GET | `/administration/api/v1/BranchMonitor/ExportBranchLoggedHistory` | Excel | same | same | 05 | Planned |
| 3 | GET | `/administration/api/v1/BranchMonitor/GetBranchLocationHistory` | Branches on more than one system | `BranchOffice.FetchBranchHistoryMoreThanOneSystemByBranchLocation` (P) | `Tools/BranchLocationLoggedHistory`† | 05 | Planned |
| 4 | GET | `/administration/api/v1/BranchMonitor/GetBranchLocationHistoryDetails` | Sign-ins of one branch | same table (P) | same | 05 | Planned |
| 5 | GET | `/administration/api/v1/BranchMonitor/ExportBranchLocationHistory` | Excel | same | same | 05 | Planned |
| 6 | GET | `/administration/api/v1/HeadOfficeBranch/GetBranchList` | HO wise branch list | `BranchOffice.FetchHeadOfficewiseBranchOffice` → `head_office`, `branch_office` (P) | `Tools/HOwiseBranchList`† | 05 | Planned |
| 7 | GET | `/administration/api/v1/HeadOfficeBranch/GetBranchDetails` | HO wise branch details | `BranchOffice.FetchHeadOfficewiseBranchOfficeDetailed` (P) | `Tools/BranchListInfo`† | 05 | Planned |
| 8 | GET | `/administration/api/v1/HeadOfficeBranch/GetBranchCount` | HO wise branch count | `BranchOffice.FetchHeadOfficewiseBranchOfficeCount` (P) | `Tools/BranchListCount`† | 05 | Planned |
| 9 | GET | `/administration/api/v1/HeadOfficeBranch/ExportHeadOfficeBranchReport` | Excel of list / details / count (report type in the query) | as above | as above | 05 | Planned |
| 10 | GET | `/administration/api/v1/BranchMonitor/GetHeadOfficeFilter` | Head-office filter options | `HeadOffice.FetchHeadOfficeforCombo` (P) | signed in | 05 | Planned |

**Admin app pages:** `monitoring` (Branch Logged History, Branch Location Logged History, HO Wise Branch List, HO Wise Branch Details, HO Wise Branch Count).

## 5. Masters (phase 06)

**Menu:** Tools → Country (State is a copy).
**Processes:** list, add, edit, delete country.

**Owner decision before this service is used:** `admin_portal.country` has only COUNTRY_ID, COUNTRY, COUNTRY_CODE. The legacy page writes Symbol, Currency Code and Currency Name, which exist only in a head office's `country`. Details: `DATABASE-CHECK.md` section 3.

| # | Verb | Route | What it does | Legacy query → table (DB) | Right | Phase | Status |
|---|---|---|---|---|---|---|---|
| 1 | GET | `/masters/api/v1/Country/GetCountries` | List ordered by name | `Country.FetchAll` → `country` (P or HO, D7) | `Data/CountryView`† | 06 | Planned |
| 2 | GET | `/masters/api/v1/Country/GetCountryById` | One country | `Country.Fetch` | `Data/CountryView`† | 06 | Planned |
| 3 | POST | `/masters/api/v1/Country/SaveCountry` | Add | `Country.Add` | `Data/CountryAdd`† | 06 | Planned |
| 4 | PUT | `/masters/api/v1/Country/UpdateCountry` | Edit | `Country.Update` | `Data/CountryAdd`† | 06 | Planned |
| 5 | DELETE | `/masters/api/v1/Country/DeleteCountry` | Delete | `Country.Delete` | `Data/CountryAdd`† | 06 | Planned |

## 6. Administration: Reply Ticket (phase 07; built in Tickets, moved by D-07.6)

**Menu:** Ticketing → Reply Ticket.
**Processes:** list tickets with replies, reply, change status, edit / delete own posts.

| # | Verb | Route | What it does | Legacy query → table (DB) | Right | Phase | Status |
|---|---|---|---|---|---|---|---|
| 1 | GET | `/administration/api/v1/Ticket/GetTickets` | Paged, searched tickets with their replies (filter head office, branch, status; paged on the server, D-07.5) | `TroubleTicket.FetchAll` (derived: `TicketFetchPage`, `TicketCount`), `FetchReplies` (derived: `TicketFetchRepliesOfTickets`, one query per page) → `trouble_ticket` (P) | `Ticketing.ReplyTicket/View` | 07 | **Built** |
| 2 | GET | `/administration/api/v1/Ticket/GetTicketById` | Ticket with its replies | `TroubleTicket.FetchTicketById` (derived: `TicketFetchById`; the legacy select list is broken, reported), `FetchReplies` (derived: `TicketFetchRepliesOfTickets`) (P) | `Ticketing.ReplyTicket/View` | 07 | **Built** |
| 3 | POST | `/administration/api/v1/Ticket/SaveReply` | Reply (new row with REPLIED_TICKET_ID); no mail (D-07.4) | `TroubleTicket.Add` (P) | `Ticketing.ReplyTicket/Reply` | 07 | **Built** |
| 4 | PUT | `/administration/api/v1/Ticket/UpdateTicketStatus` | Completed / In Progress / Clarification | `TroubleTicket.UpdateStatus` (P) | `Ticketing.ReplyTicket/Status` | 07 | **Built** |
| 5 | PUT | `/administration/api/v1/Ticket/UpdateTicket` | Edit own ticket or reply (poster only, also on the server, D-07.3; not on a completed ticket) | `TroubleTicket.Update` (P) | `Ticketing.ReplyTicket/Edit` | 07 | **Built** |
| 6 | DELETE | `/administration/api/v1/Ticket/DeleteTicket` | Delete own ticket or reply (poster only, D-07.3; not on a completed ticket) | `TroubleTicket.Delete` (P) | `Ticketing.ReplyTicket/Delete` | 07 | **Built** |
| 7 | GET | `/administration/api/v1/Ticket/GetTicketHeadOffices` | The head offices that have posted a ticket (the list's head office filter) | AcMECloud's own `TicketHeadOfficeFetch` → `trouble_ticket` (P) | `Ticketing.ReplyTicket/View` | 07 | **Built** (new) |

> **Built 2026-11-27 (phase Admin 07):** first in the Tickets service on `admin_portal` (D-07.2), then **moved to the Administration service** the same day (D-07.6); the caller is the session user (D-07.7). Every action checks its right of `Ticketing.ReplyTicket` on the server (AcMECloud's menu tables, ADR-016; the legacy rights `TroubleTicket/...` are not used). Contract: `../07-Ticketing/API.md`; what was built: `../07-Ticketing/LOG.md`; the service note: `.claude/architecture/Administration/backend.md` section 4.

**Admin app pages:** `tickets` (Reply Ticket `/reply-ticket`, Ticket Details `/ticket-details`).

## 7. Administration: software, data sync and voucher tools (phases 08, 09, 10; planned in Tools until D-07.6)

**Menus:** Tools → Upload Product, Acme.erp Template, Upload Voucher (Off-line) and Status, Clear Log, Acme Service, Delete Voucher, Execute Query; Help (static).
**Processes:**

- Builds: list / add / edit / delete / download.
- Templates: list / download / upload.
- Data sync: upload a voucher file, view status, mail branches, clear the sync log, service status / start / stop / log.
- Vouchers: preview and delete a branch's vouchers.
- Execute Query is not planned.

| # | Verb | Route | What it does | Legacy query → table (DB) | Right | Phase | Status |
|---|---|---|---|---|---|---|---|
| 1 | GET | `/administration/api/v1/Software/GetSoftwareList` | Builds list | `Software.FetchAll` → `software` (P) | `Tools/SoftwareDownload` | 08 | Planned |
| 2 | GET | `/administration/api/v1/Software/GetSoftwareById` | One build | `Software.Download` (P) | `Tools/SoftwareDownload` | 08 | Planned |
| 3 | POST | `/administration/api/v1/Software/SaveSoftware` | Upload build + release notes (multipart, to the Administration file folder, D9) | `Software.Add` (P) | `Tools/SoftwareUpload` | 08 | Planned |
| 4 | PUT | `/administration/api/v1/Software/UpdateSoftware` | Edit (optionally replace files) | `Software.Update` (P) | `Tools/SoftwareModify` | 08 | Planned |
| 5 | DELETE | `/administration/api/v1/Software/DeleteSoftware` | Record + files | `Software.Delete` (P) | `Tools/SoftwareDelete` | 08 | Planned |
| 6 | GET | `/administration/api/v1/Software/DownloadSoftwareFile` | Build or release notes by id | `Software.Download` (P) | `Tools/SoftwareDownload` | 08 | Planned |
| 7 | GET | `/administration/api/v1/Template/GetTemplates` | Files per module | files only | `Tools/DownloadTemplate`† | 08 | Planned |
| 8 | GET | `/administration/api/v1/Template/DownloadTemplate` | One template | files only | `Tools/DownloadTemplate`† | 08 | Planned |
| 9 | POST | `/administration/api/v1/Template/UploadTemplate` | Upload .xls / .xlsx for a module | files only | Admin | 08 | Planned |
| 10 | GET | `/administration/api/v1/DataSync/GetDataSyncTasks` | Paged status grid | `HeadOffice.FetchDataSyncStatus` → `datasync_task`, `datasync_status`, `head_office`, `branch_office` (P) | `Tools/UploadVoucherFile` | 09 | Planned |
| 11 | POST | `/administration/api/v1/DataSync/UploadVoucherFile` | Validate the XML, store it where AcMEDS reads it (D8), queue the task | `HeadOffice.GetActiveOfficeInfo`, `HeadOffice.ScheduleDataSycnTask` (P); projects / ledgers (HO) | `Tools/UploadVoucherFile` | 09 | Planned |
| 12 | POST | `/administration/api/v1/DataSync/SendBranchMail` | Email selected branches | `HeadOffice.FetchBranchOfficeMailId` → `branch_office` (P) | `Tools/UploadVoucherFile` | 09 | Planned |
| 13 | DELETE | `/administration/api/v1/DataSync/ClearDataSyncLog` | Delete tasks by status (+ optional head office / date) | `Software.DeleteLog` → `datasync_task` (P) | `Tools/ClearLogData` | 09 | Planned |
| 14 | GET | `/administration/api/v1/DataSync/GetDataSyncStatuses` | Status options | `datasync_status` (P) | `Tools/UploadVoucherFile` | 09 | Planned |
| 15 | GET | `/administration/api/v1/SyncService/GetServiceStatus` | AcMEDS status (D8) | Windows service | `Tools/AcmeService`† | 09 | Planned |
| 16 | PUT | `/administration/api/v1/SyncService/StartService` | Start AcMEDS (D8) | Windows service | `Tools/AcmeService`† | 09 | Planned |
| 17 | PUT | `/administration/api/v1/SyncService/StopService` | Stop AcMEDS (D8) | Windows service | `Tools/AcmeService`† | 09 | Planned |
| 18 | GET | `/administration/api/v1/SyncService/GetServiceLog` | Service log text (D8) | file | `Tools/AcmeService`† | 09 | Planned |
| 19 | DELETE | `/administration/api/v1/SyncService/ClearServiceLog` | Truncate the service log (D8) | file | `Tools/AcmeService`† | 09 | Planned |
| 20 | GET | `/administration/api/v1/VoucherTools/GetDeleteVoucherPreview` | Row counts per table for a branch | `HeadOffice.FetchHeadOfficeforCombo` (P), `BranchOffice.FetchBranchbyHeadOffice` (HO), counts on the six voucher tables (HO) | `Tools/DeleteVoucher` | 10 (D6) | Planned |
| 21 | DELETE | `/administration/api/v1/VoucherTools/DeleteBranchVouchers` | The six deletes in one transaction, audit entry | `VoucherMaster.DeleteCCVoucher`, `VoucherTransDetails.Delete`, `VoucherMaster.Delete`, `VoucherTransDetails.DeleteFDRenewal`, `VoucherTransDetails.DeleteFDAccount`, `VoucherMaster.DeleteOPBalance` (HO) | `Tools/DeleteVoucher` | 10 (D6) | Planned |
| - | - | (none) | Execute Query: not planned (D6) | - | `Tools/ExcuteQuery`† | 10 | Not planned |

**Admin app pages:** `software` (Product List, Product Details, Templates); `data-sync` (Upload Voucher, Sync Status, Clear Log, Service Status); `database-tools` (Delete Voucher). Help: menu links to the static manuals.

## 8. Admin app routes (frontend, `Source/Frontend/admin`)

> **ADR-019 (2026-11-28):** the module folders follow the menu, `src/modules/{module}/{sub-module}` from the menu code (`User.UserRoles` -> `user/user-roles`), or `src/modules/{sub-module}` when the module has only one sub module (`Ticketing.ReplyTicket` -> `reply-ticket`). The built rows show their folders; a planned row gets its folder from its menu code when it is built (for example `Office.HeadOffice` -> `office/head-office`: Office has two sub modules), not from the module name written here.

| Menu | Route (planned) | Module | Service(s) called |
|---|---|---|---|
| Home | `/` | `home` | Administration |
| User / User | `/users` (built) | `user/users` | Auth |
| User / User Role | `/user-roles` (built) | `user/user-roles` | Auth |
| User / User Rights | `/user-rights` (built) | `user/user-rights` | Auth |
| User / Change Password, My Account | `/profile` | `profile` | Auth |
| Office / Head Office | `/head-offices` | `head-office` | Administration |
| Office / Branch Office | `/branch-offices`, `/branch-offices/license` | `branch-office` | Administration |
| Tools / Download Key | `/tools/download-key` | `branch-office` | Administration |
| Tools / Import Branches | `/tools/import-branches` | `branch-office` | Administration |
| Tools / Upload Product | `/tools/products` | `software` | Administration |
| Tools / Acme.erp Template | `/tools/templates` | `software` | Administration |
| Tools / Upload Voucher and Status | `/tools/data-sync` | `data-sync` | Administration |
| Tools / Clear Log | `/tools/clear-log` | `data-sync` | Administration |
| Tools / Acme Service | `/tools/sync-service` | `data-sync` | Administration |
| Tools / Delete Voucher | `/tools/delete-voucher` | `database-tools` | Administration |
| Tools / Branch Logged History … HO wise Branch Count | `/tools/monitoring/*` | `monitoring` | Administration |
| Tools / Country | `/tools/country` | `country` | Masters |
| Ticketing / Reply Ticket | `/reply-ticket`, `/ticket-details` (built) | `reply-ticket` | Administration |
| Help | external links | - | - |

## 9. Change log of this document

| Date | Change |
|---|---|
| 2026-11-26 | First version: 112 planned endpoints across 7 services for the admin portal |
| 2026-11-26 | Admin 01 implemented: Auth rows 1, 2, 5 to 8 and 12 Built (all POST on controller `Authentication`); row 3 Dropped, row 4 Changed, row 11 Not built (reasons in the rows); row 12 SwitchRole added (existing action) |
| 2026-11-26 | ADR-012: User, Role and UserRights (section 2 rows 1-17, 24) move to the Auth service; admin portal signs in by itself |
| 2026-11-26 | Admin 02 implemented in Auth: section 2 rows 1-17 and 24 Built; section 1 rows 9-10 (My Profile) Built |
| 2026-11-26 | Owner: `admin` `/sso` callback removed (admin signs in only at `/login`); `sso-login` put back to its pages of before phase 01, which do not match the Auth API (open item). Summary row and section 1 pages corrected |
| 2026-11-27 | ADR-016: the menu and the rights per role move to AcMECloud's `acme_menu`, `acme_menu_right`, `acme_role_menu_right` in `admin_portal`. Section 1 rows 2 and 12 (session menu and rights) and section 2 rows 15 to 17 changed (row 15 `GetModules` became `GetMenuRights`); the right column of section 2 rows 1 to 17 and 24 is now the per-action `MenuCode/RightCode`; `rights_activities` and `rights_user` are no longer used |
| 2026-11-27 | ADR-016 access-level model: the menu is Module > Sub Module > Activity; a role has an access level per module and page (`acme_role_menu`, new: Deny, Read Only, Read/Write) plus its allowed activities (`acme_role_menu_right`; `acme_menu_right` no longer has View rows). Section 1 row 2 and section 2 rows 16 and 17 changed (`GetRightsByRole` answers `{menus, menuRightIds}`, `SaveRightsByRole` takes `{roleId, menus, menuRightIds}`); the right column keeps its codes, `View` now meaning the page's access level |
| 2026-11-27 | Admin 07 implemented in the Tickets service, which now connects to `admin_portal` (D-07.2): section 6 rows 1-6 Built with the planned action names (the right column is now `Ticketing.ReplyTicket/View`, `Reply`, `Status`, `Edit`, `Delete`, ADR-016); row 7 `GetTicketHeadOffices` added and Built (the head office filter); the list is paged on the server (D-07.5); summary row, section 6 pages and section 8 route corrected |
| 2026-11-27 | D-07.6 (ADR-018): only Auth, Administration and Masters use `admin_portal`. Sections 3, 4, 6 and 7 move to Administration (routes `/administration/api/v1/...`); section 6 (Reply Ticket) moved from Tickets with its seven built actions; D-07.7: the Reply Ticket caller is the session user. Summary and section 8 rewritten; section 8 User rows corrected to Auth (built there, ADR-012) |
| 2026-11-28 | ADR-019: section 8 module column of the built rows now names the menu folders (`home`, `user/users`, `user/user-roles`, `user/user-rights`, `ticketing/reply-ticket`); the User routes corrected to `/user-roles` and `/user-rights` (as built) |
| 2026-11-28 | ADR-019, one-sub-module rule: a module with a single sub module gets no folder of its own; Reply Ticket is `reply-ticket` |
