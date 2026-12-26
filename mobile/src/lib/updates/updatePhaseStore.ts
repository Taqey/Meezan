import { Platform } from 'react-native';
import { create } from 'zustand';

export type UpdatePhase = 'checking' | 'downloading' | 'restarting' | 'idle';

interface UpdatePhaseState {
  phase: UpdatePhase;
  setPhase(phase: UpdatePhase): void;
}

const initialPhase = (): UpdatePhase => (__DEV__ || Platform.OS === 'web' ? 'idle' : 'checking');

/** Coordinates native splash hiding and biometric/PIN lock so OTA checks finish first. */
export const useUpdatePhase = create<UpdatePhaseState>((set) => ({
  phase: initialPhase(),
  setPhase: (phase) => set({ phase }),
}));
