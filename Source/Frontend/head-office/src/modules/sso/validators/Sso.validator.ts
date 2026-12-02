import { z } from 'zod'

/** The limit of the one-time code (the Auth API's `ExchangeSsoCode` validator is authoritative; adjust it when the endpoint is built). */
export const SSO_FIELD_LIMITS = Object.freeze({ code: 512 } as const)

/** The texts of the hand-off: Title Case sentences that name the value. */
export const SSO_MESSAGES = Object.freeze({
  codeRequired: 'Sign-In Code Is Required. Sign In Again.',
  codeTooLong: 'Sign-In Code Is Not Valid. Sign In Again.',
} as const)

/** The hand-off address must carry a one-time code. */
export const ssoCallbackSchema = z.object({
  code: z.string().trim().min(1, SSO_MESSAGES.codeRequired).max(SSO_FIELD_LIMITS.code, SSO_MESSAGES.codeTooLong),
})

/** The message of an incomplete hand-off address, or `undefined` when it can be exchanged. */
export const validateSsoCallback = (callback: { code: string }): string | undefined => {
  const result = ssoCallbackSchema.safeParse(callback)
  return result.success ? undefined : result.error.issues[0]?.message
}
