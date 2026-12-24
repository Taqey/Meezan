import { router } from 'expo-router';
import { useState } from 'react';
import { Btn } from '@/components/ui/Btn';
import { Field } from '@/components/ui/Field';
import { Header } from '@/components/ui/Header';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { PasswordRules } from '@/components/ui/PasswordRules';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { ApiError } from '@/lib/api/ApiError';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useBackButton } from '@/lib/motion/useBackButton';
import { useBusy } from '@/lib/motion/useBusy';
import { goBack } from '@/lib/nav/goBack';
import { isPassword } from '@/lib/profile/validators';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { profileApi } from '../api/profileApi';

/** The current password, then the new one. A wrong current password brings the first step back. */
export function PasswordScreen() {
  const { t } = useLocale();
  const errorText = useErrorText();
  const [step, setStep] = useState<'now' | 'next'>('now');
  const [current, setCurrent] = useState('');
  const [next, setNext] = useState('');
  const [error, setError] = useState('');
  const { phase, run } = useBusy();
  const back = () => { setError(''); setStep('now'); };
  useBackButton(back, step === 'next');
  if (step === 'now') {
    const go = () => { if (!current) return; setError(''); setStep('next'); };
    return (
      <Screen key="now" header={<Header onBack={goBack} />} footer={<><Btn testID="next" title={t('common.continue')} disabled={!current} onPress={go} /><LinkBtn title={t('login.forgot')} onPress={() => router.push('/forgot')} /></>}>
        <Title title={t('password.now')} />
        <Field testID="current" secret latin label={t('password.nowLabel')} value={current} onChange={(v) => { setCurrent(v); setError(''); }} error={error || undefined} autoComplete="current-password" onSubmitEditing={go} />
      </Screen>
    );
  }
  const send = () => {
    if (!isPassword(next)) { setError(t('password.missing')); return; }
    void run(() => profileApi.changePassword({ current, next }), () => { goBack(); toast(t('password.changed')); }, (cause) => {
      setError(errorText(cause));
      // The new one already passed the same rules here, so a refusal is about the current one.
      if (cause instanceof ApiError && cause.status === 400) setStep('now');
    });
  };
  return (
    <Screen key="next" header={<Header onBack={back} />} footer={<Btn testID="next" title={t('password.change')} phase={phase} onPress={send} />}>
      <Title title={t('password.chooseNew')} />
      <Field testID="new" secret latin label={t('newPassword.label')} value={next} onChange={(v) => { setNext(v); setError(''); }} error={error || undefined} autoComplete="new-password" onSubmitEditing={send} />
      <PasswordRules value={next} />
    </Screen>
  );
}
