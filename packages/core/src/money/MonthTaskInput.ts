import type { CommitmentType } from '../contracts/money/CommitmentType';
import type { Day } from '../contracts/common/Day';

/** One commitment as this month sees it. */
export interface MonthTaskInput {
  id: number;
  type: CommitmentType;
  name: string;
  amount: number;
  everyMonths: number;
  nextDue: Day;
  dueDayKnown: boolean;
  /** This month's part, or what the payment took from the hand once paid. */
  monthlyReserve: number;
  /** Set aside in earlier months. */
  reservedSoFar: number;
  isFinished: boolean;
  yearlyRate: number;
  /** This month's payment, with the due date it covered. */
  paid?: { on: Day; dueOn: Day; amount: number };
  isSetAside: boolean;
}
