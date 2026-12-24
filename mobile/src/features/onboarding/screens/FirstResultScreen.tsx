import { emergencyMonths } from '@meezan/core/money/emergencyMonths';
import { router } from 'expo-router';
import { View } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { Fact } from '@/components/ui/Fact';
import { Header } from '@/components/ui/Header';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { useDraftProfile } from '@/lib/profile/draftProfileStore';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';

/** The first useful number comes before any account. */
export function FirstResultScreen() {
  const { t } = useLocale();
  const { incomeKinds, dependants = 0, hasSecondIncome } = useDraftProfile();
  const months = emergencyMonths(incomeKinds, dependants, hasSecondIncome);
  return (
    <Screen
      header={<Header onBack={goBack} />}
      footer={<><Btn testID="create" title={t('first.create')} onPress={() => router.push('/register')} /><LinkBtn title={t('intro.haveAccount')} onPress={() => router.push('/login')} /></>}
    >
      <Title title={t('first.title')} />
      <View testID="first-months"><RollingNumber value={months} size={150} color="positive" /></View>
      <Txt size={26} weight="display">{t(months > 10 ? 'first.month' : 'first.months')}</Txt>
      <View style={{ marginTop: 22 }}>
        <Fact title={t('first.income')} value={incomeKinds.map((k) => t(`incomeKind.${k}`)).join('، ')} />
        <Fact title={t('first.supports')} value={dependants ? String(dependants) : t('common.nobody')} />
        {dependants ? <Fact title={t('first.second')} value={t(hasSecondIncome ? 'common.yes' : 'common.no')} /> : null}
      </View>
      <Txt style={{ marginTop: 14 }}>{t('first.note')}</Txt>
    </Screen>
  );
}
