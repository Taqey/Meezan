export interface UsualEssentialsInput {
  usualIncome: number;
  /** What all commitments need in a month. */
  monthlyReserve: number;
  /** Essentials recorded before the running month, at most the last 90 days. */
  recorded: number;
  /** Days from the first of those records to the start of the running month. */
  recordedDays: number;
  /** On how many different days essentials were recorded. */
  daysWithRecords: number;
  /** What the user answered, without instalments. */
  told?: number;
}
