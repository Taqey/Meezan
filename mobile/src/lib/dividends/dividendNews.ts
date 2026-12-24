import type { FavouriteDividendDto } from '@meezan/core/contracts/account/FavouriteDividendDto';
import type { Day } from '@meezan/core/contracts/common/Day';
import { daysBetween } from '@meezan/core/money/dates/daysBetween';
import { sessionsBefore } from './sessionsBefore';

export interface DividendNews {
  /** `soon` is close enough to matter, `new` was announced a few days ago. */
  kind: 'soon' | 'new';
  dividend: FavouriteDividendDto;
}

const SESSIONS = 2;
const NEW_FOR_DAYS = 3;

/** The day the phone speaks: two sessions before the share trades without the cash, so there is still one to act in. */
export const remindOn = (dividend: FavouriteDividendDto): Day => sessionsBefore(dividend.exDay, SESSIONS);

/** What is worth a line in the notices today. Each dividend appears once. */
export function dividendNews(list: readonly FavouriteDividendDto[], today: Day): DividendNews[] {
  return list.filter((x) => x.exDay > today).flatMap((dividend): DividendNews[] => {
    if (remindOn(dividend) <= today) return [{ kind: 'soon', dividend }];
    return daysBetween(dividend.firstSeenOn, today) <= NEW_FOR_DAYS ? [{ kind: 'new', dividend }] : [];
  });
}
