import { usualMonth } from '@meezan/core/money/usualMonth';
import { router } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { HiddenBanner } from '@/components/ui/HiddenBanner';
import { ListBones } from '@/components/ui/ListBones';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import { goBack } from '@/lib/nav/goBack';
import { useMoney } from '@/lib/preferences/useMoney';
import { useAccount } from '@/lib/queries/useAccount';
import { useCommitments } from '@/lib/queries/useCommitments';
import { useHome } from '@/lib/queries/useHome';
import { useMoneySetup } from '@/lib/queries/useMoneySetup';
import { useLocale } from '@/providers/useLocale';
import { WhySheet } from '../components/WhySheet';

/** The usual month in one place; any change here moves home and the plan. */
export function BudgetScreen() {
  const { t } = useLocale();
  const money = useMoney();
  const setup = useMoneySetup();
  const kinds = useAccount().data?.details?.incomeKinds ?? ['salary'];
  const reserve = useCommitments().data?.monthlyReserve ?? 0;
  const home = useHome().data;
  const [why, setWhy] = useState(false);
  const data = setup.data;
  const salary = kinds.includes('salary');
  const surplus = data ? usualMonth({ usualIncome: data.usualIncome, essentials: data.essentials, monthlyReserve: reserve }).surplus : 0;
  return (
    <Screen header={<Header onBack={goBack} />}>
      <HiddenBanner />
      <Title title={t('budget.title')} note={t('budget.note')} />
      {!data ? <View style={{ marginTop: 18 }}>{setup.isError ? <Trouble error={setup.error} retry={() => void setup.refetch()} /> : <ListBones rows={6} rowHeight={58} />}</View> : (
        <View>
          <Group style={{ marginTop: 18 }}>
            <Row testID="budget-income" title={t(salary ? 'budget.salary' : 'budget.income')} value={money(data.usualIncome)} onPress={() => router.push('/setup/income')} />
            <Row testID="budget-essentials" title={t('budget.essentials')} note={t(data.essentialsEstimated ? 'budget.essentialsEstimate' : 'budget.essentialsRecorded')} value={money(data.essentials)} chevron={false} />
            <Row title={t('budget.extras')} note={t('budget.extrasNote')} value={money(data.extrasLimit)} chevron={false} onPress={() => setWhy(true)} />
            <Row title={t('budget.commitments')} value={money(reserve)} onPress={() => router.push('/commitments')} />
            <Row title={t('budget.kinds')} note={kinds.map((k) => t(`incomeKind.${k}`)).join('، ')} onPress={() => router.push('/profile/edit/income')} />
            {salary ? <Row title={t('budget.payday')} value={data.payday ? t('setup.payday.range', { from: data.payday.fromDay, to: data.payday.toDay }) : t('common.notWritten')} onPress={() => router.push('/setup/payday')} /> : null}
          </Group>
          <Txt size={18} weight="semibold" style={{ marginTop: 18 }}>{t('budget.left')}</Txt>
          <RollingNumber personal value={surplus} size={64} color={surplus < 0 ? 'negative' : 'text'} />
        </View>
      )}
      {home ? <WhySheet open={why} onClose={() => setWhy(false)} inHand={home.inHand} reserved={home.reserved} /> : null}
    </Screen>
  );
}
