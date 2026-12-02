# Phase 02: Admin Users, Roles and Rights

- **Status:** Built, awaiting the owner's acceptance (2026-11-26; log in `LOG.md`, contract in `API.md`). Owner decisions: built in the **Auth** service (ADR-012); Reset Password keeps the legacy e-mail of the new password; legacy behaviour kept exactly otherwise
- **Owner:** {owner}

## 1. Source (legacy)

| Legacy project | Page / screen | Path in the legacy source | Notes |
|---|---|---|---|
| AcMeERP | User list | `AcMeERP/Module/User/UserView.aspx(.cs)` | Grid: Name, Username, Role, Status (HO/BO columns hidden for portal users). Actions: Add, Edit, Status toggle, Reset Password, Delete |
| AcMeERP | User add / edit | `AcMeERP/Module/User/UserAdd.aspx(.cs)` | First Name\*, Last Name, Role\*, Username\* (availability check), Password / Confirm\* (8+ chars, a letter, a digit, a special character), Country Code (default 91), Mobile\*, Email\*, Address, Notes |
| AcMeERP | Role list / add | `AcMeERP/Module/User/RoleView.aspx`, `RoleAdd.aspx` | Name (max 30); Admin and Branch Admin rows cannot be edited or deleted |
| AcMeERP | User rights | `AcMeERP/Module/User/UserRights.aspx(.cs)` | Tree: role → module → activities, with checkboxes; rights are **per role** |
| AcMeERP | Change password, profile | `AcMeERP/Module/User/ChangePassword.aspx`, `ChangePasswordSuccess.aspx`, `UserProfile.aspx` | |
| Bosco.Model | `UserSystem`, `UserRoleSystem`, `RightSystem` | `Bosco.Model/UIModel/UserManagement/` | `ModuleView.aspx.cs` and `RightsSystem.cs` are dead code: skip |
| Bosco.SQL | `User.*`, `UserRole.*`, `Rights.*` | `Bosco.SQL/UserManagement/UserSQL.cs`, `UserRoleSQL.cs`, `RightsSQL.cs`, `UserRightsSQL.cs` | No stored procedures |

## 2. Target

| Service | Frontend app | Module / pages |
|---|---|---|
| `Auth` (users, roles, rights; ADR-012) | `admin` | `users`: User List, User Details, Role List, Role Details, User Rights |
| `Auth` (own password and profile) | `admin` | `profile`: Change Password, My Profile |

## 3. Existing database objects (used as they are, never changed)

Legacy database `admin_portal` (AcMECloud name per D1).

| Kind | Exact name | Operations | Used by |
|---|---|---|---|
| table | `user_info` | SELECT, INSERT (17 columns), UPDATE, UPDATE STATUS, UPDATE PASSWORD + PASSWORD_STATUS, DELETE | users, profile, password |
| table | `user_role` | SELECT, INSERT, UPDATE, DELETE | roles |
| table | `rights_activities` | SELECT | rights tree |
| table | `rights_user` | SELECT, INSERT, DELETE | rights save |
| query | `User.FetchAll`, `User.Fetch`, `User.FetchUserByHeadOffice`, `User.Add`, `User.Update`, `User.Delete`, `User.UpdateUserStatus`, `User.ResetPassword`, `User.CheckOldPassword`, `User.Profile` | copy unchanged into `QueryText.cs`; `User.FetchAll` uses direct replace (`CREATEDBY IN (?)`), so it becomes typed parameters and is reported | |
| query | `UserRole.FetchAll`, `FetchRole`, `FetchRoleByAdmin`, `Add`, `Edit`, `Fetch`, `Delete` | unchanged | |
| query | `Rights.FetchRoleType`, `FetchAllRightsByUserGroup`, `FetchModuleList`, `CheckDuplicateUserRightsByUserRole`, `InsertRightsByUserRole`, `DeleteRightsByUserRole` | unchanged | |

## 4. Endpoints and pages to build

| Endpoint or page | What it does | Who may use it | Differs from legacy? |
|---|---|---|---|
| User list (paged, searchable) | `User.FetchAll` for users created by the portal | `User/UserView` | Paging: the legacy query does not page; **the owner allows repository paging** (yes / no) |
| User get / add / update | Add with password (legacy rules), update without password | `User/UserView` | **yes:** the server checks the rights (the legacy UserAdd had none); username uniqueness is enforced on save; the edit form never receives the password |
| User status toggle, delete | Delete refused for USER_ID 1 ("Cannot Delete Admin User") and for active users | `User/UserView` | no |
| Reset password | Sets a random password and `PASSWORD_STATUS = 0` | `User/UserView` | **yes:** no password is emailed or shown; the user gets a reset message (D4) |
| Role list / add / update / delete | Admin and Branch Admin roles are locked | `User/UserRoleView` | **yes:** rights checked on the server; duplicate role name refused; delete refused while users or rights use the role (report if the owner prefers the legacy behaviour) |
| Rights tree get / save | Per role: modules and activities with ALLOW | `User/UserRights` | **yes:** save is one call per role (no duplicate `rights_user` rows) |
| Change password, my profile | Checks the current password, updates own profile | signed-in | no |

`USER_TYPE` is written as the legacy does (0), unless the owner says otherwise.

## 5. Out of scope

- Head-office and branch users (they live in each head-office DB).
- Module `BudgetINM` visibility rule (`IS_SDBINM_CONGREGATION`): a head-office concern.

## 6. Acceptance checks

- [ ] List, add, edit, toggle and delete a portal user; the admin user (ID 1) cannot be deleted and its role cannot be changed.
- [ ] A role without `UserView` gets 403 on the user endpoints.
- [ ] Rights saved for a role change the menu of a user with that role after the next sign-in.
- [ ] No endpoint returns a password.
- [ ] Build 0 warnings, tests, `npm run check` in `admin`.
