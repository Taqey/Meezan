import type { Day } from '@meezan/core/contracts/common/Day';
import { daysBetween } from '@meezan/core/money/dates/daysBetween';
import { useMemo } from 'react';
import { isolate } from '@/lib/i18n/isolate';
import type { TextKey } from '@/lib/i18n/types';
import { useLocale } from '@/providers/useLocale';
import { cairoToday } from './cairoToday';
import { dayParts } from './dayParts';
import { useMonthName } from './useMonthName';

/** Dates in words. */
export function useDates() {
  const { t } = useLocale();
  const month = useMonthName();
  return useMemo(() => {
    const plain = (day: Day) => { const p = dayParts(day); return `${isolate(String(p.day))} ${month(p.month)}`; };
    return {
      month,
      /** "24 December" */
      plain,
      /** "24 December 2026" */
      full: (day: Day) => `${plain(day)} ${isolate(String(dayParts(day).year))}`,
      /** "December 2026" */
      monthYear: (day: Day) => { const p = dayParts(day); return `${month(p.month)} ${isolate(String(p.year))}`; },
      /** "Today", "Yesterday" or the date. */
      near: (day: Day) => { const ago = daysBetween(day, cairoToday()); return ago === 0 ? t('date.today') : ago === 1 ? t('date.yesterday') : plain(day); },
      /** "Thursday 24 December" */
      withWeekday: (day: Day) => `${t(`weekday.${new Date(`${day}T00:00:00Z`).getUTCDay()}` as TextKey)} ${plain(day)}`,
    };
  }, [month, t]);
}
