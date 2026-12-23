import type { Day } from '../contracts/common/Day';
import type { GameyaBody } from '../contracts/money/GameyaBody';

export interface GameyaStatusInput {
  today: Day;
  amount: number;
  paidThisMonth: boolean;
  gameya: GameyaBody;
}
