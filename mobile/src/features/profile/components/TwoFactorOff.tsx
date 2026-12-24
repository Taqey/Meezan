import { useState } from 'react';
import { Btn } from '@/components/ui/Btn';
import { CodeInput } from '@/components/ui/CodeInput';
import { Field } from '@/components/ui/Field';
import { Header } from '@/components/ui/Header';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { ApiError } from '@/lib/api/ApiError';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useBackButton } from '@/lib/motion/useBackButton';
import { goBack } from '@/lib/nav/goBack';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { profileApi } from '../api/profileApi';

/** Turning it off needs both: the password, then a code. */
export function TwoFactorOff() {
  const { t } = useLocale();
  const errorText = useErrorText();
  const refresh = useRefreshMoney();
  const [step, setStep] = useState<'password' | 'code'>('password');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  useBackButton(() => setStep('password'), step === 'code');
  if (step === 'code') {
    const turnOff = async (code: string) => {
      try {
        await profileApi.disableTwoFactor({ password, code });
      } catch (cause) {
        if (cause instanceof ApiError && cause.code === 'wrongPassword') { setError(errorText(cause)); setStep('password'); }
        throw cause;
      }
    };
    return (
      <Screen key="code" header={<Header onBack={() => setStep('password')} />}>
        <Title title={t('two.title')} note={t('twofa.fromApp')} />
        <CodeInput errorText={errorText} onCode={turnOff} onAccepted={() => { refresh(); goBack(); toast(t('twofa.turnedOff')); }} />
      </Screen>
    );
  }
  const go = () => { if (password) { setError(''); setStep('code'); } };
  return (
    <Screen key="password" header={<Header onBack={goBack} />} footer={<><Btn testID="next" title={t('twofa.turnOff')} disabled={!password} onPress={go} /><LinkBtn title={t('twofa.keepOn')} onPress={goBack} /></>}>
      <Title title={t('twofa.isOn')} note={t('twofa.offNote')} />
      <Field testID="current" secret latin label={t('password.label')} value={password} onChange={(v) => { setPassword(v); setError(''); }} error={error || undefined} autoComplete="current-password" onSubmitEditing={go} />
    </Screen>
  );
}
