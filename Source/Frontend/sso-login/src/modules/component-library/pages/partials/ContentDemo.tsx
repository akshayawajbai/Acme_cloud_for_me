import { useState } from 'react'
import { Building, Trash2 } from '@app/components/icons/fontAwesome'
import { Fact, Grid, IdentityCard, Row, Stack } from '@app/components/layout'
import { Button, DiffText, Icon, IconButton, ImagePreview, LabelSheet, PrimaryCard, PrintableDocument, PrintableTable, RichTextView, SecondaryCard, type PrintableTableColumn } from '@app/components/ui'
import { formatAmount } from '@app/utilities/format'
import { toPascalCase } from '@app/utilities/valueConvert'
import type { SampleBranch } from '../../types/ComponentLibrary.types'
import { SAMPLE_BRANCHES, SAMPLE_CERTIFICATE_FIELDS, SAMPLE_DIFF, SAMPLE_LABELS, SAMPLE_LETTERHEAD, SAMPLE_PLAIN_TEXT, SAMPLE_RICH_TEXT, SAMPLE_SIGNATURES } from '../../utils/componentLibraryUtils'

type Printable = 'document' | 'table' | 'labels'
const PRINTABLES: { key: Printable; label: string }[] = [{ key: 'document', label: 'Printable Document' }, { key: 'table', label: 'Printable Table' }, { key: 'labels', label: 'Label Sheet' }]

/** ImagePreview, RichTextView, DiffText, Fact, IdentityCard and the printable layouts (PrintableDocument, PrintableTable, LabelSheet). */
export default function ContentDemo() {
  //#region States
  const [printable, setPrintable] = useState<Printable>('document')
  //#endregion

  //#region Columns
  const printColumns: PrintableTableColumn<SampleBranch>[] = [
    { key: 'code', header: 'Code', cell: (row) => row.code },
    { key: 'name', header: 'Branch Name', cell: (row) => row.name },
    { key: 'manager', header: 'Manager', cell: (row) => row.manager },
    { key: 'employees', header: 'Employees', cell: (row) => formatAmount(row.employees), align: 'end' },
  ]
  //#endregion

  //#region Render
  return (
    <Stack gap={4}>
      <PrimaryCard id="cardImagePreview" title="Image Preview" description="A framed image from the API or the user: aspect banner, photo (default), square or thumb; fit cover or contain; loading; a placeholder without src; actions on the caption line.">
        <Grid cols={4} gap={3}>
          <ImagePreview id="imgPhotoDemo" src="/assets/favicon.svg" alt="Brand Mark" caption="Photo, Contain" fit="contain" />
          <ImagePreview id="imgSquareDemo" src="/assets/favicon.svg" alt="Square Logo" aspect="square" actions={<IconButton id="ibtnRemoveLogo" size="sm" tone="danger" label="Remove Logo" icon={<Icon as={Trash2} />} />} />
          <ImagePreview id="imgLoadingDemo" alt="Loading Image" loading />
          <ImagePreview id="imgEmptyDemo" alt="No Image" aspect="thumb" />
        </Grid>
        <ImagePreview id="imgBannerDemo" alt="Banner Without Image" aspect="banner" />
      </PrimaryCard>
      <Grid cols={2}>
        <PrimaryCard id="cardRichTextView" title="Rich Text View" description="Shows a stored rich text (HTML from RichTextEditor, sanitised by the API) or a plain text with its line breaks; emptyText when there is none.">
          <Stack gap={3}>
            <SecondaryCard title="Rich Text"><RichTextView id="txtRichDemo" value={SAMPLE_RICH_TEXT} /></SecondaryCard>
            <SecondaryCard title="Plain Text"><RichTextView id="txtPlainDemo" value={SAMPLE_PLAIN_TEXT} /></SecondaryCard>
            <SecondaryCard title="Empty"><RichTextView id="txtEmptyDemo" value={null} emptyText="No Notes." /></SecondaryCard>
          </Stack>
        </PrimaryCard>
        <Stack gap={4}>
          <PrimaryCard id="cardDiffText" title="Diff Text" description="A paragraph of a comparison: added text green, removed text struck through red (ins / del).">
            <DiffText id="txtDiffDemo" segments={SAMPLE_DIFF} />
          </PrimaryCard>
          <PrimaryCard id="cardFacts" title="Fact" description="One label over its value in a read-only details card; an empty value shows a dash, multiline keeps line breaks.">
            <Grid cols={3} gap={3}>
              <Fact id="txtFactCode" label="Branch Code" value="BR-101" />
              <Fact id="txtFactManager" label="Manager" value="Alex Sample" />
              <Fact id="txtFactFax" label="Fax" />
              <Fact id="txtFactAddress" label="Address" value={'100 Example Street\nSpringfield'} multiline />
            </Grid>
          </PrimaryCard>
        </Stack>
      </Grid>
      <PrimaryCard id="cardIdentityCard" title="Identity Card" description="Who or what a record is, in one row above its form: a tile, the name, an italic line and up to four facts (a fact without a value is left out).">
        <IdentityCard id="cardBranchIdentity" title="Springfield Branch 1" subtitle="Serving the north region since 2010" icon={<Icon as={Building} size="lg" />} facts={[{ label: 'Code', value: 'BR-101' }, { label: 'Manager', value: 'Alex Sample' }, { label: 'Employees', value: '34' }, { label: 'Fax', value: null }]} />
      </PrimaryCard>
      <PrimaryCard id="cardPrintables" title="Printable Layouts" description="Paper layouts with their own Print button (the toolbar is not printed; only the sheet prints). One shows at a time, so Print prints only that one.">
        <Stack gap={4}>
          <Row wrap gap={2}>
            {PRINTABLES.map((item) => <Button key={item.key} id={`btnShow${toPascalCase(item.label)}`} variant={printable === item.key ? 'primary' : 'outline'} size="sm" onClick={() => { setPrintable(item.key) }}>{item.label}</Button>)}
          </Row>
          {printable === 'document' && (
            <PrintableDocument id="docEmploymentCertificate" title="Certificate Of Employment" letterhead={SAMPLE_LETTERHEAD} logoSrc="/assets/favicon.svg" logoAlt="Brand Mark" intro="This is to certify that the employee below works with the company."
              fields={SAMPLE_CERTIFICATE_FIELDS} notesLabel="Notes" notes="Sample document of the component library."
              tables={[{ id: 'tblPrintPostings', title: 'Postings', headers: ['Branch', 'From', 'To'], rows: [['Riverside Branch 1', '01/15/2024', '06/30/2025'], ['Springfield Branch 1', '07/01/2025', '']] }]}
              issued="Issued On 11/26/2026" signatures={SAMPLE_SIGNATURES} printButtonId="btnPrintCertificate" />
          )}
          {printable === 'table' && (
            <PrintableTable id="docBranchReport" title="Branch Report" letterhead={SAMPLE_LETTERHEAD} subtitle={['All Branches', 'Active And Inactive']} columns={printColumns} rows={SAMPLE_BRANCHES.slice(0, 10)}
              getRowKey={(row) => String(row.branchId)} footer="Printed On 11/26/2026 By Alex Sample" printButtonId="btnPrintBranchReport" />
          )}
          {printable === 'labels' && <LabelSheet id="docEmployeeLabels" title="Employee Labels" labels={SAMPLE_LABELS} printButtonId="btnPrintLabels" />}
        </Stack>
      </PrimaryCard>
    </Stack>
  )
  //#endregion
}
