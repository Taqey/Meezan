import type { HealthDto } from '@meezan/core/contracts/assistant/HealthDto';
import { router } from 'expo-router';
import { View } from 'react-native';
import { Card } from '@/components/ui/Card';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';

/** The score and the one thing that raises it most. The rest is on its own page. */
export function HealthCard({ health }: { health: HealthDto }) {
  const { t } = useLocale();
  return (
    <Card style={{ paddingHorizontal: 18, paddingVertical: 16 }}>
      <Txt accessibilityRole="header" size={18} weight="display">{t('health.title')}</Txt>
      <View style={{ flexDirection: 'row', alignItems: 'baseline', gap: 8 }}><RollingNumber value={health.score} size={56} /><Txt color="muted">{t('health.outOf')}</Txt></View>
      {health.score < 100 ? <Txt weight="semibold">{t(`health.raise.${health.lowest}`)}</Txt> : null}
      <LinkBtn testID="health" title={t('health.open')} onPress={() => router.push('/health')} style={{ alignSelf: 'flex-start', marginStart: -6 }} />
    </Card>
  );
}
