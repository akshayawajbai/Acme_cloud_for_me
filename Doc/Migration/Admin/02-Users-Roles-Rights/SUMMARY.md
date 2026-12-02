# Phase Admin 02 Summary: Users, Roles and Rights

- **Status:** Built and checked, waiting for the owner's acceptance. Not committed.
- **Built in:** the Auth service (ADR-012) and the `admin` app.
- **Last update:** 2026-11-27.

## What the phase delivers

| Page (admin) | Route | What it does | Rights (menu code / right) |
|---|---|---|---|
| User | `/users`, `/add-user`, `/edit-user` | list, add, edit, activate / deactivate, reset password (mailed, legacy), delete | `User.Users`: View, Add, Edit, Status, ResetPassword, Delete |
| User Role | `/user-roles` | list, add, rename, delete | `User.UserRoles`: View, Add, Edit, Delete |
| User Rights | `/user-rights` | pick a role, set each module (Read/Write, Deny), page (Read/Write, Read Only, Deny) and activity (Read/Write, Deny) | `User.UserRights`: View, Save |
| My Profile | `/my-profile` (profile menu) | the user's own details | signed in |
| Change Password | `/change-password` (profile menu) | phase Admin 01 | signed in |

- **API:** the full contract is in `API.md`.
  - `/auth/api/v1/User/*`, `Role/*` and `UserRights/*`.
  - `Authentication/GetMyAccess`: the current menu and rights.
- **Database (`admin_portal`):**
  - The existing `user_info` and `user_role` are used as they are.
  - AcMECloud's own `acme_menu`, `acme_menu_right`, `acme_role_menu` and `acme_role_menu_right`, and the view `acme_menu_activity_view` (ADR-016; script `Source/Database/admin_portal/001-acme-menu.sql`).
- **Rights:**
  - The Admin role holds everything.
  - Every other role holds what User Rights gives it. The menu shows only what the role may open.
  - Each page checks its right (Access Denied otherwise), and the API checks every action again.
  - Changes reach signed-in users within 2 minutes, without a new sign-in.
- **Roles today:**
  - Admin: everything.
  - Business Admin: every right (19 menus, 19 activities); its user is `alex`.
  - CRM: no rights.

## Checks

| Check | Result |
|---|---|
| Backend build | 0 warnings, 0 errors |
| Backend tests | all 20 projects pass, 1,645 tests (Auth API 190, Auth Application 186) |
| Frontend | `npm run check` passes in all four apps; shared code identical |
| Live on the local `admin_portal` | rights saved and read back, every refusal case answered, the user `alex` restricted and restored (HISTORY 2026-11-27) |
| **Not run** | a click-through in the browser by the owner; the reset-password mail (sending is off in Development) |

## Decisions that shaped it

All decisions are in `DECISIONS.md`:
- **Service:** Auth (D-02.1).
- **Reset Password:** the legacy mail (D-02.2).
- **Menu and rights:** in `admin_portal` (D-02.3), per role (D-02.4), seeded from the legacy menu (D-02.5).
- **Model:** Module > Sub Module > Activity with access levels (D-02.6, D-02.7).
- **Rights page and menu:** one card and the menu grouped by parent (D-02.8, D-02.9).
- **Rights applied while working:** D-02.10.

## Open

- **Owner's questions:** the eight in `DECISIONS.md` under "Open". Business Admin now holds the User page rights, so the first two matter now:
  - limit user actions to the caller's own users;
  - block a role from giving itself rights.
- **Other environments:** the menu script must be run by the DBA on each environment's `admin_portal`.

## How to use it

1. Start the Gateway and the Auth API with the `https` profile, and `npm run dev` in `Source/Frontend/admin`.
2. Sign in at `http://localhost:5202/login` as `admin`.
3. Open **User › User Rights**, set a role's access and save.
4. Sign in as a user of that role (for example `alex`) to see its menu.
