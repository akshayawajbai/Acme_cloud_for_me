/** Id of the empty slot at the right of the `PageHeader` band; the required-field note of a form page is drawn into it (`FormRequiredNote`). */
export const PAGE_HEADER_NOTE_SLOT_ID = 'slotPageHeaderNote'

let slot: HTMLElement | null = null
const listeners = new Set<() => void>()

/** The element at the top of the page's one form panel that takes the page title (null when the page has no form panel). Read with `useSyncExternalStore`. */
export const pageTitleSlot = {
  /** Subscribes to a change of the slot; returns the unsubscribe. */
  subscribe(listener: () => void): () => void {
    listeners.add(listener)
    return () => { listeners.delete(listener) }
  },
  /** The current slot element. */
  get(): HTMLElement | null {
    return slot
  },
  /** Claims the slot for a form panel (the first panel wins; a panel inside a dialog never does). Pass null to release it whoever holds it. */
  set(element: HTMLElement | null): void {
    if (element === null || slot === null) {
      if (element !== null && element.closest('[role="dialog"]')) return
      slot = element
      listeners.forEach((listener) => { listener() })
    }
  },
  /** Releases the slot only when `element` holds it, so a panel that never won the slot, or no longer holds it, cannot clear the slot of the panel that holds it now. */
  release(element: HTMLElement): void {
    if (slot !== element) return
    slot = null
    listeners.forEach((listener) => { listener() })
  },
}

/** Ref callback of the empty slot at the top of a page's main panel (the form panel, the table card): claims it for the page title while mounted and releases it when the panel goes away, only if that panel still holds it. */
export function claimTitleSlot(element: HTMLElement | null): () => void {
  pageTitleSlot.set(element)
  return () => { if (element) pageTitleSlot.release(element) }
}

let filterSlot: HTMLElement | null = null
const filterListeners = new Set<() => void>()

/** The element under the title of the page's main table panel that takes the page's filter bar (null when the page has no table panel). Read with `useSyncExternalStore`. */
export const pageFilterSlot = {
  subscribe(listener: () => void): () => void {
    filterListeners.add(listener)
    return () => { filterListeners.delete(listener) }
  },
  get(): HTMLElement | null {
    return filterSlot
  },
  set(element: HTMLElement | null): void {
    if (element === null || filterSlot === null) {
      if (element !== null && element.closest('[role="dialog"]')) return
      filterSlot = element
      filterListeners.forEach((listener) => { listener() })
    }
  },
  /** Releases the slot only when `element` holds it, so a panel that never won the slot, or no longer holds it, cannot clear the slot of the panel that holds it now. */
  release(element: HTMLElement): void {
    if (filterSlot !== element) return
    filterSlot = null
    filterListeners.forEach((listener) => { listener() })
  },
}

/** Ref callback of the empty slot under the title in the page's main table panel: claims it for the filter bar while mounted and releases it on unmount, only if that panel still holds it. */
export function claimFilterSlot(element: HTMLElement | null): () => void {
  pageFilterSlot.set(element)
  return () => { if (element) pageFilterSlot.release(element) }
}
