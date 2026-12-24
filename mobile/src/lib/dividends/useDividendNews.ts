import { useMemo } from 'react';
import { cairoToday } from '@/lib/dates/cairoToday';
import { dividendNews } from './dividendNews';
import type { DividendNews } from './dividendNews';
import { useDividendChoice } from './dividendChoice';
import { useFavouriteDividends } from './useFavouriteDividends';

/** Lines about dividends for the notices page and the bell. Empty when turned off, offline, or on an older server. */
export function useDividendNews(): DividendNews[] {
  const on = useDividendChoice((s) => s.on);
  const { data } = useFavouriteDividends();
  return useMemo(() => (on && data ? dividendNews(data, cairoToday()) : []), [data, on]);
}
