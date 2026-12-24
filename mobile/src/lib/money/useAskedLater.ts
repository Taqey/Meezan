import { create } from 'zustand';
import { userKv } from '@/lib/session/userKv';

const KEY = 'askedLater';

interface Answers {
  /** The setup invitation was put off. */
  setup: boolean;
  /** The essentials question on the emergency page was put off. */
  essentials: boolean;
}

const saved = (): Answers => {
  try {
    const { setup, essentials } = JSON.parse(userKv.get(KEY) ?? '{}') as Partial<Answers>;
    return { setup: setup === true, essentials: essentials === true };
  } catch {
    return { setup: false, essentials: false };
  }
};

export const useAskedLater = create<Answers & { putOff(change: Partial<Answers>): void }>((set, get) => ({
  ...saved(),
  putOff: (change) => { set(change); userKv.set(KEY, JSON.stringify({ setup: get().setup, essentials: get().essentials })); },
}));

userKv.keep(KEY, () => useAskedLater.setState(saved()));
