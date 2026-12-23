import { useEffect, useId } from 'react';
import type { ReactNode } from 'react';
import { usePortals } from './portalStore';

/** Draws its children above every screen, inside the same language direction. */
export function Portal({ children }: { children: ReactNode }) {
  const id = useId();
  const put = usePortals((s) => s.put);
  const drop = usePortals((s) => s.drop);
  useEffect(() => { put(id, children); }, [children, id, put]);
  useEffect(() => () => drop(id), [drop, id]);
  return null;
}
