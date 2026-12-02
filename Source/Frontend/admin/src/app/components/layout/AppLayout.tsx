import { Fragment, Suspense, useCallback, useEffect, useMemo, useRef, useState, type ReactNode } from 'react'
import { createPortal } from 'react-dom'
import { Link, Outlet, useLocation, useMatches, useNavigate, useNavigation } from 'react-router-dom'
import { Bell, ChevronDown, KeyRound, LogOut, Menu, Moon, PanelLeftClose, PanelLeftOpen, Repeat, Sun, UserRound, X } from '@app/components/icons/fontAwesome'
import { appConfig } from '@app/config/app.config'
import { isDevBuild } from '@app/config/env'
import { useAccessRefresh } from '@app/hooks/useAccessRefresh'
import { useAccountPhoto } from '@app/hooks/useAccountPhoto'
import { useDialogFocus } from '@app/hooks/useDialogFocus'
import { useDisclosure } from '@app/hooks/useDisclosure'
import { hasRight } from '@app/hooks/useFeatureAccess'
import { authService } from '@app/services/authService'
import { useSession } from '@app/stores/sessionStore'
import { useTheme } from '@app/stores/themeStore'
import { ssoSignInUrl } from '@app/config/sso'
import { cn } from '@app/utilities/cn'
import { toPascalCase } from '@app/utilities/valueConvert'
import { Avatar, IconButton, MenuDropdown, PageSpinner, Tooltip, type MenuItemDef } from '@app/components/ui'
import { notify } from '@app/components/feedback'
import { isRouteAccessHandle } from '@app/routes/routeAccess'
import { AccessDeniedPage } from './AccessDeniedPage'
import { AppFooter } from './AppFooter'
import { BrandLogo } from './BrandLogo'
import { NAV_ACTIVE_FOR, NAV_ITEMS } from './nav'
import { findActiveNavPath } from './navActive'
import { navIcon } from './navIcons'
import { buildNav, buildSections, isHeaderNav, isTopNav, type NavGroupNode, type NavLinkNode, type NavNode } from './navTree'
import { TopNavBar } from './TopNavBar'

const linkClass = ({ isActive }: { isActive: boolean }) =>
  cn(
    'relative flex items-center gap-3 rounded-lg px-3 py-1.5 text-sm font-semibold transition-colors duration-150',
    isActive
      ? 'bg-primary-100/80 font-semibold text-primary-700 before:absolute before:inset-y-2 before:left-0 before:w-[3px] before:rounded-full before:bg-primary-600 dark:bg-primary-950 dark:text-primary-200 dark:before:bg-primary-300'
      : 'text-fg-muted hover:bg-line-strong/25 hover:text-fg dark:hover:bg-surface-muted',
  )

function Brand({ place, iconOnly }: { place: string; iconOnly?: boolean }) {
  return (
    <Link id={`lnk${place}Brand`} to="/" aria-label={appConfig.appName}>
      <BrandLogo iconOnly={iconOnly} />
    </Link>
  )
}

/** The id of a sidebar link: `lnk`, the sidebar it is in (`Side` or `Mobile`), `Nav` and the path (`lnkSideNavUsers`; the dashboard is `Home`). */
const navLinkId = (place: string, to: string) => `lnk${place}Nav${toPascalCase(to) || 'Home'}`

function SideLink({ place, node, nested, activePath, onNavigate }: { place: string; node: NavLinkNode; nested?: boolean; activePath?: string; onNavigate?: () => void }) {
  const Icon = navIcon(node.icon)
  const isActive = node.to === activePath
  return (
    <Link id={navLinkId(place, node.to)} to={node.to} onClick={onNavigate} aria-current={isActive ? 'page' : undefined} className={cn(linkClass({ isActive }), nested && 'py-1 pl-3 font-normal')}>
      {!nested && <Icon className="size-5" aria-hidden />}
      {node.label}
    </Link>
  )
}

