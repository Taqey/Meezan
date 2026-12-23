import { useRouter } from 'expo-router';
import { useCallback, useEffect, useState } from 'react';
import { SplashScreen } from '@/features/onboarding/screens/SplashScreen';
import { useSession } from '@/lib/session/sessionStore';

export default function Index() {
  const router = useRouter();
  const status = useSession((s) => s.status);
  const [shown, setShown] = useState(false);
  const done = useCallback(() => setShown(true), []);
  useEffect(() => { if (shown && status !== 'loading') router.replace(status === 'in' ? '/home' : '/intro'); }, [router, shown, status]);
  return <SplashScreen onDone={done} />;
}
