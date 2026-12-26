import type { PaginatedOrList } from '@meezan/core/api/PaginatedOrList';
import type { PaginationDto } from '@meezan/core/api/PaginationDto';
import { unwrapPagination } from '@meezan/core/api/unwrapPagination';
import { apiClient } from '@/lib/apiClient';
import type { AdminAuditDto } from './adminTypes';

export interface AuditFilterParams {
  entity?: string;
  id?: string;
  action?: string;
  from?: string;
  to?: string;
  page?: number;
  pageSize?: number;
}

export const adminAuditApi = {
  async getAuditLogs(params: AuditFilterParams): Promise<PaginationDto<AdminAuditDto>> {
    const query = new URLSearchParams();
    if (params.entity) query.set('entity', params.entity);
    if (params.id) query.set('id', params.id);
    if (params.action) query.set('action', params.action);
    if (params.from) query.set('from', params.from);
    if (params.to) query.set('to', params.to);
    query.set('page', String(params.page ?? 1));
    query.set('pageSize', String(params.pageSize ?? 20));

    const payload = await apiClient.request<PaginatedOrList<AdminAuditDto>>(
      `/api/v1/admin/audit?${query.toString()}`,
      { auth: true, skipCache: true }
    );
    return unwrapPagination(payload);
  },
};
