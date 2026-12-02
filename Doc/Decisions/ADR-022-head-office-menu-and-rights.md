# ADR-022: The head-office menu is PORTAL 1 in `admin_portal.acme_menu`; head-office rights come from each head-office database

- **Date:** 2026-12-01
- **Decided by:** the owner (option A chosen 2026-12-01, D-HO01.3; approved 2026-12-01, D-HO01.4)
- **Status:** Accepted (2026-12-01, D-HO01.4)
- **Source:**
  - `Doc/Migration/HeadOffice/01-SignIn/DECISIONS.md` (HO-Q5, HO-Q6, HO-Q7);
  - `Doc/Migration/HeadOffice/00-Analysis/ANALYSIS.md` section 6.4 and `MENU.md`;
  - the SQL in `Doc/Migration/HeadOffice/01-SignIn/PROPOSED-SQL.md`.
- **Extends ADR-016**, and resolves the points where it conflicts.

## Context

ADR-016 keeps the menu in `admin_portal.acme_menu` (PORTAL 0/1/2) and the role rights in `acme_role_menu` / `acme_role_menu_right`. Their `ROLE_ID` has a foreign key to `admin_portal.user_role`. It also says that AcMECloud no longer reads the legacy `rights_activities` / `rights_user`, and that `001-acme-menu.sql` is the only script.

Head-office roles live in each head-office database, and their ids collide with the admin roles (role 1 = Admin in both). The legacy head-office portal:
- builds its menu from `headofficemenu.sitemap`, four levels deep;
- removes entries per head-office code with hard-coded rules (R1-R10, multi-currency);
- lets roles 1 and 2 skip every rights check;
- checks the other roles against `rights_user` of the head-office database by `ModuleCode` / `ActivityCode`.

## Decision

1. **One head-office menu for every head office**, as PORTAL 1 rows of `admin_portal.acme_menu`:
   - the legacy hierarchy and order, up to four levels;
   - each row's legacy `ModuleCode` / `ActivityCode` in two new nullable columns, `LEGACY_MODULE_CODE` and `LEGACY_ACTIVITY_CODE`.
   - No `acme_` table is created in any head-office database.
2. **The legacy per-code rules become data**: the new AcMECloud table `acme_menu_visibility`, with one row per entry and rule.
   - A rule hides the entry, or shows it only, for the head offices whose code is listed, or whose first three letters are listed, minus the listed exceptions.
   - A hidden entry hides everything under it.
   - The rules apply to every role, Admin included, before the rights, as in the legacy.
3. **Head-office rights stay where the legacy keeps them.** For a HeadOffice token, Auth reads the role from the head-office database. Then:
   - **Role 1 (Admin) and role 2 (BranchAdmin)** see every entry the rules leave, with no rights row needed (the legacy bypass).
   - **Any other role:** an entry with a legacy activity code is shown when `rights_user` of that head-office database allows it (`Rights.FetchUserRightsForMenu`, the legacy query, ACCESSIBILITY `IN(0,1)`). The legacy task fallback applies too. An entry without a code is always shown, and a folder is shown while it has a visible child.

   `acme_role_menu` and `acme_role_menu_right` stay **PORTAL 0 only**: no head-office role is ever written there.
4. **Changes to ADR-016:**
   - "AcMECloud no longer reads the legacy rights" now holds for PORTAL 0 only.
   - "The Admin role (1) is Read/Write everywhere" means the `admin_portal` role 1, and Admin tokens only.
   - The AcMECloud-owned objects gain two columns on `acme_menu` and the table `acme_menu_visibility`, created and seeded by a second idempotent script, `Source/Database/admin_portal/002-acme-menu-head-office.sql`. That is the owner's exception, like 001, run by the DBA after 001.
   - The view `acme_menu_activity_view` stays the admin portal's.
5. **Branch Office.** A user with a `BRANCH_CODE` never gets a HeadOffice session or the PORTAL 1 menu. The branch-office menu (PORTAL 2) is a later project.
6. **Pages not built yet** keep their planned route and show "Under Development" (as ADR-016).

## Consequences

- One menu change reaches every head office. Rights stay editable by the legacy portal while both systems run.
- The menu of a head office is computed from its code, its database's role and rights, and the PORTAL 1 rows. Validation query 3.3 f of `PROPOSED-SQL.md` shows what a code sees; `sdbinm` sees 124 of the 147 entries.
- **Legacy quirks are kept faithfully and reported to the owner (HO-Q19).** For example, the Books of Accounts folder shares the code `CashandBankBook`, so rule R4 hides the whole folder for SDB head offices that are not multi-currency.
- **Frontend folders.** ADR-019 is extended for the third and fourth levels: `src/modules/{module}/{sub-module}/{child}`, kebab-case of the route. This applies in the phase that builds the first such page.
