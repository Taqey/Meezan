import type { IncomeKind } from '../contracts/account/IncomeKind';

export interface EmergencyFundInput {
  incomeKinds: IncomeKind[];
  dependants: number;
  hasSecondIncome?: boolean | null;
  essentials: number;
  monthlyReserve: number;
  saved: number;
  /** Surplus of the usual month. */
  surplus: number;
}
