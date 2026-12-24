import { router } from 'expo-router';
import { View } from 'react-native';
import { ExpenseFeed } from '@/components/money/ExpenseFeed';
import { Btn } from '@/components/ui/Btn';
import { Card } from '@/components/ui/Card';
import { Group } from '@/components/ui/Group';
import { Heading } from '@/components/ui/Heading';
import { HiddenBanner } from '@/components/ui/HiddenBanner';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { ListBones } from '@/components/ui/ListBones';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Row } from '@/components/ui/Row';
import { TabScreen } from '@/components/ui/TabScreen';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import { cairoToday } from '@/lib/dates/cairoToday';
import { dayParts } from '@/lib/dates/dayParts';
import { useMonthName } from '@/lib/dates/useMonthName';
import { setupRoute } from '@/lib/money/setupRoute';
import { useHome } from '@/lib/queries/useHome';
import { useStats } from '@/lib/queries/useStats';
import { useLocale } from '@/providers/useLocale';
import { ExpenseCharts } from '../components/ExpenseCharts';
import { useLatestExpenses } from '../hooks/useLatestExpenses';

const TAB = 2;

export function ExpensesScreen() {
  const { t } = useLocale();
  const home = useHome();
  const title = t('dock.expenses');
  if (home.isError && !home.data) return <TabScreen tab={TAB} title={title}><Trouble error={home.error} retry={() => void home.refetch()} /></TabScreen>;
  if (!home.data) return <TabScreen tab={TAB} title={title}><ListBones figure rows={5} /></TabScreen>;
  if (home.data.ready) return <Ready />;
  const { pending } = home.data;
  return (
    <TabScreen tab={TAB} title={title}>
      <View style={{ flexGrow: 1, justifyContent: 'center', gap: 6, paddingVertical: 120 }}>
        <Txt size={30} weight="display" align="center">{t('expenses.needSetup')}</Txt>
        <Txt align="center" color="muted">{t('expenses.needSetupNote')}</Txt>
        <Btn title={t('common.continue')} style={{ marginTop: 14 }} onPress={() => router.push(setupRoute(pending))} />
      </View>
    </TabScreen>
  );
}

function Ready() {
  const { t } = useLocale();
  const month = useMonthName();
  const stats = useStats('month');
  const latest = useLatestExpenses();
  const compares = (stats.data?.periods.filter((p) => p.total > 0).length ?? 0) > 1;
  const now = stats.data?.periods[stats.data.periods.length - 1]?.total ?? 0;
  return (
    <TabScreen tab={TAB} title={t('dock.expenses')} end={<Btn testID="add-expense" title={t('home.addExpense')} height={44} size={15} paired style={{ width: 132 }} onPress={() => router.push('/expense')} />}>
      <HiddenBanner />
      {compares || !stats.data ? <ExpenseCharts /> : (
        <View>
          <Txt>{t('expenses.spentIn', { month: month(dayParts(cairoToday()).month) })}</Txt>
          <RollingNumber personal value={now} size={84} />
          <Card style={{ paddingVertical: 24, paddingHorizontal: 20 }}>
            <Txt align="center">{t('expenses.firstMonth')}</Txt>
            <LinkBtn testID="example" title={t('expenses.example')} style={{ marginTop: 6 }} onPress={() => router.push('/expense/example')} />
          </Card>
        </View>
      )}
      <Group style={{ marginTop: 12 }}><Row testID="notebook" title={t('expenses.notebook')} note={t('expenses.notebookNote')} onPress={() => router.push('/expense/notebook')} /></Group>
      <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', marginTop: 10 }}>
        <Heading size={18} title={t('home.latest')} style={{ marginTop: 6 }} />
        {latest.length ? <LinkBtn testID="all-expenses" size={16} title={t('home.all')} onPress={() => router.push('/expense/all')} /> : null}
      </View>
      {latest.length ? <ExpenseFeed items={latest} /> : <Group><Txt color="muted" style={{ paddingHorizontal: 18, paddingVertical: 14 }}>{t('expenses.none')}</Txt></Group>}
      <Btn kind="soft" testID="month-summary" title={t('month.summary')} style={{ marginTop: 14 }} onPress={() => router.push('/month')} />
    </TabScreen>
  );
}
