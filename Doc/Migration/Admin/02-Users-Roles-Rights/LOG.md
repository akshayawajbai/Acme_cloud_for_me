# Phase Admin 02 Log: Users, Roles and Rights

- **Built:** 2026-11-26, by Claude, from `PHASE.md` and the owner's decisions:
  - built in the **Auth** service (ADR-012);
  - legacy behaviour kept exactly;
  - Reset Password e-mails the new password, as the legacy does.
- **State:** built and checked; waiting for the owner's acceptance and the decisions in section 5. Not committed.
- **API contract:** `API.md` next to this file. Endpoint status: `../00-Analysis/SERVICES.md` section 2.

## 1. What was built

### Backend: Auth service (`/auth/api/v1`; every action needs a token)

| Controller | Actions | Right (legacy ModuleCode/ActivityCode) |
|---|---|---|
| `User` | GetUsers, GetUserById, CheckUserName, GetRoleOptions, SaveUser, UpdateUser, UpdateUserStatus, ResetUserPassword, DeleteUser | User/UserView |
| `Role` | GetRoles, GetRoleById, SaveRole, UpdateRole, DeleteRole | User/UserRoleView |
| `UserRights` | GetRightsRoles, GetModules, GetRightsByRole, SaveRightsByRole | User/UserRights |
| `Profile` | GetMyProfile, UpdateMyProfile | signed in and active |

**Access check (`AccessRightService`), on every action:**

- The caller's role and status are re-read from `user_info` (an inactive or unknown caller answers 401).
- Role 1 (Admin) passes every check, as in the legacy.
- Any other role needs `rights_user` ALLOW = 1 (`Rights.FetchRightsByUserRole`); otherwise 403.

**Other pieces:**

- `LegacyRandomPassword`: the legacy `GetRandomPassword`, 10 characters, using a cryptographic random generator.
- `MailContents.LegacyPasswordReset`: the legacy mail text.
- `ConversionHelper` `FirstListValue` / `RemainingListValues`: the legacy `GetFirstValue` / `RemoveFirstValue`.

### Frontend: `admin` app

| Module | Pages and routes |
|---|---|
| `users` | User list (`/users`); User form for add (`/add-user`) and edit (`/edit-user`) |
| `user-roles` | Role list with an add / rename dialog (`/user-roles`) |
| `user-rights` | Pick a role, tick modules and activities, Save (`/user-rights`) |
| `account` | My Profile (`/my-profile`), next to Change Password |

The menu has a "User" section. The shared `hasRight` helper hides an entry whose right the session lacks; the server checks the right again on every call.

## 2. Existing objects used (`admin_portal`, never changed)

- **Tables:** `user_info`, `user_role`, `rights_activities`, `rights_user`.
- **Queries (copied into `QueryText.cs`; 20 new and 2 reused from Admin 01, `User.Fetch` and `User.ResetPassword`):**
  - **User:** `User.FetchAll`, `User.Fetch`, `User.FetchUserByHeadOffice`, `User.Add`, `User.Update`, `User.Profile`, `User.UpdateUserStatus`, `User.ResetPassword`, `User.Delete`.
  - **UserRole:** `UserRole.FetchAll`, `UserRole.Fetch`, `UserRole.FetchRole`, `UserRole.Add`, `UserRole.Edit`, `UserRole.Delete`.
  - **Rights:** `Rights.FetchRoleType`, `Rights.FetchModuleList`, `Rights.FetchAllRightsByUserGroup`, `Rights.CheckDuplicateUserRightsByUserRole`, `Rights.InsertRightsByUserRole`, `Rights.DeleteRightsByUserRole`, `Rights.FetchRightsByUserRole`.
- **Not used:** `UserRole.FetchRoleByAdmin`, which is only for head-office admins.
- **Changes to the query text:**
  - `?NAME` became `@NAME`.
  - `User.FetchAll` was a direct-replace query: CREATEDBY and BRANCH_CODE are now bound parameters.
  - Optional `{...}` blocks are written as the legacy runs them for a portal user.

## 3. Checks run and results

| Check | Result |
|---|---|
| `dotnet build AcMECloud.slnx --no-incremental` (separate output folder; the running Gateway and Auth API lock `bin`) | **0 warnings, 0 errors** |
| `dotnet test AcMECloud.slnx` | **1,609 passed, 0 failed** (Auth API 183, Auth Application 157, Unified 821) |
| `npm run check` | **passed with 0 warnings** in all four apps; shared files byte-identical |
| SELECT queries against `admin_portal` | valid (read only; `User.FetchAll` is a full scan with filesort on 2 rows) |
| Security review | no injection, no password in responses or logs, fields set by the server are not taken from the body; findings in section 5 |
| **Not run** | calls against a running API with a real session (needs a sign-in with a real password), the reset mail (SMTP sending is off), and a browser click-through |

