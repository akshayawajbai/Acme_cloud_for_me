---
paths:
  - "Source/Backend/**/*.cs"
---

# Backend rules (loaded when a backend C# file is opened)

Before you change backend code, load `.claude/skills/backend-api-standards/SKILL.md`; it is the checklist and it wins over habit. These are the rules that fail a review first (numbers are its sections):

- Zero warnings and zero errors, no `#pragma warning disable`, no `[SuppressMessage]`, no `<NoWarn>` (0.16).
- Layers: controller action body is one return line (0.3); the **only** `try/catch` is in the service (0.6); a repository uses the EF Core context of its database for simple CRUD and Dapper through `IDapperHandler` for lists and heavy queries, one line per call; entities never leave the repository (0.4, 0.5).
- SQL text only in `QueryText.cs`, procedure names only in `StoredProcedure.cs`, parameter names only in `Params.cs`; `ActionId` is always `(int)DefaultNumber.X`, in order, no gap (0.4, 0.25).
- XML comment on every member, never `/// <inheritdoc />` (0.8). One-line constructors and signatures (0.2, 0.14), at most 3 parameters then a DTO (0.15), no private methods in a service project (0.17).
- The signed-in user and every audit column come from `UserContextData`, never from the request (0.9).
- Settings through a typed class (0.11); log and error text in catalogs, Title Case, written by the API (0.12, 0.27); no magic numbers (0.13).
- Conversions only through `ConversionHelper` / `CommonMethods` (0.19). Files only under `ApplicationFilePath:Doc_BasePath` (0.18).
- A new controller, action, service or validator gets its tests in the same change, in the mirrored folder (0.23). Run `dotnet test`.
- Lists are paged, sorted and searched in SQL, through Dapper (0.28).
- Never hand-edit a scaffolded file (`AcMECloud.Persistence/Entities/Models/**`, `AcMECloudSdbDbContext.cs`, `AcMECloudSsoDbContext.cs`): model settings go in the `.Config.cs` partial; regenerate with `tools/scaffold-db.ps1` (`Doc/Backend/ScaffoldCommand.md`).
- Finding existing code: query the graph first (`CLAUDE.md`, "Finding code"), then read the real file.
