import type { Day } from '../common/Day';

export interface ExpenseBody {
  clientId: string;
  amount: number;
  categoryId: number;
  on: Day;
  note?: string;
}
