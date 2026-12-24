import type { EmergencyDto } from '@meezan/core/contracts/assistant/EmergencyDto';
import { router } from 'expo-router';
import { EmergencyFacts } from '@/components/money/EmergencyFacts';
import { useMoveToEmergency } from '@/components/money/useMoveToEmergency';
import { Bar } from '@/components/ui/Bar';
import { Btn } from '@/components/ui/Btn';
import { Card } from '@/components/ui/Card';
import { Fact } from '@/components/ui/Fact';
import { Header } from '@/components/ui/Header';
import { Heading } from '@/components/ui/Heading';
import { HiddenBanner } from '@/components/ui/HiddenBanner';
import { Hint } from '@/components/ui/Hint';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { ListBones } from '@/components/ui/ListBones';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { goBack } from '@/lib/nav/goBack';
import { useMoney } from '@/lib/preferences/useMoney';
import { useAccount } from '@/lib/queries/useAccount';
import { useLocale } from '@/providers/useLocale';
import { useEmergency } from '../hooks/useAssistantData';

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
  const edit = () => router.push('/savings');
  return (
    <Screen header={<Header onBack={goBack} />} footer={canMove ? <><Btn testID="move" title={t('emergency.move', { amount: money(data.suggestedTransfer) })} phase={phase} onPress={() => move(data.suggestedTransfer)} /><LinkBtn title={t('emergency.edit')} onPress={edit} /></> : <Btn kind="soft" title={t('emergency.edit')} onPress={edit} />}>
      <HiddenBanner />
      <Title title={t('assistant.emergency')} note={t('emergency.note')} />
      <RollingNumber personal value={Math.min(data.saved, data.target)} size={72} />
      <Txt style={{ marginBottom: 12 }}>{t('emergency.of', { amount: money(data.target) })}</Txt>
      <Bar height={16} percent={data.target ? (data.saved / data.target) * 100 : 0} />
      <Txt weight="semibold" style={{ marginTop: 10 }}>{pace}</Txt>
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
    </Screen>
  );
}
