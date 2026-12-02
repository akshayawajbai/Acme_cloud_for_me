import { Fragment, useCallback, useEffect, useLayoutEffect, useMemo, useRef, useState, type KeyboardEvent as ReactKeyboardEvent, type MouseEvent as ReactMouseEvent, type ReactNode, type RefObject } from 'react'
import { createPortal } from 'react-dom'
import { Link, useLocation } from 'react-router-dom'
import { ChevronDown, MoreHorizontal, type AppIconComponent } from '@app/components/icons/fontAwesome'
import { cn } from '@app/utilities/cn'
import { toPascalCase } from '@app/utilities/valueConvert'
import { computeFixedPortalPlacement } from '@designSystem/layouts/utilities/fixedPortalPlacement'
import {
  TOP_NAV_PANEL_WIDTH_PX,
  getTopNavClasses,
  topNavRowIconTileActiveClass,
  topNavRowIconTileClass,
  topNavPanelClass,
  topNavPanelDividerClass,
  topNavPanelHeadingClass,
  topNavRowActiveClass,
  topNavRowClass,
  topNavStripClass,
  type TopNavClasses,
  type TopNavVariant,
} from '@designSystem/theme/styles/topNavStyle'
import { navIcon } from './navIcons'
import type { NavLinkNode, NavSection } from './navTree'

/** Wait before a panel opens under the pointer, so passing over the bar opens nothing. */
const ENTER_DELAY_MS = 80

/** Wait before a panel closes when the pointer leaves, so it can cross the gap to the panel. */
const LEAVE_DELAY_MS = 220

/** The key of the More entry (it holds the entries that do not fit on the bar). */
const MORE_KEY = 'more'

/** An entry of the bar: a page shown as a direct link, or a section that opens a panel of its pages. */
type TopNavEntry =
  | { kind: 'link'; key: string; link: NavLinkNode }
  | { kind: 'menu'; key: string; label: string; links: NavLinkNode[]; /** The parent menu's icon name, or null (then the first page's icon). */ icon: string | null }

/** The entries of the bar: the links before the first section, and each section (a section with one page shows that page as a link). */
function toEntries(sections: NavSection[]): TopNavEntry[] {
  return sections.flatMap((section): TopNavEntry[] => {
    if (!section.label) return section.links.map((link) => ({ kind: 'link', key: link.key, link }))
    const [only] = section.links
    // A section header of the static menu with one page shows that page as a link; a parent menu is always a dropdown (Ticketing > Reply Ticket).
    if (section.links.length === 1 && only && !section.group) return [{ kind: 'link', key: only.key, link: only }]
    return [{ kind: 'menu', key: section.key, label: section.label, links: section.links, icon: section.icon }]
  })
}

/** The id of a page link of the bar or of a panel (`lnkTopNavUsers`; the dashboard is `Home`). */
const linkId = (to: string) => `lnkTopNav${toPascalCase(to) || 'Home'}`

/** Moves the focus between the pages of a panel. */
function focusRow(panel: HTMLElement, step: 1 | -1 | 'first' | 'last') {
  const rows = [...panel.querySelectorAll<HTMLElement>('[role="menuitem"]')]
  if (rows.length === 0) return
  const current = rows.findIndex((row) => row === document.activeElement)
  const next = step === 'first' ? 0 : step === 'last' ? rows.length - 1 : (current + step + rows.length) % rows.length
  rows[next]?.focus()
}

/** Opens or closes a panel after a short wait while the pointer moves over the bar (not on a touch screen, where a tap toggles it). */
function useHoverIntent(onOpenChange: (open: boolean) => void, enabled: boolean) {
  const timer = useRef<number | undefined>(undefined)
  const clear = useCallback(() => {
    if (timer.current !== undefined) window.clearTimeout(timer.current)
    timer.current = undefined
  }, [])
  const schedule = useCallback((open: boolean) => {
    if (!enabled) return
    clear()
    timer.current = window.setTimeout(() => { onOpenChange(open) }, open ? ENTER_DELAY_MS : LEAVE_DELAY_MS)
  }, [enabled, clear, onOpenChange])
  useEffect(() => clear, [clear])
  return { schedule, clear }
}

/** The icon, label and (for a panel) chevron of a trigger; the hidden measuring row uses the same content, so the widths match. */
function TriggerContent({ icon, label, chevronClass, open }: { icon: ReactNode; label: string; /** The chevron's classes; left out, the trigger has no chevron (a direct link). */ chevronClass?: string; open?: boolean }) {
  return (
    <>
      {icon}
      <span className="truncate">{label}</span>
      {chevronClass && <ChevronDown className={cn(chevronClass, open && 'rotate-180')} aria-hidden />}
    </>
  )
}