function SideGroup({ place, node, activePath, onNavigate }: { place: string; node: NavGroupNode; activePath?: string; onNavigate?: () => void }) {
  const active = node.children.some((child) => child.to === activePath)
  const [open, setOpen] = useState(active)
  useEffect(() => {
    if (active) setOpen(true)
  }, [active])
  const Icon = navIcon(node.icon)
  return (
    <div>
      <button
        id={`btn${place}NavGroup${toPascalCase(node.key)}`}
        type="button"
        aria-expanded={open}
        onClick={() => { setOpen((value) => !value) }}
        className={cn('flex w-full items-center gap-3 rounded-lg px-3 py-1.5 text-sm font-semibold transition-colors hover:bg-primary-100/50 dark:hover:bg-surface-muted hover:text-fg', active ? 'text-fg' : 'text-fg-muted')}
      >
        <Icon className="size-5" aria-hidden />
        <span className="flex-1 text-left">{node.label}</span>
        <ChevronDown className={cn('size-4 transition-transform', open && 'rotate-180')} aria-hidden />
      </button>
      {open && (
        <div className="mt-0.5 ml-[1.375rem] flex flex-col gap-0.5 border-l border-line pl-2">
          {node.children.map((child, index) => (
            <Fragment key={child.key}>
              {child.trail && child.trail !== node.children[index - 1]?.trail && <p className="mt-1.5 px-3 text-xs font-semibold text-fg-muted">{child.trail}</p>}
              <SideLink place={place} node={child} nested activePath={activePath} onNavigate={onNavigate} />
            </Fragment>
          ))}
        </div>
      )}
    </div>
  )
}

/** The development-only Component Library entry (a section of its own) added to a menu from the API in a development build. */
const DEV_NAV_NODES: NavNode[] = [
  { type: 'header', key: 'section-Developer', label: 'Developer' },
  { type: 'link', key: '/components', label: 'Component Library', to: '/components', icon: 'Layers', trail: '' },
]

/**
 * The menu the API sent with the session (grouped, with section headers); the app's static menu when it sent none, without the entries whose right
 * the session does not hold (`NavItem.right`, `hasRight`).
 */
export function useNavNodes() {
  const menu = useSession((state) => state.menu)
  const allRights = useSession((state) => state.allRights)
  const rights = useSession((state) => state.rights)
  const nodes = useMemo<NavNode[]>(() => {
    // The menu of the database; a development build still adds the Component Library (frontend-standards F-5), which is never a database row.
    if (menu.length > 0) return isDevBuild ? [...buildNav(menu), ...DEV_NAV_NODES] : buildNav(menu)
    const items = NAV_ITEMS.filter((item) => !item.right || hasRight({ allRights, rights }, item.right))
    return items.flatMap(({ label, to, section }, index): NavNode[] => [
      ...(section && section !== items[index - 1]?.section ? [{ type: 'header' as const, key: `section-${section}`, label: section }] : []),
      { type: 'link', key: to, label, to, icon: null, trail: '' },
    ])
  }, [menu, allRights, rights])
  return { menu, nodes }
}

/** The routes of every link of the menu (the children of its groups included). */
const linkPaths = (nodes: NavNode[]) => nodes.flatMap((node) => (node.type === 'link' ? [node.to] : node.type === 'group' ? node.children.map((child) => child.to) : []))

/** The one menu link that is highlighted for the current page (its own page, a registered `NAV_ACTIVE_FOR` page or an add / edit page of the same feature). */
export function useActivePath(nodes: NavNode[]) {
  const { pathname } = useLocation()
  return useMemo(() => findActiveNavPath(pathname, linkPaths(nodes), NAV_ACTIVE_FOR), [pathname, nodes])
}

/**
 * True when the session holds the right the shown page asks for: the deepest matched route with a `routeAccess` handle names it (View for a page,
 * Add or Edit for a form). A page without a handle (Profile, Change Password, the Component Library) is open to every signed-in user.
 */
function useRouteAllowed(): boolean {
  const matches = useMatches()
  const allRights = useSession((state) => state.allRights)
  const rights = useSession((state) => state.rights)
  const needed = [...matches].reverse().map((match) => match.handle).find(isRouteAccessHandle)
  return !needed || hasRight({ allRights, rights }, needed.access)
}

/** The outlined 38px square of the header's icon buttons (bell, theme), as the prototype's header buttons. */
const HEADER_ICON_BUTTON_CLASS = 'relative inline-grid size-[38px] place-items-center rounded-[10px] border border-line bg-white text-primary-600 transition-colors hover:border-primary-200 hover:bg-primary-50 focus-visible:ring-2 focus-visible:ring-primary-500/50 focus-visible:outline-none aria-expanded:bg-primary-50 dark:bg-surface-raised dark:text-primary-200 dark:hover:bg-primary-900/40'

