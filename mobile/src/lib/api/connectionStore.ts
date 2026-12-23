import { create } from 'zustand';

/** Whether the last request reached the server. */
export const useConnection = create<{ online: boolean; set(online: boolean): void }>((set, get) => ({
  online: true,
  set: (online) => { if (get().online !== online) set({ online }); },
}));
