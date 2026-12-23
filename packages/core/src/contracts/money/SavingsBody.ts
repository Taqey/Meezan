import type { Day } from '../common/Day';
import type { SavingsKind } from './SavingsKind';

export interface SavingsBody {
  kind: SavingsKind;
  amount: number;
  place?: string;
  maturesOn?: Day;
}
