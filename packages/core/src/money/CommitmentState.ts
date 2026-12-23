import type { Day } from '../contracts/common/Day';
import type { CommitmentType } from '../contracts/money/CommitmentType';
import type { GameyaBody } from '../contracts/money/GameyaBody';

/** everyMonths is 0 for something that happens once. */
export interface CommitmentState {
  type: CommitmentType;
  amount: number;
  everyMonths: number;
  nextDue: Day;
  reservedSoFar: number;
  paymentsLeft?: number;
  /** Present once this month is paid: the reserve the commitment had then. */
  paidReserve?: number;
  /** For a credit card this is the balance. */
  cashPrice?: number;
  gameya?: GameyaBody;
}