## 4. Differences from the legacy

**Added:**

- server-side right checks;
- the role saved must be one of the caller's role options;
- the user name must be free on save (409);
- the edit form never receives the password (the legacy decrypted it into the form);
- user 1 keeps its stored role on update;
- delete reads the user's status from the database.

**Changed:**

- Deleting a role that is in use: the database refuses it, and the API answers 409 "Cannot Delete. The Role Is Used By Users Or Rights.".
- Rights save writes only the changed activities. A tick over a legacy ALLOW 0 row replaces that row. The legacy insert of ALLOW 0 rows was a bug and is not copied.

**Kept, although odd:**

- an edit sets CREATEDBY to the editor;
- any user (user 1 and the caller included) can be deactivated;
- the list shows only users whose CREATEDBY is the caller;
- the list's name is empty when LASTNAME is NULL;
- the legacy random-password alphabet is kept;
- PLACE and CITY are written as NULL.

**Messages:**

- USER_SAVED had no English text, so the API uses "User Saved.".
- The legacy "Username is Available" message actually meant the name was taken. The API answers "User Name Already Exists." (409) or "User Name Is Available." (200).

## 5. Open questions for the owner

| # | Question | Today | Recommendation |
|---|---|---|---|
| 1 | **Limit user actions to the caller's own users?** Edit, status, reset and delete accept any user id; the legacy edit page did the same. A holder of User/UserView could change another user's e-mail (user 1 included) and then reset that user's password to the new address. Dormant: only role 1 can use these screens (no rights rows). **No longer dormant since the 2026-11-27 addendum:** any role can now be given `User.Users` rights. | Yes, before any other role gets User/UserView: act only on users in the caller's list, and let nobody but user 1 change user 1. |
| 2 | **Limit role actions to portal roles, and block self-escalation in User Rights?** Rename or delete accepts any role id; a holder of User/UserRights could tick every right for its own role. | Dormant (only role 1). **No longer dormant since the 2026-11-27 addendum:** a role given `User.UserRights` / `Save` can tick every right for its own role. | Yes, together with 1. |
| 3 | Refuse deactivating user 1 or yourself? | Allowed (legacy). | Yes. |
| 4 | Require the current password to change your own e-mail in My Profile? | Not required (legacy); the forgot-password code goes to that address. | Yes. |
| 5 | Enforce the forced password change on the server? | The page enforces it; the API accepts the token. | Yes, in a later hardening step. |
| 6 | Page the user list on the server? | Unpaged (2 users); the page sorts and searches in the browser. | Allow repository paging when the list grows. |
| 7 | Add rows to `rights_activities` for User/UserView, User/UserRoleView, User/UserRights? | Missing: these screens are Admin-only and cannot be ticked in User Rights. **Settled 2026-11-27 (ADR-016):** the rights now live in AcMECloud's own `acme_` tables; `rights_activities` is no longer used. | Your choice (AcMECloud may not add rows). |
| 8 | Keep `SMTPMailConfig:CCMailId` empty for Auth. | Empty. If set, every reset password would be copied there. | Keep it empty. |
| 9 | Two legacy password rules | The user form (UserAdd) allows `$ @ ! % * # ? &`; Change Password allows `$ @ ! % ^ ( ) * # ? &`. | Accept (legacy), or unify. |

## 6. Addendum 2026-11-27: dynamic menu and per-role rights (ADR-016)

The owner decided that the menu and the rights per role live in AcMECloud's own tables inside `admin_portal` (ADR-016). Sections 1 and 2 above describe the build of 2026-11-26; where they speak of `rights_activities`, `rights_user`, the legacy rights queries, `GetModules` or the rights `User/UserView`, `User/UserRoleView`, `User/UserRights`, this addendum replaces them. The current contract is `API.md`.

