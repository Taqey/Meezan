import { kv } from '@/lib/storage/kv';
import { useSession } from './sessionStore';
import { userIdOf } from './userIdOf';

const STAMP_KEY = 'app:cacheStamp';
const names = new Set<string>();
const reloads = new Set<() => void>();
const cacheNames = new Set<string>();
const cacheReloads = new Set<() => void>();
const me = () => userIdOf(useSession.getState().session);

const clearCachesFor = (user: string | null) => {
  if (user) cacheNames.forEach((key) => kv.remove(`${key}:${user}`));
  cacheReloads.forEach((reload) => reload());
};

/** Choices and numbers kept on the phone for the signed-in person only. */
export const userKv = {
  get: (key: string): string | null => { const user = me(); return user ? kv.get(`${key}:${user}`) : null; },
  set: (key: string, value: string): void => { const user = me(); if (user) kv.set(`${key}:${user}`, value); },
  /** Names a value and says how to read it again when someone else signs in. Mark `cache: true` for derived UI state that should reset on app/OTA updates. */
  keep: (key: string, reload: () => void, options?: { cache?: boolean }): void => {
    names.add(key);
    reloads.add(reload);
    if (options?.cache) {
      cacheNames.add(key);
      cacheReloads.add(reload);
    }
  },
  /** Clears only derived/cache keys for the current user, preserving preferences, onboarding flags, auth, and offline outbox. */
  clearCaches: (): void => clearCachesFor(me()),
  /** Clears derived/cache keys whenever the running APK or EAS OTA update stamp changes. */
  syncCacheStamp: (stamp: string): boolean => {
    if (!stamp) return false;
    kv.set(STAMP_KEY, stamp);
    const user = me();
    const key = user ? `${STAMP_KEY}:${user}` : STAMP_KEY;
    if (user && kv.get(key) === stamp) return false;
    if (!user) return false;
    clearCachesFor(user);
    kv.set(key, stamp);
    return true;
  },
  /** Removes everything this person kept here. */
  forget: (): void => {
    const user = me();
    if (user) {
      names.forEach((key) => kv.remove(`${key}:${user}`));
      kv.remove(`${STAMP_KEY}:${user}`);
    }
    reloads.forEach((reload) => reload());
  },
};

useSession.subscribe((now, before) => {
  const nextUser = userIdOf(now.session);
  if (nextUser !== userIdOf(before.session)) {
    const globalStamp = kv.get(STAMP_KEY);
    if (nextUser && globalStamp && kv.get(`${STAMP_KEY}:${nextUser}`) !== globalStamp) {
      clearCachesFor(nextUser);
      kv.set(`${STAMP_KEY}:${nextUser}`, globalStamp);
    }
    reloads.forEach((reload) => reload());
  }
});
