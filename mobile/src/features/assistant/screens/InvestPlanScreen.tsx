import type { InvestmentPlanDto } from '@meezan/core/contracts/assistant/InvestmentPlanDto';
import type { InvestmentWay } from '@meezan/core/contracts/assistant/InvestmentWay';
import { useQueryClient } from '@tanstack/react-query';
import { router } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Btn } from '@/components/ui/Btn';
import { Change } from '@/components/ui/Change';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Heading } from '@/components/ui/Heading';
import { HiddenBanner } from '@/components/ui/HiddenBanner';
import { Hint } from '@/components/ui/Hint';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { ListBones } from '@/components/ui/ListBones';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Segmented } from '@/components/ui/Segmented';
import { Title } from '@/components/ui/Title';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import { ApiError } from '@/lib/api/ApiError';
import { useErrorText } from '@/lib/errors/useErrorText';
import { goBack } from '@/lib/nav/goBack';
import { useMoney } from '@/lib/preferences/useMoney';
import { keys } from '@/lib/queries/keys';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { assistantApi } from '../api/assistantApi';
import { OwnStocks } from '../components/OwnStocks';
import { PlanDonut } from '../components/PlanDonut';
import { PlanDrift } from '../components/PlanDrift';
import { PlanHow } from '../components/PlanHow';
import { PlanWarning } from '../components/PlanWarning';
import { planRows } from '../hooks/planRows';
import { usePlanPdf } from '../hooks/usePlanPdf';
import { usePlan } from '../hooks/useAssistantData';

export function InvestPlanScreen() {
  const { t } = useLocale();
  const query = usePlan();
  if (query.data) return <Plan plan={query.data} />;
  if (query.error instanceof ApiError && query.error.status === 404) return <Screen header={<Header onBack={goBack} />} footer={<Btn title={t('common.continue')} onPress={() => router.replace('/invest/questions')} />}><Title title={t('plan.title')} note={t('plan.notDone')} /></Screen>;
  return <Screen header={<Header onBack={goBack} />}>{query.isError ? <Trouble error={query.error} retry={() => void query.refetch()} /> : <ListBones title rows={6} />}</Screen>;
}

function Plan({ plan }: { plan: InvestmentPlanDto }) {
  const { t } = useLocale();
  const money = useMoney();
  const client = useQueryClient();
  const errorText = useErrorText();
  const pdf = usePlanPdf();
  const [insisting, setInsisting] = useState(false);
  const canStocks = (plan.canPickStocks || plan.way === 'stocks') && plan.stocksPercent > 0;
  const stocks = canStocks && plan.way === 'stocks';
  const amount = plan.monthly + plan.lumpSum;
  const rows = planRows(plan, stocks);
  const funds = plan.allocations.filter((a) => a.top && !(stocks && (a.bucket === 'core' || a.bucket === 'sat')));
  const setWay = (way: InvestmentWay) => {
    client.setQueryData(keys.plan, { ...plan, way });
    void assistantApi.setAmounts({ way }).then((next) => client.setQueryData(keys.plan, next), (error: unknown) => { client.setQueryData(keys.plan, plan); toast(errorText(error)); });
  };
  const amountRow = (which: 'monthly' | 'lumpSum') => () => router.push({ pathname: '/invest/amount', params: { which } });
  return (
    <Screen testID="plan" header={<Header onBack={goBack} end={<LinkBtn testID="again" title={t('plan.again')} onPress={() => router.push({ pathname: '/invest/questions', params: { again: '1' } })} />} />}>
      <HiddenBanner />
      <Title context={t('plan.nature')} title={t(`band.${plan.band}`)} note={t(`band.${plan.band}.note`)} size={42} />
      {plan.warning ? <PlanWarning step={plan.warning} /> : null}
      <Group style={{ marginTop: 14 }}>
        <Row testID="monthly" title={t('plan.monthly')} note={plan.monthly === plan.suggestedMonthly && plan.monthly > 0 ? t('plan.suggested') : undefined} value={money(plan.monthly)} onPress={amountRow('monthly')} />
        <Row title={t('plan.lump')} value={money(plan.lumpSum)} onPress={amountRow('lumpSum')} />
      </Group>
      {canStocks ? <Segmented style={{ marginTop: 14 }} label={t('plan.way')} value={stocks ? 'stocks' : 'funds'} onChange={setWay} options={[{ key: 'funds', title: t('plan.way.funds') }, { key: 'stocks', title: t('plan.way.stocks') }]} /> : null}
      <PlanDonut rows={rows} amount={amount} withLump={plan.lumpSum > 0} />
      {stocks ? <OwnStocks amount={Math.round((amount * plan.stocksPercent) / 100)} /> : null}
      {funds.length ? (
        <View>
          <Heading title={t(stocks ? 'plan.restFunds' : 'plan.firstOfEach')} />
          <Group>{funds.map((a) => <Row key={a.bucket} testID={`bucket-${a.bucket}`} title={a.top?.name ?? ''} note={t(`bucket.${a.bucket}`)} end={<Change value={a.top?.returnYtd} />} onPress={() => router.push(`/invest/funds/${a.bucket}`)} />)}</Group>
          {funds.some((a) => a.bucket === 'sat') ? <Hint text={t('sector.shariahDisclaimer')} style={{ marginTop: 8 }} /> : null}
          <Hint text={t('plan.returnNote')} style={{ marginTop: 8 }} />
        </View>
      ) : null}
      <PlanDrift rows={rows} />
      <Btn kind="second" testID="record-purchase" title={t('plan.record')} style={{ marginTop: 14 }} onPress={() => router.push('/invest/purchase')} />
      <Btn kind="second" testID="export-pdf" title={t('pdf.export')} phase={pdf.phase} style={{ marginTop: 10 }} onPress={() => pdf.save(plan, rows)} />
      <PlanHow plan={plan} />
      {!canStocks && plan.stocksPercent > 0 ? <LinkBtn title={t('plan.insist')} style={{ marginTop: 10 }} onPress={() => setInsisting(true)} /> : null}
      <Hint text={t('plan.foot')} />
      <BottomSheet bare open={insisting} onClose={() => setInsisting(false)} title={t('plan.insistTitle')}>
        <Txt style={{ marginBottom: 16 }}>{t('plan.insistNote')}</Txt>
        <View style={{ gap: 10 }}><Btn title={t('plan.insistStay')} onPress={() => setInsisting(false)} /><Btn kind="second" title={t('plan.insistGo')} onPress={() => { setInsisting(false); setWay('stocks'); }} /></View>
      </BottomSheet>
    </Screen>
  );
}
