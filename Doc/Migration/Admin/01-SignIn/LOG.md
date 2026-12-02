# Phase Admin 01 Log: Admin Sign-In

- **Built:** 2026-11-26, by Claude, from `PHASE.md` (owner instruction: keep the legacy behaviour exactly).
- **State:** built and checked; waiting for the owner's acceptance checks (section 4) and decisions (section 6). Not committed.

## 1. What was built

### Backend: Auth service (`/auth`, controller `Authentication`, all POST)

| Action | Access | Behaviour |
|---|---|---|
| `SignIn` | anonymous | Head-office code (lower-cased), user name, password. `portal` signs in against `user_info` (STATUS 1), trying the double-encrypted and then the single-encrypted password, as the legacy does. A real head-office code answers 503 "Sign-In Is Not Available Yet."; anything else answers 401 "Invalid User Name And Password.". |
| `ExchangeSsoCode` | anonymous | Existing hand-over; the session now carries `mustChangePassword` (PASSWORD_STATUS 0), `allRights` (role 1 Admin) and `rights` (ALLOW = 1 activities). `menu` is empty: the admin app keeps the legacy static menu. |
| `ForgotPassword` | anonymous | Step 1: user name exists (legacy "Please Enter Correct Username." otherwise). |
| `SendResetCode` | anonymous | Step 2: Email sends the legacy mail ("AcMeERP Portal Confirmation Code") with a 4-digit code; SMS answers 503 "SMS Is Not Available Yet." until an SMS gateway is configured. |
| `VerifyResetCode` | anonymous | Step 3: checks the code. |
| `ResetPassword` | anonymous | Step 4: sets the password after a verified code. |
| `ChangePassword` | token | Checks the current password, sets the new one with PASSWORD_STATUS 1 (also the forced change). |
| `SwitchRole` | token | Existing; now on the portal users (one role each). |

Supporting pieces:

- **Password cipher:** `AcMECloud.Unified/LegacyPassword` (ADR-011). It reproduces the legacy SimpleEncrypt AES scheme and was checked byte for byte against `SimpleEncrypt.dll`. The salt and IV come from secrets only.
- **User source:** `PortalSignInUserSource` (Dapper on the legacy queries).
- **Code stores:** `MemoryResetCodeStore` keeps the reset codes, keyed by USER_ID, for 300 minutes (the legacy session timeout).
- **Removed:** the development-only demo sign-in (code, settings, tests).

### Frontend

- **`sso-login`** (reverted later, section 8):
  - Login with Head Office Code, User Name and Password.
  - Forgot Password as one page with the four legacy steps.
  - The token-link reset page was removed.
- **`admin`:**
  - New `account` module: Change Password at `/change-password`.
  - While `mustChangePassword` is true, every route sends the user to Change Password.
  - "Change Password" was added to the menu; Sign Out already existed.
- **Shared code (four apps, byte-identical):** the session type, session store and auth service, and `RequireAuth` with the forced-change path.

## 2. Existing objects used (`admin_portal`, never changed)

Tables used: `user_info`, `user_role`, `branch_office`, `rights_activities`, `rights_user`, `head_office`. All the queries are in `QueryText.cs` and are called by `PortalSignInUserSource`.

| Query | Legacy source | Change to the text |
|---|---|---|
| `UserAuthenticate` | `User.Authenticate` | The `... AS DATABASE_NAME` column (a hard-coded connection string with credentials) was **not copied**; `?NAME` became a bound `@NAME` (the legacy pasted values as text) |
| `UserFetch` | `User.Fetch` | none |
| `UserFetchUserId` | `User.FetchUserId` | none |
| `UserCheckOldPassword` | `User.CheckOldPassword` | none |
| `UserResetPassword` | `User.ResetPassword` | none; **also used for the forgot-password reset, by USER_ID, instead of `User.ResetPasswordByUserName`** (same change on one row by key, see 5) |
| `RightsFetchUserRightsForMenu` | `Rights.FetchUserRightsForMenu` | the optional `{ ,?ACCESSIBILITY) }` block kept, as the legacy parser does when the parameter is passed (0 for portal users) |
| `HeadOfficeFetchByCode` | `HeadOffice.FetchByCode` | none |

No stored procedure is used. Each query was run on the local `admin_portal` (2026-11-26): valid; the user lookups use the unique `UNI_USERNAME` index.

## 3. Checks run and results

