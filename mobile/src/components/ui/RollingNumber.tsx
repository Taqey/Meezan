import { useEffect, useState } from 'react';
import type { ReactNode } from 'react';
import { Platform, View } from 'react-native';
import Animated, { useAnimatedStyle, useReducedMotion, useSharedValue, withDelay, withTiming } from 'react-native-reanimated';
import { formatNumber } from '@/lib/format/formatNumber';
import { ease } from '@/lib/motion/easing';
import type { Palette } from '@/lib/theme/palette';
import { usePreferences } from '@/lib/preferences/preferencesStore';
import { drawn } from './drawn';
import { figureSize } from './figureSize';
import { Ltr } from './Ltr';
import { Txt } from './Txt';

interface RollingNumberProps {
  value: number;
  size: number;
  color?: keyof Palette;
  /** Personal amounts turn into dots when the user hides them. */
  personal?: boolean;
  suffix?: string;
  /** Always two decimals. */
  price?: boolean;
  align?: 'start' | 'center';
}

/**
 * Like a price board: digits come down from above when the number rises and up from below when it falls.
 * Only the final number can be read: the moving digits are a drawing.
 */
export function RollingNumber({ value, size, color = 'text', personal, suffix = '', price, align = 'start' }: RollingNumberProps) {
  const hidden = usePreferences((s) => s.hideAmounts) && personal;
  const still = useReducedMotion();
  const text = formatNumber(value, 2, price) + suffix;
  const [board, setBoard] = useState({ text, value, before: '', up: true, run: 0 });
  if (board.text !== text) setBoard({ text, value, before: board.text, up: value >= board.value, run: board.run + 1 });
  const px = figureSize(text, size);
  const wrap = (node: ReactNode, words?: ReactNode) => <View accessible accessibilityLabel={hidden ? '••••' : text} style={{ flexDirection: 'row', justifyContent: align === 'center' ? 'center' : 'flex-start' }}>{node}{words}</View>;
  if (hidden) return wrap(<Txt size={size * 0.8} weight="display" color={color} line={1.25}>•••••</Txt>);
  if (still) return wrap(<Txt size={px} weight="display" color={color} line={1.2} maxFontSizeMultiplier={1}>{text}</Txt>);
  const old = board.before.padStart(board.text.length, ' ').slice(-board.text.length);
  return wrap(
    <Ltr style={{ flexDirection: 'row' }} aria-hidden accessibilityElementsHidden importantForAccessibility="no-hide-descendants">
      {[...board.text].map((char, i) => <Cell key={`${board.run}-${i}`} char={char} old={old[i] ?? ' '} up={board.up} at={i} size={px} color={color} />)}
    </Ltr>,
    Platform.OS === 'web' ? <Txt style={{ position: 'absolute', opacity: 0 }}>{text}</Txt> : null,
  );
}

function Cell({ char, old, up, at, size, color }: { char: string; old: string; up: boolean; at: number; size: number; color: keyof Palette }) {
  const moves = /\d/.test(char) && char !== old;
  const roll = useSharedValue(moves ? 0 : 1);
  useEffect(() => { roll.set(withDelay(Math.min(at * 20, 90), withTiming(1, { duration: 320, easing: ease }))); }, [at, roll]);
  const height = Math.round(size * 1.2);
  const way = up ? -1 : 1;
  const come = useAnimatedStyle(() => ({ transform: [{ translateY: way * height * (1 - roll.value) }] }));
  const leave = useAnimatedStyle(() => ({ transform: [{ translateY: -way * height * roll.value }] }));
  const glyph = (text: string) => <Txt size={size} weight="display" color={color} align="center" maxFontSizeMultiplier={1} style={{ lineHeight: height, letterSpacing: -size * 0.045 }} {...drawn(text)} />;
  return (
    <View style={{ height, overflow: moves ? 'hidden' : 'visible' }}>
      <Animated.View style={come}>{glyph(char)}</Animated.View>
      {moves && /\d/.test(old) ? <Animated.View style={[{ position: 'absolute', start: 0, end: 0, top: 0 }, leave]}>{glyph(old)}</Animated.View> : null}
    </View>
  );
}
