import { useQueryClient } from '@tanstack/react-query';
import { router } from 'expo-router';
import { useCallback } from 'react';
import { api } from '@/lib/apiClient';
import { useSession } from './sessionStore';

/** Leaves the account on this phone. The server is told, but a missing network never keeps anyone inside. */
export function useSignOut(): (to?: '/login' | '/intro') => void {
  const client = useQueryClient();
  return useCallback((to = '/login') => {
    const refreshToken = useSession.getState().session?.refreshToken;
    if (refreshToken) void api.post('/auth/logout', { refreshToken }).catch(() => undefined);
    useSession.getState().save(null, 'left');
    api.forget();
    client.clear();
    router.replace(to);
  }, [client]);
}
