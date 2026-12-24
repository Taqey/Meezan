import type { PeriodPayment } from './PeriodPayment';

export interface PeriodIncomeInput {
  payments: PeriodPayment[];
  /** What was left of the previous period and stayed with the user. */
  carriedOver?: number;
}
