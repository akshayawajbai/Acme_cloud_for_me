# Phase Admin 01 Decisions: questions asked and the owner's answers

Every question and instruction of the owner while this phase was worked on, with the answer in the owner's words (quoted as written) and what it changed. Newest first. Format: `Doc/Migration/README.md`, "The phase records".

## Answered

### D-01.9 · 2026-11-27 · https in Development
- **Request:** "i am run on the https also whay you have remove that can you check and fix the issue not to remove that", then "on the gatway for the appsetting.developemt we can keep the https there is no probelm in this ... dont change that again only on the developemt i will have https"
- **Changed:**
  - ADR-015: Development is https end to end.
  - The services' `https` launch profiles serve `https://localhost:52xx`.
  - The gateway calls the services on `https://localhost:52xx` in Development (the owner's settings, kept).
  - The apps call `https://localhost:5200`.
  - The gateway test expects https in Development and http elsewhere.

### D-01.8 · 2026-11-27 · The API only through the gateway
- **Request:** "on the frontend alway need to call all the api endpoint only throught the gatway only i dont want two api endpoint has not to configute"
- **Changed:**
  - ADR-014: CORS is on the gateway only, so a browser cannot call a service port directly.
  - The admin `.env` files hold only `VITE_API_BASE_URL`.

### D-01.7 · 2026-11-27 · Sample files of the Auth API
- **Request:** "on the auth api i have some of the sample empty file are there can you check and remove that now"
- **Changed:** the empty template feature `Auth` (controller, validator, service, repository, DTO, result) is removed.

### D-01.6 · 2026-11-27 · Local database connection and password key in the Development settings
- **Request:** "you need to congiute the local database connection to the appsetting.developemet place and next is and also on the password key configuration also you need to done"
- **Changed:**
  - ADR-013: the Auth `appsettings.Development.json` holds the local `admin_portal` and `AcmeCloud_AuditLog` connections and the legacy password key and IV.
  - Pilot, Staging and Live keep placeholders.

### D-01.5 · 2026-11-27 · The database name, and the other frontends
- **Request:** "AcmeCloud_SSO => admin_portal like this i have the database use this database as it dont change any things what ever the place you have use the AcmeCloud_SSO on the documnet and other place can you check and change that to admin_portal ... on the other fronted project ... the unnessory code need to remove becaue for the admin we have on the admin frontend itself we need to have the authdication"
- **Changed:**
  - The database is named `admin_portal` everywhere (ADR-010).
  - The admin `/sso` hand-over was removed.
  - `sso-login` went back to its pages from before this phase. Head Office / Branch Office sign-in is an open item.

### D-01.4 · 2026-11-26 · The admin portal signs in by itself; attempt limit
- **Request:** "now not consider the sso project what the login you have worked that need to more to the same admin portal itself ... now dont work on the SSO frontenf and next you can start the yes add the attempt limit, then start phase 02"
- **Changed:**
  - ADR-012: admin has its own `/login` and `/forgot-password`.
  - A forgot-password code is cleared after 5 wrong attempts.

### D-01.3 · 2026-11-26 · Follow the legacy behaviour
- **Request:** "what actually on the exesing like the same need to follow this is no change in that if any change need to i will informr you so you can start the first phase"
- **Changed:**
  - The sign-in, forgot password and change password follow the legacy portal.
  - Passwords are checked with the legacy encryption (ADR-011).

### D-01.2 · 2026-11-26 · Databases
- **Request:** "admin_portal this data base is the AcmeCloud_SSO and i will give the AcmeCloud_SDB this database afterword and you can create the AcmeCloud_AuditLog"
- **Changed:**
  - ADR-010: `admin_portal` is the user and sign-in database.
  - `AcmeCloud_AuditLog` was created.
  - `AcmeCloud_SDB` will come later.

### D-01.1 · 2026-11-26 · Phases from the legacy portal
- **Request:** analyse the legacy `PortalSource` (admin part only), create the phases under `Doc/Migration/Admin/`, remove `_Template`, recheck the menus against the screenshot, and document the menus, services and endpoints and the local database.
- **Changed:** `00-Analysis` (ANALYSIS, MENU, SERVICES, DATABASE-CHECK) and phase drafts 01 to 10.

## Open (asked, not answered yet)

1. **CLAUDE.md and security-rule exceptions for ADR-013.** Asked 2026-11-27: may the "no secrets in settings" rules name the Development exception? Not answered, so the rules were not changed for it.
2. **Development settings in git.** The Auth `appsettings.Development.json` with real values is tracked by git. Decide before the next commit whether it is committed.
3. **Head Office / Branch Office sign-in.** Rebuild `sso-login` for the legacy head-office code sign-in; it needs D2 / D3 of the analysis.
4. **Rate limiting.** Add rate limiting at the gateway for the sign-in and forgot-password calls.
5. **SMS gateway.** Choose an SMS gateway for the forgot-password code.
