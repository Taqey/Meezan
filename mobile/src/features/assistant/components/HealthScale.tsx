import { HEALTH_BANDS } from '@meezan/core/assistant/HEALTH_BANDS';
import { healthBand } from '@meezan/core/assistant/healthBand';
import { useEffect } from 'react';
import { View } from 'react-native';
import Animated, { useAnimatedStyle, useReducedMotion, useSharedValue, withDelay, withTiming } from 'react-native-reanimated';
import { Txt } from '@/components/ui/Txt';
import { isolate } from '@/lib/i18n/isolate';
import { ease } from '@/lib/motion/easing';
import { alpha } from '@/lib/theme/alpha';
import { LEAN } from '@/lib/theme/LEAN';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { HEALTH_COLORS } from './HEALTH_COLORS';

/** The four groups side by side, with a mark where the score stands. A drawing: the score beside it says the same in words. */
export function HealthScale({ score }: { score: number }) {
  const { t } = useLocale();
  const { c } = useTheme();
  const still = useReducedMotion();
  const now = healthBand(score);
  const shown = useSharedValue(still ? 1 : 0);
  useEffect(() => { shown.set(withDelay(still ? 0 : 200, withTiming(1, { duration: still ? 0 : 300, easing: ease }))); }, [shown, still]);
  const mark = useAnimatedStyle(() => ({ opacity: shown.value, transform: [{ scaleY: shown.value }, { skewX: LEAN }] }));
  return (
    <View testID="health-scale" aria-hidden accessibilityElementsHidden importantForAccessibility="no-hide-descendants" style={{ flexDirection: 'row', gap: 4 }}>
      {HEALTH_BANDS.map(({ code, from, to }) => {
        const here = code === now;
        const color = HEALTH_COLORS[code];
        return (
          <View key={code} style={{ flex: 1 }}>
            <View style={{ height: 22, justifyContent: 'center' }}>
              <View style={{ height: 10, borderRadius: 3, transform: [{ skewX: LEAN }], backgroundColor: here ? c[color] : alpha(c[color], 0.28) }} />
              {here ? <Animated.View style={[{ position: 'absolute', start: `${((score - from) / (to - from)) * 100}%`, marginStart: -2, width: 4, height: 22, borderRadius: 2, backgroundColor: c.text }, mark]} /> : null}
            </View>
            <Txt size={12} line={1.3} maxFontSizeMultiplier={1.1} color="muted" align="center" style={{ marginTop: 4 }}>{isolate(`${from}–${to}`)}</Txt>
            <Txt size={13} line={1.3} maxFontSizeMultiplier={1.1} weight={here ? 'semibold' : 'medium'} color={here ? color : 'muted'} align="center">{t(`health.band.${code}`)}</Txt>
          </View>
        );
      })}
    </View>
  );
}
