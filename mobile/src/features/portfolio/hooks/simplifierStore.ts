import { create } from 'zustand';
import { userKv } from '@/lib/session/userKv';

const KEY = 'simplifier';
const SCHEMA_VERSION = 2;

interface SimplifierSaved {
  v?: number;
  amount: number;
  cap: number;
  customAmount: boolean;
}

interface SimplifierState {
  amount: number;
  cap: number;
  customAmount: boolean;
  set(change: Partial<{ amount: number; cap: number; customAmount: boolean }>): void;
}

const defaults = (): { amount: number; cap: number; customAmount: boolean } => ({
  amount: 0,
  cap: 100,
  customAmount: false,
});

const saved = (): { amount: number; cap: number; customAmount: boolean } => {
  try {
    const parsed = JSON.parse(userKv.get(KEY) ?? '{}') as Partial<SimplifierSaved>;
    if (parsed.v !== SCHEMA_VERSION) return defaults();
    return { ...defaults(), amount: Number(parsed.amount) || 0, cap: Number(parsed.cap) || 100, customAmount: Boolean(parsed.customAmount) };
  } catch {
    return defaults();
  }
};

/** The amount and optional cap stay on the phone between visits (default cap is 100%, no forced limit). */
export const useSimplifier = create<SimplifierState>((set, get) => ({
  ...saved(),
  set: (change) => {
    set(change);
    const { amount, cap, customAmount } = get();
    userKv.set(KEY, JSON.stringify({ v: SCHEMA_VERSION, amount, cap, customAmount }));
  },
}));

userKv.keep(KEY, () => useSimplifier.setState(saved()), { cache: true });
