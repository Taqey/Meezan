import type { BreakdownSliceDto } from '@meezan/core/contracts/money/BreakdownSliceDto';
import type { BulkExpensesBody } from '@meezan/core/contracts/money/BulkExpensesBody';
import type { ExpenseBody } from '@meezan/core/contracts/money/ExpenseBody';
import type { ExpenseDto } from '@meezan/core/contracts/money/ExpenseDto';
import type { MoneyWriteResultDto } from '@meezan/core/contracts/money/MoneyWriteResultDto';
import type { StatsUnit } from '@meezan/core/contracts/money/StatsUnit';
import type { UsualExpenseDto } from '@meezan/core/contracts/money/UsualExpenseDto';
import type { PageDto } from '@meezan/core/contracts/common/PageDto';
import { api } from '@/lib/apiClient';

export interface ExpenseQuery {
  from?: string;
  to?: string;
  categoryId?: number;
  page: number;
  pageSize: number;
}

export const expensesApi = {
  list: (query: ExpenseQuery, signal?: AbortSignal) => api.get<PageDto<ExpenseDto>>('/money/expenses', { query: { ...query }, signal }),
  usual: (signal?: AbortSignal) => api.get<UsualExpenseDto[]>('/money/expenses/usual', { signal }),
  update: (id: number, body: ExpenseBody) => api.put<MoneyWriteResultDto>(`/money/expenses/${id}`, body),
  remove: (id: number) => api.delete<MoneyWriteResultDto>(`/money/expenses/${id}`),
  addMany: (body: BulkExpensesBody) => api.post<MoneyWriteResultDto>('/money/expenses/bulk', body),
  breakdown: (query: { unit: StatsUnit; key: string; parentId?: number }, signal?: AbortSignal) => api.get<BreakdownSliceDto[]>('/money/stats/breakdown', { query, signal }),
  closeMonth: () => api.post<MoneyWriteResultDto>('/money/month/close'),
};
