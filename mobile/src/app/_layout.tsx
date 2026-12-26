import { Alexandria_600SemiBold } from '@expo-google-fonts/alexandria/600SemiBold';
import { IBMPlexSansArabic_400Regular } from '@expo-google-fonts/ibm-plex-sans-arabic/400Regular';
import { IBMPlexSansArabic_500Medium } from '@expo-google-fonts/ibm-plex-sans-arabic/500Medium';
import { IBMPlexSansArabic_600SemiBold } from '@expo-google-fonts/ibm-plex-sans-arabic/600SemiBold';
import { useFonts } from 'expo-font';
import { Stack } from 'expo-router';
import * as SplashScreen from 'expo-splash-screen';
import { useEffect } from 'react';
import { I18nManager, Platform } from 'react-native';
import { AppShell } from '@/components/AppShell';
import { UnlockScreen } from '@/features/auth/screens/UnlockScreen';
import { useSession } from '@/lib/session/sessionStore';
import { useUpdatePhase } from '@/lib/updates/updatePhaseStore';
import { AppProviders } from '@/providers/AppProviders';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

export { CrashScreen as ErrorBoundary } from '@/components/CrashScreen';

void SplashScreen.preventAutoHideAsync();
// The root view decides the direction, so the phone's own one must not mirror things twice.
if (Platform.OS !== 'web') {
  I18nManager.allowRTL(false);
  I18nManager.swapLeftAndRightInRTL(false);
}

export default function RootLayout() {
  const [ready, failed] = useFonts({ Alexandria_600SemiBold, IBMPlexSansArabic_400Regular, IBMPlexSansArabic_500Medium, IBMPlexSansArabic_600SemiBold });
  const load = useSession((s) => s.load);
  const updatePhase = useUpdatePhase((s) => s.phase);
  useEffect(() => { void load(); }, [load]);
  useEffect(() => { if ((ready || failed) && updatePhase !== 'checking') void SplashScreen.hideAsync(); }, [failed, ready, updatePhase]);
  if (!ready && !failed) return null;
  return <AppProviders><AppShell lockScreen={<UnlockScreen />}><Pages /></AppShell></AppProviders>;
}

function Pages() {
  const { c } = useTheme();
  const { rtl } = useLocale();
  const side = rtl ? 'slide_from_left' : 'slide_from_right';
  return (
    <Stack screenOptions={{ headerShown: false, contentStyle: { backgroundColor: c.bg }, animation: side }}>
      <Stack.Screen name="index" options={{ animation: 'none' }} />
      <Stack.Screen name="(app)" options={{ animation: 'fade' }} />
    </Stack>
  );
}
