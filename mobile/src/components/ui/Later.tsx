import { startTransition, useEffect, useState } from 'react';
import type { ReactNode } from 'react';

/** What lies below the first screenful. The top of the page is shown first, and this follows right after without holding a tap back. */
export function Later({ children }: { children: ReactNode }) {
  const [ready, setReady] = useState(false);
  useEffect(() => {
    const timer = setTimeout(() => startTransition(() => setReady(true)), 80);
    return () => clearTimeout(timer);
  }, []);
  return ready ? children : null;
}
