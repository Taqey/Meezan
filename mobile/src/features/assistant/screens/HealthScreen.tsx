import type { HealthPartDto } from '@meezan/core/contracts/assistant/HealthPartDto';
import { router } from 'expo-router';
import { View } from 'react-native';
import { Bar } from '@/components/ui/Bar';
import { Btn } from '@/components/ui/Btn';
import { Card } from '@/components/ui/Card';
import { Header } from '@/components/ui/Header';
import { Hint } from '@/components/ui/Hint';
import { Load } from '@/components/ui/Load';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { useHealth } from '../hooks/useAssistantData';

const PLACES = { emergency: '/emergency', debt: '/commitments', surplus: '/budget', plan: '/expenses' } as const;

/** Four marks, how each is worked out, and one step that raises the lowest. */
export function HealthScreen() {
  const { t } = useLocale();
  const query = useHealth(true);
  const lowest = query.data && query.data.score < 100 ? query.data.lowest : undefined;
  const go = (code: HealthPartDto['code']) => { if (code === 'plan') router.navigate(PLACES.plan); else router.push(PLACES[code]); };
  return (
    <Screen testID="health-page" header={<Header onBack={goBack} />} footer={lowest ? <Btn testID="next" title={t(`health.go.${lowest}`)} onPress={() => go(lowest)} /> : undefined}>
      <Title title={t('health.title')} />
      <Load query={query}>{(health) => (
        <View>
          <View style={{ flexDirection: 'row', alignItems: 'baseline', gap: 8 }}><RollingNumber value={health.score} size={72} /><Txt color="muted">{t('health.outOf')}</Txt></View>
          {lowest ? <Txt weight="semibold">{t(`health.raise.${lowest}`)}</Txt> : null}
          {health.parts.map((p, i) => (
            <Card key={p.code} style={{ paddingHorizontal: 18, paddingVertical: 14, marginTop: 12 }}>
              <View style={{ flexDirection: 'row', justifyContent: 'space-between', gap: 12, marginBottom: 8 }}><Txt weight="semibold" style={{ flex: 1 }}>{t(`health.${p.code}`)}</Txt><Txt size={16} color="muted">{t('health.value', { score: p.score, of: p.outOf })}</Txt></View>
              <Bar at={i} height={8} percent={(p.score / p.outOf) * 100} color={p.code === lowest ? 'red' : 'accent'} />
              <Txt size={15.5} color="muted" style={{ marginTop: 8 }}>{t(`health.${p.code}.why`)}</Txt>
            </Card>
          ))}
          <Hint text={t('health.about')} />
        </View>
      )}</Load>
    </Screen>
  );
}
