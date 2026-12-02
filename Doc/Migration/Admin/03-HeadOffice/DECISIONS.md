# Phase Admin 03 Decisions: questions asked and the owner's answers

Format: `Doc/Migration/README.md`, "The phase records". The phase is not started; its document is blocked by D2, D3 and D5 of `../00-Analysis/ANALYSIS.md`.

## Answered

None yet.

## Open (asked, not answered yet)

On 2026-11-27, after the owner's request "start the phase 03", these four questions were asked; the owner turned to other work before answering:

1. **How a service reaches a head office's database (D2).** Options:
   - read HOST_NAME / DB_NAME / USERNAME / PASSWORD from `head_office`, as the legacy does;
   - a server-side store per head-office code;
   - the portal only for now, with the head-office database writes postponed.
2. **Creating head-office databases (D3).** Options:
   - the database must exist already, created by the DBA (recommended);
   - create it at runtime like the legacy (`CREATE DATABASE` plus `ACPERP_HO.sql`).
3. **The service of the phase.** Options:
   - Office with its own connection to `admin_portal` (recommended);
   - the Auth service.
4. **A head-office database for testing.** Options:
   - restore the `bsgrmg` dump on the local server as a new database;
   - the owner provides one.
