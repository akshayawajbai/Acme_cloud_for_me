# Phase Admin 02 History: every change, newest first

One entry per change: what changed, why (the owner's request or the decision, see `DECISIONS.md`), and the checks run. Changes made while this phase was open that belong to no phase (the portal shell, the theme, shared components, settings) are recorded here too. Format: `Doc/Migration/README.md`, "The phase records".

## 2026-11-27 · New backend service `Mapping` (port 5220)
- **Request:** "AcMECloud.Mapping 5220 can you configet the the new serive on the api useing the ... microservice-scaffold\SKILL.md". Built with the `microservice-scaffold` skill; it belongs to no phase and is recorded here because this phase is open.
- **Backend:**
  - `src/Services/Mapping/AcMECloud.Mapping.{API,Application,Infrastructure}`: port 5220, gateway prefix `/mapping`, Swagger document `Mapping`, database `AcmeCloud_SDB` (`ConnString`) plus `AuditLogDB`.
  - The skeleton feature `Mapping` (empty controller, validator, service, repository, DTO and Result): no endpoint, no existing database object, no screen.
  - `Constant.SwaggerModuleDoc.Mapping`, `Constant.LogName.Mapping` and the empty `ApiActionName.Mapping` in `AcMECloud.Unified`.
  - The gateway routes `/mapping` in its four settings files (`https://localhost:5220` in Development, ADR-015; `http://localhost:5220` elsewhere); `GatewaySettingsFilesTests` covers sixteen services.
  - Tests: `tests/Services/Mapping/AcMECloud.Mapping.{API,Application}.Tests` (API: the Swagger-docs check and four registration tests; Application: empty).
- **Frontend (four apps):** `API_PREFIX` has `mapping: 'mapping'` in `src/app/config/apiRoutes.ts`, byte-identical in the four apps.
- **Documents:** the notes folder `.claude/architecture/Mapping/`; the port tables, service lists and counts in the root `README.md`, `Doc/README.md`, `Doc/Backend/README.md`, `Doc/Frontend/README.md`, the `microservice-scaffold` and `backend-api-standards` skills and the Platform notes. Next free port: 5221. The same counts in `CLAUDE.md` are still to be updated by the owner.
- **Checks:**
  - Build: 0 warnings, 0 errors. Tests: 1651 passing (Mapping API 5, Gateway 105).
  - `npm run check` passes in all four apps.
  - Run: the host on 5220 serves `/swagger/docs.json` as `["Mapping"]`; through a temporary gateway `/mapping/swagger/docs.json` and `/mapping/swagger/Mapping/swagger.json` answer, and the gateway's Swagger UI and Scalar list Mapping.

## 2026-11-27 · Phase records and the favicon in `public/assets`
- **Request:** "on the public we have the scg file ... create assets folder inside that can you keep the file", and keep the migration history, a summary per phase and the questions with the owner's answers.
- **Frontend (four apps):**
  - `favicon.svg` moved to `public/assets/favicon.svg`.
  - `index.html` (tab icon, start-up loader), the shared `Spinner`, and the Component Library demos point to `/assets/favicon.svg`.
  - `web.config`: the favicon is revalidated on every load; the other `/assets` files stay cached for a year.
- **Documents:**
  - `DECISIONS.md`, `HISTORY.md` and `SUMMARY.md` were added to phases 01 and 02, plus `Doc/Migration/Admin/HISTORY.md`.
  - The rule is in `Doc/Migration/README.md`, `.claude/skills/migration/SKILL.md` and `.claude/rules/migration.md`.
- **Checks:** `npm run check` passes in all four apps, and each build copies `dist/assets/favicon.svg`.

## 2026-11-27 · The pages follow the rights; Business Admin holds every right (D-02.10)
- **Backend:**
  - `GET Authentication/GetMyAccess` returns `SessionAccessResult` `{menu, allRights, rights}` of the session's role. The user and role are re-read from `admin_portal`; a user who is gone, inactive or no longer holds the role gets 401.
  - 8 new tests.
- **Frontend (four apps):**
  - `useAccessRefresh` calls GetMyAccess on load, every 2 minutes and on return to the tab.
  - `useSession().updateAccess` replaces the menu and rights.
  - `routeAccess(menuCode, rightCode)` is the route handle; `AppLayout` shows `AccessDeniedPage` when the right is missing.
  - The admin routes are guarded: Home, User list (View), Add User (Add), Edit User (Edit), User Role, User Rights.
- **Database:** Business Admin (role 10) holds Read/Write on 19 of 19 menus and all 19 activities.
- **Checks:**
  - Build: 0 warnings, 0 errors. Tests: Auth API 190, Auth Application 186, all 20 projects pass. `npm run check` passes in all four apps.
  - **Live, as the Business Admin user `alex`** (temporary Auth API on the local `admin_portal`). With the role restricted to Home and User at Read Only, without signing in again:
    - the menu shrinks to Home › User;
    - the user list answers 200;
    - Activate / Deactivate and Delete answer 403;
    - User Role and User Rights answer 403.
  - With full rights restored: Activate / Deactivate answers 200, and Delete passes the right check (404 for a user that does not exist).

## 2026-11-27 · Toast time line under "reduce motion"
- **Request:** "on the toster like the the loadeing line is not apprired on the toster can you check"
- **Cause:** the reduced-motion rule sits in a CSS layer, so its `!important` beat the toast's own rule. The line ran for 0.01 ms on a machine with Windows animations off.
- **Fix:** `base.css` leaves `.toast-timeline` out of the reduced-motion rule; the line runs 4 s for success and info, 6 s for a warning, 8 s for an error.
- **Checks:** headless Chrome with reduced motion, one second into an error toast: duration 8 s and the line at 86 % of its width.

## 2026-11-27 · Refused save lists the fields in a toast
- **Request:** "if i click the save are update button i want the toster need to show what are coulmn are not enter as a required files"
- **Changed:**
  - The shared `notify` lists every field message in one toast titled with the page, and still scrolls to and focuses the first invalid field.
  - Frontend standards F-11 and F-21 were updated to match.

## 2026-11-27 · User Rights page details (D-02.9, D-02.8)
- **Changed:**
  - The page is one card: the title band with Read/Write All and Deny All, the role and the table, and Save / Cancel in the footer.
  - Footer buttons keep the regular size.
  - The Role dropdown takes one third of the width; the first role is preselected.
  - The menu bar groups each parent menu into a dropdown (`buildSections`).
- **Checks:** the real menu code was run on the database menu and grouped as designed (Home; User; Office; Tools; Ticketing; Help).

## 2026-11-27 · Access-level model (D-02.6, D-02.7)
- **Database:**
  - Module > Sub Module > Activity.
  - New table `acme_role_menu` (0 Deny, 1 Read Only, 2 Read/Write).
  - New view `acme_menu_activity_view`.
  - The "View" activity rows were removed.
  - The script was run twice on the local `admin_portal`: 19 menus, 19 activities.
- **Backend:**
  - The effective-level rules are in the session menu, the session rights and `CheckRightAsync`.
  - `GetMenuRights` returns `routePath`.
  - `GetRightsByRole` returns `{menus, menuRightIds}`, and `SaveRightsByRole` takes `{roleId, menus, menuRightIds}`.
  - Save refusals answer 422 in order: Role Is Not Valid / Invalid Menu / Invalid Access Level / Invalid Menu Right / An Activity Needs Its Page At Read/Write.
- **Frontend:** the User Rights table (S.No, Module, Sub Module, Activity, Access Rights) with radio groups, Read/Write All and Deny All, and child rows locked under a Deny or Read Only parent.
- **Checks:**
  - Tests: Auth API 187, Auth Application 181.
  - Live save and read-back for role 10.
  - Live refusals: 422 for an activity on a Read Only page, for Read Only on a module, and for an activity under a Deny module; 400 for level 5.

## 2026-11-27 · Dynamic menu and rights per role, first version (D-02.3, D-02.4, D-02.5)
- **Database:**
  - `acme_menu`, `acme_menu_right` and `acme_role_menu_right` in `admin_portal` (ADR-016).
  - The script is `Source/Database/admin_portal/001-acme-menu.sql`.
  - Seed: 19 menus.
- **Backend:**
  - The session menu and rights come from the tables.
  - Each action checks its own right (View / Add / Edit / Status / ResetPassword / Delete / Save).
  - The UserRights API is reworked.
  - The legacy `rights_user` queries are no longer used.
- **Frontend:**
  - The menu comes from the API.
  - Pages not built yet show "Under Development".
  - Buttons follow the specific rights.
- **Checks:** tests passing; live save and read-back for role 10, restored afterwards.

## 2026-11-27 · Portal shell after the Acme ERP prototype (ADR-017)
- **Request:** the header and menu of the prototype and screenshot, the primary logo, Save on the left and Cancel on the right in every form, dialog and confirmation, no "No Changes Yet", and Change Password under the profile.
- **Changed:**
  - Header: logo, "ERP FOR RELIGIOUS & NGOs" in the centre, bell, theme switch, and a "Welcome" profile chip with Profile and Change Password.
  - The menu is a blue gradient strip.
  - The brand colours are the Acme blue, and the favicon is the blue "A".
  - `inActionOrder` keeps the written order (Save first); dialog footers are centred.

## 2026-11-27 · Form card, field fixes and a component review
- **Changed:**
  - Save / Cancel sit in the footer of the form card.
  - The password eye button is placed correctly.
  - The dropdown search sits on one row.
  - 21 defects from a review of every shared component were fixed: undefined colour tokens, picker popups on small screens, the Columns panel clipped, and more.
- **Checks:** `npm run check` passes in all four apps.

## 2026-11-27 · Menu bar, CORS on the gateway only, https in Development
- **Changed:**
  - The menu moved from a sidebar to a horizontal bar.
  - CORS is on the gateway only (ADR-014).
  - Development runs on https end to end, at the owner's request: "only on the developemt i will have https" (ADR-015).

## 2026-11-26 · Phase built
- **Changed:**
  - Users, User Roles, User Rights and My Profile were built in the Auth service (D-02.1), with the legacy behaviour kept.
  - Reset Password mails the new password (D-02.2).
- **Checks:** 0 warnings; 1,609 tests passing; `npm run check` passes in all four apps. Details in `LOG.md`.
