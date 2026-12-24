import type { Day } from '../common/Day';
import type { CommitmentType } from './CommitmentType';

/** One thing to do with this month's money. Done ones stay until the month ends. */
export interface MonthTaskDto {
  commitmentId: number;
  /** pay: due before the month ends. setAside: this month's share of something due later; the money stays in hand. */
  kind: 'pay' | 'setAside';
  type: CommitmentType;
  name: string;
  /** What it takes from this month's money. */
  amount: number;
  /** The whole payment, when earlier months already hold a part of it. */
  total?: number;
  dueOn: Day;
  dueDayKnown: boolean;
  isOverdue: boolean;
  isDone: boolean;
  /** Yearly interest, when it is known. */
  rate?: number;
}
