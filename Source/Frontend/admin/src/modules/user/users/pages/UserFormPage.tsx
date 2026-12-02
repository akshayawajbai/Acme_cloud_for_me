import { useEffect, useMemo, useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { Lock, Phone, Save, UserRound, X } from '@app/components/icons/fontAwesome'
import { useForm, useWatch, type FieldErrors } from 'react-hook-form'
import { useLocation, useNavigate } from 'react-router-dom'
import { errorMessage } from '@app/api/unwrapEnvelope'
import { notify } from '@app/components/feedback'
import { Form, FormActions, FormGrid, FormRequiredNote, FormSection, FormSelect, FormSpan, FormTextarea, FormTextField } from '@app/components/formControls'
import { PageHeader, Show, Stack } from '@app/components/layout'
import { Alert, Button, Icon, PageSpinner } from '@app/components/ui'
import { appConfig } from '@app/config/app.config'
import { useDebounce } from '@app/hooks/useDebounce'
import { collectFieldErrorMessages } from '@app/utilities/formErrors'
import { useRoleOptions, useSaveUser, useUpdateUser, useUser, useUserNameCheck } from '../hooks/useUsers'
import type { UserFormValues } from '../types/User.types'
import { ADMIN_USER_ID, editUserId, emptyUser, toRoleOptions, toUserFormValues, toUserSaveInput, toUserUpdateInput, USER_PATHS } from '../utils/userUtils'
import { isCheckableUserName, USER_EMAIL_HINT, USER_FIELD_LIMITS, USER_PASSWORD_HINT, userSchema } from '../validators/User.validator'

/**
 * Add or edit a user (legacy `UserAdd.aspx`, `User/SaveUser`, `User/UpdateUser`). Add asks for the user name, whose availability is checked while it
 * is typed (`User/CheckUserName`), and the password; edit changes neither. The Admin user's role cannot be changed (the API keeps it). The edited
 * user's id travels in the router state (`/edit-user`, rule F-22).
 */
export default function UserFormPage() {
  //#region Hooks
  const navigate = useNavigate()
  const location = useLocation()
  const [userId] = useState(() => editUserId(location.state))
  const isNew = userId === undefined
  const pageTitle = isNew ? 'Add User' : 'Edit User'
  const user = useUser(userId)
  const roles = useRoleOptions()
  const saveUser = useSaveUser()
  const updateUser = useUpdateUser()
  //#endregion

  //#region States
  const [formError, setFormError] = useState<string>()
  //#endregion

  //#region Form
  const schema = useMemo(() => userSchema(isNew), [isNew])
  const { control, handleSubmit, reset, setError, clearErrors, formState: { isDirty, isSubmitting } } = useForm<UserFormValues>({ resolver: zodResolver(schema), defaultValues: emptyUser() })
  const userName = useWatch({ control, name: 'userName' })
  //#endregion

  //#region Functions
  const debouncedUserName = useDebounce(userName, appConfig.searchDebounceMs)
  const nameCheck = useUserNameCheck(debouncedUserName, isNew && isCheckableUserName(debouncedUserName))
  const nameAvailable = nameCheck.isSuccess && debouncedUserName === userName
  const nameTaken = nameCheck.isError && debouncedUserName === userName ? errorMessage(nameCheck.error) : undefined
  const roleOptions = useMemo(() => toRoleOptions(roles.data ?? [], user.data), [roles.data, user.data])
  const loadError = user.error ?? roles.error
  //#endregion

  //#region Effects
  useEffect(() => {
    if (user.data) reset(toUserFormValues(user.data))
  }, [user.data, reset])

  // A taken user name is shown under the field with the API's message.
  useEffect(() => {
    if (nameTaken) setError('userName', { type: 'server', message: nameTaken })
    else clearErrors('userName')
  }, [nameTaken, setError, clearErrors])
  //#endregion

  //#region Handlers
  const handleValid = async (values: UserFormValues) => {
    setFormError(undefined)
    try {
      const result = userId === undefined ? await saveUser.mutateAsync(toUserSaveInput(values)) : await updateUser.mutateAsync(toUserUpdateInput(userId, values))
      notify.result(pageTitle, result)
      reset(values)
      void navigate(USER_PATHS.list)
    } catch (e) {
      setFormError(errorMessage(e))
    }
  }

  const handleInvalid = (errors: FieldErrors<UserFormValues>) => {
    notify.error(pageTitle, collectFieldErrorMessages(errors))
  }

  const submit = handleSubmit(handleValid, handleInvalid)
  //#endregion

  //#region Render
  if (!isNew && user.isLoading) return <PageSpinner />
  return (
    <Stack gap={6}>
      <PageHeader title={pageTitle} />
      <Show when={loadError}>
        <Alert tone="danger" title={pageTitle}>{loadError ? errorMessage(loadError) : ''}</Alert>
      </Show>
      <Form id="formUser" onSubmit={(e) => { void submit(e) }} error={formError} errorTitle={pageTitle} dirty={isDirty} submitting={isSubmitting}>
        <FormRequiredNote id="txtRequiredNote" />
        <FormSection id="sectionUser" title="User" icon={<Icon as={UserRound} />}>
          <FormGrid cols={3}>
            <FormTextField control={control} id="txtFirstName" name="firstName" label="First Name" placeholder="Enter first name" maxLength={USER_FIELD_LIMITS.firstName} autoFocus required />
            <FormTextField control={control} id="txtLastName" name="lastName" label="Last Name" placeholder="Enter last name" maxLength={USER_FIELD_LIMITS.lastName} />
            <FormSelect control={control} id="ddlRole" name="roleId" label="Role" placeholder="Select role" options={roleOptions} disabled={userId === ADMIN_USER_ID} clearable={false} required />
            <FormTextField control={control} id="txtUserName" name="userName" label="User Name" placeholder="Enter user name" autoComplete="off" autoCapitalize="none" spellCheck={false} maxLength={USER_FIELD_LIMITS.userName} disabled={!isNew} valid={nameAvailable} validMessage={nameAvailable ? nameCheck.data.statusMessage : undefined} required={isNew} />
            <Show when={isNew}>
              <FormTextField control={control} id="txtPassword" name="password" label="Password" type="password" placeholder="Enter password" autoComplete="new-password" autoCapitalize="none" spellCheck={false} startIcon={<Icon as={Lock} />} maxLength={USER_FIELD_LIMITS.password} hint={USER_PASSWORD_HINT} required />
              <FormTextField control={control} id="txtConfirmPassword" name="confirmPassword" label="Confirm Password" type="password" placeholder="Enter confirm password" autoComplete="new-password" autoCapitalize="none" spellCheck={false} startIcon={<Icon as={Lock} />} maxLength={USER_FIELD_LIMITS.password} required />
            </Show>
          </FormGrid>
        </FormSection>
        <FormSection id="sectionContact" title="Contact" icon={<Icon as={Phone} />}>
          <FormGrid cols={3}>
            <FormTextField control={control} id="txtCountryCode" name="countryCode" label="Country Code" placeholder="Enter country code" maxLength={USER_FIELD_LIMITS.countryCode} />
            <FormTextField control={control} id="txtContactNo" name="contactNo" label="Mobile" type="tel" placeholder="Enter mobile" maxLength={USER_FIELD_LIMITS.contactNo} required />
            <FormTextField control={control} id="txtEmailId" name="emailId" label="Email" placeholder="Enter email" autoCapitalize="none" spellCheck={false} maxLength={USER_FIELD_LIMITS.emailId} hint={USER_EMAIL_HINT} required />
            <FormSpan>
              <FormTextarea control={control} id="txtaAddress" name="address" label="Address" placeholder="Enter address" maxLength={USER_FIELD_LIMITS.address} rows={3} showCount />
            </FormSpan>
            <FormSpan>
              <FormTextarea control={control} id="txtaNotes" name="notes" label="Notes" placeholder="Enter notes" maxLength={USER_FIELD_LIMITS.notes} rows={3} showCount />
            </FormSpan>
          </FormGrid>
        </FormSection>
        <FormActions>
          <Button id="btnSaveUser" type="submit" variant="primary" startIcon={<Icon as={Save} />} loading={isSubmitting}>Save</Button>
          <Button id="btnCancelUser" variant="outline" startIcon={<Icon as={X} />} onClick={() => { void navigate(USER_PATHS.list) }}>Cancel</Button>
        </FormActions>
      </Form>
    </Stack>
  )
  //#endregion
}
