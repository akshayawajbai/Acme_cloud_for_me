import { useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { Check, KeyRound } from '@app/components/icons/fontAwesome'
import { useForm, type FieldErrors } from 'react-hook-form'
import { errorMessage } from '@app/api/unwrapEnvelope'
import { notify } from '@app/components/feedback'
import { Form, FormActions, FormTextField } from '@app/components/formControls'
import { Show } from '@app/components/layout'
import { Button, Icon } from '@app/components/ui'
import { collectFieldErrorMessages } from '@app/utilities/formErrors'
import { useVerifyResetCode } from '../../hooks/useAuthentication'
import type { ConfirmationCodeFormValues } from '../../types/Authentication.types'
import { emptyConfirmationCode } from '../../utils/authenticationUtils'
import { AUTHENTICATION_FIELD_LIMITS, confirmationCodeSchema } from '../../validators/Authentication.validator'

/** Step 3 of Forgot Password: the 4-digit confirmation code (`Authentication/VerifyResetCode`). Once verified, the box is locked (legacy). */
export function ConfirmationCodeStep({ pageTitle, userName, locked, onVerified }: { pageTitle: string; userName: string; locked: boolean; onVerified: (code: string) => void }) {
  //#region Hooks
  const verify = useVerifyResetCode()
  //#endregion

  //#region States
  const [formError, setFormError] = useState<string>()
  //#endregion

  //#region Form
  const { control, handleSubmit, formState: { isSubmitting } } = useForm<ConfirmationCodeFormValues>({ resolver: zodResolver(confirmationCodeSchema), defaultValues: emptyConfirmationCode() })
  //#endregion

  //#region Handlers
  const handleValid = async (values: ConfirmationCodeFormValues) => {
    setFormError(undefined)
    try {
      notify.result(pageTitle, await verify.mutateAsync({ userName, code: values.code }))
      onVerified(values.code)
    } catch (e) {
      setFormError(errorMessage(e))
    }
  }

  const handleInvalid = (errors: FieldErrors<ConfirmationCodeFormValues>) => {
    notify.error(pageTitle, collectFieldErrorMessages(errors))
  }

  const submit = handleSubmit(handleValid, handleInvalid)
  //#endregion

  //#region Render
  return (
    <Form id="formConfirmationCode" onSubmit={(e) => { void submit(e) }} error={formError} errorTitle={pageTitle}>
      <FormTextField control={control} id="txtConfirmationCode" name="code" size="lg" label="Confirmation Code" placeholder="Enter confirmation code" inputFormat="digits" autoComplete="one-time-code" autoFocus startIcon={<Icon as={KeyRound} />} maxLength={AUTHENTICATION_FIELD_LIMITS.code} disabled={locked} required />
      <Show when={!locked}>
        <FormActions variant="inline">
          <Button id="btnVerifyCode" startIcon={<Icon as={Check} />} type="submit" variant="primary" loading={isSubmitting}>Verify Code</Button>
        </FormActions>
      </Show>
    </Form>
  )
  //#endregion
}
