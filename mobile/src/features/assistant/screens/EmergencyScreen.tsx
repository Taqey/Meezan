import type { EmergencyDto } from '@meezan/core/contracts/assistant/EmergencyDto';
import { router } from 'expo-router';
import { View } from 'react-native';
import { EmergencyFacts } from '@/components/money/EmergencyFacts';
import { useMoveToEmergency } from '@/components/money/useMoveToEmergency';
import { Bar } from '@/components/ui/Bar';
import { Btn } from '@/components/ui/Btn';
import { Card } from '@/components/ui/Card';
import { Fact } from '@/components/ui/Fact';
import { Header } from '@/components/ui/Header';
import { Group } from '@/components/ui/Group';
import { Heading } from '@/components/ui/Heading';
import { HiddenBanner } from '@/components/ui/HiddenBanner';
import { Hint } from '@/components/ui/Hint';
import { ListBones } from '@/components/ui/ListBones';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { SourceLinks } from '@/components/ui/SourceLinks';
import type { SourceItem } from '@/components/ui/SourceLinks';
import { Title } from '@/components/ui/Title';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { goBack } from '@/lib/nav/goBack';
import { useMoney } from '@/lib/preferences/useMoney';
import { useEmergency } from '@/lib/queries/useEmergency';
import { useMoneySetup } from '@/lib/queries/useMoneySetup';
import { useSavings } from '@/lib/queries/useSavings';
import { useAskedLater } from '@/lib/money/useAskedLater';
import { useAccount } from '@/lib/queries/useAccount';
import { useLocale } from '@/providers/useLocale';

const EMERGENCY_SOURCES: readonly SourceItem[] = [
  { label: 'sources.cfa', url: 'https://www.cfainstitute.org/' },
  { label: 'sources.vanguard', url: 'https://investor.vanguard.com/investor-resources-education/emergency-fund' },
  { label: 'sources.cbe', url: 'https://www.cbe.org.eg/' },
];

export function EmergencyScreen() {
  const query = useEmergency();
  if (query.data) return <Details data={query.data} />;
  return <Screen header={<Header onBack={goBack} />}>{query.isError ? <Trouble error={query.error} retry={() => void query.refetch()} /> : <ListBones title figure />}</Screen>;
}

function Details({ data }: { data: EmergencyDto }) {
  const { t, count } = useLocale();
  const money = useMoney();
  const details = useAccount().data?.details;
  const { phase, move } = useMoveToEmergency();
  const full = data.saved >= data.target;
  const left = data.monthsToFinish ?? 0;
  const time = left > 24 ? t('emergency.about', { time: count('year', Math.round(left / 12)) }) : count('month', left);
  const canMove = !full && data.suggestedTransfer > 0;
  const whole = canMove && !data.movedThisMonth && !data.facts.includes('spent');
  const pace = full ? t('emergency.done') : data.facts.length === 0 ? t('emergency.noIncome') : whole ? t('emergency.pace', { amount: money(data.suggestedTransfer), time }) : left > 0 ? t(data.movedThisMonth && !canMove ? 'emergency.movedPace' : 'emergency.atPace', { time }) : t('emergency.noSurplus');
  const told = useMoneySetup().data?.essentialsTold;
  const later = useAskedLater();
  const hasSavings = (useSavings().data ?? []).some((x) => x.amount > 0);
  const askEssentials = told !== true && !later.essentials;
  return (
    <Screen header={<Header onBack={goBack} />} footer={canMove ? <Btn testID="move" title={t('emergency.move', { amount: money(data.suggestedTransfer) })} phase={phase} onPress={() => move(data.suggestedTransfer)} /> : <Btn kind="second" title={t('common.done')} onPress={goBack} />}>
      <HiddenBanner />
      <Title title={t('assistant.emergency')} note={t('emergency.note')} />
      <RollingNumber personal value={Math.min(data.saved, data.target)} size={72} />
      <Txt style={{ marginBottom: 12 }}>{t('emergency.of', { amount: money(data.target) })}</Txt>
      <Bar height={16} percent={data.target ? (data.saved / data.target) * 100 : 0} />
      <Txt weight="semibold" style={{ marginTop: 10 }}>{pace}</Txt>
      {data.taken ? <Txt testID="taken" color="muted" style={{ marginTop: 6 }}>{t('emergency.taken', { amount: money(data.taken) })}{data.refillMonths ? ` ${t('emergency.refill', { time: count('month', data.refillMonths) })}` : ''}</Txt> : null}
      {askEssentials ? (
        <Card style={{ paddingHorizontal: 18, paddingVertical: 16 }}>
          <Txt size={18} weight="semibold">{t('essentials.title')}</Txt>
          <Txt size={16} color="muted" style={{ marginTop: 2 }}>{t('essentials.askNote')}</Txt>
          <View style={{ flexDirection: 'row', gap: 10, marginTop: 12 }}>
            <Btn testID="essentials-answer" paired small title={t('essentials.answer')} style={{ flex: 1 }} onPress={() => router.push('/setup/essentials')} />
            <Btn testID="essentials-later" kind="second" paired small title={t('common.later')} style={{ flex: 1 }} onPress={() => later.putOff({ essentials: true })} />
          </View>
        </Card>
      ) : null}
      <Group style={{ marginTop: 14 }}>
        <Row testID="fund-amount" title={t('emergency.have')} value={money(data.saved)} onPress={() => router.push('/emergency/amount')} />
        {hasSavings ? <Row testID="fund-in" title={t('emergency.in')} onPress={() => router.push('/emergency/move?way=in')} /> : null}
        {data.saved > 0 ? <Row testID="fund-out" title={t('emergency.out')} onPress={() => router.push('/emergency/move?way=out')} /> : null}
      </Group>
      {!full && data.facts.length > 0 ? <><Heading title={t('emergency.part', { percent: isolate(formatPercent(data.percent)) })} /><Card style={{ marginTop: 0, paddingVertical: 8, paddingHorizontal: 18 }}><EmergencyFacts facts={data.facts} /></Card></> : null}
      <Heading title={t('emergency.why')} />
      <Card style={{ marginTop: 0, paddingVertical: 4, paddingHorizontal: 18 }}>
        <Fact first title={t('emergency.monthly')} value={money(data.monthlyNeed)} />
        <Fact title={t('emergency.months')} value={count('month', data.months)} />
        <Fact title={t('answers.income')} value={details?.incomeKinds.map((k) => t(`incomeKind.${k}`)).join('، ') ?? ''} />
        <Fact title={t('answers.dependants')} value={details?.dependants ? String(details.dependants) : t('common.nobody')} />
      </Card>
      {data.isEstimate ? <Hint text={t('emergency.estimate')} /> : null}
      <Hint text={t('emergency.counted')} />
      <SourceLinks items={EMERGENCY_SOURCES} />
    </Screen>
  );
}
