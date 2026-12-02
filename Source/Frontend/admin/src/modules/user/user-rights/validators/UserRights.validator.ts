/** The limits of the Auth API `SaveRightsByRole` validator; the API validator is authoritative. */
export const USER_RIGHTS_LIMITS = Object.freeze({ rightsPerSave: 500 } as const)

/** The texts of the page: the same texts as the Auth API validator. */
export const USER_RIGHTS_MESSAGES = Object.freeze({
  tooManyRights: 'Too Many Rights In One Save.',
} as const)

/** The message of a save the API would refuse, or `undefined` when it can be sent. */
export const validateRightsSave = (menuRightIds: readonly number[]): string | undefined =>
  menuRightIds.length > USER_RIGHTS_LIMITS.rightsPerSave ? USER_RIGHTS_MESSAGES.tooManyRights : undefined
