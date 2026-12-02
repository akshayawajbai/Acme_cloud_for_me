---
name: security-review
description: "Security checklist (OWASP Top 10 and API Top 10) tailored to AcMECloud. Use to review a diff or a feature that touches authentication, authorization, input, files, SQL, configuration, secrets, logging or rich text, or before a release."
---

# Security review (AcMECloud)

Review the **diff**, not the whole system. For each item answer pass, fail or not applicable, with the file and line. Report only findings; do not rewrite the code.

## 1. Authentication and sessions (API2, A07)

- Sign-in, forgot-password and reset endpoints are rate limited (no rate-limit policy exists yet: the `Auth` service adds one with its first anonymous endpoint, `AddRateLimiter` with a per-client-address partition) and give one neutral message for "no such user" and "wrong password".
- A password is never logged, returned, or placed in a URL, an exception message or a cache key. Passwords are checked the way the existing system stores them in `admin_portal`, through its existing objects (settled by ADR-011: the legacy SimpleEncrypt value, reproduced in `AcMECloud.Unified/LegacyPassword`, its key and IV only from secrets; ADR-013 for Development).
- The JWT key comes from user secrets or the environment, is at least 32 characters, issuer and audience are validated, `ClockSkew` is zero. No secret in a committed `appsettings*.json`, `.env*` or script.

## 2. Authorization (API1, API3, API5, A01)

- Every controller or action that is not meant to be public carries `[Authorize]` and declares its portals with `[PortalAccess(...)]` (ADR-021: 401 without a known `Portal` claim, 403 for another portal; `admin_portal` endpoints are Admin only); a public action is deliberate, marked `[AllowAnonymous]` and listed in the service note.
- Feature and role checks run on the server, reading the right fresh from the database (the service's `AccessRightService`, backend-api-standards 0.21). User and role ids are looked up only in the database of the token's portal; a head-office role 1 is never the admin portal's Admin. A head-office database is chosen only from the signed token (ADR-020), never from the request. A hidden button or menu item in a frontend app is not a control.
- Scope comes from `UserContextData` (branch, head office, user), **never from the request**. A request that names an id of another branch is refused (test it).
- Audit columns (`CreatedBy`, `UpdatedBy`, ...) are stamped from `UserContextData`, never from a DTO (mass assignment).

## 3. Input and data (A03, API8)

- Every input DTO has a FluentValidation validator with named limits; the validator is authoritative.
- SQL only through parameters (MySqlConnector / Dapper `DynamicParameters` with the `Params.cs` names, stored procedures or `QueryText.cs` constants) or EF Core LINQ. Findings: any string concatenation or interpolation into SQL text; EF Core `FromSqlRaw` / `ExecuteSqlRaw` / `SqlQueryRaw` (raw SQL belongs in `QueryText.cs` through Dapper; `FromSql` / `FromSqlInterpolated` are parameterised but still a finding under the project rule); `SortBy` or any request value used as a column or table name instead of a `CASE` whitelist. No procedure is written in this repository (the existing ones are used as they are, `existing-database` skill). An existing procedure that builds dynamic SQL (`CONCAT` + `PREPARE` / `EXECUTE`) from a value we pass is reported to the owner, and that value is restricted to a fixed whitelist by the validator; a copied legacy query that concatenated a value is parameterised and reported, never left concatenated.
- Connection strings: no `AllowUserVariables=true` and no `AllowLoadLocalInfile=true` (neither is needed; the first lets a `@name` that is not a parameter through silently, the second lets the server read client files); `SslMode=Required` or stricter outside a local machine; `AllowPublicKeyRetrieval=true` only on a local server. The application account has only the rights it needs on its database (`admin_portal` or `AcmeCloud_SDB`: read, write and `EXECUTE` as the existing objects need, no DDL right; create and insert on `AcmeCloud_AuditLog`, where the log sink creates its tables), never on the `mysql` system database.
- `LIKE` search: a `%` or `_` typed by the user is a wildcard; it is not an injection, but escape it when a literal match matters, and never accept a leading wildcard on a large table (performance, backend-api-standards 0.28).
- Rich text is sanitised on the server before it is saved (`ConversionHelper.ToSafeRichText`, allow-list). Any new save path that skips it is a finding. Rendering uses the shared rich-text view component of the frontend.
- Files: read, write and download only under `ApplicationFilePath:Doc_BasePath`, server-chosen names, extension and size checked, path traversal refused. Never the gateway `wwwroot`.

## 4. Errors, logging, exposure (A05, A09, API9)

- A failure answers through `ResultArgs` with a catalog message and no exception text; the global handler returns a TraceId, not a stack.
- Logs hold identifiers, not personal data, passwords, tokens or full request bodies.
- Swagger, Scalar and the start page are served in every environment (as in the reference; an open item for the owner); CORS is on the gateway only (ADR-014: no service calls `AddCorsSetup` / `UseCors`), and the gateway's `Cors:AllowOrigin` is an explicit origin list outside Development; no stray debug endpoint.

## 5. Frontend (A03, A08)

- No token or personal data in logs, URLs or `console`; the token handling stays in the session store and `httpClient`. The SSO one-time code (exchanged at once by the `admin` sign-in page, or handed by `sso-login` to the `/sso` page of `head-office` and `branch-office`) travels once, is exchanged once by the Auth API (`Authentication/ExchangeSsoCode`) and is never stored or logged.
- No `dangerouslySetInnerHTML` outside the shared rich-text view component; no `eval`, no inline script.
- No secret in a `.env.*` file (public values only).

## 6. Supply chain (A06, A08)

Run and attach the result when dependencies change: `dotnet list package --vulnerable --include-transitive` (from `Source/Backend`), `npm audit --omit=dev` (in each touched app). No new package without a reason.

## Known open items

These are known and open, inherited with the shared code copied from the reference project (`.claude/architecture/Platform/backend.md` section 7): no lockout or throttling exists yet (the portal sign-in of phase Admin 01 and the head-office sign-in of phase HeadOffice 01 are built; rate limiting of the anonymous Auth actions, `SignIn` first, is open); the head-office `SignIn` answers 503 instead of 401 for a registered, activated head office whose database is unavailable, which reveals that the code exists; passwords keep the existing system's reversible encryption (ADR-011); the token lifetime (`JWTSetting:AccessTokenMinutes`, default 1440) has no refresh token or server-side revocation in either portal (logout is client-side, HO-Q16) and the frontend keeps the session in `localStorage`; the SSO one-time-code store is in Auth's process memory (one Auth instance only); Swagger and Scalar are mapped in every environment; the gateway's CORS falls back to any origin in Development when `Cors:AllowOrigin` is empty; HTTP security headers and a CSP are not complete. Do not report them again as new findings of a diff; report only if the diff makes one worse.
