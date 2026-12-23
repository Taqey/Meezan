import { router } from 'expo-router';
import { useState } from 'react';
import { Text } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { Field } from '@/components/ui/Field';
import { Header } from '@/components/ui/Header';
import { PasswordRules } from '@/components/ui/PasswordRules';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { cairoToday } from '@/lib/dates/cairoToday';
import { dayParts } from '@/lib/dates/dayParts';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useBusy } from '@/lib/motion/useBusy';
import { useDraftProfile } from '@/lib/profile/draftProfileStore';
import { isPassword } from '@/lib/profile/validators';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { authApi } from '../api/authApi';
import { useAuthFlow } from '../hooks/authFlowStore';

export function RegisterPasswordScreen() {
  const { t, lang } = useLocale();
  const errorText = useErrorText();
  const draft = useDraftProfile();
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const { phase, run } = useBusy();
  const send = () => {
    if (!isPassword(password)) { setError(t('password.missing')); return; }
    void run(
      async () => {
        const [terms, privacy] = await Promise.all([authApi.legal('terms'), authApi.legal('privacy')]);
        await authApi.register({
          email: draft.email, password, lang, acceptedTermsVersion: terms.version, acceptedPrivacyVersion: privacy.version, firstName: draft.firstName, lastName: draft.lastName, birthYear: dayParts(cairoToday()).year - (draft.age ?? 30),
          gender: draft.gender ?? 'male', incomeKinds: draft.incomeKinds, dependants: draft.dependants ?? 0, hasSecondIncome: draft.hasSecondIncome,
        });
      },
      () => { useAuthFlow.getState().set({ email: draft.email }); router.push('/verify-email'); },
      (cause) => setError(errorText(cause)),
    );
  };
  const link = (key: 'terms' | 'privacy') => <Text key={key} accessibilityRole="link" onPress={() => router.push(`/legal/${key}`)} style={{ textDecorationLine: 'underline' }}>{t(`legal.${key}`)}</Text>;
  const parts = t('register.terms', { terms: '\u0001', privacy: '\u0002' }).split(/([\u0001\u0002])/);
  return (
    <Screen
      header={<Header onBack={goBack} />}
      footer={<>
        <Btn testID="next" title={t('register.create')} phase={phase} onPress={send} />
        <Txt size={14.5} color="muted" align="center">{parts.map((part, i) => (part === '\u0001' ? link('terms') : part === '\u0002' ? link('privacy') : <Text key={i}>{part}</Text>))}</Txt>
      </>}
    >
      <Title title={t('register.password')} />
      <Field testID="password" secret latin label={t('password.label')} value={password} onChange={(v) => { setPassword(v); setError(''); }} error={error || undefined} autoComplete="new-password" returnKeyType="done" onSubmitEditing={send} />
      <PasswordRules value={password} />
    </Screen>
  );
}
