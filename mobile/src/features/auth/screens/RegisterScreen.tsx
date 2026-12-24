import { router } from 'expo-router';
import { useState } from 'react';
import { Btn } from '@/components/ui/Btn';
import { Field } from '@/components/ui/Field';
import { Header } from '@/components/ui/Header';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { useDraftProfile } from '@/lib/profile/draftProfileStore';
import { isEmail } from '@/lib/profile/validators';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { features } from '@/lib/features';
import { GoogleBtn } from '../components/GoogleBtn';
import { OrLine } from '../components/OrLine';

export function RegisterScreen() {
  const { t } = useLocale();
  const draft = useDraftProfile();
  const [email, setEmail] = useState(draft.email);
  const [checked, setChecked] = useState(false);
  const send = () => {
    setChecked(true);
    if (!isEmail(email)) return;
    draft.update({ email: email.trim() });
    router.push('/register-password');
  };
  return (
    <Screen header={<Header onBack={goBack} />} footer={<Btn testID="next" title={t('common.continue')} onPress={send} />}>
      <Title title={t('register.title')} note={t('register.note')} />
      {features.googleSignIn ? <><GoogleBtn title={t('register.google')} /><OrLine text={t('register.orEmail')} /></> : null}
      <Field testID="email" latin label={t('email.label')} value={email} onChange={setEmail} good={isEmail(email)} error={checked && !isEmail(email) ? t('email.error') : undefined} keyboardType="email-address" inputMode="email" autoComplete="email" returnKeyType="next" onSubmitEditing={send} />
    </Screen>
  );
}
