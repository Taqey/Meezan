import type { SessionDto } from '@meezan/core/contracts/account/SessionDto';
import { useQueryClient } from '@tanstack/react-query';
import { router } from 'expo-router';
import type { Href } from 'expo-router';
import { useCallback } from 'react';
import { api } from '@/lib/apiClient';
import { useReturnPath } from '@/lib/session/returnPathStore';
import { useSession } from '@/lib/session/sessionStore';

/** Opens the app with a fresh session and nothing left from another account, on the page that was asked for if there was one. */
export function useSignIn(): (session: SessionDto, to?: '/home' | '/lock-offer') => void {
  const client = useQueryClient();
  return useCallback((session, to = '/home') => {
    api.forget();
    client.clear();
    useSession.getState().save(session);
    if (router.canDismiss()) router.dismissAll();
    router.replace(to === '/home' ? ((useReturnPath.getState().take() ?? to) as Href) : to);
  }, [client]);
}
