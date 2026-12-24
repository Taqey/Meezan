import type { FavouriteDividendDto } from '@meezan/core/contracts/account/FavouriteDividendDto';
import type { Day } from '@meezan/core/contracts/common/Day';
import { cairoToday } from '@/lib/dates/cairoToday';
import { remindOn } from '@/lib/dividends/dividendNews';

export interface DividendReminder {
  id: string;
  on: Day;
  dividend: FavouriteDividendDto;
}

/** One reminder for each coming dividend of a saved stock. A day that has passed is left to the notices page. */
export function dividendReminders(list: readonly FavouriteDividendDto[]): DividendReminder[] {
  const today = cairoToday();
  return list.map((x) => ({ id: `dividend-${x.code}-${x.exDay}`, on: remindOn(x), dividend: x })).filter((x) => x.on > today);
}
