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
import { Hint } from '@/components/ui/Hint';
import { HiddenBanner } from '@/components/ui/HiddenBanner';
import { Load } from '@/components/ui/Load';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { usePriceTime } from '@/lib/dates/usePriceTime';
import { formatPercent } from '@/lib/format/formatPercent';
import { useMoney } from '@/lib/preferences/useMoney';
import { useAssumptions } from '@/lib/queries/useAssumptions';
import { useSavings } from '@/lib/queries/useSavings';
import type { Palette } from '@/lib/theme/palette';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { savingsKinds } from '../hooks/savingsPlaces';
import { useGoldText } from '../hooks/useGoldText';
import { usePlaceName } from '../hooks/usePlaceName';

const COLORS: Record<SavingsKind, keyof Palette> = { cash: 'pie1', certificate: 'pie2', gold: 'pie3', funds: 'pie4', currency: 'pie6' };

export function SavingsScreen() {
  const { t } = useLocale();
  const savings = useSavings();
  return (
    <Screen
      header={<Header onBack={goBack} />}
      footer={savings.data ? <Btn testID="add-saving" title={t(savings.data.length ? 'savings.addMore' : 'savings.addFirst')} onPress={() => router.push('/savings/new')} /> : null}
    >
      <HiddenBanner />
      <Title title={t('savings.title')} />
      <Load query={savings}>{(list) => <Content list={list} />}</Load>
    </Screen>
  );
}

function Content({ list }: { list: SavingsDto[] }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const money = useMoney();
  const placeName = usePlaceName();
  const goldText = useGoldText();
  const when = usePriceTime();
  const { goldOn, goldAt } = useAssumptions().data ?? {};
  const total = list.reduce((sum, x) => sum + x.amount, 0);
  const shares = savingsKinds.map((kind) => ({ kind, value: list.filter((x) => x.kind === kind).reduce((sum, x) => sum + x.amount, 0) })).filter((x) => x.value > 0);
  return (
    <View>
      <RollingNumber personal value={Math.round(total)} size={72} />
      {list.length ? null : <Txt style={{ marginTop: 8 }}>{t('savings.empty')}</Txt>}
      {shares.length > 1 ? (
        <Card>
          <Donut slices={shares.map((x) => ({ key: x.kind, value: x.value, color: c[COLORS[x.kind]] }))} />
          <Legend items={shares.map((x) => ({ key: x.kind, name: t(`savings.kind.${x.kind}`), color: c[COLORS[x.kind]], percent: formatPercent((x.value / total) * 100, { digits: 0 }) }))} />
        </Card>
      ) : null}
      {list.length ? <Group style={{ marginTop: 14 }}>{list.map((x) => <Row key={x.id} title={t(`savings.kind.${x.kind}`)} note={[placeName(x.place), x.kind === 'gold' ? goldText.short(x) : ''].filter(Boolean).join('، ') || undefined} value={money(x.amount)} testID={`saving-${x.kind}`} onPress={() => router.push(`/savings/${x.id}`)} />)}</Group> : null}
      {goldOn && list.some((x) => x.grams !== undefined) ? <Hint text={t('gold.savingsHint', { time: when(goldOn, goldAt) })} /> : null}
    </View>
  );
}
