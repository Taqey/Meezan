import type { SavingsDto } from '@meezan/core/contracts/money/SavingsDto';
import type { SavingsKind } from '@meezan/core/contracts/money/SavingsKind';
import { router } from 'expo-router';
import { View } from 'react-native';
import { Donut } from '@/components/charts/Donut';
import { Legend } from '@/components/charts/Legend';
import { Btn } from '@/components/ui/Btn';
import { Card } from '@/components/ui/Card';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { HiddenBanner } from '@/components/ui/HiddenBanner';
import { Load } from '@/components/ui/Load';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { formatPercent } from '@/lib/format/formatPercent';
import { useSetupFlow } from '@/lib/money/useSetupFlow';
import { useMoney } from '@/lib/preferences/useMoney';
import { useSavings } from '@/lib/queries/useSavings';
import type { Palette } from '@/lib/theme/palette';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { savingsKinds } from '../hooks/savingsPlaces';
import { usePlaceName } from '../hooks/usePlaceName';

const COLORS: Record<SavingsKind, keyof Palette> = { cash: 'pie1', certificate: 'pie2', gold: 'pie3', funds: 'pie4', currency: 'pie6' };

export function SavingsScreen() {
  const { t } = useLocale();
  const flow = useSetupFlow('savings');
  const savings = useSavings();
  return (
    <Screen
      header={<Header onBack={() => (flow.firstTime ? router.dismissTo('/setup/commitments') : goBack())} middle={flow.middle} end={flow.later} />}
      footer={flow.firstTime ? <Btn testID="next" title={t('savings.finish')} onPress={() => void flow.submit({ savingsDone: true })} /> : <Btn testID="done" title={t('common.done')} onPress={goBack} />}
    >
      <HiddenBanner />
      <Title title={t('savings.title')} />
      <Load query={savings}>{(list) => <Content list={list} chart={!flow.firstTime} />}</Load>
    </Screen>
  );
}

function Content({ list, chart }: { list: SavingsDto[]; chart: boolean }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const money = useMoney();
  const placeName = usePlaceName();
  const total = list.reduce((sum, x) => sum + x.amount, 0);
  const shares = savingsKinds.map((kind) => ({ kind, value: list.filter((x) => x.kind === kind).reduce((sum, x) => sum + x.amount, 0) })).filter((x) => x.value > 0);
  return (
    <View>
      <RollingNumber personal value={total} size={72} />
      {list.length ? null : <Txt style={{ marginTop: 8 }}>{t('savings.empty')}</Txt>}
      {chart && shares.length > 1 ? (
        <Card>
          <Donut slices={shares.map((x) => ({ key: x.kind, value: x.value, color: c[COLORS[x.kind]] }))} />
          <Legend items={shares.map((x) => ({ key: x.kind, name: t(`savings.kind.${x.kind}`), color: c[COLORS[x.kind]], percent: formatPercent((x.value / total) * 100, { digits: 0 }) }))} />
        </Card>
      ) : null}
      {list.length ? <Group style={{ marginTop: 14 }}>{list.map((x) => <Row key={x.id} title={t(`savings.kind.${x.kind}`)} note={placeName(x.place) || undefined} value={money(x.amount)} testID={`saving-${x.kind}`} onPress={() => router.push(`/savings/${x.id}`)} />)}</Group> : null}
      <Btn kind="soft" title={t(list.length ? 'savings.addMore' : 'savings.addFirst')} style={{ marginTop: 12 }} testID="add-saving" onPress={() => router.push('/savings/new')} />
    </View>
  );
}
