import { useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { SubjectSheet } from '@/components/market/SubjectSheet';
import { Header } from '@/components/ui/Header';
import { Hint } from '@/components/ui/Hint';
import { Screen } from '@/components/ui/Screen';
import { Segmented } from '@/components/ui/Segmented';
import { Title } from '@/components/ui/Title';
import type { SubjectKind } from '@/lib/market/Subject';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { CompareTable } from '../components/CompareTable';
import { Slot } from '../components/Slot';
import { useCompared } from '../hooks/useCompared';

type Codes = readonly [string | undefined, string | undefined];

/** Two of the same kind, figure by figure. It names no winner. */
export function CompareScreen() {
  const { t } = useLocale();
  const params = useLocalSearchParams<{ kind?: SubjectKind; a?: string; b?: string }>();
  const [kind, setKind] = useState<SubjectKind>(params.kind === 'fund' ? 'fund' : 'stock');
  const [codes, setCodes] = useState<Codes>([params.a, params.b]);
  const [open, setOpen] = useState<0 | 1 | null>(null);
  const { subjects, rows, failed, retry } = useCompared(kind, codes);
  return (
    <Screen testID="compare-page" gutter={16} header={<Header onBack={goBack} />}>
      <Title title={t('compare.title')} note={t('compare.note')} size={28} />
      <Segmented label={t('compare.title')} value={kind} onChange={(next) => { setKind(next); setCodes([undefined, undefined]); }} options={[{ key: 'stock', title: t('markets.stocks') }, { key: 'fund', title: t('markets.funds') }]} style={{ marginTop: 14 }} />
      <View style={{ flexDirection: 'row', gap: 10, marginTop: 12 }}>
        {([0, 1] as const).map((i) => <Slot key={i} at={i} kind={kind} code={codes[i]} subject={subjects[i]} onPress={() => setOpen(i)} />)}
      </View>
      {codes[0] && codes[1] ? <CompareTable names={[subjects[0]?.name ?? codes[0], subjects[1]?.name ?? codes[1]]} rows={rows} failed={failed} retry={retry} /> : null}
      <Hint text={t(kind === 'stock' ? 'compare.foot' : 'compare.footFunds')} />
      <SubjectSheet kind={kind} open={open !== null} without={open === null ? undefined : codes[open === 0 ? 1 : 0]} onClose={() => setOpen(null)} onPick={(x) => setCodes(open === 1 ? [codes[0], x.code] : [x.code, codes[1]])} />
    </Screen>
  );
}
