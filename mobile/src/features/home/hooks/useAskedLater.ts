import { create } from 'zustand';
import { userKv } from '@/lib/session/userKv';

const KEY = 'askedLater';

interface Answers {
  /** The setup invitation was put off. */
  setup: boolean;
  /** The month start for which "did the salary come?" was answered "not yet". */
  payday: string;
}

const saved = (): Answers => {
  try {
    return { setup: false, payday: '', ...(JSON.parse(userKv.get(KEY) ?? '{}') as Partial<Answers>) };
  } catch {
    return { setup: false, payday: '' };
  }
};

export const useAskedLater = create<Answers & { putOff(change: Partial<Answers>): void }>((set, get) => ({
  ...saved(),
  putOff: (change) => { set(change); const { setup, payday } = get(); userKv.set(KEY, JSON.stringify({ setup, payday })); },
}));

userKv.keep(KEY, () => useAskedLater.setState(saved()));
