import { useMemo, useState } from 'react'
import { MonthCalendar, currentMonth, type CalendarEvent } from '@app/components/calendar'
import { AreaChartCard, BarChartCard, DonutChartCard } from '@app/components/charts'
import { notify } from '@app/components/feedback'
import { CommonSwitch } from '@app/components/formControls'
import { Grid, Row, Stack } from '@app/components/layout'
import { PrimaryCard } from '@app/components/ui'
import { EMPLOYEES_BY_BRANCH, MONTHLY_EXPENSES, NO_DATA, VOUCHERS_BY_STATUS, sampleCalendarEvents } from '../../utils/componentLibraryUtils'

const PAGE_TITLE = 'Component Library'

/** The chart cards (bar, area, donut, the no-data state) and MonthCalendar. */
export default function ChartsDemo() {
  //#region States
  const [month, setMonth] = useState(currentMonth)
  const [loading, setLoading] = useState(false)
  const [mondayFirst, setMondayFirst] = useState(false)
  //#endregion

  //#region Hooks
  const events = useMemo<CalendarEvent[]>(() => sampleCalendarEvents(), [])
  //#endregion

  //#region Render
  return (
    <Stack gap={4}>
      <Grid cols={2}>
        <BarChartCard title="Employees By Branch" description="BarChartCard: categories with a value label on each bar." data={EMPLOYEES_BY_BRANCH} />
        <AreaChartCard title="Monthly Expenses" description="AreaChartCard: a trend; the tooltip shows the change against the previous point." data={MONTHLY_EXPENSES} />
        <DonutChartCard title="Vouchers By Status" description="DonutChartCard: parts of a whole, with the total in the centre." data={VOUCHERS_BY_STATUS} totalLabel="Vouchers" />
        <BarChartCard title="Quarterly Claims" description="Every value zero: the card shows emptyTitle and emptyDescription instead of an empty plot." data={NO_DATA} height={200} emptyTitle="No Claims Yet" emptyDescription="Claims appear here once they are filed." />
      </Grid>
      <PrimaryCard id="cardMonthCalendar" title="Month Calendar" description="A month grid with events; the page owns the month and the events. Tones, a multi-day span, +N More after maxEventsPerDay, weekStartsOn, loading skeletons, onEventClick and onDayClick.">
        <Stack gap={3}>
          <Row wrap gap={6}>
            <CommonSwitch name="chkCalendarLoading" label="Loading" checked={loading} onCheckedChange={setLoading} />
            <CommonSwitch name="chkCalendarMonday" label="Week Starts On Monday" checked={mondayFirst} onCheckedChange={setMondayFirst} />
          </Row>
          <MonthCalendar
            id="calEvents"
            month={month}
            onMonthChange={setMonth}
            events={events}
            loading={loading}
            weekStartsOn={mondayFirst ? 1 : 0}
            maxEventsPerDay={2}
            onEventClick={(event) => { notify.info(PAGE_TITLE, event.title) }}
            onDayClick={(isoDate) => { notify.info(PAGE_TITLE, isoDate) }}
          />
        </Stack>
      </PrimaryCard>
    </Stack>
  )
  //#endregion
}
