import { useMemo, useState } from 'react'
import type { ColumnDef } from '@tanstack/react-table'
import { Eye, Pencil, Plus, Trash2 } from '@app/components/icons/fontAwesome'
import { fetchAllPages } from '@app/api/fetchAllPages'
import { notify } from '@app/components/feedback'
import { DataTable, INITIAL_TABLE_STATE, actionsColumn, type TableState } from '@app/components/dataTable'
import { Stack, Text } from '@app/components/layout'
import { Badge, Button, ConfirmDialog, Icon, PrimaryCard, type BadgeTone } from '@app/components/ui'
import { formatDate } from '@app/utilities/dateFormat'
import { formatAmount } from '@app/utilities/format'
import type { SampleBranch, SampleVoucher, SampleVoucherQuery } from '../../types/ComponentLibrary.types'
import { useSampleVouchers } from '../../hooks/useComponentLibrary'
import { SAMPLE_BRANCHES, SAMPLE_RESULTS, loadSampleVoucherPage } from '../../utils/componentLibraryUtils'

const PAGE_TITLE = 'Component Library'
const STATUS_TONE: Record<SampleVoucher['status'], BadgeTone> = { Draft: 'neutral', Approved: 'success', Rejected: 'danger' }

/** The query the in-memory source answers, built from the table state the page keeps (F-14). */
const toQuery = (state: TableState, pageSize = state.pageSize, pageNumber = state.pageIndex + 1): SampleVoucherQuery => ({
  pageNumber,
  pageSize,
  search: state.search,
  sortBy: state.sorting[0]?.id,
  sortDescending: state.sorting[0]?.desc ?? false,
})

