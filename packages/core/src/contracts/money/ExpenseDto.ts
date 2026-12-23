import type { Day } from '../common/Day';

export interface ExpenseDto {
  id: number;
  clientId: string;
  amount: number;
  categoryId: number;
  on: Day;
  note?: string;
}
