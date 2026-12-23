import { useEffect, useState } from 'react';
import type { ReactNode } from 'react';
import { BackHandler, KeyboardAvoidingView, Platform, Pressable, ScrollView, StyleSheet, useWindowDimensions, View } from 'react-native';
import { Gesture, GestureDetector } from 'react-native-gesture-handler';
import Animated, { Easing, useAnimatedStyle, useReducedMotion, useSharedValue, withTiming } from 'react-native-reanimated';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { ease } from '@/lib/motion/easing';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { FadeEdge } from './FadeEdge';
import { LinkBtn } from './LinkBtn';
import { Portal } from './portal/Portal';
import { Txt } from './Txt';

interface BottomSheetProps {
  open: boolean;
  onClose(): void;
  title: string;
  children: ReactNode;
  footer?: ReactNode;
  /** Fixed tall sheet, for content that changes height. */
  tall?: boolean;
  /** Without the close link: the content has its own way out. */
  bare?: boolean;
}

/** Comes up from the bottom; drag the handle, tap outside or press back to close. */
export function BottomSheet(props: BottomSheetProps) {
  const [shown, setShown] = useState(props.open);
  if (props.open && !shown) setShown(true);
  return shown ? <Portal><Sheet {...props} gone={() => setShown(false)} /></Portal> : null;
}

function Sheet({ open, onClose, title, children, footer, tall, bare, gone }: BottomSheetProps & { gone(): void }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const { height } = useWindowDimensions();
  const edge = useSafeAreaInsets();
  const still = useReducedMotion();
  const y = useSharedValue(height);
  useEffect(() => {
    if (open) { y.value = still ? 0 : withTiming(0, { duration: 440, easing: ease }); return; }
    y.value = withTiming(height, { duration: still ? 0 : 280, easing: Easing.bezier(0.4, 0, 0.7, 0.4) });
    const timer = setTimeout(gone, still ? 0 : 290);
    return () => clearTimeout(timer);
  }, [gone, height, open, still, y]);
  useEffect(() => {
    const back = BackHandler.addEventListener('hardwareBackPress', () => { onClose(); return true; });
    return () => back.remove();
  }, [onClose]);
  const drag = Gesture.Pan().runOnJS(true)
    .onUpdate((e) => { y.value = Math.max(0, e.translationY); })
    .onEnd((e) => { if (e.translationY > 110 || e.velocityY > 900) onClose(); else y.value = withTiming(0, { duration: 220, easing: ease }); });
  const panel = useAnimatedStyle(() => ({ transform: [{ translateY: y.value }] }));
  const shade = useAnimatedStyle(() => ({ opacity: 1 - Math.min(1, y.value / (height * 0.7)) }));
  return (
    <KeyboardAvoidingView behavior={Platform.OS === 'ios' ? 'padding' : undefined} style={[StyleSheet.absoluteFill, { justifyContent: 'flex-end' }]} accessibilityViewIsModal {...{ 'aria-modal': true }}>
      <Animated.View style={[StyleSheet.absoluteFill, { backgroundColor: c.scrim }, shade]}><Pressable accessibilityLabel={t('common.close')} onPress={onClose} style={{ flex: 1 }} /></Animated.View>
      <Animated.View testID="sheet" style={[{ backgroundColor: c.sheet, borderTopLeftRadius: 30, borderTopRightRadius: 30, paddingTop: 10, maxHeight: '88%' }, tall && { height: '86%' }, panel]}>
        <GestureDetector gesture={drag}>
          <View style={{ paddingHorizontal: 20 }}>
            <View style={{ width: 44, height: 5, borderRadius: 9, backgroundColor: c.grab, alignSelf: 'center', marginBottom: 6 }} />
            <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', minHeight: 52, gap: 12 }}>
              <Txt accessibilityRole="header" size={24} weight="display" style={{ flex: 1 }}>{title}</Txt>
              {bare ? null : <LinkBtn title={t('common.close')} onPress={onClose} />}
            </View>
          </View>
        </GestureDetector>
        <ScrollView style={{ flexShrink: 1, flexGrow: tall ? 1 : 0 }} contentContainerStyle={{ paddingHorizontal: 20, paddingBottom: footer ? 24 : 24 + edge.bottom }} showsVerticalScrollIndicator={false} keyboardShouldPersistTaps="handled">{children}</ScrollView>
        <View style={{ paddingHorizontal: 20, paddingBottom: footer ? Math.max(edge.bottom, 18) : 0, paddingTop: footer ? 8 : 0, gap: 4 }}>
          <FadeEdge color={c.sheet} height={26} />
          {footer}
        </View>
      </Animated.View>
    </KeyboardAvoidingView>
  );
}
