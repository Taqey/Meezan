import type { CoverBody } from '@meezan/core/contracts/money/CoverBody';
import type { MoneyWriteResultDto } from '@meezan/core/contracts/money/MoneyWriteResultDto';
import { api } from '@/lib/apiClient';

export const coverSpending = (body: CoverBody) => api.post<MoneyWriteResultDto>('/money/cover', body);
