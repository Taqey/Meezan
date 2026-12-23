import type { Day } from '../common/Day';
import type { PaymentDestination } from './PaymentDestination';
import type { PaymentKind } from './PaymentKind';

/** salary, job and ownerDraw start a new month; leftover says where the old month's money goes. */
export interface PaymentBody {
  clientId: string;
  kind: PaymentKind;
  amount: number;
  on: Day;
  destination?: PaymentDestination;
  leftover?: 'savings' | 'keep';
}
