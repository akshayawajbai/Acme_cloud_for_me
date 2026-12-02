import { BookOpen, Building, CalendarDays, FileText, Plus, Ticket, Users, Wallet, type AppIconComponent } from '@app/components/icons/fontAwesome'
import { Grid, Stack, StatCard, Text, WelcomeBanner } from '@app/components/layout'
import { Avatar, Button, Icon, PrimaryCard, ProgressBar } from '@app/components/ui'
import { Card, CardCell, CardGrid, CardLink, FigureTile, KpiCard, MetricGrid, PageToolbar, RegisterList, RowList, Section, SectionPanel, SectionRow } from '@app/components/workspace'
import { SAMPLE_METRICS, SAMPLE_REGISTERS, SAMPLE_ROWS } from '../../utils/componentLibraryUtils'

/** The icon of each sample register and metric, by its id. */
const REGISTER_ICONS: Record<string, AppIconComponent> = { Vouchers: Wallet, Receipts: Ticket, Journals: BookOpen }
const METRIC_ICONS: Record<string, AppIconComponent> = { Branches: Building, Employees: Users, OpenVouchers: Wallet }

/** The dashboard and overview pieces (workspace) and the dashboard pieces of the layout group (StatCard, WelcomeBanner). The SectionPanel comes first: like every main panel it takes the page title band. */
export default function WorkspaceDemo() {
  //#region Functions
  const registers = SAMPLE_REGISTERS.map((row) => ({ ...row, icon: <Icon as={REGISTER_ICONS[row.id] ?? FileText} /> }))
  const rows = SAMPLE_ROWS.map((row) => ({ ...row, leading: <Avatar name={row.primary} size="sm" />, action: <CardLink id={`lnkViewEmployee${row.id}`} to="/components">View</CardLink> }))
  //#endregion

  //#region Render
  return (
    <Stack gap={4}>
      <SectionPanel>
        <SectionRow>
          <Section id="secRegisters" title="Section" description="Sections of a read-only overview inside one SectionPanel; SectionRow puts them side by side." icon={<Icon as={FileText} size="lg" />} actions={<CardLink id="lnkSectionAll" to="/components" arrow>View All</CardLink>}>
            <RegisterList id="Registers" rows={registers} />
          </Section>
          <Section id="secStaff" title="Section Row" description="A second section of the same row; on a phone the sections stack." icon={<Icon as={Users} size="lg" />}>
            <RowList id="lstSectionStaff" items={SAMPLE_ROWS} />
          </Section>
        </SectionRow>
      </SectionPanel>
      <PageToolbar id="txtToolbarTitle" caption="Thursday, November 26, 2026" title="Page Toolbar" icon={<Icon as={Building} />} description="The title row of an overview page on a light wash; the primary action at the right." actions={<Button id="btnToolbarAdd" startIcon={<Icon as={Plus} />}>Add Branch</Button>} />
      <WelcomeBanner description="WelcomeBanner: the greeting of a dashboard, with today's date (it reads the signed-in user's first name)." />
      <Grid cols="kpi">
        <StatCard label="Branches" value="40" icon={<Icon as={Building} size="md" />} trend={4} hint="vs last month" />
        <StatCard label="Employees" value="1,284" icon={<Icon as={Users} size="md" />} tone="info" trend={-2} />
        <StatCard id="lnkStatVouchers" label="Open Vouchers" value="18" icon={<Icon as={Wallet} size="md" />} tone="warning" to="/components" />
        <StatCard label="Rejected" value="0" icon={<Icon as={FileText} size="md" />} tone="danger" muted hint="StatCard: tones, trend, hint, to, muted" />
      </Grid>
      <CardGrid>
        <CardCell span="3" stretch>
          <KpiCard id="crdKpiBranches" label="Branches" value="40" icon={<Icon as={Building} size="md" />} actions={<><CardLink id="lnkKpiBranchesAll" to="/components" arrow>View All</CardLink><CardLink id="lnkKpiBranchesAdd" to="/components" primary>Add</CardLink></>} />
        </CardCell>
        <CardCell span="3" stretch>
          <KpiCard id="crdKpiClosed" label="Closed Branches" value="0" zero icon={<Icon as={Building} size="md" />} />
        </CardCell>
        <CardCell span="6" stretch>
          <Grid cols={3} gap={3}>
            <FigureTile id="lnkFigureBranches" label="Branches" value="40" icon={<Icon as={Building} size="md" />} to="/components" hint="in all regions" />
            <FigureTile label="Employees" value="1,284" icon={<Icon as={Users} size="md" />} tone="info" />
            <FigureTile label="Events" value="0" zero icon={<Icon as={CalendarDays} size="md" />} tone="gold" />
          </Grid>
        </CardCell>
        <CardCell span="7">
          <Card id="crdSetup" title="Workspace Card" description="Card: icon or leading, actions, the subtle tone, compact and a footer." icon={<Icon as={FileText} />} actions={<CardLink id="lnkSetupAll" to="/components" arrow description="View all setup steps">View All</CardLink>}
            footer={<><CardLink id="lnkSetupBranches" to="/components">Branches</CardLink><CardLink id="lnkSetupUsers" to="/components">Users</CardLink></>}>
            <ProgressBar value={3} max={5} label="Setup Steps" showValue />
          </Card>
        </CardCell>
        <CardCell span="5">
          <Card id="crdMessage" title="Subtle Card" tone="subtle" compact>
            <Text tone="muted">tone subtle and compact: the one editorial card of a dashboard.</Text>
          </Card>
        </CardCell>
        <CardCell span="12">
          <Card id="crdRecentStaff" title="Row List" description="A short list inside a card: avatar, two lines, a badge and an action.">
            <RowList id="lstRecentStaff" items={rows} />
          </Card>
        </CardCell>
      </CardGrid>
      <PrimaryCard id="cardMetricGrid" title="Metric Grid" description="Related counts as tiles; a tile with a page is a link.">
        <MetricGrid id="grdMetrics" items={SAMPLE_METRICS.map((item) => ({ ...item, icon: <Icon as={METRIC_ICONS[item.id] ?? Wallet} /> }))} />
      </PrimaryCard>
    </Stack>
  )
  //#endregion
}
