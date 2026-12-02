# Phase Admin 02: API contract (Users, Roles, Rights, My Profile)

Backend of phase 02, built in the **Auth** service (ADR-012). This is the contract the `admin` app codes against.

## Common rules

- **Base URL:** `http://localhost:5200/auth/api/v1/{Controller}/{Action}` (gateway prefix `auth`). JSON is camelCase.
- **Token:** every action needs `Authorization: Bearer <token>`. No action is anonymous.
- **Envelope:** every answer is a `ResultArgs`: `{ statusCode, statusMessage, resultData, errors[], traceId, timestamp }`. Show `statusMessage` unchanged in the toast (F-11).
- **Query parameters** are only on GET and DELETE. The body is only on POST and PUT.

### Answers every action can give

| HTTP | statusMessage | When |
|---|---|---|
| 400 | `Invalid Request.` with `errors[]` of `{ field, message }` | The validator refused the input. The messages are listed per action below. |
| 401 | `Unauthorized Access.` | No valid token, or the signed-in user no longer exists, or the user is inactive (STATUS ≠ 1). The user is read again on every call. |
| 403 | `You Do Not Have Permission To Perform This Action.` | The caller's role does not hold the right of the action. Not used by Profile. |
| 500 | `An Internal Server Error Occurred.` | An unexpected failure. It is logged and the answer carries a `traceId`. |

### Rights

The rights are AcMECloud's own menu tables in `admin_portal` (ADR-016: `acme_menu`, `acme_menu_right`, `acme_role_menu`, `acme_role_menu_right`), read again on every call. The menu is Module > Sub Module > Activity: a role has an access level per module and page (0 Deny, 1 Read Only, 2 Read/Write; a module is 0 or 2; no row is Deny) and the activities it is allowed. Each action checks its own right, a menu code and a right code: `View` needs the page at Read Only or Read/Write (a page is Deny when its module is Deny); any other code needs the page at Read/Write and the activity. Role 1 (Admin) passes every check, as in the legacy. `Profile` needs no right: signed in and active only.

| Menu code | View | Add | Edit | Status | ResetPassword | Delete | Save |
|---|---|---|---|---|---|---|---|
| `User.Users` | GetUsers, GetUserById, CheckUserName, GetRoleOptions | SaveUser | UpdateUser | UpdateUserStatus | ResetUserPassword | DeleteUser | |
| `User.UserRoles` | GetRoles, GetRoleById | SaveRole | UpdateRole | | | DeleteRole | |
| `User.UserRights` | GetRightsRoles, GetMenuRights, GetRightsByRole | | | | | | SaveRightsByRole |

Any role can be given these rights on the User Rights page.

> The session (`Authentication/ExchangeSsoCode`) carries the role's `menu` (the pages at Read Only or Read/Write and the modules at Read/Write that hold one; `accessRight` 1 at Read/Write and for a module, 2 at Read Only), `allRights` and `rights[]` (`{ moduleCode: MENU_CODE, activityCode }`: `View` for each visible page, plus the `RIGHT_CODE` of each allowed activity of a Read/Write page, for example `{ moduleCode: "User.Users", activityCode: "Add" }`). Use them only to show the menu and hide buttons. The server decides access.

---

## User (menu `User.Users`)

### GET `User/GetUsers`

- **Request:** no input.
- **200** `Data Retrieved Successfully.`
- **`resultData`:** an array, which can be empty, of `{ userId, name, userName, role, contactNo, email, status, isActive }`.
  - `status` is `"Active"` or `"Inactive"`.
  - `email` holds several addresses joined with `", "`.
  - `name` is `""` when the last name is empty (legacy CONCAT).
- **Scope:** as in the legacy, the list holds only the users whose CREATEDBY is the signed-in user, ordered by user name. The Admin user (CREATEDBY 0) is not listed.
- **Not paged on the server.** The legacy query does not page, and PHASE.md has not settled repository paging. The whole list comes back (`user_info` holds 2 rows). Page, sort and search on the client until the owner decides.

