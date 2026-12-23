import type { IncomeKind } from '../contracts/account/IncomeKind';
import type { Day } from '../contracts/common/Day';

export interface ResolvePeriodInput {
  today: Day;
  setupDay: Day;
  incomeKinds: IncomeKind[];
  salaryFromDay?: number;
  /** The answer given at setup inside the payday window. */
  salaryArrived?: boolean;
  /** The latest payment that starts a month. */
  lastStart?: { kind: 'salary' | 'job' | 'ownerDraw'; on: Day };
}
