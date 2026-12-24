import * as LocalAuthentication from 'expo-local-authentication';
import { create } from 'zustand';
import { useSession } from '@/lib/session/sessionStore';
import { userIdOf } from '@/lib/session/userIdOf';
import { kv } from '@/lib/storage/kv';
import { secureStorage } from '@/lib/storage/secureStorage';

const PIN = 'meezan.pin';
const FLAGS = 'lock';
export const LOCK_TRIES = 5;

interface Flags {
  enabled: boolean;
  biometrics: boolean;
  /** Whose PIN it is. */
  owner?: string;
}

interface LockState extends Flags {
  locked: boolean;
  triesLeft: number;
  turnOn(pin: string, biometrics: boolean): Promise<void>;
  /** Opening with the fingerprint, on top of the PIN. */
  useFinger(on: boolean): void;
  turnOff(): Promise<void>;
  lock(): void;
  /** True when the PIN is right. Wrong ones are counted. */
  tryPin(pin: string): Promise<boolean>;
  /** Checks the PIN without opening anything. */
  isPin(pin: string): Promise<boolean>;
  tryBiometrics(prompt: string, cancel: string): Promise<boolean>;
}

const readFlags = (): Flags => {
  try {
    return { enabled: false, biometrics: false, ...(JSON.parse(kv.get(FLAGS) ?? '{}') as Partial<Flags>) };
  } catch {
    return { enabled: false, biometrics: false };
  }
};

/** The app lock never leaves the phone: the PIN is in encrypted storage and the fingerprint is checked by the system. */
export const useLock = create<LockState>((set, get) => {
  const flags = readFlags();
  const keep = (next: Flags) => { kv.set(FLAGS, JSON.stringify(next)); set(next); };
  const isPin = async (pin: string) => (await secureStorage.get(PIN)) === pin;
  return {
    ...flags,
    locked: flags.enabled,
    triesLeft: LOCK_TRIES,
    turnOn: async (pin, biometrics) => { await secureStorage.set(PIN, pin); keep({ enabled: true, biometrics, owner: userIdOf(useSession.getState().session) ?? undefined }); set({ locked: false, triesLeft: LOCK_TRIES }); },
    useFinger: (on) => { const { enabled, owner } = get(); if (enabled) keep({ enabled, owner, biometrics: on }); },
    turnOff: async () => { await secureStorage.remove(PIN); keep({ enabled: false, biometrics: false, owner: undefined }); set({ locked: false, triesLeft: LOCK_TRIES }); },
    lock: () => { if (get().enabled) set({ locked: true }); },
    isPin,
    tryPin: async (pin) => {
      const right = await isPin(pin);
      set(right ? { locked: false, triesLeft: LOCK_TRIES } : { triesLeft: get().triesLeft - 1 });
      return right;
    },
    tryBiometrics: async (promptMessage, cancelLabel) => {
      const result = await LocalAuthentication.authenticateAsync({ promptMessage, cancelLabel, disableDeviceFallback: true });
      if (result.success) set({ locked: false, triesLeft: LOCK_TRIES });
      return result.success;
    },
  };
});

/** Someone else signing in on this phone is never asked for the first person's PIN. */
useSession.subscribe(({ session }) => {
  const user = userIdOf(session);
  const { owner, turnOff } = useLock.getState();
  if (user && owner && user !== owner) void turnOff();
});
