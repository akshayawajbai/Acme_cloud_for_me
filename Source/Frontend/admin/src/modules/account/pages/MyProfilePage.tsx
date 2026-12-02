import { useEffect, useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { Phone, Save, UserRound, X } from '@app/components/icons/fontAwesome'
import { useForm, type FieldErrors } from 'react-hook-form'
import { errorMessage } from '@app/api/unwrapEnvelope'
import { notify } from '@app/components/feedback'
import { Form, FormActions, FormGrid, FormRequiredNote, FormSection, FormSpan, FormTextarea, FormTextField } from '@app/components/formControls'
import { Fact, PageHeader, Show, Stack } from '@app/components/layout'
import { Alert, Button, Icon, PageSpinner } from '@app/components/ui'
import { collectFieldErrorMessages } from '@app/utilities/formErrors'
import { useMyProfile, useUpdateMyProfile } from '../hooks/useAccount'
import type { MyProfileFormValues } from '../types/Account.types'
import { emptyMyProfile, toMyProfileFormValues, toMyProfileInput } from '../utils/accountUtils'
import { myProfileSchema, PROFILE_FIELD_LIMITS } from '../validators/Account.validator'

const PAGE_TITLE = 'My Profile'

/**
 * The signed-in user's own profile (legacy `UserProfile.aspx`, `Profile/GetMyProfile`, `Profile/UpdateMyProfile`): the user name, role and status are
 * shown read-only; the name, contact, e-mail, address and notes can be changed (the legacy profile rules: one e-mail address of at most 40 characters).
 */
export default function MyProfilePage() {
  //#region Hooks
  const profile = useMyProfile()
  const updateProfile = useUpdateMyProfile()
  //#endregion

  //#region States
  const [formError, setFormError] = useState<string>()
  //#endregion

  //#region Form
  const { control, handleSubmit, reset, formState: { isDirty, isSubmitting } } = useForm<MyProfileFormValues>({ resolver: zodResolver(myProfileSchema), defaultValues: emptyMyProfile() })
  //#endregion

  //#region Effects
  useEffect(() => {
    if (profile.data) reset(toMyProfileFormValues(profile.data))
  }, [profile.data, reset])
  //#endregion

  //#region Handlers
  const handleValid = async (values: MyProfileFormValues) => {
    setFormError(undefined)
    try {
      notify.result(PAGE_TITLE, await updateProfile.mutateAsync(toMyProfileInput(values)))
      reset(values)
    } catch (e) {
      setFormError(errorMessage(e))
    }
  }

  const handleInvalid = (errors: FieldErrors<MyProfileFormValues>) => {
    notify.error(PAGE_TITLE, collectFieldErrorMessages(errors))
  }

  const handleCancel = () => {
    reset(profile.data ? toMyProfileFormValues(profile.data) : emptyMyProfile())
  }

  const submit = handleSubmit(handleValid, handleInvalid)
  //#endregion

  //#region Render
  if (profile.isLoading) return <PageSpinner />
  return (
    <Stack gap={6}>
      <PageHeader title={PAGE_TITLE} />
      <Show when={profile.error}>
        <Alert tone="danger" title={PAGE_TITLE}>{profile.error ? errorMessage(profile.error) : ''}</Alert>
      </Show>
      <Form id="formMyProfile" onSubmit={(e) => { void submit(e) }} error={formError} errorTitle={PAGE_TITLE} dirty={isDirty} submitting={isSubmitting}>
        <FormRequiredNote id="txtRequiredNote" />
        <FormSection id="sectionProfile" title="Profile" icon={<Icon as={UserRound} />}>
          <FormGrid cols={3}>
            <Fact id="txtUserName" label="User Name" value={profile.data?.userName} />
            <Fact id="txtUserRole" label="Role" value={profile.data?.userRole} />
            <Fact id="txtUserStatus" label="Status" value={profile.data?.userStatus} />
            <FormTextField control={control} id="txtFirstName" name="firstName" label="First Name" placeholder="Enter first name" maxLength={PROFILE_FIELD_LIMITS.firstName} autoFocus required />
            <FormTextField control={control} id="txtLastName" name="lastName" label="Last Name" placeholder="Enter last name" maxLength={PROFILE_FIELD_LIMITS.lastName} />
          </FormGrid>
        </FormSection>
        <FormSection id="sectionContact" title="Contact" icon={<Icon as={Phone} />}>
          <FormGrid cols={3}>
            <FormTextField control={control} id="txtCountryCode" name="countryCode" label="Country Code" placeholder="Enter country code" maxLength={PROFILE_FIELD_LIMITS.countryCode} />
            <FormTextField control={control} id="txtContactNo" name="contactNo" label="Mobile" type="tel" placeholder="Enter mobile" maxLength={PROFILE_FIELD_LIMITS.contactNo} required />
            <FormTextField control={control} id="txtEmailId" name="emailId" label="Email" type="email" placeholder="Enter email" autoCapitalize="none" spellCheck={false} maxLength={PROFILE_FIELD_LIMITS.emailId} required />
            <FormSpan>
              <FormTextarea control={control} id="txtaAddress" name="address" label="Address" placeholder="Enter address" maxLength={PROFILE_FIELD_LIMITS.address} rows={3} showCount />
            </FormSpan>
            <FormSpan>
              <FormTextarea control={control} id="txtaNotes" name="notes" label="Notes" placeholder="Enter notes" maxLength={PROFILE_FIELD_LIMITS.notes} rows={3} showCount />
            </FormSpan>
          </FormGrid>
        </FormSection>
        <FormActions>
          <Button id="btnSaveMyProfile" type="submit" variant="primary" startIcon={<Icon as={Save} />} loading={isSubmitting}>Save</Button>
          <Button id="btnCancelMyProfile" variant="outline" startIcon={<Icon as={X} />} onClick={handleCancel}>Cancel</Button>
        </FormActions>
      </Form>
    </Stack>
  )
  //#endregion
}
