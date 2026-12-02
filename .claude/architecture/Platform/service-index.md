# Platform - Service index

> **Scope:** the catalogue part of `backend.md` of the Platform notes (one row per service: endpoint counts, tests, state).

### 3.1 Service index (keep in step with the service notes)

One row per service. The full endpoint table of a service is section 4 of its own `backend.md`; **this index only counts them**, so a change of an endpoint is made in both places (rule 1 of `.claude/architecture/README.md`).

| Service | Port | Prefix | Own notes | Endpoints | Tests | State |
|---|---|---|---|---|---|---|
| `Auth` | 5205 | `/auth` | `../Auth/backend.md` | 28 (`Authentication` 8, `User` 9, `Role` 5, `UserRights` 4, `Profile` 2) | API: 191 (Swagger-docs check, portal-declaration check, five controllers, validators, registrations); Application: 211 (`AuthenticationService`, `AccessRightService`, `UserService`, `RoleService`, `UserRightsService`, `ProfileService`) | sign-in of phase Admin 01; users, roles, rights and profile of phase Admin 02 (in Auth by ADR-012); the session menu and per-action rights from AcMECloud's menu tables, as access levels per module and page plus allowed activities (ADR-016); the head-office sign-in of phase HeadOffice 01 (per-request head-office database, ADR-020; `Portal` claim, portal declarations: `Authentication` token actions Admin and HeadOffice, the other four controllers Admin only, ADR-021; PORTAL 1 menu and legacy rights, ADR-022; script 002 run on the development `admin_portal` on 2026-12-01; the DBA runs it on each other environment) |
| `Masters` | 5206 | `/masters` | `../Masters/backend.md` | 0 | API: 6 (the Swagger-docs check, the portal-declaration check, four registration tests); Application: none | empty skeleton, on `admin_portal` (ADR-018) |
| `Finance` | 5207 | `/finance` | `../Finance/backend.md` | 0 | API: 6 (the Swagger-docs check, the portal-declaration check, four registration tests); Application: none | empty skeleton |
| `Investments` | 5208 | `/investments` | `../Investments/backend.md` | 0 | API: 6 (the Swagger-docs check, the portal-declaration check, four registration tests); Application: none | empty skeleton |
| `Budget` | 5209 | `/budget` | `../Budget/backend.md` | 0 | API: 6 (the Swagger-docs check, the portal-declaration check, four registration tests); Application: none | empty skeleton |
| `Assets` | 5210 | `/assets` | `../Assets/backend.md` | 0 | API: 6 (the Swagger-docs check, the portal-declaration check, four registration tests); Application: none | empty skeleton |
| `Payroll` | 5211 | `/payroll` | `../Payroll/backend.md` | 0 | API: 6 (the Swagger-docs check, the portal-declaration check, four registration tests); Application: none | empty skeleton |
| `Reports` | 5212 | `/reports` | `../Reports/backend.md` | 0 | API: 6 (the Swagger-docs check, the portal-declaration check, four registration tests); Application: none | empty skeleton |
| `Utilities` | 5213 | `/utilities` | `../Utilities/backend.md` | 0 | API: 6 (the Swagger-docs check, the portal-declaration check, four registration tests); Application: none | empty skeleton |
| `Office` | 5214 | `/office` | `../Office/backend.md` | 0 | API: 6 (the Swagger-docs check, the portal-declaration check, four registration tests); Application: none | empty skeleton |
| `Migration` | 5215 | `/migration` | `../Migration/backend.md` | 0 | API: 6 (the Swagger-docs check, the portal-declaration check, four registration tests); Application: none | empty skeleton |
| `Tools` | 5216 | `/tools` | `../Tools/backend.md` | 0 | API: 6 (the Swagger-docs check, the portal-declaration check, four registration tests); Application: none | empty skeleton |
| `Tickets` | 5217 | `/tickets` | `../Tickets/backend.md` | 0 | API: 6 (the Swagger-docs check, the portal-declaration check, four registration tests); Application: none | empty skeleton, on `AcmeCloud_SDB` (the Reply Ticket moved to `Administration`, ADR-018) |
| `Administration` | 5218 | `/administration` | `../Administration/backend.md` | 7 (`Ticket` 7) | API: 44 (Swagger-docs check, portal-declaration check, `TicketController`, validators, registrations); Application: 40 (`AccessRightService`, `TicketService`) | Reply Ticket of phase Admin 07, on `admin_portal` (ADR-018), with the per-action right check of `Ticketing.ReplyTicket` on the session values (ADR-016, ADR-018); Admin portal only (ADR-021, phase HeadOffice 01) |
| `Common` | 5219 | `/common` | `../Common/backend.md` | 0 | API: 6 (the Swagger-docs check, the portal-declaration check, four registration tests); Application: none | empty skeleton |
| `Mapping` | 5220 | `/mapping` | `../Mapping/backend.md` | 0 | API: 6 (the Swagger-docs check, the portal-declaration check, four registration tests); Application: none | empty skeleton |

`Common` is an ordinary service, not the shared projects (`AcMECloud.Core`, `Persistence`, `Unified`).
