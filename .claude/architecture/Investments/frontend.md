# Investments Service - Frontend

> **Scope:** Which of the four apps (sso-login, admin, head-office, branch-office) call the Investments API (gateway prefix /investments), with what modules, pages, routes and services. Read it before building a screen that calls Investments; update it in the same change.

The notes of **this one service** on the frontend side. The four apps, their shared code and the rules are `.claude/architecture/Platform/frontend.md` and `.claude/skills/frontend-standards/SKILL.md`; there is no app per service: any app may call this API.

## 1. Identity

| Item | Value |
|---|---|
| `API_PREFIX` key | `investments` in `src/app/config/apiRoutes.ts` (shared by the four apps, rule F-15): `apiPath('investments', '{Controller}', '{Action}')` -> `/investments/api/v1/{Controller}/{Action}` |
| Apps that call it | none yet (not decided) |

## 2. What the apps contain for this service

Nothing yet: the service has no endpoint. Add, per app, the module (`src/modules/{module}/{sub-module}`, named after its menu code, frontend F-1), its pages and routes, its service and hooks, and the gaps, when the first screen is built.

## 3. Open items

- Which app (`admin`, `head-office`, `branch-office`) shows the screens of this service is to be decided with its features.

## 4. Keep this note current

Update it in the same change as the code of a screen that calls this service, **and** `../Platform/api-usage.md` (the row of Investments).
