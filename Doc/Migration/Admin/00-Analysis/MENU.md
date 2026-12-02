# Admin Portal: Menus and Processes (legacy)

Everything the legacy **admin portal** user can do, menu by menu, as built in `AcMeERP/SiteMap/siteadminmenu.sitemap` and the pages behind it (legacy source `D:\25-11-Source\25-11-Source\PortalSource`).

- The admin is a **portal user**: someone who signs in with head-office code `portal` and whose row is in `admin_portal.user_info`.
- Role 1 (Admin) sees and may do everything.
- Any other role sees only what its rights allow (`Module / Activity` codes, set in User Rights).
- The **Phase** column points to the AcMECloud phase in `../`. Defects and decisions are in `ANALYSIS.md`.

## Menu tree

```
(Sign-in)          Login · Forced Password Change · Forgot Password
(Header)           My Account · Logout
Home               Dashboard
User               User · User Role · User Rights · Change Password
Office             Head Office · Branch Office (→ Generate License Key)
Tools              Upload Product · Download Key · Acme.erp Template · Upload Voucher (Off-line) and Status
                   Delete Voucher · Execute Query · Clear Log · Import Branches · Acme Service
                   Branch Logged History · Branch Location Logged History
                   HO wise Branch List · HO wise Branch Details · HO wise Branch Count
                   Country · State   (in this source's sitemap; not in the live menu screenshot)
Ticketing          Reply Ticket
Help               Head Office Manual · Branch Office Manual
```

---

## 0. Sign-in and header (phase 01, 02)

| Process | Steps | Database writes / reads | Rights |
|---|---|---|---|
| **Login** | External login page posts Head Office Code, User Name, Password → `hocode = portal` means admin → user checked in `user_info` (active only) → session created → menu chosen (admin menu) → Home | reads `user_info`, `user_role`, `branch_office` | anonymous |
| **Forced Password Change** | If the user's `PASSWORD_STATUS = 0` (new user or reset), the user is sent to Change Password before anything else | updates `user_info` | signed in |
| **Forgot Password** | Enter User Name → choose SMS or Email → a 4-digit code is sent → enter code → enter new password | reads / updates `user_info` | anonymous |
| **My Account** | Profile tab: First Name, Last Name, Address, Country Code, Mobile, Email, Notes (Role and Status read-only) → Save. Password tab: as Change Password | updates `user_info` | signed in |
| **Logout** | Ends the session, back to the login page | - | signed in |

## 1. Home: Dashboard (phase 05)

| Panel | What it shows | Actions |
|---|---|---|
| Head Offices Pending Approval | Head offices with status Created | open to approve (Office → Head Office) |
| Branch Offices Pending Approval | Branch offices with status Created, with their head office | open to approve |
| New Updates | Software builds released this month (latest 5) | - |
| Licence Renewal | Branches whose licence expires within 30 days | loaded on button click |
| Branches on More Than One System | Branches that signed in from more than one computer | Refresh, Export to Excel |

## 2. User menu (phase 02)

### 2.1 User (`User/UserView`)

| Process | Steps and rules |
|---|---|
| **List** | Grid: Name, User Name, Role, Contact No, Email, Status |
| **Add** | First Name\*, Last Name, Role\*, User Name\* (availability shown while typing), Password\* / Confirm\* (8+ characters with a letter, a digit and a special character), Country Code (default 91), Mobile\*, Email\*, Address, Notes → Save / New / Close |
| **Edit** | Same form; the password is not changed here; the Admin user's role cannot be changed |
| **Activate / Deactivate** | Toggles the status; message "User Activated" / "User Deactivated" |
| **Reset Password** | Generates a random 10-character password, sets "must change on next login", emails the new password to the user |
| **Delete** | Not allowed for the Admin user (ID 1) or for an active user (deactivate first) |

### 2.2 User Role (`User/UserRoleView`)

| Process | Steps and rules |
|---|---|
| **List** | Grid: Role Name. Admin and Branch Admin rows are locked |
| **Add / Edit** | Role Name\* (max 30) → Save / New / Close |
| **Delete** | Removes the role |

### 2.3 User Rights (`User/UserRights`)

| Process | Steps and rules |
|---|---|
| **Assign rights** | Pick a role in the tree → the modules (User, Office, Tools, TroubleTicket, Data, …) with their activities are shown as checkboxes → tick / untick → Save. Rights belong to the **role**, not to a user |

