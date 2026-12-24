export interface UsualExpenseDto {
  categoryId: number;
  /** Over the last 90 days, in whole pounds, and in fives from 100 up. */
  averageAmount: number;
}
