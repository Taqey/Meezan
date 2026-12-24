import { router } from 'expo-router';
import { useState } from 'react';
import { Btn } from '@/components/ui/Btn';
import { Field } from '@/components/ui/Field';
import { Header } from '@/components/ui/Header';
import { PasswordRules } from '@/components/ui/PasswordRules';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useBusy } from '@/lib/motion/useBusy';
import { isPassword } from '@/lib/profile/validators';
import { toast } from '@/lib/toast/toast';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { authApi } from '../api/authApi';
import { useAuthFlow } from '../hooks/authFlowStore';
import { useSignIn } from '../hooks/useSignIn';

export function NewPasswordScreen() {
  const { t } = useLocale();
  const errorText = useErrorText();
  const signIn = useSignIn();
  const { email, resetToken } = useAuthFlow();
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const { phase, run } = useBusy();
  const send = () => {
    if (!isPassword(password)) { setError(t('password.missing')); return; }
    void run(() => authApi.reset({ email, resetToken, password }), (session) => { if (session) { signIn(session); return; } router.dismissTo('/login'); toast(t('password.changed')); }, (cause) => setError(errorText(cause)));
  };
  return (
    <Screen header={<Header onBack={goBack} />} footer={<Btn testID="next" title={t('newPassword.submit')} phase={phase} onPress={send} />}>
      <Title title={t('newPassword.title')} note={t('newPassword.note')} />
      <Field testID="password" secret latin label={t('newPassword.label')} value={password} onChange={(v) => { setPassword(v); setError(''); }} error={error || undefined} autoComplete="new-password" onSubmitEditing={send} />
      <PasswordRules value={password} />
    </Screen>
  );
}
