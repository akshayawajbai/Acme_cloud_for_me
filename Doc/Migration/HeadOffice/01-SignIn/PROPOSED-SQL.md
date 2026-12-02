# Phase HeadOffice 01: Proposed SQL (for the owner's approval; nothing here has been run)

- **Date:** 2026-12-01, revised the same day after the owner's review (D-HO01.3). Written by Claude for review.
- **Approval:** none of these statements runs until the owner approves this document (HO-Q13). Each operation is approved and run on its own, in the order 1, 2, 3.
- **Rule:**
  - `admin_portal` and the head-office databases are used as they are (ADR-007).
  - Operations 2 and 3 touch **only AcMECloud's own `acme_` objects in `admin_portal`** (ADR-016, extended by the proposed ADR-022).
  - Operation 1 removes the `acme_` objects created in `sdbinm` by mistake.
  - No legacy table, column, row, procedure or function is changed.
  - No rights row is inserted, in any database.
- **Where it ends up:** after approval, operations 2 and 3 become `Source/Database/admin_portal/002-acme-menu-head-office.sql`. That is one idempotent script, run by the DBA on each `admin_portal` after `001-acme-menu.sql`. Operation 1 is a one-off on the local `sdbinm`.
- **Dry run (HO-Q17, approved):** every operation, its validations, a second run and both rollbacks passed in the temporary database `acme_dryrun_ho01_20261201` (section "Dry run results"). **Nothing has run on `admin_portal` or `sdbinm`**: each operation waits for the owner's confirmation (D-HO01.4).
- **Owner's numbering (D-HO01.4):** 1 = the dry run, 2 = this document's operation 1 (`sdbinm` clean-up), 3 = operation 2 (central tables), 4 = operation 3 (the PORTAL 1 menu); the database account is the section "Head-office database account".
- **Backups:** go to a folder outside the repository, for example `D:\AcMECloudBackup\`. Never commit a dump. `mysqldump` asks for the password; never write it on the command line or in a file.

## Executed (2026-12-01, owner approval D-HO01.5)

Each operation ran on its own, after its pre-checks (backup SHA-256, target objects, baseline), and was then validated:

| Operation | Target | Pre-check | Result |
|---|---|---|---|
| 1 Remove the `acme_` objects | `sdbinm` | backup hash matches; 5 objects, unchanged since the backup; no outside reference | 0 left; `acme_config` and `acmeerp_logo` kept; 169 -> 164 tables; the `sdbinm` user unchanged |
| 2 Central tables | `admin_portal` | backup hash matches; columns and table absent; PORTAL 0 19 / 41074962273, rights 22 / 61363140110 | columns varchar(45) nullable; `acme_menu_visibility` with its FK; 21 -> 22 tables; checksums unchanged |
| 3 Head-office menu and rules | `admin_portal` | PORTAL 1 empty | 147 (10 / 43 / 86 / 8), 120 pages / 27 folders, 56 rules on 42 entries, SDBINM 124 visible, no rights or role rows, PORTAL 0 unchanged, **0 differences from the legacy sitemap** |
| Account `acme_ho_auth` | server | did not exist | 6 grants as below; reads `sdbinm` over TLSv1.3; denied on `admin_portal`, denied DELETE, denied other columns |

The temporary databases were dropped afterwards. The backups stay in `D:\AcMECloudBackup\`.

## Dry run results (2026-12-01)

Run in `acme_dryrun_ho01_20261201`, a new database holding copies of `admin_portal.user_role` and the five `acme_` objects (19 PORTAL 0 menus, 22 activities). The SQL blocks of this document were run unchanged, except that the database name was replaced. A guard refused any statement still naming `admin_portal` or `sdbinm`.

| Check | Result |
|---|---|
| Operation 2 (2.3) and operation 3 (3.1, 3.2) syntax | ran without error |
| New columns (2.4) | `LEGACY_MODULE_CODE`, `LEGACY_ACTIVITY_CODE`, varchar(45), nullable |
| `acme_menu_visibility` | created with its unique key and its foreign key (ON DELETE CASCADE) |
| Foreign keys | a rule for a missing menu, an entry under a missing parent, and a duplicate `(PORTAL, MENU_CODE)` were all **refused** |
| Count | **147** PORTAL 1 entries: level 1 10, level 2 43, level 3 86, level 4 8 |
| Pages / folders | 120 / 27 (every routeless entry has children) |
| Codes | 147 unique, longest 58 characters |
| Hierarchy, order, titles, legacy ModuleCode / ActivityCode | compared node by node with the legacy `headofficemenu.sitemap` (Change Password left out): **0 differences** |
| Visibility rules | **56** rows (40 rules) on 42 entries |
| What SDBINM sees (3.3 f) | **124 visible**, 23 hidden |
| Activities and role rows for PORTAL 1 | 0 and 0 |
| PORTAL 0 | 19 menus and 22 activities, checksums identical before, after, after a second run, after the rollbacks and after the re-apply |
| Second run (idempotency) | all validations identical, still 147 entries and 56 rule rows |
| Rollback 3.4 | four passes empty PORTAL 1 (remaining 27, 3, 1, 0), and the rule rows go with them |
| Rollback 2.5 | columns and table removed |
| Re-apply after rollback | validations identical |

**Incident during the dry run.**
- The first extraction rewrote `admin_portal.` but not the back-quoted `` `admin_portal`. ``. So the two statements of rollback 2.5 were sent to the real `admin_portal`:
  - `DROP TABLE IF EXISTS` on a table that does not exist there: a no-op.
  - `ALTER TABLE ... DROP COLUMN` on columns that do not exist there: refused with error 1091.
- Checked straight away: `admin_portal` is unchanged. It has the same five `acme_` objects with their 2026-11-30 creation and update times, the same 13 columns on `acme_menu`, the same PORTAL 0 counts and checksums, no PORTAL 1 row, and 21 tables.
- The extraction was then corrected and given a guard. The rollback was repeated in the dry-run database.

**Restore check of the `sdbinm` backup:** `acme_restorecheck_sdbinm_20261201` (operation 1.2).

**Both temporary databases are kept** until the owner says they may be dropped:
- `acme_dryrun_ho01_20261201`
- `acme_restorecheck_sdbinm_20261201`

They hold copies of the `acme_` menu tables and `user_role` only.

## Operation 1: remove the `acme_` objects created in `sdbinm` by mistake (HO-Q10)

### 1.1 Pre-checks (read only; results of 2026-12-01)

```sql
-- a) What exists (expected: acme_menu, acme_menu_right, acme_role_menu, acme_role_menu_right, view acme_menu_activity_view,
--    all created 2026-12-01 17:23:29; acme_config and acmeerp_logo are legacy tables and are NOT part of this operation).
SELECT TABLE_NAME, TABLE_TYPE, CREATE_TIME, UPDATE_TIME
FROM information_schema.TABLES
WHERE TABLE_SCHEMA = 'sdbinm' AND (TABLE_NAME LIKE 'acme\_menu%' OR TABLE_NAME LIKE 'acme\_role\_menu%');

-- b) Nothing outside these objects references them (result: only their own FKs among themselves and to user_role).
SELECT TABLE_NAME, CONSTRAINT_NAME, REFERENCED_TABLE_NAME
FROM information_schema.KEY_COLUMN_USAGE
WHERE REFERENCED_TABLE_SCHEMA = 'sdbinm'
  AND (REFERENCED_TABLE_NAME LIKE 'acme\_menu%' OR REFERENCED_TABLE_NAME LIKE 'acme\_role\_menu%');
SELECT TABLE_NAME FROM information_schema.VIEWS
WHERE TABLE_SCHEMA = 'sdbinm' AND (VIEW_DEFINITION LIKE '%acme\_menu%' OR VIEW_DEFINITION LIKE '%acme\_role\_menu%');  -- only acme_menu_activity_view
SELECT COUNT(*) FROM information_schema.TRIGGERS WHERE TRIGGER_SCHEMA = 'sdbinm';   -- 0
SELECT COUNT(*) FROM information_schema.ROUTINES WHERE ROUTINE_SCHEMA = 'sdbinm';   -- 0
SELECT COUNT(*) FROM information_schema.EVENTS   WHERE EVENT_SCHEMA   = 'sdbinm';   -- 0

-- c) Their data (result: 19 / 22 / 0 / 0 rows, never modified, every acme_menu row also in admin_portal).
SELECT (SELECT COUNT(*) FROM sdbinm.acme_menu) AS menus, (SELECT COUNT(*) FROM sdbinm.acme_menu_right) AS rights,
       (SELECT COUNT(*) FROM sdbinm.acme_role_menu) AS role_menus, (SELECT COUNT(*) FROM sdbinm.acme_role_menu_right) AS role_rights,
       (SELECT MAX(MODIFIED_ON) FROM sdbinm.acme_menu) AS last_modified;
SELECT COUNT(*) AS only_in_sdbinm FROM sdbinm.acme_menu s
LEFT JOIN admin_portal.acme_menu a ON a.PORTAL = s.PORTAL AND a.MENU_CODE = s.MENU_CODE WHERE a.MENU_ID IS NULL;  -- 0

