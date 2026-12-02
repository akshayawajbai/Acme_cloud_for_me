import { useState } from 'react'
import { Save, X } from '@app/components/icons/fontAwesome'
import { notify } from '@app/components/feedback'
import { Row, Stack, Text } from '@app/components/layout'
import { Button, ConfirmDialog, Icon, Modal, PrimaryCard, UnsavedChangesDialog } from '@app/components/ui'
import { toPascalCase } from '@app/utilities/valueConvert'
import { SAMPLE_RESULTS } from '../../utils/componentLibraryUtils'

const PAGE_TITLE = 'Component Library'
type ModalSize = 'sm' | 'md' | 'lg' | 'xl'
type ConfirmTone = 'primary' | 'warning' | 'danger'
const MODAL_SIZES: { size: ModalSize; label: string }[] = [{ size: 'sm', label: 'Small' }, { size: 'md', label: 'Medium' }, { size: 'lg', label: 'Large' }, { size: 'xl', label: 'Extra Large' }]
const CONFIRMS: { tone: ConfirmTone; label: string; title: string; message: string; confirmLabel: string }[] = [
  { tone: 'primary', label: 'Primary Question', title: 'Approve Voucher', message: 'Approve voucher PV-10001 for payment?', confirmLabel: 'Approve' },
  { tone: 'warning', label: 'Warning Question', title: 'Reset Filters', message: 'The filters you set are cleared.', confirmLabel: 'Reset' },
  { tone: 'danger', label: 'Danger Question', title: 'Delete Branch', message: 'Delete Springfield Branch 1? This cannot be undone.', confirmLabel: 'Delete' },
]

/** Modal (sizes, drawer), ConfirmDialog (three tones, loading) and UnsavedChangesDialog. */
export default function DialogsDemo() {
  //#region States
  const [modalSize, setModalSize] = useState<ModalSize | null>(null)
  const [drawerOpen, setDrawerOpen] = useState(false)
  const [confirmTone, setConfirmTone] = useState<ConfirmTone | null>(null)
  const [confirming, setConfirming] = useState(false)
  const [unsavedOpen, setUnsavedOpen] = useState(false)
  //#endregion

  //#region Functions
  const confirm = CONFIRMS.find((item) => item.tone === confirmTone)
  //#endregion

  //#region Handlers
  /** Confirm runs the action with `loading` on the button, then reports back (F-24). */
  const handleConfirm = () => {
    setConfirming(true)
    window.setTimeout(() => {
      setConfirming(false)
      setConfirmTone(null)
      notify.result(PAGE_TITLE, SAMPLE_RESULTS.saved)
    }, 1000)
  }
  //#endregion

  //#region Render
  return (
    <Stack gap={4}>
      <PrimaryCard id="cardModals" title="Modal" description="A dialog with a title, description, body and footer (Save first, Cancel last in the code: the footer shows them in reading order). It closes only through Close or Cancel; a backdrop click or Escape only highlights it.">
        <Row wrap gap={2}>
          {MODAL_SIZES.map(({ size, label }) => <Button key={size} id={`btnOpenModal${toPascalCase(label)}`} variant="outline" onClick={() => { setModalSize(size) }}>{label} Modal</Button>)}
          <Button id="btnOpenDrawer" variant="outline" onClick={() => { setDrawerOpen(true) }}>Drawer (Placement Right)</Button>
        </Row>
      </PrimaryCard>
      <PrimaryCard id="cardConfirmDialogs" title="Confirm Dialog" description="A yes / no question before an action that cannot be undone (F-24): primary for a plain question, warning for thrown-away work, danger for a deletion. loading on Confirm while the call runs.">
        <Row wrap gap={2}>
          {CONFIRMS.map((item) => <Button key={item.tone} id={`btnConfirm${toPascalCase(item.label)}`} variant={item.tone === 'primary' ? 'outline' : item.tone} onClick={() => { setConfirmTone(item.tone) }}>{item.label}</Button>)}
        </Row>
      </PrimaryCard>
      <PrimaryCard id="cardUnsavedChanges" title="Unsaved Changes Dialog" description="The question useUnsavedChangesGuard asks before a dirty form is left (F-21). A Form with dirty shows it by itself; this is the dialog alone.">
        <Button id="btnOpenUnsavedChanges" variant="outline" onClick={() => { setUnsavedOpen(true) }}>Open Unsaved Changes Dialog</Button>
      </PrimaryCard>
      <Modal
        id="dlgModalDemo"
        open={modalSize !== null}
        size={modalSize ?? 'md'}
        title="Branch Details"
        description="A sample dialog of the component library."
        onClose={() => { setModalSize(null) }}
        footer={
          <>
            <Button id="dlgModalDemoSave" startIcon={<Icon as={Save} />} onClick={() => { setModalSize(null) }}>Save</Button>
            <Button id="dlgModalDemoCancel" variant="outline" startIcon={<Icon as={X} />} onClick={() => { setModalSize(null) }}>Cancel</Button>
          </>
        }
      >
        <Text>The body scrolls when it is taller than the window. Short forms (1 to 3 fields) are dialogs on the list (F-21).</Text>
      </Modal>
      <Modal id="dlgDrawerDemo" open={drawerOpen} placement="right" size="md" title="Voucher Preview" description="placement right makes the modal a side drawer." onClose={() => { setDrawerOpen(false) }}
        footer={<Button id="dlgDrawerDemoCancel" variant="outline" onClick={() => { setDrawerOpen(false) }}>Cancel</Button>}>
        <Text>A drawer keeps the list visible beside it.</Text>
      </Modal>
      <ConfirmDialog
        id="dlgConfirmDemo"
        open={confirm !== undefined}
        tone={confirm?.tone}
        title={confirm?.title ?? ''}
        message={confirm?.message ?? ''}
        confirmLabel={confirm?.confirmLabel}
        loading={confirming}
        onConfirm={handleConfirm}
        onCancel={() => { setConfirmTone(null) }}
      />
      <UnsavedChangesDialog id="dlgDiscardChanges" open={unsavedOpen} onConfirm={() => { setUnsavedOpen(false) }} onCancel={() => { setUnsavedOpen(false) }} />
    </Stack>
  )
  //#endregion
}
