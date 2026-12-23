import type { IncomeKind } from '../account/IncomeKind';

/** Usual income. The range is only for salaries: the days it usually arrives. */
export interface IncomeSourceDto {
  kind: IncomeKind;
  usualAmount: number;
  fromDay?: number;
  toDay?: number;
}
