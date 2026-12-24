import type { Day } from '../common/Day';

/** A coming dividend of a saved stock. */
export interface FavouriteDividendDto {
  code: string;
  name: string;
  /** The first day the share trades without this cash. */
  exDay: Day;
  /** For each share, in pounds. */
  amount: number;
  /** The day we learned of it. */
  firstSeenOn: Day;
  paidOn?: Day;
}
