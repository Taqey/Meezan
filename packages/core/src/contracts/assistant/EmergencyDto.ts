export interface EmergencyDto {
  saved: number;
  target: number;
  months: number;
  monthlyNeed: number;
  suggestedTransfer: number;
  monthsToFinish?: number;
  movedThisMonth: boolean;
  /** The target comes from the income, until there is about a month of records. */
  isEstimate?: boolean;
}
