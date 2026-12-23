export interface ZakatInput {
  savings: number;
  /** Price of a gram of 21k gold. */
  gold21Price: number;
  /** Which opinion on debts the user follows. */
  deduct: 'none' | 'year' | 'all';
  debtThisYear: number;
  debtAll: number;
}
