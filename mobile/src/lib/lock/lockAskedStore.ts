import { create } from 'zustand';
import { userKv } from '@/lib/session/userKv';

const KEY = 'lockAsked';
const saved = () => ({ asked: userKv.get(KEY) === '1' });

/** Whether this person was already offered a PIN on this phone. */
export const useLockAsked = create<{ asked: boolean; done(): void }>((set) => ({
  ...saved(),
  done: () => { userKv.set(KEY, '1'); set({ asked: true }); },
}));

userKv.keep(KEY, () => useLockAsked.setState(saved()));
