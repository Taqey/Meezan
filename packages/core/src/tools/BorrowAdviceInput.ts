/** need: treatment, a home repair, something work needs. useful: can wait. extra: a treat. */
export type BorrowPurpose = 'need' | 'useful' | 'extra';

export interface BorrowAdviceInput {
  purpose: BorrowPurpose;
  /** What it costs in cash, or the amount to borrow. */
  price: number;
  /** The offer, when there is one. */
  borrow?: { monthly: number; extraCost: number };
  /** The usual month. All zero when it is not known yet. */
  income: number;
  monthlyReserve: number;
  surplus: number;
  /** Savings above what the emergency fund still needs. */
  freeSavings: number;
  emergencyFund: number;
}
