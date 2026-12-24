import type { CommitmentBody } from '@meezan/core/contracts/money/CommitmentBody';
import type { MoneyWriteResultDto } from '@meezan/core/contracts/money/MoneyWriteResultDto';
import { api } from '@/lib/apiClient';

export const commitmentsApi = {
  add: (body: CommitmentBody) => api.post<{ id: number }>('/money/commitments', body),
  update: (id: number, body: CommitmentBody) => api.put<{ id: number }>(`/money/commitments/${id}`, body),
  remove: (id: number) => api.delete(`/money/commitments/${id}`),
  receivePayout: (id: number) => api.post<MoneyWriteResultDto>(`/money/commitments/${id}/payout`),
};
