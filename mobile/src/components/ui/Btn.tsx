import { useEffect, useState } from 'react';
import type { ReactNode } from 'react';
import { useWindowDimensions, View } from 'react-native';
import type { StyleProp, ViewStyle } from 'react-native';
import Animated, { useAnimatedStyle, useSharedValue, withSequence, withTiming } from 'react-native-reanimated';
import { ease } from '@/lib/motion/easing';
import type { Palette } from '@/lib/theme/palette';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Icon } from './icons/Icon';
import { Spinner } from './Spinner';
import { Tap } from './Tap';
import { Txt } from './Txt';
import { useShort } from './useShort';

export type BtnPhase = 'idle' | 'busy' | 'done';
type Kind = 'primary' | 'green' | 'soft' | 'raised' | 'danger' | 'outline';

const looks: Record<Kind, [keyof Palette | null, keyof Palette]> = {
  primary: ['primary', 'onPrimary'], green: ['accent', 'onAccent'], soft: ['field', 'text'], raised: ['raised', 'text'], danger: ['error', 'onDanger'], outline: [null, 'onPanel'],
};

interface BtnProps {
  title: string;
  onPress(): void;
  kind?: Kind;
  phase?: BtnPhase;
  disabled?: boolean;
  icon?: ReactNode;
  height?: number;
  size?: number;
  label?: string;
  style?: StyleProp<ViewStyle>;
  testID?: string;
  /** Shares its row with another button: the words stay on one line. */
  paired?: boolean;
}

/** The main button: while it works it closes into a circle, then turns into a check. A greyed button shakes when tapped. */
export function Btn({ title, onPress, kind = 'primary', phase = 'idle', disabled, icon, height, size, label, style, testID, paired }: BtnProps) {
  const { c } = useTheme();
  const { t } = useLocale();
  const short = useShort();
  const { width: screen } = useWindowDimensions();
  const [back, front] = looks[kind];
  const plain = kind === 'soft' || kind === 'raised';
  const tall = height ?? (short ? 54 : 60);
  const [full, setFull] = useState(0);
  const width = useSharedValue(0);
  const shift = useSharedValue(0);
  useEffect(() => {
    if (full) width.set(withTiming(phase === 'idle' ? full : tall, { duration: 380, easing: ease }));
  }, [full, phase, tall, width]);
  const shrink = useAnimatedStyle(() => ({ width: width.value || '100%', transform: [{ translateX: shift.value }] }));
  const press = () => {
    if (phase !== 'idle') return;
    if (disabled) {
      shift.set(withSequence(...[9, -8, 5, -3, 0].map((x) => withTiming(x, { duration: 76 }))));
      return;
    }
    onPress();
  };
  const done = phase === 'done';
  return (
    <View style={[{ width: paired ? 'auto' : '100%', alignItems: 'center' }, style]} onLayout={({ nativeEvent }) => { if (phase === 'idle') { setFull(nativeEvent.layout.width); width.set(nativeEvent.layout.width); } }}>
      <Animated.View style={shrink}>
        <Tap
          onPress={press} scale={0.955} ripple={disabled ? false : front} label={phase === 'busy' ? t('common.wait') : (label ?? title)} state={{ disabled: !!disabled, busy: phase === 'busy' }} testID={testID}
          style={[{ minHeight: tall, borderRadius: 99, alignItems: 'center', justifyContent: 'center', paddingHorizontal: phase === 'idle' ? (paired ? (size ? 16 : 6) : 14) : 0, backgroundColor: done ? c.accent : disabled ? c.disabled : back ? c[back] : 'transparent' },
            kind === 'outline' && { borderWidth: 2, borderColor: c.panelOutline }]}
        >
          {phase === 'busy' ? <Spinner color={front} /> : done ? <Icon name="check" size={28} stroke={3} color="onAccent" /> : (
            <View style={{ flexDirection: 'row', alignItems: 'center', gap: 12 }}>
              {icon}
              <Txt numberOfLines={paired ? 1 : 2} adjustsFontSizeToFit={paired} maxFontSizeMultiplier={paired ? 1.05 : 1.3} align="center" size={paired ? Math.min(size ?? (plain ? 17 : 18), screen * 0.045) : (size ?? (plain ? 17 : 18))} weight={plain ? 'semibold' : 'display'} color={disabled ? 'onDisabled' : front} style={{ flexShrink: 1 }}>{title}</Txt>
            </View>
          )}
        </Tap>
      </Animated.View>
    </View>
  );
}
