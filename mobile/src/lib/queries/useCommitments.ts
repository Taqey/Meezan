import type { CommitmentsDto } from '@meezan/core/contracts/money/CommitmentsDto';
import { useQuery } from '@tanstack/react-query';
import { api } from '@/lib/apiClient';
import { keys } from './keys';

export function useCommitments(enabled = true) {
  return useQuery({ queryKey: keys.commitments, enabled, queryFn: ({ signal }) => api.get<CommitmentsDto>('/money/commitments', { signal }) });
}
