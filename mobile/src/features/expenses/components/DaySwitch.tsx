import type { Day } from '@meezan/core/contracts/common/Day';
import { addDays } from '@meezan/core/money/dates/addDays';
import { useState } from 'react';
import { CalendarSheet } from '@/components/ui/CalendarSheet';
import { Segmented } from '@/components/ui/Segmented';
import { cairoToday } from '@/lib/dates/cairoToday';
import { useDates } from '@/lib/dates/useDates';
import { useLocale } from '@/providers/useLocale';

/** Today, yesterday, or any earlier day from the calendar. */
export function DaySwitch({ value, onChange }: { value: Day; onChange(day: Day): void }) {
  const { t } = useLocale();
  const dates = useDates();
  const [open, setOpen] = useState(false);
  const today = cairoToday();
  const yesterday = addDays(today, -1);
  const key = value === today ? 'today' : value === yesterday ? 'yesterday' : 'other';
  return (
    <>
      <Segmented
        green label={t('entry.when')} value={key} style={{ marginTop: 14, marginBottom: 8 }}
        options={[{ key: 'today', title: t('date.today') }, { key: 'yesterday', title: t('date.yesterday') }, { key: 'other', title: key === 'other' ? dates.plain(value) : t('date.otherDay') }]}
        onChange={(k) => (k === 'other' ? setOpen(true) : onChange(k === 'today' ? today : yesterday))}
      />
      <CalendarSheet key={String(open)} open={open} onClose={() => setOpen(false)} value={value} onPick={onChange} />
    </>
  );
}