| Check | Result |
|---|---|
| `dotnet build AcMECloud.slnx --no-incremental` | **0 warnings, 0 errors**. Built into a separate output folder: the running Gateway (PID 19504) and Auth API (PID 13324) lock the normal `bin` folders |
| `dotnet test AcMECloud.slnx` | **1,389 passed, 0 failed** (20 projects; Auth API 85, Auth Application 52, Unified 804) |
| `npm run check` | **passed with 0 warnings** in `sso-login`, `admin`, `head-office`, `branch-office`; shared files byte-identical |
| Cipher against the legacy DLL | identical on 7 inputs (including 16-byte boundaries) |
| Auth API against the real `admin_portal` (port 5299, secrets as process variables only) | 14 calls, all as expected: wrong password, `PORTAL` in upper case, unknown user and `' OR '1'='1` answer 401 with the legacy message; `sdbinm` answers 503; empty body answers 400; ForgotPassword `admin` answers 200 and `nobody` 422; SMS answers 503; wrong code and an unverified reset answer 422; ChangePassword without a token answers 401; a bad SSO code answers 401 |
| Logs | no exception; no password in the console or the audit log; user names only as SHA-256; `AcmeCloud_AuditLog` table `auth_warning_logs` created by the logger |
| Standards review, security review | done; findings and what was fixed: section 5 |

**Not run** (need the owner):

- a successful sign-in with a real password (I do not know the passwords);
- the e-mail of the forgot-password code (SMTP sending is off in Development);
- a click-through in the browser of `sso-login` and `admin`;
- the call through the gateway (5200);
- the build in the normal output folders while the Gateway and Auth API are running.

## 4. Owner acceptance checks to run

1. Sign in at `sso-login` with `portal`, a portal user and its password; you land in `admin`.
2. Set a user's `PASSWORD_STATUS` to 0 in a copy; after sign-in only Change Password opens. After the change the column is 1 and the old portal still accepts the new password.
3. With SMTP configured, run Forgot Password by Email end to end.

## 5. Deviations from the legacy, and review findings fixed

Kept from the platform (not legacy behaviour):

- the hand-over with a one-time code (ADR-002);
- the JWT session;
- bound parameters instead of the legacy text replacement.

Fixed after the security review (no visible change for an honest user):

- **SMS:** asking for an SMS code no longer stores a code that is never sent. Before the fix, it could have been guessed, or used to cancel a mailed code.
- **When a code is kept:** a mailed code is kept only after the mail was sent.
- **Code store key:** reset codes are keyed by USER_ID, not by the typed user name. MySQL treats `admin`, `ADMIN`, `ádmin` and `admin ` as the same user, so each spelling would otherwise get its own code. The reset therefore uses `User.ResetPassword` by USER_ID instead of `User.ResetPasswordByUserName`.
- **One reset per code:** a verified code resets the password once (atomic claim).
- **Deactivated users:** a deactivated user can no longer change the password or switch role with a token that is still valid.
- **Password limit:** passwords are at most 100 characters, so the double-encrypted value fits `user_info.PASSWORD` (varchar 250).

Other small differences:

- The 4-digit code comes from a cryptographic generator. The legacy generator could never produce the digits 0 or 7.
- The legacy message "Password Must Be 8-10 Characters..." is kept as worded, although the legacy rule has no maximum.

## 6. Open questions for the owner

| # | Question | Why it matters | Recommendation |
|---|---|---|---|
| 1 | **Limit wrong reset codes and add rate limiting?** | The legacy code is 4 digits, valid 300 minutes, unlimited tries: an attacker can try all 10,000 codes and take over any account, Admin included. The repository's security checklist also requires rate limiting on anonymous endpoints. Behind the gateway, per-client limits need the gateway's forwarded address (a platform decision). | Yes: clear the code after 5 wrong tries (invisible to an honest user) and add rate limiting at the gateway. **Not done, because you asked for no change without your approval.** |
| 2 | Keep telling whether a user name exists (ForgotPassword) and whether a head-office code exists (SignIn 503 vs 401)? | Lets anyone list valid user names and head-office codes. | Accept for now (legacy), revisit with item 1. |
| 3 | Enforce the forced password change on the server? | The legacy enforced it only in the pages; a user could call other APIs directly. A role switch also loses the flag (the legacy has no role switch). | Accept for Admin 01; enforce on the server when the first admin data endpoints come (phase 02). |
| 4 | Passwords stay reversible with one key (ADR-011). | Whoever holds the key and a copy of `user_info` can read every password; equal passwords look equal. | Keep while the legacy portal reads the column; plan a move to a slow hash afterwards. |
| 5 | SMS gateway | The legacy sent SMS through settings `SMS_ULN` / `SMS_GID`. | Give the provider and its settings (as secrets) when SMS is needed. |
| 6 | `ResetPasswordDTO` repeats `UserName`/`Code` | C# single inheritance: one pair of fields must be repeated (standards rule 0.26). | Accept. |
| 7 | Upper-case table names in the legacy SQL (`USER_INFO`) | They work on this Windows MySQL (case-insensitive names). A Linux server with `lower_case_table_names=0` would fail. | Confirm the production server, or keep `lower_case_table_names=1`. |
| 8 | Local secrets | For the test run the connection used `root`; the Auth API has no user-secrets ID. | Create an application account and keep `ConnectionStrings:ConnString` and `LegacyPassword:*` in user secrets or environment variables. |

