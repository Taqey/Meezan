export interface MoneyInHandInput {
  income: number;
  /** From savings, from the reserve or borrowed. */
  taken: number;
  expenses: number;
  commitmentsPaid: number;
  movedToSavings: number;
}
