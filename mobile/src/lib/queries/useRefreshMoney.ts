import { useQueryClient } from '@tanstack/react-query';
import { useCallback } from 'react';

/** One write can change every money number, so they are all read again. */
export function useRefreshMoney(): () => void {
  const client = useQueryClient();
  return useCallback(() => void client.invalidateQueries({ queryKey: ['me'] }), [client]);
}
