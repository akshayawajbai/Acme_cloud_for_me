# Admin project History: every change, newest first

One line per change of any Admin phase; the details (what changed, why, the checks) are in the phase's `HISTORY.md`, the questions and answers in its `DECISIONS.md`. Format: `Doc/Migration/README.md`, "The phase records".

| Date | Phase | Change | Details |
|---|---|---|---|
| 2026-11-28 | (all) | ADR-019 refined: a menu module with one sub module gets no folder (`reply-ticket` directly); two or more keep `{module}/{sub-module}` (`user/...`) | `07-Ticketing/HISTORY.md`, ADR-019 |
| 2026-11-28 | (all) | Frontend `src/modules` follow the menu, Module > Sub Module (ADR-019): `user/users`, `user/user-roles`, `user/user-rights`, `ticketing/reply-ticket`, `home`; rule F-1 rewritten | `07-Ticketing/HISTORY.md`, ADR-019 |
| 2026-11-28 | 07 | Standards and security reviews of the move: seven standards fixes, two new open questions (O-07.8, O-07.9); outdated password notes in the security skill and rule fixed | `07-Ticketing/HISTORY.md` |
| 2026-11-28 | 07 | Full rename AcmeCloud → AcMECloud (folders, projects, namespaces, solution, documents, apps; database names kept) | `07-Ticketing/HISTORY.md`, D-07.8 |
| 2026-11-28 | 07 | Only Auth, Administration and Masters use `admin_portal` (ADR-018): Reply Ticket moved from Tickets to Administration, Masters switched; phases 03, 04, 05, 08, 09, 10 retargeted to Administration in `ANALYSIS.md`, `SERVICES.md` and the `PHASE.md` files; the access check uses the session values | `07-Ticketing/HISTORY.md`, D-07.6, D-07.7 |
| 2026-11-27 | 07 | Admin pages Reply Ticket and Ticket Details built; standards and security reviews run and fixed; notes synced; six questions open (O-07.1 to O-07.6) | `07-Ticketing/HISTORY.md` |
| 2026-11-27 | 07 | Backend built: the `Ticket` feature of the Tickets service on `admin_portal` (7 actions, rights checked on the server), live-checked 27 of 27 | `07-Ticketing/HISTORY.md`, D-07.2 to D-07.5 |
| 2026-11-27 | 07 | Phase Admin 07 (Ticketing) started out of order (03 to 06 skipped by the owner); decisions taken; the Reply Ticket rights (Change Status, Edit, Delete) seeded | `07-Ticketing/HISTORY.md`, D-07.1 to D-07.5 |
| 2026-11-27 | 02 | New backend service `Mapping` (port 5220, `/mapping`), an empty skeleton, scaffolded with the `microservice-scaffold` skill; next free port 5221 | `02-Users-Roles-Rights/HISTORY.md` |
| 2026-11-27 | 02 | The favicon moved to `public/assets` in all four apps; the phase records (DECISIONS, HISTORY, SUMMARY) became a rule, written for phases 01 and 02 | `02-Users-Roles-Rights/HISTORY.md` |
| 2026-11-27 | 02 | The pages follow the rights (Access Denied, rights refreshed without a new sign-in, `GetMyAccess`); Business Admin holds every right | `02-Users-Roles-Rights/HISTORY.md`, D-02.10 |
| 2026-11-27 | 02 | Toast time line shown under "reduce motion"; a refused save lists the fields in a toast | `02-Users-Roles-Rights/HISTORY.md` |
| 2026-11-27 | 02 | User Rights page: one card, smaller footer buttons, narrower role dropdown, first role preselected; menu grouped by parent | D-02.8, D-02.9 |
| 2026-11-27 | 02 | Access-level model: Module > Sub Module > Activity, Read/Write / Read Only / Deny | D-02.6, D-02.7 |
| 2026-11-27 | 02 | Dynamic menu and rights per role in AcMECloud tables inside `admin_portal` (ADR-016) | D-02.3 to D-02.5 |
| 2026-11-27 | 02 | Portal shell after the Acme ERP prototype, Acme blue, Save left / Cancel right (ADR-017) | `02-Users-Roles-Rights/HISTORY.md` |
| 2026-11-27 | 02 | Form card with its footer, field and popup fixes, 21 component defects fixed | `02-Users-Roles-Rights/HISTORY.md` |
| 2026-11-27 | 01 | https in Development end to end (ADR-015) | D-01.9 |
| 2026-11-27 | 01 | CORS on the gateway only (ADR-014) | D-01.8 |
| 2026-11-27 | 01 | Auth sample files removed | D-01.7 |
| 2026-11-27 | 01 | Local connection and password key in the Development settings (ADR-013) | D-01.6 |
| 2026-11-27 | 01 | `AcmeCloud_SSO` renamed `admin_portal` everywhere; admin `/sso` removed; `sso-login` restored | D-01.5 |
| 2026-11-26 | 02 | Phase Admin 02 built (Users, User Roles, User Rights, My Profile) in Auth | D-02.1, D-02.2 |
| 2026-11-26 | 01 | Login and Forgot Password in the admin portal; forgot-password attempt limit | D-01.4 |
| 2026-11-26 | 01 | Phase Admin 01 built (sign-in, forgot password, change password) | D-01.2, D-01.3 |
| 2026-11-26 | 00 | Analysis of the legacy portal; phases 01 to 10 drafted | D-01.1 |
