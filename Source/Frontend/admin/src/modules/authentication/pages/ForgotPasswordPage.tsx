import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import type { ApiResult } from '@app/api/unwrapEnvelope'
import { AuthShell, Show, Stack } from '@app/components/layout'
import { Alert, TextLink } from '@app/components/ui'
import type { ForgotPasswordStep } from '../types/Authentication.types'
import { AUTHENTICATION_PATHS } from '../utils/authenticationUtils'
import { ConfirmationCodeStep } from './partials/ConfirmationCodeStep'
import { NewPasswordStep } from './partials/NewPasswordStep'
import { ResetChannelStep } from './partials/ResetChannelStep'
import { UserNameStep } from './partials/UserNameStep'

const PAGE_TITLE = 'Forgot Password'

/**
 * Forgot Password, the four legacy steps on one page (`ForgotPassword.aspx`): (1) the user name, (2) SMS or Email for the confirmation code, which can
 * be sent again, (3) the 4-digit code, (4) the new password typed twice. Each step opens only after the one before it succeeded, and the user name and
 * code boxes are locked once accepted. Every answer of the Auth API is shown unchanged.
 */
export default function ForgotPasswordPage() {
  //#region Hooks
  const navigate = useNavigate()
  //#endregion

  //#region States
  const [step, setStep] = useState<ForgotPasswordStep>('userName')
  const [userName, setUserName] = useState('')
  const [code, setCode] = useState('')
  const [codeSent, setCodeSent] = useState(false)
  const [doneMessage, setDoneMessage] = useState('')
  //#endregion

  //#region Handlers
  const handleUserNameAccepted = (value: string) => {
    setUserName(value)
    setStep('channel')
  }

  const handleCodeSent = () => {
    setCodeSent(true)
    setStep('code')
  }

  const handleCodeVerified = (value: string) => {
    setCode(value)
    setStep('newPassword')
  }

  const handleReset = (result: ApiResult<null>) => {
    setDoneMessage(result.statusMessage)
    setStep('done')
  }

  const handleCancel = () => {
    void navigate(AUTHENTICATION_PATHS.login)
  }
  //#endregion

  //#region Render
  return (
    <AuthShell title={PAGE_TITLE} subtitle="Recover the password of your account">
      <Stack gap={5}>
        <Show when={step === 'done'}>
          <Alert tone="success" title={PAGE_TITLE}>{doneMessage}</Alert>
        </Show>
        <Show when={step !== 'done'}>
          <UserNameStep pageTitle={PAGE_TITLE} locked={step !== 'userName'} onAccepted={handleUserNameAccepted} />
          <Show when={step !== 'userName'}>
            <ResetChannelStep pageTitle={PAGE_TITLE} userName={userName} sent={codeSent} locked={step === 'newPassword'} onSent={handleCodeSent} />
          </Show>
          <Show when={step === 'code' || step === 'newPassword'}>
            <ConfirmationCodeStep pageTitle={PAGE_TITLE} userName={userName} locked={step === 'newPassword'} onVerified={handleCodeVerified} />
          </Show>
          <Show when={step === 'newPassword'}>
            <NewPasswordStep pageTitle={PAGE_TITLE} userName={userName} code={code} onReset={handleReset} onCancel={handleCancel} />
          </Show>
        </Show>
        <TextLink id="lnkBackToSignIn" to={AUTHENTICATION_PATHS.login}>Back To Sign In</TextLink>
      </Stack>
    </AuthShell>
  )
  //#endregion
}
