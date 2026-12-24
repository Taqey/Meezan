import { useEffect, useRef, useState } from 'react';
import { Keyboard, Platform, TextInput, View } from 'react-native';
import type { TextInputInstance } from 'react-native';
import Animated, { useAnimatedStyle, useSharedValue, withDelay, withSequence, withTiming } from 'react-native-reanimated';
import { buzz } from '@/lib/haptics/buzz';
import { ease } from '@/lib/motion/easing';
import { LEAN, UPRIGHT } from '@/lib/theme/LEAN';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Ltr } from './Ltr';
import { Txt } from './Txt';

const LENGTH = 6;

interface CodeInputProps {
  /** Resolves when the code was accepted; a thrown error is shown and the boxes empty. */
  onCode(code: string): Promise<void>;
  onAccepted(): void;
  errorText(error: unknown): string;
}

/** Six boxes: digits pop in, a right code turns green in a wave, a wrong one shakes. */
export function CodeInput({ onCode, onAccepted, errorText }: CodeInputProps) {
  const { t } = useLocale();
  const [code, setCode] = useState('');
  const [state, setState] = useState<'typing' | 'checking' | 'good'>('typing');
  const [error, setError] = useState('');
  const [focused, setFocused] = useState(false);
  const input = useRef<TextInputInstance>(null);
  const shift = useSharedValue(0);
  useEffect(() => {
    const first = setTimeout(() => input.current?.focus(), 480);
    // Android ignores the keyboard request while the last screen's keyboard is still closing, and the box then looks ready but is not.
    const again = setTimeout(() => { if (Platform.OS === 'android' && !Keyboard.isVisible()) { input.current?.blur(); input.current?.focus(); } }, 1100);
    return () => { clearTimeout(first); clearTimeout(again); };
  }, []);
  const change = (text: string) => {
    if (state !== 'typing') return;
    const next = text.replace(/[٠-٩]/g, (d) => String('٠١٢٣٤٥٦٧٨٩'.indexOf(d))).replace(/\D/g, '').slice(0, LENGTH);
    setCode(next);
    setError('');
    if (next.length < LENGTH) return;
    setState('checking');
    onCode(next).then(() => {
      setState('good');
      buzz();
      setTimeout(onAccepted, 760);
    }, (cause: unknown) => {
      setState('typing');
      setCode('');
      setError(errorText(cause));
      shift.set(withSequence(...[9, -8, 5, -3, 0].map((x) => withTiming(x, { duration: 76 }))));
    });
  };
  const row = useAnimatedStyle(() => ({ transform: [{ translateX: shift.value }] }));
  return (
    <View style={{ marginTop: 28 }}>
      <Animated.View style={row}>
        <Ltr style={{ flexDirection: 'row', gap: 9 }}>
          {Array.from({ length: LENGTH }, (_, i) => <Box key={i} at={i} digit={code[i] ?? ''} good={state === 'good'} bad={!!error} active={focused && state === 'typing' && i === code.length} />)}
          <TextInput
            ref={input} testID="code" value={code} onChangeText={change} maxLength={LENGTH} inputMode="numeric" autoComplete="one-time-code" textContentType="oneTimeCode" caretHidden accessibilityLabel={t('code.label')}
            onFocus={() => setFocused(true)} onBlur={() => setFocused(false)} style={{ position: 'absolute', top: 0, bottom: 0, start: 0, end: 0, opacity: 0.02, fontSize: 24, color: 'transparent' }}
          />
        </Ltr>
      </Animated.View>
      {error ? <Txt accessibilityRole="alert" accessibilityLiveRegion="polite" size={15.5} weight="semibold" color="negative" style={{ marginTop: 8 }}>{error}</Txt> : null}
    </View>
  );
}

function Box({ at, digit, good, bad, active }: { at: number; digit: string; good: boolean; bad: boolean; active: boolean }) {
  const { c } = useTheme();
  const pop = useSharedValue(0);
  const hop = useSharedValue(0);
  useEffect(() => { pop.set(digit ? withTiming(1, { duration: 260, easing: ease }) : 0); }, [digit, pop]);
  useEffect(() => { if (good) hop.set(withDelay(at * 55, withSequence(withTiming(-9, { duration: 150 }), withTiming(0, { duration: 150 })))); }, [at, good, hop]);
  const box = useAnimatedStyle(() => ({ transform: [{ translateY: hop.value }, { skewX: LEAN }] }));
  const text = useAnimatedStyle(() => ({ opacity: pop.value, transform: [{ skewX: UPRIGHT }, { translateY: 20 * (1 - pop.value) }, { scale: 0.5 + 0.5 * pop.value }] }));
  return (
    <Animated.View style={[{ flex: 1, height: 72, borderRadius: 14, alignItems: 'center', justifyContent: 'center', backgroundColor: good ? c.accent : bad ? c.errorField : c.field }, box]}>
      <Animated.View style={text}><Txt size={32} weight="display" align="center" color={good ? 'onAccent' : 'text'} maxFontSizeMultiplier={1}>{digit}</Txt></Animated.View>
      {active ? <View style={{ position: 'absolute', bottom: 11, width: '36%', height: 3, borderRadius: 3, backgroundColor: c.text }} /> : null}
    </Animated.View>
  );
}
