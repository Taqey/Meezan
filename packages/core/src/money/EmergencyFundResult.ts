export interface EmergencyFundResult {
  months: number;
  monthlyNeed: number;
  target: number;
  /** Part of the usual surplus that the plan keeps for the emergency fund, 0 to 1. */
  share: number;
}
