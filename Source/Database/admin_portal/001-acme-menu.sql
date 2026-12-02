-- =====================================================================================================================
-- AcMECloud: the dynamic menu and its access rights per role, in admin_portal (ADR-016, owner decision 2026-11-27).
--
-- The menu is a tree of Module > Sub Module > Activity (owner decision 2026-11-27):
--   Module      a top-level menu (User, Office, Tools, ...): acme_menu with PARENT_MENU_ID NULL; a top-level menu with a route (Home) is
--               itself a page
--   Sub Module  a page under a module (User, User Role, Head Office, ...): acme_menu with PARENT_MENU_ID = the module
--   Activity    an action on a page (Add, Edit, Status, Reset Password, Delete, Save, Reply): acme_menu_right
--
-- Four tables owned by AcMECloud (prefix acme_), next to the existing system's tables; no existing table is changed:
--   acme_menu             the menu tree of each portal (modules and their sub modules), with the page route and icon
--   acme_menu_right       the activities of each page
--   acme_role_menu        the access level a role has to a module or a page: 0 Deny, 1 Read Only, 2 Read/Write (no row = Deny).
--                         A module (a top-level menu that only groups pages) is Read/Write or Deny; a page is Read/Write, Read Only or Deny
--   acme_role_menu_right  the activities a role is allowed (a row = allowed, no row = Deny)
-- The view acme_menu_activity_view lists every row by name: Module, Sub Module, Activity.
--
-- Rules (the API applies them): the Admin role (USERROLE_ID 1) has Read/Write everywhere without rows, as in the existing system. A page's
-- level is its own level, and Deny when its module is Deny. A role sees a page that is Read Only or Read/Write (and the module that holds
-- it); an activity is allowed only when the role is allowed it and its page is Read/Write.
--
-- Idempotent: safe to run again (tables are created only when missing; the seed rows are inserted or updated by their unique codes).
-- Run on each environment's admin_portal by the DBA:  mysql -h <server> -u <user> -p admin_portal < 001-acme-menu.sql
-- =====================================================================================================================

