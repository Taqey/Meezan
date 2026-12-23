import type { ExpenseDto } from './ExpenseDto';
import type { NextStepDto } from '../assistant/NextStepDto';
import type { PeriodDto } from './PeriodDto';
import type { SetupStep } from './SetupStep';
import type { ThreeLimitsDto } from './ThreeLimitsDto';

export interface HomeDto {
  ready: boolean;
  pending: SetupStep[];
  period: PeriodDto;
  inHand: number;
  reserved: number;
  monthlyShortfall?: number;
  limits: ThreeLimitsDto;
  nextStep: NextStepDto;
  recentExpenses: ExpenseDto[];
  monthTrend: number[];
  hasNotices: boolean;
}
