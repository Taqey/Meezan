import { useIsFocused } from 'expo-router';
import { useEffect } from 'react';
import { useLockAsked } from '@/lib/lock/lockAskedStore';
import { useLock } from '@/lib/lock/lockStore';
import { useTour } from './tourStore';

/** Starts by itself once: when home has its first numbers and nothing else is being asked. */
export function useFirstTour(): void {
  const focused = useIsFocused();
  const lockSettled = useLockAsked((s) => s.asked) || useLock.getState().enabled;
  const { step, seen, start } = useTour();
  // Not while it runs: it comes back to home for its last step.
  const due = focused && lockSettled && !seen && step === null;
  useEffect(() => {
    if (!due) return;
    const timer = setTimeout(start, 900);
    return () => clearTimeout(timer);
  }, [due, start]);
}
