# Phase 03: Admin Head Office

- **Status:** Draft (blocked by D2, D3 and D5 of `../00-Analysis/ANALYSIS.md`)
- **Owner:** {owner}

## 1. Source (legacy)

| Legacy project | Page / screen | Path in the legacy source | Notes |
|---|---|---|---|
| AcMeERP | Head office list | `AcMeERP/Module/Office/HeadOfficeView.aspx(.cs)` | Grid: Code, Name, Belongs To, Type, Status (Created / Activated / Deactivated); export to Excel. Actions: Add, Edit, Status, DB (connection popup), Email (resend login), Delete |
| AcMeERP | Head office add / edit | `AcMeERP/Module/Office/HeadOfficeAdd.aspx(.cs)` | HO Code (6 chars, also the HO admin user name), Name, Type, Belongs To, Org Mail (first = admin, rest CC), Designation, In-charge, Address, Country, State, City, Pincode, Country Code, Mobile, Phone, secondary contact, Accounting Period Type (editable while Created). DB panel on add only |
| Bosco.Model | `HeadOfficeSystem`, `AccouingPeriodSystem.InsertAndActivateAccYear`, `UserSystem.SaveUser` | `Bosco.Model/UIModel/Office/HeadOfficeSystem.cs` | |
| Bosco.DAO | Database creation | `Bosco.DAO/RestoreDatabase.cs` + embedded `ACPERP_HO.sql` | **Not migrated** (D3) |
| Bosco.SQL | `HeadOffice.*` | `Bosco.SQL/OfficeSQL/HeadOfficeSQL.cs`; `AccountingPeriod.InsertAccountingYear`, `FetchAccountingYearType` | No stored procedures |

## 2. Target

| Service | Frontend app | Module / pages |
|---|---|---|
| `Administration` (owner decision D-07.6, 2026-11-27: only Auth, Administration and Masters use `admin_portal`) | `admin` | `head-office`: Head Office List, Head Office Details, Database Connection (if D2 keeps it in the UI), Activation |

## 3. Existing database objects (used as they are, never changed)

| Database (legacy) | Kind | Exact name | Operations |
|---|---|---|---|
| admin_portal | table | `head_office` | SELECT, INSERT, UPDATE, UPDATE STATUS, UPDATE USER_CREATED_STATUS, DELETE; HOST_NAME / DB_NAME / USERNAME / PASSWORD only per D2 |
| admin_portal | table | `head_office_type`, `country`, `state` | SELECT (combos) |
| admin_portal | table | `branch_office` | SELECT (`FetchBranch`: active branches block a deactivation) |
| head-office DB | table | `head_office` | INSERT, UPDATE, UPDATE STATUS, DELETE (copy of the portal row, DB fields blank) |
| head-office DB | table | `user_info` | INSERT (HO admin: USER_NAME = HO code, role Admin) on first activation |
| head-office DB | table | `accounting_year` | INSERT on activation |
| both | query | `HeadOffice.FetchAll`, `FetchAllToExport`, `Fetch`, `FetchByCode`, `Add`, `Update`, `Delete`, `Status`, `FetchBranch`, `FetchHOAUser`, `UpdateUserStatus`, `FecthType`, `FetchCountry`, `FetchState`, `FetchDatabase`, `UpdateDB` | unchanged text |

## 4. Endpoints and pages to build

| Endpoint or page | What it does | Who may use it | Differs from legacy? |
|---|---|---|---|
| Head office list (paged), export | `HeadOffice.FetchAll` / `FetchAllToExport` | `Office/HeadOfficeView` | no |
| Head office add | Code must be free (`FetchByCode`); saves to `admin_portal`, then to the head office's DB; email "Waiting for Approval" | `Office/HeadOfficeAdd` | **yes:** no `CREATE DATABASE` and no schema script (D3): the head-office DB must already exist; the connection is registered per D2; a failed head-office write is reported, not ignored |
| Head office update | Portal, then head-office DB | `Office/HeadOfficeEdit` | no |
| Status (activate / deactivate) | Deactivation refused while active branches exist; first activation creates the HO admin user and sets USER_CREATED_STATUS; activation email | `Office/HeadOffficeApprove` | **yes:** the accounting year is inserted only if none exists (legacy inserted one per toggle); the email carries no password (D4) |
| Resend login | Email to the HO admin | `Office/CommunicateLoginInfo` | **yes:** a reset link, not the password |
| Database connection | View / change the head office's DB reference | `Office/UpdateDatbaseConnection` (legacy name) | **yes:** per D2; the password is never sent to the browser |
| Delete | Head-office DB first, then portal | `Office/HeadOfficeDelete` | **yes:** refused while branches exist (owner to confirm) |

Writes to two databases follow D5 (portal first, partial failure reported and logged).

## 5. Out of scope

- Creating or dropping MySQL databases or accounts.
- Head-office users editing their own head office (head-office portal phase).
- The in-memory URL route per head-office code (`RouteTable.Routes.MapPageRoute`).

## 6. Acceptance checks

- [ ] Add, edit, activate, deactivate and delete a head office against a pre-provisioned head-office DB; both databases hold the same row after each step.
- [ ] First activation creates exactly one HO admin user and one accounting year; toggling again creates none.
- [ ] No response contains a DB password.
- [ ] Build 0 warnings, tests, `npm run check` in `admin`.
