import { router } from 'expo-router';
import { useState } from 'react';
import { Btn } from '@/components/ui/Btn';
import { Field } from '@/components/ui/Field';
import { Header } from '@/components/ui/Header';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useBusy } from '@/lib/motion/useBusy';
import { isEmail } from '@/lib/profile/validators';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { authApi } from '../api/authApi';
import { useAuthFlow } from '../hooks/authFlowStore';

export function ForgotScreen() {
  const { t } = useLocale();
  const errorText = useErrorText();
  const [email, setEmail] = useState(useAuthFlow.getState().email);
  const [error, setError] = useState('');
  const { phase, run } = useBusy();
  const send = () => {
    if (!isEmail(email)) { setError(t('email.error')); return; }
    void run(() => authApi.forgot(email.trim()), () => { useAuthFlow.getState().set({ email: email.trim() }); router.push('/verify-reset'); }, (cause) => setError(errorText(cause)));
  };
  return (
    <Screen header={<Header onBack={goBack} />} footer={<Btn testID="next" title={t('forgot.submit')} phase={phase} onPress={send} />}>
      <Title title={t('forgot.title')} note={t('forgot.note')} />
      <Field testID="email" latin label={t('email.label')} value={email} onChange={(v) => { setEmail(v); setError(''); }} good={isEmail(email)} error={error || undefined} keyboardType="email-address" inputMode="email" autoComplete="email" onSubmitEditing={send} />
    </Screen>
  );
}
