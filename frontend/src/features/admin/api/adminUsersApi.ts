import type { PaginatedOrList } from '@meezan/core/api/PaginatedOrList';
import type { PaginationDto } from '@meezan/core/api/PaginationDto';
import { unwrapPagination } from '@meezan/core/api/unwrapPagination';
import { apiClient } from '@/lib/apiClient';
import type { AdminUserDetailDto, AdminUserRowDto } from './adminTypes';

export interface UsersFilterParams {
  q?: string;
  role?: string;
  status?: string;
  page?: number;
  pageSize?: number;
}

export const adminUsersApi = {
  async getUsers(params: UsersFilterParams): Promise<PaginationDto<AdminUserRowDto>> {
    const query = new URLSearchParams();
    if (params.q) query.set('q', params.q);
    if (params.role) query.set('role', params.role);
    if (params.status) query.set('status', params.status);
    query.set('page', String(params.page ?? 1));
    query.set('pageSize', String(params.pageSize ?? 20));

    const payload = await apiClient.request<PaginatedOrList<AdminUserRowDto>>(
      `/api/v1/admin/users?${query.toString()}`,
      { auth: true, skipCache: true }
    );
    return unwrapPagination(payload);
  },

  async getUser(id: string): Promise<AdminUserDetailDto> {
    return apiClient.request<AdminUserDetailDto>(
      `/api/v1/admin/users/${encodeURIComponent(id)}`,
      { auth: true, skipCache: true }
    );
  },

  async updateStatus(id: string, suspended: boolean): Promise<void> {
    await apiClient.request<unknown>(
      `/api/v1/admin/users/${encodeURIComponent(id)}/status`,
      {
        method: 'PUT',
        auth: true,
        body: JSON.stringify({ suspended }),
      }
    );
  },

  async updateRole(id: string, role: string): Promise<void> {
    await apiClient.request<unknown>(
      `/api/v1/admin/users/${encodeURIComponent(id)}/role`,
      {
        method: 'PUT',
        auth: true,
        body: JSON.stringify({ role }),
      }
    );
  },
};
