import { healthBand } from '@meezan/core/assistant/healthBand';
import { useWindowDimensions, View } from 'react-native';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';
import { HEALTH_COLORS } from './HEALTH_COLORS';
import { HealthScale } from './HealthScale';

/** The score in the colour of its group, the name of the group, its place on the scale and what it means. */
export function HealthScore({ score }: { score: number }) {
  const { t } = useLocale();
  // On the narrowest phones 100 and the longest name still share one line.
  const narrow = useWindowDimensions().width < 360;
  const band = healthBand(score);
  const color = HEALTH_COLORS[band];
  const name = t(`health.band.${band}`);
  const means = t(`health.means.${band}`);
  return (
    <View testID="health-score" accessible role="group" accessibilityLabel={t('health.spoken', { score, band: name, means })}>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: 14, marginBottom: 10 }}>
        <RollingNumber value={score} size={narrow ? 64 : 76} color={color} />
        <View style={{ flex: 1 }}>
          <Txt size={narrow ? 22 : 26} weight="display" line={1.3} color={color} maxFontSizeMultiplier={narrow ? 1 : 1.15}>{name}</Txt>
          <Txt size={16} color="muted" line={1.3}>{t('health.outOf')}</Txt>
        </View>
      </View>
      <HealthScale score={score} />
      <Txt style={{ marginTop: 12 }}>{means}</Txt>
    </View>
  );
}
