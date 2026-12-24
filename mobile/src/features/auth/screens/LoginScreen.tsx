import { router } from 'expo-router';
import { useRef, useState } from 'react';
import type { TextInputInstance } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { Field } from '@/components/ui/Field';
import { Header } from '@/components/ui/Header';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useBusy } from '@/lib/motion/useBusy';
import { useDraftProfile } from '@/lib/profile/draftProfileStore';
import { isEmail } from '@/lib/profile/validators';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { authApi } from '../api/authApi';
import { features } from '@/lib/features';
import { GoogleBtn } from '../components/GoogleBtn';
import { OrLine } from '../components/OrLine';
import { useAuthFlow } from '../hooks/authFlowStore';
import { useSignIn } from '../hooks/useSignIn';

export function LoginScreen() {
  const { t } = useLocale();
  const errorText = useErrorText();
  const signIn = useSignIn();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [errors, setErrors] = useState<{ email?: string; password?: string }>({});
  const passwordRef = useRef<TextInputInstance>(null);
  const { phase, run } = useBusy();
  const send = () => {
    const next = { email: isEmail(email) ? undefined : t('email.error'), password: password ? undefined : t('password.empty') };
    setErrors(next);
    if (next.email || next.password) return;
    const who = email.trim();
    void run(() => authApi.login({ email: who, password }), (result) => {
      useAuthFlow.getState().set({ email: who, challengeToken: result.challengeToken ?? '' });
      if (result.session) signIn(result.session);
      else if (result.challengeToken) router.push('/two-factor');
      else if (result.emailUnverified) { void authApi.resendCode(who).catch(() => undefined); router.push('/verify-email'); }
    }, (cause) => setErrors({ password: errorText(cause) }));
  };
  /** Someone who already answered the questions goes straight to the account; a new person starts them. */
  const noAccount = () => {
    const draft = useDraftProfile.getState();
    router.push(draft.firstName && draft.incomeKinds.length && draft.dependants !== undefined ? '/register' : '/name');
  };
  return (
    <Screen
      testID="login-screen" header={<Header onBack={() => (router.canGoBack() ? goBack() : router.replace('/intro'))} />}
      footer={<><Btn testID="submit" title={t('login.submit')} phase={phase} onPress={send} /><LinkBtn testID="no-account" title={t('login.noAccount')} onPress={noAccount} /></>}
    >
      <Title title={t('login.title')} />
      {features.googleSignIn ? <><GoogleBtn title={t('login.google')} /><OrLine text={t('register.orEmail')} /></> : null}
      <Field testID="email" latin label={t('email.label')} value={email} onChange={(v) => { setEmail(v); setErrors({}); }} good={isEmail(email)} error={errors.email} keyboardType="email-address" inputMode="email" autoComplete="email" returnKeyType="next" onSubmitEditing={() => passwordRef.current?.focus()} />
      <Field testID="password" ref={passwordRef} secret latin label={t('password.label')} value={password} onChange={(v) => { setPassword(v); setErrors({}); }} error={errors.password} autoComplete="current-password" returnKeyType="done" onSubmitEditing={send} />
      <LinkBtn title={t('login.forgot')} onPress={() => router.push('/forgot')} style={{ alignSelf: 'flex-start', marginTop: 4 }} />
    </Screen>
  );
}