## 7. Changes after the first log (2026-11-26, owner instructions)

- **The admin portal signs in by itself (ADR-012).**
  - The `admin` app has its own Login (`/login`) and Forgot Password (`/forgot-password`) pages, built as a new `authentication` module.
  - The Login page calls `SignIn`, then exchanges the one-time code at once and stores the session.
  - Without a session, `RequireAuth` sends the user to `/login?returnUrl=...`. The return path is checked as an in-app path, so it cannot redirect elsewhere.
  - Sign Out returns to `/login`.
  - `sso-login` is no longer used by the admin portal. Its own pages were left unchanged (they still allow passwords up to 150 characters).
  - `head-office` and `branch-office` keep the `sso-login` redirect (`signInPath` null).
- **Attempt limit (open question 1, approved).**
  - After `ResetCodeMaxAttempts` (5) wrong codes, the code is cleared and a new one must be sent ("Too Many Wrong Confirmation Codes. Send A New Code.").
  - Wrong codes count at both VerifyResetCode and ResetPassword.
  - Tests: Auth Application 55.
- **Checks:** backend build 0 warnings and 0 errors; Auth Application 55, Auth API 85 and Unified 804 tests pass; `npm run check` passes in all four apps.
- Rate limiting at the gateway (the rest of question 1) is still open.

## 8. Addendum 2026-11-26 (owner instructions): sso-login reverted, admin `/sso` removed

- **`admin` `/sso` removed** (settles the open item "whether to remove admin /sso"). `admin/src/modules/sso` (`SsoCallbackPage`, `ssoService` and the rest) is deleted and `admin/src/app/routes/index.tsx` no longer registers `ssoRoutes`. `admin` signs in only at `/login` (head-office code `portal`, `SignIn`, then `ExchangeSsoCode` at once). `head-office` and `branch-office` keep their `modules/sso`. The shared `src/app/config/sso.ts` stays byte-identical in the four apps.
- **`sso-login` reverted** to its committed state of before this phase. Its `modules/authentication` is again the e-mail and password Sign In, a Forgot Password that asks for a reset link by e-mail, and Reset Password at `/reset-password`. The frontend items of section 1 for `sso-login` (Head Office Code / User Name / Password form, the four-step Forgot Password with its partials) are no longer in `sso-login`; those pages live only in `admin`. The owner asked for no further work on the `sso-login` frontend. Its shared `src/app` code is unchanged and byte-identical to `admin`.
- **Open item:** the `sso-login` pages no longer match the Auth API (`SignIn` expects `headOfficeCode`, `userName`, `password`; forgot password is the four steps `ForgotPassword`, `SendResetCode`, `VerifyResetCode`, `ResetPassword`). `sso-login` cannot sign anybody in until the Head Office / Branch Office sign-in is rebuilt in a later phase. So owner check 1 of section 4 is run at `admin` `/login`, not at `sso-login`.
- **Local settings (question 8), owner decision ADR-013:** the Auth API's `appsettings.Development.json` holds the local `ConnectionStrings:ConnString` (`admin_portal`), `ConnectionStrings:AuditLogDB` and `LegacyPassword:Salt` / `InitVector`, so the owner can run and sign in without extra setup. The Auth API has no user-secrets ID. That file must not be pushed to a shared remote; Pilot, Staging and Live keep `<set-from-environment>`. `ServiceExtensionTests.CommittedSettings_HoldOnlyLegacyPasswordPlaceholders` now checks Pilot, Staging and Live only (Auth API tests: 182). The application account (instead of `root`) is still for the owner to create.
