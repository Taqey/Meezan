import type { ExpenseDto } from './ExpenseDto';
import type { NextStepDto } from '../assistant/NextStepDto';
import type { MoneyDivisionDto } from './MoneyDivisionDto';
import type { PeriodDto } from './PeriodDto';
import type { SetupStep } from './SetupStep';
import type { ThreeLimitsDto } from './ThreeLimitsDto';

export interface HomeDto {
  ready: boolean;
  pending: SetupStep[];
  period: PeriodDto;
  inHand: number;
  /** How the money in hand is divided. Omitted before any money is recorded. */
  division?: MoneyDivisionDto;
  monthlyShortfall?: number;
  limits: ThreeLimitsDto;
  nextStep: NextStepDto;
  recentExpenses: ExpenseDto[];
  monthTrend: number[];
  hasNotices: boolean;
}
