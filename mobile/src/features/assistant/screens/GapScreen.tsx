import { router } from 'expo-router';
import { Btn } from '@/components/ui/Btn';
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
import { useLocale } from '@/providers/useLocale';
import { useGap } from '../hooks/useAssistantData';

/** Spending above income: each way out, and the number moves as it is used. */
export function GapScreen() {
  const { t } = useLocale();
  const money = useMoney();
  const query = useGap();
  const data = query.data;
  if (!data) return <Screen header={<Header onBack={goBack} />}>{query.isError ? <Trouble error={query.error} retry={() => void query.refetch()} /> : <ListBones title figure rows={3} />}</Screen>;
  const open = data.shortfall > 0;
  return (
    <Screen header={<Header onBack={goBack} />} footer={<Btn kind={open ? 'soft' : 'primary'} title={t('common.done')} onPress={goBack} />}>
      <HiddenBanner />
      <Title title={t(open ? 'gap.title' : 'gap.closed')} note={t(open ? 'gap.note' : 'gap.closedNote')} />
      <RollingNumber personal value={data.shortfall} size={84} color={open ? 'negative' : 'positive'} />
      <Txt>{t('gap.short')}</Txt>
      {open ? (
        <Group style={{ marginTop: 16 }}>
          <Row title={t('gap.essentials')} note={t('gap.now', { amount: money(data.essentials) })} onPress={() => router.push('/setup/essentials')} />
          <Row title={t('gap.commitments')} note={t('gap.reserved', { amount: money(data.reserved) })} onPress={() => router.push('/commitments')} />
          <Row title={t('gap.income')} note={t('gap.now', { amount: money(data.usualIncome) })} onPress={() => router.push('/setup/income')} />
        </Group>
      ) : null}
    </Screen>
  );
}
