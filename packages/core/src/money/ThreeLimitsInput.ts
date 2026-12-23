export interface ThreeLimitsInput {
  income: number;
  plannedEssentials: number;
  essentialsSpent: number;
  extrasSpent: number;
  monthlyReserve: number;
  /** The part of a normal month the first period covers, otherwise 1. */
  share: number;
}
