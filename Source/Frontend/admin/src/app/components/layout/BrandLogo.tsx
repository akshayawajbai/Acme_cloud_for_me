import acmeLogo from '@assets/brand/acme-logo.png'
import { cn } from '@app/utilities/cn'

/** The A mark's height and the wordmark's size per logo size. */
const SIZE = {
  md: { icon: 'h-10', name: 'text-[1.375rem]' },
  lg: { icon: 'h-20', name: 'text-5xl' },
} as const

/**
 * The product logo, as the Acme ERP prototype draws it: the Acme "A" mark (`assets/brand/acme-logo.png`) followed by the rest of the wordmark,
 * "cme.erp", as live text, so the two read "Acme.erp" and the text follows the theme in light and dark. `iconOnly` shows the mark alone (a collapsed
 * sidebar).
 */
export function BrandLogo({ size = 'md', tagline = false, className, iconOnly = false }: { size?: keyof typeof SIZE; tagline?: boolean; className?: string; iconOnly?: boolean }) {
  return (
    <span className={cn('inline-flex flex-col', className)}>
      <span role="img" aria-label="Acme.erp" className="inline-flex items-end">
        <img src={acmeLogo} alt="" className={cn('w-auto shrink-0', SIZE[size].icon)} />
        {!iconOnly && <span className={cn('-ml-px pb-[0.05em] leading-none font-bold tracking-tight whitespace-nowrap text-primary-800 dark:text-primary-100', SIZE[size].name)} aria-hidden>cme.erp</span>}
      </span>
      {tagline && !iconOnly && <span className="mt-3 text-xs font-semibold tracking-[0.3em] whitespace-nowrap text-fg-muted uppercase">Admin <span className="text-primary-400">&bull;</span> Head Office <span className="text-primary-400">&bull;</span> Branch Office</span>}
    </span>
  )
}
