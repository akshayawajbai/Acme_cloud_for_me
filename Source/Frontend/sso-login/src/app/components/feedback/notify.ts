import { createElement } from 'react'
import { toast } from 'sonner'
import { errorMessage, type ApiResult } from '@app/api/unwrapEnvelope'
import { ApiError } from '@app/config/httpClient'
import { focusFirstInvalidField } from '@app/utilities/formFocus'
import { ToastCard, type ToastType } from './ToastCard'

export type { ToastType }

/** The toast type of a status code: 2xx success, 4xx warning, 5xx and no answer (status 0) error, anything else info. */
export const toastTypeOf = (status: number): ToastType => {
  if (status >= 200 && status < 300) return 'success'
  if (status >= 400 && status < 500) return 'warning'
  if (status >= 500 || status === 0) return 'error'
  return 'info'
}

/** How long each type stays, in milliseconds: a problem stays longer than a confirmation. */
const DURATION: Record<ToastType, number> = { success: 4000, info: 4000, warning: 6000, error: 8000 }

/** One message, or the list of messages of a refused submit (each is shown on its own line). */
type Messages = string | readonly string[]

const show = (type: ToastType, title: string, message: Messages, toastId?: string) => {
  const messages = typeof message === 'string' ? [message] : message
  const duration = DURATION[type]
  toast.custom((id) => createElement(ToastCard, { id, type, title, messages, duration }), { duration, id: toastId })
}

/** The id of the one toast a refused submit may leave (a second refused submit replaces it). */
const INVALID_SUBMIT_TOAST = 'invalid-submit'

/**
 * A refused submit (client-side validation, Save or Update with fields missing or wrong): a toast titled with the page lists every field
 * message, one per line ("First Name Is Required.", "Email Is Required."), so the person sees at once what is left to fill (owner decision
 * 2026-11-27), and the page scrolls to the first invalid field and focuses it; each field also keeps its own message under it. One toast at a
 * time, under a fixed id: a second refused submit replaces it.
 */
const invalidSubmit = (title: string, messages: readonly string[]) => {
  toast.dismiss(INVALID_SUBMIT_TOAST)
  window.setTimeout(() => {
    focusFirstInvalidField()
    if (messages.length > 0) show('error', title, messages, INVALID_SUBMIT_TOAST)
  }, 60)
}

/**
 * The one way to show a toast, so every message looks and times the same. A toast is the **page title** and the **API's message,
 * unchanged** (rule F-11): the UI writes no message text. `result` and `failure` pick the type from the status code. The card runs a
 * timeline down its bottom edge for the life of the toast.
 */
export const notify = {
  success: (title: string, message: Messages) => { show('success', title, message) },
  /**
   * One message is an error toast. A **list** is the refused submit of a form (`collectFieldErrorMessages`, rule F-21): one toast lists every
   * field message, and the page scrolls to and focuses the first invalid field (API outcomes use `result` and `failure`, always a toast).
   */
  error: (title: string, message: Messages) => { if (typeof message === 'string') show('error', title, message); else invalidSubmit(title, message) },
  info: (title: string, message: Messages) => { show('info', title, message) },
  warning: (title: string, message: Messages) => { show('warning', title, message) },
  /** A successful call: the API's `statusMessage`, typed by its `statusCode`. */
  result: (title: string, result: Pick<ApiResult<unknown>, 'statusCode' | 'statusMessage'>) => { show(toastTypeOf(result.statusCode), title, result.statusMessage) },
  /** A failed call: the API's message (or the transport error text), typed by the HTTP status. */
  failure: (title: string, error: unknown) => { show(error instanceof ApiError ? toastTypeOf(error.status) : 'error', title, errorMessage(error)) },
}
