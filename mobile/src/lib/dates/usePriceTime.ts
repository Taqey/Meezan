import type { Day } from '@meezan/core/contracts/common/Day';
import type { Instant } from '@meezan/core/contracts/common/Instant';
import { daysBetween } from '@meezan/core/money/dates/daysBetween';
import { isolate } from '@/lib/i18n/isolate';
import { useLocale } from '@/providers/useLocale';
import { cairoClock } from './cairoClock';
import { cairoToday } from './cairoToday';
import { useDates } from './useDates';

/** When a price is from, in words. After yesterday the day is said in full, so an old price never looks like today's. */
export function usePriceTime(): (on: Day, at?: Instant) => string {
  const { t } = useLocale();
  const dates = useDates();
  return (on, at) => {
    const day = daysBetween(on, cairoToday()) > 1 ? dates.withWeekday(on) : dates.near(on);
    if (!at) return day;
    const { time, isMorning } = cairoClock(at);
    return t('gold.dayTime', { day, time: t(isMorning ? 'gold.am' : 'gold.pm', { time: isolate(time) }) });
  };
}
