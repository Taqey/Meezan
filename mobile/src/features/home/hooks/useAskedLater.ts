import { create } from 'zustand';
import { kv } from '@/lib/storage/kv';

const KEY = 'askedLater';

interface Answers {
  /** The setup invitation was put off. */
  setup: boolean;
  /** The month start for which "did the salary come?" was answered "not yet". */
  payday: string;
}

const saved = (): Answers => {
  try {
    return { setup: false, payday: '', ...(JSON.parse(kv.get(KEY) ?? '{}') as Partial<Answers>) };
  } catch {
    return { setup: false, payday: '' };
  }
};

export const useAskedLater = create<Answers & { putOff(change: Partial<Answers>): void }>((set, get) => ({
  ...saved(),
  putOff: (change) => { set(change); const { setup, payday } = get(); kv.set(KEY, JSON.stringify({ setup, payday })); },
}));
