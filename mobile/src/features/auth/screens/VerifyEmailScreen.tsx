import type { SessionDto } from '@meezan/core/contracts/account/SessionDto';
import { router } from 'expo-router';
import { useRef } from 'react';
import { CodeInput } from '@/components/ui/CodeInput';
import { Header } from '@/components/ui/Header';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { useErrorText } from '@/lib/errors/useErrorText';
import { isolate } from '@/lib/i18n/isolate';
import { useDraftProfile } from '@/lib/profile/draftProfileStore';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { authApi } from '../api/authApi';
import { ResendCode } from '../components/ResendCode';
import { useAuthFlow } from '../hooks/authFlowStore';
import { useSignIn } from '../hooks/useSignIn';

export function VerifyEmailScreen() {
  const { t } = useLocale();
  const errorText = useErrorText();
  const signIn = useSignIn();
  const email = useAuthFlow((s) => s.email);
  const session = useRef<SessionDto | null>(null);
  return (
    <Screen header={<Header onBack={goBack} />} footer={<LinkBtn title={t('code.wrongEmail')} onPress={() => router.dismissTo('/register')} />}>
      <Title title={t('code.title')} note={t('code.sentTo', { email: isolate(email) })} />
      <CodeInput errorText={errorText} onCode={async (code) => { session.current = await authApi.verifyEmail({ email, code }); }} onAccepted={() => { if (session.current) { useDraftProfile.getState().clear(); signIn(session.current, '/lock-offer'); } }} />
      <ResendCode send={() => authApi.resendCode(email)} />
    </Screen>
  );
}