Admin-portal activities that can be granted: Office (HeadOfficeView, HeadOfficeAdd, HeadOfficeEdit, HeadOffficeApprove, HeadOfficeDelete, UpdateDatbaseConnection, CommunicateLoginInfo, BranchOfficeView, BranchOfficeAdd, BranchOfficeEdit, BranchOfficeApprove, BranchOfficeDelete, CreateLicenseKey), Tools (SoftwareUpload, SoftwareModify, SoftwareDelete, SoftwareDownload, UploadVoucherFile, DownloadLicenseKey, DownloadTemplate, DeleteVoucher, ExcuteQuery, ClearLogData, ImportBranches, AcmeService, BranchLoggedHistory, BranchLocationLoggedHistory, HOwiseBranchList, BranchListInfo, BranchListCount), Data (CountryView, CountryAdd), TroubleTicket (TrackTicket, ViewTicket, PostTicket, ChangeTicketStatus, TicketEdit, TicketDelete), User (UserView, UserRoleView, UserRights), Help.

### 2.4 Change Password

Current Password\*, New Password\* (same rules as Add), Confirm\* → Change → success page.

## 3. Office menu

### 3.1 Head Office (`Office/HeadOfficeView`, phase 03)

| Process | Steps and rules | Writes |
|---|---|---|
| **List** | Grid: Code, Name, Belongs To, Type, Status (Created / Activated / Deactivated) → Export to Excel | - |
| **Add** | HO Code\* (6 characters; it also becomes the HO admin's user name; must be unused), Name, Type, Belongs To, Organisation Mail (first = admin, others CC), Designation, In-charge, Address, Country, State, City, Pincode, Country Code, Mobile, Phone, secondary contact (Name, Mobile, Phone, Mail), Accounting Period Type (Apr–Mar or Jan–Dec). **Database panel:** Host, Database Name (= HO code), DB User, DB Password. Save → **creates the head office's MySQL database with all its tables** → saves the head office in the portal and in its new database → emails "Head Office Created, Waiting for Approval" | portal `head_office`; new HO database (about 72 tables) |
| **Edit** | Same form (database fields not changed); Accounting Period Type only while Created | portal + HO database |
| **Activate / Deactivate** | Deactivation refused while the head office has active branches. **First activation:** creates the HO admin user (user name = HO code, role Admin, random password) in the HO database, creates the accounting year, emails "Head Office Activation Success" with URL, user name and password. Later toggles email "Activation Status" | portal + HO database |
| **Database** | Popup: view / change Host, Database Name, DB User, DB Password of the head office | portal `head_office` |
| **Email** | Resends the HO admin's login details | - |
| **Delete** | Deletes the head office row (HO database first, then portal); the database itself stays | portal + HO database |

### 3.2 Branch Office (`Office/BranchOfficeView`, phase 04)

| Process | Steps and rules | Writes |
|---|---|---|
| **List** | Grid: HO Code, Code, Name, System Type, Status, Sub Branch → Export to Excel; download empty import template | - |
| **Add** | Head Office\* (active ones), Branch Code\* (part; full code = HO code + part, lower case; must be unused), Name\*, Third-Party Code, Deployment (Standalone / Client-Server), In-charge, Email, Phone, Mobile, Address, City, Country, State, Pincode, Country Code → Save → a licence key code is assigned → saved in the portal and the head office's database → email "Branch Office Created, Waiting for Approval" | portal + HO database |
| **Edit / View** | Same form / read only | portal + HO database |
| **Activate / Deactivate** | **First activation:** creates the branch admin user (user name = branch code, role Branch Admin) in the HO database and emails "Branch Office Activation Success" with the password | portal + HO database |
| **Email** | Resends the branch admin's login details | - |
| **Delete** | HO database row, the branch's licences, then the portal row | portal + HO database |
| **Generate License Key** | Shows branch and head-office details → Number of Nodes, Cost, Year From (1 April) / Year To, Institute, Third-Party mode and URL, Login URL → feature options (Multilocation, Portal, Lock Master, Map Ledger, Multi-Currency, Attach Vouchers, Access Multi-DB, Budget approval by Portal / Excel, Two-Month Budget, Auto Backup, Auditor Rights) → modules → reports → Save. Each save adds a new licence row; the latest one is used | portal `branch_license` |

## 4. Tools menu

| Menu | Process | Steps and rules | Phase |
|---|---|---|---|
| **Upload Product** | List | Grid: Released On, Description, Version, Title, Type (Setup / Prerequisite), Attachment, Release Note | 08 |
| | Add / Edit | Build file, Release Notes file, Release Date, Version\*, Title\*, Description\*, Prerequisite → Upload: the file is sent by FTP to the public website | |
| | Delete / Download | Delete removes the record and its files; Download gives the build or the release notes | |
| **Download Key** | Download | Grid of approved branches (HO Code, Branch Code, Name, System Type, Address) → download one branch's licence key (encrypted XML) or select several → one zip | 04 |
| **Acme.erp Template** | List / Download | Excel templates per module (Finance, Asset, TDS, Payroll, Stock): file, module, size, uploaded on → download | 08 |
| | Upload (admin) | Choose module → upload .xls / .xlsx (max 26 MB) → replaces a file with the same name | |
| **Upload Voucher (Off-line) and Status** | Upload | Upload a branch's voucher XML (max 26 MB) → header checked (head office, branch, location, uploaded by, key date) → licence date, projects and ledgers checked → file queued for the data-sync Windows service (AcMEDS), which imports it into the head office's database later | 09 |
| | Status | Grid: HO Code, Branch Code / Name, Date From / To, Uploaded / Started / Completed, XML File, Location, Uploaded By, Status, Remarks, Project | |
| | Mail | Tick branches → write a message → Send email | |
| **Delete Voucher** | Delete | Choose Head Office → Branch → Delete: removes **all** the branch's vouchers, cost-centre entries, fixed deposits and renewals, and ledger opening balances in the head office's database | 10 |
| **Execute Query** | Run | Choose Head Office → type an update query and / or a select query → run → select results in a grid (any SQL on that database) | 10 |
| **Clear Log** | Clear | Tick sync statuses (Received, Closed, In Progress, Failed) and / or Portal Log → Clear: deletes those data-sync task rows for all head offices and the portal log file | 09 |
| **Import Branches** | Import | Download the template → fill sheet **BranchOffice** (Head Office Code, Code / User Name, Name, Address, City, Country, State, Postal Code, Phone, Mobile, Email, Person In-charge, Deployment Model, Is Sub Branch, Associated Branch Code) and sheet **GoverningMember** (Name, Date of Birth, Joining, Exit, Religion, Nationality, Occupation, Country, State, Address, Pincode, PAN, Phone, Email) → upload → each branch created in the portal and its head office's database, governing members added, welcome email sent → summary shown | 04 |
| **Acme Service** | Monitor | Shows the status of the Windows service AcMEDS → Start / Stop → view the service log → Clear Log → Refresh | 09 |
| **Branch Logged History** | View | Date filter → list: HO Code, HO Name, Branch, Location, Logged On, Licence Key, Remarks → Export to Excel | 05 |
| **Branch Location Logged History** | View | Branches used on more than one computer: HO Code, HO Name, Branch Code, Branch, Number of Systems → expand for each sign-in (Location, Licence Key Number, Logged On, Remarks) → Expand All → Export to Excel | 05 |
| **HO wise Branch List** | View | HO Code, HO Name, Branch Name → Export to Excel | 05 |
| **HO wise Branch Details** | View | HO Code, HO Name, Branch Code, Branch Name, Created On, Address, In-charge, Mobile, Email → Export to Excel | 05 |
| **HO wise Branch Count** | View | HO Code, HO Name, Branch Count → Export to Excel | 05 |
| **Country** | List / Add / Edit / Delete | Country\* (50), Country Code\* (5), Symbol\* (8), Currency Code\* (8), Currency Name\* (40) | 06 |
| **State** | (same as Country) | The legacy page is a copy of Country and edits the same countries | 06 (D7) |

## 5. Ticketing: Reply Ticket (`TroubleTicket/TrackTicket`, phase 07)

| Process | Steps and rules |
|---|---|
| **List** | Tickets from head offices and branches, 4 per page: ID, Subject, Posted On, Description, Priority, Status, User, with their replies underneath |
| **Reply** | Reply → Subject is "Re: …" (locked) → Description\* → Save (stored as a reply to the ticket) |
| **Change Status** | Completed, In Progress, Clarification |
| **Edit / Delete** | Only on tickets or replies the admin posted |

## 6. Help (phase 08)

| Menu | What it opens |
|---|---|
| Head Office Manual | Online manual for head-office users (new tab) |
| Branch Office Manual | Online manual for branch users (new tab) |

Topics in both: Getting Started, Manage Branch Office, Manage Data, Manage Product, Manage Trouble Tickets, Manage Users, Reports, View Dashboard.

## 7. Count

| Menu | Pages | Processes |
|---|---|---|
| Sign-in / header | 5 | 5 |
| Home | 1 | 5 panels |
| User | 4 | 12 |
| Office | 2 (+ licence page) | 14 |
| Tools | 16 | 26 |
| Ticketing | 1 | 4 |
| Help | 2 | 2 |
