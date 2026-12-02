import * as AppIcons from '@app/components/icons/fontAwesome'
import { AppIcon, type AppIconName } from '@app/components/icons'
import { Grid, Row, Stack, Text } from '@app/components/layout'
import { Icon, PrimaryCard, TertiaryCard } from '@app/components/ui'

const ICON_SIZES = ['xs', 'sm', 'md', 'lg', 'xl'] as const
const APP_ICON_SIZES = ['xs', 'sm', 'md', 'lg'] as const
const APP_ICON_SAMPLES: AppIconName[] = ['calendar', 'clock', 'upload', 'download', 'search', 'eye', 'trash2', 'check', 'alertCircle', 'palette']

/** Every icon of the shared set (`@app/components/icons/fontAwesome`), by its export name, in alphabetical order. */
const ICON_SET = Object.entries(AppIcons).sort(([a], [b]) => a.localeCompare(b))

/** The shared icon set, the `Icon` sizes and the `AppIcon` of the form controls. */
export default function IconsDemo() {
  //#region Render
  return (
    <Stack gap={4}>
      <PrimaryCard id="cardIconSizes" title="Icon Sizes" description="Icon draws any icon of the set on one size scale (xs to xl); label makes an icon that carries meaning on its own readable, otherwise it is hidden from screen readers.">
        <Row gap={4} align="end">
          {ICON_SIZES.map((size) => (
            <Stack key={size} gap={1} align="center">
              <Icon as={AppIcons.Building} size={size} label={`Building ${size}`} />
              <Text size="xs" tone="muted">{size}</Text>
            </Stack>
          ))}
        </Row>
      </PrimaryCard>
      <PrimaryCard id="cardAppIcons" title="App Icon (Form Controls)" description="AppIcon names an icon of the form controls by name (AppIconName) and sizes it by a preset or pixels.">
        <Stack gap={3}>
          {APP_ICON_SIZES.map((size) => (
            <Row key={size} gap={3}>
              <Text size="xs" tone="muted">{size}</Text>
              {APP_ICON_SAMPLES.map((name) => <AppIcon key={name} name={name} size={size} />)}
            </Row>
          ))}
        </Stack>
      </PrimaryCard>
      <PrimaryCard id="cardIconSet" title="Icon Set" description={`All ${String(ICON_SET.length)} icons exported by @app/components/icons/fontAwesome. Import one by its name: import { Building } from '@app/components/icons/fontAwesome'. A missing icon is added there, never imported from the icon library in a page.`}>
        <Grid cols="kpi-5" gap={2}>
          {ICON_SET.map(([name, Glyph]) => (
            <TertiaryCard key={name}>
              <Row gap={2}>
                <Icon as={Glyph} size="md" />
                <Text size="xs" mono breakWords>{name}</Text>
              </Row>
            </TertiaryCard>
          ))}
        </Grid>
      </PrimaryCard>
    </Stack>
  )
  //#endregion
}
