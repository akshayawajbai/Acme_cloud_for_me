import { useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { Building, Lock, LogIn, UserRound } from '@app/components/icons/fontAwesome'
import { useForm } from 'react-hook-form'
import { Navigate, useLocation, useNavigate } from 'react-router-dom'
import { errorMessage } from '@app/api/unwrapEnvelope'
import { AuthShell, Stack } from '@app/components/layout'
import { Form, FormTextField } from '@app/components/formControls'
import { Button, Icon, TextLink } from '@app/components/ui'
import { appConfig } from '@app/config/app.config'
import { useSession } from '@app/stores/sessionStore'
import { useSignIn } from '../hooks/useAuthentication'
import type { SignInFormValues } from '../types/Authentication.types'
import { AUTHENTICATION_PATHS, emptySignIn, returnPathFromSearch, toSignInInput } from '../utils/authenticationUtils'
import { AUTHENTICATION_FIELD_LIMITS, signInSchema } from '../validators/Authentication.validator'

const PAGE_TITLE = 'Sign In'

/**
 * Sign In of the Admin portal (legacy portal sign-in): head office code, user name and password (`Authentication/SignIn`), then the one-time code is
 * exchanged for this portal's session (`Authentication/ExchangeSsoCode`), which is stored; the page the user asked for (`?returnUrl=`, a path of
 * this app) or the dashboard opens. A user who is already signed in is sent to the dashboard.
 */
export default function LoginPage() {
  //#region Hooks
  const location = useLocation()
  const navigate = useNavigate()
  const token = useSession((s) => s.token)
  const login = useSession((s) => s.login)
  const signIn = useSignIn(appConfig.portal)
  //#endregion

  //#region States
  const [error, setError] = useState<string>()
  const [returnPath] = useState(() => returnPathFromSearch(location.search))
  /** True from a successful sign-in until the next page opens, so the button keeps its loader and the signed-in redirect does not run. */
  const [leaving, setLeaving] = useState(false)
  //#endregion

  //#region Form
  const { control, handleSubmit, formState: { isSubmitting } } = useForm<SignInFormValues>({ resolver: zodResolver(signInSchema), mode: 'onBlur', defaultValues: emptySignIn() })
  //#endregion

  //#region Functions
  const busy = isSubmitting || leaving
  //#endregion

  //#region Handlers
  const submit = handleSubmit(async (values) => {
    setError(undefined)
    try {
      const result = await signIn.mutateAsync(toSignInInput(values))
      setLeaving(true)
      login(result.data)
      void navigate(returnPath, { replace: true })
    } catch (e) {
      setError(errorMessage(e))
    }
  })
  //#endregion

  //#region Render
  if (token && !leaving) return <Navigate to="/" replace />
  return (
    <AuthShell title={PAGE_TITLE} subtitle={`Sign in to the ${appConfig.moduleTitle} portal`}>
      <Stack gap={5}>
        <Form id="formSignIn" onSubmit={(e) => { void submit(e) }} error={error} errorTitle={PAGE_TITLE}>
          <FormTextField control={control} id="txtHeadOfficeCode" name="headOfficeCode" size="lg" label="Head Office Code" placeholder="Enter head office code" autoComplete="organization" autoCapitalize="none" spellCheck={false} autoFocus startIcon={<Icon as={Building} />} maxLength={AUTHENTICATION_FIELD_LIMITS.headOfficeCode} required />
          <FormTextField control={control} id="txtUserName" name="userName" size="lg" label="User Name" placeholder="Enter user name" autoComplete="username" autoCapitalize="none" spellCheck={false} startIcon={<Icon as={UserRound} />} maxLength={AUTHENTICATION_FIELD_LIMITS.userName} required />
          <FormTextField control={control} id="txtPassword" name="password" size="lg" label="Password" type="password" placeholder="Enter password" autoComplete="current-password" autoCapitalize="none" spellCheck={false} startIcon={<Icon as={Lock} />} maxLength={AUTHENTICATION_FIELD_LIMITS.password} action={<TextLink id="lnkForgotPassword" to={AUTHENTICATION_PATHS.forgot}>Forgot Password?</TextLink>} required />
          <Button id="btnSignIn" startIcon={<Icon as={LogIn} />} type="submit" loading={busy} size="lg" fullWidth>{busy ? 'Signing In…' : 'Sign In'}</Button>
        </Form>
      </Stack>
    </AuthShell>
  )
  //#endregion
}