-- d) Table count before (result: 169, views included).
SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA = 'sdbinm';
```

No AcMECloud setting points at `sdbinm` on 2026-12-01: every service's `ConnString` names `admin_portal` or `AcmeCloud_SDB`. So no running code reads these objects.

### 1.2 Backup (from a command prompt; asks for the password)

```powershell
New-Item -ItemType Directory -Force D:\AcMECloudBackup | Out-Null
& "C:\Program Files\MySQL\MySQL Server 8.4\bin\mysqldump.exe" -h localhost -P 3307 -u root -p --single-transaction --no-tablespaces `
  --result-file=D:\AcMECloudBackup\sdbinm-acme-objects-20261201.sql `
  sdbinm acme_menu acme_menu_right acme_role_menu acme_role_menu_right acme_menu_activity_view
```

Check that the file holds the four `CREATE TABLE` statements, the view and the 41 `INSERT` rows before going on.

**Done 2026-12-01:**
- **File:** `D:\AcMECloudBackup\sdbinm-acme-objects-20261201.sql`, 12 515 bytes. Its SHA-256 is in the `.sha256` file beside it.
- **Content:** four `CREATE TABLE`, the view, the `INSERT`s of `acme_menu` and `acme_menu_right`, and "Dump completed".
- **Restored** into the new database `acme_restorecheck_sdbinm_20261201`: 19 / 22 / 0 / 0 rows, the same `acme_menu` checksum as `sdbinm`, four tables and the view.
- **Dependencies rechecked just before the request for confirmation:**
  - no reference from any other table or view;
  - no trigger, routine or event in `sdbinm`;
  - no write since 17:23:29;
  - 169 tables.

### 1.3 Remove

```sql
-- Run on sdbinm only. The view first, then the tables, children before parents.
DROP VIEW  IF EXISTS `sdbinm`.`acme_menu_activity_view`;
DROP TABLE IF EXISTS `sdbinm`.`acme_role_menu_right`;
DROP TABLE IF EXISTS `sdbinm`.`acme_role_menu`;
DROP TABLE IF EXISTS `sdbinm`.`acme_menu_right`;
DROP TABLE IF EXISTS `sdbinm`.`acme_menu`;
```

### 1.4 Validate

```sql
SELECT COUNT(*) AS left_over FROM information_schema.TABLES
WHERE TABLE_SCHEMA = 'sdbinm' AND (TABLE_NAME LIKE 'acme\_menu%' OR TABLE_NAME LIKE 'acme\_role\_menu%');   -- expected 0
SELECT TABLE_NAME FROM information_schema.TABLES
WHERE TABLE_SCHEMA = 'sdbinm' AND TABLE_NAME IN ('acme_config', 'acmeerp_logo');                             -- expected both (legacy)
SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA = 'sdbinm';                                 -- expected 164
SELECT USER_NAME, STATUS, ROLE_ID FROM sdbinm.user_info WHERE USER_NAME = 'sdbinm';                           -- unchanged
```

### 1.5 Rollback

```powershell
Get-Content D:\AcMECloudBackup\sdbinm-acme-objects-20261201.sql | & "C:\Program Files\MySQL\MySQL Server 8.4\bin\mysql.exe" -h localhost -P 3307 -u root -p sdbinm
```

## Operation 2: AcMECloud-owned central menu tables in `admin_portal` (HO-Q5, HO-Q6; ADR-022)

These changes are made:

- **`acme_menu` gets two nullable columns**, `LEGACY_MODULE_CODE` and `LEGACY_ACTIVITY_CODE`. They hold the legacy `ModuleCode` / `ActivityCode` of a head-office entry. Auth uses them to check the legacy `rights_user` of the head-office database for roles other than 1 and 2, and to apply the visibility rules. PORTAL 0 rows keep NULL.
- **A new table, `acme_menu_visibility`**, holds the legacy per-head-office menu rules as data (`MENU.md` section 2).
  - One row per menu entry and rule.
  - A rule **hides** the entry (EFFECT 0) or **shows it only** (EFFECT 1) when the head office matches.
  - A head office matches when its code is in `HEAD_OFFICE_CODES`, or its first three letters are in `HEAD_OFFICE_PREFIXES`, and its code is not in `EXCEPT_HEAD_OFFICE_CODES`.
  - A hidden entry hides everything under it, as the legacy does.
  - The rules apply to every role, the Admin included, before the rights.
- **Not changed:** `acme_menu_right`, `acme_role_menu`, `acme_role_menu_right`, every PORTAL 0 row, the view.
  - The view `acme_menu_activity_view` stays the admin portal's two-level view. It is not used for PORTAL 1.
  - No existing query reads `acme_menu` with `SELECT *` (checked in every `QueryText.cs`), so the new columns change no existing result.

### 2.1 Backup

```powershell
& "C:\Program Files\MySQL\MySQL Server 8.4\bin\mysqldump.exe" -h localhost -P 3307 -u root -p --single-transaction --no-tablespaces `
  --result-file=D:\AcMECloudBackup\admin_portal-acme-before-002-20261201.sql `
  admin_portal acme_menu acme_menu_right acme_role_menu acme_role_menu_right acme_menu_activity_view
```

**Done 2026-12-01:** `D:\AcMECloudBackup\admin_portal-acme-before-002-20261201.sql`, 12 532 bytes. Its SHA-256 is beside it. It holds four `CREATE TABLE`, the view and "Dump completed".

### 2.2 Pre-check: snapshot of PORTAL 0 (keep the output; operation 3 compares with it)

```sql
SELECT COUNT(*) AS menus, SUM(CRC32(CONCAT_WS('|', MENU_ID, IFNULL(PARENT_MENU_ID,''), MENU_CODE, TITLE, IFNULL(ROUTE_PATH,''), IFNULL(ICON,''), SORT_ORDER, STATUS))) AS checksum
FROM admin_portal.acme_menu WHERE PORTAL = 0;                                      -- 2026-12-01: 19 menus, checksum 41074962273
SELECT COUNT(*) AS rights, SUM(CRC32(CONCAT_WS('|', MENU_RIGHT_ID, MENU_ID, RIGHT_CODE, TITLE, SORT_ORDER, STATUS))) AS checksum
FROM admin_portal.acme_menu_right;                                                 -- 2026-12-01: 22 rights, checksum 61363140110
SELECT (SELECT COUNT(*) FROM admin_portal.acme_role_menu) AS role_menus, (SELECT COUNT(*) FROM admin_portal.acme_role_menu_right) AS role_rights;
```

### 2.3 Change

```sql
-- Run on admin_portal. Idempotent (MySQL 8.4 has no ADD COLUMN IF NOT EXISTS: the check goes through information_schema).
SET @has_col := (SELECT COUNT(*) FROM information_schema.COLUMNS
                 WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'acme_menu' AND COLUMN_NAME = 'LEGACY_MODULE_CODE');
SET @ddl := IF(@has_col = 0,
  'ALTER TABLE `acme_menu`
     ADD COLUMN `LEGACY_MODULE_CODE` varchar(45) DEFAULT NULL COMMENT ''Head office (PORTAL 1): the legacy ModuleCode of this entry (rights_user, visibility rules)'' AFTER `STATUS`,
     ADD COLUMN `LEGACY_ACTIVITY_CODE` varchar(45) DEFAULT NULL COMMENT ''Head office (PORTAL 1): the legacy ActivityCode of this entry'' AFTER `LEGACY_MODULE_CODE`',
  'SELECT 1');
PREPARE stmt FROM @ddl;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

