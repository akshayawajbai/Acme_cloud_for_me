# Phase 06: Admin Country

- **Status:** Draft (after phase 02; D7 for the State pages). **Recommended: move to the head-office project**: `admin_portal.country` has no currency columns, so the legacy page cannot work for the admin (`../00-Analysis/DATABASE-CHECK.md` section 3, finding 4)
- **Owner:** {owner}

## 1. Source (legacy)

| Legacy project | Page / screen | Path in the legacy source | Notes |
|---|---|---|---|
| AcMeERP | Country list | `AcMeERP/Module/Master/CountryView.aspx(.cs)` | Columns: Country, Country Code, Currency Code, Symbol, Currency Name. Actions: Add, Edit, Delete |
| AcMeERP | Country add / edit | `AcMeERP/Module/Master/CountryAdd.aspx(.cs)` | Country (50), Country Code (5), Symbol (8), Currency Code (8), Currency Name (40), all required |
| AcMeERP | State list / add | `AcMeERP/Module/Master/StateView.aspx`, `StateAdd.aspx` | **Copies of the Country pages**: they read and write `country` |
| Bosco.SQL | `Country.FetchAll`, `Fetch`, `Add`, `Update`, `Delete` | `Bosco.SQL/MasterSQL/CountrySQL.cs` | Parameterised already |

## 2. Target

| Service | Frontend app | Module / pages |
|---|---|---|
| `Masters` | `admin` | `country`: Country List, Country Details |

## 3. Existing database objects (used as they are, never changed)

| Database (legacy) | Kind | Exact name | Operations |
|---|---|---|---|
| admin_portal | table | `country` | SELECT, INSERT, UPDATE, DELETE (by COUNTRY_ID) |

For the portal admin the legacy uses `admin_portal.country`, because no head office is in session. The admin portal therefore targets `admin_portal`.

## 4. Endpoints and pages to build

| Endpoint or page | What it does | Who may use it | Differs from legacy? |
|---|---|---|---|
| Country list (ordered by Country) | | `Data/CountryView` | no (small table; no paging needed) |
| Country get / add / update | Legacy required-field messages | `Data/CountryAdd` | **yes:** duplicate Country or Country Code refused (owner to confirm) |
| Country delete | | `Data/CountryAdd` (legacy has no separate delete activity for the admin) | **yes:** confirmation dialog; refused while referenced (owner to confirm which tables) |

State: dropped (D7) unless the owner asks for a real screen on the `state` table.

## 5. Out of scope

- Head-office country lists.
- The currency exchange rate table.

## 6. Acceptance checks

- [ ] List, add, edit, delete a country; the legacy page shows the same data.
- [ ] Build 0 warnings, tests, `npm run check` in `admin`.
