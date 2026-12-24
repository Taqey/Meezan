import type { CommitmentDto } from '@meezan/core/contracts/money/CommitmentDto';
import type { CommitmentsDto } from '@meezan/core/contracts/money/CommitmentsDto';
import { router } from 'expo-router';
import { View } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Heading } from '@/components/ui/Heading';
import { HiddenBanner } from '@/components/ui/HiddenBanner';
import { Hint } from '@/components/ui/Hint';
import { ListBones } from '@/components/ui/ListBones';
import { Load } from '@/components/ui/Load';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Steps } from '@/components/ui/Steps';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { Warn } from '@/components/ui/Warn';
import { useDates } from '@/lib/dates/useDates';
import { useErrorText } from '@/lib/errors/useErrorText';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { commitmentPayments } from '@/lib/money/commitmentPayments';
import { useMoney } from '@/lib/preferences/useMoney';
import { useCommitments } from '@/lib/queries/useCommitments';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { commitmentsApi } from '../api/commitmentsApi';
import { DueCard } from '../components/DueCard';
import { PayoutCard } from '../components/PayoutCard';

export function CommitmentsScreen() {
  const { t } = useLocale();
  const commitments = useCommitments();
  return (
    <Screen
      header={<Header onBack={goBack} />}
      footer={commitments.data ? <Btn testID="add-commitment" title={t(commitments.data.items.length ? 'commitments.addMore' : 'commitments.addFirst')} onPress={() => router.push('/commitments/new')} /> : null}
    >
      <HiddenBanner />
      <Title title={t('commitments.monthly')} />
      <Load query={commitments} bones={<ListBones figure />}>{(data) => <Content data={data} />}</Load>
    </Screen>
  );
}

function Content({ data }: { data: CommitmentsDto }) {
  const { t, count } = useLocale();
  const money = useMoney();
  const dates = useDates();
  const errorText = useErrorText();
  const refresh = useRefreshMoney();
  const { items } = data;
  const name = (x: CommitmentDto) => x.name || t(`commitment.${x.type}`);
  const failed = (error: unknown) => toast(errorText(error));
  const pay = (x: CommitmentDto) => void commitmentPayments.pay(x.id).then(() => { refresh(); toast(t(x.paymentsLeft === 1 ? 'commitments.paidLast' : 'commitments.paid'), { undo: () => void commitmentPayments.undoPay(x.id).then(refresh, failed) }); }, failed);
  const receive = (x: CommitmentDto) => void commitmentsApi.receivePayout(x.id).then(() => { refresh(); toast(t('commitments.payoutDone')); }, failed);
  const note = (x: CommitmentDto) => {
    if (x.gameya) return x.paymentsLeft ? t('commitments.rowGameya', { payments: count('payment', x.paymentsLeft), date: dates.monthYear(x.gameya.payoutMonth) }) : t('commitments.finishedGameya');
    if (x.paymentsLeft === 0) return t('commitments.finished');
    const date = x.dueDayKnown ? dates.full(x.nextDue) : dates.monthYear(x.nextDue);
    return x.paymentsLeft ? t('commitments.row', { date, payments: count('payment', x.paymentsLeft) }) : date;
  };
  const costly = items.filter((x) => (x.effectiveRate ?? 0) > 0 && x.paymentsLeft !== 0).sort((a, b) => (b.effectiveRate ?? 0) - (a.effectiveRate ?? 0));
  const rate = (x: CommitmentDto) => isolate(formatPercent(x.effectiveRate ?? 0, { digits: 1 }));
  return (
    <View>
      <RollingNumber personal value={data.monthlyReserve} size={72} />
      <Txt>{t(items.length ? 'commitments.note' : 'commitments.empty')}</Txt>
      {data.shortBy ? <Warn title={t('commitments.tooMuch', { amount: money(data.shortBy) })} text={t('commitments.tooMuchNote')} /> : null}
      {items.filter((x) => x.canReceivePayout).map((x) => <PayoutCard key={x.id} item={x} onReceive={() => receive(x)} />)}
      {items.filter((x) => x.isDueNow).map((x) => <DueCard key={x.id} item={x} onPay={() => pay(x)} />)}
      {items.length ? <Group style={{ marginTop: 14 }}>{items.map((x) => <Row key={x.id} title={name(x)} note={note(x)} value={money(x.monthlyReserve)} testID={`commitment-${x.type}`} onPress={() => router.push(`/commitments/${x.id}`)} />)}</Group> : null}
      {costly.length ? (
        <>
          <Heading title={t('commitments.order')} />
          <Steps items={costly.map((x) => <Txt key={x.id}><Txt weight="semibold">{name(x)}</Txt> {x.earlyPaymentSaving ? t('commitments.orderRow', { rate: rate(x), amount: money(x.earlyPaymentSaving) }) : t('commitments.orderRowPlain', { rate: rate(x) })}</Txt>)} />
          <Hint text={t('commitments.orderNote')} />
        </>
      ) : null}
      {data.reservedNow ? <Hint text={t('commitments.held', { amount: money(data.reservedNow) })} /> : null}
    </View>
  );
}
