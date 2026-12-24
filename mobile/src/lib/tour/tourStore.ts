import type { ViewInstance } from 'react-native';
import { create } from 'zustand';
import { userKv } from '@/lib/session/userKv';

const KEY = 'tour';
const saved = () => ({ seen: userKv.get(KEY) === '1' });

/** The places the tour points at. Kept outside the state: registering one never redraws anything. */
export const tourSpots = new Map<string, ViewInstance>();

interface TourState {
  /** Null while no tour runs. */
  step: number | null;
  /** This person has seen it on this phone. */
  seen: boolean;
  start(): void;
  go(step: number): void;
  end(): void;
}

export const useTour = create<TourState>((set) => ({
  step: null,
  ...saved(),
  start: () => set({ step: 0 }),
  go: (step) => set({ step }),
  end: () => { userKv.set(KEY, '1'); set({ step: null, seen: true }); },
}));

userKv.keep(KEY, () => useTour.setState({ ...saved(), step: null }));
