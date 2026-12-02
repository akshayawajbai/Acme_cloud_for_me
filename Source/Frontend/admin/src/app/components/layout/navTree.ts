import type { MenuEntry } from '@app/types/session'

/** A link of the sidebar. `icon` is an icon name (top level only). */
export interface NavLinkNode {
  type: 'link'
  key: string
  label: string
  to: string
  icon: string | null
  /**
   * The folders between the link's top menu and the link, joined with " › " (a head-office menu goes four levels deep: Reports › Generalate Reports
   * › Rendiconto Report › Balance Sheet gives "Generalate Reports › Rendiconto Report"); empty for a link directly under its top menu. The dropdown and
   * the sidebar show it as a sub-heading above the links it groups.
   */
  trail: string
}

/** A group of links under one title (a menu entry without a route of its own). */
export interface NavGroupNode {
  type: 'group'
  key: string
  label: string
  icon: string | null
  children: NavLinkNode[]
}

/** A section label between groups of entries. */
export interface NavHeaderNode {
  type: 'header'
  key: string
  label: string
}

export type NavNode = NavLinkNode | NavGroupNode | NavHeaderNode

/**
 * Where an app shows its menu on a large screen (`appConfig.navLayout`): 'side' = a sidebar on the left; 'top' = a bar of section dropdowns in a strip
 * under the header; 'header' = the same bar inside the header row, between the brand and the actions (one row, as the reference project's
 * single-row header). A phone always gets the slide-in menu.
 */
export type NavLayout = 'side' | 'top' | 'header'

/** True when the menu is a horizontal bar ('top' or 'header'). A function, so an app whose setting is the literal 'side' still compiles. */
export const isTopNav = (layout: NavLayout): boolean => layout !== 'side'

/** True when the menu bar sits inside the header row (`appConfig.navLayout` 'header'). */
export const isHeaderNav = (layout: NavLayout): boolean => layout === 'header'

/**
 * A section of the top bar: a parent menu with its pages (a `group`: User, Office, Tools ... of the menu from the database), or a section header with
 * every link under it (the static menu). `label` is empty for links that stand alone (Home).
 */
export interface NavSection {
  key: string
  label: string
  links: NavLinkNode[]
  /** The parent menu's icon name (a group), else null: the bar then shows the icon of the first page. */
  icon: string | null
  /** True for a parent menu (a group): always a dropdown, even with one page (Ticketing > Reply Ticket). */
  group: boolean
}

const toLink = (entry: MenuEntry, trail = ''): NavLinkNode => ({ type: 'link', key: `f${entry.featureId}`, label: entry.title, to: entry.routePath ?? '/', icon: entry.icon, trail })

/** The joint between the folder titles of a link's trail. */
export const NAV_TRAIL_SEPARATOR = ' › '

/**
 * Every page under a menu entry, depth first in menu order: a child with a route is a link; a child without one is a folder whose pages follow
 * with the folder's title added to their trail (the head-office menu, up to four levels, ADR-022).
 */
function descendantLinks(sorted: MenuEntry[], parentId: number, trail: string): NavLinkNode[] {
  return sorted
    .filter((child) => child.kind === 2 && child.parentId === parentId)
    .flatMap((child) => (child.routePath ? [toLink(child, trail)] : descendantLinks(sorted, child.featureId, trail ? `${trail}${NAV_TRAIL_SEPARATOR}${child.title}` : child.title)))
}

/**
 * Turns the menu the API sends (flat, ordered by `sortOrder`) into the sidebar tree: section headers, top links, and groups with every page under
 * them (folders below a group become the trail of their pages). A group without a page the role may use, and a header with nothing under it, are
 * left out.
 */
export function buildNav(menu: MenuEntry[]): NavNode[] {
  const sorted = [...menu].sort((a, b) => a.sortOrder - b.sortOrder || a.featureId - b.featureId)
  const nodes: NavNode[] = []
  for (const entry of sorted) {
    if (entry.kind === 0) nodes.push({ type: 'header', key: `f${entry.featureId}`, label: entry.title })
    else if (entry.kind === 1 && entry.routePath) nodes.push(toLink(entry))
    else if (entry.kind === 1) {
      const children = descendantLinks(sorted, entry.featureId, '')
      if (children.length > 0) nodes.push({ type: 'group', key: `f${entry.featureId}`, label: entry.title, icon: entry.icon, children })
    }
  }
  return nodes.filter((node, index) => node.type !== 'header' || (index + 1 < nodes.length && nodes[index + 1]?.type !== 'header'))
}

/**
 * Groups the menu tree for the top bar: every parent menu (a group: User, Office, Tools ...) is its own section with its pages, a section header
 * (the static menu) starts a section that takes the links under it, and a link outside both (Home) is a section without a label (a direct link).
 */
export function buildSections(nodes: NavNode[]): NavSection[] {
  const sections: NavSection[] = []
  for (const node of nodes) {
    if (node.type === 'header') {
      sections.push({ key: node.key, label: node.label, links: [], icon: null, group: false })
      continue
    }
    if (node.type === 'group') {
      sections.push({ key: node.key, label: node.label, links: [...node.children], icon: node.icon, group: true })
      continue
    }
    const last = sections.at(-1)
    if (!last || last.group) sections.push({ key: `top-${node.key}`, label: '', links: [], icon: null, group: false })
    sections.at(-1)?.links.push(node)
  }
  return sections.filter((section) => section.links.length > 0)
}
