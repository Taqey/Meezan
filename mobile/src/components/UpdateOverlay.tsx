import * as Updates from 'expo-updates';
import { useEffect, useRef } from 'react';
import { Platform, StyleSheet, View } from 'react-native';
import Animated, { useAnimatedStyle, useReducedMotion, useSharedValue, withTiming } from 'react-native-reanimated';
import { userKv } from '@/lib/session/userKv';
import { useUpdatePhase } from '@/lib/updates/updatePhaseStore';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Spinner } from './ui/Spinner';
import { Txt } from './ui/Txt';

const CHECK_TIMEOUT_MS = 6000;

const currentBuildStamp = (): string => {
  const id = typeof Updates.updateId === 'string' && Updates.updateId ? Updates.updateId : '';
  const created = Updates.createdAt instanceof Date ? Updates.createdAt.toISOString() : '';
  const runtime = typeof Updates.runtimeVersion === 'string' ? Updates.runtimeVersion : '';
  return id || [runtime, created].filter(Boolean).join(':') || 'embedded';
};

const checkWithTimeout = (): Promise<{ isAvailable: boolean }> =>
  new Promise((resolve) => {
    const timer = setTimeout(() => resolve({ isAvailable: false }), CHECK_TIMEOUT_MS);
    Updates.checkForUpdateAsync()
      .then((res) => { clearTimeout(timer); resolve(res); })
      .catch(() => { clearTimeout(timer); resolve({ isAvailable: false }); });
  });

/** Checks for EAS OTA updates before the lock screen opens, clears stale UI caches on version change, shows progress with our spinner, and auto-restarts once ready. */
export function UpdateOverlay() {
  const { c } = useTheme();
  const { t } = useLocale();
  const still = useReducedMotion();
  const phase = useUpdatePhase((s) => s.phase);
  const setPhase = useUpdatePhase((s) => s.setPhase);
  const progress = useSharedValue(0);
  const progressRef = useRef(progress);
  const stillRef = useRef(still);

  useEffect(() => {
    progressRef.current = progress;
    stillRef.current = still;
  }, [progress, still]);

  useEffect(() => {
    if (__DEV__ || Platform.OS === 'web') {
      setPhase('idle');
      return;
    }
    setPhase('checking');
    userKv.syncCacheStamp(currentBuildStamp());
    let alive = true;
    const run = async () => {
      try {
        const check = await checkWithTimeout();
        if (!alive) return;
        if (!check.isAvailable) {
          setPhase('idle');
          return;
        }
        setPhase('downloading');
        progressRef.current.set(stillRef.current ? 0.7 : withTiming(0.75, { duration: 1600 }));
        const fetched = await Updates.fetchUpdateAsync();
        if (!alive) return;
        if (!fetched.isNew) {
          setPhase('idle');
          return;
        }
        userKv.clearCaches();
        setPhase('restarting');
        progressRef.current.set(stillRef.current ? 1 : withTiming(1, { duration: 350 }));
        await new Promise((resolve) => setTimeout(resolve, 650));
        if (alive) await Updates.reloadAsync();
      } catch {
        if (alive) setPhase('idle');
      }
    };
    void run();
    return () => { alive = false; };
  }, [setPhase]);

  const fill = useAnimatedStyle(() => ({ width: `${Math.round(progress.value * 100)}%` }));

  if (phase === 'idle' || phase === 'checking') return null;

  return (
    <View testID="update-overlay" accessibilityLiveRegion="polite" style={[StyleSheet.absoluteFill, { backgroundColor: c.scrim, alignItems: 'center', justifyContent: 'center', padding: 24, zIndex: 999 }]}>
      <View style={{ width: '100%', maxWidth: 340, backgroundColor: c.surface, borderRadius: 24, padding: 24, alignItems: 'center', gap: 14 }}>
        <Spinner color="accent" size={34} />
        <Txt size={17} weight="semibold" align="center">{t(phase === 'restarting' ? 'update.restarting' : 'update.downloading')}</Txt>
        <View style={{ width: '100%', height: 6, borderRadius: 99, backgroundColor: c.field, overflow: 'hidden' }}>
          <Animated.View style={[{ height: '100%', borderRadius: 99, backgroundColor: c.accent }, fill]} />
        </View>
      </View>
    </View>
  );
}
