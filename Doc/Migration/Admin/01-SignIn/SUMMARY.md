# Phase Admin 01 Summary: Sign In

- **Status:** Built and checked, waiting for the owner's acceptance. Not committed.
- **Built in:** the Auth service and the `admin` app (ADR-012).
- **Last update:** 2026-11-27.

## What the phase delivers

| Page (admin) | Route | What it does |
|---|---|---|
| Login | `/login` | head-office code (`portal` for the admin portal), user name and password, as the legacy portal; then the session |
| Forgot Password | `/forgot-password` | the legacy four steps: user name, SMS or e-mail, a 4-digit code (5 wrong tries clear it), new password |
| Change Password | `/change-password` (profile menu) | the current password and the new one; also the forced change after the first sign-in |
| Sign Out | profile menu | back to `/login` |

**API (`/auth/api/v1/Authentication/*`):**
- SignIn, ExchangeSsoCode, ForgotPassword, SendResetCode, VerifyResetCode and ResetPassword (anonymous);
- ChangePassword and SwitchRole (signed in);
- GetMyAccess (signed in; added on 2026-11-27, see phase 02).

**Database (`admin_portal`, used as it is):** `user_info`, `user_role` and `head_office`, through the legacy queries (`QueryText.cs`). Passwords use the legacy encryption (ADR-011).

**Settings:**
- Development: the local values in `appsettings.Development.json` (ADR-013).
- Development runs on https (ADR-015).
- The browser reaches the API only through the gateway (ADR-014).

## Checks

| Check | Result |
|---|---|
| Backend build and tests | 0 warnings; all 20 test projects pass |
| Frontend | `npm run check` passes in all four apps |
| Live on the local `admin_portal` | 14 sign-in and forgot-password checks correct; no password in the logs |
| **Not run** | the forgot-password mail and SMS (sending is off; no SMS gateway); a click-through by the owner |

## Decisions that shaped it

All decisions are in `DECISIONS.md`:
- **Databases:** D-01.2.
- **Legacy behaviour kept:** D-01.3.
- **Admin signs in by itself:** D-01.4.
- **`admin_portal` everywhere:** D-01.5.
- **Development settings:** D-01.6.
- **Gateway only:** D-01.8.
- **https:** D-01.9.

## Open

See `DECISIONS.md`, "Open":
- the ADR-013 rule exceptions;
- the Development settings file in git;
- the Head Office / Branch Office sign-in;
- rate limiting;
- an SMS gateway.

## How to use it

1. Run the Gateway and the Auth API with the `https` profile, and `npm run dev` in `Source/Frontend/admin`.
2. Open `http://localhost:5202/login`.
3. Sign in with head-office code `portal`.
