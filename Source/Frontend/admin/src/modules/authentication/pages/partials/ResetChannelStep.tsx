import { useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { RotateCcw, Send } from '@app/components/icons/fontAwesome'
import { useForm, type FieldErrors } from 'react-hook-form'
import { errorMessage } from '@app/api/unwrapEnvelope'
import { notify } from '@app/components/feedback'
import { Form, FormActions, FormRadioGroup } from '@app/components/formControls'
import { Show } from '@app/components/layout'
import { Button, Icon } from '@app/components/ui'
import { collectFieldErrorMessages } from '@app/utilities/formErrors'
import { useSendResetCode } from '../../hooks/useAuthentication'
import type { ResetChannelFormValues, ResetChannelValues } from '../../types/Authentication.types'
import { emptyResetChannel, RESET_CHANNEL_OPTIONS } from '../../utils/authenticationUtils'
import { resetChannelSchema } from '../../validators/Authentication.validator'

/**
 * Step 2 of Forgot Password: SMS or Email (`Authentication/SendResetCode`). Once a code is sent, the button sends a new one (it replaces the earlier
 * code) until the code is verified; then the step is locked.
 */
export function ResetChannelStep({ pageTitle, userName, sent, locked, onSent }: { pageTitle: string; userName: string; sent: boolean; locked: boolean; onSent: () => void }) {
  //#region Hooks
  const sendCode = useSendResetCode()
  //#endregion

  //#region States
  const [formError, setFormError] = useState<string>()
  //#endregion

  //#region Form
  const { control, handleSubmit, formState: { isSubmitting } } = useForm<ResetChannelFormValues, unknown, ResetChannelValues>({ resolver: zodResolver(resetChannelSchema), defaultValues: emptyResetChannel() })
  //#endregion

  //#region Handlers
  const handleValid = async (values: ResetChannelValues) => {
    setFormError(undefined)
    try {
      notify.result(pageTitle, await sendCode.mutateAsync({ userName, channel: values.channel }))
      onSent()
    } catch (e) {
      setFormError(errorMessage(e))
    }
  }

  const handleInvalid = (errors: FieldErrors<ResetChannelFormValues>) => {
    notify.error(pageTitle, collectFieldErrorMessages(errors))
  }

  const submit = handleSubmit(handleValid, handleInvalid)
  //#endregion

  //#region Render
  return (
    <Form id="formResetChannel" onSubmit={(e) => { void submit(e) }} error={formError} errorTitle={pageTitle}>
      <FormRadioGroup control={control} id="rdoChannel" name="channel" legend="Receive The Confirmation Code By" options={RESET_CHANNEL_OPTIONS} inline disabled={locked} required />
      <Show when={!locked}>
        <FormActions variant="inline">
          <Button id="btnSendCode" startIcon={<Icon as={sent ? RotateCcw : Send} />} type="submit" variant={sent ? 'outline' : 'primary'} loading={isSubmitting}>{sent ? 'Send Code Again' : 'Send Code'}</Button>
        </FormActions>
      </Show>
    </Form>
  )
  //#endregion
}
