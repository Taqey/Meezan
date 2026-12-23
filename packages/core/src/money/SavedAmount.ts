import type { SavingsKind } from '../contracts/money/SavingsKind';

export interface SavedAmount {
  kind: SavingsKind;
  amount: number;
  isMoneyMarket?: boolean;
}
