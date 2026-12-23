import { useState } from 'react';
import { View } from 'react-native';
import { Header } from '@/components/ui/Header';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Screen } from '@/components/ui/Screen';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { PeriodCard } from '../components/PeriodCard';
import { SpendingCard } from '../components/SpendingCard';
import { exampleBreakdown, exampleStats } from '../hooks/exampleYear';
import { goBack } from '@/lib/nav/goBack';

/** The charts with made-up numbers: a separate, labelled page that never touches the user's own. */
export function ExampleScreen() {
  const { c } = useTheme();
  const { t } = useLocale();
  const [stats] = useState(exampleStats);
  const [at, setAt] = useState(stats.periods.length - 1);
  const period = stats.periods[at];
  return (
    <Screen header={<Header onBack={goBack} />}>
      <View style={{ flexDirection: 'row', flexWrap: 'wrap', alignItems: 'center', justifyContent: 'space-between', borderRadius: 18, backgroundColor: c.flash, paddingHorizontal: 16, paddingVertical: 4 }}><Txt weight="semibold">{t('expenses.exampleNote')}</Txt><LinkBtn title={t('expenses.exampleBack')} onPress={goBack} /></View>
      <PeriodCard stats={stats} reserve={0} selected={at} onSelect={setAt} />
      {period ? <SpendingCard unit="month" period={period.key} total={period.total} example={exampleBreakdown} /> : null}
    </Screen>
  );
}
