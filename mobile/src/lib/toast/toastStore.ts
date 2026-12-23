import { create } from 'zustand';

export interface ToastMessage {
  id: number;
  text: string;
  undo?: () => void;
  /** Warnings stay longer. */
  long?: boolean;
}

interface ToastState {
  message: ToastMessage | null;
  show(text: string, options?: { undo?: () => void; long?: boolean }): void;
  hide(id: number): void;
}

let next = 0;

export const useToast = create<ToastState>((set) => ({
  message: null,
  show: (text, options) => set({ message: { id: ++next, text, ...options } }),
  hide: (id) => set((s) => (s.message?.id === id ? { message: null } : s)),
}));
