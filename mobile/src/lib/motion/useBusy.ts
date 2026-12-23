import { useCallback, useEffect, useRef, useState } from 'react';

type Phase = 'idle' | 'busy' | 'done';

/**
 * Runs an action behind a button: busy, then a short check, then `after`.
 * A failure brings the button back and is handed to `failed`.
 */
export function useBusy() {
  const [phase, setPhase] = useState<Phase>('idle');
  const alive = useRef(true);
  useEffect(() => {
    alive.current = true;
    return () => { alive.current = false; };
  }, []);
  const run = useCallback(async <T,>(work: () => Promise<T>, after: (result: T) => void, failed?: (error: unknown) => void) => {
    setPhase('busy');
    try {
      const result = await work();
      if (!alive.current) return;
      setPhase('done');
      setTimeout(() => {
        after(result);
        if (alive.current) setPhase('idle');
      }, 380);
    } catch (error) {
      if (!alive.current) return;
      setPhase('idle');
      failed?.(error);
    }
  }, []);
  return { phase, run };
}
