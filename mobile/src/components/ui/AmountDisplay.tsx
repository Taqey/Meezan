import { useEffect } from 'react';
import { View } from 'react-native';
import Animated, { useAnimatedStyle, useReducedMotion, useSharedValue, withTiming } from 'react-native-reanimated';
import { formatNumber } from '@/lib/format/formatNumber';
import { ease } from '@/lib/motion/easing';
import { figureSize } from './figureSize';
import { Ltr } from './Ltr';
import { Txt } from './Txt';
import { useShort } from './useShort';

/** The amount being typed: every digit slides in as it is entered. */
export function AmountDisplay({ value, unit }: { value: number; unit: string }) {
  const short = useShort();
  const text = formatNumber(value);
  const size = Math.min(figureSize(text, 78), short ? 58 : 78);
  const chars = [...text].map((char, i) => ({ char, key: char === ',' ? `c${i}` : `d${text.slice(0, i).replace(/,/g, '').length}` }));
  return (
    <View accessible accessibilityLiveRegion="polite" accessibilityLabel={`${text} ${unit}`} style={{ flexGrow: 1, minHeight: short ? 84 : 112, alignItems: 'center', justifyContent: 'center' }}>
      <Ltr style={{ flexDirection: 'row', opacity: value ? 1 : 0.55 }}>{chars.map(({ char, key }) => <Char key={key} char={char} size={size} />)}</Ltr>
      <Txt align="center">{unit}</Txt>
    </View>
  );
}

function Char({ char, size }: { char: string; size: number }) {
  const still = useReducedMotion();
  const drop = useSharedValue(still ? 1 : 0);
  useEffect(() => { drop.value = withTiming(1, { duration: 260, easing: ease }); }, [drop]);
  const style = useAnimatedStyle(() => ({ opacity: drop.value, transform: [{ translateY: -0.5 * size * (1 - drop.value) }] }));
  return <Animated.View style={style}><Txt size={size} weight="display" line={1.2} align="center" maxFontSizeMultiplier={1} style={{ letterSpacing: -size * 0.03 }}>{char}</Txt></Animated.View>;
}
