# Head Office Portal: Check of the Local Databases

- **Checked:** 2026-12-01, read only (`SHOW CREATE TABLE`, `information_schema`, `SELECT` without password values). Nothing was created, changed or deleted by this check.
- **Server:** MySQL 8.4.13 on the development machine, `localhost:3307`, account `root`. No password is recorded here.
- **Databases on the server:** `admin_portal`, `sdbinm`, (`AcmeCloud_AuditLog` is created by the logger), `world` and the MySQL system schemas.
- **Exception found during the check (section 7):** the AcMECloud `acme_` tables exist in `sdbinm`. They were created on 2026-12-01 at 17:23 when Claude ran `Source/Database/admin_portal/001-acme-menu.sql` against `sdbinm` at the owner's request ("update the query to this data base"). They are not part of the legacy database and are proposed for removal.

## 1. How `admin_portal` identifies the `sdbinm` head office

`admin_portal.head_office` (unique key `HEAD_OFFICE_CODE`):

| Column | Value for `sdbinm` | Meaning |
|---|---|---|
| HEAD_OFFICE_ID | 27 | |
| HEAD_OFFICE_CODE | `sdbinm` | the code typed at sign-in (legacy lower-cases it) |
| HEAD_OFFICE_NAME | Salesian Province of Chennai | shown as the organization name |
| TYPE_ID | 1 | `head_office_type` |
| STATUS | 2 | 1 Created, **2 Activated**, 3 De-activated |
| USER_CREATED_STATUS | 3 | communicated to the head office |
| HOST_NAME | set (`localhost;port=3307`, the same value in all 112 rows) | the legacy concatenates it into `server=...` |
| DB_NAME | `sdbinm` | the head office's own database |
| USERNAME | set | database account of the legacy connection |
| PASSWORD | set (plain text, value not read) | database password of the legacy connection |
| ACCOUNTING_YEAR_TYPE | 0 | Financial Year |

**Correction of the owner's finding:** the connection columns of `admin_portal.head_office` **are populated** for `sdbinm` (and for all 112 head offices: `HOST_NAME`, `DB_NAME`, `USERNAME`, `PASSWORD` non-empty, `DB_NAME = HEAD_OFFICE_CODE` in every row). The columns that are empty are the ones in **`sdbinm.head_office`** (`HOST_NAME`, `DB_NAME` empty). That is expected: the legacy builds the connection only from `admin_portal.head_office` (`SettingSystem.GetHeadOfficeDBConnection`, query `HeadOffice` "DB_CONNECTION", `Bosco.SQL/OfficeSQL/HeadOfficeSQL.cs:250-255`) and never reads them from the head-office database.

**What AcMECloud is missing is not data but configuration:** AcMECloud must not use `head_office.USERNAME` / `PASSWORD` (owner instruction, analysis D2), so the head-office database account has to come from server-side configuration (section 6 of `ANALYSIS.md`, proposed ADR-020).

## 2. Tables compared

Structure from `SHOW CREATE TABLE`. Same columns in both databases unless noted.

| Table | `admin_portal` | `sdbinm` | Differences that matter |
|---|---|---|---|
| `head_office` | PK HEAD_OFFICE_ID, unique HEAD_OFFICE_CODE, utf8mb3 | same, utf8mb4_0900_ai_ci | `sdbinm` has no NOT NULL default on CREATED_DATE |
| `user_info` | PK USER_ID, unique USER_NAME, FK ROLE_ID → `user_role` | same + NAME, GENDER, USER_PHOTO, CREATED_BY, CREATED_ON, MODIFIED_BY, MODIFIED_ON; `CREATEDBY` upper case; longer FIRSTNAME / USER_NAME / CONTACT_NO | `HEAD_OFFICE_CODE` is `utf8mb3_bin` in `admin_portal`, `utf8mb4_0900_ai_ci` in `sdbinm`; `ROLE_ID` nullable in `sdbinm` |
| `user_role` | USERROLE_ID, USERROLE (unique), ACCESSIBILITY | same | |
| `rights_user` | PK RIGHTS_ID, unique (MODULE_CODE, ACTIVITY_CODE, ROLE_ID), FK ROLE_ID | same | |
| `rights_activities` | PK ACTIVITY_ID, unique ACTIVITY_CODE | same | |
| `branch_office` | PK, unique BRANCH_OFFICE_CODE, FK HEAD_OFFICE_CODE → `head_office` | same minus THIRDPARTY_MODE / THIRDPARTY_URL; IS_SUBBRANCH tinyint | |
| `acme_menu`, `acme_menu_right`, `acme_role_menu`, `acme_role_menu_right`, view `acme_menu_activity_view` | AcMECloud's (ADR-016); FKs of `acme_role_menu(_right).ROLE_ID` → `admin_portal.user_role` | **present by mistake** (section 7) | |

