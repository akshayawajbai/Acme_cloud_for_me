# Phase HeadOffice 01 Decisions: questions asked and the owner's answers

Every question and instruction of the owner while this phase is worked on, with the answer in the owner's words (quoted) and what it changed. Newest first. Format: `Doc/Migration/README.md`, "The phase records".

## Answered

### D-HO01.5 · 2026-12-01 · The database operations, the account, one sign-in error, the temporary databases
- **Request:** "I approve the following operations: 1. Remove the five accidentally created acme_ menu objects from sdbinm after verifying the backup. 2. Update admin_portal.acme_menu and create acme_menu_visibility. 3. Insert the 147 Head Office menus and 56 visibility-rule records. 4. Create the dedicated acme_ho_auth database account with minimum required privileges. 5. Configure the Auth API User Secrets. Tell me when I need to enter the password. 6. Use the same generic login error for unknown Head Offices, inactive Head Offices and invalid credentials. 7. Remove the two temporary test databases after completing validation. Execute each database operation separately. Verify the target database and backup before execution, and validate the results after each operation."
- **Changed:**
  - **Operation 1:** the backup was verified against its SHA-256 and the objects were found unchanged; the five objects were dropped from `sdbinm`. 164 tables remain, and the legacy `acme_config` and `acmeerp_logo` are kept.
  - **Operation 2:** run on `admin_portal`; the two columns and `acme_menu_visibility` were created; the PORTAL 0 checksums are unchanged.
  - **Operation 3:** run on `admin_portal`. Result: 147 entries (10 / 43 / 86 / 8), 56 rule rows, SDBINM sees 124, 0 differences from the legacy sitemap, and no rights or role rows.
  - **Account:** `acme_ho_auth` was created with a generated password that was never shown or written to a file. It holds six grants. It was checked to be denied on `admin_portal`, denied DELETE, and denied any column other than the two password columns.
  - **User secrets:** written straight from the generated password. The owner does not need to type a password; to rotate it, see `SUMMARY.md`.
  - **One sign-in error:** every refused head-office sign-in now answers 401 "Invalid User Name And Password.", including a head office whose database is not configured or not answering; the reason is only in the log. The session calls keep their 503.
  - **Temporary databases:** `acme_dryrun_ho01_20261201` and `acme_restorecheck_sdbinm_20261201` were dropped after validation.

 · 2026-12-01 · Remaining decisions, ADR approval, SQL order, phase approval (HO-Q4a, Q12a, Q13 to Q20, Q14)

- **HO-Q12a · Message for branch users: answered (a).**
  - "Return the standard "Invalid User Name And Password." message when a Branch Office user attempts Head Office sign-in."
  - **Changed:** `PHASE.md` section 4.
- **HO-Q4a · Audience: answered**, the claim only.
  - "Use the portal claim and mandatory portal authorization checks on every protected endpoint. Separate token audiences are not required in this phase."
  - **Changed:** ADR-021.
- **HO-Q15 · Old tokens: answered**, refused.
  - "Reject previously issued tokens that do not contain the required portal claim. Users can sign in again."
  - **Changed:** ADR-021 point 1.
- **HO-Q16 · Logout: answered (a).**
  - "Keep the existing logout behavior for this phase. Record server-side token revocation and shorter token lifetime as future security improvements for both portals."
  - **Changed:** ADR-021 consequences; `.claude/architecture/Auth/backend.md` open items.
- **HO-Q17 · Dry run: answered**, approved.
  - "You may perform SQL dry-run testing in a separate, clearly identified temporary database. Do not overwrite or remove any existing database."
  - **Changed:** dry run done in `acme_dryrun_ho01_20261201`, restore check in `acme_restorecheck_sdbinm_20261201` (`PROPOSED-SQL.md`, "Dry run").
- **HO-Q18 · Account: answered (a)**, a dedicated account.
  - "Use a dedicated MySQL account with minimum required privileges for Head Office authentication. Do not use root as the application's Head Office database account."
  - **Changed:** `PROPOSED-SQL.md` operation 4 (not run until approved).
- **HO-Q19 · Legacy quirks: answered**, kept.
  - "Preserve the verified legacy menu visibility rules, including the Books of Accounts and DIOMYS behavior."
- **HO-Q20 · Change Password: answered**, profile menu only.
  - "Keep Change Password in the profile menu only, following the existing Admin portal design."
- **ADRs: answered**, approved.
  - "I approve: ADR-020 ... ADR-021 ... ADR-022 ... Update ADR-016 where required by the approved ADR-022."
  - **Changed:** the three ADRs are Accepted and are in the `Doc/Decisions/README.md` table; the ADR-016 row is amended.
- **HO-Q13 · SQL: answered**, in order with a confirmation per operation.
  - "Do not execute the scripts against admin_portal or sdbinm until the dry run succeeds and I confirm the individual operation."
  - **Changed:** the dry run is done. Each real operation waits for the owner's confirmation.
- **HO-Q14 · Phase: answered**, approved.
  - "I approve the defined Phase 01 Sign-In scope. ... After the required prerequisites and database validations are satisfied, update PHASE.md to Ready and begin implementation."
  - **Changed:** `PHASE.md` becomes Ready when the database operations are confirmed and run. The work that does not depend on them starts now.

### D-HO01.3 · 2026-12-01 · Architecture decisions for the sign-in (HO-Q2, Q3, Q5, Q6, Q7, Q8, Q9, Q11, Q12; part of Q4)

