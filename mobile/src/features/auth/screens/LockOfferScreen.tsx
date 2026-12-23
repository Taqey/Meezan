import { router } from 'expo-router';
import { View } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { Header } from '@/components/ui/Header';
import { Icon } from '@/components/ui/icons/Icon';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { hasBiometrics } from '@/lib/lock/hasBiometrics';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';

export function LockOfferScreen() {
  const { t } = useLocale();
  const fingerprint = async () => {
    const ready = await hasBiometrics();
    if (!ready) toast(t('lock.noBiometrics'));
    router.push({ pathname: '/pin', params: { intent: 'first', biometrics: ready ? '1' : '0' } });
  };
  return (
    <Screen
      stretch header={<Header end={<LinkBtn testID="later" title={t('common.later')} onPress={() => router.replace('/home')} />} />}
      footer={<><Btn testID="fingerprint" title={t('lock.fingerprint')} onPress={() => void fingerprint()} /><LinkBtn testID="pin-only" title={t('lock.pinOnly')} onPress={() => router.push({ pathname: '/pin', params: { intent: 'first', biometrics: '0' } })} /></>}
    >
      <Title title={t('lock.title')} note={t('lock.note')} />
      <View style={{ flexGrow: 1, minHeight: 180, alignItems: 'center', justifyContent: 'center' }}><Icon name="fingerprint" size={132} stroke={1.1} color="positive" /></View>
    </Screen>
  );
}
