import { router } from 'expo-router';

/** Turning the lock on asks for a new PIN and then offers the fingerprint; turning it off asks for the current PIN. */
export function useLockSwitch(): (on: boolean) => void {
  return (on) => router.push(on ? '/pin?intent=on' : '/pin?intent=off');
}
