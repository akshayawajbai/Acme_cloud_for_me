# Auth Service - Backend

> **Scope:** How the Auth microservice (AcMECloud.Auth, port 5205, gateway prefix /auth) is built today - projects, namespaces, feature skeleton, registrations, settings, endpoints, tests, how to run it and its open items. Read it before adding or changing anything in the Auth API; update it in the same change.

The notes of **this one service**. How the whole backend works (gateway, shared projects, request flow, `ResultArgs`, JWT, logging, settings) is `.claude/architecture/Platform/backend.md`; the coding rules are `.claude/skills/backend-api-standards/SKILL.md`; the SQL side of this service is `database.md` next to this file; the apps that call it are in `frontend.md`.

## 1. Identity

| Item | Value |
|---|---|
| Service `{S}` | `Auth` (display name "Auth") |
| Port | **5205** (`http://localhost:5205`; `http` and `https` launch profiles on the same number plus IIS Express) |
| Gateway prefix | `/auth` -> `http://localhost:5200/auth/api/v1/{Controller}/{Action}` (the prefix is stripped before forwarding) |
| Swagger document / `SwaggerModuleDoc` | `Auth` and `Profile` (`SwaggerModuleDoc.AuthDoc` = `"Auth,Profile"` in `Program.cs`; `ProfileController` is grouped under `SwaggerModuleDoc.Profile`, the other controllers under `Auth`; `GET http://localhost:5205/swagger/docs.json` returns both) |
| Log name / `LogName` | `Auth` -> `serilogs/Auth_.log` and the audit tables in `AuditLogDB` (see `database.md`) |
| Action names | `ApiActionName.Auth` in `AcMECloud.Unified/ApiActionName.cs` (the 28 actions of section 4, all controllers of the service) |
| Database | `admin_portal` (the existing system's database, used as it is; objects in use: `database.md` section 2); since phase HeadOffice 01 also each **head-office database** (named by `head_office.DB_NAME`, for example `sdbinm`; existing system databases too, used as they are), opened per request for a head-office session only (ADR-020); audit and log in `AcmeCloud_AuditLog` |
| Own file folder | `ApplicationFilePath:Doc_BasePath` = `D:\AcMECloudData\Auth\` in Development (check `appsettings.Development.json`); empty in Pilot, Staging and Live until the real folder is provided |

## 2. Projects and namespaces

```
Source/Backend/src/Services/Auth/
  AcMECloud.Auth.API/             host        namespace AcMECloud.Auth.API
  AcMECloud.Auth.Application/     business    namespace AcMECloud.Auth.Application
  AcMECloud.Auth.Infrastructure/  data layer  namespace AcMECloud.Auth.Infrastructure
Source/Backend/tests/Services/Auth/
  AcMECloud.Auth.API.Tests/            namespace AcMECloud.Auth.API.Tests
  AcMECloud.Auth.Application.Tests/    namespace AcMECloud.Auth.Application.Tests
```

References: API -> Application, `AcMECloud.Core`; Application -> Infrastructure, `AcMECloud.Unified`; Infrastructure -> `AcMECloud.Persistence`. Never a reference to another service's project.

## 3. What exists

The empty skeleton feature `Auth` of the service template was removed on 2026-11-26 (owner request): `AuthController`, `AuthDTOValidator`, `IAuthService`/`AuthService`, `IAuthRepository`/`AuthRepository`, `AuthDTO`, `AuthResult`, `Params.Auth` and `AuthSwaggerOperationDocs.AuthControllerDescription`. Three phases are built, each feature in the usual folders of each layer (`Controllers/{Feature}`, `Validators/{Feature}`, `Contracts` / `Services/{Feature}`, `Interfaces` / `Repositories` / `Models/{Input,Output}/{Feature}`):

- **Phase Admin 01** (`Doc/Migration/Admin/01-SignIn/PHASE.md`): the feature `Authentication` (sign-in, session, forgot and change password), first table below.
- **Phase Admin 02** (`Doc/Migration/Admin/02-Users-Roles-Rights/PHASE.md`, contract `API.md` there): the features `User`, `Role`, `UserRights`, `Profile` and the shared access check `Access`, built in Auth instead of `Administration` because Auth was then the only service that connected to `admin_portal` (ADR-012; since ADR-018 Administration and Masters connect to it too); second table below.
- **Phase HeadOffice 01** (`Doc/Migration/HeadOffice/01-SignIn/PHASE.md`, contract `API.md`, log `LOG.md`; ADR-020, ADR-021, ADR-022): the head-office sign-in, added to the feature `Authentication`; third table below.

Phase Admin 01, feature `Authentication`:

| Part | What it is |
|---|---|
| `AuthenticationController` | the eight actions of section 4; the class carries `[Authorize]`, six actions are `[AllowAnonymous]` on purpose (the caller has no session yet); `ChangePassword`, `SwitchRole` and `GetMyAccess` carry `[PortalAccess(PortalName.Admin, PortalName.HeadOffice)]` (ADR-021) |
| `AuthenticationService` | the sign-in rules (below); the only try/catch; logs with `AuthLogMessages` (a refused sign-in logs the SHA-256 of the user name, never the name or a password) |
| `ISignInUserSource` -> `PortalSignInUserSource` | the portal users of `admin_portal` (ADR-010) through the existing queries of `QueryText.cs` and Dapper, and the session menu and rights from AcMECloud's menu tables (`GetMenuAsync(roleId, allRights)`, `GetRightsAsync`; ADR-016) (`database.md` section 2); never returns a password |
| `ISsoCodeStore` -> `MemorySsoCodeStore` | the one-time SSO codes in process memory: 32 random bytes (64 hex characters), 120 s, single use, bound to the portal |
| `IResetCodeStore` -> `MemoryResetCodeStore` | the forgot-password codes in process memory, keyed by `user_info.USER_ID`: 4 digits, 300 minutes (the legacy session timeout), a new code replaces the earlier one, saved only after the mail was sent; the grant (`ResetCodeGrant`) counts the wrong codes typed for it |
| `ILegacyPasswordCipher` -> `LegacyPasswordCipher` (`AcMECloud.Unified/LegacyPassword`) | the existing system's password encryption (backend-api-standards section 19 "Passwords", ADR-011) |
| `IAccessTokenGenerator` -> `JwtTokenGenerator` (`AcMECloud.Core`) | issues the JWT of a session (`SessionField` claims, `JWTSetting:AccessTokenMinutes`, default 1440; since ADR-021 also `Portal`, `Admin` or `HeadOffice`); since ADR-018 the claims carry the user's `HeadOfficeCode` and `BranchCode` (`user_info.HEAD_OFFICE_CODE`, `BRANCH_CODE`, read by `UserAuthenticate` at sign-in and `UserFetch` at the role switch into `PortalUserResult` and `SignInUserResult`), so other services take them from the session |
| `AuthenticationLimits`, `ResetCodeChannels`, `SsoPortals` (`Application/Constants/AuthenticationLimits.cs`) | field limits and fixed values shared by the validators and the service (column sizes from `Infrastructure/Constants/SsoColumnLengths.cs`; `ResetCodeMaxAttempts` 5, `AdminRoleId` 1, `BranchAdminRoleId` 2; `SsoPortals` refers to the shared `Constant.PortalName`); the frontend validators mirror them |
| Mail | `MailContents.LegacyConfirmationCode` / `LegacyConfirmationCodeSubject` (`AcMECloud.Unified/MailService`): the legacy forgot-password mail, text unchanged |

Rules the service applies (the legacy behaviour, kept on the owner's instruction):

- **Sign-in** (legacy `Account/portal/Default.aspx`): the head-office code is lower-cased; `portal` signs in to the admin portal (the users of `admin_portal`); any other code takes the head-office path (phase HeadOffice 01, below). An unknown code, a wrong password, an unknown or inactive user answers 401 "Invalid User Name And Password.". The password is encrypted and the **double-encrypted value is tried first, then the single-encrypted one** (legacy `UserSystem.AuthenticateUser`), with `STATUS = 1`. The answer is the portal (`Admin`) and a one-time code.
- **Session** (`ExchangeSsoCode`, `SwitchRole`): token, expiry, user, the single role of `user_info`, `menu` (from `acme_menu` and `acme_role_menu`, ADR-016, one query: the Admin role sees every active entry, another role the pages at effective access level 1 or 2 and the modules at level 2 that hold one; `accessRight` 1 at level 2 and for a module, 2 at level 1, Read Only), `mustChangePassword` (`PASSWORD_STATUS = 0`), `allRights` (legacy role 1, Admin, bypasses every right) and `rights` (`{moduleCode, activityCode}`: `{MENU_CODE, 'View'}` for every visible page, plus `{MENU_CODE, RIGHT_CODE}` for every allowed activity of a page at level 2, for example `{User.Users, Add}`). `SwitchRole` re-reads the user and role from the database, never from the token.
- **Forgot password** (legacy `ForgotPassword.aspx`, four steps): an unknown user name is told (422, legacy); SMS answers 503 until an SMS gateway is configured; e-mail sends the legacy text to `user_info.EMAIL_ID`; `VerifyResetCode` marks the code verified; `ResetPassword` checks it again (verified, equal, not expired) and sets the password by the `USER_ID` of the user name. Each wrong code typed in `VerifyResetCode` or `ResetPassword` is counted; at `AuthenticationLimits.ResetCodeMaxAttempts` (5) the code is cleared and the answer is 422 `AuthMessages.ResetCodeAttemptsExceeded` "Too Many Wrong Confirmation Codes. Send A New Code." (owner decision, not legacy; ADR-012).
- **Change password** (legacy `ChangePassword.aspx`, also the forced change while `mustChangePassword`): the user is `UserContextData`, never a request value, and must still be active in the database of the token's portal (`admin_portal`, or the signed-in head office's database); the current password is checked, the new one is stored single-encrypted with `PASSWORD_STATUS = 1`. Passwords follow the legacy pattern `AuthenticationLimits.PasswordPattern` (8 or more characters, a letter, a digit, one of `$@!%^()*#?&`), at most 100 characters.

Phase HeadOffice 01, the head-office path of `Authentication` (contract `Doc/Migration/HeadOffice/01-SignIn/API.md`; queries: `database.md` section 2):

| Part | What it is |
|---|---|
| `IHeadOfficeSignInSourceFactory` -> `HeadOfficeSignInSourceFactory` (`Repositories/Authentication`) | resolves a head-office code on `admin_portal` (`HeadOfficeFetchByCode`, `HeadOfficeFetchDatabase`) to a `HeadOfficeSourceResult` whose `HeadOfficeSourceState` is `NotFound`, `NotActivated` (`STATUS` not `HeadOfficeStatus.Activated` 2; the owner's improvement on the legacy, HO-Q2), `NotAvailable` (the shared `IHeadOfficeDapperHandlerFactory` gives no handler) or `Ready` with the source below; never a fallback to `admin_portal` |
| `HeadOfficeSignInUserSource` (an `ISignInUserSource` built per request, not registered) | the existing user queries on the head office's own database (sign-in, re-read, Change Password); the PORTAL 1 menu (`HeadOfficeMenuFetch` on `admin_portal`, ADR-022), filtered for roles other than 1 and 2 by the legacy `rights_user` of the head office's database (`RightsFetchUserRightsForMenu` with `AcmeMenuCodes.HeadOfficeAccessibility` 1, the legacy task fallback included); the legacy rights as `{moduleCode, activityCode}` |
| Shared | `IHeadOfficeDapperHandlerFactory` -> `HeadOfficeDapperHandlerFactory` and `HeadOfficeDatabaseSetting` (`../Platform/backend.md` section 2.5) |
| Models and constants | `HeadOfficeResult`, `HeadOfficeDatabaseResult`, `HeadOfficeMenuRowResult`, `LegacyRightResult`, `HeadOfficeSourceResult`, `HeadOfficeSourceState` (`Models/Output/Authentication`); `HeadOfficeStatus` and the head-office members of `AcmeMenuCodes` (`Infrastructure/Constants`); `SessionResult.Portal`, `SessionUserResult.OrganizationCode`. `ISignInUserSource.HeadOfficeExistsAsync` is removed |

Rules of the head-office path (`AuthenticationService`; the legacy behaviour except where the phase marks a difference):

- **Sign-in:** a code other than `portal` is resolved; `NotFound` and `NotActivated` answer 401 "Invalid User Name And Password.", `NotAvailable` (or a `DbException` on the head-office database) 503 "Sign-In Is Not Available Yet.". Then `UserAuthenticate` on the head office's database (double-encrypted, then single-encrypted password, `STATUS` 1). A user with a `BRANCH_CODE` is refused with the same 401 (HO-Q12, HO-Q12a). The answer is portal `HeadOffice` and a one-time code that holds the head-office code.
- **Session** (`ExchangeSsoCode` for portal `HeadOffice`, `SwitchRole`): the head office is resolved again; the token carries `Portal` `HeadOffice` and `HeadOfficeCode` = the resolved code (never `user_info.HEAD_OFFICE_CODE`); the answer carries `portal`, `organizationCode`, `organizationName` (`HEAD_OFFICE_NAME`), `allRights` for the legacy roles 1 and 2, the PORTAL 1 menu and the legacy rights, and `mustChangePassword` always false (HO-Q8, legacy).
- **Token actions** (`ChangePassword`, `SwitchRole`, `GetMyAccess`): the user source is chosen by the token's `Portal` (`admin_portal` for `Admin`, the token's head office for `HeadOffice`; another or no portal is refused); a head office deactivated after sign-in no longer serves its sessions. Change Password stores `PASSWORD_STATUS = 1` in the head office's database. No forgot password for head-office users (HO-Q9, a later phase).

Phase Admin 02, features `Access`, `User`, `Role`, `UserRights`, `Profile` (endpoints: section 4.2; queries: `database.md` section 2):

| Part | What it is |
|---|---|
| `IAccessRightService` -> `AccessRightService` (`Services/Access`), `IAccessRightRepository` -> `AccessRightRepository` | the server-side access check every phase 02 service calls first, as the legacy `MasterBase.CheckUserRights` does for a portal user. A token of another portal than `Admin` answers **403** before any database call (ADR-021: the ids of a head-office session belong to its own database). `CheckSignedInAsync`: the caller (`UserContextData.UserId`) is read afresh from `user_info` (query `UserFetch`); no token, an unknown user or a `STATUS` other than 1 answers **401**. `CheckRightAsync(menuCode, rightCode)`: then the role read afresh (never the token's) passes when it is the Admin role (`AuthenticationLimits.AdminRoleId` 1, which bypasses every right), else only when the role holds that right on that page (query `MenuRightCheckByRole`, ADR-016): `View` needs the page's effective access level 1 or 2 (`acme_role_menu`, Deny when its module is Deny); any other right code needs level 2 and an `acme_role_menu_right` row for that activity; otherwise **403** `ErrorMessages.Forbidden`. Refusals are logged with `UserManagementLogMessages` |
| Rights per action (`RightsCodes` in `Application/Constants/UserManagementLimits.cs`; `Infrastructure/Constants/AcmeMenuCodes.cs`) | each action checks its own right (menu code / right code); `Profile` needs only `CheckSignedInAsync`. The table is below |
| `IUserService` -> `UserService`, `IUserRepository` -> `UserRepository` | the legacy `UserView.aspx` / `UserAdd.aspx`: list (only the users whose `CREATEDBY` is the caller, ordered by user name; not paged), read, user-name check, role options (portal roles except the caller's own), add (texts trimmed, the password too; e-mail lower-cased; role must be one of the caller's options; active, `USER_TYPE` 0, `PASSWORD_STATUS` 0 so the password is changed at the first sign-in), update (the Admin user `UserLimits.AdminUserId` 1 keeps its stored role; `CREATEDBY` becomes the caller, as the legacy query writes), activate / deactivate (no user protected, as the legacy), reset password, delete (not user 1, not an active user) |
| Reset password (`ResetUserPassword`) | a random 10-character password from `LegacyRandomPassword.Generate()` (`AcMECloud.Unified/LegacyPassword/LegacyRandomPassword.cs`, the legacy alphabet), stored encrypted with `PASSWORD_STATUS = 0` by `UserResetPassword`, mailed with `MailContents.LegacyPasswordReset` / `LegacyPasswordResetSubject` to the first address of `EMAIL_ID` with the others in copy (`ConversionHelper.FirstListValue` / `RemainingListValues`, `ConversionHelper.Text.cs`); never returned. Mail not sent: 503, but the password **was** changed |
| `IRoleService` -> `RoleService`, `IRoleRepository` -> `RoleRepository` | the legacy `RoleView.aspx` / `RoleAdd.aspx`: the portal roles (`ACCESSIBILITY` 0), `isLocked` for "Admin", "Branch Admin" (`RoleLimits.LockedRoleNames`) and role 1 (no edit, no delete: 422); a name already used (case-insensitive; also the unique key `Index_Unique_UserRole`) answers 409; a role still used by `user_info` or `rights_user` is refused by the database foreign keys (MySQL 1451) and answered 409; the role's `acme_role_menu_right` rows are deleted with it (cascade) |
| `IUserRightsService` -> `UserRightsService`, `IUserRightsRepository` -> `UserRightsRepository` | the User Rights page on AcMECloud's menu tables (ADR-016): the roles of the tree (portal roles, legacy `Rights.FetchRoleType`; Admin not listed), the menu tree with its activities (`MenuRightsResult` `{menus, rights}`), the role's access levels and allowed activities (`RoleRightsResult` `{menus: [{menuId, accessLevel}], menuRightIds}`); save checks, in this order and before anything is written, the role (422 "Role Is Not Valid."), every menu an active entry of the admin portal (422 "Invalid Menu."), no Read Only on a module (422 "Invalid Access Level."), every activity an active one (422 "Invalid Menu Right.") and every activity's page at Read/Write under a module that is not Deny (422 "An Activity Needs Its Page At Read/Write."), then **replaces** the role's levels and activities in one batch (`RoleMenuRightReplace`, one transaction) |
| `IProfileService` -> `ProfileService` | the legacy `UserProfile.aspx`: read and update the caller's own profile (`UserFetch`, `UserProfile`); signed in and active only, no right |
| `UserManagementMessages`, `UserManagementLogMessages` (`Application/Constants/UserManagementMessageCatalog.cs`) | the messages and log templates of the four features (the texts are also listed in the phase's `API.md`) |
| `UserLimits`, `RoleLimits`, `UserRightsLimits`, `RightsCodes` (`Application/Constants/UserManagementLimits.cs`) | field limits and the legacy patterns of the user form and of the profile (they differ), `MaxRightsPerSave` 500 (a bound, not legacy), the menu and right codes; the `admin` validators mirror them |
| `Infrastructure/Constants/UserListColumns.cs` | the column aliases of the legacy user list (`'Contact No'`, `USER_ID` holding "id,status", ...), read by name in `UserRepository` |

`AddDIServicesSetup(services, configuration)` registers: `AcMECloudSsoDbContext` (EF Core, `ConnString`), `IDapperHandler`, `ISignInUserSource`, `HeadOfficeDatabaseSetting` (section `HeadOfficeDatabase`), `IHeadOfficeDapperHandlerFactory`, `IHeadOfficeSignInSourceFactory`, `IAccessRightRepository`, `IUserRepository`, `IRoleRepository`, `IUserRightsRepository`, `LegacyPasswordSetting` (section `LegacyPassword`) and `ILegacyPasswordCipher`, the memory cache, `TimeProvider.System`, `ISsoCodeStore`, `IResetCodeStore`, `IAccessTokenGenerator`, `IAuthenticationService`, `IAccessRightService`, `IUserService`, `IRoleService`, `IUserRightsService`, `IProfileService`, the FluentValidation validators of the assembly, the mail service (`SMTPMailConfig`) and the file handler (`ApplicationFilePath`). It takes no host environment: the Auth service has no development-only sign-in. Check the real files when this matters: the code wins.

## 4. Endpoints

28 actions under `/auth/api/v1/{Controller}/{Action}`, action constants `ApiActionName.Auth.*`: 8 of `AuthenticationController` (phase Admin 01; phase HeadOffice 01 added the head-office path, no action) and 20 of `UserController`, `RoleController`, `UserRightsController`, `ProfileController` (phase Admin 02). No stored procedure and no `ActionId`: the queries used (existing ones and AcMECloud's menu queries) are in `database.md` section 2. Tests per feature: `API.Tests/Controllers/{Feature}/{Feature}ControllerTests.cs`, `API.Tests/Validators/{Feature}/{Validator}Tests.cs`, `Application.Tests/Services/{Feature}/{Feature}ServiceTests.cs`.

### 4.1 `Authentication` (phase Admin 01)

All `POST`.

| Action | Access | Request (validator) | Response | Outcomes |
|---|---|---|---|---|
| `SignIn` | anonymous | `SignInDTO` `{headOfficeCode, userName, password}` (`SignInDTOValidator`) | `SsoSignInResult` (portal `Admin` or `HeadOffice`, one-time code, expiry) | 200; 401 invalid credentials, unknown or not activated head office, a branch user at a head-office code; 503 the head office's database not configured or not answering |
| `ExchangeSsoCode` | anonymous | `ExchangeSsoCodeDTO` `{code, portal}` (`ExchangeSsoCodeDTOValidator`) | `SessionResult` (portal, token, expiresAt, user with `organizationCode` / `organizationName`, roles, menu, mustChangePassword, allRights, rights) | 200; 401 code invalid, used, expired or for another portal; 503 (head office) |
| `ForgotPassword` | anonymous | `AccountUserNameDTO` `{userName}` (`AccountUserNameDTOValidator`) | message only | 200; 422 no active user with that name |
| `SendResetCode` | anonymous | `SendResetCodeDTO` `{userName, channel}` with channel `Sms` or `Email` (`SendResetCodeDTOValidator`) | message only | 200 sent; 422 unknown user; 503 SMS not available or mail not sent |
| `VerifyResetCode` | anonymous | `VerifyResetCodeDTO` `{userName, code}` (4 digits; `VerifyResetCodeDTOValidator`) | message only | 200; 422 wrong or expired code, or the fifth wrong code (code cleared) |
| `ResetPassword` | anonymous | `ResetPasswordDTO` `{userName, code, newPassword, confirmPassword}` (`ResetPasswordDTOValidator`) | message only | 200; 422 code not verified, wrong or expired, or the fifth wrong code (code cleared) |
| `ChangePassword` | bearer token, portal Admin or HeadOffice | `ChangePasswordDTO` `{currentPassword, newPassword, confirmPassword}` (`ChangePasswordDTOValidator`) | message only | 200; 401 not signed in or inactive; 403 another portal; 422 current password wrong; 503 (head office) |
| `SwitchRole` | bearer token, portal Admin or HeadOffice | `SwitchRoleDTO` `{roleId}` (`SwitchRoleDTOValidator`) | `SessionResult` | 200; 401 no valid token or unknown user; 403 role not assigned or another portal; 503 (head office) |
| `GetMyAccess` (GET) | bearer token, portal Admin or HeadOffice | none | `SessionAccessResult` `{menu, allRights, rights}` of the session's role, read again from the token's database (`admin_portal` or the head office's; the user must still exist, be active and hold the role) | 403 another portal; 503 (head office); 401 when the user is gone, inactive or no longer holds the role. The portals call it on load, every 2 minutes and on return to the tab (`useAccessRefresh`), so a change on User Rights applies without a new sign-in (2026-11-27) |

Every outcome also has 400 (invalid body, from the validator) and 500 (logged exception). The messages are in `AuthMessageCatalog.cs`.

### 4.2 `User`, `Role`, `UserRights`, `Profile` (phase Admin 02)

Every action needs a bearer token (class `[Authorize]`, none anonymous) of the admin portal (class `[PortalAccess(PortalName.Admin)]`, ADR-021: a head-office token gets 403 before any check); GET and DELETE take query parameters, POST and PUT a body. Every action can also answer 400 (validator), 401 (no token, or the user unknown or inactive, read afresh), 403 (the role lacks the action's right; never `Profile`) and 500. The request and answer fields, the validation rules and every message are the phase contract `Doc/Migration/Admin/02-Users-Roles-Rights/API.md`; this table does not repeat them.

The right each action checks (`AccessRightService.CheckRightAsync(menuCode, rightCode)`, ADR-016; the Admin role bypasses every check). View is the page's access level (Read Only or Read/Write); every other column is an activity, held only on a page at Read/Write:

| Menu code | View | Add | Edit | Status | ResetPassword | Delete | Save |
|---|---|---|---|---|---|---|---|
| `User.Users` | `GetUsers`, `GetUserById`, `CheckUserName`, `GetRoleOptions` | `SaveUser` | `UpdateUser` | `UpdateUserStatus` | `ResetUserPassword` | `DeleteUser` | |
| `User.UserRoles` | `GetRoles`, `GetRoleById` | `SaveRole` | `UpdateRole` | | | `DeleteRole` | |
| `User.UserRights` | `GetRightsRoles`, `GetMenuRights`, `GetRightsByRole` | | | | | | `SaveRightsByRole` |

| Controller (menu code) | Action | Verb | Request (validator) | Outcomes besides the common ones |
|---|---|---|---|---|
| `User` (`User.Users`) | `GetUsers` | GET | none | 200 (`UserListResult[]`, not paged) |
| | `GetUserById` | GET | `UserIdDTO` (`UserIdDTOValidator`) | 200 (`UserDetailResult`); 404 |
| | `CheckUserName` | GET | `AccountUserNameDTO` (`AccountUserNameDTOValidator`) | 200 available; 409 exists |
| | `GetRoleOptions` | GET | none | 200 (`RoleResult[]`) |
| | `SaveUser` | POST | `UserAddDTO` (`UserAddDTOValidator`; shared rules `UserBaseDTOValidator`) | 201; 409 name exists; 422 role not valid |
| | `UpdateUser` | PUT | `UserUpdateDTO` (`UserUpdateDTOValidator`) | 200; 404; 422 role not valid |
| | `UpdateUserStatus` | PUT | `UserStatusDTO` (`UserStatusDTOValidator`) | 200 activated or deactivated; 404 |
| | `ResetUserPassword` | PUT | `UserIdDTO` | 200; 404; 503 password reset but mail not sent |
| | `DeleteUser` | DELETE | `UserIdDTO` | 200; 404; 422 Admin user or active user |
| `Role` (`User.UserRoles`) | `GetRoles` | GET | none | 200 (`RoleListResult[]` with `isLocked`) |
| | `GetRoleById` | GET | `RoleIdDTO` (`RoleIdDTOValidator`) | 200; 404 |
| | `SaveRole` | POST | `RoleDTO` (`RoleDTOValidator`) | 201; 409 name exists |
| | `UpdateRole` | PUT | `RoleUpdateDTO` (`RoleUpdateDTOValidator`) | 200; 404; 422 locked; 409 name exists |
| | `DeleteRole` | DELETE | `RoleIdDTO` | 200; 404; 422 locked; 409 in use |
| `UserRights` (`User.UserRights`) | `GetRightsRoles` | GET | none | 200 (`RoleResult[]`) |
| | `GetMenuRights` | GET | none | 200 (`MenuRightsResult` `{menus: MenuNodeResult[], rights: MenuRightResult[]}`) |
| | `GetRightsByRole` | GET | `RoleIdDTO` | 200 (`RoleRightsResult` `{menus: RoleMenuAccessResult[] {menuId, accessLevel}, menuRightIds}`; a menu left out is Deny); 422 "Role Is Not Valid." |
| | `SaveRightsByRole` | PUT | `RoleRightsDTO` `{roleId, menus: RoleMenuAccessDTO[] {menuId, accessLevel}, menuRightIds}` (`RoleRightsDTOValidator`) | 200 "User Rights Saved." (the role's levels and activities replaced in one transaction); 422, first that applies: "Role Is Not Valid.", "Invalid Menu.", "Invalid Access Level.", "Invalid Menu Right.", "An Activity Needs Its Page At Read/Write." (nothing written) |
| `Profile` (signed in only) | `GetMyProfile` | GET | none | 200 (`ProfileResult`) |
| | `UpdateMyProfile` | PUT | `ProfileDTO` (`ProfileDTOValidator`) | 200 |

The messages are in `UserManagementMessageCatalog.cs` (the 401 and 403 texts are the shared `ErrorMessages`).

## 5. Settings

`appsettings.json` (`Environment`, `Logging`, `AllowedHosts`; never published) and `appsettings.{Development,Pilot,Staging,Live}.json` (`ConnectionStrings` `ConnString` and `AuditLogDB`, `JWTSetting`, `SMTPMailConfig`, `ApplicationFilePath`, and, in Auth only, **`LegacyPassword`** `Salt` and `InitVector`). The JWT section is the same in every service: copy it from another service, never invent a key. **Development (ADR-013, an exception to the no-secrets rule):** `appsettings.Development.json` of this API holds the real local values of `ConnectionStrings:ConnString` (`admin_portal`), `ConnectionStrings:AuditLogDB` and `LegacyPassword:Salt` / `InitVector`, so the owner can run and sign in without extra setup; the file therefore holds a database password and the key that decrypts every `user_info` password, and must not be pushed to a shared remote. Only the `SMTPMailConfig` credentials stay `<set-locally>` there. Pilot, Staging and Live hold `<set-from-environment>` placeholders for the connection strings, the JWT key and the `LegacyPassword` values, supplied from the environment (`ConnectionStrings__ConnString`, `LegacyPassword__Salt`, `LegacyPassword__InitVector`, ...); without the `LegacyPassword` values the sign-in fails with `ExceptionMessages.LegacyPasswordSettingMissing`. Since phase HeadOffice 01 the project has a `<UserSecretsId>` (ADR-020) and the four files hold a **`HeadOfficeDatabase`** section (`Server`, `Port`, `User`, `Password`, `SslMode`) with placeholders only (`<set-locally>` in Development, `<set-from-environment>` in Pilot, Staging and Live); the real values come from user secrets in Development (`Doc/Migration/HeadOffice/01-SignIn/PHASE.md` section 7) and from `HeadOfficeDatabase__*` elsewhere: a dedicated least-privilege account, never `root` (HO-Q18). The section holds no database name (that is `head_office.DB_NAME`). A placeholder counts as not configured and `SslMode` `None` is refused, so the head-office sign-in answers 503 until real values are set. `ServiceExtensionTests.CommittedSettings_HoldOnlyLegacyPasswordPlaceholders` checks the placeholders in Pilot, Staging and Live only. The forgot-password mail needs `SMTPMailConfig` filled and `SendMailFlag` `"1"`. No `Cors` section: CORS is on the gateway only (ADR-014). Details: `.claude/architecture/Platform/backend.md` section 2.8.

## 6. Tests

`API.Tests` (191 tests): the Swagger-docs check `Controllers/AuthApiSwaggerDocsTests.cs` (every controller), the portal-declaration check `Controllers/AuthApiPortalAccessTests.cs` (every action anonymous or portal-declared, ADR-021), one controller test class per feature in `Controllers/{Authentication,User,Role,UserRights,Profile}/`, one test class per validator in `Validators/{Feature}/`, and `ServiceExtensionTests.cs` (the registrations); fake services in `Support/`. `Application.Tests` (211 tests, including the head office and branch codes written into the token on the code exchange and the role switch, and the head-office cases of phase HeadOffice 01, listed in its `LOG.md` section 1): one service test class per feature in `Services/{Authentication,Access,User,Role,UserRights,Profile}/`, with the fakes of `Support/` (sign-in source, `FakeHeadOfficeSignInSourceFactory`, `DbFailingSignInUserSource`, repositories, password cipher, mail service, token generator, time provider, and `MySqlExceptions` for the key errors). The shared helpers are tested in `tests/Shared/AcMECloud.Unified.Tests` (`LegacyPassword/`, `MailService/`, `ConversionHelperTextTests.cs`). A new controller, action, service or validator gets its tests in the same change (`API.Tests/Controllers/{Feature}`, `API.Tests/Validators/{Feature}`, `Application.Tests/Services/{Feature}`).

## 7. Run

```powershell
# from Source/Backend
dotnet run --project src/Services/Auth/AcMECloud.Auth.API --launch-profile http   # http://localhost:5205 (start page: /swagger or /scalar)
dotnet run --project src/Gateway/AcMECloud.Gateway --launch-profile http      # then http://localhost:5200/auth/swagger/docs.json
```

## 8. Open items

- **Settled (phase Admin 01):** the portal sign-in, the token issue (`JwtTokenGenerator`), the SSO one-time-code exchange (`ExchangeSsoCode`; codes in process memory, `MemorySsoCodeStore`), forgot password by e-mail, change password and the password scheme (ADR-011, backend-api-standards section 19 "Passwords"). The development-only demo sign-in of the skeleton is removed.
- **One Auth instance only:** the SSO codes and the forgot-password codes live in process memory, so a restart forgets them and a second Auth instance would not see them. Running Auth on several instances reopens where they live (no table may be created in `admin_portal`; `../Platform/backend.md` section 7 item 1).
- **SMS** reset codes answer 503 until an SMS gateway is configured (to be supplied by the owner).
- **Built (phase HeadOffice 01, ADR-020 to ADR-022):** the head-office sign-in, session, menu and Change Password (section 3); `sso-login` signs head-office users in (`frontend.md`). **Waiting for the owner:** `Source/Database/admin_portal/002-acme-menu-head-office.sql` (the PORTAL 1 menu, `acme_menu_visibility` and the `LEGACY_*` columns that `HeadOfficeMenuFetch` reads) is written but **not run**: each operation waits for the owner's confirmation (D-HO01.4), and so do the dedicated head-office account and its user secrets; until then the head-office sign-in cannot work live and the live acceptance checks are not run (`Doc/Migration/HeadOffice/01-SignIn/LOG.md` section 5). The branch-office sign-in (PORTAL 2) and the head-office forgot password (HO-Q9) are later phases.
- **Settled (D-HO01.5, 2026-12-01):** every refused head-office sign-in (unknown, not activated, database not configured or not answering, wrong user or password, branch user) answers the one 401 "Invalid User Name And Password."; the reason is only in the log, so an anonymous caller cannot tell an active head office. The signed-in session calls keep 503 when the head office's database does not answer.
- **Open (HO-Q16, ADR-021):** logout is client-side only, for both portals; server-side token revocation and a shorter token life are future work.
- **Settled (2026-12-01):** `HeadOfficeDatabase:SslMode` is `Required` in the user secrets (the local server offers TLSv1.3); `PHASE.md` section 7 is corrected (it said `Disabled`, which the factory refuses as `None`).
- **Settled (ADR-012):** the `admin` portal calls `SignIn` and `ExchangeSsoCode` from its own Login page; wrong confirmation codes are limited (the code is cleared after `AuthenticationLimits.ResetCodeMaxAttempts`, 5 wrong tries; owner decision, not legacy); users, roles and rights are managed in this service, not in `Administration`.
- **Not built:** refresh token or revocation, account lockout, rate limiting of the anonymous actions (`SignIn` included, which now also opens head-office databases). `PasswordResetSetting` (`AcMECloud.Unified/PasswordReset`) is unused.
- **Settled (ADR-016): the menu and the rights.** The session `menu` and `rights` come from AcMECloud's menu tables in `admin_portal`, every action checks its own right (section 4.2), and the User Rights page edits them as an access level per module and page (Deny, Read Only, Read/Write) plus the allowed activities; a save replaces a role's rights in one transaction. The rights of the user pages were not rows of `rights_activities` (DATABASE-CHECK finding 5), which no longer matters: `rights_activities` and `rights_user` of `admin_portal` are not used (a head-office session reads those of its own head-office database, ADR-022). A later guarded feature of this service adds its menu entry and activities to `Source/Database/admin_portal/001-acme-menu.sql` and checks them the same way (backend-api-standards 0.21). The live check is in the phase log (`Doc/Migration/Admin/02-Users-Roles-Rights/LOG.md`).
- **ADR-022 (amends ADR-016):** the Head Office menu is `PORTAL` 1 of `acme_menu`, seeded by `002-acme-menu-head-office.sql` (run on the development `admin_portal` on 2026-12-01; the DBA runs it on each other environment); head-office rights come from `rights_user` of each head-office database, and `acme_role_menu(_right)` stay PORTAL 0 only. **Open:** the Branch Office portal (`PORTAL` 2) has no seeded menu yet.
- **Reported to the owner (phase Admin 02):** the user list does not page (legacy query; the `admin` page pages on the client until the owner decides); any user, the Admin user and the caller included, can be deactivated (legacy). The database side of these items is in `database.md` section 5.

## 9. Keep this note current

Change it in the same change as the code: a new or changed endpoint (section 4), registration, setting, port, route, dependency, test, or an open item that is settled or new. **Also update the Platform note**: `../Platform/service-index.md` (endpoint count, tests) for an endpoint or test, `../Platform/backend.md` sections 0, 1.2 and 1.4 for a port or route, sections 1.2 and 2.8 for a setting or registration, and `Doc/README.md`, `Doc/Backend/README.md` and the port tables when a port or prefix changes (the full table is "Updating together" in `../README.md`). If the code and this note disagree, the code wins: fix the note.
