import type { MoneyWriteResultDto } from '@meezan/core/contracts/money/MoneyWriteResultDto';
import type { PayCommitmentBody } from '@meezan/core/contracts/money/PayCommitmentBody';
import { api } from '@/lib/apiClient';

/** Marks of the running month on one commitment, and taking them back. */
export const commitmentPayments = {
  pay: (id: number, body?: PayCommitmentBody) => api.post<MoneyWriteResultDto>(`/money/commitments/${id}/payment`, body),
  undoPay: (id: number) => api.delete<MoneyWriteResultDto>(`/money/commitments/${id}/payment`),
  setAside: (id: number) => api.post<MoneyWriteResultDto>(`/money/commitments/${id}/set-aside`),
  undoSetAside: (id: number) => api.delete<MoneyWriteResultDto>(`/money/commitments/${id}/set-aside`),
};
