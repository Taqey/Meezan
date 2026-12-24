import { useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import { Linking } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { Card } from '@/components/ui/Card';
import { CodeInput } from '@/components/ui/CodeInput';
import { Header } from '@/components/ui/Header';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Load } from '@/components/ui/Load';
import { Screen } from '@/components/ui/Screen';
import { Steps } from '@/components/ui/Steps';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useBackButton } from '@/lib/motion/useBackButton';
import { goBack } from '@/lib/nav/goBack';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { profileApi } from '../api/profileApi';
import { RecoveryCodes } from './RecoveryCodes';

/** On one phone there is nothing to scan: the key opens in the authenticator or is copied. */
export function TwoFactorOn() {
  const { t } = useLocale();
  const errorText = useErrorText();
  const refresh = useRefreshMoney();
  // The key stays the same while the screen is open, even after visiting the authenticator.
  const setup = useQuery({ queryKey: ['twoFactorSetup'], queryFn: profileApi.startTwoFactor, staleTime: Infinity, gcTime: 0, refetchOnReconnect: false });
  const [step, setStep] = useState<'key' | 'code' | 'recovery'>('key');
  const [codes, setCodes] = useState<string[]>([]);
  const key = setup.data;
  useBackButton(() => { if (step === 'code') setStep('key'); }, step !== 'key');
  if (step === 'recovery') return <RecoveryCodes codes={codes} />;
  if (step === 'code') {
    return (
      <Screen key="code" header={<Header onBack={() => setStep('key')} />}>
        <Title title={t('two.title')} note={t('twofa.codeNote')} />
        <CodeInput errorText={errorText} onCode={async (code) => { setCodes((await profileApi.enableTwoFactor(code)).recoveryCodes); }} onAccepted={() => { refresh(); setStep('recovery'); }} />
      </Screen>
    );
  }
  const open = () => { if (key) Linking.openURL(key.uri).catch(() => toast(t('twofa.noApp'), { long: true })); };
  return (
    <Screen key="key" header={<Header onBack={goBack} />} footer={<><Btn title={t('twofa.open')} disabled={!key} onPress={open} /><LinkBtn testID="have-code" title={t('twofa.haveCode')} disabled={!key} onPress={() => setStep('code')} /></>}>
      <Title title={t('profile.twoFactor')} note={t('twofa.note')} />
      <Steps items={[t('twofa.step1'), t('twofa.step2'), t('twofa.step3')]} />
      <Load query={setup}>{(data) => (
        <Card style={{ marginTop: 22, alignItems: 'center' }}>
          <Txt size={15} color="muted" align="center">{t('twofa.key')}</Txt>
          <Txt testID="key" selectable size={20} weight="display" align="center">{data.key}</Txt>
          <Txt size={15} color="muted" align="center">{t('twofa.keyHint')}</Txt>
        </Card>
      )}</Load>
    </Screen>
  );
}
