# Phase 04: Admin Branch Office, Licence and Import

- **Status:** Draft (after phase 03)
- **Owner:** {owner}

## 1. Source (legacy)

| Legacy project | Page / screen | Path in the legacy source | Notes |
|---|---|---|---|
| AcMeERP | Branch office list | `AcMeERP/Module/Office/BranchOfficeView.aspx(.cs)` | Grid: HO Code, Code (BRANCH_PART_CODE), Name, System Type, Status, Sub Branch; export; empty import template. Admin actions: Add, Edit, Email, View, Delete, Status, **Generate License Key** |
| AcMeERP | Branch office add / edit | `AcMeERP/Module/Office/BranchOfficeAdd.aspx(.cs)` | Head Office (active only), Branch Part Code, Name, Third-Party Code, Deployment (Standalone / Client-Server), In-charge, Email, Phone, Mobile, Address, City, Country, State, Pincode, Country Code |
| AcMeERP | Licence | `AcMeERP/Module/Office/GenerateLicenseKey.aspx(.cs)` | Nodes, Cost, Year From / To, Institute, Third-Party mode / URL, Login URL, feature flags (Multilocation, Portal, LockMaster, MapLedger, MultiCurrency, AttachVouchers, AccessMultiDB, budget options, AutoBackup, AuditorRights), modules, report list. Every save inserts a **new** `branch_license` row |
| AcMeERP | Download key | `AcMeERP/Module/Software/DownloadKey.aspx(.cs)` | Approved branches; download one key or a zip of many (encrypted XML) |
| AcMeERP | Import branches | `AcMeERP/Module/Office/ImportBranches.aspx(.cs)` | Excel sheets `BranchOffice` and `GoverningMember` (columns in the analysis) |
| Bosco.Model | `BranchOfficeSystem`, `LicenseSystem`, `BranchLocationSystem` | `Bosco.Model/UIModel/Office/` | |
| Bosco.SQL | `BranchOffice.*`, `License.*`, `BranchLocation.FetchBranchLocation`, `ExecutiveMembers.Add` | `Bosco.SQL/OfficeSQL/BranchOfficeSQL.cs`, `LicenseSQL.cs`, `BranchLocationSQL.cs` | No stored procedures |

## 2. Target

| Service | Frontend app | Module / pages |
|---|---|---|
| `Administration` (owner decision D-07.6, 2026-11-27: only Auth, Administration and Masters use `admin_portal`) | `admin` | `branch-office`: Branch Office List, Branch Office Details, License, Download Key, Import Branches |

## 3. Existing database objects (used as they are, never changed)

| Database (legacy) | Kind | Exact name | Operations |
|---|---|---|---|
| admin_portal | table | `branch_office` | SELECT, INSERT, UPDATE, UPDATE STATUS / USER_CREATED_STATUS, DELETE |
| admin_portal | table | `branch_license` | SELECT (latest by LICENSE_ID DESC), INSERT, DELETE (with the branch) |
| admin_portal | table | `head_office`, `country`, `state` | SELECT |
| head-office DB | table | `branch_office` | INSERT, UPDATE, UPDATE STATUS, DELETE |
| head-office DB | table | `user_info` | INSERT (branch admin: USER_NAME = BRANCH_PART_CODE, role BranchAdmin) on first activation; UPDATE on edit |
| head-office DB | table | `branch_location` | SELECT (key file) |
| head-office DB | table | `master_executive_committee` | INSERT (import, sheet GoverningMember) |
| query | `BranchOffice.FetchAll`, `FetchAllToExport`, `View`, `Fetch`, `Add`, `Update`, `Delete`, `Status`, `FetchByBranchCodeAvailable`, `FetchBranchIdByBranchCode`, `FetchBOAUser`, `UpdateUserStatus`, `FetchByBranchCode`, `FetchBranchforKeyDownload`; `License.NewBranchUniqueCodeFetch`, `NewLicenseIdentificationNumberFetch`, `LicenseDetailsByBranchIdFetch` (direct replace: becomes parameters, reported), `LicenseDetailsByBranchCodeFetch`, `Add`, `DeleteLicenseByBranch` | | unchanged text |

The key file's encryption and XML layout come from `LicenseSystem.GetBranchOfficeLicense` and `GenerateLicenseKeyFile`. They must stay byte-compatible with the desktop product that reads them.

## 4. Endpoints and pages to build

| Endpoint or page | What it does | Who may use it | Differs from legacy? |
|---|---|---|---|
| Branch list (paged), export, view | | `Office/BranchOfficeView` | no |
| Branch add / update | BRANCH_OFFICE_CODE = HO code + part code (lower case); unique check; BRANCH_KEY_CODE = max + 1; portal then head-office DB; "Waiting for Approval" email | `Office/BranchOfficeAdd` / `BranchOfficeEdit` | no (D5 for the two writes) |
| Branch status | First activation creates the branch admin user | `Office/BranchOfficeApprove` | **yes:** no password in the email; branch name read directly, not through the WCF `DataSynchronizerClient` |
| Branch delete | Head-office DB, then licences, then portal | `Office/BranchOfficeDelete` | no |
| Licence get / save | Load the latest licence (or the branch); save inserts a new row with the next identification number | `Office/CreateLicenseKey` | no |
| Key download (one / many as zip) | Build the encrypted key XML in memory | `Tools/DownloadLicenseKey` | **yes:** no shared temp files or static lock |
| Import branches | Upload xlsx; validate every row; import | `Tools/ImportBranches` | **yes:** parsed in the service (no OLEDB/ACE); the head office is taken from each row explicitly; one result per row; the file is not kept |

## 5. Out of scope

- Sub-branches created by branch admins (branch-office portal phase).
- The "Cristo" parish list hard-coded in the licence page: kept as is unless the owner says otherwise.

## 6. Acceptance checks

- [ ] Add, edit, activate, delete a branch; the portal and the head-office DB match.
- [ ] A licence saved in AcMECloud produces a key file the current desktop product accepts.
- [ ] Importing the legacy template creates the same branches and governing members as the legacy page.
- [ ] Build 0 warnings, tests, `npm run check` in `admin`.
