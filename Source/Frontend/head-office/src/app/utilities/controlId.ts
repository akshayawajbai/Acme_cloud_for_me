import { toPascalCase } from './valueConvert'

/**
 * The stable id (rule F-20) a form control takes from its field name when the page gives no `id`: the control's prefix plus the name in PascalCase
 * (`'txt'` and `'firstName'` give `txtFirstName`, `'ddl'` and `'address.country'` give `ddlAddressCountry`). Deterministic, so the same field has the
 * same id on every render; `prefix` alone when the name has no letter or digit.
 */
export const toControlId = (prefix: string, name: string | null | undefined): string => `${prefix}${toPascalCase(name)}`

/**
 * The base id (rule F-20) of a pair of fields the form keeps under two names, when the page gives no `id`: the prefix plus the part the two names
 * share, without a trailing `Line` or digits, in PascalCase (`'txt'`, `'addressLine1'` and `'addressLine2'` give `txtAddress`).
 */
export const toPairControlId = (prefix: string, first: string, second: string): string => {
  let shared = 0
  while (shared < first.length && shared < second.length && first.charAt(shared) === second.charAt(shared)) shared += 1
  return toControlId(prefix, first.slice(0, shared).replace(/(Line)?\d*$/i, ''))
}
