import { Link } from 'react-router-dom'
import { Ban } from '@app/components/icons/fontAwesome'
import { buttonClass } from '@app/components/ui'
import { usePageTitle } from '@app/hooks/usePageTitle'

/**
 * The page shown instead of a page whose right the signed-in role does not hold (the route's `routeAccess` handle, ADR-016): the role's rights
 * on the User Rights page decide what it may open. The menu already hides such pages; this covers an address typed or bookmarked.
 */
export function AccessDeniedPage() {
  usePageTitle('Access Denied')
  return (
    <div className="flex min-h-[60dvh] flex-col items-center justify-center gap-3 px-4 text-center">
      <span className="grid size-16 place-items-center rounded-2xl bg-danger-50 text-danger-600 dark:bg-danger-950 dark:text-danger-300" aria-hidden><Ban className="size-7" /></span>
      <h1 className="font-display text-2xl font-medium tracking-tight text-fg">Access Denied</h1>
      <p className="max-w-sm text-sm text-fg-muted">Your role does not have the right to open this page. Ask your administrator if you need it.</p>
      <Link id="lnkAccessDeniedHome" to="/" className={buttonClass('primary', 'md')}>Back To Home</Link>
    </div>
  )
}
