import { useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { ArrowRight, UserRound } from '@app/components/icons/fontAwesome'
import { useForm, type FieldErrors } from 'react-hook-form'
import { errorMessage } from '@app/api/unwrapEnvelope'
import { notify } from '@app/components/feedback'
import { Form, FormActions, FormTextField } from '@app/components/formControls'
import { Show } from '@app/components/layout'
import { Button, Icon } from '@app/components/ui'
import { collectFieldErrorMessages } from '@app/utilities/formErrors'
import { useForgotPassword } from '../../hooks/useAuthentication'
import type { UserNameFormValues } from '../../types/Authentication.types'
import { emptyUserName } from '../../utils/authenticationUtils'
import { AUTHENTICATION_FIELD_LIMITS, userNameSchema } from '../../validators/Authentication.validator'

/** Step 1 of Forgot Password: the user name (`Authentication/ForgotPassword`). Once accepted, the box is locked (legacy). */
export function UserNameStep({ pageTitle, locked, onAccepted }: { pageTitle: string; locked: boolean; onAccepted: (userName: string) => void }) {
  //#region Hooks
  const forgot = useForgotPassword()
  //#endregion

  //#region States
  const [formError, setFormError] = useState<string>()
  //#endregion

  //#region Form
  const { control, handleSubmit, formState: { isSubmitting } } = useForm<UserNameFormValues>({ resolver: zodResolver(userNameSchema), defaultValues: emptyUserName() })
  //#endregion

  //#region Handlers
  const handleValid = async (values: UserNameFormValues) => {
    setFormError(undefined)
    try {
      notify.result(pageTitle, await forgot.mutateAsync({ userName: values.userName }))
      onAccepted(values.userName)
    } catch (e) {
      setFormError(errorMessage(e))
    }
  }

  const handleInvalid = (errors: FieldErrors<UserNameFormValues>) => {
    notify.error(pageTitle, collectFieldErrorMessages(errors))
  }

  const submit = handleSubmit(handleValid, handleInvalid)
  //#endregion

  //#region Render
  return (
    <Form id="formForgotUserName" onSubmit={(e) => { void submit(e) }} error={formError} errorTitle={pageTitle}>
      <FormTextField control={control} id="txtUserName" name="userName" size="lg" label="User Name" placeholder="Enter user name" autoComplete="username" autoCapitalize="none" spellCheck={false} autoFocus startIcon={<Icon as={UserRound} />} maxLength={AUTHENTICATION_FIELD_LIMITS.userName} disabled={locked} required />
      <Show when={!locked}>
        <FormActions variant="inline">
          <Button id="btnNextUserName" startIcon={<Icon as={ArrowRight} />} type="submit" variant="primary" loading={isSubmitting}>Next</Button>
        </FormActions>
      </Show>
    </Form>
  )
  //#endregion
}
