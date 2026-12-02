import { useMemo, useState } from 'react'
import type { ColumnDef } from '@tanstack/react-table'
import { KeyRound, Pencil, Plus, Power, Trash2 } from '@app/components/icons/fontAwesome'
import { useNavigate } from 'react-router-dom'
import { errorMessage, type ApiResult } from '@app/api/unwrapEnvelope'
import { notify } from '@app/components/feedback'
import { DataTable, actionsColumn } from '@app/components/dataTable'
import { PageHeader, Stack } from '@app/components/layout'
import { Badge, Button, ConfirmDialog, Icon } from '@app/components/ui'
import { useHasRight } from '@app/hooks/useFeatureAccess'
import { useDeleteUser, useResetUserPassword, useUpdateUserStatus, useUsers } from '../hooks/useUsers'
import type { UserRow } from '../types/User.types'
import { toEditState, USER_MENU_CODE, USER_PATHS } from '../utils/userUtils'

const PAGE_TITLE = 'User'

/** The row actions that ask first. */
type PendingKind = 'status' | 'reset' | 'delete'

/**
 * The user list (legacy `UserView.aspx`, `User/GetUsers`): Name, User Name, Role, Contact No, Email, Status, with Add, Edit, Activate / Deactivate,
 * Reset Password and Delete. The API does not page this list (the legacy query does not), so the table pages, sorts and searches it in the browser;
 * every refusal (Admin user, active user, no right) is the API's message.
 */
export default function UserListPage() {
  //#region Hooks
  const navigate = useNavigate()
  const users = useUsers()
  const updateStatus = useUpdateUserStatus()
  const resetPassword = useResetUserPassword()
  const deleteUser = useDeleteUser()
  // The buttons the role may use (the API checks each right again).
  const canAdd = useHasRight(USER_MENU_CODE, 'Add')
  const canEdit = useHasRight(USER_MENU_CODE, 'Edit')
  const canStatus = useHasRight(USER_MENU_CODE, 'Status')
  const canReset = useHasRight(USER_MENU_CODE, 'ResetPassword')
  const canDelete = useHasRight(USER_MENU_CODE, 'Delete')
  //#endregion

  //#region States
  const [pending, setPending] = useState<{ kind: PendingKind; row: UserRow } | null>(null)
  //#endregion

  //#region Functions
  const busy = updateStatus.isPending || resetPassword.isPending || deleteUser.isPending

  const runAction = (kind: PendingKind, row: UserRow): Promise<ApiResult<null>> => {
    if (kind === 'status') return updateStatus.mutateAsync({ userId: row.userId, isActive: !row.isActive })
    if (kind === 'reset') return resetPassword.mutateAsync(row.userId)
    return deleteUser.mutateAsync(row.userId)
  }

  const dialog = pending && {
    status: { id: 'dlgUserStatus', title: pending.row.isActive ? 'Deactivate User' : 'Activate User', message: `${pending.row.isActive ? 'Deactivate' : 'Activate'} ${pending.row.userName}?`, confirmLabel: pending.row.isActive ? 'Deactivate' : 'Activate', tone: 'warning' as const },
    reset: { id: 'dlgResetUserPassword', title: 'Reset Password', message: `Reset the password of ${pending.row.userName}? A new password is mailed to the user, who must change it at the next sign-in.`, confirmLabel: 'Reset Password', tone: 'warning' as const },
    delete: { id: 'dlgDeleteUser', title: 'Delete User', message: `Delete ${pending.row.userName}? This cannot be undone.`, confirmLabel: 'Delete', tone: 'danger' as const },
  }[pending.kind]
  //#endregion

  //#region Handlers
  const handleConfirm = async () => {
    if (!pending) return
    try {
      notify.result(PAGE_TITLE, await runAction(pending.kind, pending.row))
    } catch (e) {
      notify.failure(PAGE_TITLE, e)
    } finally {
      setPending(null)
    }
  }
  //#endregion

  //#region Columns
  const columns = useMemo<ColumnDef<UserRow>[]>(() => [
    actionsColumn<UserRow>((row) => [
      ...(canEdit ? [{ key: 'edit', id: 'menuItemEditUser', label: 'Edit', icon: <Icon as={Pencil} />, onSelect: () => { void navigate(USER_PATHS.edit, { state: toEditState(row) }) } },] : []),
      ...(canStatus ? [{ key: 'status', id: 'menuItemUserStatus', label: row.isActive ? 'Deactivate' : 'Activate', icon: <Icon as={Power} />, onSelect: () => { setPending({ kind: 'status', row }) } },] : []),
      ...(canReset ? [{ key: 'reset', id: 'menuItemResetUserPassword', label: 'Reset Password', icon: <Icon as={KeyRound} />, onSelect: () => { setPending({ kind: 'reset', row }) } },] : []),
      ...(canDelete ? [{ key: 'delete', id: 'menuItemDeleteUser', label: 'Delete', icon: <Icon as={Trash2} />, tone: 'danger' as const, onSelect: () => { setPending({ kind: 'delete', row }) } },] : []),
    ], (row) => row.userName),
    { accessorKey: 'name', header: 'Name' },
    { accessorKey: 'userName', header: 'User Name' },
    { accessorKey: 'role', header: 'Role' },
    { accessorKey: 'contactNo', header: 'Contact No' },
    { accessorKey: 'email', header: 'Email' },
    { accessorKey: 'status', header: 'Status', cell: ({ row }) => <Badge tone={row.original.isActive ? 'success' : 'neutral'} dot>{row.original.status}</Badge>, meta: { title: 'Status' } },
  ], [navigate, canEdit, canStatus, canReset, canDelete])
  //#endregion

  //#region Render
  return (
    <Stack gap={6}>
      <PageHeader title={PAGE_TITLE} actions={canAdd ? <Button id="btnAddUser" startIcon={<Icon as={Plus} />} onClick={() => { void navigate(USER_PATHS.add) }}>Add User</Button> : undefined} />
      <DataTable
        id="tblUsers"
        columns={columns}
        data={users.data ?? []}
        getRowId={(row) => String(row.userId)}
        loading={users.isLoading || users.isFetching}
        error={users.error ? errorMessage(users.error) : null}
        onRetry={() => { void users.refetch() }}
        exportFileName="Users"
        emptyTitle="No Users Yet"
      />
      <ConfirmDialog id={dialog?.id} open={dialog !== null} tone={dialog?.tone} title={dialog?.title ?? ''} message={dialog?.message ?? ''} confirmLabel={dialog?.confirmLabel} loading={busy} onConfirm={() => { void handleConfirm() }} onCancel={() => { setPending(null) }} />
    </Stack>
  )
  //#endregion
}
