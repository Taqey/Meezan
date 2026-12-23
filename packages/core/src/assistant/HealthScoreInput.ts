export interface HealthScoreInput {
  saved: number;
  target: number;
  /** Monthly payments of real debts, not dated expenses. */
  debtPayments: number;
  usualIncome: number;
  usualSurplus: number;
  extrasSpent: number;
  extrasLimit: number;
}
