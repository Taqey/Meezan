import type { EmergencyFact } from '../money/EmergencyFact';

export interface EmergencyDto {
  saved: number;
  target: number;
  months: number;
  monthlyNeed: number;
  /** Still to move this month, the same amount as on home. */
  suggestedTransfer: number;
  /** Of the income of this month; 0 before any income is recorded. */
  percent: number;
  facts: EmergencyFact[];
  monthsToFinish?: number;
  movedThisMonth: boolean;
  /** Used this month. */
  taken?: number;
  /** Months to put it back at this month's pace. */
  refillMonths?: number;
  /** The target stands on a guess of the essentials. */
  isEstimate?: boolean;
}
