# Phase 10: Delete Voucher and Execute Query

- **Status:** Draft (blocked by D2 and D6 of `../00-Analysis/ANALYSIS.md`; the owner decides whether these two menus are migrated at all)
- **Owner:** {owner}

Both menus are in the legacy admin menu (Tools). Both can destroy a head office's data, and the legacy versions have no audit, no confirmation and (Execute Query) no rights check. This phase lists what they do so the owner can decide; it is **not** to be implemented until the decisions in section 4 are taken.

## 1. Source (legacy)

| Legacy project | Page / screen | Path in the legacy source | Notes |
|---|---|---|---|
| AcMeERP | Delete Voucher | `AcMeERP/Module/Office/DeleteVouchers.aspx(.cs)` | Fields: Head Office (combo), Branch (combo), Delete button. The message says "for the given date period", but **there is no date field**: every voucher of the branch is deleted |
| AcMeERP | Execute Query | `AcMeERP/Module/Office/ExcuteDatabaseQuery.aspx(.cs)` | Fields: Head Office (combo), an update-query box, a select-query box; results grid. Runs **any SQL text** on the head office's database |
| Bosco.Model | `HeadOfficeSystem.FetchHeadOffice`, `BranchOfficeSystem.FetchBrachByHeadOffice`, `VoucherTransactionSystem.DeleteVoucherTrans(branchId)`, `ExecuteHeadOfficeUpdateQuery`, `ExecuteHeadOfficeSelectQuery` | `Bosco.Model/UIModel/Office/`, `Bosco.Model/Transaction/` | |
| Bosco.SQL | `HeadOffice.FetchHeadOfficeforCombo`, `BranchOffice.FetchBranchbyHeadOffice`, `VoucherMaster.DeleteCCVoucher`, `VoucherTransDetails.Delete`, `VoucherMaster.Delete`, `VoucherTransDetails.DeleteFDRenewal`, `VoucherTransDetails.DeleteFDAccount`, `VoucherMaster.DeleteOPBalance` | `Bosco.SQL/OfficeSQL/`, `Bosco.SQL/Transaction/` | No stored procedures |

## 2. Target (if migrated)

| Service | Frontend app | Module / pages |
|---|---|---|
| `Administration` (owner decision D-07.6, 2026-11-27: only Auth, Administration and Masters use `admin_portal`) | `admin` | `database-tools`: Delete Voucher (Execute Query only if the owner insists, section 4) |

## 3. Existing database objects (used as they are, never changed)

| Database (legacy) | Kind | Exact name | Operations |
|---|---|---|---|
| admin_portal | table | `head_office` | SELECT (combo) |
| head-office DB | table | `branch_office` | SELECT (combo) |
| head-office DB | table | `voucher_cc_trans`, `voucher_trans`, `voucher_master_trans`, `fd_renewal`, `fd_account`, `ledger_balance` | DELETE all rows of the branch, in this order |
| head-office DB | any | Execute Query: any table, any statement | any |

## 4. Endpoints and pages to build (owner decisions first)

**Delete Voucher.** Recommended only with these differences from the legacy:

| Endpoint or page | What it does | Who may use it | Differs from legacy? |
|---|---|---|---|
| Head office / branch combos | as legacy | `Tools/DeleteVoucher` | no |
| Preview | Counts the rows that would be deleted per table | `Tools/DeleteVoucher` | **yes** (new; owner to accept) |
| Delete | The six deletes in the legacy order | `Tools/DeleteVoucher` | **yes:** one transaction on the head-office DB; a typed confirmation (the branch code); an audit-log entry with the counts; a date range only if the owner wants one (the legacy deletes everything) |

Owner: is this still needed? Who uses it, and how often?

**Execute Query. Recommendation: do not migrate.**

- In the legacy, it runs any SQL with the application's database account.
- It has no rights check.
- Its update box always runs on a hard-coded head office (`bsgesp`), not the one chosen.
- AcMECloud's rule is that nothing is created or changed in the existing databases outside the existing objects.
- A DBA tool (MySQL Workbench with a named, audited account) covers the need.

If the owner still wants it, the minimum is:

- a read-only (SELECT-only) database account;
- one head office per call, resolved per D2;
- a row limit and a timeout;
- an audit-log entry with the query text and the user;
- the portal Admin role only.

## 5. Out of scope

- Any write or DDL through Execute Query.
- `DownloadFile.ashx` (not migrated, analysis D6).

## 6. Acceptance checks (Delete Voucher, if migrated)

- [ ] The preview counts match the rows deleted.
- [ ] A failure in any of the six deletes leaves the branch unchanged.
- [ ] The audit log has the user, head office, branch and counts.
- [ ] Build 0 warnings, tests, `npm run check` in `admin`.