interface NavPanelProps {
  id: string
  labelledBy: string
  anchorRef: RefObject<HTMLButtonElement | null>
  focusFirst: boolean
  onClose: () => void
  onPointerInside: (inside: boolean) => void
  children: ReactNode
}

/** A dropdown panel under its trigger, in a portal so no parent clips it; Escape, a click outside and Tab close it. */
function NavPanel({ id, labelledBy, anchorRef, focusFirst, onClose, onPointerInside, children }: NavPanelProps) {
  const panelRef = useRef<HTMLDivElement>(null)
  const [place, setPlace] = useState<{ top: number; left: number; width: number; maxHeight: number } | null>(null)

  useLayoutEffect(() => {
    const update = () => {
      const anchor = anchorRef.current
      if (!anchor) return
      const placement = computeFixedPortalPlacement(anchor, panelRef.current, { menuWidth: TOP_NAV_PANEL_WIDTH_PX })
      setPlace({ top: placement.top, left: placement.left, width: placement.width, maxHeight: placement.maxHeight })
    }
    update()
    window.addEventListener('resize', update)
    window.addEventListener('scroll', update, true)
    return () => {
      window.removeEventListener('resize', update)
      window.removeEventListener('scroll', update, true)
    }
  }, [anchorRef])

  useEffect(() => {
    if (focusFirst && place && panelRef.current) focusRow(panelRef.current, 'first')
  }, [focusFirst, place])

  useEffect(() => {
    const onKey = (event: KeyboardEvent) => {
      if (event.key !== 'Escape') return
      onClose()
      anchorRef.current?.focus()
    }
    const onPointerDown = (event: MouseEvent) => {
      const target = event.target
      if (!(target instanceof Node)) return
      if (panelRef.current?.contains(target) || anchorRef.current?.contains(target)) return
      onClose()
    }
    document.addEventListener('keydown', onKey)
    document.addEventListener('mousedown', onPointerDown)
    return () => {
      document.removeEventListener('keydown', onKey)
      document.removeEventListener('mousedown', onPointerDown)
    }
  }, [anchorRef, onClose])

  const onKeyDown = (event: ReactKeyboardEvent<HTMLDivElement>) => {
    const panel = panelRef.current
    if (!panel) return
    const steps: Partial<Record<string, 1 | -1 | 'first' | 'last'>> = { ArrowDown: 1, ArrowUp: -1, Home: 'first', End: 'last' }
    const step = steps[event.key]
    if (step !== undefined) {
      event.preventDefault()
      focusRow(panel, step)
    } else if (event.key === 'Tab') {
      event.preventDefault()
      onClose()
      anchorRef.current?.focus()
    }
  }

  return createPortal(
    <div
      ref={panelRef}
      id={id}
      role="menu"
      aria-labelledby={labelledBy}
      style={{ top: place?.top ?? 0, left: place?.left ?? 0, width: place?.width ?? TOP_NAV_PANEL_WIDTH_PX, maxHeight: place?.maxHeight }}
      className={cn(topNavPanelClass, !place && 'invisible')}
      onMouseEnter={() => { onPointerInside(true) }}
      onMouseLeave={() => { onPointerInside(false) }}
      onKeyDown={onKeyDown}
    >
      {children}
    </div>,
    document.body,
  )
}

/**
 * The pages of a dropdown in menu order, with a sub-heading where the folder trail changes (the deeper levels of the head-office menu: Finance
 * Masters, Generalate Reports › Rendiconto Report ...). A menu without folders (the admin portal) shows its rows only.
 */
function PanelRows({ links, iconFor, activePath }: { links: NavLinkNode[]; iconFor: (link: NavLinkNode) => AppIconComponent; activePath?: string }) {
  return links.map((link, index) => (
    <Fragment key={link.key}>
      {link.trail && link.trail !== links[index - 1]?.trail && <p className={topNavPanelHeadingClass}>{link.trail}</p>}
      <PanelRow link={link} icon={iconFor(link)} activePath={activePath} />
    </Fragment>
  ))
}

/** A page inside a panel. */
function PanelRow({ link, icon: Icon, activePath }: { link: NavLinkNode; icon: AppIconComponent; activePath?: string }) {
  const active = link.to === activePath
  return (
    <Link id={linkId(link.to)} to={link.to} role="menuitem" tabIndex={-1} aria-current={active ? 'page' : undefined} className={cn(topNavRowClass, active && topNavRowActiveClass)}>
      <span className={cn(topNavRowIconTileClass, active && topNavRowIconTileActiveClass)} aria-hidden><Icon className="size-3.5" /></span>
      <span className="truncate">{link.label}</span>
    </Link>
  )
}

