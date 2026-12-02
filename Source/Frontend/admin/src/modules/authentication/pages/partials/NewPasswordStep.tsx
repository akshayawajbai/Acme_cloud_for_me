import { useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { Lock, Save, X } from '@app/components/icons/fontAwesome'
import { useForm, type FieldErrors } from 'react-hook-form'
import { errorMessage, type ApiResult } from '@app/api/unwrapEnvelope'
import { notify } from '@app/components/feedback'
import { Form, FormActions, FormTextField } from '@app/components/formControls'
import { Button, Icon } from '@app/components/ui'
import { collectFieldErrorMessages } from '@app/utilities/formErrors'
import { useResetPassword } from '../../hooks/useAuthentication'
import type { NewPasswordFormValues } from '../../types/Authentication.types'
import { emptyNewPassword, toResetPasswordInput } from '../../utils/authenticationUtils'
import { AUTHENTICATION_FIELD_LIMITS, AUTHENTICATION_PASSWORD_HINT, newPasswordSchema } from '../../validators/Authentication.validator'

/** Step 4 of Forgot Password: the new password typed twice (`Authentication/ResetPassword`, which checks the code again). */
export function NewPasswordStep({ pageTitle, userName, code, onReset, onCancel }: { pageTitle: string; userName: string; code: string; onReset: (result: ApiResult<null>) => void; onCancel: () => void }) {
  //#region Hooks
  const reset = useResetPassword()
  //#endregion

  //#region States
  const [formError, setFormError] = useState<string>()
  //#endregion

  //#region Form
  const { control, handleSubmit, formState: { isSubmitting } } = useForm<NewPasswordFormValues>({ resolver: zodResolver(newPasswordSchema), defaultValues: emptyNewPassword() })
  //#endregion

  //#region Handlers
  const handleValid = async (values: NewPasswordFormValues) => {
    setFormError(undefined)
    try {
      const result = await reset.mutateAsync(toResetPasswordInput(userName, code, values))
      notify.result(pageTitle, result)
      onReset(result)
    } catch (e) {
      setFormError(errorMessage(e))
    }
  }

  const handleInvalid = (errors: FieldErrors<NewPasswordFormValues>) => {
    notify.error(pageTitle, collectFieldErrorMessages(errors))
  }

  const submit = handleSubmit(handleValid, handleInvalid)
  //#endregion

  //#region Render
  return (
    <Form id="formNewPassword" onSubmit={(e) => { void submit(e) }} error={formError} errorTitle={pageTitle}>
      <FormTextField control={control} id="txtNewPassword" name="newPassword" size="lg" label="New Password" type="password" placeholder="Enter new password" autoComplete="new-password" autoCapitalize="none" spellCheck={false} autoFocus startIcon={<Icon as={Lock} />} maxLength={AUTHENTICATION_FIELD_LIMITS.password} hint={AUTHENTICATION_PASSWORD_HINT} required />
      <FormTextField control={control} id="txtConfirmPassword" name="confirmPassword" size="lg" label="Confirm New Password" type="password" placeholder="Enter confirm new password" autoComplete="new-password" autoCapitalize="none" spellCheck={false} startIcon={<Icon as={Lock} />} maxLength={AUTHENTICATION_FIELD_LIMITS.password} required />
      <FormActions variant="inline">
        <Button id="btnSaveNewPassword" startIcon={<Icon as={Save} />} type="submit" variant="primary" loading={isSubmitting}>Save</Button>
        <Button id="btnCancelNewPassword" startIcon={<Icon as={X} />} variant="outline" onClick={onCancel}>Cancel</Button>
      </FormActions>
    </Form>
  )
  //#endregion
}
