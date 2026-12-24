import type { AlertDto } from '@meezan/core/contracts/account/AlertDto';
import type { FundDetailDto } from '@meezan/core/contracts/market/FundDetailDto';
import type { StockDetailDto } from '@meezan/core/contracts/market/StockDetailDto';
import { api } from '@/lib/apiClient';

export const watchApi = {
  alerts: (signal?: AbortSignal) => api.get<AlertDto[]>('/alerts', { signal }),
  add: (body: Pick<AlertDto, 'kind' | 'code' | 'rule' | 'threshold'>) => api.post<{ id: number }>('/alerts', body),
  switch: (id: number, isOn: boolean) => api.put(`/alerts/${id}`, { isOn }),
  remove: (id: number) => api.delete(`/alerts/${id}`),
  stock: (code: string, signal?: AbortSignal) => api.get<StockDetailDto>(`/market/stocks/${encodeURIComponent(code)}`, { signal }),
  fund: (code: string, signal?: AbortSignal) => api.get<FundDetailDto>(`/market/funds/${encodeURIComponent(code)}`, { signal }),
};
