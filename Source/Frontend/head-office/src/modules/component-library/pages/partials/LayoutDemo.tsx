import { useState } from 'react'
import { Pencil, RotateCcw } from '@app/components/icons/fontAwesome'
import { Select } from '@app/components/formControls'
import { Divider, FilterAction, FilterBar, FullRow, Grid, Heading, Row, Show, Stack, Text } from '@app/components/layout'
import { Badge, Button, Icon, IconButton, PrimaryCard, SecondaryCard, TertiaryCard } from '@app/components/ui'
import { BRANCH_OPTIONS, STATUS_OPTIONS } from '../../utils/componentLibraryUtils'

const TEXT_TONES = ['default', 'muted', 'subtle', 'primary', 'success', 'danger'] as const
const TEXT_SIZES = ['xs', 'sm', 'md', 'lg'] as const

/** The layout primitives (Stack, Row, Grid, Text, Heading, Divider, Show, FilterBar) and the three card levels (F-28). */
export default function LayoutDemo() {
  //#region States
  const [showDetails, setShowDetails] = useState(true)
  const [branch, setBranch] = useState<string | null>(null)
  const [status, setStatus] = useState<string | null>(null)
  //#endregion

  //#region Render
  return (
    <Stack gap={4}>
      <PrimaryCard id="cardCardLevels" title="Card Levels (F-28)" description="PrimaryCard holds a whole section, SecondaryCard a group inside it, TertiaryCard one item inside that. Never a primary card inside another card." actions={<Badge tone="primary">Primary</Badge>}
        footer={<Text tone="muted" size="xs">A footer line of the primary card.</Text>}>
        <SecondaryCard id="cardSecondaryDemo" title="Secondary Card" description="A group inside the primary card." actions={<IconButton id="ibtnEditGroup" size="sm" label="Edit Group" icon={<Icon as={Pencil} />} />}>
          <Grid cols={3} gap={3}>
            <TertiaryCard id="cardTertiaryOne" title="Tertiary Card">One item of the group.</TertiaryCard>
            <TertiaryCard id="cardTertiaryTwo" title="With Description" description="A muted line under the title.">Second item.</TertiaryCard>
            <TertiaryCard id="cardTertiaryThree">A tertiary card without a header.</TertiaryCard>
          </Grid>
        </SecondaryCard>
      </PrimaryCard>
      <PrimaryCard id="cardFlush" title="Flush Card" description="flush removes the body padding, for a list or table that fills the card." flush>
        <Stack gap={0}>
          <Divider />
          <Text>Content that runs to the card edges.</Text>
        </Stack>
      </PrimaryCard>
      <PrimaryCard id="cardTypography" title="Text And Heading" description="Pages never style text themselves: Text (size, tone, weight, mono, breakWords) and Heading (levels 1 to 4).">
        <Grid cols={2} gap={4}>
          <Stack gap={2}>
            {TEXT_TONES.map((tone) => <Text key={tone} tone={tone}>Text tone {tone}</Text>)}
            {TEXT_SIZES.map((size) => <Text key={size} size={size} weight="semibold">Text size {size}, semibold</Text>)}
            <Text mono>Mono: PV-10001</Text>
            <Text breakWords>breakWords: averyveryverylongemailaddress.withoutspaces@example-sample-company.com</Text>
          </Stack>
          <Stack gap={2}>
            <Heading level={1}>Heading Level 1</Heading>
            <Heading level={2}>Heading Level 2</Heading>
            <Heading level={3}>Heading Level 3</Heading>
            <Heading level={4}>Heading Level 4</Heading>
          </Stack>
        </Grid>
      </PrimaryCard>
      <PrimaryCard id="cardPrimitives" title="Stack, Row, Grid, Divider And Show" description="Stack (vertical, gap, align, justify), Row (horizontal, wrap), Grid (cols 1 to 4, kpi, cards-3, kpi-5, 2-1) with FullRow, Divider with or without a label, Show for a condition.">
        <Stack gap={4}>
          <Row justify="between" wrap>
            <Text weight="medium">Row justify between</Text>
            <Row gap={2}><Badge>One</Badge><Badge>Two</Badge><Badge>Three</Badge></Row>
          </Row>
          <Divider label="Grid Cols 4" />
          <Grid cols={4} gap={3}>
            {['One', 'Two', 'Three', 'Four'].map((label) => <TertiaryCard key={label}>{label}</TertiaryCard>)}
            <FullRow><TertiaryCard>FullRow spans the whole grid row.</TertiaryCard></FullRow>
          </Grid>
          <Divider label="Grid Cols 2-1" />
          <Grid cols="2-1" gap={3}>
            <TertiaryCard>Two thirds</TertiaryCard>
            <TertiaryCard>One third</TertiaryCard>
          </Grid>
          <Divider />
          <Row gap={2}>
            <Button id="btnToggleDetails" size="sm" variant="outline" onClick={() => { setShowDetails((value) => !value) }}>{showDetails ? 'Hide Details' : 'Show Details'}</Button>
            <Show when={showDetails} fallback={<Text tone="muted">The details are hidden (fallback).</Text>}>
              <Text>The details are shown.</Text>
            </Show>
          </Row>
        </Stack>
      </PrimaryCard>
      <PrimaryCard id="cardFilterBar" title="Filter Bar" description="The filter row of a list: controls three to a row, FilterAction lines a button up with the fields. On a page with a primary table it moves into the table panel.">
        <FilterBar>
          <Select id="filterBranch" label="Branch" placeholder="Select branch" options={BRANCH_OPTIONS} value={branch} onChange={setBranch} />
          <Select id="filterStatus" label="Status" placeholder="Select status" options={STATUS_OPTIONS} value={status} onChange={setStatus} searchable={false} />
          <FilterAction>
            <Button id="btnResetFilters" variant="outline" startIcon={<Icon as={RotateCcw} />} onClick={() => { setBranch(null); setStatus(null) }}>Reset</Button>
          </FilterAction>
        </FilterBar>
      </PrimaryCard>
    </Stack>
  )
  //#endregion
}
