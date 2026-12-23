import type { SavingsBody } from '@meezan/core/contracts/money/SavingsBody';
import { api } from '@/lib/apiClient';

export const savingsApi = {
  add: (body: SavingsBody) => api.post<{ id: number }>('/money/savings', body),
  update: (id: number, body: SavingsBody) => api.put<{ id: number }>(`/money/savings/${id}`, body),
  remove: (id: number) => api.delete(`/money/savings/${id}`),
};