- **Tables (AcMECloud's own, not existing objects):** `acme_menu`, `acme_menu_right`, `acme_role_menu_right`, created and seeded by `Source/Database/admin_portal/001-acme-menu.sql` (idempotent; 19 admin-portal menu entries, 33 rights). Columns and queries: `.claude/architecture/Auth/database.md` section 2.
- **Queries:** 7 new menu queries in `QueryText.cs` (parameters in `Params.Menu`). Removed: `Rights.FetchUserRightsForMenu` (Admin 01), `Rights.FetchModuleList`, `Rights.FetchAllRightsByUserGroup`, `Rights.CheckDuplicateUserRightsByUserRole`, `Rights.InsertRightsByUserRole`, `Rights.DeleteRightsByUserRole`, `Rights.FetchRightsByUserRole`. Kept: `Rights.FetchRoleType`. `rights_activities` and `rights_user` are no longer read or written by AcMECloud.
- **Session:** `menu` comes from `acme_menu` in one query (Admin sees everything; another role the pages it holds View on, plus their parents; `accessRight` 1 when the role holds more than View, else 2). `rights` are `{ moduleCode: MENU_CODE, activityCode: RIGHT_CODE }`.
- **Access check:** `AccessRightService.CheckRightAsync(menuCode, rightCode)`; each action checks its own right (the table is in `API.md`, "Rights"). The Admin role bypasses every check.
- **UserRights API:** `GetModules` became `GetMenuRights` (`{ menus, rights }`); `GetRightsByRole` returns `number[]`; `SaveRightsByRole` takes `{ roleId, menuRightIds }` and replaces the role's rights in one transaction. `ApiActionName.Auth.GetModules` became `GetMenuRights`.
- **Frontend (`admin`):** the User Rights page is one card per top-level menu, a row per page, a check box per right, with Select All per row, menu and tree (ticking a right ticks View; unticking View clears the row); Save only with `User.UserRights` / `Save`. The User and Role list buttons follow their rights (`useHasRight`). A menu route with no page yet shows "Under Development". Change Password moved to the profile menu.
- **Checks:** Auth API tests 180, Auth Application tests 175, all passing; all 20 test projects pass with 0 warnings; `npm run check` passes in all four apps. **Verified live** on a temporary Auth API against the local `admin_portal`: `GetMenuRights` 200 (19 menus, 33 rights); a save of role 10, then read back; 422 for an unknown right and for the Admin role; role 10 restored to no rights.
- **Effect on section 5:** questions 1 and 2 are no longer dormant (any role can now be given these rights); question 7 is settled by ADR-016.
- **Open:** the Head Office and Branch Office portals (`PORTAL` 1 and 2) have no seeded menu yet.

**2026-11-27, later the same day: the access-level model (owner decision, ADR-016).** The first version above (a "View" right per page, check boxes) was replaced; where it differs, this paragraph holds and `API.md` is the contract. The menu is Module > Sub Module > Activity: in `acme_menu` a module is a top-level row without a route and a page has a route; `acme_menu_right` holds the activities only, without "View"; the new table `acme_role_menu` holds a role's access level per module or page (0 Deny, 1 Read Only, 2 Read/Write; a module is 0 or 2; no row = Deny); `acme_role_menu_right` holds the allowed activities; the new view `acme_menu_activity_view` lists the tree by name. `001-acme-menu.sql` stays idempotent and also removes the first version's View rows; it was run on the local `admin_portal` (19 menus, 19 activities). Rules: the Admin role (1) is Read/Write everywhere; a page's effective level is 0 when its module is Deny; a role sees the pages at effective level 1 or 2 and the modules at level 2 that hold one; an activity applies only when the role holds it and its page is at level 2. The session `menu` gives `accessRight` 1 at level 2 (and for modules) and 2 at level 1; the session `rights` are `{ menuCode, 'View' }` for each visible page plus `{ menuCode, rightCode }` for each allowed activity. `CheckRightAsync`: View needs level 1 or 2, any other code level 2 plus the activity; the per-action codes are unchanged. `QueryText.cs` has a shared private CTE `MenuLevels` and a new query `RoleMenuFetchByRole` (8 menu queries in all); `Params.Menu` adds `READ_WRITE_MENU_IDS` and `READ_ONLY_MENU_IDS`. UserRights API: `GetMenuRights` also returns `routePath`; `GetRightsByRole` returns `{ menus: [{ menuId, accessLevel }], menuRightIds }`; `SaveRightsByRole` takes `{ roleId, menus: [{ menuId, accessLevel }], menuRightIds }`, answers 400 for the validation messages (Menus Are Required., Too Many Menus In One Save., Menu Is Not Valid., A Menu Is Listed More Than Once., Access Level Must Be Deny, Read Only Or Read/Write., and the Rights messages), 422 in this order: Role Is Not Valid., Invalid Menu., Invalid Access Level. (Read Only on a module), Invalid Menu Right., An Activity Needs Its Page At Read/Write., and 200 "User Rights Saved." in one batch. Frontend (`admin` `modules/user-rights`): one table (S.No, Module, Sub Module, Activity, Access Rights) with a radio group per row (module Read/Write or Deny; page Read/Write, Read Only or Deny; activity Read/Write or Deny), "Read/Write All" and "Deny All"; children are locked to Deny while their module is Deny or their page is Read Only or Deny, each row keeping its own choice underneath; Save and Cancel centred in the card footer; read-only without `User.UserRights` / `Save`; the shared `DataTable` in client mode with no paging; no shared code changed. Checks: Auth API tests 187, Auth Application tests 181; all 20 test projects pass with 0 warnings; `npm run check` passes in all four apps. **Verified live** on a temporary Auth API against the local `admin_portal`: save and read back of User module 2, User page 1, User Role page 2 with Add; 422 for an activity on a Read Only page, for Read Only on a module, and for an activity under a Deny module; 400 for level 5; role 10 restored to nothing.
