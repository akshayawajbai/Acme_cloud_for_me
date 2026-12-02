import type { AppIconComponent } from '@app/components/icons/fontAwesome'
import type { NavActiveFor } from './navActive'
import { House, IdCard, Layers, ListChecks, TicketCheck, Users } from '@app/components/icons/fontAwesome'
import { isDevBuild } from '@app/config/env'
import type { SessionRight } from '@app/types/session'

export interface NavItem {
  label: string
  to: string
  icon: AppIconComponent
  /** Section title shown above the first item of the section in the sidebar. */
  section?: string
  /** The right the session must hold to show the entry (`hasRight`); an entry without one is shown to every signed-in user. */
  right?: SessionRight
}

/**
 * The static sidebar of a portal, shown when the API sends no menu with the session. A signed-in user whose session carries a menu gets the
 * menu of the role from the API instead (grouped by `buildNav`). A module adds its entry here when it gets a route.
 */
export const NAV_ITEMS: NavItem[] = [
  { label: 'Home', to: '/', icon: House },
  { label: 'User', to: '/users', icon: Users, section: 'User', right: { moduleCode: 'User.Users', activityCode: 'View' } },
  { label: 'User Role', to: '/user-roles', icon: IdCard, section: 'User', right: { moduleCode: 'User.UserRoles', activityCode: 'View' } },
  { label: 'User Rights', to: '/user-rights', icon: ListChecks, section: 'User', right: { moduleCode: 'User.UserRights', activityCode: 'View' } },
  { label: 'Reply Ticket', to: '/reply-ticket', icon: TicketCheck, section: 'Ticketing', right: { moduleCode: 'Ticketing.ReplyTicket', activityCode: 'View' } },
  // The development-only reference page of the shared components (frontend-standards F-5): a built bundle has no such entry.
  ...(isDevBuild ? [{ label: 'Component Library', to: '/components', icon: Layers, section: 'Developer' }] : []),
]

/**
 * Pages that keep a menu link highlighted although they have no entry of their own (an add / edit page, a detail page reached from a tab): the key is
 * the route of the menu link, the value the routes of those pages (a page under a listed route counts too). Add / edit pages named after their
 * feature (`/edit-branch` for `/branches`) are found by name and need no entry here.
 */
export const NAV_ACTIVE_FOR: NavActiveFor = { '/reply-ticket': ['/ticket-details'] }
