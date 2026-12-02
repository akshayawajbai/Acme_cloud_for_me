import { useMemo, useState } from 'react'
import type { ColumnDef } from '@tanstack/react-table'
import { Eye } from '@app/components/icons/fontAwesome'
import { useNavigate } from 'react-router-dom'
import { errorMessage } from '@app/api/unwrapEnvelope'
import { DataTable, INITIAL_TABLE_STATE, actionsColumn, type TableState } from '@app/components/dataTable'
import { Dropdown } from '@app/components/formControls'
import { PageHeader, Stack } from '@app/components/layout'
import { Badge, Icon } from '@app/components/ui'
import { useTicketHeadOffices, useTickets } from '../hooks/useTickets'
import type { Ticket } from '../types/Ticket.types'
import { priorityTone, statusTone, TICKET_PATHS, TICKET_STATUS_OPTIONS, toDetailsState, toHeadOfficeOptions, toTicketQuery } from '../utils/ticketUtils'

const PAGE_TITLE = 'Reply Ticket'

/**
 * The ticket list of the admin portal (legacy `TroubleTicketingView.aspx`, `Ticket/GetTickets`): the tickets posted by head offices and branches,
 * newest first, paged and searched on the server (D-07.5), filtered by head office and status. View opens the thread, where the admin replies and
 * changes the status.
 */
export default function TicketListPage() {
  //#region States
  const [tableState, setTableState] = useState<TableState>(INITIAL_TABLE_STATE)
  const [headOfficeCode, setHeadOfficeCode] = useState<string>()
  const [status, setStatus] = useState<string>()
  //#endregion

  //#region Hooks
  const navigate = useNavigate()
  const query = useMemo(() => toTicketQuery(tableState, headOfficeCode, status), [tableState, headOfficeCode, status])
  const tickets = useTickets(query)
  const headOffices = useTicketHeadOffices()
  //#endregion

  //#region Functions
  const headOfficeOptions = useMemo(() => toHeadOfficeOptions(headOffices.data ?? []), [headOffices.data])
  //#endregion

  //#region Handlers
  const openTicket = (row: Ticket) => { void navigate(TICKET_PATHS.details, { state: toDetailsState(row) }) }

  // A new filter starts again at the first page.
  const handleHeadOffice = (value: string | undefined) => {
    setHeadOfficeCode(value)
    setTableState((state) => ({ ...state, pageIndex: 0 }))
  }

  const handleStatus = (value: string | undefined) => {
    setStatus(value)
    setTableState((state) => ({ ...state, pageIndex: 0 }))
  }
  //#endregion

  //#region Columns
  const columns = useMemo<ColumnDef<Ticket>[]>(() => [
    actionsColumn<Ticket>((row) => [
      { key: 'view', id: 'menuItemViewTicket', label: 'View', icon: <Icon as={Eye} />, onSelect: () => { void navigate(TICKET_PATHS.details, { state: toDetailsState(row) }) } },
    ], (row) => `Ticket ${row.ticketId}`),
    { accessorKey: 'ticketId', header: 'Ticket No', enableSorting: false },
    { accessorKey: 'subject', header: 'Subject', enableSorting: false },
    { accessorKey: 'headOfficeCode', header: 'Head Office', enableSorting: false },
    { accessorKey: 'branchOfficeCode', header: 'Branch Office', enableSorting: false },
    { accessorKey: 'userName', header: 'Posted By', enableSorting: false },
    { accessorKey: 'postedOn', header: 'Posted On', enableSorting: false },
    { accessorKey: 'priorityName', header: 'Priority', enableSorting: false, cell: ({ row }) => <Badge tone={priorityTone(row.original.priority)}>{row.original.priorityName}</Badge>, meta: { title: 'Priority' } },
    { accessorKey: 'statusName', header: 'Status', enableSorting: false, cell: ({ row }) => <Badge tone={statusTone(row.original.status)} dot>{row.original.statusName}</Badge>, meta: { title: 'Status' } },
    { id: 'replies', header: 'Replies', enableSorting: false, accessorFn: (row) => row.replies.length, meta: { align: 'right' } },
  ], [navigate])
  //#endregion

  //#region Render
  return (
    <Stack gap={6}>
      <PageHeader title={PAGE_TITLE} />
      <DataTable
        id="tblTickets"
        columns={columns}
        data={tickets.data?.items ?? []}
        getRowId={(row) => String(row.ticketId)}
        loading={tickets.isLoading || tickets.isFetching}
        error={tickets.error ? errorMessage(tickets.error) : null}
        onRetry={() => { void tickets.refetch() }}
        server={{ total: tickets.data?.totalCount ?? 0, state: tableState, onStateChange: setTableState }}
        onRowClick={openTicket}
        exportFileName="Tickets"
        emptyTitle="No Tickets Found"
        filters={
          <>
            <Dropdown id="ddlHeadOffice" name="ddlHeadOffice" label="Head Office" placeholder="All head offices" options={headOfficeOptions} value={headOfficeCode} onValueChange={handleHeadOffice} searchable />
            <Dropdown id="ddlTicketStatus" name="ddlTicketStatus" label="Status" placeholder="All statuses" options={TICKET_STATUS_OPTIONS} value={status} onValueChange={handleStatus} />
          </>
        }
      />
    </Stack>
  )
  //#endregion
}
