import { Children, Fragment, isValidElement, type ReactNode } from 'react'

/** The children with fragments opened, in order. */
function flatten(nodes: ReactNode): ReactNode[] {
  return Children.toArray(nodes).flatMap((node) => (isValidElement(node) && node.type === Fragment ? flatten((node.props as { children?: ReactNode }).children) : [node]))
}

/**
 * The buttons of a form bar, a dialog footer or a confirmation in the order of this system's standard (owner decision 2026-11-27): the primary action (Save,
 * Confirm, Delete) first, on the left, and the secondary action (Cancel, Close) after it, on the right; the group is centred by the bar or footer that holds it.
 * A page writes the primary first and the Cancel last, and that is the display order, in the DOM too, so the Tab order follows what the eye sees.
 */
export function inActionOrder(children: ReactNode): ReactNode[] {
  return flatten(children)
}