### GET `User/GetUserById?userId={int}`

- **200** `Data Retrieved Successfully.`
- **`resultData`:** `{ userId, userName, firstName, lastName, address, countryCode, contactNo, emailId, notes, roleId, userRole, status, userStatus }`.
  - `status` is 1 or 0.
  - `userStatus` is `"Active"` or `"Inactive"`.
  - The password is never returned.
- **404** `User Not Found.`
- **400** `User Is Not Valid.` (userId must be > 0)

### GET `User/CheckUserName?userName={string}`

- The user name is trimmed. The match ignores case, like the database.
- **200** `User Name Is Available.`
- **409** `User Name Already Exists.`
- **400** `User Name Is Required.` / `User Name Is Too Long.` (at most 50)

### GET `User/GetRoleOptions`

- **200** `Data Retrieved Successfully.`
- **`resultData`:** an array of `{ roleId, roleName }`.
- The list holds the portal roles (ACCESSIBILITY 0) **except the caller's own role** (legacy `UserRole.FetchRole`). For Admin, that means Business Admin and CRM.

### POST `User/SaveUser`

- **Body:** `{ firstName, lastName?, roleId, userName, password, confirmPassword, countryCode?, contactNo, emailId, address?, notes? }`
- **201** `User Saved.`
  - The new user is active, CREATEDBY is the caller, USER_TYPE is 0, and the head-office and branch codes are empty.
  - The user must change the password at the first sign-in.
- **409** `User Name Already Exists.`
- **422** `Role Is Not Valid.` (roleId is not one of GetRoleOptions)
- **On the server:** every text is trimmed (the password too, as the legacy does) and `emailId` is lower-cased.
- **Validation (400):**

| Field | Rule | Message |
|---|---|---|
| firstName | required, ≤ 50 | `First Name Is Required.` / `First Name Must Be At Most 50 Characters.` |
| lastName | ≤ 50 | `Last Name Must Be At Most 50 Characters.` |
| roleId | > 0 | `Role Is Required.` |
| userName | required, ≤ 50 | `User Name Is Required.` / `User Name Is Too Long.` |
| password | required, ≤ 50, regex `^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,}$` | `Password Is Required.` / `Password Must Be At Most 50 Characters.` / `Password Must Be 8-10 Characters Long With At Least 1 Numeric, 1 Alphabet And 1 Special Character.` |
| confirmPassword | required, equals password | `Confirm Password Is Required.` / `Password Doesn't Match.` |
| countryCode | ≤ 3 (form default "91") | `Country Code Must Be At Most 3 Characters.` |
| contactNo | required, **exactly 10 characters** | `Mobile Number Is Required.` / `Maximum 10 Digits Required.` |
| emailId | required, ≤ 240, legacy list regex `^((\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*)*([,])*)*$` (comma-separated addresses allowed) | `E-Mail Is Required.` / `E-Mail Must Be At Most 240 Characters.` / `Invalid E-Mail.` |
| address | ≤ 250 | `Address Must Be At Most 250 Characters.` |
| notes | ≤ 250 | `Notes Must Be At Most 250 Characters.` |

### PUT `User/UpdateUser`

- **Body:** `{ userId, firstName, lastName?, roleId, countryCode?, contactNo, emailId, address?, notes? }`. There is no user name and no password: the stored user name is kept.
- **Validation:** the same rules as SaveUser for these fields, plus `userId` > 0 (`User Is Not Valid.`).
- **200** `User Saved.`
- **404** `User Not Found.`
- **422** `Role Is Not Valid.`
- **The Admin user (userId 1)** always keeps its stored role. Whatever `roleId` is sent is ignored, so disable the Role field. As in the legacy, CREATEDBY becomes the caller.

### PUT `User/UpdateUserStatus`

