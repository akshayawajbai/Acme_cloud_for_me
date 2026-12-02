# Phase Admin 01: Admin Sign-In

- **Status:** Built, awaiting the owner's acceptance (2026-11-26; log in `LOG.md`)
- **Owner:** the owner
- **Owner instruction (2026-11-26):** follow the legacy behaviour exactly; no change unless the owner asks for it. Decisions settled: the user and sign-in database is `admin_portal` (ADR-010); passwords are checked with the legacy encryption (D4: legacy scheme kept).

## 1. Source (legacy)

| Legacy project | Page / screen / module | Path in the legacy source | Notes |
|---|---|---|---|
| AcMeERP | Portal sign-in (POST of `hocode`, `username`, `password` from the external login page) | `AcMeERP/Account/portal/Default.aspx(.cs)` | `hocode` is lower-cased; `portal` means the admin portal. Only this case is in scope |
| AcMeERP | Session, tier and menu selection, rights check | `AcMeERP/Base/UIBase.cs` (`SetMenuProvider`, `CheckUserRights`), `MasterPage/HomeLoginMaster.Master.cs` (`LoadUserRights`, `ValidateAndConstructMenu`) | Role 1 (Admin) bypasses every right |
| AcMeERP | Forced password change, change password | `AcMeERP/Module/User/ChangePassword.aspx(.cs)` | Forced when `PASSWORD_STATUS = 0` |
| AcMeERP | Forgot password | `AcMeERP/Module/User/ForgotPassword.aspx(.cs)` | User name → SMS or Email → 4-digit code → new password |
| AcMeERP | Logout | `MasterPage/HomeLoginMaster.Master` (`hlkLogout`) | Clears the session |
| Bosco.Utility | `CommonMember.EncryptValue` (`SimpleEncrypt.dll`), `MessageCatalog` | `Bosco.Utility/CommonMember.cs`, `Bosco.Utility/MessageCatalog.cs` | `SimpleEncrypt` = AES-256-CBC, PKCS7, Base64; key and IV read from the DLL on 2026-11-26 and verified equal on 7 inputs. **Key and IV live in user secrets / environment only** |
| Bosco.SQL | `User.Authenticate`, `User.FetchUserId`, `User.ResetPasswordByUserName`, `User.CheckOldPassword`, `User.ResetPassword`, `Rights.FetchUserRightsForMenu`, `HeadOffice.FetchByCode` | `Bosco.SQL/UserManagement/UserSQL.cs`, `RightsSQL.cs`, `Bosco.SQL/OfficeSQL/HeadOfficeSQL.cs` | No stored procedures |

## 2. Target

| Service | Frontend app | Module / pages |
|---|---|---|
| `Auth` (`/auth`, controller `Authentication`) | `sso-login` | `authentication`: Login (Head Office Code, User Name, Password), Forgot Password (four steps) |
| `Auth` | `admin` | `sso` (callback, exists), forced Change Password page, session with rights, Logout |

## 3. Existing database objects (used as they are, never changed)

All in `admin_portal`.

| Kind | Exact name | Parameters / columns used | Used by |
|---|---|---|---|
| table | `user_info` | USER_ID, USER_NAME, FIRSTNAME, LASTNAME, PASSWORD, EMAIL_ID, CONTACT_NO, ROLE_ID, STATUS, PASSWORD_STATUS, USER_TYPE, HEAD_OFFICE_CODE, BRANCH_CODE | sign-in, forgot / change password |
| table | `user_role` | USERROLE_ID, USERROLE | sign-in |
| table | `branch_office` | BRANCH_OFFICE_CODE, BRANCH_OFFICE_NAME (join of `User.Authenticate`) | sign-in |
| table | `rights_activities`, `rights_user` | MODULE_CODE, ACTIVITY_CODE, TYPE, ACCESSIBILITY / ROLE_ID, ALLOW | session rights |
| table | `head_office` | HEAD_OFFICE_CODE (`HeadOffice.FetchByCode`) | sign-in with a head-office code other than `portal` |
| query | `User.Authenticate` | copied unchanged except: the column `... AS DATABASE_NAME` (a hard-coded connection string with credentials) is **not** copied; `?NAME` becomes `@NAME` | sign-in |
| query | `User.FetchUserId`, `User.ResetPasswordByUserName`, `User.CheckOldPassword`, `User.ResetPassword` | unchanged (`@` parameters) | forgot / change password |
| query | `Rights.FetchUserRightsForMenu` | unchanged; the legacy SQLParser keeps the optional `{ ,?ACCESSIBILITY) }` block whenever the parameter is passed, and RightSystem always passes it (0 for a portal user), so the copied text keeps the block: `IN(0, @ACCESSIBILITY)` with 0 | session rights |
| query | `HeadOffice.FetchByCode` | unchanged | sign-in |

## 4. Endpoints and pages to build (legacy behaviour)

All under `POST /auth/api/v1/Authentication/{Action}` (JSON bodies, camelCase). Anonymous unless marked.

