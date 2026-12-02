# Head Office Portal: Menu Inventory

- **Source (owner, 2026-12-01):** `D:\Bharath\Source\Back up\Sept\git portal\git portal 10-09\AcMeERP\SiteMap\headofficemenu.sitemap` (byte-identical to the `PortalSource new` copy first analysed; line numbers below are those of the owner's copy) (148 active nodes: Home, 9 main menus, 44 submenus, 86 child menus, 8 nodes on a fourth level), `MasterPage/HomeLoginMaster.Master.cs` (hide rules), the page code (rights checks), the activity catalogue (`Bosco.DAO/ACPERP_HO.sql`, `MasterPage/Menus and Activity/Activity_HeadOffice.xls`). Commented-out nodes are not listed.
- **Date:** 2026-12-01. Status: Draft for the owner.

**Columns:**
- **Module / Activity:** the legacy `ModuleCode/ActivityCode` of the node.
- **Tasks:** the task rights the page checks for its buttons.
- **bold page check:** the page checks a different code than the menu node.
- **cat:** the pair has a row in the legacy catalogue (`rights_activities` seed).
- **Proposed route:** `/{module}/{sub-module}/{child}` in kebab-case (HO-Q7).
- **Service:** a proposal; each phase confirms it.
- **Status:**
  - **01**: built in phase HeadOffice 01.
  - **Pending**: the menu entry is shown, and its page says "Under Development".

## 1. Inventory

| # | Main menu | Submenu | Child menu | Legacy page | Module / Activity | Tasks (page check) | cat | Proposed route | Service | Status |
|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Home | | | /homelogin.aspx?p=t | – | – | – | `/` | Reports (panels) | **01** (shell, organization and user; the panels are Pending) |
| 1 | Users | | | – | User / UserView | folder | no | – | – | – |
| 2 | Users | User | | /module/user/userview.aspx | User / UserView | page User/UserView | no | `/users/user` | Auth | Pending (HO 02) |
| 3 | Users | User Role | | /module/user/roleview.aspx | User / UserRoleView | none | no | `/users/user-role` | Auth | Pending (HO 02) |
| 4 | Users | User Rights | | /module/user/userrights.aspx | User / UserRights | page User/UserRights | no | `/users/user-rights` | Auth | Pending (HO 02) |
| 5 | Users | Change Password | | /module/user/changepassword.aspx | (none: always shown) | none | – | `/change-password` (profile menu, as admin) | Auth | **01** (HO-Q9) |
| 6 | Office | | | – | Office / BranchOfficeView | folder | yes | – | – | – |
| 7 | Office | Branch Office | | /module/office/branchofficeview.aspx | Office / BranchOfficeView | BranchOfficeAdd, BranchOfficeApprove, CommunicateLoginInfo, BranchOfficeEdit, BranchOfficeDelete | yes | `/office/branch-office` | Office | Pending |
| 8 | Office | Branch Location | | /module/office/BranchLocationView.aspx | Office / BranchLocationView | none | no | `/office/branch-location` | Office | Pending |
| 9 | Office | Refresh Ledger Balance | | /module/office/RefreshBalance.aspx | Office / RefreshBalance | none | no | `/office/refresh-ledger-balance` | Finance | Pending |
| 10 | Data | | | – | Data / LegalEntityView | folder | no | – | – | – |
| 11 | Data | Finance Masters | | – | Data / LegalEntityView | folder | no | – | – | – |
| 12 | Data | Finance Masters | Accounting Period | /module/master/AccountingPeriodView.aspx | Data / AccountingPeriod | none | no | `/data/finance-masters/accounting-period` | Finance | Pending |
| 13 | Data | Finance Masters | Ledger Group | /module/master/ledgergroup.aspx | Data / LedgerGroupView | LedgerGroupAdd, Edit, Delete | yes | `/data/finance-masters/ledger-group` | Finance | Pending |
| 14 | Data | Finance Masters | Ledger | /module/master/ledgerview.aspx | Data / LedgerView | LedgerAdd, Edit, Delete | yes | `/data/finance-masters/ledger` | Finance | Pending |
| 15 | Data | Finance Masters | Project Category | /module/master/projectcategoryview.aspx | Data / ProjectCategoryView | ProjectCategoryAdd, Edit, Delete | yes | `/data/finance-masters/project-category` | Finance | Pending |
| 16 | Data | Finance Masters | Project | /module/master/projectview.aspx | Data / ProjectView | ProjectAdd, Edit, Delete | yes | `/data/finance-masters/project` | Finance | Pending |
| 17 | Data | Finance Masters | FC Purpose | /module/master/fcpurposeview.aspx | Data / FCPurposeView | FCPurposeAdd, Edit, Delete | no | `/data/finance-masters/fc-purpose` | Finance | Pending |
| 18 | Data | Finance Masters | Generalate Ledger Group | /module/master/GeneralateLedger.aspx | Data / GeneralateLedgerGroup | none (commented out) | no | `/data/finance-masters/generalate-ledger-group` | Finance | Pending |
| 19 | Data | Finance Masters | Lock Vouchers | /module/master/LockVoucherView.aspx | Data / LockVoucherView | page **Data/AuditLockView**; LockVoucherAdd, Edit, Delete | no | `/data/finance-masters/lock-vouchers` | Finance | Pending |
| 20 | Data | Statutary Masters | | – | Data / GoverningMemberView | folder | no | – | – | – |
| 21 | Data | Statutary Masters | Legal Entity | /module/master/legalentityview.aspx | Data / LegalEntityView | LegalEntityAdd, Edit, Delete | no | `/data/statutory-masters/legal-entity` | Masters (HO db) | Pending |
| 22 | Data | Statutary Masters | Governing Bodies | /module/master/GoverningMemberView.aspx | Data / GoverningMemberView | GoverningMemberAdd, Edit, Delete | no | `/data/statutory-masters/governing-bodies` | Masters (HO db) | Pending |
| 23 | Data | Statutary Masters | Map Governing Bodies | /module/master/GoverningMemberMapping.aspx | Data / MapGoverningBody | none | no | `/data/statutory-masters/map-governing-bodies` | Mapping | Pending |
| 24 | Data | Statutary Masters | TDS Section | /module/master/TDSSectionView.aspx | Data / TDSSectionView | none | no | `/data/statutory-masters/tds-section` | Finance | Pending |
| 25 | Data | Statutary Masters | Nature of Payments | /module/master/TDSPaymentNature.aspx | Data / TDSPaymentNatureView | none | no | `/data/statutory-masters/nature-of-payments` | Finance | Pending |
| 26 | Data | Statutary Masters | Deductee Type | /module/master/TDSDeducteeType.aspx | Data / TDSDeducteeTypeView | none | no | `/data/statutory-masters/deductee-type` | Finance | Pending |
| 27 | Data | Statutary Masters | TDS Policy | /module/master/TDSPolicyView.aspx | Data / TDSPolicyView | page Data/TDSPolicyView | no | `/data/statutory-masters/tds-policy` | Finance | Pending |
| 28 | Data | Statutary Masters | Duty Tax | /module/master/TDSDutyTax.aspx | Data / TDSDutyTaxView | none | no | `/data/statutory-masters/duty-tax` | Finance | Pending |
| 29 | Data | Mapping | | – | Data / GoverningMemberView | folder | no | – | – | – |
| 30 | Data | Mapping | Map Projects | /module/office/ProjectMapping.aspx | Data / MapProjectToBranch | page **Tools/MapProjectToBranch** | no | `/data/mapping/map-projects` | Mapping | Pending |
| 31 | Data | Mapping | Map Locations | /module/office/ProjectLocationMapping.aspx | Data / MapProjectToLocation | page **Tools/MapProjectToBranch** | no | `/data/mapping/map-locations` | Mapping | Pending |
| 32 | Data | Mapping | Map Ledgers | /module/master/LedgerMapping.aspx | Data / MapLedgerstoBranch | none | no | `/data/mapping/map-ledgers` | Mapping | Pending |
| 33 | Data | Mapping | Map Projects to User | /module/office/ProjectUserMapping.aspx | Data / MapProjectToUser | page **Tools/MapProjectToBranch** | no | `/data/mapping/map-projects-to-user` | Mapping | Pending |
| 34 | Data | Mapping | Map Branch to User | /module/office/BranchUserMapping.aspx | Data / MapBranchToUser | page **Tools/MapProjectToBranch** | no | `/data/mapping/map-branch-to-user` | Mapping | Pending |
| 35 | Data | Mapping | Map Subsidy Ledgers | /module/master/MapSubsidyLedgers.aspx | Data / MapSubsidyLedgers | none | no | `/data/mapping/map-subsidy-ledgers` | Mapping | Pending |
| 36 | Data | Mapping | Map Generalate Ledgers | /module/master/GeneralateLedgerMapping.aspx | Data / MAPGENERALATELEDGERS | none | no | `/data/mapping/map-generalate-ledgers` | Mapping | Pending (R4, R5) |
| 37 | Data | Mapping | Map Generalate Ledgers by Project Category Group | /module/master/SDBGeneralateLedgerMapping.aspx | Data / PCGGeneralateLedgerMapping | none | no | `/data/mapping/map-generalate-ledgers-by-category-group` | Mapping | Pending (R3) |
| 38 | Data | Mapping | Generalate Opening Balance | /module/master/GeneralateOPBalance.aspx | Data / GENERALATEOPENING | none | no | `/data/mapping/generalate-opening-balance` | Finance | Pending (R3) |
| 39 | Data | Vouchers | | – | Data / VoucherView | folder | no | – | – | – |
| 40 | Data | Vouchers | Vouchers | /module/master/VoucherView.aspx | Data / VoucherView | page Data/VoucherView | no | `/data/vouchers/vouchers` | Finance | Pending |
| 41 | Data | Vouchers | Fixed Deposit | /module/master/FDRegisters.aspx | Data / FDRegistersView | none | no | `/data/vouchers/fixed-deposit` | Investments | Pending |
| 42 | Data | Vouchers | Amendments | /module/master/AmendmentsView.aspx | Data / AmendmentView | page Data/AmendmentView | no | `/data/vouchers/amendments` | Finance | Pending |
| 43 | Data | Budget | | – | Data / Budget | folder | no | – | – | – (R1: hidden for SDBINM) |
| 44 | Data | Budget | Approve Budget | /module/master/Budget.aspx | Data / ApproveBudget | none | no | `/data/budget/approve-budget` | Budget | Pending (R1) |
| 45 | Data | Budget | Approve Budget (Mysore) | /module/master/BudgetMysore.aspx | Data / MysoreApproveBudget | none | no | `/data/budget/approve-budget-mysore` | Budget | Pending (R1: DIOMYS only) |
| 46 | Data | Settings | | – | Data / SETTINGS | folder | no | – | – | – (R3) |
| 47 | Data | Settings | Global Setting | /module/office/HeadOfficeGlobalSettings.aspx | Data / SETTINGS | page **Office/BranchOfficeAdd** | no | `/data/settings/global-setting` | Utilities | Pending (R3) |
| 48 | Data | Settings | Disable/Approve Branch Receipt Module | /module/office/LCBranchEnableTrackRequests.aspx | Data / RequestReceiptModule | page **Data/BranchOfficeAdd** | no | `/data/settings/branch-receipt-module` | Utilities | Pending (R3) |
| 49 | Budget | | | – | BudgetINM / BudgetINM | folder | no | – | – | – (R9: SDBINM only) |
| 50 | Budget | Budget Approved | | /module/master/BudgetNewINM.aspx | BudgetINM / BudgetINM | none | no | `/budget/budget-approved` | Budget | Pending (R9: SDBINM only) |
| 51 | Monitor | | | – | Monitor / Monitor | folder | no | – | – | – (R9: INMPDO only) |
| 52 | Monitor | Project Details | | /module/master/ProjectViewMonitor.aspx | ProjectDetails / ProjectDetails | page **Data/ProjectViewMonitor**; ProjectEdit | no | `/monitor/project-details` | Reports | Pending (R9) |
| 53 | Reports | | | – | ReportAbstract / MonthlyAbstract | folder | no | – | – | – |
| 54 | Reports | Masters | | – | ReportMasters / HeadOfficeLedgers | folder | no | – | – | – (S) |
| 55 | Reports | Masters | Head Office Ledgers | /Report/ReportCriteriaPortal.aspx?rid=RPT-052 | ReportMasters / HeadOfficeLedgers | page Tools/UploadVoucherFile* | no | `/reports/masters/head-office-ledgers` | Reports | Pending (S) |
| 56 | Reports | Masters | Head Office Project | …?rid=RPT-186 | ReportMasters / HeadOfficeProject | * | no | `/reports/masters/head-office-project` | Reports | Pending |
| 57 | Reports | Masters | Branch Bank Accounts | …?rid=RPT-059 | ReportMasters / BranchBankList | * | no | `/reports/masters/branch-bank-accounts` | Reports | Pending |
| 58 | Reports | Masters | Branch-wise Balance | …?rid=RPT-060 | ReportMasters / BranchwiseBalance | * | no | `/reports/masters/branch-wise-balance` | Reports | Pending |
| 59 | Reports | Masters | Branch Data Status | …?rid=RPT-061 | ReportMasters / BranchDataStatus | * | no | `/reports/masters/branch-data-status` | Reports | Pending |
| 60 | Reports | Masters | Branch Recent Export Details | …?rid=RPT-067 | ReportMasters / "Branch Export Voucher" (spaces in the code) | * | no | `/reports/masters/branch-recent-export-details` | Reports | Pending |
| 61 | Reports | Masters | Details of all Institution (Subsidy/Contribution) | …?rid=RPT-053 | ReportMasters / HeadOfficeLedgers (same code as 55) | * | no | `/reports/masters/institution-details` | Reports | Pending (S) |
| 62 | Reports | Masters | Foreign Institution Details (Subsidy/Contribution) | …?rid=RPT-054 | ReportMasters / ForeignInstitutionDetails | * | no | `/reports/masters/foreign-institution-details` | Reports | Pending |
| 63 | Reports | Masters | Categorywise Institution Details (Subsidy/Contribution) | …?rid=RPT-055 | ReportMasters / CategoryWiseInstitutionDetails | * | no | `/reports/masters/category-wise-institution-details` | Reports | Pending |
| 64 | Reports | Abstract | | – | ReportAbstract / MonthlyAbstract | folder | no | – | – | – |
| 65 | Reports | Abstract | Monthly - Receipts | …?rid=RPT-001 | ReportAbstract / MonthlyReceipt | * | yes | `/reports/abstract/monthly-receipts` | Reports | Pending |
| 66 | Reports | Abstract | Monthly - Payments | …?rid=RPT-002 | ReportAbstract / MonthlyPayment | * | yes | `/reports/abstract/monthly-payments` | Reports | Pending |
| 67 | Reports | Abstract | Monthly - Receipts and Payments | …?rid=RPT-003 | ReportAbstract / MonthlyReceiptPayment | * | yes | `/reports/abstract/monthly-receipts-and-payments` | Reports | Pending |
| 68 | Reports | Abstract | Multi - Receipts | …?rid=RPT-004 | ReportAbstract / MultiabstractReceipt | * | yes | `/reports/abstract/multi-receipts` | Reports | Pending |
| 69 | Reports | Abstract | Multi - Payments | …?rid=RPT-005 | ReportAbstract / MultiabstractPayment | * | yes | `/reports/abstract/multi-payments` | Reports | Pending |
| 70 | Reports | Abstract | Multi - Receipts and Payments | …?rid=RPT-006 | ReportAbstract / MultiabstractPaymentReceipt | * | yes | `/reports/abstract/multi-receipts-and-payments` | Reports | Pending |
| 71 | Reports | Bank Activities | | – | ReportBankActivities / BankBalanceStatement | folder | yes | – | – | – (R10, S) |
| 72 | Reports | Bank Activities | Bank Balance Statement | …?rid=RPT-014 | ReportBankActivities / BankBalanceStatement | * | yes | `/reports/bank-activities/bank-balance-statement` | Reports | Pending (R10, S) |
| 73 | Reports | Bank Activities | Fixed Deposit Statement | …?rid=RPT-015 | ReportBankActivities / FixedDepositStatement | * | no | `/reports/bank-activities/fixed-deposit-statement` | Reports | Pending (R10) |
| 74 | Reports | Books of Accounts | | – | ReportBookofAccounts / CashandBankBook | folder | yes | – | – | – (R4, R10) |
| 75 | Reports | Books of Accounts | Cash Journal | …?rid=RPT-016 | ReportBookofAccounts / CashJournal | * | yes | `/reports/books-of-accounts/cash-journal` | Reports | Pending |
| 76 | Reports | Books of Accounts | Bank Journal | …?rid=RPT-017 | ReportBookofAccounts / BankJournal | * | yes | `/reports/books-of-accounts/bank-journal` | Reports | Pending |
| 77 | Reports | Books of Accounts | Cash and Bank Book | …?rid=RPT-011 | ReportBookofAccounts / CashandBankBook | * | yes | `/reports/books-of-accounts/cash-and-bank-book` | Reports | Pending (R4, R10) |
| 78 | Reports | Books of Accounts | Ledger | …?rid=RPT-012 | ReportBookofAccounts / Ledger | * | yes | `/reports/books-of-accounts/ledger` | Reports | Pending |
| 79 | Reports | Books of Accounts | Cash Daily Balance | …?rid=RPT-018 | ReportBookofAccounts / CashDailyBalance | * | yes | `/reports/books-of-accounts/cash-daily-balance` | Reports | Pending (S) |
| 80 | Reports | Books of Accounts | Bank Daily Balance | …?rid=RPT-019 | ReportBookofAccounts / BankDailyBalance | * | yes | `/reports/books-of-accounts/bank-daily-balance` | Reports | Pending (S) |
| 81 | Reports | Books of Accounts | Financial Position | …?rid=RPT-066 | ReportBookofAccounts / FinancialPosition | * | no | `/reports/books-of-accounts/financial-position` | Reports | Pending (S) |
| 82 | Reports | Final Accounts | | – | ReportFinalAccounts / AccountsTrialBalance | folder | yes | – | – | – (R10) |
| 83 | Reports | Final Accounts | Trial Balance | …?rid=RPT-030 | ReportFinalAccounts / AccountsTrialBalance | * | yes | `/reports/final-accounts/trial-balance` | Reports | Pending (R10) |
| 84 | Reports | Final Accounts | Receipts and Payments | …?rid=RPT-027 | ReportFinalAccounts / ACCOUNTSRECEIPTSANDPAYMENTS | * | yes | `/reports/final-accounts/receipts-and-payments` | Reports | Pending (R6) |
| 85 | Reports | Final Accounts | Receipts and Payments (SAP) | …?rid=RPT-183 | ReportFinalAccounts / SAPACCOUNTSRECEIPTSANDPAYMENTS | * | no | (same route, variant by code) | Reports | Pending (R6: SAP only) |
| 86 | Reports | Final Accounts | Income and Expenditure | …?rid=RPT-028 | ReportFinalAccounts / AccountsIncomeandExpenditure | * | yes | `/reports/final-accounts/income-and-expenditure` | Reports | Pending |
| 87 | Reports | Final Accounts | Balance Sheet | …?rid=RPT-031 | ReportFinalAccounts / ACCOUNTSBALANCESHEET | * | yes | `/reports/final-accounts/balance-sheet` | Reports | Pending (R7) |
| 88 | Reports | Final Accounts | Balance Sheet (SAP) | …?rid=RPT-184 | ReportFinalAccounts / SAPACCOUNTSBALANCESHEET | * | no | (same route, variant by code) | Reports | Pending (R7: SAP only) |
| 89 | Reports | Final Accounts | Profit and Loss Branch-wise | …?rid=RPT-182 | ReportFinalAccounts / AccountsPL | * | no | `/reports/final-accounts/profit-and-loss-branch-wise` | Reports | Pending (S) |
| 90 | Reports | Final Accounts | Province Percentage | …?rid=RPT-197 | ReportFinalAccounts / ProvincePercentageReports | * | no | `/reports/final-accounts/province-percentage` | Reports | Pending (new copy only) |
| 91 | Reports | Branch Analysis | | – | ReportFinalAccounts / AccountsTrialBalance | folder | yes | – | – | – (R10) |
| 92 | Reports | Branch Analysis | Branch-Wise Income and Expense (Month-Wise) | …?rid=RPT-050 | ReportFinalAccounts / CommunityIncomeExpenseMonthWise | * | no | `/reports/branch-analysis/income-expense-month-wise` | Reports | Pending |
| 93 | Reports | Branch Analysis | Branch-Wise Income and Expense (Year-Wise) | …?rid=RPT-188 | ReportFinalAccounts / CommunityIncomeExpenseYearWise | * | no | `/reports/branch-analysis/income-expense-year-wise` | Reports | Pending |
| 94 | Reports | Branch Analysis | Branch Location-Wise Income and Expense (Year-Wise) | …?rid=RPT-189 | ReportFinalAccounts / CommunityLocationIncomeExpenseYearWise | * | no | `/reports/branch-analysis/location-income-expense-year-wise` | Reports | Pending |
| 95 | Reports | Branch Analysis | Branch and Category-Wise Ledger | …?rid=RPT-051 | ReportFinalAccounts / CollectiveLedgerReport | * | yes | `/reports/branch-analysis/branch-and-category-wise-ledger` | Reports | Pending |
| 96 | Reports | Branch Analysis | Branch-Wise Fixed Asset Investments (Year-Wise) | …?rid=RPT-187 | ReportFinalAccounts / BranchWiseInvestments | * | no | `/reports/branch-analysis/fixed-asset-investments` | Reports | Pending |
| 97 | Reports | Branch Analysis | Branch-Wise Monthly Ledger Summary | …?rid=RPT-058 | ReportFinalAccounts / MonthWiseLedgerReport | * | no | `/reports/branch-analysis/monthly-ledger-summary` | Reports | Pending |
| 98 | Reports | Foreign Contribution | | – | ReportForeignContribution / FCPurpose | folder | yes | – | – | – (R10, S) |
| 99 | Reports | Foreign Contribution | FC Purpose | …?rid=RPT-020 | ReportForeignContribution / FCPurpose | * | yes | `/reports/foreign-contribution/fc-purpose` | Reports | Pending (R10, S) |
| 100 | Reports | Foreign Contribution | FC Purpose Donor Institutional | …?rid=RPT-021 | ReportForeignContribution / FCPurposeDonorInstitutional | * | yes | `/reports/foreign-contribution/fc-purpose-donor-institutional` | Reports | Pending |
| 101 | Reports | Foreign Contribution | FC Purpose Donor Individual | …?rid=RPT-022 | ReportForeignContribution / FCPurposeDonorIndividual | * | yes | `/reports/foreign-contribution/fc-purpose-donor-individual` | Reports | Pending |
| 102 | Reports | Foreign Contribution | FC Country | …?rid=RPT-042 | ReportForeignContribution / FCCountry | * | yes | `/reports/foreign-contribution/fc-country` | Reports | Pending |
| 103 | Reports | Budget | | – | FinalBudgetData / BudgetDetails | folder | yes | – | – | – (R1, R10) |
| 104 | Reports | Budget | Budget Details | …?rid=RPT-048 | FinalBudgetData / BudgetDetails | * | yes | `/reports/budget/budget-details` | Reports | Pending (R1, R10) |
| 105 | Reports | Budget | Budget Variance | …?rid=RPT-046 | FinalBudgetData / BudgetVariance | * | yes | `/reports/budget/budget-variance` | Reports | Pending |
| 106 | Reports | Budget | Mysore Budget | …?rid=RPT-171 | FinalBudgetData / BudgetApprovalByMonth | * | no | `/reports/budget/mysore-budget` | Reports | Pending |
| 107 | Reports | Budget | Budget Proposed and Approved Details | …?rid=RPT-180 | FinalBudgetData / BudgetView | * | no | `/reports/budget/proposed-and-approved` | Reports | Pending |
| 108 | Reports | Generalate Reports | | – | REPORTGENERALATE / REPORTGENERALATE | folder | no | – | – | – (R8, R10) |
| 109 | Reports | Generalate Reports | Rendiconto Report | – | Rendiconto / REPORTGENERALATE1 | folder (level 3) | no | – | – | – (R3) |
| 110 | Reports | Generalate Reports | Rendiconto Report > Profit and Loss - Summary | …?rid=RPT-062 | REPORTGENERALATE / LegalEntitywiseConsolidatedIE | * | no (catalogue module is `ReportGeneralate`) | `/reports/generalate/rendiconto/profit-and-loss-summary` | Reports | Pending |
| 111 | Reports | Generalate Reports | Rendiconto Report > Profit and Loss - Detailed | …?rid=RPT-063 | REPORTGENERALATE / LegalEntitywiseIE | * | no | `/reports/generalate/rendiconto/profit-and-loss-detailed` | Reports | Pending |
| 112 | Reports | Generalate Reports | Rendiconto Report > Balance Sheet | …?rid=RPT-065 | REPORTGENERALATE / BalanceSheetGeneralate | * | no | `/reports/generalate/rendiconto/balance-sheet` | Reports | Pending |
| 113 | Reports | Generalate Reports | Rendiconto Report(Verification) | – | REPORTGENERALATE / REPORTGENERALATE2 | folder (level 3) | no | – | – | – (R3) |
| 114 | Reports | Generalate Reports | Rendiconto Report(Verification) > Receipts and Payments | …?rid=RPT-079 | REPORTGENERALATE / ReportGeneralateRP | * | no | `/reports/generalate/verification/receipts-and-payments` | Reports | Pending |
| 115 | Reports | Generalate Reports | Rendiconto Report(Verification) > Profit and Loss - Summary | …?rid=RPT-068 | REPORTGENERALATE / ReportGeneralateInterAccVerification | * | no | `/reports/generalate/verification/profit-and-loss-summary` | Reports | Pending |
| 116 | Reports | Generalate Reports | Rendiconto Report(Verification) > Profit and Loss - Detailed | …?rid=RPT-078 | REPORTGENERALATE / ReportGeneralatePLVerification | * | no | `/reports/generalate/verification/profit-and-loss-detailed` | Reports | Pending |
| 117 | Reports | Generalate Reports | Rendiconto Report(Verification) > Profit and Loss - Branch Summary | …?rid=RPT-190 | REPORTGENERALATE / ReportGeneralateInterAccVerificationByBranch | * | no | `/reports/generalate/verification/profit-and-loss-branch-summary` | Reports | Pending |
| 118 | Reports | Generalate Reports | Rendiconto Report(Verification) > Balance Sheet | …?rid=RPT-077 | REPORTGENERALATE / ReportGeneralateBalanceSheetVerification | * | no | `/reports/generalate/verification/balance-sheet` | Reports | Pending |
| 119 | Reports | Generalate Reports | Generalate Ledger Balance | …?rid=RPT-178 | GeneralateLedgerBalance / GeneralateLedgerBalance | * | no | `/reports/generalate/generalate-ledger-balance` | Reports | Pending (R4, R5) |
| 120 | Reports | Generalate Reports | Community Reports | /module/Software/acmeerp_branch_reports.aspx?typeid=1 | CommunityGeneralateReport / CommunityGeneralateReport | page **Tools/UploadVoucherFile** | no | `/reports/generalate/community-reports` | Tools | Pending (R5: FMA only) |
| 121 | Reports | Annual Reports | | – | GeneralateAnnualReports / GeneralateAnnualReports | folder | no | – | – | – (R2: FDCCSI only; R10) |
| 122 | Reports | Annual Reports | Annual Report - Community | …?rid=RPT-170 | GeneralateAnnualReports / ActivityBasedFDCCSICommunityAnnualReport | * | no | `/reports/annual-reports/community` | Reports | Pending |
| 123 | Reports | Annual Reports | Annual Report - Apostolic Activities | …?rid=RPT-179 | GeneralateAnnualReports / ActivityBasedFDCCSIApostolicAnnualReport | * | no | `/reports/annual-reports/apostolic-activities` | Reports | Pending |
| 124 | Reports | Annual Reports | Budget - Community | …?rid=RPT-175 | GeneralateAnnualReports / GeneralateAnnualReportsApostolicBudget (title and code swapped) | * | no | `/reports/annual-reports/budget-community` | Reports | Pending |
| 125 | Reports | Annual Reports | Budget - Apostolic Activities | …?rid=RPT-176 | GeneralateAnnualReports / GeneralateAnnualReportsCommunityBudget (swapped) | * | no | `/reports/annual-reports/budget-apostolic-activities` | Reports | Pending |
| 126 | Tools | | | – | Tools / SoftwareDownload | folder | yes | – | – | – |
| 127 | Tools | Download Product | | /module/Software/EnduserDownload.aspx | Tools / SoftwareDownload | page Tools/SoftwareDownload | yes | `/tools/download-product` | Tools | Pending |
| 128 | Tools | Download Key | | /module/Software/DownloadKey.aspx | Tools / DownloadLicenseKey | page Tools/DownloadLicenseKey | yes | `/tools/download-key` | Tools | Pending |
| 129 | Tools | Download Master | | /module/Software/DownloadMasters.aspx | Tools / DownloadMasterData | page Tools/DownloadMasterData | yes | `/tools/download-master` | Tools | Pending |
| 130 | Tools | Download Template | | /module/Software/DownloadTemplates.aspx | Tools / DownloadTemplate | none | no | `/tools/download-template` | Tools | Pending |
| 131 | Tools | Upload Voucher (Off-line) and Status | | /module/office/UploadBranchVouchers.aspx | Tools / UploadVoucherFile | page Tools/UploadVoucherFile | no (portal catalogue only) | `/tools/upload-voucher` | Tools | Pending |
| 132 | Tools | Message | | /module/office/ViewMessage.aspx | Tools / SendMessage | none (Add/Resend for an HO admin only) | no | `/tools/message` | Utilities | Pending |
| 133 | Tools | Acme.erp Backup | | /module/Software/acmeerp_Backup.aspx | Tools / acmeerpBackup | page **Tools/UploadVoucherFile** | no | `/tools/acme-erp-backup` | Tools | Pending |
| 134 | Tools | Acme.erp Backup 2015-23 | | /module/Software/acmeerp_Backup2015.aspx | Tools / ACMEERPBACKUPOLD | page **Tools/UploadVoucherFile** | no | `/tools/acme-erp-backup-2015-23` | Tools | Pending (R9: SDBINM only) |
| 135 | Tools | Acme.erp Backup-Ms Access | | /module/Software/acmeerp_Backup_MSACCESS.aspx | Tools / ACMEERPBACKUPMS | page **Tools/UploadVoucherFile** | no | `/tools/acme-erp-backup-ms-access` | Tools | Pending |
| 136 | Tools | Acme.erp Branch Reports | | /module/Software/acmeerp_branch_reports.aspx | Tools / acmeerpbranchreports | page **Tools/UploadVoucherFile** | no | `/tools/acme-erp-branch-reports` | Tools | Pending |
| 137 | Tools | Branch Grace Days (Locking) | | /module/Software/Voucher_Lock.aspx | Tools / VOUCHERLOCK | page **Tools/UploadVoucherFile** | no | `/tools/branch-grace-days` | Finance | Pending |
| 138 | Tools | Branch Logged History | | /module/office/Branch_Logged_History.aspx | Tools / BranchLoggedHistory | page **Tools/UploadVoucherFile** | yes | `/tools/branch-logged-history` | Reports | Pending |
| 139 | Tools | Branch Location Logged History | | /module/office/Branch_Location_Logged_History.aspx | Tools / BranchLocationLoggedHistory | page **Tools/UploadVoucherFile** | no | `/tools/branch-location-logged-history` | Reports | Pending |
| 140 | Tools | Import Masters | | /module/office/ImportMasters.aspx | Tools / ImportMasterData | page **Data/ImportMasterData** | no | `/tools/import-masters` | Migration | Pending |
| 141 | Tools | Import Branches | | /module/office/ImportBranches.aspx | Tools / ImportBranches | none | no | `/tools/import-branches` | Migration | Pending |
| 142 | Tools | Country | | /module/master/CountryView.aspx | Data / CountryView | CountryAdd, Edit, Delete | no | `/tools/country` | Masters (HO db) | Pending |
| 143 | Tools | State | | /module/master/StateView.aspx | Data / StateView | page **Data/CountryView**; Country* (a copy of Country, as in Admin D7) | no | `/tools/state` | Masters (HO db) | Pending |
| 144 | Ticketing | | | – | TroubleTicket / TicketView | folder | yes | – | – | – |
| 145 | Ticketing | Post Ticket | | /module/TroubleTicket/TroubleTicketingView.aspx | TroubleTicket / TrackTicket | none | yes | `/post-ticket` (one sub module, ADR-019) | Tickets | Pending |
| 146 | Help | | | – | Help / Help | folder | yes | – | – | – |
| 147 | Help | User Manual | | /module/manual/head_office/index.htm | Help / UserManual | static, `target="_blank"` | yes | `/user-manual` (static link) | (static) | Pending |

`*` = `Report/ReportCriteriaPortal.aspx.cs:521` checks `Tools/UploadVoucherFile` for every report. No report has its own page check.

**Service column:**
- Services marked "HO db" read the head-office database. Those services are on `AcmeCloud_SDB` today and would use the resolver (`ANALYSIS.md` 6.1).
- "Masters (HO db)" is a proposal that conflicts with ADR-018 (Masters is on `admin_portal`), so the owner decides it in that phase.

## 2. Hide rules of the legacy menu

They are applied to every user, Admin included, before the rights filter (`HomeLoginMaster.Master.cs` `mnuTop_MenuItemDataBound` 209-415, `HideMenusBasedOnSettings` 692; the role bypass `mnuTop_DataBound` 416; `LoadUserRights` 657). "Prefix" means the first three letters of the head-office code.

They match on the **ActivityCode** of any node, folders included (and on the ModuleCode for R10A and S). Removing a node removes its children. The rule codes R1A to S7 are the rows of `acme_menu_visibility` (`01-SignIn/PROPOSED-SQL.md` 3.2). "Multi-currency" is the hard-coded list `IsMultiCurrencyHeadOffice` (`HomeLoginMaster.Master.cs:178`): SDBAFE, SDBAET, SDBANN, SDBROMA, SDBMUL, SDBCHI, SDBANG, SDBAOS, SDBAFM, SDBZMB.

| Rule | Lines | Legacy condition | As data |
|---|---|---|---|
| R1A | 254-262 | MYSOREAPPROVEBUDGET removed unless DIOMYS | show only for DIOMYS |
| R1B | 254-262 | APPROVEBUDGET removed for DIOMYS | hide for DIOMYS |
| R1C | 254-262 | BUDGET (the Data > Budget folder) removed for SDBINM | hide for SDBINM |
| R1D | 254-262 | BUDGETDETAILS (the Reports > Budget folder and Budget Details) removed for DIOMYS | hide for DIOMYS |
| R2 | 264-268 | GENERALATEANNUALREPORTS removed unless FDCCSI | show only for FDCCSI |
| R3A-E | 272-292 | Prefix not SDB/BOS: PCGGENERALATELEDGERMAPPING, GENERALATEOPENING, SETTINGS, REPORTGENERALATE1, REPORTGENERALATE2 removed | show only for prefixes SDB, BOS |
| R3F | 272-292 | Prefix not SDB/BOS **and** code not SDBINM: REQUESTRECEIPTMODULE removed. **Corrected 2026-12-01:** the first draft said "SDB/BOS: hidden except for SDBINM"; the code only removes it outside SDB/BOS | show only for SDBINM or prefixes SDB, BOS |
| R4A-B | 301-307 | Prefix SDB: MAPGENERALATELEDGERS, GENERALATELEDGERBALANCE removed (SUBSIDY too: no node has it) | hide for prefix SDB |
| R4C | 301-307 | Prefix SDB and not multi-currency: CASHANDBANKBOOK removed. It is also the **Books of Accounts folder's** code, so the whole folder goes | hide for prefix SDB, except multi-currency |
| R5A-B | 309-318 | Prefix FMA: MAPGENERALATELEDGERS, GENERALATELEDGERBALANCE removed | hide for prefix FMA |
| R5C | 309-318 | Prefix not FMA: COMMUNITYGENERALATEREPORT removed | show only for prefix FMA |
| R6A-B, R7A-B | 321-342 | Prefix SAP: the normal Receipts and Payments / Balance Sheet removed; not SAP: the SAP variants removed | hide / show only for prefix SAP |
| R8 | 344-353 | FDCCSI: REPORTGENERALATE (the Generalate Reports folder) removed. The else-branch on BUDGETNEWINM matches no node | hide for FDCCSI |
| R9A | 355-359 | ACMEERPBACKUPOLD removed unless SDBINM | show only for SDBINM |
| R9B | 368-372 | BUDGETINM (the top Budget menu and Budget Approved) removed unless SDBINM | show only for SDBINM |
| R9C | 375-379 | MONITOR removed unless INMPDO. Module INMPDOPROJECTREPORTS: no node | show only for INMPDO |
| R10A-H | 395-407 | INMPDO: module REPORTBANKACTIVITIES; BANKBALANCESTATEMENT; CASHANDBANKBOOK unless multi-currency; ACCOUNTSTRIALBALANCE (Final Accounts and Branch Analysis folders); FCPURPOSE; BUDGETDETAILS; REPORTGENERALATE; GENERALATEANNUALREPORTS | hide for INMPDO (R10C: except multi-currency) |
| S1-S7 | 692-772 | Multi-currency: ReportMasters/HeadOfficeLedgers, ReportBankActivities/BankBalanceStatement, ReportForeignContribution/FCPurpose, ReportFinalAccounts/AccountsPL, ReportBookofAccounts/CashDailyBalance, BankDailyBalance, FinancialPosition (ReportFinalAnalysis and BudgetActualBalance match no node) | hide for the multi-currency list |

**What SDBINM sees** (the legacy and the validation query 3.3 f agree): **124 of 147** entries. These 23 are hidden:
- Data > Budget and its two pages (R1C, R1A).
- Monitor and Project Details (R9C).
- Reports > Books of Accounts and its seven reports (R4C: SDB, not multi-currency).
- Reports > Annual Reports and its four reports (R2).
- Map Generalate Ledgers (R4A) and Generalate Ledger Balance (R4B).
- Community Reports (R5C).
- The two SAP variants (R6B, R7B).

SDBINM keeps:
- the top Budget > Budget Approved (R9B);
- Acme.erp Backup 2015-23 (R9A);
- the Receipt Module, Global Setting, the PCG mapping, Generalate Opening and both Rendiconto folders (prefix SDB).

## 3. Rights catalogue

- **Seed:**
  - The head-office catalogue (`ACPERP_HO.sql:999+`, `Activity_HeadOffice.xls`) has 53 to 57 rows, every one TYPE 0 (page) and ACCESSIBILITY 0 (both).
  - Modules: Office, Tools, Data, ReportAbstract, ReportBookofAccounts, ReportBankActivities, ReportFinalAccounts, ReportForeignContribution, FinalBudgetData, ReportGeneralate, TroubleTicket, Help.
  - The local `sdbinm.rights_activities` is empty. A live head-office database may hold more rows than the seed. **Owner: provide the `rights_activities` rows of a live head-office database** before the menu-rights phase, so the catalogue is read and not guessed.
- **Only 38 of the 147 menu nodes have a catalogue row.** A non-admin role cannot see the other nodes in the legacy, because no row means hidden. Those nodes include the whole Users menu, most of Data, Reports > Masters, Generalate, and most Tools.
- **Several pages check a code other than their menu node** (the bold page checks in section 1). For example, every report checks `Tools/UploadVoucherFile`.
- **Pages with no rights check at all:**
  - RoleView, ChangePassword, BranchLocationView, RefreshBalance, AccountingPeriodView, GeneralateLedger, GoverningMemberMapping;
  - the four TDS masters without a check (TDSSection, TDSPaymentNature, TDSDeducteeType, TDSDutyTax);
  - LedgerMapping, MapSubsidyLedgers, the generalate mappings, GeneralateOPBalance;
  - FDRegisters, the three budget pages, DownloadTemplates, ViewMessage, ImportBranches, TroubleTicketingView.

  This is a legacy defect: AcMECloud checks rights on the server for every endpoint.

## 4. How the PORTAL 1 menu is added (option A, ADR-022)

The exact SQL, with backups, validation and rollback, is in `01-SignIn/PROPOSED-SQL.md`. **Nothing has been run.**

1. **Operation 2:** two nullable columns on the AcMECloud table `acme_menu` (`LEGACY_MODULE_CODE`, `LEGACY_ACTIVITY_CODE`) and the new AcMECloud table `acme_menu_visibility`. No legacy table is touched.
2. **Operation 3.1:** the 147 entries of section 1 (all but Change Password), with `PORTAL = 1`. The sitemap's hierarchy and order are kept, up to four levels. Codes follow the routes, and each entry carries its legacy pair.
3. **Operation 3.2:** the 40 rules of section 2 attached by legacy code, giving 56 rows on 42 entries.
4. **Not inserted:**
   - no `acme_menu_right` (each page's activities come with its phase);
   - no `acme_role_menu` or `acme_role_menu_right` (head-office rights come from the head-office database);
   - no legacy rights row.
5. **Unchanged:** the view `acme_menu_activity_view` stays the admin portal's two-level view.

The script is generated from section 1 of this file, so a change to the inventory and a re-generation keep the two equal.
