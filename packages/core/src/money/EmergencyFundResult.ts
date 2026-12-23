export interface EmergencyFundResult {
  months: number;
  monthlyNeed: number;
  target: number;
  /** Part of the surplus that goes to the emergency fund, 0 to 1. */
  share: number;
  suggestedTransfer: number;
  monthsToFinish?: number;
}
