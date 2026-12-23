import type { Gender } from '@meezan/core/contracts/account/Gender';
import type { IncomeKind } from '@meezan/core/contracts/account/IncomeKind';
import { create } from 'zustand';
import { kv } from '@/lib/storage/kv';

const KEY = 'draftProfile';

export interface DraftProfile {
  firstName: string;
  lastName: string;
  age?: number;
  gender?: Gender;
  incomeKinds: IncomeKind[];
  dependants?: number;
  hasSecondIncome: boolean | null;
  email: string;
}

const EMPTY: DraftProfile = { firstName: '', lastName: '', age: undefined, gender: undefined, incomeKinds: [], dependants: undefined, hasSecondIncome: null, email: '' };

const read = (): DraftProfile => {
  try {
    return { ...EMPTY, ...(JSON.parse(kv.get(KEY) ?? '{}') as Partial<DraftProfile>) };
  } catch {
    return EMPTY;
  }
};

interface DraftState extends DraftProfile {
  update(change: Partial<DraftProfile>): void;
  clear(): void;
}

/** Answers given before there is an account. They stay on the phone until registration. */
export const useDraftProfile = create<DraftState>((set, get) => ({
  ...read(),
  update: (change) => {
    set(change);
    const { update: _, clear: __, ...values } = get();
    kv.set(KEY, JSON.stringify(values));
  },
  clear: () => { kv.remove(KEY); set(EMPTY); },
}));
