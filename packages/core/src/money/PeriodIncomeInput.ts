import type { PeriodPayment } from './PeriodPayment';

export interface PeriodIncomeInput {
  /** Only a salary is known before it arrives. */
  isSalaried: boolean;
  isFirst: boolean;
  share: number;
  usualIncome: number;
  payments: PeriodPayment[];
  /** What was left of the previous period and stayed with the user. */
  carriedOver?: number;
}
