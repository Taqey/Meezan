import { router } from 'expo-router';
import { useEffect, useState } from 'react';
import { StyleSheet, useWindowDimensions, View } from 'react-native';
import Animated, { FadeIn, useAnimatedStyle, useReducedMotion, useSharedValue, withTiming } from 'react-native-reanimated';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { ease } from '@/lib/motion/easing';
import { useBackButton } from '@/lib/motion/useBackButton';
import { tourSpots, useTour } from '@/lib/tour/tourStore';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Btn } from '../ui/Btn';
import { Dots } from '../ui/Dots';
import { LinkBtn } from '../ui/LinkBtn';
import { Ltr } from '../ui/Ltr';
import { Txt } from '../ui/Txt';
import { TOUR } from './TOUR';

interface Box { x: number; y: number; width: number; height: number }

const AROUND = 8;
/** Room kept for the words. */
const CARD = 290;
/** A place is looked for this many times, this far apart, while its page opens. */
const LOOKS = 10;
const PAUSE = 150;

/** The guided tour lies over the real app: it opens each section and lights up one thing in it. */
export function TourHost() {
  const step = useTour((s) => s.step);
  return step === null || !TOUR[step] ? null : <Tour step={step} />;
}

function Tour({ step }: { step: number }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const { go, end } = useTour();
  const still = useReducedMotion();
  const edge = useSafeAreaInsets();
  const { width, height } = useWindowDimensions();
  const [found, setFound] = useState<{ step: number; box: Box } | null>(null);
  const last = TOUR.length - 1;
  useBackButton(end);

  useEffect(() => {
    const { spot, tab } = TOUR[step]!;
    router.navigate(tab);
    let looks = 0;
    let before = -1;
    const timer = setInterval(() => {
      looks++;
      const view = tourSpots.get(spot);
      if (view) {
        view.measureInWindow((x, y, w, h) => {
          // Taken once it has stopped moving.
          if (w > 0 && h > 0 && y === before) { clearInterval(timer); setFound({ step, box: { x, y, width: w, height: h } }); }
          before = y;
        });
      }
      if (looks < LOOKS) return;
      clearInterval(timer);
      if (!view) { if (step < last) go(step + 1); else end(); }
    }, PAUSE);
    return () => clearInterval(timer);
  }, [end, go, last, step]);

  // A tall block is lit only in its upper part, so the words always have room.
  const box = found?.box;
  const top = box ? Math.max(0, box.y - AROUND) : height / 2;
  const tall = box ? Math.min(box.height + AROUND * 2, height * 0.42, box.y > height * 0.5 ? height : Math.max(90, height - top - edge.bottom - CARD)) : 0;
  const left = box ? Math.max(6, box.x - AROUND) : width / 2;
  const wide = box ? Math.min(width - 6, box.x + box.width + AROUND) - left : 0;
  const hole = { x: useSharedValue(left), y: useSharedValue(top), w: useSharedValue(wide), h: useSharedValue(tall) };
  useEffect(() => {
    const to = (value: number) => (still ? value : withTiming(value, { duration: 380, easing: ease }));
    hole.x.set(to(left)); hole.y.set(to(top)); hole.w.set(to(wide)); hole.h.set(to(tall));
  }, [hole.h, hole.w, hole.x, hole.y, left, still, tall, top, wide]);
  // One frame with a very thick border: everything outside the hole is dark, and the hole keeps round corners.
  const thick = Math.max(width, height);
  const shade = useAnimatedStyle(() => ({ left: hole.x.value - thick, top: hole.y.value - thick, width: hole.w.value + thick * 2, height: hole.h.value + thick * 2 }));
  const ready = found?.step === step;
  const above = top + tall / 2 > height * 0.5;
  const place = above ? { bottom: height - top + 14 } : { top: top + tall + 14 };
  const { spot } = TOUR[step]!;
  return (
    <View testID="tour" style={StyleSheet.absoluteFill} accessibilityViewIsModal {...{ 'aria-modal': true }}>
      <Ltr pointerEvents="none" style={[StyleSheet.absoluteFill, { overflow: 'hidden' }]}><Animated.View style={[{ position: 'absolute', borderWidth: thick, borderRadius: thick + 22, borderColor: c.tourShade }, shade]} /></Ltr>
      {ready ? (
        <Animated.View key={step} entering={still ? undefined : FadeIn.duration(240)} style={[{ position: 'absolute', start: 18, end: 18, borderRadius: 26, backgroundColor: c.sheet, padding: 20 }, place, above ? null : { maxHeight: height - top - tall - 14 - edge.bottom }]}>
          <Txt accessibilityRole="header" accessibilityLiveRegion="polite" size={21} weight="display">{t(`tour.${spot}`)}</Txt>
          <Txt style={{ marginTop: 4 }}>{t(`tour.${spot}.text`)}</Txt>
          <View style={{ alignItems: 'center', marginTop: 10 }}><Dots at={step + 1} of={TOUR.length} /></View>
          <View style={{ flexDirection: 'row', alignItems: 'center', gap: 10, marginTop: 10 }}>
            <Btn testID="tour-next" small paired title={t(step === last ? 'tour.end' : 'tour.next')} style={{ flex: 1 }} onPress={() => (step === last ? end() : go(step + 1))} />
            {step === last ? null : <LinkBtn testID="tour-skip" title={t('tour.skip')} onPress={end} />}
          </View>
        </Animated.View>
      ) : null}
    </View>
  );
}
