# Phase HeadOffice 01: API Contract

The Auth API (port 5205) is reached through the gateway: `https://localhost:5200/auth/api/v1/Authentication/{Action}`. Bodies are JSON in camelCase, and answers use the `ResultArgs` envelope (`statusCode`, `statusMessage`, `resultData`). The admin-portal behaviour of every action is unchanged (phase Admin 01) unless a row says otherwise.

## Authentication

| Action | Who | Body | Head-office behaviour | Answers |
|---|---|---|---|---|
| `POST SignIn` | anonymous | `headOfficeCode`, `userName`, `password` | Any code other than `portal`: resolves the head office (registered, STATUS 2, `DB_NAME`, server account; no fallback), then `User.Authenticate` in its own database (double-encrypted password first, then single-encrypted). A user with a `BRANCH_CODE` is refused | 200 `{ portal: "HeadOffice", code, expiresAt }` "Signed In Successfully."; 401 "Invalid User Name And Password." (unknown or not activated head office, wrong user or password, inactive user, branch user); 503 "Sign-In Is Not Available Yet." (database not configured or not answering) |
| `POST ExchangeSsoCode` | anonymous | `code`, `portal` | The code is single use, lives 120 s and must be presented by the portal it was issued for. For HeadOffice the head office is resolved again | 200 session (below); 401 "Sign-In Code Is Not Valid Or Has Expired. Sign In Again."; 503 as above |
| `POST ChangePassword` | token, portal Admin or HeadOffice | `currentPassword`, `newPassword`, `confirmPassword` | Runs on the token's database: the signed-in head office for HeadOffice. Stores `PASSWORD_STATUS = 1` | 200 "Your Password Has Been Changed Successfully."; 422 "Please Enter Correct Old Password."; 401; 403 (another portal); 503 |
| `POST SwitchRole` | token, portal Admin or HeadOffice | `roleId` | On the token's database; the new token keeps the portal and the head-office code | 200 session; 401; 403; 503 |
| `GET GetMyAccess` | token, portal Admin or HeadOffice | — | Menu and rights from the token's portal and database | 200 `{ menu, allRights, rights }`; 401; 403; 503 |
| `ForgotPassword`, `SendResetCode`, `VerifyResetCode`, `ResetPassword` | anonymous | unchanged | Admin portal only (the head-office forgot password is a later phase, HO-Q9) | unchanged |

### Session (`ExchangeSsoCode`, `SwitchRole`)

```json
{
  "portal": "HeadOffice",
  "token": "<JWT>",
  "expiresAt": "2026-12-02T12:00:00Z",
  "user": { "userId": 1, "organizationCode": "sdbinm", "organizationName": "Salesian Province of Chennai", "email": "...", "firstName": "sdbinm", "lastName": "", "roleId": 1, "roleName": "Admin" },
  "roles": [{ "roleId": 1, "roleName": "Admin" }],
  "menu": [{ "featureId": 1, "parentId": null, "title": "Home", "kind": 1, "routePath": "/", "icon": "House", "sortOrder": 1, "accessRight": 1 }],
  "mustChangePassword": false,
  "allRights": true,
  "rights": []
}
```

**Session fields:**
- `menu`:
  - The PORTAL 1 entries left after the head office's visibility rules (ADR-022).
  - `kind` is 1 for a top-level entry and 2 below it, and `parentId` links the up-to-four levels.
  - For roles other than 1 and 2, entries are filtered by `rights_user` of the head office's database.
- `allRights`: true for the legacy roles 1 (Admin) and 2 (BranchAdmin) of the head office's database.
- `rights`: the allowed legacy `moduleCode` / `activityCode` pairs. Empty when `allRights` is true.
- `mustChangePassword`: always false for a head-office session (HO-Q8, the legacy behaviour).

**Token claims** (ADR-021): `UserId`, `UserName`, `Email`, `FirstName`, `LastName`, `RoleId`, `HeadOfficeCode` (the signed-in head office), `BranchCode`, **`Portal`** (`Admin` or `HeadOffice`), `jti`.

## Portal declarations (ADR-021)

Every action with a token declares its portals. Another portal gets 403 "You Do Not Have Permission To Perform This Action." before any role or database check. A token without a known `Portal` claim gets 401 "Unauthorized Access."; that includes every token issued before this phase.

| Service · controller | Portals |
|---|---|
| Auth · `Authentication` (`ChangePassword`, `SwitchRole`, `GetMyAccess`) | Admin, HeadOffice |
| Auth · `Profile`, `Role`, `User`, `UserRights` | Admin |
| Administration · `Ticket` | Admin |
| Every other service | no action yet; the test `*PortalAccessTests` fails for any action that declares no portal |