CREATE TABLE IF NOT EXISTS `acme_menu_visibility` (
  `MENU_VISIBILITY_ID` int unsigned NOT NULL AUTO_INCREMENT,
  `MENU_ID` int unsigned NOT NULL,
  `RULE_CODE` varchar(10) NOT NULL COMMENT 'The legacy rule it reproduces (R1A..R10H, S1..S7; Doc/Migration/HeadOffice/00-Analysis/MENU.md section 2)',
  `EFFECT` int unsigned NOT NULL COMMENT '0-Hide when the head office matches, 1-Show only when the head office matches',
  `HEAD_OFFICE_CODES` varchar(500) DEFAULT NULL COMMENT 'Comma list of head-office codes, upper case',
  `HEAD_OFFICE_PREFIXES` varchar(100) DEFAULT NULL COMMENT 'Comma list of the first three letters of head-office codes, upper case',
  `EXCEPT_HEAD_OFFICE_CODES` varchar(500) DEFAULT NULL COMMENT 'Comma list of head-office codes that never match, upper case',
  PRIMARY KEY (`MENU_VISIBILITY_ID`),
  UNIQUE KEY `UQ_acme_menu_visibility_menu_rule` (`MENU_ID`, `RULE_CODE`),
  CONSTRAINT `FK_acme_menu_visibility_menu` FOREIGN KEY (`MENU_ID`) REFERENCES `acme_menu` (`MENU_ID`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='AcMECloud: which head offices see a menu entry (the legacy per-code menu rules)';
```

### 2.4 Validate

```sql
SELECT COLUMN_NAME, COLUMN_TYPE, IS_NULLABLE FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = 'admin_portal' AND TABLE_NAME = 'acme_menu' AND COLUMN_NAME LIKE 'LEGACY\_%';     -- 2 rows, varchar(45), YES
SELECT COUNT(*) FROM admin_portal.acme_menu WHERE LEGACY_MODULE_CODE IS NOT NULL OR LEGACY_ACTIVITY_CODE IS NOT NULL;  -- 0 before operation 3
SHOW CREATE TABLE admin_portal.acme_menu_visibility;
-- and re-run 2.2: the PORTAL 0 counts and checksums are unchanged (the checksum lists the old columns only).
```

### 2.5 Rollback (only after operation 3 is rolled back)

```sql
DROP TABLE IF EXISTS `admin_portal`.`acme_menu_visibility`;
ALTER TABLE `admin_portal`.`acme_menu` DROP COLUMN `LEGACY_ACTIVITY_CODE`, DROP COLUMN `LEGACY_MODULE_CODE`;
```

Or restore the backup of 2.1.

## Operation 3: the head-office menu, PORTAL 1 (HO-Q5, HO-Q6, HO-Q7)

- **Source:** the legacy `headofficemenu.sitemap` of the owner's copy, through `00-Analysis/MENU.md` section 1. The script is generated from that table, so the two cannot drift.
- **What is inserted:** **147 entries**: Home, 9 main menus, 43 submenus, 86 child menus, 8 fourth-level entries.
  - The sitemap order is kept, as `SORT_ORDER` within each parent.
  - The hierarchy is kept through `PARENT_MENU_ID`, found by code, up to four levels.
- **Why 147 and not 148:**
  - The sitemap has 148 nodes: the root "Home" and 147 below it.
  - Home is inserted (as in the admin portal, a top-level page).
  - **Users > Change Password is not**: in AcMECloud it is in the profile menu of the header, as in the admin portal (ADR-016). In the legacy it has no ModuleCode / ActivityCode and is always shown.
  - If the owner wants it in the Users menu as well, it is one more row (`Users.ChangePassword`, route `/change-password`, no legacy code) and the count becomes 148.
- **Codes:**
  - `MENU_CODE` follows the proposed route: `Data.FinanceMasters.Ledger` for `/data/finance-masters/ledger`. Codes are unique within PORTAL 1 and at most 58 characters (the column holds 60).
  - Folders have no route.
  - The SAP variants get their own route ending `-sap`.
- **Legacy pair:** each entry carries the sitemap's `ModuleCode` / `ActivityCode`, folders included. The legacy rules and rights match on them.
- **Visibility rules:** 40 rule definitions (R1A to R10H and S1 to S7, `MENU.md` section 2) are attached by matching the legacy codes, as the legacy matches them. That gives **56 rows**.
  - Two legacy rules are not seeded because no menu entry carries their code: `BUDGETNEWINM` and module `INMPDOPROJECTREPORTS`. The same holds for `SUBSIDY`, `ReportFinalAnalysis` and `BudgetActualBalance`.
  - The multi-currency list is the legacy hard-coded list of 10 codes.
- **Not inserted:**
  - no `acme_menu_right` (each page's activities come with the phase that builds the page);
  - no `acme_role_menu` or `acme_role_menu_right` (head-office role rights come from each head-office database; roles 1 and 2 see everything);
  - no `rights_user` or `rights_activities` row in any head-office database.
- **Idempotent:** menus are inserted or updated by (PORTAL, MENU_CODE), rules by (MENU_ID, RULE_CODE). Running it again changes nothing. PORTAL 0 rows are never touched: every statement filters or inserts `PORTAL = 1`.

### 3.1 Insert the menu

```sql
-- Run on admin_portal, after operation 2.
-- Level 1: the main menus (and Home, a top-level page)
INSERT INTO `acme_menu` (`PARENT_MENU_ID`, `PORTAL`, `MENU_CODE`, `TITLE`, `ROUTE_PATH`, `ICON`, `SORT_ORDER`, `LEGACY_MODULE_CODE`, `LEGACY_ACTIVITY_CODE`)
VALUES
  (NULL, 1, 'Home', 'Home', '/', 'House', 1, NULL, NULL),
  (NULL, 1, 'Users', 'Users', NULL, 'Users', 2, 'User', 'UserView'),
  (NULL, 1, 'Office', 'Office', NULL, 'Building', 3, 'Office', 'BranchOfficeView'),
  (NULL, 1, 'Data', 'Data', NULL, 'Database', 4, 'Data', 'LegalEntityView'),
  (NULL, 1, 'Budget', 'Budget', NULL, 'Wallet', 5, 'BudgetINM', 'BudgetINM'),
  (NULL, 1, 'Monitor', 'Monitor', NULL, 'Activity', 6, 'Monitor', 'Monitor'),
  (NULL, 1, 'Reports', 'Reports', NULL, 'FileText', 7, 'ReportAbstract', 'MonthlyAbstract'),
  (NULL, 1, 'Tools', 'Tools', NULL, 'Settings', 8, 'Tools', 'SoftwareDownload'),
  (NULL, 1, 'Ticketing', 'Ticketing', NULL, 'Ticket', 9, 'TroubleTicket', 'TicketView'),
  (NULL, 1, 'Help', 'Help', NULL, 'BookOpen', 10, 'Help', 'Help')
AS new
ON DUPLICATE KEY UPDATE `TITLE` = new.`TITLE`, `ROUTE_PATH` = new.`ROUTE_PATH`, `ICON` = new.`ICON`, `SORT_ORDER` = new.`SORT_ORDER`,
  `LEGACY_MODULE_CODE` = new.`LEGACY_MODULE_CODE`, `LEGACY_ACTIVITY_CODE` = new.`LEGACY_ACTIVITY_CODE`;

-- Level 2: the parent is found by its code
INSERT INTO `acme_menu` (`PARENT_MENU_ID`, `PORTAL`, `MENU_CODE`, `TITLE`, `ROUTE_PATH`, `ICON`, `SORT_ORDER`, `LEGACY_MODULE_CODE`, `LEGACY_ACTIVITY_CODE`)
SELECT parent.`MENU_ID`, 1, sub.code, sub.title, sub.route, NULL, sub.sort_order, sub.legacy_module, sub.legacy_activity
FROM (
  VALUES
    ROW('Users', 'Users.User', 'User', '/users/user', 1, 'User', 'UserView'),
    ROW('Users', 'Users.UserRole', 'User Role', '/users/user-role', 2, 'User', 'UserRoleView'),
    ROW('Users', 'Users.UserRights', 'User Rights', '/users/user-rights', 3, 'User', 'UserRights'),
    ROW('Office', 'Office.BranchOffice', 'Branch Office', '/office/branch-office', 1, 'Office', 'BranchOfficeView'),
    ROW('Office', 'Office.BranchLocation', 'Branch Location', '/office/branch-location', 2, 'Office', 'BranchLocationView'),
    ROW('Office', 'Office.RefreshLedgerBalance', 'Refresh Ledger Balance', '/office/refresh-ledger-balance', 3, 'Office', 'RefreshBalance'),
    ROW('Data', 'Data.FinanceMasters', 'Finance Masters', NULL, 1, 'Data', 'LegalEntityView'),
    ROW('Data', 'Data.StatutoryMasters', 'Statutary Masters', NULL, 2, 'Data', 'GoverningMemberView'),
    ROW('Data', 'Data.Mapping', 'Mapping', NULL, 3, 'Data', 'GoverningMemberView'),
    ROW('Data', 'Data.Vouchers', 'Vouchers', NULL, 4, 'Data', 'VoucherView'),
    ROW('Data', 'Data.Budget', 'Budget', NULL, 5, 'Data', 'Budget'),
    ROW('Data', 'Data.Settings', 'Settings', NULL, 6, 'Data', 'SETTINGS'),
    ROW('Budget', 'Budget.BudgetApproved', 'Budget Approved', '/budget/budget-approved', 1, 'BudgetINM', 'BudgetINM'),
    ROW('Monitor', 'Monitor.ProjectDetails', 'Project Details', '/monitor/project-details', 1, 'ProjectDetails', 'ProjectDetails'),
    ROW('Reports', 'Reports.Masters', 'Masters', NULL, 1, 'ReportMasters', 'HeadOfficeLedgers'),
    ROW('Reports', 'Reports.Abstract', 'Abstract', NULL, 2, 'ReportAbstract', 'MonthlyAbstract'),
    ROW('Reports', 'Reports.BankActivities', 'Bank Activities', NULL, 3, 'ReportBankActivities', 'BankBalanceStatement'),
    ROW('Reports', 'Reports.BooksOfAccounts', 'Books of Accounts', NULL, 4, 'ReportBookofAccounts', 'CashandBankBook'),
    ROW('Reports', 'Reports.FinalAccounts', 'Final Accounts', NULL, 5, 'ReportFinalAccounts', 'AccountsTrialBalance'),
    ROW('Reports', 'Reports.BranchAnalysis', 'Branch Analysis', NULL, 6, 'ReportFinalAccounts', 'AccountsTrialBalance'),
    ROW('Reports', 'Reports.ForeignContribution', 'Foreign Contribution', NULL, 7, 'ReportForeignContribution', 'FCPurpose'),
    ROW('Reports', 'Reports.Budget', 'Budget', NULL, 8, 'FinalBudgetData', 'BudgetDetails'),
    ROW('Reports', 'Reports.Generalate', 'Generalate Reports', NULL, 9, 'REPORTGENERALATE', 'REPORTGENERALATE'),
    ROW('Reports', 'Reports.AnnualReports', 'Annual Reports', NULL, 10, 'GeneralateAnnualReports', 'GeneralateAnnualReports'),
    ROW('Tools', 'Tools.DownloadProduct', 'Download Product', '/tools/download-product', 1, 'Tools', 'SoftwareDownload'),
    ROW('Tools', 'Tools.DownloadKey', 'Download Key', '/tools/download-key', 2, 'Tools', 'DownloadLicenseKey'),
    ROW('Tools', 'Tools.DownloadMaster', 'Download Master', '/tools/download-master', 3, 'Tools', 'DownloadMasterData'),
    ROW('Tools', 'Tools.DownloadTemplate', 'Download Template', '/tools/download-template', 4, 'Tools', 'DownloadTemplate'),
    ROW('Tools', 'Tools.UploadVoucher', 'Upload Voucher (Off-line) and Status', '/tools/upload-voucher', 5, 'Tools', 'UploadVoucherFile'),
    ROW('Tools', 'Tools.Message', 'Message', '/tools/message', 6, 'Tools', 'SendMessage'),
    ROW('Tools', 'Tools.AcmeErpBackup', 'Acme.erp Backup', '/tools/acme-erp-backup', 7, 'Tools', 'acmeerpBackup'),
    ROW('Tools', 'Tools.AcmeErpBackup201523', 'Acme.erp Backup 2015-23', '/tools/acme-erp-backup-2015-23', 8, 'Tools', 'ACMEERPBACKUPOLD'),
    ROW('Tools', 'Tools.AcmeErpBackupMsAccess', 'Acme.erp Backup-Ms Access', '/tools/acme-erp-backup-ms-access', 9, 'Tools', 'ACMEERPBACKUPMS'),
    ROW('Tools', 'Tools.AcmeErpBranchReports', 'Acme.erp Branch Reports', '/tools/acme-erp-branch-reports', 10, 'Tools', 'acmeerpbranchreports'),
    ROW('Tools', 'Tools.BranchGraceDays', 'Branch Grace Days (Locking)', '/tools/branch-grace-days', 11, 'Tools', 'VOUCHERLOCK'),
    ROW('Tools', 'Tools.BranchLoggedHistory', 'Branch Logged History', '/tools/branch-logged-history', 12, 'Tools', 'BranchLoggedHistory'),
    ROW('Tools', 'Tools.BranchLocationLoggedHistory', 'Branch Location Logged History', '/tools/branch-location-logged-history', 13, 'Tools', 'BranchLocationLoggedHistory'),
    ROW('Tools', 'Tools.ImportMasters', 'Import Masters', '/tools/import-masters', 14, 'Tools', 'ImportMasterData'),
    ROW('Tools', 'Tools.ImportBranches', 'Import Branches', '/tools/import-branches', 15, 'Tools', 'ImportBranches'),
    ROW('Tools', 'Tools.Country', 'Country', '/tools/country', 16, 'Data', 'CountryView'),
    ROW('Tools', 'Tools.State', 'State', '/tools/state', 17, 'Data', 'StateView'),
    ROW('Ticketing', 'Ticketing.PostTicket', 'Post Ticket', '/post-ticket', 1, 'TroubleTicket', 'TrackTicket'),
    ROW('Help', 'Help.UserManual', 'User Manual', '/user-manual', 1, 'Help', 'UserManual')
) AS sub (parent_code, code, title, route, sort_order, legacy_module, legacy_activity)
JOIN `acme_menu` parent ON parent.`PORTAL` = 1 AND parent.`MENU_CODE` = sub.parent_code
ON DUPLICATE KEY UPDATE `PARENT_MENU_ID` = VALUES(`PARENT_MENU_ID`), `TITLE` = VALUES(`TITLE`), `ROUTE_PATH` = VALUES(`ROUTE_PATH`),
  `SORT_ORDER` = VALUES(`SORT_ORDER`), `LEGACY_MODULE_CODE` = VALUES(`LEGACY_MODULE_CODE`), `LEGACY_ACTIVITY_CODE` = VALUES(`LEGACY_ACTIVITY_CODE`);

-- Level 3: the parent is found by its code
INSERT INTO `acme_menu` (`PARENT_MENU_ID`, `PORTAL`, `MENU_CODE`, `TITLE`, `ROUTE_PATH`, `ICON`, `SORT_ORDER`, `LEGACY_MODULE_CODE`, `LEGACY_ACTIVITY_CODE`)
SELECT parent.`MENU_ID`, 1, sub.code, sub.title, sub.route, NULL, sub.sort_order, sub.legacy_module, sub.legacy_activity
FROM (
  VALUES
    ROW('Data.FinanceMasters', 'Data.FinanceMasters.AccountingPeriod', 'Accounting Period', '/data/finance-masters/accounting-period', 1, 'Data', 'AccountingPeriod'),
    ROW('Data.FinanceMasters', 'Data.FinanceMasters.LedgerGroup', 'Ledger Group', '/data/finance-masters/ledger-group', 2, 'Data', 'LedgerGroupView'),
    ROW('Data.FinanceMasters', 'Data.FinanceMasters.Ledger', 'Ledger', '/data/finance-masters/ledger', 3, 'Data', 'LedgerView'),
    ROW('Data.FinanceMasters', 'Data.FinanceMasters.ProjectCategory', 'Project Category', '/data/finance-masters/project-category', 4, 'Data', 'ProjectCategoryView'),
    ROW('Data.FinanceMasters', 'Data.FinanceMasters.Project', 'Project', '/data/finance-masters/project', 5, 'Data', 'ProjectView'),
    ROW('Data.FinanceMasters', 'Data.FinanceMasters.FcPurpose', 'FC Purpose', '/data/finance-masters/fc-purpose', 6, 'Data', 'FCPurposeView'),
    ROW('Data.FinanceMasters', 'Data.FinanceMasters.GeneralateLedgerGroup', 'Generalate Ledger Group', '/data/finance-masters/generalate-ledger-group', 7, 'Data', 'GeneralateLedgerGroup'),
    ROW('Data.FinanceMasters', 'Data.FinanceMasters.LockVouchers', 'Lock Vouchers', '/data/finance-masters/lock-vouchers', 8, 'Data', 'LockVoucherView'),
    ROW('Data.StatutoryMasters', 'Data.StatutoryMasters.LegalEntity', 'Legal Entity', '/data/statutory-masters/legal-entity', 1, 'Data', 'LegalEntityView'),
    ROW('Data.StatutoryMasters', 'Data.StatutoryMasters.GoverningBodies', 'Governing Bodies', '/data/statutory-masters/governing-bodies', 2, 'Data', 'GoverningMemberView'),
    ROW('Data.StatutoryMasters', 'Data.StatutoryMasters.MapGoverningBodies', 'Map Governing Bodies', '/data/statutory-masters/map-governing-bodies', 3, 'Data', 'MapGoverningBody'),
    ROW('Data.StatutoryMasters', 'Data.StatutoryMasters.TdsSection', 'TDS Section', '/data/statutory-masters/tds-section', 4, 'Data', 'TDSSectionView'),
    ROW('Data.StatutoryMasters', 'Data.StatutoryMasters.NatureOfPayments', 'Nature of Payments', '/data/statutory-masters/nature-of-payments', 5, 'Data', 'TDSPaymentNatureView'),
    ROW('Data.StatutoryMasters', 'Data.StatutoryMasters.DeducteeType', 'Deductee Type', '/data/statutory-masters/deductee-type', 6, 'Data', 'TDSDeducteeTypeView'),
    ROW('Data.StatutoryMasters', 'Data.StatutoryMasters.TdsPolicy', 'TDS Policy', '/data/statutory-masters/tds-policy', 7, 'Data', 'TDSPolicyView'),
    ROW('Data.StatutoryMasters', 'Data.StatutoryMasters.DutyTax', 'Duty Tax', '/data/statutory-masters/duty-tax', 8, 'Data', 'TDSDutyTaxView'),
    ROW('Data.Mapping', 'Data.Mapping.MapProjects', 'Map Projects', '/data/mapping/map-projects', 1, 'Data', 'MapProjectToBranch'),
    ROW('Data.Mapping', 'Data.Mapping.MapLocations', 'Map Locations', '/data/mapping/map-locations', 2, 'Data', 'MapProjectToLocation'),
    ROW('Data.Mapping', 'Data.Mapping.MapLedgers', 'Map Ledgers', '/data/mapping/map-ledgers', 3, 'Data', 'MapLedgerstoBranch'),
    ROW('Data.Mapping', 'Data.Mapping.MapProjectsToUser', 'Map Projects to User', '/data/mapping/map-projects-to-user', 4, 'Data', 'MapProjectToUser'),
    ROW('Data.Mapping', 'Data.Mapping.MapBranchToUser', 'Map Branch to User', '/data/mapping/map-branch-to-user', 5, 'Data', 'MapBranchToUser'),
    ROW('Data.Mapping', 'Data.Mapping.MapSubsidyLedgers', 'Map Subsidy Ledgers', '/data/mapping/map-subsidy-ledgers', 6, 'Data', 'MapSubsidyLedgers'),
    ROW('Data.Mapping', 'Data.Mapping.MapGeneralateLedgers', 'Map Generalate Ledgers', '/data/mapping/map-generalate-ledgers', 7, 'Data', 'MAPGENERALATELEDGERS'),
    ROW('Data.Mapping', 'Data.Mapping.MapGeneralateLedgersByCategoryGroup', 'Map Generalate Ledgers by Project Category Group', '/data/mapping/map-generalate-ledgers-by-category-group', 8, 'Data', 'PCGGeneralateLedgerMapping'),
    ROW('Data.Mapping', 'Data.Mapping.GeneralateOpeningBalance', 'Generalate Opening Balance', '/data/mapping/generalate-opening-balance', 9, 'Data', 'GENERALATEOPENING'),
    ROW('Data.Vouchers', 'Data.Vouchers.Vouchers', 'Vouchers', '/data/vouchers/vouchers', 1, 'Data', 'VoucherView'),
    ROW('Data.Vouchers', 'Data.Vouchers.FixedDeposit', 'Fixed Deposit', '/data/vouchers/fixed-deposit', 2, 'Data', 'FDRegistersView'),
    ROW('Data.Vouchers', 'Data.Vouchers.Amendments', 'Amendments', '/data/vouchers/amendments', 3, 'Data', 'AmendmentView'),
    ROW('Data.Budget', 'Data.Budget.ApproveBudget', 'Approve Budget', '/data/budget/approve-budget', 1, 'Data', 'ApproveBudget'),
    ROW('Data.Budget', 'Data.Budget.ApproveBudgetMysore', 'Approve Budget', '/data/budget/approve-budget-mysore', 2, 'Data', 'MysoreApproveBudget'),
    ROW('Data.Settings', 'Data.Settings.GlobalSetting', 'Global Setting', '/data/settings/global-setting', 1, 'Data', 'SETTINGS'),
    ROW('Data.Settings', 'Data.Settings.BranchReceiptModule', 'Disable/Approve Branch Receipt Module', '/data/settings/branch-receipt-module', 2, 'Data', 'RequestReceiptModule'),
    ROW('Reports.Masters', 'Reports.Masters.HeadOfficeLedgers', 'Head Office Ledgers', '/reports/masters/head-office-ledgers', 1, 'ReportMasters', 'HeadOfficeLedgers'),
    ROW('Reports.Masters', 'Reports.Masters.HeadOfficeProject', 'Head Office Project', '/reports/masters/head-office-project', 2, 'ReportMasters', 'HeadOfficeProject'),
    ROW('Reports.Masters', 'Reports.Masters.BranchBankAccounts', 'Branch Bank Accounts', '/reports/masters/branch-bank-accounts', 3, 'ReportMasters', 'BranchBankList'),
    ROW('Reports.Masters', 'Reports.Masters.BranchWiseBalance', 'Branch-wise Balance', '/reports/masters/branch-wise-balance', 4, 'ReportMasters', 'BranchwiseBalance'),
    ROW('Reports.Masters', 'Reports.Masters.BranchDataStatus', 'Branch Data Status', '/reports/masters/branch-data-status', 5, 'ReportMasters', 'BranchDataStatus'),
    ROW('Reports.Masters', 'Reports.Masters.BranchRecentExportDetails', 'Branch Recent Export Details', '/reports/masters/branch-recent-export-details', 6, 'ReportMasters', 'Branch Export Voucher'),
    ROW('Reports.Masters', 'Reports.Masters.InstitutionDetails', 'Details of all Institution (Subsidy/Contribution)', '/reports/masters/institution-details', 7, 'ReportMasters', 'HeadOfficeLedgers'),
    ROW('Reports.Masters', 'Reports.Masters.ForeignInstitutionDetails', 'Foreign Institution Details (Subsidy/Contribution)', '/reports/masters/foreign-institution-details', 8, 'ReportMasters', 'ForeignInstitutionDetails'),
    ROW('Reports.Masters', 'Reports.Masters.CategoryWiseInstitutionDetails', 'Categorywise Institution Details (Subsidy/Contribution)', '/reports/masters/category-wise-institution-details', 9, 'ReportMasters', 'CategoryWiseInstitutionDetails'),
    ROW('Reports.Abstract', 'Reports.Abstract.MonthlyReceipts', 'Monthly - Receipts', '/reports/abstract/monthly-receipts', 1, 'ReportAbstract', 'MonthlyReceipt'),
    ROW('Reports.Abstract', 'Reports.Abstract.MonthlyPayments', 'Monthly - Payments', '/reports/abstract/monthly-payments', 2, 'ReportAbstract', 'MonthlyPayment'),
    ROW('Reports.Abstract', 'Reports.Abstract.MonthlyReceiptsAndPayments', 'Monthly - Receipts and Payments', '/reports/abstract/monthly-receipts-and-payments', 3, 'ReportAbstract', 'MonthlyReceiptPayment'),
    ROW('Reports.Abstract', 'Reports.Abstract.MultiReceipts', 'Multi - Receipts', '/reports/abstract/multi-receipts', 4, 'ReportAbstract', 'MultiabstractReceipt'),
    ROW('Reports.Abstract', 'Reports.Abstract.MultiPayments', 'Multi - Payments', '/reports/abstract/multi-payments', 5, 'ReportAbstract', 'MultiabstractPayment'),
    ROW('Reports.Abstract', 'Reports.Abstract.MultiReceiptsAndPayments', 'Multi - Receipts and Payments', '/reports/abstract/multi-receipts-and-payments', 6, 'ReportAbstract', 'MultiabstractPaymentReceipt'),
    ROW('Reports.BankActivities', 'Reports.BankActivities.BankBalanceStatement', 'Bank Balance Statement', '/reports/bank-activities/bank-balance-statement', 1, 'ReportBankActivities', 'BankBalanceStatement'),
    ROW('Reports.BankActivities', 'Reports.BankActivities.FixedDepositStatement', 'Fixed Deposit Statement', '/reports/bank-activities/fixed-deposit-statement', 2, 'ReportBankActivities', 'FixedDepositStatement'),
    ROW('Reports.BooksOfAccounts', 'Reports.BooksOfAccounts.CashJournal', 'Cash Journal', '/reports/books-of-accounts/cash-journal', 1, 'ReportBookofAccounts', 'CashJournal'),
    ROW('Reports.BooksOfAccounts', 'Reports.BooksOfAccounts.BankJournal', 'Bank Journal', '/reports/books-of-accounts/bank-journal', 2, 'ReportBookofAccounts', 'BankJournal'),
    ROW('Reports.BooksOfAccounts', 'Reports.BooksOfAccounts.CashAndBankBook', 'Cash and Bank Book', '/reports/books-of-accounts/cash-and-bank-book', 3, 'ReportBookofAccounts', 'CashandBankBook'),
    ROW('Reports.BooksOfAccounts', 'Reports.BooksOfAccounts.Ledger', 'Ledger', '/reports/books-of-accounts/ledger', 4, 'ReportBookofAccounts', 'Ledger'),
    ROW('Reports.BooksOfAccounts', 'Reports.BooksOfAccounts.CashDailyBalance', 'Cash Daily Balance', '/reports/books-of-accounts/cash-daily-balance', 5, 'ReportBookofAccounts', 'CashDailyBalance'),
    ROW('Reports.BooksOfAccounts', 'Reports.BooksOfAccounts.BankDailyBalance', 'Bank Daily Balance', '/reports/books-of-accounts/bank-daily-balance', 6, 'ReportBookofAccounts', 'BankDailyBalance'),
    ROW('Reports.BooksOfAccounts', 'Reports.BooksOfAccounts.FinancialPosition', 'Financial Position', '/reports/books-of-accounts/financial-position', 7, 'ReportBookofAccounts', 'FinancialPosition'),
    ROW('Reports.FinalAccounts', 'Reports.FinalAccounts.TrialBalance', 'Trial Balance', '/reports/final-accounts/trial-balance', 1, 'ReportFinalAccounts', 'AccountsTrialBalance'),
    ROW('Reports.FinalAccounts', 'Reports.FinalAccounts.ReceiptsAndPayments', 'Receipts and Payments', '/reports/final-accounts/receipts-and-payments', 2, 'ReportFinalAccounts', 'ACCOUNTSRECEIPTSANDPAYMENTS'),
    ROW('Reports.FinalAccounts', 'Reports.FinalAccounts.ReceiptsAndPaymentsSap', 'Receipts and Payments', '/reports/final-accounts/receipts-and-payments-sap', 3, 'ReportFinalAccounts', 'SAPACCOUNTSRECEIPTSANDPAYMENTS'),
    ROW('Reports.FinalAccounts', 'Reports.FinalAccounts.IncomeAndExpenditure', 'Income and Expenditure', '/reports/final-accounts/income-and-expenditure', 4, 'ReportFinalAccounts', 'AccountsIncomeandExpenditure'),
    ROW('Reports.FinalAccounts', 'Reports.FinalAccounts.BalanceSheet', 'Balance Sheet', '/reports/final-accounts/balance-sheet', 5, 'ReportFinalAccounts', 'ACCOUNTSBALANCESHEET'),
    ROW('Reports.FinalAccounts', 'Reports.FinalAccounts.BalanceSheetSap', 'Balance Sheet', '/reports/final-accounts/balance-sheet-sap', 6, 'ReportFinalAccounts', 'SAPACCOUNTSBALANCESHEET'),
    ROW('Reports.FinalAccounts', 'Reports.FinalAccounts.ProfitAndLossBranchWise', 'Profit and Loss Branch-wise', '/reports/final-accounts/profit-and-loss-branch-wise', 7, 'ReportFinalAccounts', 'AccountsPL'),
    ROW('Reports.FinalAccounts', 'Reports.FinalAccounts.ProvincePercentage', 'Province Percentage', '/reports/final-accounts/province-percentage', 8, 'ReportFinalAccounts', 'ProvincePercentageReports'),
    ROW('Reports.BranchAnalysis', 'Reports.BranchAnalysis.IncomeExpenseMonthWise', 'Branch-Wise Income and Expense (Month-Wise)', '/reports/branch-analysis/income-expense-month-wise', 1, 'ReportFinalAccounts', 'CommunityIncomeExpenseMonthWise'),
    ROW('Reports.BranchAnalysis', 'Reports.BranchAnalysis.IncomeExpenseYearWise', 'Branch-Wise Income and Expense (Year-Wise)', '/reports/branch-analysis/income-expense-year-wise', 2, 'ReportFinalAccounts', 'CommunityIncomeExpenseYearWise'),
    ROW('Reports.BranchAnalysis', 'Reports.BranchAnalysis.LocationIncomeExpenseYearWise', 'Branch Location-Wise Income and Expense (Year-Wise)', '/reports/branch-analysis/location-income-expense-year-wise', 3, 'ReportFinalAccounts', 'CommunityLocationIncomeExpenseYearWise'),
    ROW('Reports.BranchAnalysis', 'Reports.BranchAnalysis.BranchAndCategoryWiseLedger', 'Branch and Category-Wise Ledger', '/reports/branch-analysis/branch-and-category-wise-ledger', 4, 'ReportFinalAccounts', 'CollectiveLedgerReport'),
    ROW('Reports.BranchAnalysis', 'Reports.BranchAnalysis.FixedAssetInvestments', 'Branch-Wise Fixed Asset Investments (Year-Wise)', '/reports/branch-analysis/fixed-asset-investments', 5, 'ReportFinalAccounts', 'BranchWiseInvestments'),
    ROW('Reports.BranchAnalysis', 'Reports.BranchAnalysis.MonthlyLedgerSummary', 'Branch-Wise Monthly Ledger Summary', '/reports/branch-analysis/monthly-ledger-summary', 6, 'ReportFinalAccounts', 'MonthWiseLedgerReport'),
    ROW('Reports.ForeignContribution', 'Reports.ForeignContribution.FcPurpose', 'FC Purpose', '/reports/foreign-contribution/fc-purpose', 1, 'ReportForeignContribution', 'FCPurpose'),
    ROW('Reports.ForeignContribution', 'Reports.ForeignContribution.FcPurposeDonorInstitutional', 'FC Purpose Donor Institutional', '/reports/foreign-contribution/fc-purpose-donor-institutional', 2, 'ReportForeignContribution', 'FCPurposeDonorInstitutional'),
    ROW('Reports.ForeignContribution', 'Reports.ForeignContribution.FcPurposeDonorIndividual', 'FC Purpose Donor Individual', '/reports/foreign-contribution/fc-purpose-donor-individual', 3, 'ReportForeignContribution', 'FCPurposeDonorIndividual'),
    ROW('Reports.ForeignContribution', 'Reports.ForeignContribution.FcCountry', 'FC Country', '/reports/foreign-contribution/fc-country', 4, 'ReportForeignContribution', 'FCCountry'),
    ROW('Reports.Budget', 'Reports.Budget.BudgetDetails', 'Budget Details', '/reports/budget/budget-details', 1, 'FinalBudgetData', 'BudgetDetails'),
    ROW('Reports.Budget', 'Reports.Budget.BudgetVariance', 'Budget Variance', '/reports/budget/budget-variance', 2, 'FinalBudgetData', 'BudgetVariance'),
    ROW('Reports.Budget', 'Reports.Budget.MysoreBudget', 'Mysore Budget', '/reports/budget/mysore-budget', 3, 'FinalBudgetData', 'BudgetApprovalByMonth'),
    ROW('Reports.Budget', 'Reports.Budget.ProposedAndApproved', 'Budget Proposed and Approved Details', '/reports/budget/proposed-and-approved', 4, 'FinalBudgetData', 'BudgetView'),
    ROW('Reports.Generalate', 'Reports.Generalate.Rendiconto', 'Rendiconto Report', NULL, 1, 'Rendiconto', 'REPORTGENERALATE1'),
    ROW('Reports.Generalate', 'Reports.Generalate.Verification', 'Rendiconto Report(Verification)', NULL, 2, 'REPORTGENERALATE', 'REPORTGENERALATE2'),
    ROW('Reports.Generalate', 'Reports.Generalate.GeneralateLedgerBalance', 'Generalate Ledger Balance', '/reports/generalate/generalate-ledger-balance', 3, 'GeneralateLedgerBalance', 'GeneralateLedgerBalance'),
    ROW('Reports.Generalate', 'Reports.Generalate.CommunityReports', 'Community Reports', '/reports/generalate/community-reports', 4, 'CommunityGeneralateReport', 'CommunityGeneralateReport'),
    ROW('Reports.AnnualReports', 'Reports.AnnualReports.Community', 'Annual Report - Community', '/reports/annual-reports/community', 1, 'GeneralateAnnualReports', 'ActivityBasedFDCCSICommunityAnnualReport'),
    ROW('Reports.AnnualReports', 'Reports.AnnualReports.ApostolicActivities', 'Annual Report - Apostolic Activities', '/reports/annual-reports/apostolic-activities', 2, 'GeneralateAnnualReports', 'ActivityBasedFDCCSIApostolicAnnualReport'),
    ROW('Reports.AnnualReports', 'Reports.AnnualReports.BudgetCommunity', 'Budget - Community', '/reports/annual-reports/budget-community', 3, 'GeneralateAnnualReports', 'GeneralateAnnualReportsApostolicBudget'),
    ROW('Reports.AnnualReports', 'Reports.AnnualReports.BudgetApostolicActivities', 'Budget - Apostolic Activities', '/reports/annual-reports/budget-apostolic-activities', 4, 'GeneralateAnnualReports', 'GeneralateAnnualReportsCommunityBudget')
) AS sub (parent_code, code, title, route, sort_order, legacy_module, legacy_activity)
JOIN `acme_menu` parent ON parent.`PORTAL` = 1 AND parent.`MENU_CODE` = sub.parent_code
ON DUPLICATE KEY UPDATE `PARENT_MENU_ID` = VALUES(`PARENT_MENU_ID`), `TITLE` = VALUES(`TITLE`), `ROUTE_PATH` = VALUES(`ROUTE_PATH`),
  `SORT_ORDER` = VALUES(`SORT_ORDER`), `LEGACY_MODULE_CODE` = VALUES(`LEGACY_MODULE_CODE`), `LEGACY_ACTIVITY_CODE` = VALUES(`LEGACY_ACTIVITY_CODE`);

-- Level 4: the parent is found by its code
INSERT INTO `acme_menu` (`PARENT_MENU_ID`, `PORTAL`, `MENU_CODE`, `TITLE`, `ROUTE_PATH`, `ICON`, `SORT_ORDER`, `LEGACY_MODULE_CODE`, `LEGACY_ACTIVITY_CODE`)
SELECT parent.`MENU_ID`, 1, sub.code, sub.title, sub.route, NULL, sub.sort_order, sub.legacy_module, sub.legacy_activity
FROM (
  VALUES
    ROW('Reports.Generalate.Rendiconto', 'Reports.Generalate.Rendiconto.ProfitAndLossSummary', 'Profit and Loss - Summary', '/reports/generalate/rendiconto/profit-and-loss-summary', 1, 'REPORTGENERALATE', 'LegalEntitywiseConsolidatedIE'),
    ROW('Reports.Generalate.Rendiconto', 'Reports.Generalate.Rendiconto.ProfitAndLossDetailed', 'Profit and Loss - Detailed', '/reports/generalate/rendiconto/profit-and-loss-detailed', 2, 'REPORTGENERALATE', 'LegalEntitywiseIE'),
    ROW('Reports.Generalate.Rendiconto', 'Reports.Generalate.Rendiconto.BalanceSheet', 'Balance Sheet', '/reports/generalate/rendiconto/balance-sheet', 3, 'REPORTGENERALATE', 'BalanceSheetGeneralate'),
    ROW('Reports.Generalate.Verification', 'Reports.Generalate.Verification.ReceiptsAndPayments', 'Receipts and Payments', '/reports/generalate/verification/receipts-and-payments', 1, 'REPORTGENERALATE', 'ReportGeneralateRP'),
    ROW('Reports.Generalate.Verification', 'Reports.Generalate.Verification.ProfitAndLossSummary', 'Profit and Loss - Summary', '/reports/generalate/verification/profit-and-loss-summary', 2, 'REPORTGENERALATE', 'ReportGeneralateInterAccVerification'),
    ROW('Reports.Generalate.Verification', 'Reports.Generalate.Verification.ProfitAndLossDetailed', 'Profit and Loss - Detailed', '/reports/generalate/verification/profit-and-loss-detailed', 3, 'REPORTGENERALATE', 'ReportGeneralatePLVerification'),
    ROW('Reports.Generalate.Verification', 'Reports.Generalate.Verification.ProfitAndLossBranchSummary', 'Profit and Loss - Branch Summary', '/reports/generalate/verification/profit-and-loss-branch-summary', 4, 'REPORTGENERALATE', 'ReportGeneralateInterAccVerificationByBranch'),
    ROW('Reports.Generalate.Verification', 'Reports.Generalate.Verification.BalanceSheet', 'Balance Sheet', '/reports/generalate/verification/balance-sheet', 5, 'REPORTGENERALATE', 'ReportGeneralateBalanceSheetVerification')
) AS sub (parent_code, code, title, route, sort_order, legacy_module, legacy_activity)
JOIN `acme_menu` parent ON parent.`PORTAL` = 1 AND parent.`MENU_CODE` = sub.parent_code
ON DUPLICATE KEY UPDATE `PARENT_MENU_ID` = VALUES(`PARENT_MENU_ID`), `TITLE` = VALUES(`TITLE`), `ROUTE_PATH` = VALUES(`ROUTE_PATH`),
  `SORT_ORDER` = VALUES(`SORT_ORDER`), `LEGACY_MODULE_CODE` = VALUES(`LEGACY_MODULE_CODE`), `LEGACY_ACTIVITY_CODE` = VALUES(`LEGACY_ACTIVITY_CODE`);
```

### 3.2 Attach the legacy visibility rules

```sql
-- Run on admin_portal, after 3.1. Each rule is attached to every PORTAL 1 entry whose legacy code it names, as the legacy matches them.
INSERT INTO `acme_menu_visibility` (`MENU_ID`, `RULE_CODE`, `EFFECT`, `HEAD_OFFICE_CODES`, `HEAD_OFFICE_PREFIXES`, `EXCEPT_HEAD_OFFICE_CODES`)
SELECT m.`MENU_ID`, r.rule_code, r.effect, NULLIF(r.codes, ''), NULLIF(r.prefixes, ''), NULLIF(r.except_codes, '')
FROM (
  VALUES
    ROW('R1A', '', 'MYSOREAPPROVEBUDGET', 1, 'DIOMYS', '', ''),
    ROW('R1B', '', 'APPROVEBUDGET', 0, 'DIOMYS', '', ''),
    ROW('R1C', '', 'BUDGET', 0, 'SDBINM', '', ''),
    ROW('R1D', '', 'BUDGETDETAILS', 0, 'DIOMYS', '', ''),
    ROW('R2', '', 'GENERALATEANNUALREPORTS', 1, 'FDCCSI', '', ''),
    ROW('R3A', '', 'PCGGENERALATELEDGERMAPPING', 1, '', 'SDB,BOS', ''),
    ROW('R3B', '', 'GENERALATEOPENING', 1, '', 'SDB,BOS', ''),
    ROW('R3C', '', 'SETTINGS', 1, '', 'SDB,BOS', ''),
    ROW('R3D', '', 'REPORTGENERALATE1', 1, '', 'SDB,BOS', ''),
    ROW('R3E', '', 'REPORTGENERALATE2', 1, '', 'SDB,BOS', ''),
    ROW('R3F', '', 'REQUESTRECEIPTMODULE', 1, 'SDBINM', 'SDB,BOS', ''),
    ROW('R4A', '', 'MAPGENERALATELEDGERS', 0, '', 'SDB', ''),
    ROW('R4B', '', 'GENERALATELEDGERBALANCE', 0, '', 'SDB', ''),
    ROW('R4C', '', 'CASHANDBANKBOOK', 0, '', 'SDB', 'SDBAFE,SDBAET,SDBANN,SDBROMA,SDBMUL,SDBCHI,SDBANG,SDBAOS,SDBAFM,SDBZMB'),
    ROW('R5A', '', 'MAPGENERALATELEDGERS', 0, '', 'FMA', ''),
    ROW('R5B', '', 'GENERALATELEDGERBALANCE', 0, '', 'FMA', ''),
    ROW('R5C', '', 'COMMUNITYGENERALATEREPORT', 1, '', 'FMA', ''),
    ROW('R6A', '', 'ACCOUNTSRECEIPTSANDPAYMENTS', 0, '', 'SAP', ''),
    ROW('R6B', '', 'SAPACCOUNTSRECEIPTSANDPAYMENTS', 1, '', 'SAP', ''),
    ROW('R7A', '', 'ACCOUNTSBALANCESHEET', 0, '', 'SAP', ''),
    ROW('R7B', '', 'SAPACCOUNTSBALANCESHEET', 1, '', 'SAP', ''),
    ROW('R8', '', 'REPORTGENERALATE', 0, 'FDCCSI', '', ''),
    ROW('R9A', '', 'ACMEERPBACKUPOLD', 1, 'SDBINM', '', ''),
    ROW('R9B', '', 'BUDGETINM', 1, 'SDBINM', '', ''),
    ROW('R9C', '', 'MONITOR', 1, 'INMPDO', '', ''),
    ROW('R10A', 'REPORTBANKACTIVITIES', '', 0, 'INMPDO', '', ''),
    ROW('R10B', '', 'BANKBALANCESTATEMENT', 0, 'INMPDO', '', ''),
    ROW('R10C', '', 'CASHANDBANKBOOK', 0, 'INMPDO', '', 'SDBAFE,SDBAET,SDBANN,SDBROMA,SDBMUL,SDBCHI,SDBANG,SDBAOS,SDBAFM,SDBZMB'),
    ROW('R10D', '', 'ACCOUNTSTRIALBALANCE', 0, 'INMPDO', '', ''),
    ROW('R10E', '', 'FCPURPOSE', 0, 'INMPDO', '', ''),
    ROW('R10F', '', 'BUDGETDETAILS', 0, 'INMPDO', '', ''),
    ROW('R10G', '', 'REPORTGENERALATE', 0, 'INMPDO', '', ''),
    ROW('R10H', '', 'GENERALATEANNUALREPORTS', 0, 'INMPDO', '', ''),
    ROW('S1', 'REPORTMASTERS', 'HEADOFFICELEDGERS', 0, 'SDBAFE,SDBAET,SDBANN,SDBROMA,SDBMUL,SDBCHI,SDBANG,SDBAOS,SDBAFM,SDBZMB', '', ''),
    ROW('S2', 'REPORTBANKACTIVITIES', 'BANKBALANCESTATEMENT', 0, 'SDBAFE,SDBAET,SDBANN,SDBROMA,SDBMUL,SDBCHI,SDBANG,SDBAOS,SDBAFM,SDBZMB', '', ''),
    ROW('S3', 'REPORTFOREIGNCONTRIBUTION', 'FCPURPOSE', 0, 'SDBAFE,SDBAET,SDBANN,SDBROMA,SDBMUL,SDBCHI,SDBANG,SDBAOS,SDBAFM,SDBZMB', '', ''),
    ROW('S4', 'REPORTFINALACCOUNTS', 'ACCOUNTSPL', 0, 'SDBAFE,SDBAET,SDBANN,SDBROMA,SDBMUL,SDBCHI,SDBANG,SDBAOS,SDBAFM,SDBZMB', '', ''),
    ROW('S5', 'REPORTBOOKOFACCOUNTS', 'CASHDAILYBALANCE', 0, 'SDBAFE,SDBAET,SDBANN,SDBROMA,SDBMUL,SDBCHI,SDBANG,SDBAOS,SDBAFM,SDBZMB', '', ''),
    ROW('S6', 'REPORTBOOKOFACCOUNTS', 'BANKDAILYBALANCE', 0, 'SDBAFE,SDBAET,SDBANN,SDBROMA,SDBMUL,SDBCHI,SDBANG,SDBAOS,SDBAFM,SDBZMB', '', ''),
    ROW('S7', 'REPORTBOOKOFACCOUNTS', 'FINANCIALPOSITION', 0, 'SDBAFE,SDBAET,SDBANN,SDBROMA,SDBMUL,SDBCHI,SDBANG,SDBAOS,SDBAFM,SDBZMB', '', '')
) AS r (rule_code, legacy_module, legacy_activity, effect, codes, prefixes, except_codes)
JOIN `acme_menu` m ON m.`PORTAL` = 1
  AND (r.legacy_module = '' OR UPPER(m.`LEGACY_MODULE_CODE`) = r.legacy_module)
  AND (r.legacy_activity = '' OR UPPER(m.`LEGACY_ACTIVITY_CODE`) = r.legacy_activity)
ON DUPLICATE KEY UPDATE `EFFECT` = VALUES(`EFFECT`), `HEAD_OFFICE_CODES` = VALUES(`HEAD_OFFICE_CODES`),
  `HEAD_OFFICE_PREFIXES` = VALUES(`HEAD_OFFICE_PREFIXES`), `EXCEPT_HEAD_OFFICE_CODES` = VALUES(`EXCEPT_HEAD_OFFICE_CODES`);
```

### 3.3 Validate

```sql
-- a) 147 entries by level: 10 / 43 / 86 / 8, all active, none without a parent below level 1.
WITH RECURSIVE t AS (
  SELECT MENU_ID, 1 AS lvl FROM admin_portal.acme_menu WHERE PORTAL = 1 AND PARENT_MENU_ID IS NULL
  UNION ALL
  SELECT m.MENU_ID, t.lvl + 1 FROM admin_portal.acme_menu m JOIN t ON m.PARENT_MENU_ID = t.MENU_ID WHERE m.PORTAL = 1)
SELECT lvl, COUNT(*) FROM t GROUP BY lvl ORDER BY lvl;                                   -- 1:10, 2:43, 3:86, 4:8
SELECT COUNT(*) FROM admin_portal.acme_menu WHERE PORTAL = 1;                             -- 147
SELECT COUNT(*) FROM admin_portal.acme_menu c JOIN admin_portal.acme_menu p ON p.MENU_ID = c.PARENT_MENU_ID
WHERE c.PORTAL = 1 AND p.PORTAL <> 1;                                                     -- 0 (no PORTAL 1 entry under a PORTAL 0 parent)

-- b) No duplicates, codes within the column, pages and folders.
SELECT MENU_CODE, COUNT(*) FROM admin_portal.acme_menu WHERE PORTAL = 1 GROUP BY MENU_CODE HAVING COUNT(*) > 1;   -- none
SELECT MAX(CHAR_LENGTH(MENU_CODE)) FROM admin_portal.acme_menu WHERE PORTAL = 1;                                  -- 58
SELECT SUM(ROUTE_PATH IS NOT NULL) AS pages, SUM(ROUTE_PATH IS NULL) AS folders FROM admin_portal.acme_menu WHERE PORTAL = 1;  -- 120 / 27

