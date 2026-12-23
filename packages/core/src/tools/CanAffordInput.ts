export interface CanAffordInput {
  price: number;
  monthlyIncome: number;
  monthlySurplus: number;
  /** What is left of this month's extras and is not reserved. */
  extrasLeft: number;
  /** Savings above the emergency fund's target. */
  freeSavings: number;
}
