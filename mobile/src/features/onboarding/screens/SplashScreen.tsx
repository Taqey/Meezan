import { useEffect, useState } from 'react';
import { View } from 'react-native';
import Animated, { Easing, useAnimatedStyle, useReducedMotion, useSharedValue, withDelay, withTiming } from 'react-native-reanimated';
import Svg, { Path } from 'react-native-svg';
import { Spinner } from '@/components/ui/Spinner';
import { Txt } from '@/components/ui/Txt';
import { useUpdatePhase } from '@/lib/updates/updatePhaseStore';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

const BARS = ['M55 0H92V44L52 106H0V83Z', 'M123 21H175V44L120 127H83V83Z'];
const WIDTH = 132;

/** The two bars settle into balance, then the app goes where it should. */
export function SplashScreen({ onDone }: { onDone(): void }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const still = useReducedMotion();
  const updatePhase = useUpdatePhase((s) => s.phase);
  const [settled, setSettled] = useState(false);
  const fall = useSharedValue(still ? 1 : 0);
  const name = useSharedValue(still ? 1 : 0);
  useEffect(() => {
    fall.set(withTiming(1, { duration: 900, easing: Easing.bezier(0.3, 1.3, 0.4, 1) }));
    name.set(withDelay(500, withTiming(1, { duration: 450 })));
    const timer = setTimeout(() => { setSettled(true); onDone(); }, still ? 700 : 1700);
    return () => clearTimeout(timer);
  }, [fall, name, onDone, still]);
  const left = useAnimatedStyle(() => ({ opacity: Math.min(1, fall.value * 1.4), transform: [{ translateY: -66 * (1 - fall.value) }] }));
  const right = useAnimatedStyle(() => ({ opacity: Math.min(1, fall.value * 1.4), transform: [{ translateY: 66 * (1 - fall.value) }] }));
  const word = useAnimatedStyle(() => ({ opacity: name.value, transform: [{ translateY: 16 * (1 - name.value) }] }));
  const height = (WIDTH * 127) / 175;
  return (
    <View testID="splash" accessible accessibilityLabel={t('auth.splash')} style={{ flex: 1, backgroundColor: c.accent, alignItems: 'center', justifyContent: 'center', gap: 22, paddingBottom: 40 }}>
      <View style={{ width: WIDTH, height }}>
        {BARS.map((d, i) => <Animated.View key={d} style={[{ position: 'absolute', width: WIDTH, height }, i ? right : left]}><Svg width={WIDTH} height={height} viewBox="0 0 175 127"><Path d={d} fill={c.onAccent} /></Svg></Animated.View>)}
      </View>
      <Animated.View style={word}><Txt size={44} weight="display" color="onAccent" align="center">{t('app.name')}</Txt></Animated.View>
      {settled && updatePhase === 'checking' ? (
        <View style={{ flexDirection: 'row', alignItems: 'center', gap: 10, marginTop: 8 }}>
          <Spinner color="onAccent" size={18} />
          <Txt size={14.5} color="onAccent">{t('update.checking')}</Txt>
        </View>
      ) : null}
    </View>
  );
}
