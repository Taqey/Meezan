import type { Day } from '../common/Day';
import type { GoldKarat } from './GoldKarat';
import type { SavingsKind } from './SavingsKind';

export interface SavingsBody {
  kind: SavingsKind;
  /** With `grams` the server works it out and ignores what was sent. */
  amount: number;
  place?: string;
  maturesOn?: Day;
  /** Gold by weight: always with `karat`. */
  grams?: number;
  karat?: GoldKarat;
  /** Jewellery that is worn: left out of zakat. */
  isForWearing?: boolean;
}
