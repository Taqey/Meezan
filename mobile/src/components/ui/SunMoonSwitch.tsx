import { useEffect } from 'react';
import Animated, { interpolateColor, useAnimatedStyle, useReducedMotion, useSharedValue, withTiming } from 'react-native-reanimated';
import Svg, { Path } from 'react-native-svg';
import { ease } from '@/lib/motion/easing';

const SKY = { day: '#BFE1FB', night: '#26305A', sun: '#F7A416', moon: '#F3EFD8', cloud: '#FFFFFF' };
const RAYS = Array.from({ length: 8 }, (_, i) => { const a = (i * Math.PI) / 4; return `M${20 + 12 * Math.sin(a)} ${20 - 12 * Math.cos(a)}L${20 + 16.5 * Math.sin(a)} ${20 - 16.5 * Math.cos(a)}`; }).join('');
const layer = { position: 'absolute', start: 0, top: 0 } as const;

/** The sun travels across the sky and becomes a moon. It all moves on the UI thread, so it stays smooth while the pages change colour. */
export function SunMoonSwitch({ dark }: { dark: boolean }) {
  const still = useReducedMotion();
  const night = useSharedValue(dark ? 1 : 0);
  useEffect(() => { night.set(still ? (dark ? 1 : 0) : withTiming(dark ? 1 : 0, { duration: 420, easing: ease })); }, [dark, night, still]);
  const sky = useAnimatedStyle(() => ({ backgroundColor: interpolateColor(night.value, [0, 1], [SKY.day, SKY.night]) }));
  const stars = useAnimatedStyle(() => ({ opacity: Math.max(0, night.value * 2 - 1) }));
  const cloud = useAnimatedStyle(() => ({ opacity: 1 - night.value, transform: [{ translateX: 30 * night.value }] }));
  const travel = useAnimatedStyle(() => ({ transform: [{ translateX: 44 * night.value }] }));
  const rays = useAnimatedStyle(() => ({ opacity: Math.max(0, 1 - night.value * 1.6), transform: [{ rotate: `${120 * night.value}deg` }, { scale: 1 - 0.35 * night.value }] }));
  const disc = useAnimatedStyle(() => ({ backgroundColor: interpolateColor(night.value, [0, 1], [SKY.sun, SKY.moon]), transform: [{ scale: 1 + 0.45 * night.value }] }));
  // The bite wears the colour of the sky.
  const bite = useAnimatedStyle(() => ({ backgroundColor: interpolateColor(night.value, [0, 1], [SKY.day, SKY.night]), transform: [{ translateX: 24 - 19 * night.value }, { translateY: -20 + 16.5 * night.value }] }));
  return (
    <Animated.View aria-hidden {...{ dir: 'ltr' }} style={[{ width: 92, height: 48, borderRadius: 48, overflow: 'hidden', direction: 'ltr' }, sky]}>
      <Animated.View style={[layer, stars]}><Svg width={48} height={48}><Path fill={SKY.moon} d="M22 10l1.2 2.8L26 14l-2.8 1.2L22 18l-1.2-2.8L18 14l2.8-1.2zM34 26l.9 2.1 2.1.9-2.1.9-.9 2.1-.9-2.1-2.1-.9 2.1-.9zM16 30l.8 1.7 1.7.8-1.7.8-.8 1.7-.8-1.7-1.7-.8 1.7-.8z" /></Svg></Animated.View>
      <Animated.View style={[layer, cloud]}><Svg width={92} height={48}><Path fill={SKY.cloud} d="M52 36a5 5 0 0 1 1-9.9 7 7 0 0 1 13.3 1.3A4.5 4.5 0 0 1 66 36z" /></Svg></Animated.View>
      <Animated.View style={[{ position: 'absolute', start: 4, top: 4, width: 40, height: 40 }, travel]}>
        <Animated.View style={[layer, rays]}><Svg width={40} height={40}><Path d={RAYS} stroke={SKY.sun} strokeWidth={3} strokeLinecap="round" /></Svg></Animated.View>
        <Animated.View style={[{ position: 'absolute', start: 11.5, top: 11.5, width: 17, height: 17, borderRadius: 9 }, disc]} />
        <Animated.View style={[{ position: 'absolute', start: 9.5, top: 9.5, width: 21, height: 21, borderRadius: 11 }, bite]} />
      </Animated.View>
    </Animated.View>
  );
}
