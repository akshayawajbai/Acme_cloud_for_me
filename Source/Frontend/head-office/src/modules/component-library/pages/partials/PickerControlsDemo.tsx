import { useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { Controller, useController, useForm, type FieldErrors } from 'react-hook-form'
import { CalendarDays, FileText, Save, X } from '@app/components/icons/fontAwesome'
import { notify } from '@app/components/feedback'
import {
  CharacterLimitEditor, ColorPicker, DatePicker, DateRangeField, DateRangePicker, DateTimePicker, FILE_UPLOAD_TYPES, FileUpload, Form, FormActions, FormDateRange, FormFileDropzone, FormGrid,
  FormRequiredNote, FormRichTextEditor, FormSection, FormSpan, FormTextField, MonthPicker, RichTextEditor, TimePicker, YearRangePicker, type DateRange,
} from '@app/components/formControls'
import { Grid, Stack, Text } from '@app/components/layout'
import { Button, Icon, PrimaryCard, SecondaryCard } from '@app/components/ui'
import { collectFieldErrorMessages } from '@app/utilities/formErrors'
import type { PickerControlsFormValues } from '../../types/ComponentLibrary.types'
import { SAMPLE_RICH_TEXT, emptyPickerControls, saveSample } from '../../utils/componentLibraryUtils'
import { COMPONENT_LIBRARY_FIELD_LIMITS, COMPONENT_LIBRARY_FILE_LIMITS, pickerControlsSchema } from '../../validators/ComponentLibrary.validator'

const PAGE_TITLE = 'Component Library'
const limits = COMPONENT_LIBRARY_FIELD_LIMITS
const files = COMPONENT_LIBRARY_FILE_LIMITS

/** Every picker, the file controls and the editors inside one real react-hook-form + zod form, then their value-based variants. */
export default function PickerControlsDemo() {
  //#region States
  const [standaloneDate, setStandaloneDate] = useState('')
  const [standaloneTime, setStandaloneTime] = useState('')
  const [standaloneRange, setStandaloneRange] = useState<DateRange>({ from: '', to: '' })
  const [notes, setNotes] = useState(SAMPLE_RICH_TEXT)
  //#endregion

  //#region Form
  const { control, handleSubmit, reset, setValue, formState: { isDirty, isSubmitting } } = useForm<PickerControlsFormValues>({ resolver: zodResolver(pickerControlsSchema), defaultValues: emptyPickerControls() })
  const fiscalFrom = useController({ control, name: 'fiscalFrom' })
  const fiscalTo = useController({ control, name: 'fiscalTo' })
  const periodFrom = useController({ control, name: 'periodFrom' })
  const periodTo = useController({ control, name: 'periodTo' })
  //#endregion

  //#region Handlers
  const handleValid = async (values: PickerControlsFormValues) => {
    notify.result(PAGE_TITLE, await saveSample())
    reset(values)
  }

  const handleInvalid = (errors: FieldErrors<PickerControlsFormValues>) => {
    notify.error(PAGE_TITLE, collectFieldErrorMessages(errors))
  }

  const submit = handleSubmit(handleValid, handleInvalid)
  //#endregion

  //#region Render
  return (
    <Stack gap={4}>
      <Form id="formPickerControls" onSubmit={(e) => { void submit(e) }} dirty={isDirty} submitting={isSubmitting}>
        <FormRequiredNote id="txtPickerRequiredNote" />
        <FormSection id="sectionDatesAndTimes" title="Dates And Times" description="FormTextField type date and time, DateTimePicker, MonthPicker, YearRangePicker, DateRangePicker and FormDateRange. Dates travel as yyyy-MM-dd." icon={<Icon as={CalendarDays} />}>
          <FormGrid>
            <FormTextField control={control} id="dtpJoiningDate" name="joiningDate" type="date" label="Joining Date" placeholder="Select joining date" autoFocus required />
            <DateTimePicker control={control} name="meetingAt" label="Meeting At" placeholder="Select date and time" showTodayButton />
            <FormTextField control={control} id="dtpStartTime" name="startTime" type="time" label="Start Time" placeholder="Select start time" />
            <Controller control={control} name="payrollMonth" render={({ field }) => (
              <MonthPicker name="dtpPayrollMonth" label="Payroll Month" placeholder="Select payroll month" value={field.value} onChange={field.onChange} />
            )} />
            <FormSpan>
              <YearRangePicker fromLabel="Fiscal Year From" toLabel="Fiscal Year To" fromProps={{ name: 'dtpFiscalFrom', value: fiscalFrom.field.value, onChange: fiscalFrom.field.onChange }} toProps={{ name: 'dtpFiscalTo', value: fiscalTo.field.value, onChange: fiscalTo.field.onChange }} />
            </FormSpan>
            <FormSpan>
              <DateRangePicker fromLabel="Period From" toLabel="Period To" format="MM/dd/yyyy" outputFormat="yyyy-MM-dd" fromProps={{ name: 'dtpPeriodFrom', value: periodFrom.field.value, onChange: periodFrom.field.onChange }}
                toProps={{ name: 'dtpPeriodTo', value: periodTo.field.value, onChange: periodTo.field.onChange, error: periodTo.fieldState.error?.message }} />
            </FormSpan>
            <FormSpan>
              <FormDateRange control={control} name="leavePeriod" id="dtpLeavePeriod" label="Leave Period (Form Date Range)" />
            </FormSpan>
          </FormGrid>
        </FormSection>
        <FormSection id="sectionFilesAndEditors" title="Color, Files And Editors" description="ColorPicker, FormFileDropzone (type and size checked against the validator limits), FormRichTextEditor and CharacterLimitEditor. Meeting At and Brand Color are bound with control + name and no id: they take the F-20 id from the field name (dtpMeetingAt, txtBrandColor)." icon={<Icon as={FileText} />}>
          <FormGrid cols={2}>
            <ColorPicker control={control} name="brandColor" label="Brand Color" enableNativePicker />
            <FormFileDropzone control={control} name="attachments" id="fileAttachments" label="Attachments" hint={`PDF or image, up to ${String(files.maxSizeMb)} MB each.`} multiple extensions={files.extensions} maxSizeMb={files.maxSizeMb}
              onReject={(message) => { notify.warning(PAGE_TITLE, message) }} />
            <FormSpan>
              <FormRichTextEditor control={control} id="txtDescription" name="description" label="Description" placeholder="Enter description" required />
            </FormSpan>
            <FormSpan>
              <CharacterLimitEditor id="txtaSummary" label="Summary" placeholder="Enter summary" maxLength={limits.summary} onValueChange={(value) => { setValue('summary', value, { shouldDirty: true }) }} />
            </FormSpan>
          </FormGrid>
        </FormSection>
        <FormActions>
          <Button id="btnSavePickerControls" type="submit" variant="primary" startIcon={<Icon as={Save} />} loading={isSubmitting}>Save</Button>
          <Button id="btnCancelPickerControls" variant="outline" startIcon={<Icon as={X} />} onClick={() => { reset(emptyPickerControls()) }}>Cancel</Button>
        </FormActions>
      </Form>
      <PrimaryCard id="cardPickerOptions" title="Picker Options" description="Value-based pickers: display and output format, min and max date, today button, clearable, disabled, error.">
        <Grid cols={3} gap={4}>
          <DatePicker name="dtpStandaloneDate" label="Date (Min And Max)" placeholder="Select date" format="MM/dd/yyyy" outputFormat="yyyy-MM-dd" minDate="2026-01-01" maxDate="2026-12-31" showTodayButton value={standaloneDate} onChange={setStandaloneDate} />
          <DatePicker name="dtpNotClearable" label="Date (Not Clearable)" placeholder="Select date" clearable={false} helperText="clearable false hides the clear button." />
          <DatePicker name="dtpDisabled" label="Date (Disabled)" placeholder="Select date" disabled />
          <DatePicker name="dtpError" label="Date (Error)" placeholder="Select date" error="Joining Date Is Required." required />
          <TimePicker name="dtpStandaloneTime" label="Time" placeholder="Select time" value={standaloneTime} onChange={setStandaloneTime} />
          <MonthPicker name="dtpMonthDisabled" label="Month (Disabled)" placeholder="Select month" disabled />
          <DateTimePicker name="dtpDateTimeError" label="Date And Time (Error)" placeholder="Select date and time" error="Meeting At Is Required." required />
          <DateRangeField id="dtpStandaloneRange" label="Date Range Field" value={standaloneRange} onChange={setStandaloneRange} />
          <ColorPicker name="clrDisabled" label="Color (Disabled)" value="#16a34a" disabled />
        </Grid>
      </PrimaryCard>
      <PrimaryCard id="cardFileUploads" title="File Upload" description="One file with a preview: variant file, image, profile or excel; previewMode card, compact, avatar or panel; previewShape; accept and maxSizeMB. It reports the file through onFileChange. id and name go on the file input (filePhoto), the label points at it, and the input that replaces a chosen file is {id}Replace.">
        <Grid cols={2} gap={4}>
          <SecondaryCard title="Image (Card)"><FileUpload id="filePhoto" name="photo" label="Branch Photo" variant="image" accept={files.imageAccept} helperText={FILE_UPLOAD_TYPES.jpgJpegOrPng} maxSizeMB={files.maxSizeMb} /></SecondaryCard>
          <SecondaryCard title="Profile (Avatar, Circle)"><FileUpload id="fileProfilePhoto" name="profilePhoto" label="Profile Photo" variant="profile" previewMode="avatar" previewShape="circle" maxSizeMB={files.maxSizeMb} /></SecondaryCard>
          <SecondaryCard title="Document (Compact)"><FileUpload id="fileContract" name="contract" label="Contract" variant="file" previewMode="compact" accept={files.accept} maxSizeMB={files.maxSizeMb} enableDocumentPreview /></SecondaryCard>
          <SecondaryCard title="Spreadsheet (Panel Layout)"><FileUpload id="fileImport" name="importFile" label="Import File" variant="excel" layout="panel" emptyTitle="Drop The Spreadsheet" emptyDescription="An .xlsx or .csv file." /></SecondaryCard>
          <SecondaryCard title="Disabled"><FileUpload id="fileDisabledUpload" name="disabledUpload" label="Disabled Upload" disabled /></SecondaryCard>
        </Grid>
      </PrimaryCard>
      <PrimaryCard id="cardEditorOptions" title="Rich Text Editor Options" description="Value-based editor: readOnly, disabled, maxLength, minHeight, helper text and error. Several editors share this tab: each builds its toolbar ids from its own id (txtNotesEditorFormatBlock), so no id repeats.">
        <Grid cols={2} gap={4}>
          <RichTextEditor id="txtNotesEditor" label="Notes" value={notes} onChange={setNotes} maxLength={limits.description} minHeight={160} helperText="Bold, lists, links, alignment and colour." />
          <Stack gap={3}>
            <RichTextEditor id="txtReadOnlyEditor" label="Read Only" value={SAMPLE_RICH_TEXT} readOnly />
            <RichTextEditor id="txtErrorEditor" label="With Error" error="Description Is Required." required />
          </Stack>
        </Grid>
        <Text tone="muted">Show stored rich text with RichTextView (Content And Print tab), never by inserting the HTML yourself.</Text>
      </PrimaryCard>
    </Stack>
  )
  //#endregion
}
