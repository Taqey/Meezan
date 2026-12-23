import type { SetupStep } from './SetupStep';

export interface MoneySetupDto {
  usualIncome: number;
  payday?: { fromDay: number; toDay: number };
  essentials: number;
  extrasLimit: number;
  pending: SetupStep[];
}
