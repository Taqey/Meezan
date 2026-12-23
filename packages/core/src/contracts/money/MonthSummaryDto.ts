import type { PeriodDto } from './PeriodDto';

export interface MonthSummaryDto {
  period: PeriodDto;
  received: number;
  extraIncome: number;
  fromSavings: number;
  essentials: number;
  extras: number;
  commitments: number;
  movedToSavings: number;
  left: number;
  isClosed: boolean;
}
