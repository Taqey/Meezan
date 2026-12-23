import type { HealthDto } from '@meezan/core/contracts/assistant/HealthDto';
import { View } from 'react-native';
import { Bar } from '@/components/ui/Bar';
import { Card } from '@/components/ui/Card';
import { Hint } from '@/components/ui/Hint';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';

/** The score, what each part gave, and the one thing that raises it most. */
export function HealthCard({ health }: { health: HealthDto }) {
  const { t } = useLocale();
  return (
    <Card style={{ paddingHorizontal: 18, paddingVertical: 16 }}>
      <Txt accessibilityRole="header" size={18} weight="display">{t('health.title')}</Txt>
      <View style={{ flexDirection: 'row', alignItems: 'baseline', gap: 8 }}><RollingNumber value={health.score} size={56} /><Txt color="muted">{t('health.outOf')}</Txt></View>
      {health.parts.map((p, i) => {
        const value = t('health.value', { score: p.score, of: p.outOf });
        return (
          <View key={p.code} accessible accessibilityLabel={`${t(`health.${p.code}`)}: ${value}`} style={{ marginTop: 10 }}>
            <View style={{ flexDirection: 'row', justifyContent: 'space-between', marginBottom: 6 }}><Txt size={15.5} weight="semibold">{t(`health.${p.code}`)}</Txt><Txt size={15} color="muted">{value}</Txt></View>
            <Bar at={i} height={8} percent={(p.score / p.outOf) * 100} color={p.code === health.lowest && p.score < p.outOf ? 'red' : 'accent'} />
          </View>
        );
      })}
      {health.score < 100 ? <Txt weight="semibold" style={{ marginTop: 14 }}>{t(`health.raise.${health.lowest}`)}</Txt> : null}
      <Hint text={t('health.note')} style={{ marginTop: 6 }} />
    </Card>
  );
}
