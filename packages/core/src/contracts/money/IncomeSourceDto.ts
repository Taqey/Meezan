import type { IncomeKind } from '../account/IncomeKind';

/** What usually comes in a month. A salary follows the last one recorded. */
export interface IncomeSourceDto {
  kind: IncomeKind;
  usualAmount: number;
}