Other `sdbinm` tables read by the legacy head-office sign-in and home page: `master_setting` (0 rows), `accounting_year` (0 rows), `country`, `branch_office` (0 rows), `branch_user` (0 rows, used to restrict an HO admin whose login name differs from the code). `sdbinm` also has `user_rights`, `activitiy_rights`, `project_user`, `user_project` (all 0 rows; desktop Acme.erp tables, not read by the portal sign-in).

Stored procedures and functions: **none** in either database. Views: only `acme_menu_activity_view`.

`sdbinm` holds 169 tables, but this local copy has **no business data**: 0 branches, projects, vouchers, accounting years or settings (the production `admin_portal` lists 62 branches for `sdbinm`). Enough to test sign-in; not enough to test the home page panels or any business screen.

## 3. Records

### `admin_portal`

| Table | Content |
|---|---|
| `user_info` | `admin` (role 1, active, no HO or branch code), `alex` (role 10) |
| `user_role` | 1 Admin (ACCESSIBILITY 1), 10 Business Admin (0), 11 CRM (0) |
| `rights_activities` | 17 portal activities, all ACCESSIBILITY 0 |
| `rights_user` | 19 rows (18 allowed) |
| `acme_menu` | 19 rows, **all PORTAL 0** |
| `acme_menu_right` | 22 rows |
| `acme_role_menu`, `acme_role_menu_right` | 0 rows (Admin role 1 needs none) |
| `branch_office` | 62 rows for `sdbinm` (status 2 and 3) |

### `sdbinm`

| Table | Content |
|---|---|
| `head_office` | one row: `sdbinm`, Salesian Province of Chennai, STATUS 2 |
| `user_info` | one row: USER_ID 1, USER_NAME `sdbinm`, ROLE_ID 1, **STATUS 1 (active)**, **PASSWORD_STATUS 1**, USER_TYPE 1, HEAD_OFFICE_CODE `sdbinm`, **BRANCH_CODE NULL**, e-mail present, password value 24 characters (a legacy encrypted value; not read) |
| `user_role` | one row: 1 Admin, ACCESSIBILITY 0 |
| `rights_user` | 0 rows |
| `rights_activities` | 0 rows |

## 4. Answers to the owner's questions

