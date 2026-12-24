import { create } from 'zustand';
import { kv } from '@/lib/storage/kv';

const KEY = 'simplifier';

interface SimplifierState {
  amount: number;
  cap: number;
  set(change: Partial<{ amount: number; cap: number }>): void;
}

const saved = (): { amount: number; cap: number } => {
  try {
    return { amount: 0, cap: 40, ...(JSON.parse(kv.get(KEY) ?? '{}') as Partial<{ amount: number; cap: number }>) };
  } catch {
    return { amount: 0, cap: 40 };
  }
};

/** The amount and the cap stay on the phone between visits. */
export const useSimplifier = create<SimplifierState>((set, get) => ({
  ...saved(),
  set: (change) => { set(change); const { amount, cap } = get(); kv.set(KEY, JSON.stringify({ amount, cap })); },
}));
