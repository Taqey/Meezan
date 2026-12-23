import type { CommitmentType } from './CommitmentType';
import type { Day } from '../common/Day';
import type { GameyaBody } from './GameyaBody';

export interface CommitmentBody {
  type: CommitmentType;
  name?: string;
  amount: number;
  everyMonths: number;
  nextDue: Day;
  dueDayKnown: boolean;
  paymentsLeft?: number;
  yearlyRate?: number;
  cashPrice?: number;
  paymentsTotal?: number;
  alreadyReserved: number;
  paidThisMonth?: boolean;
  gameya?: GameyaBody;
}
