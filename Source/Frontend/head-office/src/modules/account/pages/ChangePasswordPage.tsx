import { useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { KeyRound, Lock, Save, X } from '@app/components/icons/fontAwesome'
import { useForm, type FieldErrors } from 'react-hook-form'
import { useNavigate } from 'react-router-dom'
import { errorMessage } from '@app/api/unwrapEnvelope'
import { notify } from '@app/components/feedback'
import { Form, FormActions, FormGrid, FormRequiredNote, FormSection, FormTextField } from '@app/components/formControls'
import { PageHeader, Stack } from '@app/components/layout'
import { Button, Icon } from '@app/components/ui'
import { useSession } from '@app/stores/sessionStore'
import { collectFieldErrorMessages } from '@app/utilities/formErrors'
import { useChangePassword } from '../hooks/useAccount'
import type { ChangePasswordFormValues } from '../types/Account.types'
import { emptyChangePassword, toChangePasswordInput } from '../utils/accountUtils'
import { ACCOUNT_FIELD_LIMITS, ACCOUNT_PASSWORD_HINT, changePasswordSchema } from '../validators/Account.validator'

const PAGE_TITLE = 'Change Password'

/**
 * Change Password of the signed-in user (`Authentication/ChangePassword`, legacy `ChangePassword.aspx`). A user whose password must be changed
 * (`mustChangePassword`) is sent here by `RequireAuth` from every other page; after a successful change the session is cleared of that flag and
 * the dashboard opens.
 */
export default function ChangePasswordPage() {
  //#region Hooks
  const navigate = useNavigate()
  const changePassword = useChangePassword()
  const passwordChanged = useSession((s) => s.passwordChanged)
  //#endregion

  //#region States
  const [formError, setFormError] = useState<string>()
  //#endregion

  //#region Form
  const { control, handleSubmit, reset, formState: { isDirty, isSubmitting } } = useForm<ChangePasswordFormValues>({ resolver: zodResolver(changePasswordSchema), defaultValues: emptyChangePassword() })
  //#endregion

  //#region Handlers
  const handleValid = async (values: ChangePasswordFormValues) => {
    setFormError(undefined)
    try {
      notify.result(PAGE_TITLE, await changePassword.mutateAsync(toChangePasswordInput(values)))
      reset(emptyChangePassword())
      passwordChanged()
      void navigate('/', { replace: true })
    } catch (e) {
      setFormError(errorMessage(e))
    }
  }

  const handleInvalid = (errors: FieldErrors<ChangePasswordFormValues>) => {
    notify.error(PAGE_TITLE, collectFieldErrorMessages(errors))
  }

  const submit = handleSubmit(handleValid, handleInvalid)
  //#endregion

  //#region Render
  return (
    <Stack gap={6}>
      <PageHeader title={PAGE_TITLE} />
      <Form id="formChangePassword" onSubmit={(e) => { void submit(e) }} error={formError} errorTitle={PAGE_TITLE} dirty={isDirty} submitting={isSubmitting}>
        <FormRequiredNote id="txtRequiredNote" />
        <FormSection id="sectionPassword" title="Password" icon={<Icon as={KeyRound} />}>
          <FormGrid cols={3}>
            <FormTextField control={control} id="txtCurrentPassword" name="currentPassword" label="Current Password" type="password" placeholder="Enter current password" autoComplete="current-password" autoCapitalize="none" spellCheck={false} autoFocus startIcon={<Icon as={Lock} />} maxLength={ACCOUNT_FIELD_LIMITS.password} required />
            <FormTextField control={control} id="txtNewPassword" name="newPassword" label="New Password" type="password" placeholder="Enter new password" autoComplete="new-password" autoCapitalize="none" spellCheck={false} startIcon={<Icon as={Lock} />} maxLength={ACCOUNT_FIELD_LIMITS.password} hint={ACCOUNT_PASSWORD_HINT} required />
            <FormTextField control={control} id="txtConfirmPassword" name="confirmPassword" label="Confirm New Password" type="password" placeholder="Enter confirm new password" autoComplete="new-password" autoCapitalize="none" spellCheck={false} startIcon={<Icon as={Lock} />} maxLength={ACCOUNT_FIELD_LIMITS.password} required />
          </FormGrid>
        </FormSection>
        <FormActions>
          <Button id="btnSaveChangePassword" type="submit" variant="primary" startIcon={<Icon as={Save} />} loading={isSubmitting}>Save</Button>
          <Button id="btnCancelChangePassword" variant="outline" startIcon={<Icon as={X} />} onClick={() => { reset(emptyChangePassword()) }}>Cancel</Button>
        </FormActions>
      </Form>
    </Stack>
  )
  //#endregion
}
