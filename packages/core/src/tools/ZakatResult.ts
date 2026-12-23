export interface ZakatResult {
  nisab: number;
  deducted: number;
  isDue: boolean;
  amount: number;
  shortOfNisab?: number;
  /** What the other opinion gives, when it changes the amount. */
  amountWithoutDeduction?: number;
  amountDeductingAll?: number;
}
