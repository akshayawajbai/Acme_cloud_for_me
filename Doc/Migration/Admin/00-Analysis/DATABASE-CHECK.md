# Admin Portal: Check of the Local Database

- **Checked:** 2026-11-26, read only (`SHOW` / `information_schema` / `SELECT COUNT`). Nothing was created, changed or deleted.
- **Server:** MySQL 8.0.46 on the development machine (192.168.1.12), port 3306, account `root`. The password is not recorded here.
- **Remote check:** a connection to `192.168.1.12` from the network name was refused (`Host ... is not allowed to connect`). The `root` account may only connect from `localhost`. AcMECloud services need an application account that is allowed from the hosts they run on (section 6).

## 1. What the server holds

| Database | Tables | Views | Procedures | Functions | Notes |
|---|---|---|---|---|---|
| `admin_portal` | 16 | 0 | 0 | 0 | the legacy portal database |
| `admin_portal` | - | - | - | - | **not present** |
| `AcmeCloud_SDB` | - | - | - | - | **not present** |
| `AcmeCloud_AuditLog` | - | - | - | - | not present (created by the logger on first write) |
| head-office databases (`sdbinm`, `bsgrmg`, ...) | - | - | - | - | **none present** (0 of the 112 named in `head_office.DB_NAME`) |

## 2. `admin_portal` tables

Row counts are the estimates from `information_schema` and are close.

