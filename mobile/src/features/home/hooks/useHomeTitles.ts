import type { PeriodDto } from '@meezan/core/contracts/money/PeriodDto';
import { cairoToday } from '@/lib/dates/cairoToday';
import { dayParts } from '@/lib/dates/dayParts';
import { useDates } from '@/lib/dates/useDates';
import { useAccount } from '@/lib/queries/useAccount';
import { useLocale } from '@/providers/useLocale';

/** The name of the running month and when the next money comes. */
export function useHomeTitles(period: PeriodDto) {
  const { t, count } = useLocale();
  const dates = useDates();
  const kinds = useAccount().data?.details?.incomeKinds ?? ['salary'];
  const { month, day } = dayParts(period.start);
  const name = dates.month(month);
  const salary = kinds.includes('salary');
  const left = count('day', period.daysLeft ?? 0);
  const next = salary ? (period.paydayWindow ? t('home.next.salarySoon') : t('home.next.salary', { days: left }))
    : period.startedBy === 'calendar' ? t('home.next.month', { days: left })
      : period.start === cairoToday() ? t('home.next.todayMoney') : t('home.next.lastMoney', { date: dates.near(period.start) });
  return { title: salary && day > 5 && period.startedBy === 'payment' ? t('home.salaryOf', { month: name }) : name, next, salary };
}
