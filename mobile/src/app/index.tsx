import { useRouter } from 'expo-router';
import { useCallback, useEffect, useState } from 'react';
import { SplashScreen } from '@/features/onboarding/screens/SplashScreen';
import { useSession } from '@/lib/session/sessionStore';
import { useUpdatePhase } from '@/lib/updates/updatePhaseStore';

export default function Index() {
  const router = useRouter();
  const status = useSession((s) => s.status);
  const updatePhase = useUpdatePhase((s) => s.phase);
  const [shown, setShown] = useState(false);
  const done = useCallback(() => setShown(true), []);
  useEffect(() => {
    if (shown && status !== 'loading' && updatePhase === 'idle') {
      router.replace(status === 'in' ? '/home' : '/intro');
    }
  }, [router, shown, status, updatePhase]);
  return <SplashScreen onDone={done} />;
}
