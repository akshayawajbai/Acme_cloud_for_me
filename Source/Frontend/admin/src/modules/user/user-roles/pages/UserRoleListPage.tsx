import { useMemo, useState } from 'react'
import type { ColumnDef } from '@tanstack/react-table'
import { Pencil, Plus, Trash2 } from '@app/components/icons/fontAwesome'
import { errorMessage } from '@app/api/unwrapEnvelope'
import { notify } from '@app/components/feedback'
import { DataTable, actionsColumn } from '@app/components/dataTable'
import { PageHeader, Show, Stack } from '@app/components/layout'
import { Button, ConfirmDialog, Icon } from '@app/components/ui'
import { useHasRight } from '@app/hooks/useFeatureAccess'
import { useDeleteUserRole, useUserRoles } from '../hooks/useUserRoles'
import type { UserRoleRow } from '../types/UserRole.types'
import { USER_ROLE_MENU_CODE } from '../utils/userRoleUtils'
import { UserRoleFormModal } from './partials/UserRoleFormModal'

const PAGE_TITLE = 'User Role'

/**
 * The role list (legacy `RoleView.aspx`, `Role/GetRoles`): Role Name, with Add, Edit (rename) and Delete. Admin and Branch Admin rows are locked
 * (`isLocked`): Edit and Delete are disabled for them, and the API refuses them anyway. A role still used by users or rights cannot be deleted (the
 * API's message).
 */
export default function UserRoleListPage() {
  //#region Hooks
  const roles = useUserRoles()
  const deleteRole = useDeleteUserRole()
  // The buttons the role may use (the API checks each right again).
  const canAdd = useHasRight(USER_ROLE_MENU_CODE, 'Add')
  const canEdit = useHasRight(USER_ROLE_MENU_CODE, 'Edit')
  const canDelete = useHasRight(USER_ROLE_MENU_CODE, 'Delete')
  //#endregion

  //#region States
  /** The dialog: `null` closed, `{ role: null }` to add, `{ role }` to rename. */
  const [editing, setEditing] = useState<{ role: UserRoleRow | null } | null>(null)
  const [toDelete, setToDelete] = useState<UserRoleRow | null>(null)
  //#endregion

  //#region Handlers
  const handleDelete = async () => {
    if (!toDelete) return
    try {
      notify.result(PAGE_TITLE, await deleteRole.mutateAsync(toDelete.roleId))
    } catch (e) {
      notify.failure(PAGE_TITLE, e)
    } finally {
      setToDelete(null)
    }
  }
  //#endregion

  //#region Columns
  const columns = useMemo<ColumnDef<UserRoleRow>[]>(() => [
    actionsColumn<UserRoleRow>((row) => [
      ...(canEdit ? [{ key: 'edit', id: 'menuItemEditUserRole', label: 'Edit', icon: <Icon as={Pencil} />, disabled: row.isLocked, onSelect: () => { setEditing({ role: row }) } },] : []),
      ...(canDelete ? [{ key: 'delete', id: 'menuItemDeleteUserRole', label: 'Delete', icon: <Icon as={Trash2} />, tone: 'danger' as const, disabled: row.isLocked, onSelect: () => { setToDelete(row) } },] : []),
    ], (row) => row.roleName),
    { accessorKey: 'roleName', header: 'Role Name' },
  ], [canEdit, canDelete])
  //#endregion

  //#region Render
  return (
    <Stack gap={6}>
      <PageHeader title={PAGE_TITLE} actions={canAdd ? <Button id="btnAddUserRole" startIcon={<Icon as={Plus} />} onClick={() => { setEditing({ role: null }) }}>Add User Role</Button> : undefined} />
      <DataTable
        id="tblUserRoles"
        columns={columns}
        data={roles.data ?? []}
        getRowId={(row) => String(row.roleId)}
        loading={roles.isLoading || roles.isFetching}
        error={roles.error ? errorMessage(roles.error) : null}
        onRetry={() => { void roles.refetch() }}
        exportFileName="UserRoles"
        emptyTitle="No User Roles Yet"
      />
      <Show when={editing}>
        <UserRoleFormModal role={editing?.role ?? null} onClose={() => { setEditing(null) }} />
      </Show>
      <ConfirmDialog id="dlgDeleteUserRole" open={toDelete !== null} tone="danger" title="Delete User Role" message={`Delete ${toDelete?.roleName ?? ''}? This cannot be undone.`} confirmLabel="Delete" loading={deleteRole.isPending} onConfirm={() => { void handleDelete() }} onCancel={() => { setToDelete(null) }} />
    </Stack>
  )
  //#endregion
}