| # | Question | Answer |
|---|---|---|
| 1 | How `admin_portal` identifies `sdbinm` | By `head_office.HEAD_OFFICE_CODE = 'sdbinm'`; `DB_NAME = 'sdbinm'` names its database (section 1) |
| 2 | Which connection details are missing | None in the data. AcMECloud lacks a **server-side setting** for the head-office database account (host, port, user, password), because `head_office.USERNAME/PASSWORD` must not be used |
| 3 | Does the login user exist and is it active | Yes: `sdbinm.user_info` USER_NAME `sdbinm`, STATUS 1. The password itself was not checked (owner tests it) |
| 4 | Correct role | Yes: ROLE_ID 1 (Admin). The legacy lets role 1 and role 2 skip every rights check for a head-office or branch user |
| 5 | USER_TYPE, ROLE_ID, ACCESSIBILITY, HEAD_OFFICE_CODE, BRANCH_CODE | **ROLE_ID**: 1 or 2 bypass rights; others are checked through `rights_user`. **USER_TYPE** (1 Admin, 2 Branch Admin, 0 Others): only branch-scoping queries, never the menu or the sign-in. **user_role.ACCESSIBILITY** (0 portal, 1 HO, 2 BO): only the User Rights page's role list; not read at sign-in. **rights_activities.ACCESSIBILITY** (0 both, 1 HO, 2 BO): the rights query uses `IN(0,1)` for HO users. **user_info.HEAD_OFFICE_CODE**: not used by the sign-in (the code comes from the sign-in form). **BRANCH_CODE**: empty → head-office user, set → branch-office user |
| 6 | HO vs BO users | Same table, same database. Head-office code typed at sign-in + `user_info.BRANCH_CODE` empty → Head Office (`headofficemenu.sitemap`); BRANCH_CODE set → Branch Office (`branchofficemenu.sitemap`); `UserProperty.IsHeadOfficeUser` / `IsBranchOfficeUser` (`Bosco.Utility/ConfigSetting/UserProperty.cs:551-569`) |
| 7 | Do `rights_user` / `rights_activities` need records for an Admin | **No.** Role 1 (and 2) skip the menu filter (`HomeLoginMaster.Master.cs:458-479`) and the page check (`MasterBase.cs:161-199`). The rights query still runs and its result is ignored. **Empty tables are expected** for a head office whose only user is the Admin. They matter only when the head office creates other roles |
| 8 | Is the head-office registration enough | Yes for sign-in: one `admin_portal.head_office` row (any STATUS: the legacy does not check it) and the user in the head-office database. Nothing else is read at sign-in |
| 9 | Password status or activation rules | `user_info.STATUS = 1` is required (otherwise "invalid"). `PASSWORD_STATUS = 0` should force a password change, but the legacy has that redirect **commented out** on its live sign-in path, so a head-office user is never forced. There is no lockout. `head_office.STATUS` is not checked |
| 10 | Other tables, procedures, functions | No procedures or functions. Accounting year: `accounting_year WHERE STATUS=1`; when none, the legacy uses 1 April to 31 March (no failure). After sign-in the legacy reads `master_setting` (USER_ID hard-coded 1), `accounting_year` (STATUS 1), `head_office` + `country` (currency) in the head-office database, and `head_office` (STATUS 2, a connectivity check) in `admin_portal`. **No write at sign-in** (no logged history, no audit) |

## 5. Gap analysis

| Table / item | Required column or record | Why | Mandatory? | Login or menu? | How the legacy handles it |
|---|---|---|---|---|---|
| `admin_portal.head_office` | row for `sdbinm` with DB_NAME | finds the head office and its database | Mandatory | Login | present |
| Server-side head-office database setting (AcMECloud configuration, not a table) | host, port, account, password of the head-office tier (or one connection per code) | AcMECloud may not use `head_office.USERNAME/PASSWORD` | **Mandatory, missing** | Login | legacy reads them from `head_office` in plain text |
| `sdbinm.user_info` | active user, ROLE_ID, BRANCH_CODE empty | sign-in | Mandatory | Login | present |
| `sdbinm.user_role` | role 1 | role name in the session | Mandatory (LEFT JOIN: a missing role gives an empty name) | Login | present |
| `sdbinm.rights_user`, `rights_activities` | rows per role | rights of roles other than 1 and 2 | **Optional** (not needed for role 1) | Menu | empty → non-admin roles see only menu items without an activity code |
| `sdbinm.master_setting` | settings of USER_ID 1 | culture, ledger ids, report settings | Optional for sign-in; needed by business modules | Neither | empty → defaults |
| `sdbinm.accounting_year` | one row with STATUS 1 | the active financial year of the session and of every report | Optional for sign-in; **mandatory for Finance and Reports** | Neither | empty → the home page uses 1 April of this year to 31 March of the next (`HomeLogin.aspx.cs:662-666`) |
| `sdbinm.branch_office`, `branch_location`, `master_project`, vouchers | branches, projects, data | home page panels and every business screen | Optional for sign-in; mandatory for business modules | Neither | empty → empty panels |
| `admin_portal.acme_menu` PORTAL 1 | the head-office menu | AcMECloud's dynamic menu | Optional for sign-in; needed to show the menu dynamically | Menu | legacy uses the sitemap file |
| `admin_portal.acme_role_menu(_right)` for head-office roles | — | cannot hold head-office roles (FK to `admin_portal.user_role`, role ids collide) | Not usable as is | Menu | n/a (`ANALYSIS.md` section 7) |