| Action | Body | Behaviour (legacy) | Answer |
|---|---|---|---|
| `SignIn` | `headOfficeCode`, `userName`, `password` | Head-office code lower-cased. `portal` → `User.Authenticate` with `STATUS = 1`, password encrypted with the legacy scheme; as the legacy, the double-encrypted value is tried first, then the single-encrypted one. Another code found in `head_office` → that head office's portal is a later project. Unknown code, unknown user or wrong password → legacy message 3 | 200 `{ portal: "Admin", code, expiresAt }`, "Signed In Successfully."; 401 "Invalid User Name And Password."; 503 "Sign-In Is Not Available Yet." for a real head-office code |
| `ExchangeSsoCode` | `code`, `portal` | Existing one-time code exchange (single use, 120 seconds) | 200 session: `token`, `expiresAt`, `user`, `roles`, `menu` (empty: the admin app keeps its static menu, as the legacy sitemap), **`mustChangePassword`** (`PASSWORD_STATUS = 0`), **`allRights`** (role 1 Admin), **`rights`** (`[{ moduleCode, activityCode }]` with ALLOW = 1 from `Rights.FetchUserRightsForMenu`) |
| `ChangePassword` (signed in) | `currentPassword`, `newPassword`, `confirmPassword` | `User.CheckOldPassword`; wrong → legacy message; else `User.ResetPassword` with `PASSWORD_STATUS = 1` | 200 "Your Password Has Been Changed Successfully."; 422 "Please Enter Correct Old Password." |
| `ForgotPassword` | `userName` | `User.FetchUserId` (`STATUS <> 0`) | 200 "Choose How To Receive The Confirmation Code."; 422 "Please Enter Correct Username." |
| `SendResetCode` | `userName`, `channel` (`Sms` or `Email`) | New 4-digit code (replaces any earlier one); Email: to `EMAIL_ID`, subject "AcMeERP Portal Confirmation Code", body "Confirmation Code to recover your password :{code}" + "Thank You!" (legacy text). SMS: sent through the SMS gateway once its settings are supplied | 200 "Confirmation Code Sent."; 503 "SMS Is Not Available Yet." until the SMS settings exist |
| `VerifyResetCode` | `userName`, `code` | Compares with the code sent | 200 "Confirmation Code Verified."; 422 "Please Enter Correct Confirmation Code." |
| `ResetPassword` | `userName`, `code`, `newPassword`, `confirmPassword` | `User.ResetPasswordByUserName` with `PASSWORD_STATUS = 1` | 200 "Your Password Has Been Changed Successfully."; 422 "Please Enter Correct Confirmation Code." |
| `SwitchRole` (signed in) | `roleId` | Existing; a legacy user has one role | unchanged |

Password rule (legacy `ChangePassword.aspx` / `ForgotPassword.aspx`, regex copied unchanged):

- at least 8 characters, with at least one letter, one digit and one of `$ @ ! % ^ ( ) * # ? &`;
- only those characters. In the legacy character class, `()-*` is a range, so a hyphen is **not** allowed;
- at most 150 characters, so the encrypted value fits `user_info.PASSWORD` (varchar 250).

Messages (legacy wording, Title Case):

- "Password Is Required."
- "New Password Is Required."
- "Password Must Be 8-10 Characters Long With At Least One Numeric, 1 Alphabet And 1 Special Character." (the legacy text says 8-10, but its rule has no maximum)
- "Confirm New Password Is Required."
- "The Confirm New Password Must Match The New Password Entry."

**Frontend.**

- `sso-login` Login: Head Office Code, User Name, Password, a Forgot Password link.
- `sso-login` Forgot Password: one page with the four legacy steps, as above.
- `admin`: when `mustChangePassword` is true, the user can open only the Change Password page until it succeeds, then `mustChangePassword` is cleared in the stored session. The menu shows the legacy admin menu; entries of later phases appear when their pages exist.
- Logout clears the session and returns to `sso-login`, as the legacy.

**Kept from the platform (not legacy behaviour, needed by the AcMECloud design):**

- the sign-in hands over to the `admin` app with a one-time code (ADR-002);
- a JWT carries the session;
- queries use typed parameters instead of the legacy text replacement.

**Differs from the legacy only where the API needs it, reported to the owner:**

- The reset code is kept on the server (300 minutes, the legacy session timeout, in memory), so `ResetPassword` checks the code again. In the legacy, the browser session held it.
- Only the first page of the legacy flow can be reached without a code.

## 5. Out of scope

- Head-office and branch-office sign-in (they sign in against a head-office database: a later project).
- The external acmeerp.org login page.
- The demo sign-in of the skeleton (development only, e-mail based) is replaced by this phase.

## 6. Acceptance checks

- [ ] `portal` / `admin` / the right password signs in at `sso-login` and lands in `admin`; a wrong password, unknown user, inactive user or unknown head-office code answers "Invalid User Name And Password.".
- [ ] A user with `PASSWORD_STATUS = 0` must change the password first; after the change the column is 1.
- [ ] A password stored by the legacy portal is accepted by AcMECloud, and one set by AcMECloud is accepted by the legacy portal (same encryption).
- [ ] Forgot password by email sends the legacy mail and a correct code allows the reset.
- [ ] No password (plain or encrypted) appears in any response, token, log or URL; the user name `' OR '1'='1` is refused.
- [ ] Build 0 warnings, tests pass, `npm run check` passes in `sso-login` and `admin`.
