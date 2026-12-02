import { Check, Info } from '@app/components/icons/fontAwesome'
import { createContext, useCallback, useId, useMemo, useState, type ReactNode } from 'react'
import { Tooltip } from '@app/components/ui/Tooltip'
import { claimTitleSlot } from '../layout/pageHeaderSlot'
import type { SectionProgress } from './Form'
import { SectionProgressContext, type ReportRequired } from './FormProgress'
import { defaultSectionIcon } from './sectionIcon'

/** True inside the footer of a `FormPanel`: the action bar (`FormActions`) then draws only its row, the footer band is the panel's. */
export const FormPanelFooterContext = createContext(false)

export interface FormPanelProps {
  children: ReactNode
  /** The action bar of the form (`FormActions`): drawn as the panel's footer, inside the card. */
  footer?: ReactNode
}

/**
 * One card for a whole form page, as the reference project's forms: the page title is its header band (`PageHeader` draws into the empty slot at
 * the top, with the page's actions on the right), the sections follow one another inside the one white surface (each under its own tinted rule),
 * and the Cancel / Save bar is its footer band, kept in view at the bottom of the window while a long form scrolls. `overflow-clip` (not
 * `overflow-hidden`) rounds the corners without making the card a scroll container, so the sticky footer still follows the window.
 */
export function FormPanel({ children, footer }: FormPanelProps) {
  return (
    <div className="overflow-clip rounded-xl border border-line bg-surface shadow-card dark:bg-surface-raised">
      <div ref={claimTitleSlot} className="border-b border-line empty:hidden" />
      {children}
      {footer && (
        <div className="sticky bottom-0 z-20 border-t border-line bg-surface-muted/90 shadow-[0_-4px_16px_rgb(var(--shadow-color)/0.05)] backdrop-blur-md print:hidden dark:bg-surface/95">
          <FormPanelFooterContext.Provider value>{footer}</FormPanelFooterContext.Provider>
        </div>
      )}
    </div>
  )
}

export interface FormPanelSectionProps {
  /** Id of the section (`sectionBasicInformation`). */
  id?: string
  title: string
  /** What the section is for, shown as an info icon with a tooltip. */
  description?: string
  icon?: ReactNode
  /** The required fields filled so far: quiet text at the end of the header ("1 Of 3 Required"), a green tick once all are filled. */
  progress?: SectionProgress
  children: ReactNode
}

/** A titled group of fields inside a `FormPanel` (the header counts its required fields by itself: "1 Of 3 Required", a tick when all are filled): a small outline icon, a serif title in the brand colour, an optional info tooltip and the required count, over a thin rule, then the fields. */
export function FormPanelSection({ id, title, description, icon, progress: given, children }: FormPanelSectionProps) {
  const headingId = useId()
  // The required fields inside report whether they hold a value; the header counts them unless the page passes its own `progress`.
  const [filled, setFilled] = useState<Record<string, boolean>>({})
  const report = useCallback<ReportRequired>((key, value) => {
    setFilled((previous) => {
      if (value === undefined) {
        if (!(key in previous)) return previous
        const next = { ...previous }
        delete next[key]
        return next
      }
      return previous[key] === value ? previous : { ...previous, [key]: value }
    })
  }, [])
  const counted = useMemo<SectionProgress>(() => { const values = Object.values(filled); return { done: values.filter(Boolean).length, total: values.length } }, [filled])
  const progress = given ?? counted
  const hasProgress = progress !== undefined && progress.total > 0
  const complete = hasProgress && progress.done >= progress.total
  return (
    <section id={id} role="group" aria-labelledby={headingId} className="min-w-0 px-4 pt-4 pb-3 sm:px-5">
      <div className="mb-4 flex items-center gap-2.5 border-b border-primary-100 pb-2.5 dark:border-primary-900/70">
        <span className="flex text-primary-600 dark:text-primary-300 [&>svg]:size-5" aria-hidden>{icon ?? defaultSectionIcon(title)}</span>
        <h2 id={headingId} className="font-display text-lg leading-7 font-medium tracking-tight text-primary-800 dark:text-primary-200">{title}</h2>
        {description && (
          <Tooltip content={description} side="bottom">
            <button type="button" aria-label={`About ${title}`} className="flex size-6 items-center justify-center rounded-full text-fg-subtle transition hover:bg-primary-50 hover:text-primary-700 focus-visible:ring-2 focus-visible:ring-primary-500 focus-visible:outline-none dark:hover:bg-primary-950 dark:hover:text-primary-300">
              <Info className="size-4" aria-hidden />
            </button>
          </Tooltip>
        )}
        <span className="flex-1" />
        {hasProgress && (
          <span role="status" aria-live="polite" className={complete ? 'inline-flex items-center gap-1 text-sm font-medium text-success-700 dark:text-success-400' : 'text-sm text-fg-muted'}>
            {complete ? <><Check className="size-4" aria-hidden />Complete</> : `${String(progress.done)} Of ${String(progress.total)} Required`}
          </span>
        )}
      </div>
      <SectionProgressContext.Provider value={report}><div className="flex min-w-0 flex-col gap-4">{children}</div></SectionProgressContext.Provider>
    </section>
  )
}