/** The icons of the static menu, by route (a menu from the API names its icons itself). */
const STATIC_ICONS = new Map(NAV_ITEMS.map(({ to, icon }) => [to, icon]))

/** The menu as the horizontal bar (large screens): inside the header row (`navLayout` 'header') or in a strip under it ('top'), grouped by its sections (`TopNavBar`). */
function TopNav({ inHeader }: { inHeader: boolean }) {
  const { menu, nodes } = useNavNodes()
  const activePath = useActivePath(nodes)
  const sections = useMemo(() => buildSections(nodes), [nodes])
  const fromApi = menu.length > 0
  const iconFor = useCallback((link: NavLinkNode) => (fromApi ? undefined : STATIC_ICONS.get(link.to)) ?? navIcon(link.icon), [fromApi])
  return <TopNavBar sections={sections} activePath={activePath} iconFor={iconFor} variant={inHeader ? 'header' : 'bar'} />
}

/** The menu as a vertical list (the sidebar of a large screen, and the slide-over menu of a phone). */
function SideNav({ place, onNavigate, collapsed = false, onExpand }: { place: string; onNavigate?: () => void; collapsed?: boolean; onExpand?: () => void }) {
  const { menu, nodes } = useNavNodes()
  const staticIcons = new Map(NAV_ITEMS.map(({ to, icon }) => [to, icon]))
  const activePath = useActivePath(nodes)
  return (
    <nav aria-label="Main" className={cn('flex min-h-0 flex-1 flex-col gap-0.5 overflow-y-auto p-3', collapsed && 'items-center')}>
      {nodes.map((node) => {
        if (collapsed) {
          if (node.type === 'header') return <hr key={node.key} className="my-2 w-6 border-line" />
          if (node.type === 'group') {
            const GroupIcon = navIcon(node.icon)
            return (
              <Tooltip key={node.key} content={node.label} side="right">
                <button id={`btn${place}NavGroup${toPascalCase(node.key)}`} type="button" aria-label={node.label} onClick={onExpand} className="flex size-10 items-center justify-center rounded-lg text-fg-muted transition-colors hover:bg-surface-muted hover:text-fg">
                  <GroupIcon className="size-5" aria-hidden />
                </button>
              </Tooltip>
            )
          }
          const LinkIcon = staticIcons.get(node.to) ?? navIcon(node.icon)
          return (
            <Tooltip key={node.key} content={node.label} side="right">
              <Link id={navLinkId(place, node.to)} to={node.to} aria-label={node.label} aria-current={node.to === activePath ? 'page' : undefined} className={cn(linkClass({ isActive: node.to === activePath }), 'size-10 justify-center px-0')}>
                <LinkIcon className="size-5" aria-hidden />
              </Link>
            </Tooltip>
          )
        }
        if (node.type === 'header') return <p key={node.key} className={cn('px-3 pb-1.5 text-xs font-medium uppercase tracking-wider text-fg-muted', nodes.indexOf(node) === 0 ? 'pt-1' : 'pt-5')}>{node.label}</p>
        if (node.type === 'group') return <SideGroup key={node.key} place={place} node={node} activePath={activePath} onNavigate={onNavigate} />
        const StaticIcon = staticIcons.get(node.to)
        if (menu.length === 0 && StaticIcon) {
          return (
            <Link key={node.key} id={navLinkId(place, node.to)} to={node.to} onClick={onNavigate} aria-current={node.to === activePath ? 'page' : undefined} className={linkClass({ isActive: node.to === activePath })}>
              <StaticIcon className="size-5" aria-hidden />
              {node.label}
            </Link>
          )
        }
        return <SideLink key={node.key} place={place} node={node} activePath={activePath} onNavigate={onNavigate} />
      })}
    </nav>
  )
}

export interface AppLayoutProps {
  /** Controls shown in the top bar before the theme switch (for example, notifications). */
  headerActions?: ReactNode
}

const COLLAPSE_KEY = 'acme.sidebarCollapsed'

