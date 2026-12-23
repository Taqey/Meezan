import type { Day } from '../contracts/common/Day';

export interface GameyaStatusResult {
  total: number;
  paid: number;
  left: number;
  endMonth: Day;
  /** Instalments that come after the payout month. */
  owedAfterPayout: number;
  payoutReached: boolean;
}