- **HO-Q3 · Head-office database connection: answered (a)**, one server-side account plus `DB_NAME`.
  - "Implement the per-request Head Office database connection resolver using the registered Head Office Code and DB_NAME from admin_portal.head_office. Use server-side credentials configured through Auth API User Secrets for local development."
  - "Do not use the plaintext password stored in head_office.PASSWORD. Do not hardcode credentials or change the global connection string. There must be no fallback to admin_portal when a Head Office database connection fails."
  - **Changed:** ADR-020 drafted; `ANALYSIS.md` 6.1, `PHASE.md`.
- **HO-Q11 · Development values: answered**, user secrets of the Auth API (same quote as HO-Q3).
  - **Changed:** ADR-020; the commands are in `PHASE.md` section 7.
- **HO-Q2 · Head-office status: answered (b)**, activated only.
  - "Allow only registered and activated Head Offices. Record this as an intentional security improvement over the legacy behavior."
  - **Changed:** ADR-020 point 1; `PHASE.md` section 4 lists it as a deliberate difference from the legacy.
- **HO-Q5 · Menu and rights: answered A.**
  - "I prefer Option A. Maintain the common Head Office menu definitions inside admin_portal.acme_menu using PORTAL = 1. Use the respective Head Office database for user roles and legacy permission checks. Do not mix Admin portal role IDs with Head Office role IDs. Do not create the new acme_ menu tables in every Head Office database. Verify and preserve the legacy Admin role permission behavior within the correct portal and organization."
  - "Record the required ADR changes and resolve any conflict with ADR-016 before implementation."
  - **Changed:** ADR-022 drafted (the ADR-016 conflicts are listed in its point 4); `PROPOSED-SQL.md` operations 2 and 3.
- **Legacy rights tables: answered.**
  - "the existing Head Office Admin does not require individual records in rights_user and rights_activities. Do not populate these tables unnecessarily."
  - **Changed:** no rights row in any SQL.
- **HO-Q6 · Per-code menu rules: answered**, handle them.
  - "Handle the legacy organization-specific menu visibility rules."
  - **Changed:** the rules become data (`acme_menu_visibility`, ADR-022 point 2; `PROPOSED-SQL.md` 2.3 and 3.2; `MENU.md` section 2). Claude's earlier recommendation ("later") is replaced.
- **HO-Q7 · Menu depth: answered for the menu.**
  - "Support up to four menu levels." / "Nested menus up to four levels."
  - **Changed:** the seed and the `head-office` menu support four levels. The folder convention for three-level pages is proposed in ADR-022 point 6 and applies when the first such page is built.
- **HO-Q12 · Branch-office users: answered**, they are refused.
  - "Do not grant a Branch Office user Head Office permissions." / "Branch Office accounts cannot sign in as Head Office users."
  - The message is still open (HO-Q12a).
- **HO-Q8 · Forced password change: answered**, legacy.
  - "For this initial migration, follow the verified legacy Head Office sign-in behavior. Document the security implications and how PASSWORD_STATUS is handled. Keep the Change Password functionality secure and tenant-aware."
  - **Changed:** a head-office session is never forced to change the password (`mustChangePassword` false). Change Password sets `PASSWORD_STATUS = 1`, as the legacy. The implications are in `ANALYSIS.md` 6.6.
- **HO-Q9 · Forgot Password: answered**, not in this phase.
  - "Do not implement Head Office Forgot Password in this phase. ... Preserve the existing Admin Forgot Password functionality."
  - **Changed:** removed from `PHASE.md` and `SERVICES.md`.
- **HO-Q4 · Portal isolation: answered in part.**
  - "A Head Office Admin with RoleId = 1 must never receive Admin portal access. Review all existing protected endpoints ... JWT claims contain the verified portal and organization identity."
  - **Changed:** ADR-021 drafted; the 38 actions reviewed (`ANALYSIS.md` 6.3).
  - The separate audience per portal is still open (HO-Q4a).
- **Not answered by this message:**
  - HO-Q10: the clean-up is prepared, but its run waits for approval of `PROPOSED-SQL.md`.
  - HO-Q13 and HO-Q14.

### D-HO01.2 · 2026-12-01 · The legacy source copy (HO-Q1)
- **Request:** "Legacy source path: `D:\Bharath\Source\Back up\Sept\git portal\git portal 10-09` Use this folder as the primary legacy source reference for the Head Office migration instead of the previously selected PortalSource copies."
- **Changed:**
  - The analysis, the menu inventory and this phase cite the owner's copy, with its line numbers.
  - The earlier findings were rechecked file by file. The sign-in, connection, rights, role bypass, sitemap and hide rules are identical (`ANALYSIS.md` section 8).

### D-HO01.1 · 2026-12-01 · Start the Head Office migration (analysis only)
- **Request:** "My first goal is to successfully log in to the Head Office portal using the existing legacy Head Office database and see its authorized menus ... For now, perform only the analysis and prepare the migration documents. Do not start backend or frontend implementation immediately. Do not modify database records or connection strings. Do not change the existing Admin authentication."
- **Changed:**
  - `Doc/Migration/HeadOffice/`: `00-Analysis` (ANALYSIS, DATABASE-CHECK, MENU, SERVICES) and this phase (PHASE draft, PROPOSED-SQL, DECISIONS, HISTORY).
  - No code, setting or database change.

## Open (not answered yet)

None. Each database operation of `PROPOSED-SQL.md` still waits for the owner's confirmation before it runs on `admin_portal` or `sdbinm` (D-HO01.4).
