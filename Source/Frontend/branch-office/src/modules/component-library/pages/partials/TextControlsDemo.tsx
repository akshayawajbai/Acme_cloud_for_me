import { useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { useForm, type FieldErrors } from 'react-hook-form'
import { MapPin, Plus, Save, UserRound, X } from '@app/components/icons/fontAwesome'
import { notify } from '@app/components/feedback'
import {
  CheckboxGroup, CommonCheckbox, CommonRadio, CommonSwitch, Dropdown, Form, FormActions, FormAddressLines, FormCheckbox, FormCheckboxGroup, FormGrid, FormMultiSelect, FormRadioGroup,
  FormRequiredNote, FormSection, FormSelect, FormSpan, FormStatus, FormSwitch, FormTagInput, FormTextarea, FormTextField, InputField, InputWithSuffixField, MultiSelect, RadioGroup, Select,
  ServerSideDropdown, TextareaField, toDropdownOptions,
} from '@app/components/formControls'
import { FormFieldLabel } from '@app/components/formControls/FormFieldLabel'
import MandatoryIndicator, { FormBodyMandatoryLegend } from '@app/components/formControls/MandatoryIndicator'
import { Grid, Row, Stack, Text } from '@app/components/layout'
import { Button, Icon, PrimaryCard, SecondaryCard } from '@app/components/ui'
import { collectFieldErrorMessages } from '@app/utilities/formErrors'
import type { TextControlsFormValues } from '../../types/ComponentLibrary.types'
import {
  BENEFIT_OPTIONS, BRANCH_OPTIONS, DEPARTMENT_OPTIONS, EMPLOYMENT_TYPE_OPTIONS, GROUPED_BRANCH_OPTIONS, SAMPLE_RESULTS, SHIFT_OPTIONS, STATUS_OPTIONS, emptyTextControls, saveSample, searchSampleEmployees,
} from '../../utils/componentLibraryUtils'
import { COMPONENT_LIBRARY_FIELD_LIMITS, textControlsSchema } from '../../validators/ComponentLibrary.validator'

const PAGE_TITLE = 'Component Library'
const limits = COMPONENT_LIBRARY_FIELD_LIMITS

/** Every text and choice control inside one real react-hook-form + zod form, then the same controls value-based (outside a form) with their extra options. */
export default function TextControlsDemo() {
  //#region States
  const [formError, setFormError] = useState<string>()
  const [refuseSave, setRefuseSave] = useState(false)
  const [readOnly, setReadOnly] = useState(false)
  const [status, setStatus] = useState<string | null>(null)
  const [groupedBranch, setGroupedBranch] = useState<string | undefined>()
  const [regions, setRegions] = useState<string[]>([])
  const [checks, setChecks] = useState<string[]>(['medical'])
  const [radio, setRadio] = useState('contract')
  const [agreed, setAgreed] = useState(false)
  const [notifications, setNotifications] = useState(true)
  //#endregion

  //#region Form
  const { control, handleSubmit, reset, formState: { isDirty, isSubmitting } } = useForm<TextControlsFormValues>({ resolver: zodResolver(textControlsSchema), defaultValues: emptyTextControls() })
  //#endregion

  //#region Handlers
  /** A valid submit: the save call, then the API's message in a toast (F-11); a refused save shows the message in the form instead. */
  const handleValid = async (values: TextControlsFormValues) => {
    setFormError(undefined)
    const result = await saveSample()
    if (refuseSave) {
      setFormError(SAMPLE_RESULTS.refused.statusMessage)
      return
    }
    notify.result(PAGE_TITLE, result)
    reset(values)
  }

  /** An invalid submit: no toast, the first invalid field is scrolled to and focused (F-21). */
  const handleInvalid = (errors: FieldErrors<TextControlsFormValues>) => {
    notify.error(PAGE_TITLE, collectFieldErrorMessages(errors))
  }

  const submit = handleSubmit(handleValid, handleInvalid)
  //#endregion

  //#region Render
  return (
    <Stack gap={4}>
      <Form id="formTextControls" onSubmit={(e) => { void submit(e) }} error={formError} errorTitle={PAGE_TITLE} dirty={isDirty} submitting={isSubmitting} readOnly={readOnly}>
        <FormRequiredNote id="txtRequiredNote" />
        <FormSection id="sectionTextFields" title="Text Fields" description="FormTextField by type: text, email, tel with inputFormat phone, zip, url, password, number with a start or end symbol; FormTextarea with a count. Email and Quantity are bound with control + name and no id: they take the F-20 id from the field name (txtEmail, txtQuantity)." icon={<Icon as={UserRound} />}>
          <FormGrid>
            <FormTextField control={control} id="txtFirstName" name="firstName" label="First Name" placeholder="Enter first name" maxLength={limits.firstName} hint="The given name, as on the ID card." autoFocus required />
            <FormTextField control={control} name="email" type="email" label="Email" placeholder="Enter email" maxLength={limits.email} required />
            <FormTextField control={control} id="txtPhone" name="phone" type="tel" inputFormat="phone" label="Phone" placeholder="Enter phone" />
            <FormTextField control={control} id="txtZip" name="zip" inputFormat="zip" label="Zip Code" placeholder="Enter zip code" />
            <FormTextField control={control} id="txtWebsite" name="website" type="url" label="Website" placeholder="Enter website" maxLength={limits.website} />
            <FormTextField control={control} id="txtPassword" name="password" type="password" label="Password" placeholder="Enter password" maxLength={limits.password} autoComplete="new-password" />
            <FormTextField control={control} id="txtSalary" name="salary" type="number" startSymbol="$" label="Salary" placeholder="Enter salary" min={0} />
            <FormTextField control={control} id="txtDiscount" name="discount" type="number" endSymbol="%" label="Discount" placeholder="Enter discount" min={0} max={limits.discountMax} />
            <InputWithSuffixField control={control} name="quantity" label="Quantity" placeholder="Enter quantity" suffixLabel="Units" maxLength={limits.quantity} validationRule="digitsOnly" />
            <FormSpan>
              <FormTextarea control={control} id="txtaNotes" name="notes" label="Notes" placeholder="Enter notes" maxLength={limits.notes} rows={3} showCount />
            </FormSpan>
          </FormGrid>
        </FormSection>
        <FormSection id="sectionChoiceFields" title="Choice Fields" description="FormSelect, ServerSideDropdown (options loaded a page at a time), FormMultiSelect, FormRadioGroup, CommonRadio, FormCheckboxGroup, FormSwitch, FormCheckbox and FormTagInput. Branch, Reports To and Shift have no id: a bound control takes the F-20 id from its field name (ddlBranch, ddlReportsTo, rdoShiftMorning).">
          <FormGrid>
            <FormSelect control={control} name="branch" label="Branch" placeholder="Select branch" options={BRANCH_OPTIONS} required />
            <ServerSideDropdown control={control} name="reportsTo" label="Reports To" placeholder="Select employee" fetchOptions={searchSampleEmployees} pageSize={10} searchPlaceholder="Search employees" />
            <FormMultiSelect control={control} id="ddlDepartments" name="departments" label="Departments" placeholder="Select departments" options={DEPARTMENT_OPTIONS} />
            <FormRadioGroup control={control} id="rdoEmploymentType" name="employmentType" legend="Employment Type" options={EMPLOYMENT_TYPE_OPTIONS} inline required />
            <Stack gap={1}>
              <Text size="sm" weight="medium">Shift (CommonRadio)</Text>
              <Row wrap gap={4}>
                {SHIFT_OPTIONS.map((option) => <CommonRadio key={option.value} control={control} name="shift" label={option.label} radioValue={option.value} disabled={option.disabled || readOnly} />)}
              </Row>
            </Stack>
            <FormCheckboxGroup control={control} id="chkBenefits" name="benefits" legend="Benefits" options={BENEFIT_OPTIONS} inline />
            <FormSwitch control={control} id="chkIsActive" name="isActive" label="Active" description="An inactive employee cannot sign in." />
            <FormCheckbox control={control} id="chkAgreeToTerms" name="agreeToTerms" label="I Agree To The Terms" required />
            <FormTagInput control={control} id="txtSkills" name="skills" label="Skills" placeholder="Add a skill" maxTags={limits.maxSkills} />
          </FormGrid>
        </FormSection>
        <FormSection id="sectionAddress" title="Address" description="FormAddressLines keeps two values (line 1 required); a secondary and a tertiary section nest inside a page section." icon={<Icon as={MapPin} />}>
          <FormAddressLines control={control} id="txtAddress" name1="addressLine1" name2="addressLine2" label="Address" maxLength={limits.address} required />
          <FormSection level="secondary" title="Secondary Section" description="A flat group inside the page section." actions={<Button id="btnAddContact" size="sm" variant="outline" startIcon={<Icon as={Plus} />}>Add Contact</Button>}>
            <FormSection level="tertiary" title="Tertiary Section">
              <Text tone="muted">A small card one level deeper.</Text>
            </FormSection>
          </FormSection>
        </FormSection>
        <FormActions>
          <Button id="btnSaveTextControls" type="submit" variant="primary" startIcon={<Icon as={Save} />} loading={isSubmitting} disabled={readOnly}>Save</Button>
          <Button id="btnCancelTextControls" variant="outline" startIcon={<Icon as={X} />} onClick={() => { reset(emptyTextControls()); setFormError(undefined) }}>Cancel</Button>
        </FormActions>
      </Form>
      <PrimaryCard id="cardFormOptions" title="Form Options" description="Form takes error (a refused save, titled with the page title), dirty (Unsaved Changes status and the leave guard), submitting and readOnly (every bound control disabled). The form comes first on the tab: its panel takes the page title band, as on a form page.">
        <Row wrap gap={6}>
          <CommonSwitch name="chkReadOnlyForm" label="Read Only" checked={readOnly} onCheckedChange={setReadOnly} />
          <CommonSwitch name="chkRefuseSave" label="Refuse The Next Save" checked={refuseSave} onCheckedChange={setRefuseSave} />
        </Row>
      </PrimaryCard>
      <PrimaryCard id="cardValueControls" title="Value-Based Controls And Their Options" description="The same controls outside a form (value and onValueChange): grouped options, compact and hidden labels, helper text, optional, valid, error and disabled states.">
        <Grid cols={3} gap={4}>
          <Select id="ddlStatusFilter" label="Status (Select)" placeholder="Select status" options={STATUS_OPTIONS} value={status} onChange={setStatus} />
          <Dropdown name="ddlGroupedBranch" label="Grouped Branch" placeholder="Select branch" options={GROUPED_BRANCH_OPTIONS} isGrouped value={groupedBranch} onValueChange={setGroupedBranch} helperText="Options grouped by region." />
          <MultiSelect name="ddlRegions" label="Regions" placeholder="Select regions" options={GROUPED_BRANCH_OPTIONS} isGrouped value={regions} onValueChange={setRegions} optional />
          <Select id="ddlCompact" label="Compact Select" compact hideLabel placeholder="Compact, label hidden" options={STATUS_OPTIONS} value={status} onChange={setStatus} />
          <Dropdown name="ddlDisabled" label="Disabled Dropdown" placeholder="Select branch" options={toDropdownOptions(BRANCH_OPTIONS)} disabled />
          <Dropdown name="ddlError" label="Dropdown With Error" placeholder="Select branch" options={toDropdownOptions(BRANCH_OPTIONS)} error="Branch Is Required." required />
          <InputField name="txtHelper" label="With Helper Text" placeholder="Enter a value" helperText="A hint under the field." />
          <InputField name="txtValid" label="Valid" placeholder="Enter a value" defaultValue="BR-101" valid validMessage="The Code Is Available." />
          <InputField name="txtError" label="With Error" placeholder="Enter a value" error="Enter A Valid Code." />
          <InputField name="txtDisabled" label="Disabled" placeholder="Enter a value" defaultValue="Read only value" disabled />
          <InputField name="txtLettersOnly" label="Letters Only" placeholder="Letters and spaces" lettersOnly optional />
          <InputField name="txtDecimal" label="Decimal Only" placeholder="0.00" validationRule="decimalOnly" decimalPlaces={2} />
          <InputWithSuffixField name="txtAmountPrefix" label="Amount" prefixLabel="$" suffixLabel="USD" placeholder="0.00" validationRule="decimalOnly" />
          <TextareaField name="txtaCompact" label="Textarea" placeholder="Enter remarks" rows={2} helperText="Rows, helper text and count." maxLength={limits.summary} />
          <TextareaField name="txtaError" label="Textarea With Error" placeholder="Enter remarks" rows={2} error="Remarks Are Required." required />
        </Grid>
        <Grid cols={3} gap={4}>
          <CheckboxGroup name="chkBenefitsVertical" label="Checkbox Group (Vertical)" options={toDropdownOptions(BENEFIT_OPTIONS)} value={checks} onValueChange={setChecks} />
          <RadioGroup name="rdoTypeVertical" label="Radio Group (Vertical)" options={toDropdownOptions(EMPLOYMENT_TYPE_OPTIONS)} value={radio} onValueChange={setRadio} />
          <Stack gap={2}>
            <CommonCheckbox name="chkAgreeStandalone" label="I Agree (Common Checkbox)" checked={agreed} onCheckedChange={setAgreed} helperText="A single checkbox." />
            <CommonCheckbox name="chkErrorStandalone" label="Checkbox With Error" error="Agree To Continue." />
            <CommonCheckbox name="chkDisabledStandalone" label="Disabled Checkbox" defaultChecked disabled />
          </Stack>
          <Stack gap={2}>
            <CommonSwitch name="chkSwitchXs" label="Extra Small Switch" size="xs" checked={notifications} onCheckedChange={setNotifications} />
            <CommonSwitch name="chkSwitchSm" label="Small Switch" size="sm" checked={notifications} onCheckedChange={setNotifications} />
            <CommonSwitch name="chkSwitchMd" label="Medium Switch" size="md" checked={notifications} onCheckedChange={setNotifications} />
            <CommonSwitch name="chkSwitchLg" label="Large Switch, Label Left" size="lg" labelPosition="left" checked={notifications} onCheckedChange={setNotifications} />
          </Stack>
        </Grid>
      </PrimaryCard>
      <PrimaryCard id="cardFormParts" title="Labels, Required Note And Status" description="FormFieldLabel (required, info tooltip, error), the required-field legend (MandatoryIndicator, FormBodyMandatoryLegend, FormRequiredNote inline) and FormStatus (the status of the Save bar).">
        <Grid cols={2} gap={4}>
          <SecondaryCard title="Form Field Label">
            <Stack gap={2}>
              <FormFieldLabel id="lblBranchCode" label="Branch Code" htmlFor="txtBranchCode" required infoTooltip="Three letters and three digits." />
              <FormFieldLabel id="lblBranchFax" label="Fax" htmlFor="txtBranchFax" />
              <FormFieldLabel id="lblBranchError" label="Label In Error" htmlFor="txtBranchError" required error />
            </Stack>
          </SecondaryCard>
          <SecondaryCard title="Required Note And Status">
            <Stack gap={2}>
              <MandatoryIndicator />
              <FormBodyMandatoryLegend />
              <FormRequiredNote id="txtRequiredNoteInline" placement="inline" />
              <FormStatus id="badgeStatusDemo" />
            </Stack>
          </SecondaryCard>
        </Grid>
      </PrimaryCard>
    </Stack>
  )
  //#endregion
}
