# Phase 09: Admin Data Sync Tools

- **Status:** Draft (blocked by D8 of `../00-Analysis/ANALYSIS.md`; last admin phase)
- **Owner:** {owner}

## 1. Source (legacy)

| Legacy project | Page / screen | Path in the legacy source | Notes |
|---|---|---|---|
| AcMeERP | Upload Voucher (Off-line) and Status | `AcMeERP/Module/Office/UploadBranchVouchers.aspx(.cs)` | Upload a branch voucher XML (26 MB). Status grid: HO Code, Branch Code / Name, Date From / To, Uploaded / Started / Completed, XML File, Location, Uploaded By, Status, Remarks, Project; mail to branches |
| AcMeERP | Data sync service (in process) | `AcMeERP/DataSyncService/DataSynchronizer.svc.cs` (`UploadVoucher`, about line 1089) | Checks the encrypted header (HO, branch, location, uploaded by, key date), the licence date, branch projects and ledgers; writes `{DataSyncLocation}/{BOCode}_{ticks}.xml`; inserts `datasync_task` |
| (external) | Windows service `AcMEDS` | not in this solution | Imports the queued files into the head-office DB |
| AcMeERP | Clear Log | `AcMeERP/Module/Software/ClearLogs.aspx(.cs)` | Deletes `datasync_task` rows by status (1 Received, 2 Closed, 3 In Progress, 4 Failed) and the portal log file |
| AcMeERP | Acme Service | `AcMeERP/Module/Software/AcmeWinServiceStatus.aspx(.cs)` | Start / stop the Windows service `AcMEDS`; show / clear its log |
| Bosco.SQL | `HeadOffice.FetchDataSyncStatus`, `GetActiveOfficeInfo`, `ScheduleDataSycnTask`, `FetchBranchOfficeMailId`; `Software.DeleteLog` | `Bosco.SQL/OfficeSQL/HeadOfficeSQL.cs`, `Software/SoftwareSQL.cs` | No stored procedures |

## 2. Target

| Service | Frontend app | Module / pages |
|---|---|---|
| `Administration` (owner decision D-07.6, 2026-11-27: only Auth, Administration and Masters use `admin_portal`) | `admin` | `data-sync`: Upload Voucher, Sync Status, Clear Log, Service Status (per D8) |

## 3. Existing database objects (used as they are, never changed)

| Database (legacy) | Kind | Exact name | Operations |
|---|---|---|---|
| admin_portal | table | `datasync_task` | SELECT (status grid), INSERT (schedule), DELETE (clear log by status) |
| admin_portal | table | `datasync_status`, `head_office`, `branch_office`, `branch_license` | SELECT |
| head-office DB | tables | projects and ledgers read by `ProjectsFetchAll` | SELECT (validation) |

## 4. Endpoints and pages to build

| Endpoint or page | What it does | Who may use it | Differs from legacy? |
|---|---|---|---|
| Sync status list (paged, filters) | `FetchDataSyncStatus` | `Tools/UploadVoucherFile` | no (paging per owner) |
| Upload voucher file | Validates the XML as the legacy does, stores it where `AcMEDS` reads (D8), inserts `datasync_task` | `Tools/UploadVoucherFile` | **yes:** generated file name; XML parsed safely (no DTD); errors shown without stack traces |
| Mail branches | `FetchBranchOfficeMailId` + email | same | **yes:** no WCF client |
| Clear log | Delete `datasync_task` rows by status | `Tools/ClearLogData` | **yes:** optional filter by head office and date; confirmation; audit-log entry (owner to confirm) |
| Service status | Per D8: only if AcMECloud and `AcMEDS` share a host, or `AcMEDS` exposes a status; otherwise dropped | `Tools/AcmeService` | **yes:** the rights check is enforced (legacy had none) |

## 5. Out of scope

- Re-implementing `AcMEDS` (a separate decision).
- **Not migrated** (D6): Execute Query (`ExcuteDatabaseQuery.aspx`), `DownloadFile.ashx`. **Delete Voucher** (`DeleteVouchers.aspx`) only as its own phase if the owner still needs it.

## 6. Acceptance checks

- [ ] A voucher XML uploaded in AcMECloud is picked up and imported by `AcMEDS` exactly like one uploaded in the legacy portal.
- [ ] The status grid matches the legacy page.
- [ ] Build 0 warnings, tests, `npm run check` in `admin`.
