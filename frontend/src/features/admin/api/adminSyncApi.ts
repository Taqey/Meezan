import type { PaginatedOrList } from '@meezan/core/api/PaginatedOrList';
import type { PaginationDto } from '@meezan/core/api/PaginationDto';
import { unwrapPagination } from '@meezan/core/api/unwrapPagination';
import { apiClient } from '@/lib/apiClient';
import type { JobDto, StorageHealthDto, SyncResultDto, SyncRunDto } from './adminTypes';

export interface SyncRunsFilterParams {
  source?: string;
  status?: string;
  from?: string;
  to?: string;
  search?: string;
  page?: number;
  pageSize?: number;
}

export const adminSyncApi = {
  async getHealth(): Promise<StorageHealthDto> {
    return apiClient.request<StorageHealthDto>('/api/v1/admin/health', {
      auth: true,
      skipCache: true,
    });
  },

  async getJobs(): Promise<JobDto[]> {
    return apiClient.request<JobDto[]>('/api/v1/admin/jobs', {
      auth: true,
      skipCache: true,
    });
  },

  async updateJob(name: string, isEnabled: boolean, schedule?: string): Promise<void> {
    await apiClient.request<unknown>(`/api/v1/admin/jobs/${encodeURIComponent(name)}`, {
      method: 'PUT',
      auth: true,
      body: JSON.stringify({ isEnabled, schedule: schedule ?? null }),
    });
  },

  async runJob(name: string): Promise<void> {
    await apiClient.request<unknown>(`/api/v1/admin/jobs/${encodeURIComponent(name)}/run`, {
      method: 'POST',
      auth: true,
    });
  },

  async refreshStocks(tickers: string[]): Promise<SyncResultDto> {
    return apiClient.request<SyncResultDto>('/api/v1/admin/stocks/refresh', {
      method: 'POST',
      auth: true,
      body: JSON.stringify({ tickers }),
    });
  },

  async refreshFund(code: string): Promise<SyncResultDto> {
    return apiClient.request<SyncResultDto>(
      `/api/v1/admin/funds/${encodeURIComponent(code.trim().toUpperCase())}/refresh`,
      {
        method: 'POST',
        auth: true,
      }
    );
  },

  async getSyncRuns(params: SyncRunsFilterParams): Promise<PaginationDto<SyncRunDto>> {
    const query = new URLSearchParams();
    if (params.source) query.set('source', params.source);
    if (params.status) query.set('status', params.status);
    if (params.from) query.set('from', params.from);
    if (params.to) query.set('to', params.to);
    if (params.search) query.set('search', params.search);
    query.set('page', String(params.page ?? 1));
    query.set('pageSize', String(params.pageSize ?? 20));

    const payload = await apiClient.request<PaginatedOrList<SyncRunDto>>(
      `/api/v1/admin/sync-runs?${query.toString()}`,
      { auth: true, skipCache: true }
    );
    return unwrapPagination(payload);
  },
};
