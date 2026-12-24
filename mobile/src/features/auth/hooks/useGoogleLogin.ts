import { router } from 'expo-router';
import { useState } from 'react';
import { ApiError } from '@/lib/api/ApiError';
import { useErrorText } from '@/lib/errors/useErrorText';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { authApi } from '../api/authApi';
import { pickGoogleAccount } from '../api/pickGoogleAccount';
import { useAuthFlow } from './authFlowStore';
import { useSignIn } from './useSignIn';

/** One button for signing in and signing up. A new account goes on to its details, already filled from the first questions. */
export function useGoogleLogin() {
  const { t } = useLocale();
  const errorText = useErrorText();
  const signIn = useSignIn();
  const [busy, setBusy] = useState(false);
  const start = async () => {
    if (busy) return;
    setBusy(true);
    try {
      const idToken = await pickGoogleAccount();
      if (!idToken) return;
      const { session, challengeToken } = await authApi.google({ idToken });
      if (session) signIn(session);
      else if (challengeToken) { useAuthFlow.getState().set({ challengeToken }); router.push('/two-factor'); }
    } catch (error) {
      // Anything that is not our server's answer came from the picker, whose messages are for developers.
      toast(error instanceof ApiError ? errorText(error) : t('google.failed'));
    } finally {
      setBusy(false);
    }
  };
  return { busy, start };
}
