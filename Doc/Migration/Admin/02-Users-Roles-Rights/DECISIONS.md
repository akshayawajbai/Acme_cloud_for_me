# Phase Admin 02 Decisions: questions asked and the owner's answers

Every question asked of the owner while this phase was worked on, with the answer in the owner's words (quoted as written) and what it changed. Newest first. Format: `Doc/Migration/README.md`, "The phase records".

## Answered

### D-02.10 · 2026-11-27 · The pages must follow the rights; all rights for Business Admin
- **Request:** "on the User Rights with this permisson only the pages funcnality need to work now it is not work like that can you check and fix that and next is can you give all rights for the "Business Admin" for this role"
- **Changed:**
  - `Authentication/GetMyAccess`: the portals re-read the menu and rights on load, every 2 minutes and on return to the tab, so a change applies without a new sign-in.
  - Each page route needs its right (`routeAccess`); without it the page shows Access Denied.
  - Business Admin (role 10) holds Read/Write on all 19 menus and all 19 activities.
  - Checked live with the Business Admin user `alex` (HISTORY 2026-11-27).

### D-02.9 · 2026-11-27 · Rights page: buttons, role dropdown, first role
- **Request:** "readuce the footer button size it is too big and next is readuve the role drop dowm with it is too long and also buy the default you can load the first on the dropdown"
- **Changed:**
  - Form footer buttons keep the regular size (every form, not only this page).
  - The Role dropdown takes one third of the width on a large screen.
  - The first role is selected when the page opens.

### D-02.8 · 2026-11-27 · One card on the User Rights page; the menu grouped by parent
- **Request:** "page why you have have three cared that is not goof to look can you check and fix that and next is still the menu are not in the given stracure all the manu are displating stright line"
- **Changed:**
  - The page is one card: title band, role and table, Save / Cancel in the footer.
  - The menu bar shows each parent menu (User, Office, Tools, Ticketing, Help) as a dropdown of its pages. The database script had run; the fault was in the frontend grouping.

### D-02.7 · 2026-11-27 · Access choices on the rights page
- **Question:** "Access choices on the rights page: which options should each row offer, as in your image?"
- **Options:**
  - Module RW/Deny, Page RW/RO/Deny, Activity RW/Deny (recommended)
  - Read/Write / Read Only / Deny on every row
  - Read/Write / Deny on every row
- **Answer:** "Module: RW/Deny, Page: RW/RO/Deny, Activity: RW/Deny (Recommended)"
- **Changed:**
  - The access-level model: `acme_role_menu` holds 0 Deny / 1 Read Only / 2 Read/Write.
  - A module set to Deny hides its pages.
  - A Read Only page can be opened but none of its activities apply; an activity applies only on a Read/Write page.
  - The User Rights page is a table of radio groups.
  - ADR-016 was rewritten for this model.

### D-02.6 · 2026-11-27 · How the menu is stored
- **Question:** "Menu in the database: what should change about the parent menu and its submenus?"
- **Options:**
  - Store as Module > Sub Module > Activity (recommended)
  - Add a parent name column
  - Menu shows parent with submenus
- **Answer:** "Store as Module > Sub Module > Activity (Recommended)"
- **Changed:**
  - A module is a top-level menu, a sub module is a page under it, and an activity is an action on a page.
  - The "View" activity was removed: a page's level now decides whether it opens.
  - The view `acme_menu_activity_view` lists the tree by name.

### D-02.5 · 2026-11-27 · The menu rows
- **Question:** "How should the first menu rows be filled?" Options: from the legacy menu list (recommended), only the built pages, the owner gives the list.
- **Answer:** "we need to have the manu submanu and upto the access rights we need to maintan on the database can you check and do this porcess"
- **Changed:** the full admin portal menu from the legacy portal and the Acme ERP prototype, seeded in `Source/Database/admin_portal/001-acme-menu.sql`: Home; User; Office; Tools; Ticketing; Help. A page not built yet shows "Under Development".

### D-02.4 · 2026-11-27 · Who the menu rights are given to
- **Question:** "Who should the menu rights be given to?" Options: per role (recommended), per user, per role plus per-user extras.
- **Answer:** "Per role (Recommended)"
- **Changed:** the rights are held per role (`acme_role_menu`, `acme_role_menu_right`).

### D-02.3 · 2026-11-27 · Where the menu tables are created
- **Question:** "Dynamic menu: where should the new menu table(s) be created? Your rules (ADR-007) say admin_portal is the existing system's database and must never be changed."
- **Options:**
  - a new AcMECloud database (recommended)
  - inside admin_portal
  - inside AcmeCloud_AuditLog
- **Answer:** "you can create the table on the admin_portal itself"
- **Changed:**
  - ADR-016: AcMECloud's own `acme_` tables live inside `admin_portal`. This is the only exception to ADR-007 and to "no SQL script in the repository".
  - The script is `Source/Database/admin_portal/001-acme-menu.sql`.

### D-02.2 · 2026-11-26 · Reset Password e-mail
- **Question:** whether Reset Password keeps the legacy e-mail with the new password in plain text, or changes to a reset link.
- **Answer:** "Keep the legacy (Recommended)"
- **Changed:** Reset Password mails the new password, as the legacy does (`MailContents.LegacyPasswordReset`).

### D-02.1 · 2026-11-26 · The service of the phase
- **Question:** which service builds the user, role and rights screens: Auth (it already holds `admin_portal`) or Administration (as the phase document planned).
- **Answer:** "Auth service (Recommended)"
- **Changed:** ADR-012: phase Admin 02 is built in the Auth service.

### D-02.0 · 2026-11-26 · Continue with this phase
- **Request:** "continue with the phase 02"

## Open (asked, not answered yet)

From `LOG.md` section 5, asked 2026-11-26:

1. **Limit user actions to the caller's own users?**
   - Recommended: yes, before any other role gets the User page rights.
   - Business Admin now holds them; see `SUMMARY.md`.
2. **Limit role actions and block self-escalation?** A role holding User Rights could give itself every right.
3. **Refuse deactivating user 1 or yourself?**
4. **Require the current password to change your own e-mail in My Profile?**
5. **Enforce the forced password change on the server?**
6. **Page the user list on the server when it grows?**
7. **Keep `SMTPMailConfig:CCMailId` empty for Auth?** Recommended: keep it empty.
8. **Accept or unify the two legacy password rules?**
