import { router, useLocalSearchParams } from 'expo-router';
import { View } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { Header } from '@/components/ui/Header';
import { Icon } from '@/components/ui/icons/Icon';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { useLock } from '@/lib/lock/lockStore';
import { useBackButton } from '@/lib/motion/useBackButton';
import { goBack } from '@/lib/nav/goBack';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';

/** Asked once the PIN is set, on a phone that has a fingerprint or a face registered. */
export function LockOfferScreen() {
  const { t } = useLocale();
  const { tryBiometrics, useFinger: setFinger } = useLock();
  const first = useLocalSearchParams<{ first?: string }>().first === '1';
  const leave = () => { if (first) { router.replace('/two-factor-offer'); return; } goBack(); toast(t('security.lockOn')); };
  useBackButton(leave);
  const turnOn = async () => {
    if (!(await tryBiometrics(t('lock.prompt'), t('lock.no')))) return;
    setFinger(true);
    leave();
  };
  return (
    <Screen
      stretch header={<Header />}
      footer={<><Btn testID="fingerprint" title={t('lock.fingerprint')} onPress={() => void turnOn()} /><LinkBtn testID="pin-only" title={t('lock.no')} onPress={leave} /></>}
    >
      <Title title={t('lock.title')} note={t('lock.note')} />
      <View style={{ flexGrow: 1, minHeight: 180, alignItems: 'center', justifyContent: 'center' }}><Icon name="fingerprint" size={132} stroke={1.1} color="positive" /></View>
    </Screen>
  );
}
