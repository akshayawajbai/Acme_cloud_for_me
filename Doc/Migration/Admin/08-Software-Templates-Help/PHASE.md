# Phase 08: Admin Software Uploads, Templates and Help

- **Status:** Draft (after phase 02; D9 for the files)
- **Owner:** {owner}

## 1. Source (legacy)

| Legacy project | Page / screen | Path in the legacy source | Notes |
|---|---|---|---|
| AcMeERP | Upload Product (list) | `AcMeERP/Module/Software/upload_downloadview.aspx(.cs)` | Columns: Released On, Description, Version, Title, Type (Setup / Prerequisite), Attachment, Release Note. Actions: Add, Edit, Delete, Download |
| AcMeERP | Upload Product (add / edit) | `AcMeERP/Module/Software/upload_downloadadd.aspx(.cs)` | Build file, release-notes file, Release Date, Version\*, Title\*, Description\*, Prerequisite. Legacy sends the build by **FTP** to the public site |
| AcMeERP | Acme.erp Template | `AcMeERP/Module/Software/DownloadTemplates.aspx(.cs)` | Files per module (Finance, Asset, TDS, PayRoll, Stock): list, download; the admin uploads (.xls / .xlsx, 26 MB) |
| AcMeERP | Help | `AcMeERP/Module/Manual/Head_office/`, `Branch_office/` | Static RoboHelp manuals, about 15 MB each |
| Bosco.SQL | `Software.FetchAll`, `Download`, `Add`, `Update`, `Delete` | `Bosco.SQL/Software/SoftwareSQL.cs` | No stored procedures |

## 2. Target

| Service | Frontend app | Module / pages |
|---|---|---|
| `Administration` (owner decision D-07.6, 2026-11-27: only Auth, Administration and Masters use `admin_portal`) | `admin` | `software`: Product List, Product Details, Templates |
| (static) | `admin` | Help menu links to the manuals, served as static files (owner: where they are hosted) |

## 3. Existing database objects (used as they are, never changed)

| Database (legacy) | Kind | Exact name | Operations |
|---|---|---|---|
| admin_portal | table | `software` | SELECT, INSERT, UPDATE, DELETE (by VERSION_ID) |

Templates use no table; they are files only.

## 4. Endpoints and pages to build

| Endpoint or page | What it does | Who may use it | Differs from legacy? |
|---|---|---|---|
| Product list, details, add, update, delete | | `Tools/SoftwareUpload` (+ Modify, Delete) | **yes:** files go to the Administration service's own `ApplicationFilePath:Doc_BasePath`, not FTP (D9); file type and size checked; stored under a generated name |
| Product file / release-note download | | `Tools/SoftwareDownload` | **yes:** served only by id from the service's folder (legacy `DownloadFile.ashx` is not migrated) |
| Template list per module, download | | `Tools/DownloadTemplate` | as above |
| Template upload | | portal admin | **yes:** file name sanitised, no silent overwrite (owner: replace or version?) |

Owner question: does the public download site (`acmeerp.org`) still need the builds? If so, decide how they get there; AcMECloud will not use FTP.

## 5. Out of scope

- Rewriting the manuals.

## 6. Acceptance checks

- [ ] Upload, list, download and delete a build and a template; the files land in the Administration file folder.
- [ ] A `..\` file name or a disallowed type is refused.
- [ ] Build 0 warnings, tests, `npm run check` in `admin`.
