# Head Office project History: every change, newest first

One line per change of any Head Office phase; the details are in the phase's `HISTORY.md`, the questions and answers in its `DECISIONS.md`. Format: `Doc/Migration/README.md`, "The phase records".

| Date | Phase | Change | Details |
|---|---|---|---|
| 2026-12-01 | 01 | Database operations 1 to 3 run and validated, `acme_ho_auth` created, user secrets set, one generic sign-in error, temporary databases dropped, live checks through the gateway | `01-SignIn/HISTORY.md`, D-HO01.5 |
| 2026-12-01 | 01 | Phase built: portal isolation (ADR-021), head-office connection (ADR-020), head-office sign-in, menu and Change Password, sso-login and head-office apps; 1 801 tests green; reviews run; database operations waiting for confirmation | `01-SignIn/HISTORY.md`, D-HO01.4 |
| 2026-12-01 | 01 | Owner decisions recorded (connection, menu option A, legacy password status, no head-office forgot password); ADR-020 to 022 proposed; SQL in three operations with backup and rollback; final scope for approval | `01-SignIn/HISTORY.md`, D-HO01.3 |
| 2026-12-01 | 01 | Analysis rechecked against the owner's legacy source (`git portal 10-09`); proposed SQL for the PORTAL 1 menu and the `sdbinm` clean-up | `01-SignIn/HISTORY.md`, D-HO01.2 |
| 2026-12-01 | 00 / 01 | Head Office analysis (database check, legacy sign-in, menu inventory, services) and the Phase 01 Sign-In draft; 12 owner decisions open | `01-SignIn/HISTORY.md`, D-HO01.1 |
