import type { MoneyWriteResultDto } from '@meezan/core/contracts/money/MoneyWriteResultDto';
import { api } from '@/lib/apiClient';

export const moveToEmergency = (amount: number) => api.post<MoneyWriteResultDto>('/money/savings/transfer', { amount });