interface PanelTriggerProps {
  /** The name in the ids: `btnTopNav{name}` and `menuTopNav{name}`. */
  name: string
  label: string
  icon: ReactNode
  active: boolean
  open: boolean
  touch: boolean
  onOpenChange: (open: boolean) => void
  /** The class strings of the bar's variant. */
  classes: TopNavClasses
  children: ReactNode
}

/** A trigger of the bar that opens a panel: on hover after a short wait, on click, and with Enter, Space or Arrow Down (which also focuses the first page). */
function PanelTrigger({ name, label, icon, active, open, touch, onOpenChange, classes, children }: PanelTriggerProps) {
  const buttonRef = useRef<HTMLButtonElement>(null)
  const [focusFirst, setFocusFirst] = useState(false)
  const hover = useHoverIntent(onOpenChange, !touch)
  const buttonId = `btnTopNav${name}`
  const panelId = `menuTopNav${name}`
  const close = useCallback(() => { onOpenChange(false) }, [onOpenChange])
  const onPointerInside = useCallback((inside: boolean) => {
    if (inside) hover.clear()
    else hover.schedule(false)
  }, [hover])

  const onClick = (event: ReactMouseEvent<HTMLButtonElement>) => {
    hover.clear()
    // A click from the keyboard (Enter, Space) has no pointer position: it moves the focus into the panel.
    setFocusFirst(event.detail === 0)
    onOpenChange(touch || event.detail === 0 ? !open : true)
  }

  const onKeyDown = (event: ReactKeyboardEvent<HTMLButtonElement>) => {
    if (event.key !== 'ArrowDown') return
    event.preventDefault()
    setFocusFirst(true)
    onOpenChange(true)
  }

  return (
    <div className="relative shrink-0" onMouseEnter={() => { hover.schedule(true) }} onMouseLeave={() => { hover.schedule(false) }}>
      <button
        ref={buttonRef}
        id={buttonId}
        type="button"
        aria-haspopup="menu"
        aria-expanded={open}
        aria-controls={open ? panelId : undefined}
        onClick={onClick}
        onKeyDown={onKeyDown}
        className={cn(classes.trigger, active && classes.triggerActive, open && !active && classes.triggerOpen)}
      >
        <TriggerContent icon={icon} label={label} chevronClass={classes.chevron} open={open} />
      </button>
      {open && (
        <NavPanel id={panelId} labelledBy={buttonId} anchorRef={buttonRef} focusFirst={focusFirst} onClose={close} onPointerInside={onPointerInside}>
          {children}
        </NavPanel>
      )}
    </div>
  )
}

/** True on a touch screen (no hover: a tap toggles a panel). */
function useCoarsePointer(): boolean {
  const [coarse] = useState(() => typeof window !== 'undefined' && window.matchMedia('(pointer: coarse)').matches)
  return coarse
}

export interface TopNavBarProps {
  /** The menu grouped by its sections (`buildSections`). */
  sections: NavSection[]
  /** The route of the menu link of the page shown now (`useActivePath`). */
  activePath?: string
  /** The icon of a page (a section shows the icon of its first page). */
  iconFor: (link: NavLinkNode) => AppIconComponent
  /** Where the bar sits: 'bar' = a strip under the header (`navLayout` 'top'), 'header' = inside the header row (`navLayout` 'header'). */
  variant?: TopNavVariant
}

/**
 * The menu as a horizontal bar (large screens): a strip under the header, or a row inside the header between the brand and the actions. Each section
 * opens a panel of its pages; a section with one page, and the pages before the first section, are direct links. The entries that do not fit move
 * into a trailing More panel (measured on a hidden row, again on every resize), so the bar never scrolls or wraps. One panel is open at a time, and
 * every panel closes when the page changes.
 */
