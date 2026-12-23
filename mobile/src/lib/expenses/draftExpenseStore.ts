import type { Day } from '@meezan/core/contracts/common/Day';
import type { ExpenseDto } from '@meezan/core/contracts/money/ExpenseDto';
import { create } from 'zustand';

/** The expense being changed; empty for a new one. */
export const useEditedExpense = create<{ expense: (Omit<ExpenseDto, 'id' | 'on'> & { id?: number; on: Day }) | null; edit(expense: (Omit<ExpenseDto, 'id'> & { id?: number }) | null): void }>((set) => ({
  expense: null,
  edit: (expense) => set({ expense }),
}));
