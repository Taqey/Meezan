import type { PurificationBody } from '../contracts/market/PurificationBody';

export interface PurificationInput extends Omit<PurificationBody, 'ticker'> {
  /** Percent of income to purify, from the method's own source. */
  rate?: number;
  /** Yearly prohibited income of one share. */
  prohibitedPerShare?: number;
}
