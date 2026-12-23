import type { MoneyWriteResultDto } from '@meezan/core/contracts/money/MoneyWriteResultDto';
import type { PaymentBody } from '@meezan/core/contracts/money/PaymentBody';
import { api } from '@/lib/apiClient';

export const addPayment = (body: PaymentBody) => api.post<MoneyWriteResultDto>('/money/payments', body);
/** Only the latest payment can be undone. */
export const undoPayment = (id: number) => api.delete(`/money/payments/${id}`);
