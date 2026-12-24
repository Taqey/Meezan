import type { HealthDto } from '@meezan/core/contracts/assistant/HealthDto';
import { router } from 'expo-router';
import { Card } from '@/components/ui/Card';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';
import { HealthScore } from './HealthScore';

/** The first thing in the assistant: where the person stands. How it is worked out is on its own page. */
export function HealthHero({ health }: { health: HealthDto }) {
  const { t } = useLocale();
  return (
    <Card style={{ borderRadius: 28, paddingHorizontal: 18, paddingTop: 16, paddingBottom: 8, marginTop: 4, marginBottom: 10 }}>
      <Txt accessibilityRole="header" size={18} weight="display">{t('health.title')}</Txt>
      <HealthScore score={health.score} />
      <LinkBtn testID="health" title={t('health.open')} onPress={() => router.push('/health')} style={{ alignSelf: 'flex-start', marginStart: -6 }} />
    </Card>
  );
}