export function TopNavBar({ sections, activePath, iconFor, variant = 'bar' }: TopNavBarProps) {
  const classes = getTopNavClasses(variant)
  const entries = useMemo(() => toEntries(sections), [sections])
  const { pathname } = useLocation()
  const touch = useCoarsePointer()
  const [openKey, setOpenKey] = useState<string | null>(null)
  const [visibleCount, setVisibleCount] = useState(entries.length)
  const rowRef = useRef<HTMLDivElement>(null)
  const measureRefs = useRef<(HTMLSpanElement | null)[]>([])
  const moreMeasureRef = useRef<HTMLSpanElement>(null)

  useEffect(() => { setOpenKey(null) }, [pathname])

  useLayoutEffect(() => {
    const row = rowRef.current
    if (!row) return
    const measure = () => {
      const style = getComputedStyle(row)
      const gap = Number.parseFloat(style.columnGap) || 0
      const room = row.clientWidth - (Number.parseFloat(style.paddingLeft) || 0) - (Number.parseFloat(style.paddingRight) || 0)
      const moreWidth = (moreMeasureRef.current?.getBoundingClientRect().width ?? 0) + gap
      let used = 0
      let fit = 0
      for (let index = 0; index < entries.length; index++) {
        const width = measureRefs.current[index]?.getBoundingClientRect().width ?? 0
        const need = (fit === 0 ? 0 : gap) + width
        const reserve = index < entries.length - 1 ? moreWidth : 0
        if (used + need + reserve > room) break
        used += need
        fit = index + 1
      }
      const next = room <= 0 ? entries.length : Math.max(fit, Math.min(1, entries.length))
      setVisibleCount((current) => (current === next ? current : next))
    }
    measure()
    const observer = new ResizeObserver(measure)
    observer.observe(row)
    return () => { observer.disconnect() }
  }, [entries])

  const openSetter = useCallback((key: string) => (open: boolean) => {
    setOpenKey((current) => (open ? key : current === key ? null : current))
  }, [])

  const iconOf = (entry: TopNavEntry) => {
    const first = entry.kind === 'link' ? entry.link : entry.links[0]
    const Icon = entry.kind === 'menu' && entry.icon ? navIcon(entry.icon) : first ? iconFor(first) : MoreHorizontal
    return <Icon className={classes.icon} aria-hidden />
  }
  const moreIcon = <MoreHorizontal className={classes.icon} aria-hidden />
  const isActive = (entry: TopNavEntry) => (entry.kind === 'link' ? entry.link.to === activePath : entry.links.some((link) => link.to === activePath))

  const visible = entries.slice(0, visibleCount)
  const overflow = entries.slice(visibleCount)

  return (
    <nav aria-label="Main" className={cn('relative hidden select-none print:hidden', variant === 'header' ? 'min-w-0 flex-1 self-stretch lg:flex' : cn('lg:block', topNavStripClass))}>
      {/* The hidden measuring row: every entry and the More trigger at their real width (never shown, never focusable). */}
      <div aria-hidden className="pointer-events-none invisible absolute top-0 left-0 h-0 overflow-hidden">
        <div className={cn(classes.inner, 'inline-flex w-max')}>
          {entries.map((entry, index) => (
            <span key={entry.key} ref={(element) => { measureRefs.current[index] = element }} className={classes.trigger}>
              <TriggerContent icon={iconOf(entry)} label={entry.kind === 'link' ? entry.link.label : entry.label} chevronClass={entry.kind === 'menu' ? classes.chevron : undefined} />
            </span>
          ))}
          <span ref={moreMeasureRef} className={classes.trigger}>
            <TriggerContent icon={moreIcon} label="More" chevronClass={classes.chevron} />
          </span>
        </div>
      </div>

      <div ref={rowRef} className={cn(classes.inner, 'overflow-hidden')}>
        {visible.map((entry) => {
          if (entry.kind === 'link') {
            const active = isActive(entry)
            return (
              <Link key={entry.key} id={linkId(entry.link.to)} to={entry.link.to} aria-current={active ? 'page' : undefined} className={cn(classes.trigger, active && classes.triggerActive)}>
                <TriggerContent icon={iconOf(entry)} label={entry.link.label} />
              </Link>
            )
          }
          return (
            <PanelTrigger key={entry.key} name={toPascalCase(entry.label)} label={entry.label} icon={iconOf(entry)} active={isActive(entry)} open={openKey === entry.key} touch={touch} onOpenChange={openSetter(entry.key)} classes={classes}>
              <PanelRows links={entry.links} iconFor={iconFor} activePath={activePath} />
            </PanelTrigger>
          )
        })}

        {overflow.length > 0 && (
          <PanelTrigger name="More" label="More" icon={moreIcon} active={overflow.some(isActive)} open={openKey === MORE_KEY} touch={touch} onOpenChange={openSetter(MORE_KEY)} classes={classes}>
            {overflow.map((entry, index) => (
              <div key={entry.key} role="none">
                {index > 0 && <hr className={topNavPanelDividerClass} />}
                {entry.kind === 'link'
                  ? <PanelRow link={entry.link} icon={iconFor(entry.link)} activePath={activePath} />
                  : (
                      <>
                        <p className={topNavPanelHeadingClass}>{entry.label}</p>
                        <PanelRows links={entry.links} iconFor={iconFor} activePath={activePath} />
                      </>
                    )}
              </div>
            ))}
          </PanelTrigger>
        )}
      </div>
    </nav>
  )
}
