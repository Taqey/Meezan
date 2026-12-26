import { create } from 'zustand';
import { userKv } from '@/lib/session/userKv';

const KEY = 'simplifier';

interface SimplifierState {
  amount: number;
  cap: number;
  customAmount: boolean;
  set(change: Partial<{ amount: number; cap: number; customAmount: boolean }>): void;
}

const saved = (): { amount: number; cap: number; customAmount: boolean } => {
  try {
    return { amount: 0, cap: 100, customAmount: false, ...(JSON.parse(userKv.get(KEY) ?? '{}') as Partial<{ amount: number; cap: number; customAmount: boolean }>) };
  } catch {
    return { amount: 0, cap: 100, customAmount: false };
  }
};

/** The amount and optional cap stay on the phone between visits (default cap is 100%, no forced limit). */
export const useSimplifier = create<SimplifierState>((set, get) => ({
  ...saved(),
  set: (change) => { set(change); const { amount, cap, customAmount } = get(); userKv.set(KEY, JSON.stringify({ amount, cap, customAmount })); },
}));

userKv.keep(KEY, () => useSimplifier.setState(saved()));
