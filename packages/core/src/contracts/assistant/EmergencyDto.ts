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
  /** The target comes from the income, until there is about a month of records. */
  isEstimate?: boolean;
}
