import { router } from 'expo-router';
import { hasBiometrics } from '@/lib/lock/hasBiometrics';

/** Turning the lock on asks for a new PIN, turning it off asks for the current one. */
export function useLockSwitch(): (on: boolean) => void {
  return (on) => {
    if (!on) { router.push('/pin?intent=off'); return; }
    void hasBiometrics().then((ready) => router.push({ pathname: '/pin', params: { intent: 'on', biometrics: ready ? '1' : '0' } }));
  };
}
