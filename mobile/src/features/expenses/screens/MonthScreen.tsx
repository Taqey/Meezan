import type { MonthSummaryDto } from '@meezan/core/contracts/money/MonthSummaryDto';
import { router } from 'expo-router';
import { View } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { Fact } from '@/components/ui/Fact';
import { Header } from '@/components/ui/Header';
import { HiddenBanner } from '@/components/ui/HiddenBanner';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { ListBones } from '@/components/ui/ListBones';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import { dayParts } from '@/lib/dates/dayParts';
import { useMonthName } from '@/lib/dates/useMonthName';
import { useErrorText } from '@/lib/errors/useErrorText';
import { undoMovement } from '@/lib/money/undoMovement';
import { useBusy } from '@/lib/motion/useBusy';
import { useMoney } from '@/lib/preferences/useMoney';
import { useMonth } from '@/lib/queries/useMonth';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { expensesApi } from '../api/expensesApi';

export function MonthScreen() {
  const month = useMonth();
  if (month.data) return <Summary month={month.data} />;
  return <Screen header={<Header onBack={goBack} />}>{month.isError ? <Trouble error={month.error} retry={() => void month.refetch()} /> : <ListBones title figure rows={5} rowHeight={48} />}</Screen>;
}

function Summary({ month: m }: { month: MonthSummaryDto }) {
  const { t } = useLocale();
  const money = useMoney();
  const name = useMonthName();
  const errorText = useErrorText();
  const refresh = useRefreshMoney();
  const { phase, run } = useBusy();
  const home = () => router.dismissTo('/home');
  const close = () => void run(expensesApi.closeMonth, ({ id }) => { refresh(); toast(t('month.moved'), { undo: id === undefined ? undefined : () => void undoMovement(id).then(refresh) }); }, (error) => toast(errorText(error)));
  const lines = [['month.received', m.received], ['month.reserved', -m.commitments], ['why.moved', -m.movedToSavings], ['why.movedEmergency', -m.movedToEmergency], ['why.essentials', -m.essentials], ['why.extras', -m.extras], ['month.extraIncome', m.extraIncome], ['why.fromSavings', m.fromSavings]] as const;
  return (
    <Screen header={<Header onBack={goBack} />} footer={m.isClosed || m.left <= 0 ? <Btn title={t('common.done')} onPress={home} /> : <><Btn testID="close-month" title={t('month.move', { amount: money(m.left) })} phase={phase} onPress={close} /><LinkBtn title={t('month.keep')} onPress={home} /></>}>
      <HiddenBanner />
      <Title title={t('month.title', { month: name(dayParts(m.period.start).month) })} note={t(m.isClosed ? 'month.closed' : 'month.ifNow')} />
      <Txt weight="semibold" style={{ marginTop: 12 }}>{t('month.leftOver')}</Txt>
      <RollingNumber personal value={m.left} size={96} color="positive" />
      <View style={{ marginTop: 22 }}>{lines.filter(([key, v]) => v !== 0 || ['month.received', 'why.essentials', 'why.extras'].includes(key)).map(([key, v]) => <Fact key={key} title={t(key)} value={money(v)} />)}</View>
      {m.fromSavings ? <Txt style={{ marginTop: 12 }}>{t('month.tookFromSavings', { amount: money(m.fromSavings), part: money(Math.ceil(m.fromSavings / 3)) })}</Txt> : null}
    </Screen>
  );
}
