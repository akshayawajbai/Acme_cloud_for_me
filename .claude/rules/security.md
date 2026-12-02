---
paths:
  - "Source/Backend/src/Services/Auth/**/*.cs"
  - "Source/Backend/src/**/Security/**/*.cs"
  - "Source/Backend/src/**/Authentication/**/*.cs"
  - "Source/Backend/src/Shared/AcMECloud.Core/**/*.cs"
  - "Source/Backend/src/Shared/AcMECloud.Unified/HashEncryption.cs"
---

# Security rules (loaded when authentication, authorization or crypto code is opened)

Load `.claude/skills/security-review/SKILL.md` for the full checklist. In short:

- Authorization is server-side: `[Authorize]` plus a server-side right check read fresh from the database. Scope (branch, head office, user) comes from `UserContextData`, never from the request.
- A password is checked the way the existing system stores it in `admin_portal`, through its existing objects (settled by ADR-011: the legacy SimpleEncrypt value, reproduced in `AcMECloud.Unified/LegacyPassword`, its key and IV only from secrets; ADR-013 for Development). Never log, return, cache or put one in a URL or an exception message.
- No secret in a committed file: JWT key, connection strings, SMTP and encryption keys come from user secrets or the environment.
- A failure answers through `ResultArgs` with a catalog message, never exception text.
- A change to a sign-in, token or access check needs a test for the refusal case (anonymous, other scope, wrong role).
