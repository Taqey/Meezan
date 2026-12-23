import type { PaymentDestination } from '../contracts/money/PaymentDestination';
import type { PaymentKind } from '../contracts/money/PaymentKind';

export interface PeriodPayment {
  kind: PaymentKind;
  amount: number;
  destination?: PaymentDestination;
}
