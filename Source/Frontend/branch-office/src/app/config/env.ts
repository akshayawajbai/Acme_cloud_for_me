import { z } from 'zod'
import { withoutTrailingSlash } from '@app/utilities/valueConvert'

/**
 * Typed, validated runtime environment. The only place that reads `import.meta.env`.
 * The environment is the Vite mode (`vite --mode pilot`, `.env.pilot`). Env values are public (compiled into the bundle): no secrets.
 * Every app validates the same keys (rule F-15); an app's `.env` files set only the keys it uses and the defaults (the local dev ports) fill the rest.
 */
export const APP_ENVIRONMENTS = ['Development', 'Staging', 'Pilot', 'Live'] as const
export type AppEnvironment = (typeof APP_ENVIRONMENTS)[number]

/** An absolute http(s) origin such as `http://localhost:5201` (a trailing slash is removed). */
const origin = (fallback: string) =>
  z
    .string()
    .trim()
    .default(fallback)
    .pipe(z.url({ protocol: /^https?$/ }))
    .transform(withoutTrailingSlash)

const schema = z.object({
  /** Gateway origin of the backend APIs. */
  VITE_API_BASE_URL: z.string().trim().min(1).default('http://localhost:5200'),
  /** The SSO Login app: a portal without a session sends the browser here (with a return URL). */
  VITE_SSO_LOGIN_URL: origin('http://localhost:5201'),
  /** The portals the SSO Login app hands a signed-in user to, by the portal the Auth API names. */
  VITE_ADMIN_URL: origin('http://localhost:5202'),
  VITE_HEAD_OFFICE_URL: origin('http://localhost:5203'),
  VITE_BRANCH_OFFICE_URL: origin('http://localhost:5204'),
})

const parsed = schema.safeParse(import.meta.env)
if (!parsed.success) throw new Error(`Invalid environment configuration: ${z.prettifyError(parsed.error)}`)

/**
 * True in a development build (`npm run dev`), false in every built bundle. A plain constant, not a property of `env`, so the build removes the code it
 * guards (the development-only Component Library route and menu entry, frontend-standards F-5).
 */
export const isDevBuild: boolean = import.meta.env.DEV

const environment = APP_ENVIRONMENTS.find((name) => name.toLowerCase() === import.meta.env.MODE.toLowerCase()) ?? 'Development'

export const env = Object.freeze({
  environment,
  apiBaseUrl: parsed.data.VITE_API_BASE_URL,
  isDev: isDevBuild,
  ssoLoginUrl: parsed.data.VITE_SSO_LOGIN_URL,
  adminUrl: parsed.data.VITE_ADMIN_URL,
  headOfficeUrl: parsed.data.VITE_HEAD_OFFICE_URL,
  branchOfficeUrl: parsed.data.VITE_BRANCH_OFFICE_URL,
})
