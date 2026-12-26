import type { Bucket } from '@meezan/core/contracts/assistant/Bucket';
import { useQuery } from '@tanstack/react-query';
import { router, useLocalSearchParams } from 'expo-router';
import { View } from 'react-native';
import { Change } from '@/components/ui/Change';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Hint } from '@/components/ui/Hint';
import { Load } from '@/components/ui/Load';
import { Logo } from '@/components/ui/Logo';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { goBack } from '@/lib/nav/goBack';
import { keys } from '@/lib/queries/keys';
import { useLocale } from '@/providers/useLocale';
import { assistantApi } from '../api/assistantApi';

/** The first fund of a type and five alternatives. */
export function BucketFundsScreen() {
  const { t } = useLocale();
  const { bucket } = useLocalSearchParams<{ bucket: Bucket }>();
  const query = useQuery({ queryKey: [...keys.plan, 'funds', bucket], queryFn: ({ signal }) => assistantApi.funds(bucket, signal) });
  return (
    <Screen header={<Header onBack={goBack} />}>
      <Title title={t(`bucket.${bucket}`)} note={t(`bucket.${bucket}.note`)} />
      <View style={{ marginTop: 16 }}><Load query={query}>{(list) => (!list.length ? <Txt>{t('funds.none')}</Txt> : <Group>{list.map((f, i) => <Row key={f.code} testID={`fund-${f.code}`} icon={<Logo path={f.logo} name={f.name} />} title={f.name} note={i ? f.code : `${t('funds.first')} · ${f.code}`} end={<Change value={f.returnYtd} />} onPress={() => router.push(`/markets/funds/${f.code}`)} />)}</Group>)}</Load></View>
      {bucket === 'sat' ? <Hint text={t('sector.shariahDisclaimer')} style={{ marginTop: 10 }} /> : null}
      <Hint text={t('funds.order')} />
    </Screen>
  );
}
