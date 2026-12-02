import { useMemo, useState } from 'react'
import type { ColumnDef } from '@tanstack/react-table'
import { Ban, CircleCheck, Save, X } from '@app/components/icons/fontAwesome'
import { errorMessage } from '@app/api/unwrapEnvelope'
import { ALL_ROWS_PAGE_SIZE, DataTable } from '@app/components/dataTable'
import { notify } from '@app/components/feedback'
import { FormActions, FormPanel, FormPanelSection, RadioGroup, Select } from '@app/components/formControls'
import { Grid, PageHeader, Row, Show, Stack, Text } from '@app/components/layout'
import { Alert, Button, Icon } from '@app/components/ui'
import { useHasRight } from '@app/hooks/useFeatureAccess'
import { useUnsavedChangesGuard } from '@app/hooks/useUnsavedChangesGuard'
import { idToText, toPositiveInt } from '@app/utilities/valueConvert'
import { useMenuRights, useRightsByRole, useRightsRoles, useSaveRightsByRole } from '../hooks/useUserRights'
import type { RightsState, RightsTableRow } from '../types/UserRights.types'
import { ACCESS_CHOICES, buildRightsRows, isRightsChanged, isRowLocked, rowLevel, setAllRows, setRowLevel, toAccessLevel, toRightsRoleOptions, toRightsSaveInput, toRightsState } from '../utils/userRightsUtils'
import { validateRightsSave } from '../validators/UserRights.validator'

const PAGE_TITLE = 'User Rights'

/** The menu page whose rights this page saves. */
const USER_RIGHTS_MENU = 'User.UserRights'

/**
 * User Rights: pick a role, then set its access in one table of the menu tree the database holds, Module > Sub Module > Activity (`acme_menu`,
 * `acme_menu_right`): a module is Read/Write or Deny, a page Read/Write, Read Only or Deny, an activity (Add, Edit, Delete ...) Read/Write or Deny.
 * A denied module shows its pages and activities as Deny, and a page that is not Read/Write shows its activities as Deny, all locked (a preview: the
 * API decides). Save sends every module and page with its level and the allowed activities (`UserRights/SaveRightsByRole`); the role's users get the
 * new menu and rights at their next sign-in.
 */
