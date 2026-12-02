import { useState, type ReactNode } from 'react'
import { Bell, Briefcase, CalendarDays, ChartColumn, Columns3, FileText, LayoutDashboard, Map as MapIcon, MessageSquareText, Palette, PencilLine, Play } from '@app/components/icons/fontAwesome'
import { PageHeader, Stack } from '@app/components/layout'
import { Badge, Icon, TabPanel, Tabs, type TabItem } from '@app/components/ui'
import type { LibrarySection } from '../types/ComponentLibrary.types'
import ButtonsDemo from './partials/ButtonsDemo'
import ChartsDemo from './partials/ChartsDemo'
import ContentDemo from './partials/ContentDemo'
import DataTableDemo from './partials/DataTableDemo'
import DialogsDemo from './partials/DialogsDemo'
import FeedbackDemo from './partials/FeedbackDemo'
import IconsDemo from './partials/IconsDemo'
import LayoutDemo from './partials/LayoutDemo'
import NavigationDemo from './partials/NavigationDemo'
import PickerControlsDemo from './partials/PickerControlsDemo'
import TextControlsDemo from './partials/TextControlsDemo'
import WorkspaceDemo from './partials/WorkspaceDemo'

const PAGE_TITLE = 'Component Library'
const TABS_ID = 'tabsComponentLibrary'

/** The tabs of the library, one per component group. */
const SECTIONS: TabItem<LibrarySection>[] = [
  { key: 'buttons', id: 'tabButtons', label: 'Buttons', icon: <Icon as={Play} /> },
  { key: 'feedback', id: 'tabFeedback', label: 'Feedback And Loaders', icon: <Icon as={Bell} /> },
  { key: 'layout', id: 'tabLayout', label: 'Layout And Cards', icon: <Icon as={LayoutDashboard} /> },
  { key: 'navigation', id: 'tabNavigation', label: 'Navigation', icon: <Icon as={MapIcon} /> },
  { key: 'dialogs', id: 'tabDialogs', label: 'Dialogs', icon: <Icon as={MessageSquareText} /> },
  { key: 'content', id: 'tabContent', label: 'Content And Print', icon: <Icon as={FileText} /> },
  { key: 'forms', id: 'tabForms', label: 'Text And Choice Fields', icon: <Icon as={PencilLine} /> },
  { key: 'pickers', id: 'tabPickers', label: 'Pickers, Files And Editors', icon: <Icon as={CalendarDays} /> },
  { key: 'tables', id: 'tabTables', label: 'Data Table', icon: <Icon as={Columns3} /> },
  { key: 'charts', id: 'tabCharts', label: 'Charts And Calendar', icon: <Icon as={ChartColumn} /> },
  { key: 'workspace', id: 'tabWorkspace', label: 'Workspace', icon: <Icon as={Briefcase} /> },
  { key: 'icons', id: 'tabIcons', label: 'Icons', icon: <Icon as={Palette} />, badge: <Badge tone="info">Set</Badge> },
]

/** The demo of each tab. */
const DEMOS: Record<LibrarySection, () => ReactNode> = {
  buttons: () => <ButtonsDemo />,
  feedback: () => <FeedbackDemo />,
  layout: () => <LayoutDemo />,
  navigation: () => <NavigationDemo />,
  dialogs: () => <DialogsDemo />,
  content: () => <ContentDemo />,
  forms: () => <TextControlsDemo />,
  pickers: () => <PickerControlsDemo />,
  tables: () => <DataTableDemo />,
  charts: () => <ChartsDemo />,
  workspace: () => <WorkspaceDemo />,
  icons: () => <IconsDemo />,
}

/**
 * The development-only reference of every shared component (frontend-standards F-5): one tab per group, each demo showing the component with its
 * options, so a developer copies from one page. It uses static sample data only (no API). A new or changed shared component gets its demo here.
 */
export default function ComponentLibraryPage() {
  //#region States
  const [section, setSection] = useState<LibrarySection>('buttons')
  //#endregion

  //#region Render
  return (
    <Stack gap={4}>
      <PageHeader id="txtPageTitle" title={PAGE_TITLE} breadcrumbs={[{ label: 'Home', to: '/' }, { label: PAGE_TITLE }]} />
      <Tabs id={TABS_ID} items={SECTIONS} value={section} onChange={setSection} wrap />
      <TabPanel tabsId={TABS_ID} tabKey={section} tabId={SECTIONS.find((item) => item.key === section)?.id}>
        {DEMOS[section]()}
      </TabPanel>
    </Stack>
  )
  //#endregion
}
