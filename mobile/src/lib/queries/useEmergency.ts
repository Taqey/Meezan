import type { EmergencyDto } from '@meezan/core/contracts/assistant/EmergencyDto';
import { useQuery } from '@tanstack/react-query';
import { api } from '@/lib/apiClient';
import { keys } from './keys';

export function useEmergency(enabled = true) {
  return useQuery({ queryKey: keys.emergency, enabled, queryFn: ({ signal }) => api.get<EmergencyDto>('/assistant/emergency', { signal }) });
}
