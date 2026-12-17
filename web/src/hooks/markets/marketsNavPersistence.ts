import type { MarketsNavSnapshot } from '../../components/markets/types';

export const MARKETS_NAV_STATE_KEY = 'meezan_markets_nav_state_v1';
export const MARKETS_NAV_TTL_MS = 30 * 60 * 1000;

export function loadMarketsNavSnapshot(now = Date.now()): Partial<MarketsNavSnapshot> | null {
  if (typeof sessionStorage === 'undefined') return null;
  try {
    const raw = sessionStorage.getItem(MARKETS_NAV_STATE_KEY);
    if (!raw) return null;
    const saved = JSON.parse(raw) as Partial<MarketsNavSnapshot>;
    if (!saved || typeof saved.savedAt !== 'number') return null;
    if (now - saved.savedAt >= MARKETS_NAV_TTL_MS) return null;
    return saved;
  } catch {
    return null;
  }
}

export function saveMarketsNavSnapshot(snapshot: MarketsNavSnapshot): void {
  if (typeof sessionStorage === 'undefined') return;
  try {
    sessionStorage.setItem(MARKETS_NAV_STATE_KEY, JSON.stringify(snapshot));
  } catch {
    // ignore storage quota / privacy mode errors
  }
}