/** The remembered sidebar state of this browser; expanded when storage is unavailable. */
function readCollapsed(): boolean {
  try {
    return window.localStorage.getItem(COLLAPSE_KEY) === '1'
  } catch {
    return false
  }
}

/** Remembers the sidebar state; a browser without storage simply forgets it. */
function writeCollapsed(value: boolean): void {
  try {
    window.localStorage.setItem(COLLAPSE_KEY, value ? '1' : '0')
  } catch {
    // storage unavailable: the state lasts for this visit only
  }
}

/** App shell with configurable navigation, app-specific header controls, theme, role switch and user menu. */
export function AppLayout({ headerActions }: AppLayoutProps) {
  // The menu and rights stay current while the user works (a change on User Rights applies without a new sign-in), and a page whose right the
  // role does not hold (its route's `routeAccess` handle) shows Access Denied instead of loading.
  useAccessRefresh()
  const pageAllowed = useRouteAllowed()
  const topNav = isTopNav(appConfig.navLayout)
  const headerNav = isHeaderNav(appConfig.navLayout)
  const mobile = useDisclosure()
  const [collapsed, setCollapsed] = useState(readCollapsed)
  const toggleCollapsed = () => {
    setCollapsed((value) => {
      writeCollapsed(!value)
      return !value
    })
  }
  const navigate = useNavigate()
  const navigation = useNavigation()
  const { user, roles, logout, login } = useSession()
  const { mode, toggle } = useTheme()
  const photo = useAccountPhoto()
  const profilePath = appConfig.profilePath
  const drawerRef = useRef<HTMLElement>(null)
  /** The slide-over menu is a real dialog: focus moves in, is trapped and returns to the Open Menu button; Escape closes it (it is navigation, not a form). */
  useDialogFocus(mobile.open, drawerRef, { onEscape: mobile.onClose })
  const closeMenu = mobile.onClose
  useEffect(() => {
    const wide = window.matchMedia('(min-width: 1024px)')
    const onChange = () => { if (wide.matches) closeMenu() }
    wide.addEventListener('change', onChange)
    return () => { wide.removeEventListener('change', onChange) }
  }, [closeMenu])

  const switchRole = async (roleId: number) => {
    try {
      const result = await authService.switchRole(roleId)
      login(result.data)
      notify.result('Switch Role', result)
      void navigate('/')
    } catch (error) {
      notify.failure('Switch Role', error)
    }
  }

  /** Clears the session and opens the app's own sign-in page when it has one (`appConfig.signInPath`), else the SSO Login app. */
  const signOut = () => {
    logout()
    const { signInPath } = appConfig
    if (signInPath) void navigate(signInPath, { replace: true })
    else globalThis.location.replace(ssoSignInUrl())
  }

  const roleItems: MenuItemDef[] = roles
    .filter((role) => role.roleId !== user?.roleId)
    .map((role) => ({ key: `role-${String(role.roleId)}`, id: `menuItemSwitchRole${String(role.roleId)}`, label: `Switch To ${role.roleName}`, icon: <Repeat className="size-4" />, onSelect: () => { void switchRole(role.roleId) } }))

  // The profile menu holds the person's own pages: Profile and Change Password (owner decision 2026-11-27: Change Password is under the profile, not in the main menu).
  const { passwordPath } = appConfig
  const profileItems: MenuItemDef[] = [
    ...(profilePath ? [{ key: 'profile', id: 'menuItemProfile', label: 'Profile', icon: <UserRound className="size-4" />, onSelect: () => { void navigate(profilePath) } }] : []),
    ...(passwordPath ? [{ key: 'password', id: 'menuItemChangePassword', label: 'Change Password', icon: <KeyRound className="size-4" />, onSelect: () => { void navigate(passwordPath) } }] : []),
  ]
  /** The heading in the centre of the header: the app's own (the admin portal's "ERP FOR RELIGIOUS & NGOs"), else the signed-in organization. */
  const headerTitle = appConfig.headerTitle ?? user?.organizationName ?? appConfig.moduleTitle

  return (
    <div className={cn('flex min-h-dvh flex-col print:pl-0', !topNav && (collapsed ? 'lg:pl-[4.5rem]' : 'lg:pl-64'))}>
      <a
        id="lnkSkipToMain"
        href="#main-content"
        onClick={(e) => { e.preventDefault(); document.getElementById('main-content')?.focus() }}
        className="sr-only focus:not-sr-only focus:fixed focus:top-3 focus:left-3 focus:z-[80] focus:rounded-lg focus:bg-primary-600 focus:px-4 focus:py-2 focus:text-sm focus:font-semibold focus:text-white focus:shadow-pop"
      >
        Skip To Main Content
      </a>
      {!topNav && (
        <aside className={cn('fixed inset-y-0 left-0 z-30 hidden flex-col border-r border-line bg-line-strong/15 shadow-[1px_0_6px_rgb(16_24_40/0.04)] dark:bg-surface transition-[width] duration-200 print:hidden lg:flex', collapsed ? 'w-[4.5rem]' : 'w-64')}>
          <div className={cn('flex h-16 shrink-0 items-center border-b border-line/60 bg-white shadow-[0_2px_12px_rgb(16_24_40/0.08)] dark:bg-surface', collapsed ? 'justify-center' : 'px-5')}><Brand place="Side" iconOnly={collapsed} /></div>
          <div className="flex min-h-0 flex-1 flex-col"><SideNav place="Side" collapsed={collapsed} onExpand={toggleCollapsed} /></div>
        </aside>
      )}

      {mobile.open && createPortal(
        <div className="fixed inset-0 z-40 lg:hidden">
          <div className="absolute inset-0 animate-fade-in bg-black/50" onClick={mobile.onClose} aria-hidden />
          <aside ref={drawerRef} id="dlgMainMenu" role="dialog" aria-modal="true" aria-label="Main Menu" tabIndex={-1} className="relative flex h-full w-72 max-w-[85vw] animate-slide-in flex-col bg-surface shadow-pop outline-none">
            <div className="flex h-16 shrink-0 items-center justify-between border-b border-line px-5">
              <Brand place="Mobile" />
              <IconButton id="ibtnCloseMenu" label="Close Menu" size="sm" icon={<X className="size-4" />} onClick={mobile.onClose} />
            </div>
            <SideNav place="Mobile" onNavigate={mobile.onClose} />
          </aside>
        </div>,
        document.body,
      )}

      <div className="sticky top-0 z-20 print:hidden">
        {/*
          The header of the Acme ERP prototype: brand at the left, the portal heading in the centre (between two short gradient rules), the bell, the theme
          switch and the "Welcome" profile chip at the right. With the top menu bar it is a flat white bar with a hairline: the bar under it carries the shadow.
        */}
        <header className={cn('relative z-30 grid h-[60px] items-center gap-3 border-b border-line/60 bg-white px-3 sm:px-5 dark:bg-surface', headerNav ? 'grid-cols-[auto_minmax(0,1fr)_auto]' : 'grid-cols-[minmax(0,1fr)_auto_minmax(0,1fr)]', !topNav && 'shadow-[0_2px_12px_rgb(16_24_40/0.08)]')}>
          <div className="flex min-w-0 items-center gap-2">
            {/* The visibility sits on a wrapper: the icon button's tooltip wraps it in a span of its own, which would otherwise keep its place (and the row's gap) when the button is hidden. */}
            <div className="flex lg:hidden"><IconButton id="ibtnOpenMenu" label="Open Menu" icon={<Menu className="size-5" />} onClick={mobile.onOpen} /></div>
            {topNav && <Brand place="Top" />}
            {!topNav && <div className="hidden lg:flex"><IconButton id="ibtnToggleSidebar" label={collapsed ? 'Expand Sidebar' : 'Collapse Sidebar'} icon={collapsed ? <PanelLeftOpen className="size-5" /> : <PanelLeftClose className="size-5" />} onClick={toggleCollapsed} /></div>}
          </div>
          {/* The centre: the menu itself when it sits inside the header, else the portal heading (the app's own, or the signed-in organization). */}
          {headerNav ? <TopNav inHeader /> : (
            <div className="hidden min-w-0 items-center justify-center gap-3 md:flex">
              <span aria-hidden className="hidden h-0.5 w-7 shrink-0 rounded-full bg-linear-to-r from-transparent to-primary-400 xl:block" />
              <p id="txtPortalHeading" className="truncate bg-linear-to-r from-primary-800 via-primary-600 via-45% to-primary-400 bg-clip-text text-[clamp(15px,1.35vw,19px)] leading-tight font-bold tracking-[0.1em] text-transparent dark:from-primary-100 dark:via-primary-200 dark:to-primary-300">{headerTitle}</p>
              <span aria-hidden className="hidden h-0.5 w-7 shrink-0 rounded-full bg-linear-to-l from-transparent to-primary-400 xl:block" />
            </div>
          )}
          <div className="flex items-center justify-end gap-2">
            {headerActions}
            <MenuDropdown
              id="menuNotifications"
              header={<><p className="text-xs font-semibold tracking-wide text-fg-muted uppercase">Notifications</p><p className="mt-1.5 text-sm text-fg-muted">No Notifications</p></>}
              items={[]}
              render={(props) => (
                <button id="btnNotifications" type="button" aria-label="Notifications" className={HEADER_ICON_BUTTON_CLASS} {...props}>
                  <Bell className="size-[18px]" aria-hidden />
                </button>
              )}
            />
            <IconButton id="ibtnToggleTheme" label={mode === 'dark' ? 'Switch To Light Mode' : 'Switch To Dark Mode'} icon={mode === 'dark' ? <Sun className="size-[18px]" /> : <Moon className="size-[18px]" />} onClick={toggle} className={HEADER_ICON_BUTTON_CLASS} />
            <MenuDropdown
              id="menuAccount"
              header={user && (
                <>
                  <p className="text-sm font-semibold text-fg">{user.name}</p>
                  <p className="text-xs text-fg-muted">{user.email}</p>
                  <dl className="mt-2 space-y-0.5 text-xs">
                    <div className="flex gap-1.5"><dt className="text-fg-muted">Role</dt><dd className="font-medium text-fg">{user.role}</dd></div>
                    {user.organizationName && <div className="flex gap-1.5"><dt className="text-fg-muted">Organization</dt><dd className="font-medium text-fg">{user.organizationName}</dd></div>}
                  </dl>
                </>
              )}
              items={[...profileItems, ...roleItems, { key: 'out', id: 'menuItemSignOut', label: 'Sign Out', icon: <LogOut className="size-4" />, tone: 'danger', onSelect: signOut }]}
              render={(props) => (
                <button id="btnAccountMenu" type="button" aria-label="Account Menu" className="group flex items-center gap-2.5 rounded-full border border-line bg-white py-[3px] pr-2.5 pl-[3px] transition-colors hover:border-primary-200 hover:bg-primary-50 focus-visible:ring-2 focus-visible:ring-primary-500/50 focus-visible:outline-none aria-expanded:border-primary-200 aria-expanded:bg-primary-50 dark:bg-surface-raised dark:hover:bg-primary-900/40 dark:aria-expanded:bg-primary-900/40" {...props}>
                  <Avatar name={user?.name ?? 'Guest'} src={photo} size="sm" />
                  <span className="hidden text-left leading-tight sm:grid">
                    <span className="text-[11px] text-fg-muted">Welcome</span>
                    <span className="max-w-40 truncate text-[13px] font-semibold text-primary-800 dark:text-primary-100">{user?.name ?? 'Guest'}</span>
                  </span>
                  <ChevronDown className="size-3.5 text-fg-muted transition-transform duration-200 group-aria-expanded:rotate-180" aria-hidden />
                </button>
              )}
            />
          </div>
        </header>
        {topNav && !headerNav && <TopNav inHeader={false} />}
      </div>

      <main id="main-content" tabIndex={-1} className="w-full min-w-0 flex-1 px-3 py-3 outline-none sm:px-4 lg:px-4 print:p-0">
        {/* No outer card: the page's own headings and cards sit on the light page background. The shared loader shows while the next page chunk loads and while a page suspends. */}
        <div className="min-w-0">
          {navigation.state === 'loading' ? <PageSpinner /> : (
            <Suspense fallback={<PageSpinner />}>
              {pageAllowed ? <Outlet /> : <AccessDeniedPage />}
            </Suspense>
          )}
        </div>
      </main>
      <AppFooter className="border-t border-line print:hidden" />
    </div>
  )
}
