import type { IncomeKind } from '../contracts/account/IncomeKind';

export interface EmergencyTransferInput {
  incomeKinds: IncomeKind[];
  /** What arrived this month and stayed, without what was left from the month before. */
  income: number;
  carriedOver: number;
  usualIncome: number;
  /** Of the usual month. */
  essentials: number;
  /** Not recorded yet: half of what arrived stands in for the essentials. */
  isEstimate: boolean;
  monthlyReserve: number;
  monthlyNeed: number;
  target: number;
  /** Now, with what moved this month in it. */
  saved: number;
  moved: number;
  topDebtRate: number;
}
