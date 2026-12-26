import { StatusBar } from 'expo-status-bar';
import { useEffect, useRef } from 'react';
import type { ReactNode } from 'react';
import { AppState, StyleSheet, View } from 'react-native';
import { usePathname } from 'expo-router';
import { useLock } from '@/lib/lock/lockStore';
import { useSession } from '@/lib/session/sessionStore';
import { useUpdatePhase } from '@/lib/updates/updatePhaseStore';
import { useTheme } from '@/providers/useTheme';
import { PortalHost } from './ui/portal/PortalHost';
import { TourHost } from './tour/TourHost';
import { ToastHost } from './ui/ToastHost';
import { UpdateOverlay } from './UpdateOverlay';

const TABS = ['/home', '/assistant', '/expenses', '/decisions', '/markets'];
const AWAY = 60_000;

/** What lies over every screen: sheets, messages and the lock. */
export function AppShell({ children, lockScreen }: { children: ReactNode; lockScreen: ReactNode }) {
  const { c, dark } = useTheme();
  const path = usePathname();
  const locked = useLock((s) => s.locked);
  const inside = useSession((s) => s.status === 'in');
  const updatePhase = useUpdatePhase((s) => s.phase);
  const left = useRef(0);
  useEffect(() => {
    const watch = AppState.addEventListener('change', (state) => {
      if (state === 'background') left.current = Date.now();
      else if (state === 'active' && left.current && Date.now() - left.current > AWAY) useLock.getState().lock();
    });
    return () => watch.remove();
  }, []);
  const cover = locked && inside && path !== '/' && updatePhase === 'idle';
  const lightBar = dark || (path === '/home' && !cover);
  return (
    <View style={{ flex: 1, backgroundColor: c.bg }}>
      <StatusBar style={path === '/' ? 'dark' : lightBar ? 'light' : 'dark'} />
      <View style={{ flex: 1 }} aria-hidden={cover} importantForAccessibility={cover ? 'no-hide-descendants' : 'auto'}>{children}</View>
      <PortalHost />
      {inside && !cover ? <TourHost /> : null}
      {cover ? <View style={StyleSheet.absoluteFill}>{lockScreen}</View> : null}
      <ToastHost overDock={TABS.includes(path)} />
      <UpdateOverlay />
    </View>
  );
}