-- c) Nothing granted: no activities and no role rows for PORTAL 1.
SELECT COUNT(*) FROM admin_portal.acme_menu_right r JOIN admin_portal.acme_menu m ON m.MENU_ID = r.MENU_ID WHERE m.PORTAL = 1;  -- 0
SELECT COUNT(*) FROM admin_portal.acme_role_menu rm JOIN admin_portal.acme_menu m ON m.MENU_ID = rm.MENU_ID WHERE m.PORTAL = 1; -- 0

-- d) PORTAL 0 unchanged: re-run 2.2 and compare (19 menus, 22 rights, same checksums, 0 role rows).

-- e) Visibility rules: 56 rows on 42 entries.
SELECT COUNT(*) AS rule_rows, COUNT(DISTINCT v.MENU_ID) AS entries FROM admin_portal.acme_menu_visibility v
JOIN admin_portal.acme_menu m ON m.MENU_ID = v.MENU_ID WHERE m.PORTAL = 1;

-- f) What a head office sees after the rules (before the rights; roles 1 and 2 see exactly this).
--    Expected for SDBINM: 124 visible, 23 hidden (MENU.md section 2: Data > Budget, Monitor, Reports > Books of Accounts,
--    Annual Reports, Map Generalate Ledgers, Generalate Ledger Balance, Community Reports, the two SAP variants).
SET @ho := 'SDBINM';
WITH RECURSIVE self_hidden AS (
  SELECT DISTINCT v.MENU_ID
  FROM admin_portal.acme_menu_visibility v
  WHERE (v.EFFECT = 0 AND ((FIND_IN_SET(@ho, IFNULL(v.HEAD_OFFICE_CODES, '')) > 0 OR FIND_IN_SET(LEFT(@ho, 3), IFNULL(v.HEAD_OFFICE_PREFIXES, '')) > 0)
                           AND FIND_IN_SET(@ho, IFNULL(v.EXCEPT_HEAD_OFFICE_CODES, '')) = 0))
     OR (v.EFFECT = 1 AND NOT ((FIND_IN_SET(@ho, IFNULL(v.HEAD_OFFICE_CODES, '')) > 0 OR FIND_IN_SET(LEFT(@ho, 3), IFNULL(v.HEAD_OFFICE_PREFIXES, '')) > 0)
                           AND FIND_IN_SET(@ho, IFNULL(v.EXCEPT_HEAD_OFFICE_CODES, '')) = 0))),
