import { create } from 'zustand';

interface ReturnPath {
  path: string | null;
  remember(path: string): void;
  /** Gives the page once, so a later sign-in does not go there again. */
  take(): string | null;
}

/** The page someone asked for before they had to sign in. */
export const useReturnPath = create<ReturnPath>((set, get) => ({
  path: null,
  remember: (path) => set({ path: path.startsWith('/') && !path.startsWith('//') ? path : null }),
  take: () => { const { path } = get(); set({ path: null }); return path; },
}));