**No data change is needed in `sdbinm` or `admin_portal` for the `sdbinm` Admin to sign in.**

### The owner's findings, checked against the legacy source (2026-12-01)

| Finding | Confirmed | Enough for sign-in? |
|---|---|---|
| `admin_portal.head_office` has `sdbinm` and its connection details | Yes; `DB_NAME = sdbinm`; status 2 | Yes. AcMECloud uses the code and `DB_NAME`, not the stored account |
| `sdbinm.user_info`: `sdbinm`, active | Yes (STATUS 1) | Yes |
| ROLE_ID 1 | Yes | Yes: the legacy grants every head-office menu to role 1 without rights rows |
| USER_TYPE 1 | Yes | Not read by sign-in or menu; only branch scoping later |
| PASSWORD_STATUS 1 | Yes | Yes: no password change is forced |
| BRANCH_CODE NULL | Yes | Yes: makes the user a **head-office** user |
| `sdbinm.user_role` Admin, ACCESSIBILITY 0 | Yes | Yes: ACCESSIBILITY is not read at sign-in (in `admin_portal` the Admin role has 1; the legacy does not care) |
| `rights_user`, `rights_activities` empty | Yes | Yes, for role 1. **Do not insert rights rows for the Admin** |
| `accounting_year`, `branch_office` empty | Yes | Yes. They are needed by the business modules, not by sign-in |
| `acme_menu` tables in both databases, PORTAL 0 only | Yes | In `admin_portal` they are AcMECloud's (ADR-016). **In `sdbinm` they should not exist** (section 7). PORTAL 1 rows are needed only for the **dynamic** menu (`MENU.md` section 4) |

**Mandatory for the sign-in:**
1. The `admin_portal.head_office` row.
2. The active user with a role in the head-office database.
3. The AcMECloud server-side head-office connection setting (not data).

**Mandatory for the menu at `localhost:5203`:** the PORTAL 1 menu catalogue (the approved seed), or a static menu (option D).

**Needed only by business modules:**
- `accounting_year`, `master_setting`, `branch_office`, `branch_location`, `branch_user`, projects, ledgers, vouchers;
- `rights_user` / `rights_activities`, when roles other than 1 and 2 exist.

## 6. Collation and encoding

`sdbinm` is utf8mb4 / `utf8mb4_0900_ai_ci` (case- and accent-insensitive comparisons of USER_NAME, as the legacy MySQL default); `admin_portal` is utf8mb3. The sign-in compares encrypted Base64 passwords with `=`: under `_ai_ci` the comparison is case-insensitive, as in the legacy. Nothing to change; recorded so the queries are not "fixed".

## 7. The `acme_` objects in `sdbinm` (to be removed, owner approval needed)

They were created on 2026-12-01 at 17:23:29 by running the ADR-016 script on `sdbinm`; ADR-016 allows them only in `admin_portal`.

**Verified on 2026-12-01 (read only):**
- **Objects:** `acme_menu` (19 rows), `acme_menu_right` (22), `acme_role_menu` (0), `acme_role_menu_right` (0), and the view `acme_menu_activity_view`.
- **Never changed since creation.** Every `acme_menu` row also exists in `admin_portal`.
- **Dependencies:** only their own foreign keys (among themselves, and to `sdbinm.user_role`). No other table, view, trigger, routine or event refers to them; `sdbinm` has no triggers, routines or events at all.
- **Nothing reads them.** On 2026-12-01 every service's `ConnString` names `admin_portal` or `AcmeCloud_SDB`, and the Auth API is back on `admin_portal` (port 3307).

The removal, with its pre-checks, backup (`mysqldump`), validation and rollback, is **operation 1 of `01-SignIn/PROPOSED-SQL.md`**. It has not been run.

`acme_config` and `acmeerp_logo` in `sdbinm` are **legacy** tables (created with the database restore at 11:01 the same day) and stay.
