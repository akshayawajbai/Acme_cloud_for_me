import { Hammer } from '@app/components/icons/fontAwesome'
import { PageHeader, Stack, WelcomeBanner } from '@app/components/layout'
import { EmptyState, Icon, PrimaryCard } from '@app/components/ui'
import { appConfig } from '@app/config/app.config'

const PAGE_TITLE = 'Dashboard'

/** The home page of the portal: the welcome strip and a "Coming Soon" card until the portal's first module is built. */
export default function DashboardPage() {
  //#region Render
  return (
    <Stack gap={6}>
      <PageHeader title={PAGE_TITLE} />
      <WelcomeBanner description={`The ${appConfig.moduleTitle} portal of ${appConfig.appName}.`} />
      <PrimaryCard>
        <EmptyState icon={<Icon as={Hammer} size="lg" />} title="Coming Soon" description="The screens of this portal are being built." />
      </PrimaryCard>
    </Stack>
  )
  //#endregion
}
