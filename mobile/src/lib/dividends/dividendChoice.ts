import { create } from 'zustand';
import { kv } from '@/lib/storage/kv';

const KEY = 'notifyDividends';

interface DividendChoice {
  on: boolean;
  set(on: boolean): void;
}

/** Whether to tell about dividends of saved stocks. Kept on this phone only: the server has no place for it yet. */
export const useDividendChoice = create<DividendChoice>((set) => ({
  on: kv.get(KEY) !== 'false',
  set: (on) => { set({ on }); kv.set(KEY, String(on)); },
}));