- **Body:** `{ userId, isActive }`
- **200** `User Activated.` or `User Deactivated.`
- **404** `User Not Found.`
- **400** `User Is Not Valid.`
- As in the legacy, no user is protected, so even user 1 and the caller can be deactivated.

### PUT `User/ResetUserPassword`

- **Body:** `{ userId }`
- **What it does:**
  - Sets a random 10-character password with PASSWORD_STATUS 0, so the user must change it at the next sign-in.
  - Mails the password with the legacy mail "Password Reset Success for Acme.erp Portal" to the first address of the user's e-mail, with the other addresses in copy.
  - Never returns the password.
- **200** `Password Is Reset Successfully.`
- **503** `Password Is Reset, But The Mail Could Not Be Sent.` The password **was** changed.
- **404** `User Not Found.`
- **400** `User Is Not Valid.`

### DELETE `User/DeleteUser?userId={int}`

- **200** `User Deleted.`
- **422** `Cannot Delete Admin User.` (userId 1)
- **422** `Cannot Delete Active User.` (deactivate first)
- **404** `User Not Found.`
- **400** `User Is Not Valid.`

---

## Role (menu `User.UserRoles`)

### GET `Role/GetRoles`

- **200** `Data Retrieved Successfully.`
- **`resultData`:** an array of `{ roleId, roleName, isLocked }`, ordered by name.
- The list holds the portal roles (ACCESSIBILITY 0), so the Admin role is not listed (legacy).
- `isLocked` is true for "Admin", "Branch Admin" and role 1. Disable Edit and Delete for those roles.

### GET `Role/GetRoleById?roleId={int}`

- **200** `Data Retrieved Successfully.`, with `resultData` `{ roleId, roleName, isLocked }`.
- **404** `Role Not Found.`
- **400** `Role Is Not Valid.`

### POST `Role/SaveRole`

- **Body:** `{ roleName }`. The name is trimmed.
- **201** `Role Saved.`
- **409** `Role Name Already Exists.` (the match ignores case)
- **Validation (400):** `Role Name Is Required.`, `Role Name Must Be At Most 30 Characters.` (≤ 30)

### PUT `Role/UpdateRole`

- **Body:** `{ roleId, roleName }`
- **200** `Role Saved.`
- **404** `Role Not Found.`
- **422** `The Admin And Branch Admin Roles Cannot Be Changed.`
- **409** `Role Name Already Exists.`
- **Validation (400):** the name rules above, plus `Role Is Not Valid.` (roleId > 0)

### DELETE `Role/DeleteRole?roleId={int}`

- **200** `User Role Is Deleted.`
- **404** `Role Not Found.`
- **422** `The Admin And Branch Admin Roles Cannot Be Changed.`
- **409** `Cannot Delete. The Role Is Used By Users Or Rights.` The database foreign keys refuse the delete while users (or legacy `rights_user` rows) use the role. The role's AcMECloud rights (`acme_role_menu`, `acme_role_menu_right`) are deleted with it.

---

## UserRights (menu `User.UserRights`)

### GET `UserRights/GetRightsRoles`

- **200** `Data Retrieved Successfully.`
- **`resultData`:** an array of `{ roleId, roleName }`: the roles of the tree. The portal roles are listed. Admin is not listed, because it holds every right.

### GET `UserRights/GetMenuRights`

Replaces `GetModules` (ADR-016).

- **200** `Data Retrieved Successfully.`
- **`resultData`:** `{ menus: [ { menuId, parentMenuId, menuCode, title, icon, routePath, sortOrder } ], rights: [ { menuRightId, menuId, rightCode, title, sortOrder } ] }`: the active menu entries of the admin portal and the active activities of each page, in order. A **module** is a top-level entry without a `routePath`; a **page** has one (a sub module under a module, or a top-level page such as Home). Build one table, a row per module, page and activity in tree order (S.No, Module, Sub Module, Activity, Access Rights).

