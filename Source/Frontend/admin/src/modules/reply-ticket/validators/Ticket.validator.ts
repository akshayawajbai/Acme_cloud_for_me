import { z } from 'zod'

/** The limits of the Administration API validators (columns of `trouble_ticket`); the API validator is authoritative. */
export const TICKET_FIELD_LIMITS = Object.freeze({
  subject: 250,
  description: 1000,
} as const)

/** The texts of the forms: the same texts as the Administration API validator. */
export const TICKET_MESSAGES = Object.freeze({
  subjectRequired: 'Subject Is Required.',
  subjectTooLong: 'Subject Must Be At Most 250 Characters.',
  descriptionRequired: 'Description Is Required.',
  descriptionTooLong: 'Description Must Be At Most 1000 Characters.',
} as const)

const description = z.string().trim().min(1, TICKET_MESSAGES.descriptionRequired).max(TICKET_FIELD_LIMITS.description, TICKET_MESSAGES.descriptionTooLong)

/** The reply form (`Ticket/SaveReply`). */
export const ticketReplySchema = z.object({ description })

/** The edit form of one's own post (`Ticket/UpdateTicket`). */
export const ticketEditSchema = z.object({
  subject: z.string().trim().min(1, TICKET_MESSAGES.subjectRequired).max(TICKET_FIELD_LIMITS.subject, TICKET_MESSAGES.subjectTooLong),
  description,
})
