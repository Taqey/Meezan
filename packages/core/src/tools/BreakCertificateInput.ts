export interface BreakCertificateInput {
  amount: number;
  rate: number;
  monthsLeft: number;
  /** What the bank hands back when it is broken today. Banks count the penalty in different ways, so the amount is asked, not a percentage. */
  refund: number;
  newRate: number;
}
