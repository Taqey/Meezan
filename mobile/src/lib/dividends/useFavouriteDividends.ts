import type { FavouriteDividendDto } from '@meezan/core/contracts/account/FavouriteDividendDto';
import { useQuery } from '@tanstack/react-query';
import { api } from '@/lib/apiClient';
import { keys } from '@/lib/queries/keys';
import { useDividendChoice } from './dividendChoice';

/** Coming dividends of the saved stocks. Nothing is asked when the user turned them off. */
export function useFavouriteDividends() {
  const on = useDividendChoice((s) => s.on);
  return useQuery({ queryKey: keys.favouriteDividends, enabled: on, retry: false, queryFn: ({ signal }) => api.get<FavouriteDividendDto[]>('/favourites/dividends', { signal }) });
}
