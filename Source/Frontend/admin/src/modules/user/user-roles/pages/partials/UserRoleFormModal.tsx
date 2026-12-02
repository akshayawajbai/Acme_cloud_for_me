import { useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { Save, X } from '@app/components/icons/fontAwesome'
import { useForm, type FieldErrors } from 'react-hook-form'
import { errorMessage } from '@app/api/unwrapEnvelope'
import { notify } from '@app/components/feedback'
import { Form, FormTextField } from '@app/components/formControls'
import { Button, Icon, Modal } from '@app/components/ui'
import { collectFieldErrorMessages } from '@app/utilities/formErrors'
import { useSaveUserRole, useUpdateUserRole } from '../../hooks/useUserRoles'
import type { UserRoleFormValues, UserRoleRow } from '../../types/UserRole.types'
import { toUserRoleFormValues } from '../../utils/userRoleUtils'
import { USER_ROLE_FIELD_LIMITS, userRoleSchema } from '../../validators/UserRole.validator'

/** Add a role (`role` null, `Role/SaveRole`) or rename one (`Role/UpdateRole`); legacy `RoleAdd.aspx`. Mounted while open, so each opening starts fresh. */
export function UserRoleFormModal({ role, onClose }: { role: UserRoleRow | null; onClose: () => void }) {
  //#region Hooks
  const saveRole = useSaveUserRole()
  const updateRole = useUpdateUserRole()
  const title = role ? 'Edit User Role' : 'Add User Role'
  //#endregion

  //#region States
  const [formError, setFormError] = useState<string>()
  //#endregion

  //#region Form
  const { control, handleSubmit, formState: { isDirty, isSubmitting } } = useForm<UserRoleFormValues>({ resolver: zodResolver(userRoleSchema), defaultValues: toUserRoleFormValues(role) })
  //#endregion

  //#region Handlers
  const handleValid = async (values: UserRoleFormValues) => {
    setFormError(undefined)
    try {
      notify.result(title, role ? await updateRole.mutateAsync({ roleId: role.roleId, roleName: values.roleName }) : await saveRole.mutateAsync({ roleName: values.roleName }))
      onClose()
    } catch (e) {
      setFormError(errorMessage(e))
    }
  }

  const handleInvalid = (errors: FieldErrors<UserRoleFormValues>) => {
    notify.error(title, collectFieldErrorMessages(errors))
  }

  const submit = handleSubmit(handleValid, handleInvalid)
  //#endregion

  //#region Render
  return (
    <Modal
      id="dlgUserRole"
      open
      size="sm"
      title={title}
      onClose={onClose}
      footer={
        <>
          <Button id="btnSaveUserRole" type="submit" form="formUserRole" variant="primary" startIcon={<Icon as={Save} />} loading={isSubmitting}>Save</Button>
          <Button id="btnCancelUserRole" variant="outline" startIcon={<Icon as={X} />} onClick={onClose}>Cancel</Button>
        </>
      }
    >
      <Form id="formUserRole" onSubmit={(e) => { void submit(e) }} error={formError} errorTitle={title} dirty={isDirty} submitting={isSubmitting}>
        <FormTextField control={control} id="txtRoleName" name="roleName" label="Role Name" placeholder="Enter role name" maxLength={USER_ROLE_FIELD_LIMITS.roleName} autoFocus required />
      </Form>
    </Modal>
  )
  //#endregion
}
