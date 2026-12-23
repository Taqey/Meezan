import { useEffect } from 'react';
import { View } from 'react-native';
import Animated, { useAnimatedStyle, useSharedValue, withTiming } from 'react-native-reanimated';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { ease } from '@/lib/motion/easing';
import { useToast } from '@/lib/toast/toastStore';
import type { ToastMessage } from '@/lib/toast/toastStore';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Tap } from './Tap';
import { Txt } from './Txt';

/** One message at a time, above the dock when there is one. */
export function ToastHost({ overDock }: { overDock: boolean }) {
  const message = useToast((s) => s.message);
  return message ? <Bubble key={message.id} message={message} overDock={overDock} /> : null;
}

function Bubble({ message, overDock }: { message: ToastMessage; overDock: boolean }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const edge = useSafeAreaInsets();
  const hide = useToast((s) => s.hide);
  const show = useSharedValue(0);
  useEffect(() => {
    show.value = withTiming(1, { duration: 380, easing: ease });
    const life = message.long ? 8000 : message.undo ? 4500 : 1800;
    const leave = setTimeout(() => { show.value = withTiming(0, { duration: 220 }); }, life);
    const end = setTimeout(() => hide(message.id), life + 240);
    return () => { clearTimeout(leave); clearTimeout(end); };
  }, [hide, message, show]);
  const style = useAnimatedStyle(() => ({ opacity: show.value, transform: [{ translateY: 24 * (1 - show.value) }, { scale: 0.94 + 0.06 * show.value }] }));
  return (
    <Animated.View accessibilityRole="alert" accessibilityLiveRegion="polite" testID="toast" pointerEvents="box-none" style={[{ position: 'absolute', start: 14, end: 14, bottom: edge.bottom + (overDock ? 92 : 22), minHeight: 54, borderRadius: 18, backgroundColor: c.primary, paddingHorizontal: 18, paddingVertical: 8, flexDirection: 'row', alignItems: 'center', gap: 12, boxShadow: `0 18px 34px -18px ${c.shadow}` }, style]}>
      <View style={{ flex: 1 }}><Txt weight="semibold" color="onPrimary">{message.text}</Txt></View>
      {message.undo ? <Tap ripple={false} label={t('common.undo')} testID="undo" onPress={() => { hide(message.id); message.undo?.(); }} style={{ minHeight: 44, justifyContent: 'center' }}><Txt weight="semibold" color="onPrimary" underline>{t('common.undo')}</Txt></Tap> : null}
    </Animated.View>
  );
}
