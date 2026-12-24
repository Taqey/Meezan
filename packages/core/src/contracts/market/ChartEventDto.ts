import type { Day } from '../common/Day';

export interface ChartEventDto {
  t: Day;
  /** `split` covers bonus shares and splits. It is worked out from prices, never an announcement. */
  kind: 'dividend' | 'split';
  amount?: number;
  /** What older prices were multiplied by: 0.5 is one free share for each share held. */
  ratio?: number;
  /** The day may be a few days off. */
  isApproximate?: boolean;
}
