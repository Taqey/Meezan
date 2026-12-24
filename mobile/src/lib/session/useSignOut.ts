import { useQueryClient } from '@tanstack/react-query';
import { useCallback } from 'react';
import { api } from '@/lib/apiClient';
import { forgetSavedFile } from '@/lib/files/saveText';
import { useSession } from './sessionStore';

/** Leaves the account on this phone; the guard of the signed-in pages then shows the way in. The server is told, but a missing network never keeps anyone inside. */
export function useSignOut(): (why?: 'left' | 'deleted') => void {
  const client = useQueryClient();
  return useCallback((why = 'left') => {
    const refreshToken = useSession.getState().session?.refreshToken;
    if (refreshToken && why === 'left') void api.post('/auth/logout', { refreshToken }).catch(() => undefined);
    useSession.getState().save(null, why);
    api.forget();
    client.clear();
    forgetSavedFile();
  }, [client]);
}
