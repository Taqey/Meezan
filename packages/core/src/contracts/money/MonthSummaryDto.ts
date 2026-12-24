import type { PeriodDto } from './PeriodDto';

export interface MonthSummaryDto {
  period: PeriodDto;
  received: number;
  extraIncome: number;
  /** Not income: from savings, the emergency fund or borrowed. */
  fromSavings: number;
  essentials: number;
  extras: number;
  commitments: number;
  movedToSavings: number;
  movedToEmergency: number;
  left: number;
  isClosed: boolean;
}
