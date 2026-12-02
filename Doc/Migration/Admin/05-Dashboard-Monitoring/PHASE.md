# Phase 05: Admin Dashboard and Monitoring Lists

- **Status:** Draft (read only; after phases 03 and 04)
- **Owner:** {owner}

## 1. Source (legacy)

| Legacy project | Page / screen | Path in the legacy source | Notes |
|---|---|---|---|
| AcMeERP | Admin home | `AcMeERP/HomeLogin.aspx(.cs)` (portal panels) | Head offices to approve, branch offices to approve, new updates (current month, 5), licence renewal (expiring within 30 days), branches on more than one system |
| AcMeERP | Branch Logged History | `AcMeERP/Module/Office/Branch_Logged_History.aspx(.cs)` | Filter: date. Columns: HO Code, HO Name, Branch Office Name, Location, Logged On, License Key, Remarks; Excel |
| AcMeERP | Branch Location Logged History | `AcMeERP/Module/Office/Branch_Location_Logged_History.aspx(.cs)` | Master: HO Code, HO Name, BO Code, Branch, No. of Systems; detail: BO Code, Location, Licence Key Number, Logged On, Remarks; Excel |
| AcMeERP | HO wise Branch List / Details / Count | `AcMeERP/Module/Office/HeadOfficeListBranchOffice.aspx`, `HeadOfficeListBranchOfficeDetailed.aspx`, `HeadOfficeListBranchCount.aspx` | Excel each |
| Bosco.SQL | `BranchOffice.FetchBranchLoggedInfoByHeadOfficeCode`, `FetchBranchHistoryMoreThanOneSystemByBranchLocation`, `...ByBranch`, `FetchHeadOfficewiseBranchOffice`, `...Detailed`, `...Count`, `FetchAllBranchOffice`, `FetchRenewalBranchOfficeByDays`; `HeadOffice.FetchAllHeadOffice`; `Software.FetchByCurrentMonth` | `Bosco.SQL/OfficeSQL/BranchOfficeSQL.cs`, `HeadOfficeSQL.cs`, `Software/SoftwareSQL.cs` | No stored procedures |

## 2. Target

| Service | Frontend app | Module / pages |
|---|---|---|
| `Administration` (Dashboard and the monitoring lists (owner decision D-07.6, 2026-11-27: only Auth, Administration and Masters use `admin_portal`)); endpoints in `../00-Analysis/SERVICES.md` sections 2 and 4 | `admin` | `dashboard` (existing module: replace the placeholder), `monitoring`: Branch Logged History, Branch Location Logged History, HO Wise Branch List, HO Wise Branch Details, HO Wise Branch Count |

## 3. Existing database objects (used as they are, never changed)

All on `admin_portal`: `branch_logged_history`, `head_office`, `branch_office`, `branch_license`, `software`. Queries as named in section 1, text unchanged. `FetchBranchLoggedInfoByHeadOfficeCode` uses direct replace, so it becomes typed parameters and is reported. No legacy query pages its results.

## 4. Endpoints and pages to build

| Endpoint or page | What it does | Who may use it | Differs from legacy? |
|---|---|---|---|
| Dashboard summary | The five legacy panels; renewal and multi-system lists load on demand | portal user | no |
| Branch logged history (by date, HO) | | `Tools/BranchLoggedHistory` | **yes:** server paging (owner to allow repository paging; the table grows without limit); the hard-coded HO `"test"` fallback is dropped |
| Branch location logged history | Master list + detail per branch on expand | `Tools/BranchLocationLoggedHistory` | **yes:** detail fetched per branch on demand, not all in ViewState |
| HO wise list / details / count | | `Tools/HOwiseBranchList`, `BranchListInfo`, `BranchListCount` | **yes:** rights checked by activity, not by the login name "ADMIN" |
| Excel export of each list | | same as the list | no |

Legacy query defects kept unless the owner says otherwise: the count is grouped by name, and the LEFT JOIN behaves as an inner join. Both are reported.

## 5. Out of scope

- The head-office / branch dashboards of `HomeLogin.aspx`.

## 6. Acceptance checks

- [ ] Each list shows the same rows as the legacy page for the same data and filter.
- [ ] The logged-history list stays responsive with a large `branch_logged_history`.
- [ ] Build 0 warnings, tests, `npm run check` in `admin`.