t AS (
  SELECT m.MENU_ID, m.MENU_CODE, (m.MENU_ID IN (SELECT MENU_ID FROM self_hidden)) AS hidden
  FROM admin_portal.acme_menu m WHERE m.PORTAL = 1 AND m.PARENT_MENU_ID IS NULL
  UNION ALL
  SELECT m.MENU_ID, m.MENU_CODE, (t.hidden OR m.MENU_ID IN (SELECT MENU_ID FROM self_hidden))
  FROM admin_portal.acme_menu m JOIN t ON m.PARENT_MENU_ID = t.MENU_ID WHERE m.PORTAL = 1)
SELECT SUM(hidden = 0) AS visible, SUM(hidden = 1) AS hidden FROM t;                     -- SDBINM: 124 / 23

-- g) Idempotency: run 3.1 and 3.2 a second time, then a) to f) again: identical results.
```

### 3.4 Rollback (PORTAL 1 only; PORTAL 0 is never touched)

```sql
-- The visibility rows go with their menus (ON DELETE CASCADE). acme_menu has no cascade on PARENT_MENU_ID,
-- so the leaves are removed first: run this statement four times (one level each time) until it deletes 0 rows.
DELETE c FROM admin_portal.acme_menu c
LEFT JOIN admin_portal.acme_menu ch ON ch.PARENT_MENU_ID = c.MENU_ID
WHERE c.PORTAL = 1 AND ch.MENU_ID IS NULL;
SELECT COUNT(*) FROM admin_portal.acme_menu WHERE PORTAL = 1;   -- 0
```

Or restore the backup of 2.1 (it also takes back operation 2).

## Head-office database account (HO-Q18; create only after approval)

A server account, not an object in a legacy database. It holds **only** what phase 01 needs in a head-office database:
- **SELECT** on the five tables the sign-in, roles and rights read;
- **UPDATE** on the two password columns that Change Password writes.

The organization (`head_office`) is read from `admin_portal` with the Auth API's existing connection, so this account needs nothing there. The account gets no DROP, ALTER, CREATE, GRANT OPTION, and no database-wide or global privilege. The connection uses TLS (the server offers TLSv1.3).

```sql
-- Run once as an administrator on the local server (localhost:3307). Choose the password yourself; never write it in a file.
CREATE USER IF NOT EXISTS 'acme_ho_auth'@'localhost' IDENTIFIED BY '<choose a strong password>';
GRANT SELECT ON `sdbinm`.`user_info`         TO 'acme_ho_auth'@'localhost';
GRANT SELECT ON `sdbinm`.`user_role`         TO 'acme_ho_auth'@'localhost';
GRANT SELECT ON `sdbinm`.`branch_office`     TO 'acme_ho_auth'@'localhost';
GRANT SELECT ON `sdbinm`.`rights_activities` TO 'acme_ho_auth'@'localhost';
GRANT SELECT ON `sdbinm`.`rights_user`       TO 'acme_ho_auth'@'localhost';
GRANT UPDATE (`PASSWORD`, `PASSWORD_STATUS`) ON `sdbinm`.`user_info` TO 'acme_ho_auth'@'localhost';

-- Validate
SHOW GRANTS FOR 'acme_ho_auth'@'localhost';   -- exactly the lines above, plus USAGE
```

**Another head office later:** the same six GRANT lines with its database name.

**Rollback:** `DROP USER 'acme_ho_auth'@'localhost';`

**Configure the Auth API** from your own window. Run `init` before the `set` commands if the project has no `<UserSecretsId>` yet; the implementation adds that line too.

```powershell
cd "D:\Bharath\A New development\A Git AcMe\B 2\AcME-MicroSaaS\Source\Backend\src\Services\Auth\AcMECloud.Auth.API"
dotnet user-secrets init
dotnet user-secrets set "HeadOfficeDatabase:Server" "localhost"
dotnet user-secrets set "HeadOfficeDatabase:Port" "3307"
dotnet user-secrets set "HeadOfficeDatabase:User" "acme_ho_auth"
dotnet user-secrets set "HeadOfficeDatabase:Password" "<the password you chose>"
dotnet user-secrets set "HeadOfficeDatabase:SslMode" "Required"
dotnet user-secrets list
```

`ConnectionStrings:ConnString` (`admin_portal`) is not touched.
