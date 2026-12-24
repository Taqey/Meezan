import { router } from 'expo-router';
import { useState } from 'react';
import { Btn } from '@/components/ui/Btn';
import { Disclosure } from '@/components/ui/Disclosure';
import { Header } from '@/components/ui/Header';
import { HiddenBanner } from '@/components/ui/HiddenBanner';
import { Hint } from '@/components/ui/Hint';
import { ListBones } from '@/components/ui/ListBones';
import { Panel } from '@/components/ui/Panel';
import { PanelFact } from '@/components/ui/PanelFact';
import { Screen } from '@/components/ui/Screen';
import { Segmented } from '@/components/ui/Segmented';
import { SliderField } from '@/components/ui/SliderField';
import { Title } from '@/components/ui/Title';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import { goBack } from '@/lib/nav/goBack';
import { useHome } from '@/lib/queries/useHome';
import { useMyMoney } from '@/lib/queries/useMyMoney';
import { useLocale } from '@/providers/useLocale';
import { useStress } from '../hooks/useStress';
import type { Shock } from '../hooks/useStress';

/** Three bad days, on the user's own numbers. */
export function StressTestScreen() {
  const { t } = useLocale();
  const home = useHome();
  const my = useMyMoney();
  const stress = useStress(my);
  const [shock, setShock] = useState<Shock>('job');
  const [prices, setPrices] = useState(20);
  const [currency, setCurrency] = useState(20);
  const head = <Header onBack={goBack} />;
  if (!home.data) return <Screen header={head}>{home.isError ? <Trouble error={home.error} retry={() => void home.refetch()} /> : <ListBones title figure />}</Screen>;
  if (!my.ready) return <Screen header={head} footer={<Btn testID="finish-setup" title={t('stress.setup')} onPress={() => router.navigate('/home')} />}><Title title={t('stress.title')} note={t('stress.need')} size={28} /></Screen>;
  const result = stress(shock, shock === 'prices' ? prices : currency);
  return (
    <Screen testID="stress-page" gutter={16} header={head}>
      <HiddenBanner />
      <Title title={t('stress.title')} note={t('stress.note')} size={28} />
      <Segmented<Shock> label={t('stress.title')} value={shock} onChange={setShock} options={[{ key: 'job', title: t('stress.job') }, { key: 'prices', title: t('stress.prices') }, { key: 'currency', title: t('stress.currency') }]} style={{ marginTop: 14 }} />
      <Panel>
        <Txt weight="semibold" color="onPanel">{result.title}</Txt>
        <Txt testID="stress-answer" accessibilityLiveRegion="polite" size={38} weight="display" line={1.45} color={result.bad ? 'figureDown' : 'figureUp'}>{result.answer}</Txt>
        {result.note ? <Txt color="panelMuted" style={{ marginBottom: 8 }}>{result.note}</Txt> : null}
        {result.facts.map(([title, value]) => <PanelFact key={title} title={title} value={value} />)}
      </Panel>
      {shock === 'prices' ? <SliderField key="prices" value={prices} onChange={setPrices} min={5} max={100} step={5} unit="%" label={t('stress.pricesQ')} /> : null}
      {shock === 'currency' ? <SliderField key="currency" value={currency} onChange={setCurrency} min={-40} max={100} step={5} unit="%" label={t('stress.currencyQ')} /> : null}
      <Hint text={result.advice} style={{ marginTop: 18 }} />
      <Disclosure title={t('common.howComputed')}>{t(`stress.${shock}.how`)}</Disclosure>
    </Screen>
  );
}
