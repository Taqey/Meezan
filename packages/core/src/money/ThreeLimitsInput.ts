/** Only what was recorded this month, and the instalments the user told us about. No estimate takes anything. */
export interface ThreeLimitsInput {
  income: number;
  essentialsSpent: number;
  extrasSpent: number;
  monthlyReserve: number;
}
