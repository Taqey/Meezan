import type { StatsDto } from '@meezan/core/contracts/money/StatsDto';
import type { StatsPeriodDto } from '@meezan/core/contracts/money/StatsPeriodDto';
import { cairoToday } from '@/lib/dates/cairoToday';
import { dayParts } from '@/lib/dates/dayParts';
import { useDates } from '@/lib/dates/useDates';
import { useLocale } from '@/providers/useLocale';

export interface PeriodView {
  key: string;
  /** Under the chart. */
  label: string;
  /** In the heading and for screen readers. */
  name: string;
  value: number;
}

/** Names of the periods, and what the chosen one is compared with. */
export function useStatsView(stats: StatsDto, selected: number) {
  const { t } = useLocale();
  const dates = useDates();
  const last = stats.periods.length - 1;
  const view = (p: StatsPeriodDto, i: number): PeriodView => {
    const { month, day } = dayParts(p.start);
    if (stats.unit === 'year') return { key: p.key, label: p.key, name: p.key, value: p.total };
    if (stats.unit === 'month') return { key: p.key, label: dates.month(month), name: dates.month(month), value: p.total };
    const date = dates.plain(p.start);
    if (stats.unit === 'day') return { key: p.key, label: String(day), name: i === last ? t('expenses.today') : date, value: p.total };
    return { key: p.key, label: `${day} ${dates.month(month)}`, name: i === last ? t('expenses.thisWeek') : t('expenses.weekOf', { date }), value: p.total };
  };
  const periods = stats.periods.map(view);
  const now = periods[selected];
  const previous = periods[selected - 1];
  const running = selected === last;
  const compare = !now || !previous ? undefined
    : stats.unit === 'month' && running ? (stats.compareWith ? { before: stats.compareWith, name: t('expenses.sameDays', { month: dates.month(dayParts(cairoToday()).month - 1) }) } : undefined)
      : { before: previous.value, name: stats.unit === 'week' ? t('expenses.before') : previous.name };
  return { periods, now, compare };
}