export default function UserRightsPage() {
  //#region Hooks
  const roles = useRightsRoles()
  const menuRights = useMenuRights()
  const saveRights = useSaveRightsByRole()
  const canSave = useHasRight(USER_RIGHTS_MENU, 'Save')
  //#endregion

  //#region States
  const [roleValue, setRoleValue] = useState<string | null>(null)
  /** The rights on screen once the user changed one (null: the role's stored rights). */
  const [edited, setEdited] = useState<RightsState | null>(null)
  //#endregion

  //#region Functions
  // The first role is shown until the user picks another (the rights of a role are what the page is for).
  const roleOptions = useMemo(() => toRightsRoleOptions(roles.data ?? []), [roles.data])
  const selectedRole = roleValue ?? roleOptions[0]?.value ?? null
  const roleId = toPositiveInt(selectedRole)
  const held = useRightsByRole(roleId)
  const rows = useMemo(() => buildRightsRows(menuRights.data), [menuRights.data])
  const stored = useMemo(() => toRightsState(held.data), [held.data])
  const current = edited ?? stored
  const dirty = isRightsChanged(rows, stored, current)
  const loadError = roles.error ?? menuRights.error ?? held.error
  const guard = useUnsavedChangesGuard({ dirty, submitting: saveRights.isPending })
  //#endregion

  //#region Handlers
  const handleRoleChange = (value: string | null) => {
    setRoleValue(value)
    setEdited(null)
  }

  const handleSave = async () => {
    if (roleId === undefined) return
    const input = toRightsSaveInput(roleId, rows, current)
    const refused = validateRightsSave(input.menuRightIds)
    if (refused) {
      notify.error(PAGE_TITLE, refused)
      return
    }
    try {
      notify.result(PAGE_TITLE, await saveRights.mutateAsync(input))
      setEdited(null)
    } catch (e) {
      notify.failure(PAGE_TITLE, e)
    }
  }
  //#endregion

  //#region Columns
  const columns = useMemo<ColumnDef<RightsTableRow>[]>(() => [
    { accessorKey: 'serialNo', header: 'S.No', enableSorting: false },
    { accessorKey: 'module', header: 'Module', enableSorting: false },
    { accessorKey: 'subModule', header: 'Sub Module', enableSorting: false },
    { accessorKey: 'activity', header: 'Activity', enableSorting: false },
    {
      id: 'access',
      header: 'Access Rights',
      enableSorting: false,
      enableHiding: false,
      cell: ({ row }) => (
        <RadioGroup
          id={row.original.controlId}
          label={`Access Rights Of ${row.original.module || row.original.subModule || row.original.activity}`}
          hideLabel
          direction="horizontal"
          options={[...ACCESS_CHOICES[row.original.kind]]}
          value={idToText(rowLevel(row.original, current))}
          disabled={!canSave || isRowLocked(row.original, current)}
          onValueChange={(value) => { setEdited(setRowLevel(row.original, toAccessLevel(value), current)) }}
        />
      ),
    },
  ], [canSave, current])
  //#endregion

  //#region Render
  // One card for the whole page, as the form pages: the title band (with Read/Write All and Deny All), the role and the rights table, and Save / Cancel as its footer.
  const roleChosen = roleId !== undefined
  return (
    <Stack gap={4}>
      <PageHeader
        title={PAGE_TITLE}
        actions={canSave && roleChosen ? (
          <Row gap={2} wrap>
            <Button id="btnReadWriteAll" variant="outline" size="sm" startIcon={<Icon as={CircleCheck} />} disabled={rows.length === 0} onClick={() => { setEdited(setAllRows(rows, true)) }}>Read/Write All</Button>
            <Button id="btnDenyAll" variant="outline" size="sm" startIcon={<Icon as={Ban} />} disabled={rows.length === 0} onClick={() => { setEdited(setAllRows(rows, false)) }}>Deny All</Button>
          </Row>
        ) : undefined}
      />
      <Show when={loadError}>
        <Alert tone="danger" title={PAGE_TITLE}>{loadError ? errorMessage(loadError) : ''}</Alert>
      </Show>
      <FormPanel
        footer={roleChosen && canSave ? (
          <FormActions>
            <Button id="btnSaveUserRights" variant="primary" startIcon={<Icon as={Save} />} loading={saveRights.isPending} disabled={!dirty} onClick={() => { void handleSave() }}>Save</Button>
            <Button id="btnCancelUserRights" variant="outline" startIcon={<Icon as={X} />} disabled={!dirty} onClick={() => { setEdited(null) }}>Cancel</Button>
          </FormActions>
        ) : undefined}
      >
        <FormPanelSection id="sectionAccessRights" title="Access Rights" description="Set what the role may open and do. Its users get the new menu at their next sign-in.">
          <Grid cols={3}>
            <Select id="ddlRole" label="Role" placeholder="Select role" options={roleOptions} value={selectedRole} onChange={handleRoleChange} clearable={false} disabled={roles.isLoading} />
          </Grid>
          <Show when={roleChosen}>
            <DataTable
              id="tblUserRights"
              columns={columns}
              data={rows}
              getRowId={(row) => row.key}
              loading={held.isLoading || held.isFetching || menuRights.isLoading}
              searchable={false}
              columnMenu={false}
              embedded
              initialPageSize={ALL_ROWS_PAGE_SIZE}
              emptyTitle="No Menus"
            />
            <Show when={!canSave}>
              <Text tone="muted" size="sm">You can view these rights, but your role cannot change them.</Text>
            </Show>
          </Show>
        </FormPanelSection>
      </FormPanel>
      {guard}
    </Stack>
  )
  //#endregion
}
