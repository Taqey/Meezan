import type { IncomeKind } from '../contracts/account/IncomeKind';

export interface EmergencyTransferInput {
  incomeKinds: IncomeKind[];
  /** What arrived this month and stayed, without what was left from the month before. */
  income: number;
  carriedOver: number;
  usualIncome: number;
  /** Of the usual month. */
  essentials: number;
  /** Neither told nor recorded: half of what arrived stands in for the essentials. */
  isEstimate: boolean;
  monthlyReserve: number;
  monthlyNeed: number;
  target: number;
  /** The fund now, after what moved to it and what was taken from it this month. */
  saved: number;
  moved: number;
  taken: number;
  topDebtRate: number;
}
