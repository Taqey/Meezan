import { router } from 'expo-router';
import { useEffect } from 'react';
import { View } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { Header } from '@/components/ui/Header';
import { Icon } from '@/components/ui/icons/Icon';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { goBack } from '@/lib/nav/goBack';
import { useAccount } from '@/lib/queries/useAccount';
import { useLocale } from '@/providers/useLocale';

/** The last question of a new account: the PIN guards the phone, this guards the account. */
export function TwoFactorOfferScreen() {
  const { t } = useLocale();
  const enabled = useAccount().data?.twoFactorEnabled;
  useEffect(() => { if (enabled) goBack(); }, [enabled]);
  return (
    <Screen
      stretch testID="two-factor-offer" header={<Header end={<LinkBtn testID="later" title={t('common.later')} onPress={goBack} />} />}
      footer={<Btn testID="two-factor-on" title={t('twoStep.on')} onPress={() => router.replace('/profile/two-factor')} />}
    >
      <Title title={t('twoStep.title')} note={t('twoStep.note')} />
      <View style={{ flexGrow: 1, minHeight: 180, alignItems: 'center', justifyContent: 'center' }}><Icon name="shield" size={132} stroke={1.1} color="positive" /></View>
    </Screen>
  );
}
