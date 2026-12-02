/**
 * The class strings of the horizontal menu bar (`TopNavBar`), written once on the app's design tokens (`primary`, `surface`, `fg`, `line`). The 'bar'
 * variant (`appConfig.navLayout` 'top') is the Acme ERP prototype's navigation: a 40px strip under the header in the brand gradient (navy to blue),
 * light text, the page shown now as a white pill with blue text; its dropdowns are white panels whose rows carry a small brand icon tile that fills on
 * hover. The 'header' variant sits inside the header row. Light and dark come from the tokens.
 */

const FOCUS = 'focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-primary-600/50 dark:focus-visible:ring-primary-400/55'

//#region Strip
/** The bar under the header: the brand gradient (navy, blue at 60 %, light blue), as the prototype's `--gn`. */
export const topNavStripClass = 'bg-linear-to-r from-primary-800 via-primary-600 via-60% to-primary-500 text-white shadow-[0_6px_18px_rgb(0_59_112/0.12)] dark:from-primary-950 dark:via-primary-900 dark:to-primary-800'

/** The row inside the bar. */
export const topNavStripInnerClass = 'flex min-h-10 items-center gap-1 px-2.5 py-1 sm:px-3'
//#endregion

//#region Triggers
/** A top-level entry on the strip: a direct link or a section that opens its panel; light text, a soft white wash on hover. */
export const topNavTriggerClass = 'inline-flex h-[30px] min-h-[30px] shrink-0 items-center gap-1.5 whitespace-nowrap rounded-[7px] px-2 py-0 text-sm font-medium leading-5 antialiased transition-colors text-white/85 hover:bg-white/12 hover:text-white focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-white/70'

/** The entry of the page shown now: a white pill with blue text and a cyan icon. */
export const topNavTriggerActiveClass = 'bg-white text-primary-600 shadow-[0_2px_8px_rgb(0_0_0/0.12)] hover:bg-white hover:text-primary-600 [&_svg]:text-primary-400 dark:bg-white dark:text-primary-700'

/** A section whose panel is open. */
export const topNavTriggerOpenClass = 'bg-white/12 text-white'

/** The icon in front of an entry's label on the strip (it takes the label's colour). */
export const topNavIconClass = 'size-4 shrink-0 opacity-90'

/** The chevron after a section's label (turned up while its panel is open), and the More icon. */
export const topNavChevronClass = 'size-3.5 shrink-0 transition-transform duration-200'
//#endregion

//#region Inside the header
/** The row of the menu inside the header (`navLayout` 'header'): between the brand and the actions, left-aligned, never wrapping. */
export const topNavInlineInnerClass = 'flex h-full min-w-0 flex-1 items-center gap-1.5 overflow-hidden px-1'

/** A top-level entry inside the header: 36px, the header's own type and colours. */
export const topNavInlineTriggerClass = `inline-flex h-9 min-h-9 shrink-0 items-center gap-2 whitespace-nowrap rounded-lg px-3 py-0 text-sm font-medium leading-none antialiased transition-[color,background-color,box-shadow] text-fg-muted hover:bg-primary-500/10 hover:text-fg ${FOCUS} focus-visible:ring-offset-2 focus-visible:ring-offset-surface`

/** The entry of the page shown now, inside the header: an outlined pill. */
export const topNavInlineTriggerActiveClass = 'bg-primary-500/10 font-semibold text-primary-800 shadow-xs ring-1 ring-inset ring-primary-500/40 hover:text-primary-800 [&_svg]:text-primary-700 dark:text-primary-200 dark:hover:text-primary-200 dark:[&_svg]:text-primary-300'

/** A section whose panel is open, inside the header. */
export const topNavInlineTriggerOpenClass = 'bg-primary-500/10 text-fg'

/** The icon of an entry inside the header. */
export const topNavInlineIconClass = 'size-4 shrink-0 text-fg-muted'

/** The chevron of a section inside the header. */
export const topNavInlineChevronClass = 'size-3 shrink-0 text-fg-subtle transition-transform duration-150'
//#endregion

//#region Variants
/** Where the menu bar sits: 'bar' = a strip under the header, 'header' = inside the header row, between the brand and the actions. */
export type TopNavVariant = 'bar' | 'header'

/** The class strings of one variant. */
export interface TopNavClasses {
  inner: string
  trigger: string
  triggerActive: string
  triggerOpen: string
  icon: string
  chevron: string
}

/** The class strings of a variant of the menu bar. */
export function getTopNavClasses(variant: TopNavVariant): TopNavClasses {
  if (variant === 'header') {
    return { inner: topNavInlineInnerClass, trigger: topNavInlineTriggerClass, triggerActive: topNavInlineTriggerActiveClass, triggerOpen: topNavInlineTriggerOpenClass, icon: topNavInlineIconClass, chevron: topNavInlineChevronClass }
  }
  return { inner: topNavStripInnerClass, trigger: topNavTriggerClass, triggerActive: topNavTriggerActiveClass, triggerOpen: topNavTriggerOpenClass, icon: topNavIconClass, chevron: topNavChevronClass }
}
//#endregion

//#region Panels
/** The width of a section panel and of the More panel, in pixels. */
export const TOP_NAV_PANEL_WIDTH_PX = 240

/** A dropdown panel (a section's pages, or the More list): white, a hairline border, a deep soft shadow. */
export const topNavPanelClass = 'fixed z-[70] overflow-y-auto rounded-lg border border-line bg-surface p-1 text-fg shadow-[0_16px_40px_rgb(0_59_112/0.18)] animate-pop-in dark:bg-surface-raised dark:shadow-black/50'

/** A page in a panel: a full-width row (icon tile and text) that is the link and the hover target. */
export const topNavRowClass = `group flex w-full shrink-0 items-center gap-2 rounded-md px-2 py-1.5 text-left text-[13px] leading-5 font-medium whitespace-nowrap antialiased transition-colors text-fg hover:bg-primary-500/10 hover:text-primary-600 focus-visible:bg-primary-500/10 focus-visible:text-primary-600 dark:hover:text-primary-200 dark:focus-visible:text-primary-200 ${FOCUS} focus-visible:ring-inset`

/** The page shown now, in a panel: a tinted row, a cyan bar at its left edge and bold text. */
export const topNavRowActiveClass = 'bg-primary-500/10 font-semibold text-primary-600 shadow-[inset_3px_0_0_var(--color-primary-400)] dark:text-primary-200'

/** The small icon tile in front of a page in a panel; it fills with the brand blue (white icon) on hover, on focus and for the page shown now. */
export const topNavRowIconTileClass = 'grid size-5 shrink-0 place-items-center rounded-[5px] bg-primary-50 text-primary-600 transition-[background-color,color,transform] duration-150 group-hover:scale-105 group-hover:bg-primary-600 group-hover:text-white group-focus-visible:bg-primary-600 group-focus-visible:text-white dark:bg-primary-900 dark:text-primary-200'

/** The icon tile of the page shown now. */
export const topNavRowIconTileActiveClass = 'bg-primary-600 text-white dark:bg-primary-600 dark:text-white'

/** A section title inside the More panel. */
export const topNavPanelHeadingClass = 'px-2.5 pt-2 pb-1 text-xs font-semibold uppercase tracking-wide text-fg-muted first:pt-1'

/** The line between two sections inside the More panel. */
export const topNavPanelDividerClass = 'my-1 border-t border-primary-100/90 dark:border-primary-800/80'
//#endregion
