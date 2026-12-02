import { useState } from 'react'
import { Plus, Search } from '@app/components/icons/fontAwesome'
import { notify } from '@app/components/feedback'
import { Grid, Row, Stack, Text } from '@app/components/layout'
import { Alert, Avatar, Badge, BlockingLoader, Button, EmptyState, Icon, PageSpinner, PrimaryCard, ProgressBar, SecondaryCard, Skeleton, Spinner, Stepper, type BadgeTone } from '@app/components/ui'
import { toPascalCase } from '@app/utilities/valueConvert'
import { SAMPLE_RESULTS, STEPS } from '../../utils/componentLibraryUtils'

const PAGE_TITLE = 'Component Library'
const BADGE_TONES: BadgeTone[] = ['neutral', 'primary', 'success', 'warning', 'danger', 'info', 'gold']

/** Badge, Alert, Avatar, ProgressBar, Stepper, the shared loaders (F-13), EmptyState and the toasts of `notify` (F-11). */
export default function FeedbackDemo() {
  //#region States
  const [step, setStep] = useState(1)
  const [blocking, setBlocking] = useState(false)
  //#endregion

  //#region Handlers
  const handleBlocking = () => {
    setBlocking(true)
    window.setTimeout(() => { setBlocking(false) }, 1500)
  }
  //#endregion

  //#region Render
  return (
    <Stack gap={4}>
      <PrimaryCard id="cardBadges" title="Badge" description="A short status or count beside a name. Seven tones; dot adds a status dot.">
        <Stack gap={2}>
          <Row wrap gap={2}>{BADGE_TONES.map((tone) => <Badge key={tone} tone={tone}>{toPascalCase(tone)}</Badge>)}</Row>
          <Row wrap gap={2}>{BADGE_TONES.map((tone) => <Badge key={tone} tone={tone} dot>{toPascalCase(tone)}</Badge>)}</Row>
        </Stack>
      </PrimaryCard>
      <PrimaryCard id="cardAlerts" title="Alert" description="A message inside the page: a failed load (danger, titled with the page title and holding errorMessage(error)), a note, a warning.">
        <Grid cols={2} gap={3}>
          <Alert tone="info" title="Information">The report is generated every night.</Alert>
          <Alert tone="success" title="Success">The import finished without errors.</Alert>
          <Alert tone="warning" title="Warning">The fiscal year closes in three days.</Alert>
          <Alert tone="danger" title={PAGE_TITLE}>Could Not Load The Branches.</Alert>
          <Alert tone="info">An alert without a title.</Alert>
          <Alert tone="warning" title="Title Only" />
        </Grid>
      </PrimaryCard>
      <Grid cols={2}>
        <PrimaryCard id="cardAvatars" title="Avatar" description="A person: the photo when there is one (src), otherwise the initials. Sizes sm, md, lg.">
          <Row gap={3}>
            <Avatar name="Alex Sample" size="sm" />
            <Avatar name="Jordan Example" size="md" />
            <Avatar name="Taylor Demo" size="lg" />
            <Avatar name="Brand Mark" src="/assets/favicon.svg" size="lg" />
          </Row>
        </PrimaryCard>
        <PrimaryCard id="cardProgress" title="Progress Bar" description="How far a known amount of work is done. label, showValue, max and four tones.">
          <Stack gap={3}>
            <ProgressBar value={35} label="Upload" showValue />
            <ProgressBar value={80} tone="success" label="Budget Used" showValue />
            <ProgressBar value={6} max={8} tone="warning" label="Steps (6 Of 8)" showValue />
            <ProgressBar value={95} tone="danger" />
          </Stack>
        </PrimaryCard>
      </Grid>
      <PrimaryCard id="cardStepper" title="Stepper" description="Where the person is in a multi-step form or wizard (current is zero-based)." actions={
        <Row gap={2}>
          <Button id="btnStepBack" size="sm" variant="outline" disabled={step === 0} onClick={() => { setStep((value) => value - 1) }}>Back</Button>
          <Button id="btnStepNext" size="sm" disabled={step === STEPS.length - 1} onClick={() => { setStep((value) => value + 1) }}>Next</Button>
        </Row>
      }>
        <Stepper steps={STEPS} current={step} />
      </PrimaryCard>
      <PrimaryCard id="cardLoaders" title="Shared Loaders (F-13)" description="Never a custom spinner or a Loading text. Spinner inline, Skeleton for cards and tiles, PageSpinner for a page, BlockingLoader over the whole page for a long call.">
        <Grid cols={3} gap={3}>
          <SecondaryCard title="Spinner"><Row gap={3}><Spinner /><Spinner label="Loading Branches" /></Row></SecondaryCard>
          <SecondaryCard title="Skeleton">
            <Stack gap={2}>
              <Skeleton />
              <Skeleton width="md" />
              <Skeleton width="sm" height="md" />
              <Skeleton height="lg" />
            </Stack>
          </SecondaryCard>
          <SecondaryCard title="Page Spinner"><PageSpinner /></SecondaryCard>
        </Grid>
        <Row gap={2}>
          <Button id="btnShowBlockingLoader" variant="outline" onClick={handleBlocking}>Show Blocking Loader</Button>
          <Text tone="muted">Covers the page for 1.5 seconds.</Text>
        </Row>
        {blocking && <BlockingLoader label="Sending Vouchers" />}
      </PrimaryCard>
      <PrimaryCard id="cardEmptyStates" title="Empty State" description="A list or card with nothing to show: a title, an optional description, icon and action; compact inside a small card.">
        <Grid cols={3} gap={3}>
          <SecondaryCard><EmptyState title="No Branches Yet" /></SecondaryCard>
          <SecondaryCard><EmptyState title="No Results" description="No branch matches the search." icon={<Icon as={Search} size="lg" />} /></SecondaryCard>
          <SecondaryCard><EmptyState compact title="No Vouchers" description="Add the first voucher." action={<Button id="btnEmptyAddVoucher" size="sm" startIcon={<Icon as={Plus} />}>Add Voucher</Button>} /></SecondaryCard>
        </Grid>
      </PrimaryCard>
      <PrimaryCard id="cardToasts" title="Toasts (F-11)" description="The page title as the toast title and the API's statusMessage unchanged. notify.result after a call (type from the status code), notify.failure after a failed one.">
        <Stack gap={3}>
          <Row wrap gap={2}>
            <Button id="btnToastResultSaved" variant="success" onClick={() => { notify.result(PAGE_TITLE, SAMPLE_RESULTS.saved) }}>Result 200</Button>
            <Button id="btnToastResultRefused" variant="warning" onClick={() => { notify.result(PAGE_TITLE, SAMPLE_RESULTS.refused) }}>Result 400</Button>
            <Button id="btnToastResultFailed" variant="danger" onClick={() => { notify.result(PAGE_TITLE, SAMPLE_RESULTS.failed) }}>Result 500</Button>
            <Button id="btnToastFailure" variant="outline" onClick={() => { notify.failure(PAGE_TITLE, new Error('Network Error')) }}>Failure (No Answer)</Button>
          </Row>
          <Row wrap gap={2}>
            <Button id="btnToastSuccess" variant="ghost" onClick={() => { notify.success(PAGE_TITLE, SAMPLE_RESULTS.saved.statusMessage) }}>Success</Button>
            <Button id="btnToastInfo" variant="ghost" onClick={() => { notify.info(PAGE_TITLE, 'Sample Information Message.') }}>Info</Button>
            <Button id="btnToastWarning" variant="ghost" onClick={() => { notify.warning(PAGE_TITLE, 'Sample Warning Message.') }}>Warning</Button>
            <Button id="btnToastError" variant="ghost" onClick={() => { notify.error(PAGE_TITLE, SAMPLE_RESULTS.failed.statusMessage) }}>Error</Button>
          </Row>
          <Text tone="muted">A refused submit calls notify.error(pageTitle, collectFieldErrorMessages(errors)): no toast, the first invalid field is focused (see the form tabs).</Text>
        </Stack>
      </PrimaryCard>
    </Stack>
  )
  //#endregion
}
