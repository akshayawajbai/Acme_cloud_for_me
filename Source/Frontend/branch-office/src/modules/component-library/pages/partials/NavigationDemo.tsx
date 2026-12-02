import { useState } from 'react'
import { Building, Copy, Eye, Info, MoreHorizontal, Pencil, Trash2, Users } from '@app/components/icons/fontAwesome'
import { notify } from '@app/components/feedback'
import { Row, Stack, Text } from '@app/components/layout'
import { Badge, Button, Icon, IconButton, MenuDropdown, PrimaryCard, TabPanel, Tabs, TextLink, Tooltip, type MenuItemDef, type TabItem, type TooltipSide } from '@app/components/ui'
import { toPascalCase } from '@app/utilities/valueConvert'

const PAGE_TITLE = 'Component Library'
const DEMO_TABS_ID = 'tabsBranchDemo'
type DemoTab = 'details' | 'staff' | 'history' | 'archive'

const DEMO_TABS: TabItem<DemoTab>[] = [
  { key: 'details', id: 'tabBranchDetails', label: 'Details', icon: <Icon as={Building} /> },
  { key: 'staff', id: 'tabBranchStaff', label: 'Staff', icon: <Icon as={Users} />, badge: <Badge tone="primary">12</Badge> },
  { key: 'history', id: 'tabBranchHistory', label: 'History' },
  { key: 'archive', id: 'tabBranchArchive', label: 'Archive', disabled: true },
]
const SIDES: TooltipSide[] = ['top', 'right', 'bottom', 'left']

/** Tabs, TextLink, MenuDropdown and Tooltip. */
export default function NavigationDemo() {
  //#region States
  const [tab, setTab] = useState<DemoTab>('details')
  //#endregion

  //#region Functions
  /** The items of the demo menu: icons, a disabled item and a danger item (`onSelect` runs the action). */
  const menuItems: MenuItemDef[] = [
    { key: 'view', id: 'menuItemViewBranch', label: 'View', icon: <Icon as={Eye} />, onSelect: () => { notify.info(PAGE_TITLE, 'View Selected.') } },
    { key: 'edit', id: 'menuItemEditBranch', label: 'Edit', icon: <Icon as={Pencil} />, onSelect: () => { notify.info(PAGE_TITLE, 'Edit Selected.') } },
    { key: 'copy', id: 'menuItemCopyBranch', label: 'Duplicate', icon: <Icon as={Copy} />, disabled: true, onSelect: () => undefined },
    { key: 'delete', id: 'menuItemDeleteBranch', label: 'Delete', icon: <Icon as={Trash2} />, tone: 'danger', onSelect: () => { notify.info(PAGE_TITLE, 'Delete Selected.') } },
  ]
  //#endregion

  //#region Render
  return (
    <Stack gap={4}>
      <PrimaryCard id="cardTabs" title="Tabs" description="Sections of one page (one sidebar entry per feature, F-25). Items take an icon, a badge or disabled; wrap lets many tabs flow onto more lines. Arrow keys, Home and End move.">
        <Stack gap={0}>
          <Tabs id={DEMO_TABS_ID} items={DEMO_TABS} value={tab} onChange={setTab} />
          <TabPanel tabsId={DEMO_TABS_ID} tabKey={tab} tabId={DEMO_TABS.find((item) => item.key === tab)?.id}>
            <Stack gap={2}>
              <Text>The panel of the {tab} tab (TabPanel labels it by its tab).</Text>
            </Stack>
          </TabPanel>
        </Stack>
      </PrimaryCard>
      <PrimaryCard id="cardTextLink" title="Text Link" description="An in-app link in running text or under a field (Forgot Password?).">
        <Row gap={4}>
          <TextLink id="lnkDashboard" to="/">Go To Dashboard</TextLink>
          <TextLink id="lnkComponents" to="/components">Component Library</TextLink>
        </Row>
      </PrimaryCard>
      <PrimaryCard id="cardMenuDropdown" title="Menu Dropdown" description="A small action menu (WAI-ARIA menu button): render gets the trigger props, items may have an icon, a danger tone or be disabled, header adds a top block, align picks the side.">
        <Row gap={3}>
          <MenuDropdown id="menuBranchRight" items={menuItems} render={(props) => <IconButton id="ibtnBranchActions" label="Branch Actions" icon={<Icon as={MoreHorizontal} />} {...props} />} />
          <MenuDropdown
            id="menuBranchLeft"
            align="left"
            header={<Stack gap={0}><Text weight="semibold">Springfield Branch 1</Text><Text size="xs" tone="muted">BR-101</Text></Stack>}
            items={menuItems}
            render={(props) => <Button id="btnBranchMenu" variant="outline" {...props}>Open Menu With Header</Button>}
          />
        </Row>
      </PrimaryCard>
      <PrimaryCard id="cardTooltips" title="Tooltip" description="The one tooltip (never a native title): a label or hint on a focusable control. side flips when there is no room; delay is the hover wait (keyboard focus opens it at once).">
        <Row wrap gap={2}>
          {SIDES.map((side) => (
            <Tooltip key={side} side={side} content={`Opens On The ${toPascalCase(side)}`}>
              <Button id={`btnTooltip${toPascalCase(side)}`} variant="outline">{toPascalCase(side)}</Button>
            </Tooltip>
          ))}
          <Tooltip delay={0} content="No delay: opens at once.">
            <Button id="btnTooltipNoDelay" variant="ghost" startIcon={<Icon as={Info} />}>No Delay</Button>
          </Tooltip>
          <Tooltip side="bottom" content="A longer hint wraps inside the bubble, which is at most 18 rem wide, so the text stays readable.">
            <Button id="btnTooltipLongHint" variant="ghost">Long Hint</Button>
          </Tooltip>
        </Row>
      </PrimaryCard>
    </Stack>
  )
  //#endregion
}
