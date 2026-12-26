import { router } from 'expo-router';
import { View } from 'react-native';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { HiddenBanner } from '@/components/ui/HiddenBanner';
import { Hint } from '@/components/ui/Hint';
import { ListBones } from '@/components/ui/ListBones';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Trouble } from '@/components/ui/Trouble';
import { goBack } from '@/lib/nav/goBack';
import { useMoney } from '@/lib/preferences/useMoney';
import { useAccount } from '@/lib/queries/useAccount';
import { useCommitments } from '@/lib/queries/useCommitments';
import { useMoneySetup } from '@/lib/queries/useMoneySetup';
import { useLocale } from '@/providers/useLocale';

/** What the user told us and nothing we worked out. It feeds the plan and never touches the money in hand. */
export function BudgetScreen() {
  const { t } = useLocale();
  const money = useMoney();
  const setup = useMoneySetup();
  const kinds = useAccount().data?.details?.incomeKinds ?? ['salary'];
  const reserve = useCommitments().data?.monthlyReserve ?? 0;
  const salary = kinds.includes('salary');
  return (
    <Screen header={<Header onBack={goBack} />}>
      <HiddenBanner />
      <Title title={t('budget.title')} note={t('budget.note')} />
      <View style={{ marginTop: 18 }}>
        {setup.data ? (
          <Group>
            <Row testID="budget-income" title={t(salary ? 'budget.salary' : 'budget.income')} note={salary ? t('budget.salaryNote') : undefined} value={money(setup.data.usualIncome)} onPress={() => router.push('/setup/income')} />
            <Row testID="budget-essentials" title={t('budget.essentials')} note={t(setup.data.essentialsTold ? 'budget.essentialsNote' : setup.data.essentialsEstimated ? 'budget.essentialsGuess' : 'budget.essentialsSeen')} value={money(setup.data.essentials)} onPress={() => router.push('/setup/essentials')} />
            <Row title={t('budget.commitments')} value={money(reserve)} onPress={() => router.push('/commitments')} />
            <Row title={t('budget.kinds')} note={kinds.map((k) => t(`incomeKind.${k}`)).join('، ')} onPress={() => router.push('/profile/edit/income')} />
          </Group>
        ) : setup.isError ? <Trouble error={setup.error} retry={() => void setup.refetch()} /> : <ListBones rows={3} rowHeight={58} />}
      </View>
      <Hint text={t('budget.incomeClarify')} />
    </Screen>
  );
}
