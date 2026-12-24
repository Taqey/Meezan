import type { IncomeKind } from '../contracts/account/IncomeKind';

export interface EmergencyFundInput {
  incomeKinds: IncomeKind[];
  dependants: number;
  hasSecondIncome?: boolean | null;
  essentials: number;
  monthlyReserve: number;
  usualIncome: number;
  saved: number;
}
