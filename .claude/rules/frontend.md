---
paths:
  - "Source/Frontend/**/*.ts"
  - "Source/Frontend/**/*.tsx"
---

# Frontend rules (loaded when a frontend source file is opened)

Before you change frontend code, load `.claude/skills/frontend-standards/SKILL.md`. The rules that fail a review first:

- Work in the app that shows the screen (`Source/Frontend/{app}`: `sso-login`, `admin`, `head-office`, `branch-office`); any app may call any service through the gateway. Shared code (`src/app`, `src/designSystem`, tooling) is copied into every app and stays byte-identical (F-15; `admin` is the reference): a shared change is made in all four apps in the same change.
- Pages in `src/modules` compose shared components only: no `className`, `style` or raw HTML. Shared UI lives in `src/app/components`.
- `src/modules` follows the menu, Module > Sub Module (F-1, ADR-019): a menu page lives in `src/modules/{module}/{sub-module}/`, both from its menu code (`User.UserRoles` -> `user/user-roles`), but directly in `src/modules/{sub-module}/` when its module has only one sub module in the menu table (`Ticketing.ReplyTicket` -> `reply-ticket`); a top-level page in `src/modules/{module}/` (`home`); features outside the menu (`authentication`, `sso`, `account`, `component-library`) keep one level.
- Server calls go page, hook, service, `httpClient`. No inline URL, no secret, no business rule beyond a preview.
- Every wait uses the shared loaders (F-13). Growing lists are bound on the server: `DataTable` `server` prop, `PageQuery` / `PagedResult<T>`, debounced search (F-14).
- Labels are Title Case (F-12). A toast shows the page title and the API's `statusMessage` unchanged (F-11).
- No lint or TypeScript suppression. `npm run check` (from the app folder) must pass with zero warnings in every app you touched. The frontend has no tests or mocks; the only demo page is the development-only Component Library (`/components`, F-5), where a new or changed shared component gets its demo.
- Finding existing code: query the graph first (`CLAUDE.md`, "Finding code"); the shared code is indexed once, from `admin`, so open the real file of the app you change.