CREATE TABLE IF NOT EXISTS `acme_menu` (
  `MENU_ID` int unsigned NOT NULL AUTO_INCREMENT,
  `PARENT_MENU_ID` int unsigned DEFAULT NULL COMMENT 'NULL - a top-level menu; else the menu this submenu belongs to',
  `PORTAL` int unsigned NOT NULL DEFAULT '0' COMMENT '0-Admin portal, 1-Head Office, 2-Branch Office (as user_role.ACCESSIBILITY)',
  `MENU_CODE` varchar(60) NOT NULL COMMENT 'Unique per portal; the API right checks name it (e.g. User.Users)',
  `TITLE` varchar(100) NOT NULL,
  `ROUTE_PATH` varchar(200) DEFAULT NULL COMMENT 'The page of the menu; NULL - a menu that only groups its submenus',
  `ICON` varchar(50) DEFAULT NULL COMMENT 'An icon name the frontend knows (navIcons.ts)',
  `SORT_ORDER` int unsigned NOT NULL DEFAULT '0',
  `STATUS` int unsigned NOT NULL DEFAULT '1' COMMENT '0-Inactive 1-Active',
  `CREATED_BY` int unsigned DEFAULT NULL,
  `CREATED_ON` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `MODIFIED_BY` int unsigned DEFAULT NULL,
  `MODIFIED_ON` datetime DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`MENU_ID`),
  UNIQUE KEY `UQ_acme_menu_portal_code` (`PORTAL`,`MENU_CODE`),
  KEY `IX_acme_menu_parent` (`PARENT_MENU_ID`),
  CONSTRAINT `FK_acme_menu_parent` FOREIGN KEY (`PARENT_MENU_ID`) REFERENCES `acme_menu` (`MENU_ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='AcMECloud: the menu tree of each portal';

CREATE TABLE IF NOT EXISTS `acme_menu_right` (
  `MENU_RIGHT_ID` int unsigned NOT NULL AUTO_INCREMENT,
  `MENU_ID` int unsigned NOT NULL,
  `RIGHT_CODE` varchar(45) NOT NULL COMMENT 'View, Add, Edit, Status, ResetPassword, Delete, Save, ...',
  `TITLE` varchar(100) NOT NULL,
  `SORT_ORDER` int unsigned NOT NULL DEFAULT '0',
  `STATUS` int unsigned NOT NULL DEFAULT '1' COMMENT '0-Inactive 1-Active',
  PRIMARY KEY (`MENU_RIGHT_ID`),
  UNIQUE KEY `UQ_acme_menu_right_menu_code` (`MENU_ID`,`RIGHT_CODE`),
  CONSTRAINT `FK_acme_menu_right_menu` FOREIGN KEY (`MENU_ID`) REFERENCES `acme_menu` (`MENU_ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='AcMECloud: the access rights of each menu page';

CREATE TABLE IF NOT EXISTS `acme_role_menu_right` (
  `ROLE_ID` int unsigned NOT NULL,
  `MENU_RIGHT_ID` int unsigned NOT NULL,
  `CREATED_BY` int unsigned DEFAULT NULL,
  `CREATED_ON` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`ROLE_ID`,`MENU_RIGHT_ID`),
  KEY `IX_acme_role_menu_right_right` (`MENU_RIGHT_ID`),
  CONSTRAINT `FK_acme_role_menu_right_role` FOREIGN KEY (`ROLE_ID`) REFERENCES `user_role` (`USERROLE_ID`) ON DELETE CASCADE,
  CONSTRAINT `FK_acme_role_menu_right_right` FOREIGN KEY (`MENU_RIGHT_ID`) REFERENCES `acme_menu_right` (`MENU_RIGHT_ID`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='AcMECloud: the activities a role is allowed (a row = allowed)';

CREATE TABLE IF NOT EXISTS `acme_role_menu` (
  `ROLE_ID` int unsigned NOT NULL,
  `MENU_ID` int unsigned NOT NULL,
  `ACCESS_LEVEL` int unsigned NOT NULL DEFAULT '0' COMMENT '0-Deny, 1-Read Only (a page only), 2-Read/Write',
  `CREATED_BY` int unsigned DEFAULT NULL,
  `CREATED_ON` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`ROLE_ID`,`MENU_ID`),
  KEY `IX_acme_role_menu_menu` (`MENU_ID`),
  CONSTRAINT `FK_acme_role_menu_role` FOREIGN KEY (`ROLE_ID`) REFERENCES `user_role` (`USERROLE_ID`) ON DELETE CASCADE,
  CONSTRAINT `FK_acme_role_menu_menu` FOREIGN KEY (`MENU_ID`) REFERENCES `acme_menu` (`MENU_ID`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='AcMECloud: the access level of a role to a module or a page';

-- ---------------------------------------------------------------------------------------------------------------------
-- Seed: the admin portal menu (PORTAL 0), as the existing portal (siteadminmenu.sitemap) and the Acme ERP prototype show it.
-- A page that is not built yet has its planned route; the portal shows "Under Development" for it until its phase is built.
-- ---------------------------------------------------------------------------------------------------------------------

-- Top-level menus
INSERT INTO `acme_menu` (`PARENT_MENU_ID`, `PORTAL`, `MENU_CODE`, `TITLE`, `ROUTE_PATH`, `ICON`, `SORT_ORDER`)
VALUES
  (NULL, 0, 'Home',      'Home',      '/',  'House',    1),
  (NULL, 0, 'User',      'User',      NULL, 'Users',    2),
  (NULL, 0, 'Office',    'Office',    NULL, 'Building', 3),
  (NULL, 0, 'Tools',     'Tools',     NULL, 'Settings', 4),
  (NULL, 0, 'Ticketing', 'Ticketing', NULL, 'Ticket',   5),
  (NULL, 0, 'Help',      'Help',      NULL, 'BookOpen', 6)
AS new
ON DUPLICATE KEY UPDATE `TITLE` = new.`TITLE`, `ROUTE_PATH` = new.`ROUTE_PATH`, `ICON` = new.`ICON`, `SORT_ORDER` = new.`SORT_ORDER`;

-- Submenus (the parent is found by its code)
INSERT INTO `acme_menu` (`PARENT_MENU_ID`, `PORTAL`, `MENU_CODE`, `TITLE`, `ROUTE_PATH`, `ICON`, `SORT_ORDER`)
SELECT parent.`MENU_ID`, 0, sub.code, sub.title, sub.route, sub.icon, sub.sort_order
FROM (
  VALUES
    ROW('User',      'User.Users',                     'User',                           '/users',                          'Users',         1),
    ROW('User',      'User.UserRoles',                 'User Role',                      '/user-roles',                     'IdCard',        2),
    ROW('User',      'User.UserRights',                'User Rights',                    '/user-rights',                    'ListChecks',    3),
    ROW('Office',    'Office.HeadOffice',              'Head Office',                    '/head-offices',                   'Building',      1),
    ROW('Office',    'Office.BranchOffice',            'Branch Office',                  '/branch-offices',                 'Landmark',      2),
    ROW('Tools',     'Tools.DownloadKey',              'Download Key',                   '/download-key',                   'ShieldCheck',   1),
    ROW('Tools',     'Tools.DeleteVoucher',            'Delete Voucher',                 '/delete-voucher',                 'FileText',      2),
    ROW('Tools',     'Tools.ExecuteQuery',             'Execute Query',                  '/execute-query',                  'Database',      3),
    ROW('Tools',     'Tools.BranchLoggedHistory',      'Branch Logged History',          '/branch-logged-history',          'CalendarClock', 4),
    ROW('Tools',     'Tools.BranchLocationHistory',    'Branch Location Logged History', '/branch-location-logged-history', 'MapPin',        5),
    ROW('Ticketing', 'Ticketing.ReplyTicket',          'Reply Ticket',                   '/reply-ticket',                   'TicketCheck',   1),
    ROW('Help',      'Help.HeadOfficeManual',          'Head Office Manual',             '/head-office-manual',             'BookOpenText',  1),
    ROW('Help',      'Help.BranchOfficeManual',        'Branch Office Manual',           '/branch-office-manual',           'BookMarked',    2)
) AS sub (parent_code, code, title, route, icon, sort_order)
JOIN `acme_menu` parent ON parent.`PORTAL` = 0 AND parent.`MENU_CODE` = sub.parent_code
ON DUPLICATE KEY UPDATE `PARENT_MENU_ID` = VALUES(`PARENT_MENU_ID`), `TITLE` = VALUES(`TITLE`), `ROUTE_PATH` = VALUES(`ROUTE_PATH`), `ICON` = VALUES(`ICON`), `SORT_ORDER` = VALUES(`SORT_ORDER`);

-- The activities of each page (a module that only groups its pages has none; a page whose only use is to be opened has none:
-- opening it is its access level)
INSERT INTO `acme_menu_right` (`MENU_ID`, `RIGHT_CODE`, `TITLE`, `SORT_ORDER`)
SELECT menu.`MENU_ID`, r.right_code, r.title, r.sort_order
FROM (
  VALUES
    ROW('User.Users',                    'Add',           'Add',            2),
    ROW('User.Users',                    'Edit',          'Edit',           3),
    ROW('User.Users',                    'Status',        'Activate / Deactivate', 4),
    ROW('User.Users',                    'ResetPassword', 'Reset Password', 5),
    ROW('User.Users',                    'Delete',        'Delete',         6),
    ROW('User.UserRoles',                'Add',           'Add',            2),
    ROW('User.UserRoles',                'Edit',          'Edit',           3),
    ROW('User.UserRoles',                'Delete',        'Delete',         4),
    ROW('User.UserRights',               'Save',          'Save',           2),
    ROW('Office.HeadOffice',             'Add',           'Add',            2),
    ROW('Office.HeadOffice',             'Edit',          'Edit',           3),
    ROW('Office.HeadOffice',             'Status',        'Activate / Deactivate', 4),
    ROW('Office.HeadOffice',             'Delete',        'Delete',         5),
    ROW('Office.BranchOffice',           'Add',           'Add',            2),
    ROW('Office.BranchOffice',           'Edit',          'Edit',           3),
    ROW('Office.BranchOffice',           'Status',        'Activate / Deactivate', 4),
    ROW('Office.BranchOffice',           'Delete',        'Delete',         5),
    ROW('Tools.DeleteVoucher',           'Delete',        'Delete',         2),
    ROW('Ticketing.ReplyTicket',         'Reply',         'Reply',          2),
    ROW('Ticketing.ReplyTicket',         'Status',        'Change Status',  3),
    ROW('Ticketing.ReplyTicket',         'Edit',          'Edit',           4),
    ROW('Ticketing.ReplyTicket',         'Delete',        'Delete',         5)
) AS r (menu_code, right_code, title, sort_order)
JOIN `acme_menu` menu ON menu.`PORTAL` = 0 AND menu.`MENU_CODE` = r.menu_code
ON DUPLICATE KEY UPDATE `TITLE` = VALUES(`TITLE`), `SORT_ORDER` = VALUES(`SORT_ORDER`);

-- The first version of this script had a "View" activity on every page; viewing a page is now its access level (acme_role_menu).
-- Remove those rows where they exist (the rows a role held for them go with them: ON DELETE CASCADE).
DELETE FROM `acme_menu_right` WHERE `RIGHT_CODE` = 'View';

-- ---------------------------------------------------------------------------------------------------------------------
-- A readable list of the tree by name: every module, every sub module with its module's name, and every activity with both.
-- ---------------------------------------------------------------------------------------------------------------------
CREATE OR REPLACE VIEW `acme_menu_activity_view` AS
SELECT m.`PORTAL`, m.`SORT_ORDER` AS `MODULE_ORDER`, 0 AS `SUB_MODULE_ORDER`, 0 AS `ACTIVITY_ORDER`,
       m.`TITLE` AS `MODULE`, NULL AS `SUB_MODULE`, NULL AS `ACTIVITY`, m.`MENU_ID`, NULL AS `MENU_RIGHT_ID`, m.`ROUTE_PATH`, m.`STATUS`
FROM `acme_menu` m
WHERE m.`PARENT_MENU_ID` IS NULL
UNION ALL
SELECT p.`PORTAL`, p.`SORT_ORDER`, s.`SORT_ORDER`, 0,
       p.`TITLE`, s.`TITLE`, NULL, s.`MENU_ID`, NULL, s.`ROUTE_PATH`, s.`STATUS`
FROM `acme_menu` s
JOIN `acme_menu` p ON p.`MENU_ID` = s.`PARENT_MENU_ID`
UNION ALL
SELECT m.`PORTAL`, COALESCE(p.`SORT_ORDER`, m.`SORT_ORDER`), CASE WHEN p.`MENU_ID` IS NULL THEN 0 ELSE m.`SORT_ORDER` END, r.`SORT_ORDER`,
       COALESCE(p.`TITLE`, m.`TITLE`), CASE WHEN p.`MENU_ID` IS NULL THEN NULL ELSE m.`TITLE` END, r.`TITLE`, m.`MENU_ID`, r.`MENU_RIGHT_ID`, m.`ROUTE_PATH`, r.`STATUS`
FROM `acme_menu_right` r
JOIN `acme_menu` m ON m.`MENU_ID` = r.`MENU_ID`
LEFT JOIN `acme_menu` p ON p.`MENU_ID` = m.`PARENT_MENU_ID`;