| Table | Rows | Primary key | Other keys | Collation | Used by (phase) |
|---|---|---|---|---|---|
| `branch_license` | ~12 800 | LICENSE_ID | BRANCH_ID, BRANCH_KEY_CODE, **unique** LICENSE_KEY_NUMBER | utf8mb3 | 04, 05 |
| `branch_logged_history` | ~38 000 | **none** | **none** | **latin1** | 05 |
| `branch_office` | ~2 100 (2 036 active, 236 deactivated) | BRANCH_OFFICE_ID | HEAD_OFFICE_CODE, **unique** BRANCH_OFFICE_CODE, BRANCH_KEY_CODE | utf8mb3 | 04, 05 |
| `country` | 239 | COUNTRY_ID | - | utf8mb3 | 03, 04, 06 |
| `datasync_status` | 4 (Received, InProgress, Closed, Failed) | ID | - | utf8mb3 | 09 |
| `datasync_task` | ~2 000 | ID | HEAD_OFFICE_ID, BRANCH_OFFICE_ID, STATUS | utf8mb3 | 09 |
| `head_office` | 112 (103 active, 9 deactivated) | HEAD_OFFICE_ID | **unique** HEAD_OFFICE_CODE | utf8mb3 | 03, 04, 05 |
| `head_office_type` | 3 (Religious, Diocese, NGO) | TYPE_ID | - | utf8mb3 | 03 |
| `mail_info` | 4 (subjects per data-sync status) | ID | - | utf8mb3 | 09 (not seen in the admin pages' code; check) |
| `rights_activities` | 17 | ACTIVITY_ID | **unique** ACTIVITY_CODE | utf8mb3 | 01, 02 |
| `rights_user` | 19 | RIGHTS_ID | ROLE_ID, **unique** (MODULE_CODE, ACTIVITY_CODE, ROLE_ID) | utf8mb3 | 01, 02 |
| `software` | 6 | VERSION_ID | - | utf8mb3 | 05, 08 |
| `state` | 174 | STATE_ID | - | utf8mb3 | 03, 04 |
| `trouble_ticket` | 58 (54 tickets, 4 replies) | TICKET_ID | - | utf8mb3 | 07 |
| `user_info` | 2 | USER_ID | ROLE_ID, **unique** USER_NAME | utf8mb3 | 01, 02 |
| `user_role` | 3 (Admin, Business Admin, CRM) | USERROLE_ID | **unique** USERROLE | utf8mb3 | 01, 02 |

Tables the legacy admin code names that are **not** in `admin_portal`:

| Table | Where the legacy uses it | Impact |
|---|---|---|
| `branch_user` | `BranchOffice.FetchAllBranchesByUser` (branch list of users with restricted rights) | Only reached by head-office users. Not needed for the admin portal |
| `branch_location`, `master_executive_committee`, voucher tables, `accounting_year` | Head-office pages, key download, import, delete voucher | They live in each **head-office** database (the `bsgrmg` dump has them) |

## 3. Findings that change the plan

1. **No `admin_portal` or `AcmeCloud_SDB` here** (D1).
   - The only existing database is `admin_portal`.
   - Its columns match what the legacy admin code reads and writes.
   - So the **portal database of AcMECloud is `admin_portal`**, under whatever name the owner gives it in each environment.
   - D1 still has to say which AcMECloud connection points at it: `admin_portal`, or a third connection.
2. **No head-office database here** (D2).
   - All 112 head offices have `HOST_NAME = localhost;port=3307`. In production, every head-office database sits on one MySQL server on port 3307, next to the portal database.
   - So no phase that writes to a head-office database (03, 04, 09, 10, and Country if D7 picks the head office) can be tested locally until at least one head-office database is restored (the `bsgrmg` dump will do).
   - Also, the HOST_NAME value carries the port inside the host field. A per-request connection resolver must read it as the legacy does.
3. **All 112 head offices store a database password in `head_office.PASSWORD`.**
   - AcMECloud must not read it to connect (D2 recommendation); the owner should move these credentials to a secret store and rotate them.
4. **Country (phase 06): the admin portal's `country` has no currency columns.**
   - `admin_portal.country` has only `COUNTRY_ID`, `COUNTRY`, `COUNTRY_CODE` (varchar 3).
   - The legacy Country page writes `CURRENCY_CODE`, `CURRENCY_SYMBOL`, `CURRENCY_NAME`, which exist only in a head office's `country`. The page also allows a 5-character code, which a varchar(3) column rejects.
   - So the legacy Country page cannot have worked for the admin on `admin_portal`. That explains why Country is missing from the live admin menu.
   - **Recommendation:** drop Country (and State) from the admin portal and move them to the head-office project.
5. **Rights: `rights_activities` holds 17 activities, but the admin menus and buttons check 28 more that are not in it.**
   - Present: `HeadOfficeView`, `BranchOfficeView`, `CreateLicenseKey`, `SoftwareUpload`, `SoftwareModify`, `SoftwareDelete`, `SoftwareDownload`, `UploadVoucherFile`, `DownloadLicenseKey`, `DeleteVoucher`, `ClearLogData`, `ViewTicket`, `PostTicket`, `ChangeTicketStatus`, `TicketEdit`, `TicketDelete`, `SendMail`.
   - Missing (marked † in `SERVICES.md`):
     - User: `UserView`, `UserRoleView`, `UserRights`.
     - Head office: `HeadOfficeAdd`, `HeadOfficeEdit`, `HeadOffficeApprove`, `HeadOfficeDelete`, `UpdateDatbaseConnection`, `CommunicateLoginInfo`.
     - Branch office: `BranchOfficeAdd`, `BranchOfficeEdit`, `BranchOfficeApprove`, `BranchOfficeDelete`.
     - Tools: `DownloadTemplate`, `ExcuteQuery`, `ImportBranches`, `AcmeService`, `BranchLoggedHistory`, `BranchLocationLoggedHistory`, `HOwiseBranchList`, `BranchListInfo`, `BranchListCount`.
     - Other: `CountryView`, `CountryAdd`, `TrackTicket`, `HOUserManual`, `BOUserManual`, `Help`.
   - Only role 1 (Admin) bypasses rights. So today **every menu and button with a missing activity is usable by Admin only**. Role 10 (Business Admin) can use the 17 above.
   - AcMECloud cannot add the missing rows (no seed rows in an existing database). **Owner:** either rights for those menus stay "Admin only", or the owner adds the rows to the database.
6. **The database already prevents duplicates** that the analysis listed as possible:
   - user names (`UNI_USERNAME`);
   - role names (`Index_Unique_UserRole`);
   - role rights (`unique_module_activity_role`);
   - head-office codes, branch codes and licence numbers.

   The new code checks first and shows a clear message instead of failing on the key.
7. **The admin user** is `admin` (USER_ID 1, role 1, **USER_TYPE 1**, no head-office or branch code). The legacy `IsAdminUser` means `USER_TYPE == 1`; the second user (`alex`, role 10) has USER_TYPE 0. Stored passwords are 24 characters long, which fits base64 of a reversible encryption, not a hash (D4).
8. **`branch_logged_history` has no primary key and no index.** About 38 000 rows (latin1), and 248 have dates before 2010 or in the future (client clocks). Every legacy query on it is a full table scan.
   - This is reported to the owner, not changed (backend 0.28).
   - Phase 05 needs either an index added by the owner or a decision to accept the slow query.
   - Phase 05 should also decide whether to show the bad dates.
9. **Collations:** utf8mb3 everywhere, except `branch_logged_history` (latin1). AcMECloud connects with `CharSet=utf8mb4`, which reads both correctly. Text outside latin1 cannot be stored in that table.

## 4. What this means for each phase

| Phase | Can be built against this server? | Needs |
|---|---|---|
| 01 Sign-in | yes (`user_info`, `user_role`, `rights_*`) | D1, D4 (password algorithm of `SimpleEncrypt.dll`) |
| 02 Users, roles, rights | yes | rights decision (finding 5) |
| 03 Head office | portal part only | a restored head-office DB + D2, D3 |
| 04 Branch office, licence | portal part only | as 03 |
| 05 Dashboard, monitoring | yes | index or acceptance for `branch_logged_history` (finding 8) |
| 06 Country | **no** (columns missing) | recommended: move to the head-office project (finding 4) |
| 07 Ticketing | yes | - |
| 08 Software, templates | yes | D9 |
| 09 Data sync | portal part only | D8, a head-office DB |
| 10 Delete voucher | no | a head-office DB, D2, D6 |

## 5. Suggested local setup

These are suggestions for the owner; Claude did not do any of them.

1. Restore one head-office database from `Legacy doc/DB Schema/bsgrmg_17_06_2026_Dump20260617.sql` (structure + data) on this server, so phases 03, 04, 09 and 10 can be tested end to end.
2. Create one application account (not `root`) with only SELECT, INSERT, UPDATE, DELETE on `admin_portal` and the restored head-office database. Allow it from the hosts the services run on (localhost, and the Docker host if the services run in containers).
3. Put the connection strings in user secrets (`dotnet user-secrets`), never in `appsettings`. **Owner decided otherwise for Development (ADR-013):** the Auth API's `appsettings.Development.json` holds the local `admin_portal` and `AcmeCloud_AuditLog` connections (and the legacy password key and IV); Pilot, Staging and Live still take them from the environment.

## 6. Commands used

Run as `mysql -h localhost -u root` with the password typed at the prompt or set in `MYSQL_PWD`:

```sql
SELECT schema_name FROM information_schema.schemata;
SELECT table_name, table_rows, engine, table_collation FROM information_schema.tables WHERE table_schema = 'admin_portal';
SELECT table_name, column_name, column_type, column_key FROM information_schema.columns WHERE table_schema = 'admin_portal';
SELECT table_name, index_name, column_name, non_unique FROM information_schema.statistics WHERE table_schema = 'admin_portal';
SELECT * FROM admin_portal.rights_activities;   -- and user_role, rights_user, head_office_type, datasync_status, mail_info (reference data)
SELECT HOST_NAME, COUNT(*) FROM admin_portal.head_office GROUP BY HOST_NAME;   -- no credentials read
```
