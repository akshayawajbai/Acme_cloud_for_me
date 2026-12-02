-- =====================================================================================================================
-- AcMECloud: the head-office menu (PORTAL 1) and the legacy per-head-office menu rules, in admin_portal (ADR-022, which extends ADR-016;
-- owner decisions D-HO01.3 and D-HO01.4 of 2026-12-01, phase HeadOffice 01).
--
-- Run after 001-acme-menu.sql, on each environment's admin_portal, by the DBA:  mysql -h <server> -u <user> -p admin_portal < 002-acme-menu-head-office.sql
-- Only AcMECloud's own acme_ objects are touched; no existing table, column or row of admin_portal is changed, PORTAL 0 is never touched, and no
-- rights row is written (head-office rights come from each head-office database). Idempotent: safe to run again.
-- Reviewed and dry-run in Doc/Migration/HeadOffice/01-SignIn/PROPOSED-SQL.md (147 entries, 56 rule rows, SDBINM sees 124); rollback there (3.4, 2.5).
-- =====================================================================================================================

-- 1. Two nullable legacy-code columns on acme_menu, and the visibility rules table (PROPOSED-SQL.md 2.3)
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

-- 2. The head-office menu, PORTAL 1, generated from Doc/Migration/HeadOffice/00-Analysis/MENU.md (PROPOSED-SQL.md 3.1)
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

-- 3. The legacy per-head-office visibility rules (PROPOSED-SQL.md 3.2)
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
