# Head Office Portal: Services, Menus and Endpoints

- **Maintained:** each phase sets its rows to Built (with the real action name), Changed or Dropped (with the reason), and adds a line to the change log at the end.
- **Status values:** Planned · Built · Changed · Dropped.
- Row numbers (#) are those of `MENU.md` section 1. The service per menu is a proposal; each phase confirms it.
- Everything after phase 01 needs the head-office connection resolver (`ANALYSIS.md` 6.1).

## 1. Phase HeadOffice 01: endpoints

All are under `/auth/api/v1/Authentication/{Action}` (Auth, port 5205, through the gateway at 5200).

| Action | Change | Head-office behaviour | Status |
|---|---|---|---|
| `SignIn` | Changed | A code other than `portal`: the resolver (registered, STATUS 2, `DB_NAME`, server-side account, no fallback) → `User.Authenticate` there (double-encrypted, then single) → `BRANCH_CODE` empty means HeadOffice, otherwise refused → one-time code with portal `HeadOffice` and the code. `portal` is unchanged | Planned |
| `ExchangeSsoCode` | Changed | Portal `HeadOffice`: token with the `Portal` and `HeadOfficeCode` claims; session with `portal`, `organizationCode`, `organizationName`, the PORTAL 1 menu after the visibility rules, `allRights` (role 1 or 2), rights from the head-office database, `mustChangePassword = false` (HO-Q8) | Planned |
| `GetMyAccess` | Changed | Reads the portal and code from the token; for HeadOffice it reads the head-office database and PORTAL 1 | Planned |
| `ChangePassword` | Changed | For HeadOffice: `User.CheckOldPassword` and `User.ResetPassword` on the head-office database | Planned |
| `ForgotPassword`, `SendResetCode`, `VerifyResetCode`, `ResetPassword` | Unchanged | Admin only, as today. Head-office forgot password is a later phase (HO-Q9) | — |
| `SwitchRole` | Changed | Portal-aware (a legacy user has one role) | Planned |
| Auth `Profile` (2), `Role` (5), `User` (9), `UserRights` (4) | Changed | **Admin only**: a non-Admin portal token gets 403 (ADR-021) | Planned |
| Administration `Ticket` (7) | Changed | **Admin only**: 403 before `AccessRightService` (closes the `RoleId = 1` gap) | Planned |
| The 14 skeleton services | Changed | No action today; the architecture test makes every future action declare its portals | Planned |

## 2. Phase HeadOffice 01: backend files to change or add

| Layer | File | Change |
|---|---|---|
| Shared | `AcMECloud.Persistence`: new `IHeadOfficeDapperHandlerFactory` (the resolver of ADR-020; with `HeadOfficeDatabaseSetting`) | Per-request resolver (ADR-020) |
| Shared | `AcMECloud.Unified/Constant.cs` `SessionField` | `Portal` claim name |
| Shared | `AcMECloud.Core/JwtTokenGenerator.cs`, `UserDetails` | Writes the `Portal` claim |
| Shared | `AcMECloud.Unified/Models/UserContextData.cs` | Reads `Portal` |
| Shared | `AcMECloud.Core` authorization: an `AdminPortal` policy, or a check helper | ADR-021 |
| Auth | `Application/Constants/AuthenticationLimits.cs`, `AuthMessages` | Head-office constants and messages |
| Auth | `Application/Services/Authentication/AuthenticationService.cs` | The head-office branch of `SignIn`; portal-aware exchange, access, switch role and change password |
| Auth | `Application/Services/Access/AccessRightService.cs` | Portal-aware checks |
| Auth | `Infrastructure/Interfaces/Authentication/ISignInUserSource.cs` | Unchanged contract (maybe a head-office name / code read) |
| Auth | `Infrastructure/Repositories/Authentication/HeadOfficeSignInUserSource.cs` (new), a source factory | Dapper on the resolved connection |
| Auth | `Infrastructure/QueryText.cs`, `Params.cs` | `Rights.FetchUserRightsForMenu`, `Rights.FetchRightsByUserRole`, `User.CheckOldPassword`, `User.ResetPassword` (copied unchanged), the head-office lookup (the legacy connection query without its credential columns), the PORTAL 1 menu and visibility-rule query |
| Auth | `Infrastructure/Models/...` `SsoCodeGrant`, `SessionResult` | Portal, organization code and name |
| Auth, Administration | every controller with a token action | The portal declaration (ADR-021) |
| Shared tests | `tests/Shared/...` | The architecture test: every action is `[AllowAnonymous]` or declares its portals |
| Auth | `API/ServiceExtension.cs`, `appsettings*.json` | Registrations; `HeadOfficeDatabase` placeholders (values from secrets) |
| Administration, Masters | `Program.cs` / controllers or `AccessRightService` | The Admin-portal guard |
| Tests | `tests/Services/Auth/...`, `tests/Shared/...`, `tests/Services/Administration/...` | Sign-in per portal, the resolver (no fallback, name validation), the isolation (head-office token refused by admin endpoints), the exchange, change password |

## 3. Phase HeadOffice 01: frontend files to change or add

| App | Files | Change |
|---|---|---|
| `sso-login` | `modules/authentication/{pages/LoginPage.tsx, types/Authentication.types.ts, validators/Authentication.validator.ts, services/authenticationService.ts, hooks/useAuthentication.ts, utils/authenticationUtils.ts}`, routes | Head Office Code, User Name, Password, as the admin login (limits 6 / 50 / 100); keeps the `toPortalHandOff` hand-over to `head-office/sso`. The e-mail Forgot / Reset pages, which do not match the API, are removed. No head-office forgot password in this phase (HO-Q9) |
| `head-office` | `modules/sso` (exists), `app.config.ts` (`passwordPath`), routes, a Change Password page (from admin), `nav.ts` fallback | Change Password (not forced, HO-Q8); the session menu; the organization name in the header (ADR-017) |
| all four (shared, F-15) | `app/types/session.ts`, `app/services/authService.ts`, `app/stores/sessionStore.ts`, `AppLayout` (menu with more than two levels; "Under Development" for pending routes; `useAccessRefresh`) | `portal`, `organizationCode`, `organizationName` in the session; a menu of up to four levels. Byte-identical in the four apps, `admin` first |
| `admin` | none beyond the shared files | The admin login is unchanged |

## 4. Later phases: menus per service (proposal)

| Service | Menus (`MENU.md` #) |
|---|---|
| Auth | Users: User, User Role, User Rights (2-4), Change Password (5) |
| Office | Branch Office (7), Branch Location (8) |
| Finance | Refresh Ledger Balance (9), Finance Masters (12-19), TDS masters (24-28), Generalate Opening Balance (38), Vouchers (40, 42), Branch Grace Days (137) |
| Investments | Fixed Deposit (41) |
| Masters | Legal Entity, Governing Bodies (21-22), Country, State (142-143): on the head-office database, which conflicts with ADR-018 (Masters on `admin_portal`); the owner decides |
| Mapping | Map Governing Bodies (23), Mapping (30-37) |
| Budget | Data > Budget (44-45), Budget > Budget Approved (50) |
| Utilities | Settings (47-48), Message (132) |
| Reports | Home panels (0), Monitor (52), all Reports (55-125), Branch Logged History (138-139) |
| Tools | Downloads (127-130), Upload Voucher (131), Backups (133-136), Community Reports (120) |
| Migration | Import Masters, Import Branches (140-141) |
| Tickets | Post Ticket (145) |
| (static) | User Manual (147) |

## Change log

| Date | Change |
|---|---|
| 2026-12-01 | The owner's decisions (D-HO01.3): no head-office forgot password; Admin-only actions listed (38 actions reviewed); `mustChangePassword` false |
| 2026-12-01 | Created with the analysis (all Planned) |
