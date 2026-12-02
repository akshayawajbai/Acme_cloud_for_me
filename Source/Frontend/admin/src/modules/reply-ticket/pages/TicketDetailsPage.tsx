import { useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { ArrowLeft, CircleCheck, Clock, Pencil, RefreshCw, Save, Send, Trash2, X } from '@app/components/icons/fontAwesome'
import { useForm, type FieldErrors } from 'react-hook-form'
import { Navigate, useLocation, useNavigate } from 'react-router-dom'
import { errorMessage } from '@app/api/unwrapEnvelope'
import { notify } from '@app/components/feedback'
import { Form, FormActions, FormGrid, FormSection, FormSpan, FormTextarea } from '@app/components/formControls'
import { Fact, Grid, PageHeader, Row, Show, Stack } from '@app/components/layout'
import { Alert, Badge, Button, ConfirmDialog, EmptyState, Icon, IconButton, PageSpinner, PrimaryCard, SecondaryCard } from '@app/components/ui'
import { useHasRight } from '@app/hooks/useFeatureAccess'
import { useSession } from '@app/stores/sessionStore'
import { collectFieldErrorMessages } from '@app/utilities/formErrors'
import { toPositiveInt } from '@app/utilities/valueConvert'
import { useDeleteTicket, useSaveReply, useTicket, useUpdateTicketStatus } from '../hooks/useTickets'
import type { TicketReply, TicketReplyFormValues } from '../types/Ticket.types'
import { canChangePost, detailsTicketId, priorityTone, statusTone, TICKET_MENU_CODE, TICKET_PATHS, TICKET_STATUS_ACTIONS } from '../utils/ticketUtils'
import { TICKET_FIELD_LIMITS, ticketReplySchema } from '../validators/Ticket.validator'
import { TicketEditModal } from './partials/TicketEditModal'

const PAGE_TITLE = 'Ticket Details'

/** The status buttons' icons. */
const STATUS_ICONS = { 2: CircleCheck, 3: RefreshCw, 4: Clock } as const

/**
 * One ticket and its thread (legacy `TroubleTicketingView.aspx` ticket card, `Ticket/GetTicketById`): the ticket, the status buttons (Complete,
 * In Progress, Clarification), the replies, the reply form, and the edit and delete of the user's own posts while the ticket is not completed
 * (D-07.3). Subjects and texts are shown as text. The ticket id travels in the router state (`/ticket-details`, rule F-22).
 */
export default function TicketDetailsPage() {
  //#region Hooks
  const navigate = useNavigate()
  const location = useLocation()
  const [ticketId] = useState(() => detailsTicketId(location.state))
  const userId = toPositiveInt(useSession((s) => s.user?.id))
  const ticket = useTicket(ticketId)
  const saveReply = useSaveReply()
  const updateStatus = useUpdateTicketStatus()
  const deleteTicket = useDeleteTicket()
  // The buttons the role may use (the API checks each right again).
  const canReply = useHasRight(TICKET_MENU_CODE, 'Reply')
  const canStatus = useHasRight(TICKET_MENU_CODE, 'Status')
  const canEdit = useHasRight(TICKET_MENU_CODE, 'Edit')
  const canDelete = useHasRight(TICKET_MENU_CODE, 'Delete')
  //#endregion

  //#region States
  const [editing, setEditing] = useState<TicketReply | null>(null)
  const [deleting, setDeleting] = useState<TicketReply | null>(null)
  const [replyError, setReplyError] = useState<string>()
  //#endregion

  //#region Form
  const replyForm = useForm<TicketReplyFormValues>({ resolver: zodResolver(ticketReplySchema), defaultValues: { description: '' } })
  //#endregion

  //#region Handlers
  const backToList = () => { void navigate(TICKET_PATHS.list) }

  const handleStatus = async (status: number) => {
    if (ticketId === undefined) return
    try {
      notify.result(PAGE_TITLE, await updateStatus.mutateAsync({ ticketId, status }))
    } catch (e) {
      notify.failure(PAGE_TITLE, e)
    }
  }

  const handleReply = async (values: TicketReplyFormValues) => {
    if (ticketId === undefined) return
    setReplyError(undefined)
    try {
      notify.result(PAGE_TITLE, await saveReply.mutateAsync({ ticketId, description: values.description }))
      replyForm.reset({ description: '' })
    } catch (e) {
      setReplyError(errorMessage(e))
    }
  }

  const handleDelete = async () => {
    if (!deleting) return
    try {
      notify.result(PAGE_TITLE, await deleteTicket.mutateAsync(deleting.ticketId))
      // Deleting the ticket itself leaves nothing to show.
      if (deleting.ticketId === ticketId) backToList()
    } catch (e) {
      notify.failure(PAGE_TITLE, e)
    } finally {
      setDeleting(null)
    }
  }

  const handleInvalid = (errors: FieldErrors<TicketReplyFormValues>) => {
    notify.error(PAGE_TITLE, collectFieldErrorMessages(errors))
  }

  const submitReply = replyForm.handleSubmit(handleReply, handleInvalid)
  //#endregion

  //#region Render
  if (ticketId === undefined) return <Navigate to={TICKET_PATHS.list} replace />
  if (ticket.isLoading) return <PageSpinner />
  const data = ticket.data
  const postActions = (post: TicketReply) => data && canChangePost(post, data, userId) && (canEdit || canDelete) ? (
    <Row gap={1}>
      <Show when={canEdit}>
        <IconButton id={`ibtnEditPost${post.ticketId}`} label="Edit" icon={<Icon as={Pencil} />} size="sm" onClick={() => { setEditing(post) }} />
      </Show>
      <Show when={canDelete}>
        <IconButton id={`ibtnDeletePost${post.ticketId}`} label="Delete" icon={<Icon as={Trash2} />} size="sm" tone="danger" onClick={() => { setDeleting(post) }} />
      </Show>
    </Row>
  ) : undefined

  return (
    <Stack gap={6}>
      <PageHeader title={PAGE_TITLE} actions={<Button id="btnBackToTickets" variant="outline" startIcon={<Icon as={ArrowLeft} />} onClick={backToList}>Back</Button>} />
      <Show when={ticket.error}>
        <Alert tone="danger" title={PAGE_TITLE}>{ticket.error ? errorMessage(ticket.error) : ''}</Alert>
      </Show>
      <Show when={data}>
        {data && (
          <>
            <PrimaryCard
              id="cardTicket"
              title={`Ticket ${data.ticketId}: ${data.subject ?? ''}`}
              actions={
                <Row gap={2}>
                  <Badge tone={priorityTone(data.priority)}>{data.priorityName}</Badge>
                  <Badge tone={statusTone(data.status)} dot>{data.statusName}</Badge>
                  {postActions(data)}
                </Row>
              }
              footer={canStatus ? (
                <FormActions variant="inline">
                  {TICKET_STATUS_ACTIONS.map((action) => (
                    <Button key={action.status} id={action.id} variant={action.status === data.status ? 'primary' : 'outline'} size="sm" startIcon={<Icon as={STATUS_ICONS[action.status]} />} disabled={action.status === data.status} loading={updateStatus.isPending && updateStatus.variables.status === action.status} onClick={() => { void handleStatus(action.status) }}>{action.label}</Button>
                  ))}
                </FormActions>
              ) : undefined}
            >
              <Stack gap={4}>
                <Grid cols={3}>
                  <Fact id="txtTicketHeadOffice" label="Head Office" value={data.headOfficeCode} />
                  <Fact id="txtTicketBranchOffice" label="Branch Office" value={data.branchOfficeCode} />
                  <Fact id="txtTicketPostedBy" label="Posted By" value={data.userName} />
                  <Fact id="txtTicketPostedOn" label="Posted On" value={data.postedOn} />
                </Grid>
                <Fact id="txtTicketDescription" label="Description" value={data.description} multiline />
              </Stack>
            </PrimaryCard>

            <PrimaryCard id="cardTicketReplies" title={`Replies (${data.replies.length})`}>
              <Stack gap={3}>
                <Show when={data.replies.length === 0}>
                  <EmptyState title="No Replies Yet" compact />
                </Show>
                {data.replies.map((reply) => (
                  <SecondaryCard key={reply.ticketId} id={`cardReply${reply.ticketId}`} title={reply.subject ?? ''} description={`${reply.userName ?? ''} · ${reply.postedOn ?? ''}`} actions={postActions(reply)}>
                    <Fact id={`txtReplyDescription${reply.ticketId}`} label="Reply" value={reply.description} multiline />
                  </SecondaryCard>
                ))}
              </Stack>
            </PrimaryCard>

            <Show when={canReply}>
              <Form id="formTicketReply" onSubmit={(e) => { void submitReply(e) }} error={replyError} errorTitle={PAGE_TITLE} dirty={replyForm.formState.isDirty} submitting={replyForm.formState.isSubmitting}>
                <FormSection id="sectionTicketReply" title="Reply" icon={<Icon as={Send} />}>
                  <FormGrid cols={1}>
                    <FormSpan>
                      <FormTextarea control={replyForm.control} id="txtaReplyDescription" name="description" label="Description" placeholder="Enter description" maxLength={TICKET_FIELD_LIMITS.description} rows={4} showCount required />
                    </FormSpan>
                  </FormGrid>
                </FormSection>
                <FormActions>
                  <Button id="btnSaveReply" type="submit" variant="primary" startIcon={<Icon as={Save} />} loading={replyForm.formState.isSubmitting}>Save</Button>
                  <Button id="btnCancelReply" variant="outline" startIcon={<Icon as={X} />} onClick={() => { replyForm.reset({ description: '' }) }}>Cancel</Button>
                </FormActions>
              </Form>
            </Show>
          </>
        )}
      </Show>

      {editing && <TicketEditModal post={editing} pageTitle={PAGE_TITLE} onClose={() => { setEditing(null) }} />}

      <ConfirmDialog id="dlgDeletePost" open={deleting !== null} tone="danger" title="Delete Post" message={`Delete "${deleting?.subject ?? ''}"? This cannot be undone.`} confirmLabel="Delete" loading={deleteTicket.isPending} onConfirm={() => { void handleDelete() }} onCancel={() => { setDeleting(null) }} />
    </Stack>
  )
  //#endregion
}
