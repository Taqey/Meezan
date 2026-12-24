export interface UsualEssentialsResult {
  amount: number;
  /** A guess: neither told nor recorded. */
  isEstimate: boolean;
  /** What is really spent, when it is more than 15% away from what the user said. They decide. */
  spent?: number;
}
