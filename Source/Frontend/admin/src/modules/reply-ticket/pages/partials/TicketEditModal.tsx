import { useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { Save, X } from '@app/components/icons/fontAwesome'
import { useForm, type FieldErrors } from 'react-hook-form'
import { errorMessage } from '@app/api/unwrapEnvelope'
import { notify } from '@app/components/feedback'
import { Form, FormGrid, FormSpan, FormTextarea, FormTextField } from '@app/components/formControls'
import { Button, Icon, Modal } from '@app/components/ui'
import { collectFieldErrorMessages } from '@app/utilities/formErrors'
import { useUpdateTicket } from '../../hooks/useTickets'
import type { TicketEditFormValues, TicketReply } from '../../types/Ticket.types'
import { TICKET_FIELD_LIMITS, ticketEditSchema } from '../../validators/Ticket.validator'

/**
 * Edit one's own ticket or reply (`Ticket/UpdateTicket`; legacy edit popup of `TroubleTicketingView.aspx`). Mounted while open, so each opening
 * starts from the post's stored subject and text. The toast is titled with the page that opened it.
 */
export function TicketEditModal({ post, pageTitle, onClose }: { post: TicketReply; pageTitle: string; onClose: () => void }) {
  //#region Hooks
  const updateTicket = useUpdateTicket()
  //#endregion

  //#region States
  const [formError, setFormError] = useState<string>()
  //#endregion

  //#region Form
  const { control, handleSubmit, formState: { isDirty, isSubmitting } } = useForm<TicketEditFormValues>({ resolver: zodResolver(ticketEditSchema), defaultValues: { subject: post.subject ?? '', description: post.description ?? '' } })
  //#endregion

  //#region Handlers
  const handleValid = async (values: TicketEditFormValues) => {
    setFormError(undefined)
    try {
      notify.result(pageTitle, await updateTicket.mutateAsync({ ticketId: post.ticketId, subject: values.subject, description: values.description }))
      onClose()
    } catch (e) {
      setFormError(errorMessage(e))
    }
  }

  const handleInvalid = (errors: FieldErrors<TicketEditFormValues>) => {
    notify.error(pageTitle, collectFieldErrorMessages(errors))
  }

  const submit = handleSubmit(handleValid, handleInvalid)
  //#endregion

  //#region Render
  return (
    <Modal
      id="dlgEditPost"
      open
      size="lg"
      title="Edit Post"
      onClose={onClose}
      footer={
        <>
          <Button id="btnSaveEditPost" type="submit" form="formEditPost" variant="primary" startIcon={<Icon as={Save} />} loading={isSubmitting}>Save</Button>
          <Button id="btnCancelEditPost" variant="outline" startIcon={<Icon as={X} />} onClick={onClose}>Cancel</Button>
        </>
      }
    >
      <Form id="formEditPost" onSubmit={(e) => { void submit(e) }} error={formError} errorTitle={pageTitle} dirty={isDirty} submitting={isSubmitting}>
        <FormGrid cols={1}>
          <FormTextField control={control} id="txtEditSubject" name="subject" label="Subject" placeholder="Enter subject" maxLength={TICKET_FIELD_LIMITS.subject} autoFocus required />
          <FormSpan>
            <FormTextarea control={control} id="txtaEditDescription" name="description" label="Description" placeholder="Enter description" maxLength={TICKET_FIELD_LIMITS.description} rows={5} showCount required />
          </FormSpan>
        </FormGrid>
      </Form>
    </Modal>
  )
  //#endregion
}