/** DataTable in client mode (a bounded list: search, sort, paging, selection, bulk actions, export, row actions) and in server mode (`server` prop over a paged source). */
export default function DataTableDemo() {
  //#region States
  const [tableState, setTableState] = useState<TableState>(INITIAL_TABLE_STATE)
  const [toDelete, setToDelete] = useState<SampleBranch | null>(null)
  //#endregion

  //#region Hooks
  const query = useMemo(() => toQuery(tableState), [tableState])
  const vouchers = useSampleVouchers(query)
  //#endregion

  //#region Handlers
  const handleDelete = () => {
    setToDelete(null)
    notify.result(PAGE_TITLE, SAMPLE_RESULTS.deleted)
  }
  //#endregion

  //#region Columns
  const branchColumns = useMemo<ColumnDef<SampleBranch>[]>(() => [
    actionsColumn<SampleBranch>((row) => [
      { key: 'view', id: 'menuItemViewBranch', label: 'View', icon: <Icon as={Eye} />, onSelect: () => { notify.info(PAGE_TITLE, row.name) } },
      { key: 'edit', id: 'menuItemEditBranch', label: 'Edit', icon: <Icon as={Pencil} />, onSelect: () => { notify.info(PAGE_TITLE, row.name) } },
      { key: 'delete', id: 'menuItemDeleteBranch', label: 'Delete', icon: <Icon as={Trash2} />, tone: 'danger', disabled: !row.isActive, disabledReason: 'An Inactive Branch Cannot Be Deleted.', onSelect: () => { setToDelete(row) } },
      { key: 'duplicate', id: 'menuItemDuplicateBranch', label: 'Duplicate', onSelect: () => { notify.info(PAGE_TITLE, row.name) } },
    ], (row) => row.name),
    { accessorKey: 'code', header: 'Code' },
    { accessorKey: 'name', header: 'Branch Name' },
    { accessorKey: 'city', header: 'City' },
    { accessorKey: 'manager', header: 'Manager' },
    { accessorKey: 'employees', header: 'Employees', meta: { align: 'right' } },
    { accessorKey: 'isActive', header: 'Status', cell: ({ row }) => <Badge tone={row.original.isActive ? 'success' : 'neutral'} dot>{row.original.isActive ? 'Active' : 'Inactive'}</Badge>, meta: { title: 'Status' } },
  ], [])

  const voucherColumns = useMemo<ColumnDef<SampleVoucher>[]>(() => [
    { accessorKey: 'voucherNo', header: 'Voucher No' },
    { accessorKey: 'voucherDate', header: 'Date', cell: ({ row }) => formatDate(row.original.voucherDate) },
    { accessorKey: 'branchName', header: 'Branch' },
    { accessorKey: 'payee', header: 'Payee' },
    { accessorKey: 'amount', header: 'Amount', cell: ({ row }) => formatAmount(row.original.amount), meta: { align: 'right' } },
    { accessorKey: 'status', header: 'Status', cell: ({ row }) => <Badge tone={STATUS_TONE[row.original.status]}>{row.original.status}</Badge> },
  ], [])
  //#endregion

  //#region Render
  return (
    <Stack gap={4}>
      <DataTable
        id="tblBranches"
        columns={branchColumns}
        data={SAMPLE_BRANCHES}
        getRowId={(row) => String(row.branchId)}
        exportFileName="Branches"
        initiallyHidden={['city']}
        selectable
        bulkActions={(rows) => <Button id="btnBulkDeactivate" size="sm" variant="outline">Deactivate {rows.length}</Button>}
        toolbarActions={<Button id="btnAddBranch" size="sm" startIcon={<Icon as={Plus} />}>Add Branch</Button>}
        initialPageSize={10}
      />
      <Text tone="muted">Columns are built in a Columns region (F-4); actionsColumn is always the first column; getRowId uses the record id, never the index.</Text>
      <PrimaryCard id="cardServerTable" title="Server Mode (F-14)" description="The page keeps the TableState and sends it as a PageQuery; the table shows loading on every fetch; exportAll writes every matching row. Here an in-memory source stands in for the API.">
        <DataTable
          id="tblVouchers"
          level="secondary"
          columns={voucherColumns}
          data={vouchers.data?.items ?? []}
          getRowId={(row) => String(row.voucherId)}
          loading={vouchers.isLoading || vouchers.isFetching}
          server={{ total: vouchers.data?.totalCount ?? 0, state: tableState, onStateChange: setTableState }}
          exportFileName="Vouchers"
          exportAll={{ load: () => fetchAllPages((pageNumber, pageSize) => loadSampleVoucherPage(toQuery(tableState, pageSize, pageNumber))), onError: (error) => { notify.failure(PAGE_TITLE, error) } }}
        />
      </PrimaryCard>
      <PrimaryCard id="cardTableStates" title="Empty, Error And Loading" description="emptyTitle / emptyDescription / emptyAction for no rows, error with onRetry for a failed load, loading for the skeleton rows. A nested table passes level secondary.">
        <Stack gap={4}>
          <DataTable id="tblEmptyDemo" level="secondary" columns={voucherColumns} data={[]} searchable={false} columnMenu={false} emptyTitle="No Vouchers Yet" emptyDescription="Add the first voucher of the month." emptyAction={<Button id="btnEmptyAddVoucherTable" size="sm" startIcon={<Icon as={Plus} />}>Add Voucher</Button>} />
          <DataTable id="tblErrorDemo" level="secondary" columns={voucherColumns} data={[]} searchable={false} error={SAMPLE_RESULTS.failed.statusMessage} onRetry={() => { void vouchers.refetch() }} />
          <DataTable id="tblLoadingDemo" level="secondary" columns={voucherColumns} data={[]} searchable={false} loading />
        </Stack>
      </PrimaryCard>
      <ConfirmDialog id="dlgDeleteBranch" open={toDelete !== null} tone="danger" title="Delete Branch" message={`Delete ${toDelete?.name ?? ''}? This cannot be undone.`} confirmLabel="Delete" onConfirm={handleDelete} onCancel={() => { setToDelete(null) }} />
    </Stack>
  )
  //#endregion
}
