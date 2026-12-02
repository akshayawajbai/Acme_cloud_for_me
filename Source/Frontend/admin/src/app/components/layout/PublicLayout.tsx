import { Suspense } from 'react'
import { Link, Outlet, useNavigation } from 'react-router-dom'
import { Moon, Sun } from '@app/components/icons/fontAwesome'
import { appConfig } from '@app/config/app.config'
import { useTheme } from '@app/stores/themeStore'
import { IconButton, PageSpinner } from '@app/components/ui'
import { AppFooter } from './AppFooter'
import { BrandLogo } from './BrandLogo'

/**
 * The shell of a public page that is not a sign-in form (the development Component Library of the SSO Login app): the brand and the theme switch in a
 * top bar, the page at full width under it and the footer. No sidebar and no session; the shared loader shows while the page chunk loads.
 */
export function PublicLayout() {
  const navigation = useNavigation()
  const { mode, toggle } = useTheme()
  return (
    <div className="flex min-h-dvh flex-col">
      <header className="sticky top-0 z-20 flex h-16 items-center justify-between gap-3 border-b border-line/60 bg-white px-4 shadow-[0_2px_12px_rgb(16_24_40/0.08)] sm:px-6 lg:px-8 dark:bg-surface print:hidden">
        <Link id="lnkPublicBrand" to="/" aria-label={appConfig.appName}>
          <BrandLogo />
        </Link>
        <IconButton id="ibtnToggleTheme" label={mode === 'dark' ? 'Switch To Light Mode' : 'Switch To Dark Mode'} icon={mode === 'dark' ? <Sun className="size-5" /> : <Moon className="size-5" />} onClick={toggle} />
      </header>
      <main id="main-content" tabIndex={-1} className="w-full min-w-0 flex-1 px-3 py-3 outline-none sm:px-4 print:p-0">
        {navigation.state === 'loading' ? <PageSpinner /> : (
          <Suspense fallback={<PageSpinner />}>
            <Outlet />
          </Suspense>
        )}
      </main>
      <AppFooter className="border-t border-line print:hidden" />
    </div>
  )
}
