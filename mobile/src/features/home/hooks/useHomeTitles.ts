import type { PeriodDto } from '@meezan/core/contracts/money/PeriodDto';
import { cairoToday } from '@/lib/dates/cairoToday';
import { dayParts } from '@/lib/dates/dayParts';
import { useDates } from '@/lib/dates/useDates';
import { useAccount } from '@/lib/queries/useAccount';
import { useLocale } from '@/providers/useLocale';

/** The name of the running month and where its money came from. Nothing is said about when the next money comes: we do not know. */
export function useHomeTitles(period: PeriodDto) {
  const { t, count } = useLocale();
  const dates = useDates();
  const kinds = useAccount().data?.details?.incomeKinds ?? ['salary'];
  const { month, day } = dayParts(period.start);
  const name = dates.month(month);
  const daily = kinds.length > 0 && kinds.every((k) => k === 'daily');
  const next = period.startedBy === 'payment' ? (period.start === cairoToday() ? t('home.next.todayMoney') : t('home.next.lastMoney', { date: dates.near(period.start) }))
    : daily ? t('home.next.month', { days: count('day', period.daysLeft ?? 0) }) : t('home.next.none');
  return { title: kinds.includes('salary') && day > 5 && period.startedBy === 'payment' ? t('home.salaryOf', { month: name }) : name, next };
}
