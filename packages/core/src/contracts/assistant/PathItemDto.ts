import type { PathState } from './PathState';
import type { RiskBand } from './RiskBand';

export interface PathItemDto {
  code: 'budget' | 'emergency' | 'debts' | 'invest';
  state: PathState;
  amount?: number;
  target?: number;
  hasHighDebt?: boolean;
  /** This month's part is done. */
  isMonthDone?: boolean;
  band?: RiskBand;
  started?: boolean;
}
