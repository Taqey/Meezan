import type { UserSettingsDto } from '@meezan/core/contracts/account/UserSettingsDto';
import { useCallback } from 'react';
import { api } from '@/lib/apiClient';
import { useSession } from '@/lib/session/sessionStore';
import { usePreferences } from './preferencesStore';

/** Changes a choice on the phone at once and tells the server; the phone wins when there is no network. */
export function useSettingsSync(): (change: Partial<UserSettingsDto>) => void {
  const update = usePreferences((s) => s.update);
  return useCallback((change) => {
    update(change);
    if (useSession.getState().status !== 'in') return;
    const { update: _, ...settings } = usePreferences.getState();
    void api.put('/settings', settings).catch(() => undefined);
  }, [update]);
}
