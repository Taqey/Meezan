import type { SetupStep } from './SetupStep';

export interface MoneySetupDto {
  usualIncome: number;
  /** Worked out from the records, never asked for. */
  essentials: number;
  /** Half of the income until there is about a month of records. */
  essentialsEstimated?: boolean;
  extrasLimit: number;
  pending: SetupStep[];
}
