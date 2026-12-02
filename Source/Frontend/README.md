# Frontend

Four web apps, one per audience. Every app is the same code base (React 19, TypeScript, Vite, Tailwind 4, TanStack Query and Table) with its own modules. Rules: `.claude/skills/frontend-standards/SKILL.md` (rule F-15 covers the copies); build notes: `.claude/architecture/Platform/frontend.md`.

| App folder | App | Dev port | Role |
|---|---|---|---|
| `sso-login/` | SSO Login | 5201 | The single sign-in app (the only app with sign-in pages): Sign In, Forgot Password and Reset Password against the Auth API; after a sign-in it sends the user to the portal they belong to with a one-time code |
| `admin/` | Admin | 5202 | The Admin portal (Dashboard and the `/sso` hand-off, no sign-in page; its modules are not built yet) |
| `head-office/` | Head Office | 5203 | The Head Office portal (Dashboard and the `/sso` hand-off, no sign-in page; its modules are not built yet) |
| `branch-office/` | Branch Office | 5204 | The Branch Office portal (Dashboard and the `/sso` hand-off, no sign-in page; its modules are not built yet) |

Every app calls the backend through the gateway (`VITE_API_BASE_URL`, local `http://localhost:5200`) as `/{prefix}/api/v1/{Controller}/{Action}` (`apiPath()` in `src/app/config/apiRoutes.ts`). Gateway prefixes, the same list in every app: `auth`, `masters`, `finance`, `investments`, `budget`, `assets`, `payroll`, `reports`, `utilities`, `office`, `migration`, `tools`, `tickets`, `administration`, `common`. Any app may call any API.

```powershell
cd Source/Frontend/{app folder}
npm install
npm run dev      # the dev port above
npm run check    # typecheck + lint + build, must be clean (zero warnings)
```

Node 22.12 or newer is required (`.nvmrc`, Vite 8).

## Single sign-on

1. A portal page opened without a session (`RequireAuth`) sends the browser to `{VITE_SSO_LOGIN_URL}/login?returnUrl={the address}`.
2. SSO Login signs the user in (`auth` `Authentication/SignIn`); the answer names the user's portal (`Admin`, `HeadOffice` or `BranchOffice`) and a one-time code.
3. The browser goes to `{portal origin}/sso?code={code}&returnUrl={path}` (the portal origins are `VITE_ADMIN_URL`, `VITE_HEAD_OFFICE_URL`, `VITE_BRANCH_OFFICE_URL` of SSO Login; the return path is kept only when it belongs to that portal).
4. The portal exchanges the code (`auth` `Authentication/ExchangeSsoCode`) for its session (token, user, roles, menu), stores it (per origin) and opens the page.

Sign Out clears the portal's session and returns to SSO Login. The shared wiring is `src/app/config/sso.ts` and `env.ts`.

## Shared code

The shared code (`src/app`, `src/designSystem`, `src/assets`, `public`, `main.tsx`, `App.tsx`, `index.css` and the tooling) is copied into every app and stays byte-identical (rule F-15): a change to it is made in all four apps. Only these files differ per app: `src/app/config/app.config.ts`, `src/app/routes/index.tsx`, `src/modules/**`, `vite.config.ts` (port), `package.json` and `package-lock.json` (name), `index.html` (tab title) and the `.env.*` files. The development-only Component Library module (`src/modules/component-library`) is shared too: it is the same in all four apps.

## Component Library (development only)

Every app has a reference page of every shared component with all its options, at `/components`, in a development build only (`npm run build` leaves it out):

```powershell
cd Source/Frontend/sso-login   # or admin, head-office, branch-office
npm run dev
# then open http://localhost:5201/components  (admin 5202, head-office 5203, branch-office 5204)
```

In `sso-login` it opens without a session. In a portal it sits in the signed-in layout (sidebar entry "Component Library", section Developer), so it needs a session; without one the portal sends you to `sso-login`. Copy a demo from there when you build a page; when you add or change a shared component, add its demo in the same change (`.claude/skills/frontend-standards/SKILL.md`, F-5).
