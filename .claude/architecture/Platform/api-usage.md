# Platform - API usage per service

> **Scope:** the catalogue part of `frontend.md` of the Platform notes (which app calls which service).

## API usage per service (keep in step with the service notes)

One row per backend service. What the apps do with a service (modules, pages, routes, services, gaps) is in its own `frontend.md`; **this index only names the state**, so a change is made in both places (rule 1 of `.claude/architecture/README.md`). Any of the four apps may call any service; the gateway key of every service is in `src/app/config/apiRoutes.ts` (`API_PREFIX`), shared by the four apps.

| Service | `API_PREFIX` key | Called by | In the apps today | Own notes |
|---|---|---|---|---|
| `Auth` | `auth` | `admin` (its own sign-in and forgot password, ADR-012; change password; users, user roles, user rights, my profile), `sso-login` (the head-office sign-in, phase HeadOffice 01), `head-office` (one-time-code exchange, change password), `branch-office` (one-time-code exchange), every portal (role switch, access refresh) | `admin` Sign In (`/login`), Forgot Password (`/forgot-password`), Change Password (`/change-password`, also the forced change), My Profile (`/my-profile`), Users (`/users`, `/add-user`, `/edit-user`), User Roles (`/user-roles`), User Rights (`/user-rights`: `UserRights/GetRightsRoles`, `GetMenuRights`, `GetRightsByRole`, `SaveRightsByRole`, access level per module and page plus allowed activities); the session menu and rights of every portal (ADR-016; the head office's PORTAL 1 menu, ADR-022); `sso-login` Sign In (`/login`: Head Office Code, User Name, Password; `SignIn`); the `/sso` hand-off of `head-office` and `branch-office` (none in `admin`); `head-office` Change Password (`/change-password`); the portals' role switch | `../Auth/frontend.md` |
| `Masters` | `masters` | not decided | nothing (no endpoint yet) | `../Masters/frontend.md` |
| `Finance` | `finance` | not decided | nothing (no endpoint yet) | `../Finance/frontend.md` |
| `Investments` | `investments` | not decided | nothing (no endpoint yet) | `../Investments/frontend.md` |
| `Budget` | `budget` | not decided | nothing (no endpoint yet) | `../Budget/frontend.md` |
| `Assets` | `assets` | not decided | nothing (no endpoint yet) | `../Assets/frontend.md` |
| `Payroll` | `payroll` | not decided | nothing (no endpoint yet) | `../Payroll/frontend.md` |
| `Reports` | `reports` | not decided | nothing (no endpoint yet) | `../Reports/frontend.md` |
| `Utilities` | `utilities` | not decided | nothing (no endpoint yet) | `../Utilities/frontend.md` |
| `Office` | `office` | not decided | nothing (no endpoint yet) | `../Office/frontend.md` |
| `Migration` | `migration` | not decided | nothing (no endpoint yet) | `../Migration/frontend.md` |
| `Tools` | `tools` | not decided | nothing (no endpoint yet) | `../Tools/frontend.md` |
| `Tickets` | `tickets` | not decided | nothing (no endpoint yet; the Reply Ticket pages call `Administration`, ADR-018) | `../Tickets/frontend.md` |
| `Administration` | `administration` | `admin` (Reply Ticket, phase Admin 07) | `admin` Reply Ticket (`/reply-ticket`: `Ticket/GetTickets`, `GetTicketHeadOffices`) and Ticket Details (`/ticket-details`: `GetTicketById`, `SaveReply`, `UpdateTicketStatus`, `UpdateTicket`, `DeleteTicket`) | `../Administration/frontend.md` |
| `Common` | `common` | not decided | nothing (no endpoint yet) | `../Common/frontend.md` |
| `Mapping` | `mapping` | not decided | nothing (no endpoint yet) | `../Mapping/frontend.md` |
