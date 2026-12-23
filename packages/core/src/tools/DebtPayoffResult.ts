export interface DebtPayoffResult {
  neverEnds: boolean;
  monthlyInterest: number;
  months?: number;
  interest?: number;
  monthsWithExtra?: number;
  interestSaved?: number;
}
