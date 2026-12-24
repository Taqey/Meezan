import type { SetupStep } from './SetupStep';

export interface MoneySetupDto {
  usualIncome: number;
  /** What the user said, otherwise what was recorded, otherwise a guess. Instalments are not in it. */
  essentials: number;
  /** A guess: half of the income. */
  essentialsEstimated?: boolean;
  essentialsTold?: boolean;
  /** What is really spent, only when it is far from what the user said and they were not asked yet. */
  essentialsSpent?: number;
  extrasLimit: number;
  pending: SetupStep[];
}
