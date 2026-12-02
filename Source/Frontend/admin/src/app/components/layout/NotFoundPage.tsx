import { Link, useLocation } from 'react-router-dom'
import { Hammer } from '@app/components/icons/fontAwesome'
import { buttonClass } from '@app/components/ui'
import { usePageTitle } from '@app/hooks/usePageTitle'
import { useSession } from '@app/stores/sessionStore'

/**
 * The page of an address the app has no route for. When the address is the page of an entry of the menu the API sent with the session (a planned
 * page in `acme_menu` whose screen is not built yet), it says the page is under development, with the entry's title; otherwise "Page Not Found".
 * It reads the session menu only, so a page that is built later simply gets its route and this page is no longer reached.
 */
export function NotFoundPage() {
  const { pathname } = useLocation()
  const planned = useSession((state) => state.menu.find((entry) => entry.routePath === pathname))
  usePageTitle(planned ? planned.title : 'Page Not Found')

  if (planned) {
    return (
      <div className="flex min-h-[60dvh] flex-col items-center justify-center gap-3 px-4 text-center">
        <span className="grid size-16 place-items-center rounded-2xl bg-primary-50 text-primary-600 dark:bg-primary-900 dark:text-primary-200" aria-hidden><Hammer className="size-7" /></span>
        <h1 className="font-display text-2xl font-medium tracking-tight text-fg">{planned.title}</h1>
        <p className="text-sm font-semibold tracking-wide text-primary-600 uppercase dark:text-primary-300">Under Development</p>
        <p className="max-w-sm text-sm text-fg-muted">This page is planned and will be available in a coming release.</p>
        <Link id="lnkBackToHome" to="/" className={buttonClass('primary', 'md')}>Back To Home</Link>
      </div>
    )
  }

  return (
    <div className="flex min-h-[60dvh] flex-col items-center justify-center gap-3 px-4 text-center">
      <p className="text-6xl font-bold text-primary-600 dark:text-primary-300" aria-hidden>404</p>
      <h1 className="font-heading text-lg font-semibold text-fg">This Page Could Not Be Found</h1>
      <p className="max-w-sm text-sm text-fg-muted">The address may be mistyped, or the page may have moved.</p>
      <Link id="lnkBackToHome" to="/" className={buttonClass('primary', 'md')}>Back To Home</Link>
    </div>
  )
}
