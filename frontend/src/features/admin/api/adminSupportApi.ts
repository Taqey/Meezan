import type { PaginatedOrList } from '@meezan/core/api/PaginatedOrList';
import type { PaginationDto } from '@meezan/core/api/PaginationDto';
import { unwrapPagination } from '@meezan/core/api/unwrapPagination';
import { apiClient } from '@/lib/apiClient';
import type { AdminSupportMessageDto } from './adminTypes';

export interface SupportFilterParams {
  status?: string;
  topic?: string;
  q?: string;
  page?: number;
  pageSize?: number;
}

export const adminSupportApi = {
  async getMessages(params: SupportFilterParams): Promise<PaginationDto<AdminSupportMessageDto>> {
    const query = new URLSearchParams();
    if (params.status) query.set('status', params.status);
    if (params.topic) query.set('topic', params.topic);
    if (params.q) query.set('q', params.q);
    query.set('page', String(params.page ?? 1));
    query.set('pageSize', String(params.pageSize ?? 20));

    const payload = await apiClient.request<PaginatedOrList<AdminSupportMessageDto>>(
      `/api/v1/admin/support?${query.toString()}`,
      { auth: true, skipCache: true }
    );
    return unwrapPagination(payload);
  },

  async updateStatus(id: number, status: 'open' | 'resolved' | 'closed'): Promise<void> {
    await apiClient.request<unknown>(`/api/v1/admin/support/${id}`, {
      method: 'PUT',
      auth: true,
      body: JSON.stringify({ status }),
    });
  },
};
