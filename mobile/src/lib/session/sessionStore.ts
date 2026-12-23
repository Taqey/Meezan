import type { SessionDto } from '@meezan/core/contracts/account/SessionDto';
import { create } from 'zustand';
import { secureStorage } from '@/lib/storage/secureStorage';

const KEY = 'meezan.session';

interface SessionState {
  status: 'loading' | 'out' | 'in';
  session: SessionDto | null;
  load(): Promise<void>;
  save(session: SessionDto | null): void;
}

/** Tokens live in the phone's encrypted storage; memory holds a copy for requests. */
export const useSession = create<SessionState>((set) => ({
  status: 'loading',
  session: null,
  load: async () => {
    let session: SessionDto | null = null;
    try {
      session = JSON.parse((await secureStorage.get(KEY)) ?? 'null') as SessionDto | null;
    } catch {
      session = null;
    }
    set({ session, status: session ? 'in' : 'out' });
  },
  save: (session) => {
    set({ session, status: session ? 'in' : 'out' });
    void (session ? secureStorage.set(KEY, JSON.stringify(session)) : secureStorage.remove(KEY));
  },
}));
