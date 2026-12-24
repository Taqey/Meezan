import { useEffect, useState } from 'react';
import { View } from 'react-native';
import Animated, { interpolate, interpolateColor, useAnimatedStyle, useReducedMotion, useSharedValue, withTiming } from 'react-native-reanimated';
import { ease } from '@/lib/motion/easing';
import { useTheme } from '@/providers/useTheme';
import { Icon } from './icons/Icon';
import { Tap } from './Tap';
import { Txt } from './Txt';

const WIDTH = 92;
const HEIGHT = 38;
const CIRCLE = 30;

interface DoneButtonProps {
  title: string;
  done: boolean;
  /** What the button does, and what tapping the check does, for screen readers. */
  label: string;
  undoLabel: string;
  /** Resolves to false when it did not work, and the button goes back. */
  onChange(done: boolean): Promise<boolean>;
  /** Asks something first instead of doing it at once. */
  ask?(): void;
  testID?: string;
}

/** A navy button that shrinks into a small green check once its thing is done, so green always means done. Tapping the check takes it back. The place it holds never changes. */
export function DoneButton({ title, done, label, undoLabel, onChange, ask, testID }: DoneButtonProps) {
  const { c } = useTheme();
  const still = useReducedMotion();
  // Shown at once; the server's answer follows.
  const [asked, setAsked] = useState<boolean | null>(null);
  if (asked === done) setAsked(null);
  const shown = asked ?? done;
  const at = useSharedValue(shown ? 1 : 0);
  useEffect(() => { at.set(withTiming(shown ? 1 : 0, { duration: still ? 0 : 340, easing: ease })); }, [at, shown, still]);
  const box = useAnimatedStyle(() => ({ width: interpolate(at.value, [0, 1], [WIDTH, CIRCLE]), height: interpolate(at.value, [0, 1], [HEIGHT, CIRCLE]), backgroundColor: interpolateColor(at.value, [0, 1], [c.panelSecond, c.accent]) }), [c]);
  const words = useAnimatedStyle(() => ({ opacity: interpolate(at.value, [0, 0.4], [1, 0], 'clamp') }));
  const check = useAnimatedStyle(() => ({ opacity: interpolate(at.value, [0.55, 1], [0, 1], 'clamp'), transform: [{ scale: interpolate(at.value, [0.55, 1], [0.4, 1], 'clamp') }] }));
  const press = async () => {
    if (asked !== null) return;
    if (ask && !shown) { ask(); return; }
    setAsked(!shown);
    if (!await onChange(!shown)) setAsked(null);
  };
  return (
    <Tap testID={testID} onPress={() => void press()} ripple={false} scale={0.92} label={shown ? undoLabel : label} state={{ checked: shown, busy: asked !== null }} style={{ width: WIDTH, height: 44, alignItems: 'flex-end', justifyContent: 'center' }}>
      <Animated.View style={[{ borderRadius: 99, overflow: 'hidden', alignItems: 'center', justifyContent: 'center' }, box]}>
        <Animated.View style={words}><View style={{ width: WIDTH, paddingHorizontal: 8 }}><Txt size={15} weight="display" line={1.3} align="center" color="onPanelSecond" numberOfLines={1} adjustsFontSizeToFit maxFontSizeMultiplier={1.05}>{title}</Txt></View></Animated.View>
        <Animated.View style={[{ position: 'absolute' }, check]}><Icon name="check" size={18} stroke={3.2} color="onAccent" /></Animated.View>
      </Animated.View>
    </Tap>
  );
}