### GET `UserRights/GetRightsByRole?roleId={int}`

- **200** `Data Retrieved Successfully.`
- **`resultData`:** `{ menus: [ { menuId, accessLevel } ], menuRightIds: number[] }`: the access level the role holds on each module and page (0 Deny, 1 Read Only, 2 Read/Write; a menu left out is Deny) and the `menuRightId`s of the activities it is allowed.
- **422** `Role Is Not Valid.` (the role is not one of GetRightsRoles)
- **400** `Role Is Not Valid.`

### PUT `UserRights/SaveRightsByRole`

- **Body:** `{ roleId, menus: [ { menuId, accessLevel } ], menuRightIds: number[] }`: every module and page with its level (a menu left out is Deny) and every activity the role is allowed. The save **replaces** the role's levels and activities in one batch (one transaction).
- **200** `User Rights Saved.` The users of the role see the new menu at their next sign-in.
- **422**, the first that applies; nothing is written:
  1. `Role Is Not Valid.`: not one of GetRightsRoles (the Admin role included).
  2. `Invalid Menu.`: a `menuId` that is not an active entry of the admin portal.
  3. `Invalid Access Level.`: Read Only (1) on a module (a module is Deny or Read/Write).
  4. `Invalid Menu Right.`: an id that is not an active activity of the admin portal.
  5. `An Activity Needs Its Page At Read/Write.`: an activity whose page is not at Read/Write in the body, or whose module is Deny.
- **Validation (400):**
  - roleId > 0 (`Role Is Not Valid.`)
  - `menus` present (`Menus Are Required.`), with at most 500 items (`Too Many Menus In One Save.`), no `menuId` twice (`A Menu Is Listed More Than Once.`)
  - each `menuId` > 0 (`Menu Is Not Valid.`); each `accessLevel` 0, 1 or 2 (`Access Level Must Be Deny, Read Only Or Read/Write.`)
  - `menuRightIds` present (`Rights Are Required.`), with at most 500 items (`Too Many Rights In One Save.`), no id twice (`A Menu Right Is Listed More Than Once.`)
  - each id > 0 (`Menu Right Is Not Valid.`)

---

## Profile (signed in and active; no right)

### GET `Profile/GetMyProfile`

- **200** `Data Retrieved Successfully.`
- **`resultData`:** `{ userName, firstName, lastName, address, countryCode, contactNo, emailId, notes, userRole, userStatus }`.
  - `userRole` and `userStatus` are read-only text.
  - A blank `countryCode` is shown as "91" by the legacy page.
- **401** `Unauthorized Access.`

### PUT `Profile/UpdateMyProfile`

- **Body:** `{ firstName, lastName?, address?, countryCode?, contactNo, emailId, notes? }`. The user is always the signed-in user. Texts are trimmed and the e-mail is lower-cased.
- **200** `Profile Is Updated.`
- **401** `Unauthorized Access.`
- **Validation (400), the legacy profile rules (they differ from the user form):**

| Field | Rule | Message |
|---|---|---|
| firstName | required, ≤ 50 | `First Name Is Required.` / `First Name Must Be At Most 50 Characters.` |
| lastName | ≤ 50 | `Last Name Must Be At Most 50 Characters.` |
| countryCode | ≤ 3 | `Country Code Must Be At Most 3 Characters.` |
| contactNo | required, **≤ 10** | `Mobile Number Is Required.` / `Mobile Number Must Be At Most 10 Characters.` |
| emailId | required, ≤ 40, **one** address: `^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$` | `E-Mail Is Required.` / `E-Mail Must Be At Most 40 Characters.` / `Invalid E-Mail.` |
| address, notes | ≤ 250 | `Address Must Be At Most 250 Characters.` / `Notes Must Be At Most 250 Characters.` |

Change Password stays `POST Authentication/ChangePassword` (phase 01).
