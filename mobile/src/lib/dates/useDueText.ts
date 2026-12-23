import type { Day } from '@meezan/core/contracts/common/Day';
import { daysBetween } from '@meezan/core/money/dates/daysBetween';
import { useCallback } from 'react';
import { useLocale } from '@/providers/useLocale';
import { cairoToday } from './cairoToday';
import { useDates } from './useDates';

/** When a payment falls: "tomorrow", "in 6 days, on 1 January 2027". */
export function useDueText(): (day: Day) => string {
  const { t, count } = useLocale();
  const dates = useDates();
  return useCallback((day: Day) => {
    const left = daysBetween(cairoToday(), day);
    if (left < 0) return t('date.wasDue', { date: dates.full(day) });
    if (left === 0) return t('date.today');
    if (left === 1) return t('date.tomorrow');
    return t('date.inDaysOn', { days: count('day', left), date: dates.full(day) });
  }, [count, dates, t]);
}
