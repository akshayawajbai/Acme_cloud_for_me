import { useState } from 'react'
import { ArrowRight, Bell, Download, Pencil, Plus, Save, Settings, Trash2, X } from '@app/components/icons/fontAwesome'
import { BUTTON_PRESETS, CommonButton, CommonIconButton } from '@app/components/buttons'
import { Row, Stack, Text } from '@app/components/layout'
import { Button, Icon, IconButton, PrimaryCard, type ButtonSize, type ButtonVariant } from '@app/components/ui'
import { toPascalCase } from '@app/utilities/valueConvert'

const VARIANTS: ButtonVariant[] = ['primary', 'secondary', 'outline', 'ghost', 'danger', 'success', 'warning', 'info']
const SIZES: { size: ButtonSize; label: string }[] = [{ size: 'xs', label: 'Extra Small' }, { size: 'sm', label: 'Small' }, { size: 'md', label: 'Medium' }, { size: 'lg', label: 'Large' }]
const ICON_TONES = ['neutral', 'primary', 'success', 'warning', 'info', 'danger'] as const

/** Button, IconButton and the named buttons of `@app/components/buttons`. */
export default function ButtonsDemo() {
  //#region States
  const [saving, setSaving] = useState(false)
  //#endregion

  //#region Handlers
  const handleSave = () => {
    setSaving(true)
    window.setTimeout(() => { setSaving(false) }, 1500)
  }
  //#endregion

  //#region Render
  return (
    <Stack gap={4}>
      <PrimaryCard id="cardButtonVariants" title="Button Variants" description="The one button. Primary for the main action of a screen, outline for Cancel, danger for a deletion, ghost for a quiet toolbar action.">
        <Row wrap gap={2}>
          {VARIANTS.map((variant) => <Button key={variant} id={`btnVariant${toPascalCase(variant)}`} variant={variant}>{toPascalCase(variant)}</Button>)}
        </Row>
      </PrimaryCard>
      <PrimaryCard id="cardButtonSizes" title="Button Sizes" description="xs 28 px, sm 32 px, md 36 px (default), lg 44 px (the Save / Cancel bar of a form page).">
        <Row wrap gap={2} align="center">
          {SIZES.map(({ size, label }) => <Button key={size} id={`btnSize${toPascalCase(size)}`} size={size}>{label}</Button>)}
        </Row>
      </PrimaryCard>
      <PrimaryCard id="cardButtonStates" title="Icons, Loading, Disabled And Full Width" description="startIcon / endIcon, loading while a call runs (F-13: it disables the button and shows the spinner), disabled, fullWidth for a narrow card.">
        <Stack gap={3}>
          <Row wrap gap={2}>
            <Button id="btnAddBranch" startIcon={<Icon as={Plus} />}>Add Branch</Button>
            <Button id="btnNextStep" variant="outline" endIcon={<Icon as={ArrowRight} />}>Next Step</Button>
            <Button id="btnSaveDemo" startIcon={<Icon as={Save} />} loading={saving} onClick={handleSave}>Save</Button>
            <Button id="btnLoadingDemo" variant="secondary" loading>Loading</Button>
            <Button id="btnDisabledDemo" disabled>Disabled</Button>
            <Button id="btnDeleteDemo" variant="danger" startIcon={<Icon as={Trash2} />} disabled>Delete</Button>
          </Row>
          <Button id="btnFullWidthDemo" fullWidth variant="outline" startIcon={<Icon as={Download} />}>Download Report</Button>
        </Stack>
      </PrimaryCard>
      <PrimaryCard id="cardIconButtons" title="Icon Buttons" description="An icon-only control: label is its accessible name and its tooltip. Sizes xs to lg, six tones, a corner badge count.">
        <Stack gap={3}>
          <Row wrap gap={2}>
            {SIZES.map(({ size, label }) => <IconButton key={size} id={`ibtnSize${toPascalCase(size)}`} size={size} label={`Settings ${label}`} icon={<Icon as={Settings} />} />)}
          </Row>
          <Row wrap gap={2}>
            {ICON_TONES.map((tone) => <IconButton key={tone} id={`ibtnTone${toPascalCase(tone)}`} tone={tone} label={`Edit ${toPascalCase(tone)}`} icon={<Icon as={Pencil} />} />)}
          </Row>
          <Row wrap gap={2}>
            <IconButton id="ibtnNotifications" label="Notifications, 3 Unread" badge={3} icon={<Icon as={Bell} />} />
            <IconButton id="ibtnNotificationsMany" label="Notifications, 120 Unread" badge={120} icon={<Icon as={Bell} />} />
            <IconButton id="ibtnDisabledDemo" label="Delete" tone="danger" disabled icon={<Icon as={Trash2} />} />
          </Row>
        </Stack>
      </PrimaryCard>
      <PrimaryCard id="cardCommonButtons" title="Named Buttons Of The Form Controls" description="CommonButton (Button with iconLeft), CommonIconButton (icon by AppIcon name) and BUTTON_PRESETS (cancel = outline, delete = danger).">
        <Stack gap={2}>
          <Row wrap gap={2}>
            <CommonButton id="btnCommonSave" iconLeft={<Icon as={Save} />}>Save</CommonButton>
            <CommonButton id="btnCommonCancel" {...BUTTON_PRESETS.cancel} iconLeft={<Icon as={X} />}>Cancel</CommonButton>
            <CommonButton id="btnCommonDelete" {...BUTTON_PRESETS.delete} iconLeft={<Icon as={Trash2} />}>Delete</CommonButton>
            <CommonIconButton id="ibtnCommonRefresh" iconName="refreshCw" aria-label="Refresh" />
            <CommonIconButton id="ibtnCommonDownload" iconName="download" aria-label="Download" tone="primary" />
          </Row>
          <Text tone="muted">Pages use Button and IconButton; the named buttons serve the dialogs of the form controls.</Text>
        </Stack>
      </PrimaryCard>
    </Stack>
  )
  //#endregion
}
