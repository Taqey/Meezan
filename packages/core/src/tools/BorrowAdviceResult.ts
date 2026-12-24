export interface BorrowAdviceResult {
  /**
   * fromSavings, fromEmergency: no borrowing is needed. leastCost: a need, so the cheapest way. either: paying over time costs nothing more.
   * wait: saving for it is better. avoid: a treat is not worth a debt.
   */
  advice: 'fromSavings' | 'fromEmergency' | 'leastCost' | 'either' | 'wait' | 'avoid';
  /** At this month's surplus, after the free savings; 0 when they cover it. Omitted without a surplus. */
  monthsToSave?: number;
  /** All instalments with this one, percent of the income. Omitted without an offer or an income. */
  loadPercent?: number;
  isHeavy: boolean;
}
