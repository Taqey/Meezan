import { kv } from '@/lib/storage/kv';
import { useSession } from './sessionStore';
import { userIdOf } from './userIdOf';

const names = new Set<string>();
const reloads = new Set<() => void>();
const me = () => userIdOf(useSession.getState().session);

/** Choices and numbers kept on the phone for the signed-in person only. */
export const userKv = {
  get: (key: string): string | null => { const user = me(); return user ? kv.get(`${key}:${user}`) : null; },
  set: (key: string, value: string): void => { const user = me(); if (user) kv.set(`${key}:${user}`, value); },
  /** Names a value and says how to read it again when someone else signs in. */
  keep: (key: string, reload: () => void): void => { names.add(key); reloads.add(reload); },
  /** Removes everything this person kept here. */
  forget: (): void => {
    const user = me();
    if (user) names.forEach((key) => kv.remove(`${key}:${user}`));
    reloads.forEach((reload) => reload());
  },
};

useSession.subscribe((now, before) => {
  if (userIdOf(now.session) !== userIdOf(before.session)) reloads.forEach((reload) => reload());
});
