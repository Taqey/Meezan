import { router } from 'expo-router';
import { useEffect } from 'react';
import { useLockAsked } from './lockAskedStore';
import { useLock } from './lockStore';

/** Right after an account is ready on this phone, the person is asked once for a PIN. */
export function useOfferLock(inside: boolean): void {
  const asked = useLockAsked((s) => s.asked);
  const enabled = useLock((s) => s.enabled);
  const due = inside && !asked && !enabled;
  useEffect(() => {
    if (!due) return;
    // After the page under it has settled, so that back always leads home.
    const timer = setTimeout(() => router.push('/pin?intent=first'), 350);
    return () => clearTimeout(timer);
  }, [due]);
}
