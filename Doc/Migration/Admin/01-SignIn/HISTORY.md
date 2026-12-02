# Phase Admin 01 History: every change, newest first

One entry per change: what changed, why (the owner's request or decision, see `DECISIONS.md`), and the checks run. Format: `Doc/Migration/README.md`, "The phase records". Changes made later while phase Admin 02 was open are recorded in `../02-Users-Roles-Rights/HISTORY.md`.

## 2026-11-27 · https in Development (D-01.9)
- **Changed:**
  - The launch profiles stay as committed (`https` on `https://localhost:52xx`).
  - The gateway's Development upstreams are `https://localhost:52xx`.
  - The apps call `https://localhost:5200`.
  - The broken development certificates of the machine were removed and a new one created; trusting it is the owner's step.
  - ADR-015 was rewritten.
- **Checks:** Gateway tests 104 of 104 pass.

## 2026-11-27 · API only through the gateway (D-01.8)
- **Changed:**
  - CORS was removed from the 15 services and kept on the gateway.
  - `VITE_SSO_LOGIN_URL` was removed from admin.
- **Checks:** live check through the gateway: preflight 204 and POST 200. Direct to the service: preflight 405 and no CORS header.

## 2026-11-27 · Auth sample files removed (D-01.7)
- **Checks:** Auth API 182 and Auth Application 157 tests pass.

## 2026-11-27 · Development settings hold the local values (D-01.6)
- **Changed:**
  - `appsettings.Development.json` of the Auth API holds the local connection strings and the legacy key and IV.
  - The user secrets were cleared.
  - The settings test covers Pilot, Staging and Live only.
- **Checks:** a temporary Auth API read `admin_portal` from the file: ForgotPassword answered 200 for a known user and 422 for an unknown one.

## 2026-11-27 · `admin_portal` everywhere; the other frontends cleaned (D-01.5)
- **Changed:**
  - 176 mentions of `AcmeCloud_SSO` were renamed in 74 files.
  - The admin `/sso` module was removed.
  - `sso-login` authentication went back to its committed pages.
- **Checks:** 0 warnings; all tests pass; `npm run check` passes in all four apps.

## 2026-11-26 · Login in the admin portal; attempt limit (D-01.4)
- **Changed:**
  - The admin app has its own Login and Forgot Password; Sign Out returns to `/login`.
  - A forgot-password code is cleared after 5 wrong attempts.

## 2026-11-26 · Phase built (D-01.2, D-01.3)
- **Changed:** the legacy portal sign-in, forgot password (4 steps), change password, role switch and SSO code exchange in the Auth service, on `admin_portal`.
- **Checks:** 14 live API checks against `admin_portal` were correct, and no password appears in the logs. Details in `LOG.md`.
