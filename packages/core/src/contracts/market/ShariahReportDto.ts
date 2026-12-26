import type { ShariahOpinionDto } from './ShariahOpinionDto';
import type { ShariahStandardDto } from './ShariahStandardDto';
import type { ShariahState } from './ShariahState';

export interface ShariahReportDto {
  state: ShariahState;
  decidedBy: string[];
  hasBoard: boolean;
  activityOk?: boolean;
  prohibitedIncome?: number;
  interestDebt?: number;
  purificationPerShare?: number;
  standards: ShariahStandardDto[];
  opinions: ShariahOpinionDto[];
}
