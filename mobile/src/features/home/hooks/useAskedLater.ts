import { create } from 'zustand';
import { userKv } from '@/lib/session/userKv';

const KEY = 'askedLater';

interface Answers {
  /** The setup invitation was put off. */
  setup: boolean;
}

const saved = (): Answers => {
  try {
    return { setup: (JSON.parse(userKv.get(KEY) ?? '{}') as Partial<Answers>).setup === true };
  } catch {
    return { setup: false };
  }
};

export const useAskedLater = create<Answers & { putOff(change: Partial<Answers>): void }>((set, get) => ({
  ...saved(),
  putOff: (change) => { set(change); userKv.set(KEY, JSON.stringify({ setup: get().setup })); },
}));

userKv.keep(KEY, () => useAskedLater.setState(saved()));
