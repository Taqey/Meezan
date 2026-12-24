import { Redirect, Stack, useGlobalSearchParams, usePathname } from 'expo-router';
import { useEffect, useState } from 'react';
import { StyleSheet, View } from 'react-native';
import { ReminderSync } from '@/features/notifications/components/ReminderSync';
import { CompleteDetailsScreen } from '@/features/profile/screens/CompleteDetailsScreen';
import { useOutboxSync } from '@/lib/offline/useOutboxSync';
import { useReturnPath } from '@/lib/session/returnPathStore';
import { useSession } from '@/lib/session/sessionStore';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

/** Home lies under a page that was opened from a link, so back always leads somewhere. */
export const unstable_settings = { initialRouteName: '(tabs)' };

/** Everything here needs a session. Without one the user signs in and comes back to the page they asked for. */
export default function SignedInLayout() {
  const { c } = useTheme();
  const { rtl } = useLocale();
  const status = useSession((s) => s.status);
  const needsDetails = useSession((s) => s.session?.needsDetails);
  useOutboxSync();
  if (status === 'loading') return null;
  if (status === 'out') return <ToLogin />;
  // A covered page stands still: it takes new colours and numbers when it is seen again, not while it is hidden.
  const stack = (
    <Stack screenOptions={{ headerShown: false, freezeOnBlur: true, contentStyle: { backgroundColor: c.bg }, animation: rtl ? 'slide_from_left' : 'slide_from_right' }}>
      <Stack.Screen name="(tabs)" options={{ animation: 'fade' }} />
      <Stack.Screen name="expense/index" options={{ animation: 'slide_from_bottom' }} />
    </Stack>
  );
  // The questions lie over the page that was asked for, so it is still there afterwards.
  return (
    <View style={{ flex: 1 }}>
      {needsDetails ? null : <ReminderSync />}
      <View style={{ flex: 1 }} aria-hidden={needsDetails} importantForAccessibility={needsDetails ? 'no-hide-descendants' : 'auto'}>{stack}</View>
      {needsDetails ? <View style={StyleSheet.absoluteFill}><CompleteDetailsScreen /></View> : null}
    </View>
  );
}

function ToLogin() {
  const path = usePathname();
  const params = useGlobalSearchParams<Record<string, string>>();
  // Leaving on purpose does not bring anyone back to the page they left from.
  const [ended] = useState(() => useSession.getState().ended);
  const query = Object.entries(params).filter(([key, value]) => typeof value === 'string' && !path.includes(encodeURIComponent(value)) && !key.startsWith('#')).map(([key, value]) => `${key}=${encodeURIComponent(value)}`).join('&');
  useEffect(() => {
    if (ended === 'left' || ended === 'deleted') useSession.setState({ ended: null });
    else useReturnPath.getState().remember(query ? `${path}?${query}` : path);
  }, [ended, path, query]);
  return <Redirect href={ended === 'deleted' ? '/intro' : '/login'} />;
}
