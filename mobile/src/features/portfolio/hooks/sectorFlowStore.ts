import { create } from 'zustand';
import { userKv } from '@/lib/session/userKv';

const KEY = 'sectorFlow';

export interface SectorPick {
  /** The shares the user put side by side. */
  compared: string[];
  /** The one that goes on. Missing when nothing was decided, null when the sector was skipped. */
  kept?: { ticker: string; name: string } | null;
}

interface SectorFlow {
  sectors: Record<string, SectorPick>;
  change(sectorId: number, change: Partial<SectorPick>): void;
}

const saved = (): Record<string, SectorPick> => {
  try {
    return JSON.parse(userKv.get(KEY) ?? '{}') as Record<string, SectorPick>;
  } catch {
    return {};
  }
};

/** What was compared and kept in each sector. It stays on the phone, so leaving the page loses nothing. */
export const useSectorFlow = create<SectorFlow>((set, get) => ({
  sectors: saved(),
  change: (sectorId, change) => {
    const sectors = { ...get().sectors, [sectorId]: { compared: [], ...get().sectors[sectorId], ...change } };
    set({ sectors });
    userKv.set(KEY, JSON.stringify(sectors));
  },
}));

userKv.keep(KEY, () => useSectorFlow.setState({ sectors: saved() }), { cache: true });
