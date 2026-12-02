# ADR-021: The token carries the portal and the organization; every endpoint declares the portals it serves

- **Date:** 2026-12-01
- **Decided by:** the owner (direction given 2026-12-01, D-HO01.3; approved 2026-12-01, D-HO01.4)
- **Status:** Accepted (2026-12-01, D-HO01.4)
- **Source:** `Doc/Migration/HeadOffice/01-SignIn/DECISIONS.md` (HO-Q4, HO-Q15); analysis `Doc/Migration/HeadOffice/00-Analysis/ANALYSIS.md` section 6.3.

## Context

- **What the token holds today.** Tokens carry `UserId`, `RoleId`, `HeadOfficeCode` and `BranchCode`, but no portal. Every service validates them with plain `[Authorize]`.
- **The problem.** User and role ids are unique only within one database. `sdbinm` role 1 is "Admin", exactly like `admin_portal` role 1. Two checks would therefore treat a head-office Admin as the admin-portal Admin:
  - Administration lets `RoleId = 1` from the token through every check (`AccessRightService.cs:44`, ADR-018).
  - Auth's access check re-reads `admin_portal.user_info` by the token's `UserId`.
- **The inventory on 2026-12-01.** There are 38 actions with logic:
  - Auth: `Authentication` 9 (6 anonymous), `Profile` 2, `Role` 5, `User` 9, `UserRights` 4.
  - Administration: `Ticket` 7.
  - The other 14 services are empty skeletons.

## Decision

1. **Claims.** Auth writes two claims, verified at sign-in:
   - `Portal`: `Admin` | `HeadOffice` | `BranchOffice`.
   - `HeadOfficeCode`: the organization signed in to. It is empty for Admin, and for a head office it is the code that was typed and resolved (ADR-020), never `user_info.HEAD_OFFICE_CODE`.

   `UserContextData` exposes `Portal`. A token without a `Portal` claim is refused everywhere, so tokens issued before this change need a new sign-in.
2. **Every authorized endpoint declares its portals** with a shared attribute or policy from `AcMECloud.Core` (for example `[PortalAccess(Portal.Admin)]`). A token of another portal answers **403** before any role, right or database check.
   - **Admin only:** Auth `Profile`, `Role`, `User`, `UserRights`; Administration `Ticket`; Masters and every later `admin_portal` endpoint.
   - **Admin and HeadOffice:** Auth `ChangePassword`, `GetMyAccess`, `SwitchRole`. The service picks the user source by portal: `admin_portal` for Admin, the resolved head-office database for HeadOffice.
   - **Anonymous:** sign-in, code exchange, and the admin forgot-password steps. They are unchanged for Admin. The head-office forgot password is a later phase.
   - **Enforced by a test.** An architecture test fails when a controller action has neither `[AllowAnonymous]` nor a portal declaration. That covers the 14 skeleton services too, as soon as they get actions.
3. **Identity is never mixed.**
   - A role or user id is looked up only in the database of the token's portal and organization.
   - The admin rule "role 1 is Read/Write everywhere" (ADR-016) applies to Admin tokens only.
   - The legacy head-office rule "roles 1 and 2 skip the rights" applies to HeadOffice tokens only, within their own head-office database.
4. **One-time codes.** A code holds the portal and the head-office code. It is single use, lives 120 seconds, and the exchange refuses a different portal (already so).

## Consequences

- A head-office Admin can never reach an admin-portal endpoint, and an admin token can never reach a head-office database.
- A user cannot reach another head office: the database is chosen only from the signed token.
- This changes shared code (`AcMECloud.Core`, `AcMECloud.Unified`) and every existing controller. Their tests cover the 403 for the other portal and the old token without the claim.
- After deployment, everyone signs in again, as with ADR-018.
- **Exception kept:** ADR-018 lets Administration read the role from the token (rule 0.21). It now applies only together with `Portal = Admin`.
- **Logout** stays a client-side sign-out (HO-Q16): a token cannot be revoked before it expires (1440 minutes), as in the admin portal today.
