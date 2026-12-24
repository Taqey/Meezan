import type { NoticeDto } from '@meezan/core/contracts/account/NoticeDto';
import { useQuery } from '@tanstack/react-query';
import { api } from '@/lib/apiClient';
import { keys } from '@/lib/queries/keys';

export function useNotices() {
  return useQuery({ queryKey: keys.notices, queryFn: ({ signal }) => api.get<NoticeDto[]>('/notices', { signal }) });
}
