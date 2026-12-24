import type { EmergencyFact } from './EmergencyFact';

/** The emergency fund's part of the money in hand. */
export interface EmergencyPartDto {
  /** Still to move this month. */
  amount: number;
  /** Already moved this month. */
  moved: number;
  /** Of the income of this month. */
  percent: number;
  facts: EmergencyFact[];
}
