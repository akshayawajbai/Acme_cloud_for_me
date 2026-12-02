# Tickets Service - Frontend

> **Scope:** Which of the four apps (sso-login, admin, head-office, branch-office) call the Tickets API (gateway prefix /tickets), with what modules, pages, routes and services. Read it before building a screen that calls Tickets; update it in the same change.

The notes of **this one service** on the frontend side. The four apps, their shared code and the rules are `.claude/architecture/Platform/frontend.md` and `.claude/skills/frontend-standards/SKILL.md`; there is no app per service: any app may call this API.

## 1. Identity

| Item | Value |
|---|---|
| `API_PREFIX` key | `tickets` in `src/app/config/apiRoutes.ts` (shared by the four apps, rule F-15): `apiPath('tickets', '{Controller}', '{Action}')` -> `/tickets/api/v1/{Controller}/{Action}` |
| Apps that call it | none yet (not decided) |

## 2. What the apps contain for this service

Nothing yet: the service has no endpoint. Add, per app, the module (`src/modules/{module}/{sub-module}`, named after its menu code, frontend F-1), its pages and routes, its service and hooks, and the gaps, when the first screen is built.

## 3. Open items

- Which app (`admin`, `head-office`, `branch-office`) shows the screens of this service is to be decided with its features. The `admin` Reply Ticket pages (module `reply-ticket`) call the **Administration** API, not this one (ADR-018; `../Administration/frontend.md`).

## 4. Keep this note current

Update it in the same change as the code of a screen that calls this service, **and** `../Platform/api-usage.md` (the row of Tickets).
