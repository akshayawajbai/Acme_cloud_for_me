import { useEffect, useRef, useState } from 'react'
import { LogIn } from '@app/components/icons/fontAwesome'
import { useNavigate } from 'react-router-dom'
import { errorMessage } from '@app/api/unwrapEnvelope'
import { AuthShell, Show, Stack } from '@app/components/layout'
import { Alert, Button, Icon, Spinner } from '@app/components/ui'
import { appConfig } from '@app/config/app.config'
import { SSO_CALLBACK_PATH, ssoSignInUrl } from '@app/config/sso'
import { useSession } from '@app/stores/sessionStore'
import { useExchangeSsoCode } from '../hooks/useSso'
import { readSsoCallback, toExchangeInput } from '../utils/ssoUtils'
import { validateSsoCallback } from '../validators/Sso.validator'

const PAGE_TITLE = 'Single Sign-On'

/**
 * The hand-off from the SSO Login app (`/sso?code=...&returnUrl=/path`): the one-time code is read once, removed from the address bar and exchanged
 * with the Auth API (`Authentication/ExchangeSsoCode`) for this portal's session; then the page the user asked for opens. A missing, used or expired
 * code shows the message and a way back to the sign-in.
 */
export default function SsoCallbackPage() {
  //#region Hooks
  const navigate = useNavigate()
  const login = useSession((s) => s.login)
  const { mutateAsync } = useExchangeSsoCode()
  //#endregion

  //#region States
  const [callback] = useState(() => readSsoCallback(globalThis.location.search))
  const [invalidMessage] = useState(() => validateSsoCallback(callback))
  const [error, setError] = useState<string | undefined>(invalidMessage)
  /** The code works once: the exchange starts once, also when React runs the effect twice in development. */
  const started = useRef(false)
  //#endregion

  //#region Effects
  useEffect(() => {
    if (started.current) return
    started.current = true
    // The code leaves the address bar as soon as it is read.
    void navigate(SSO_CALLBACK_PATH, { replace: true })
    if (invalidMessage) return
    mutateAsync(toExchangeInput(callback, appConfig.portal))
      .then((result) => {
        login(result.data)
        void navigate(callback.returnPath, { replace: true })
      })
      .catch((e: unknown) => { setError(errorMessage(e)) })
  }, [callback, invalidMessage, login, mutateAsync, navigate])
  //#endregion

  //#region Handlers
  const handleSignInAgain = () => {
    globalThis.location.replace(ssoSignInUrl())
  }
  //#endregion

  //#region Render
  return (
    <AuthShell title={PAGE_TITLE} subtitle={`Opening the ${appConfig.moduleTitle} portal`}>
      <Stack gap={5}>
        <Show when={error} fallback={<Spinner label="Signing In" />}>
          <Alert tone="danger" title={PAGE_TITLE}>{error}</Alert>
          <Button id="btnSignInAgain" startIcon={<Icon as={LogIn} />} size="lg" fullWidth onClick={handleSignInAgain}>Sign In Again</Button>
        </Show>
      </Stack>
    </AuthShell>
  )
  //#endregion
}
