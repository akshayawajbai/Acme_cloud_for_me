import { useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { Building, Lock, LogIn, UserRound } from '@app/components/icons/fontAwesome'
import { useForm } from 'react-hook-form'
import { useLocation } from 'react-router-dom'
import { errorMessage } from '@app/api/unwrapEnvelope'
import { AuthShell, Stack, Text } from '@app/components/layout'
import { Form, FormTextField } from '@app/components/formControls'
import { Button, Icon } from '@app/components/ui'
import { useSignIn } from '../hooks/useAuthentication'
import type { SignInFormValues } from '../types/Authentication.types'
import { emptySignIn, returnUrlFromSearch, toPortalHandOff, toSignInInput } from '../utils/authenticationUtils'
import { AUTHENTICATION_FIELD_LIMITS, signInSchema } from '../validators/Authentication.validator'

const PAGE_TITLE = 'Welcome Back'

/**
 * Sign In of AcMECloud (the SSO Login app, phase HeadOffice 01): the legacy portal sign-in with the head office code, the user name and the password
 * (Auth API, `Authentication/SignIn`, through the gateway). The API answers with the portal of the user (Head Office for a head-office user) and a
 * one-time code; the browser is then sent to that portal's hand-off route (`/sso`), which exchanges the code for its session and opens the page the
 * user asked for (`?returnUrl=`, used only when it is an address of that portal). A refused sign-in shows the API's message unchanged.
 */
export default function LoginPage() {
  //#region Hooks
  const location = useLocation()
  const signIn = useSignIn()
  //#endregion

  //#region States
  const [error, setError] = useState<string>()
  const [returnUrl] = useState(() => returnUrlFromSearch(location.search))
  /** True from a successful sign-in until the browser has left for the portal, so the button keeps its loader. */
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
      globalThis.location.replace(toPortalHandOff(result.data, returnUrl))
    } catch (e) {
      setError(errorMessage(e))
    }
  })
  //#endregion

  //#region Render
  return (
    <AuthShell title={PAGE_TITLE} subtitle="Sign in to AcMECloud">
      <Stack gap={5}>
        <Form id="formSignIn" onSubmit={(e) => { void submit(e) }} error={error} errorTitle={PAGE_TITLE}>
          <FormTextField control={control} id="txtHeadOfficeCode" name="headOfficeCode" size="lg" label="Head Office Code" placeholder="Enter head office code" autoComplete="organization" autoCapitalize="none" spellCheck={false} autoFocus startIcon={<Icon as={Building} />} maxLength={AUTHENTICATION_FIELD_LIMITS.headOfficeCode} required />
          <FormTextField control={control} id="txtUserName" name="userName" size="lg" label="User Name" placeholder="Enter user name" autoComplete="username" autoCapitalize="none" spellCheck={false} startIcon={<Icon as={UserRound} />} maxLength={AUTHENTICATION_FIELD_LIMITS.userName} required />
          <FormTextField control={control} id="txtPassword" name="password" size="lg" label="Password" type="password" placeholder="Enter password" autoComplete="current-password" autoCapitalize="none" spellCheck={false} startIcon={<Icon as={Lock} />} maxLength={AUTHENTICATION_FIELD_LIMITS.password} required />
          <Button id="btnSignIn" startIcon={<Icon as={LogIn} />} type="submit" loading={busy} size="lg" fullWidth>{busy ? 'Signing In…' : 'Sign In'}</Button>
        </Form>
        <Text tone="muted" size="sm">Sign in with the code of your head office.</Text>
      </Stack>
    </AuthShell>
  )
  //#endregion
}
