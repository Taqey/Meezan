import type { SessionDto } from '@meezan/core/contracts/account/SessionDto';
import { router } from 'expo-router';
import { useRef, useState } from 'react';
import { Btn } from '@/components/ui/Btn';
import { CodeInput } from '@/components/ui/CodeInput';
import { Field } from '@/components/ui/Field';
import { Header } from '@/components/ui/Header';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useBusy } from '@/lib/motion/useBusy';
import { useLocale } from '@/providers/useLocale';
import { authApi } from '../api/authApi';
import { useAuthFlow } from '../hooks/authFlowStore';
import { useSignIn } from '../hooks/useSignIn';

export function TwoFactorScreen() {
  const { t } = useLocale();
  const errorText = useErrorText();
  const signIn = useSignIn();
  const challengeToken = useAuthFlow((s) => s.challengeToken);
  const [recovery, setRecovery] = useState(false);
  const [code, setCode] = useState('');
  const [error, setError] = useState('');
  const session = useRef<SessionDto | null>(null);
  const { phase, run } = useBusy();
  if (recovery) {
    const send = () => void run(() => authApi.twoFactor({ challengeToken, code: code.trim() }), (s) => signIn(s), (cause) => setError(errorText(cause)));
    return (
      <Screen header={<Header onBack={() => setRecovery(false)} />} footer={<Btn title={t('login.submit')} disabled={code.trim().length < 6} phase={phase} onPress={send} />}>
        <Title title={t('two.recoveryTitle')} note={t('two.recoveryNote')} />
        <Field latin label={t('two.recoveryLabel')} value={code} onChange={(v) => { setCode(v.toUpperCase()); setError(''); }} error={error || undefined} onSubmitEditing={send} />
      </Screen>
    );
  }
  return (
    <Screen header={<Header onBack={() => router.back()} />} footer={<LinkBtn title={t('two.recovery')} onPress={() => setRecovery(true)} />}>
      <Title title={t('two.title')} note={t('two.note')} />
      <CodeInput errorText={errorText} onCode={async (value) => { session.current = await authApi.twoFactor({ challengeToken, code: value }); }} onAccepted={() => { if (session.current) signIn(session.current); }} />
    </Screen>
  );
}
