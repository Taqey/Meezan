import { create } from 'zustand';

interface AuthFlow {
  /** Which code screen is open and for whom. */
  email: string;
  challengeToken: string;
  resetToken: string;
  set(change: Partial<Omit<AuthFlow, 'set'>>): void;
}

/** Short-lived values between the steps of signing in. Never written to storage. */
export const useAuthFlow = create<AuthFlow>((set) => ({ email: '', challengeToken: '', resetToken: '', set: (change) => set(change) }));
