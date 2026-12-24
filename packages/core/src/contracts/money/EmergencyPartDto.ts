import type { EmergencyFact } from './EmergencyFact';

/** The emergency fund's part of the money in hand. */
export interface EmergencyPartDto {
  /** Still to move this month. */
  amount: number;
  /** Already moved this month. */
  moved: number;
  /** Of the income of this month. */
  percent: number;
  /** This month's latest transfer, to take it back. */
  movementId?: number;
  /** Used this month, so nothing is asked back before the next one. */
  taken?: number;
  facts: EmergencyFact[];
}
