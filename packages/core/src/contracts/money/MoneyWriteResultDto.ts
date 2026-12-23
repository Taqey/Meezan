import type { LimitWarningDto } from './LimitWarningDto';

/** The balance after the write, so the client never re-reads home just to show it. */
export interface MoneyWriteResultDto {
  id?: number;
  inHand: number;
  warning?: LimitWarningDto;
}
