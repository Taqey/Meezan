import { useEffect, useState } from 'react';
import { useReducedMotion } from 'react-native-reanimated';

/** 0 to 1 with a soft landing, started again whenever `key` changes. For drawings that change shape. */
export function useTween(key: string, duration = 460): number {
  const still = useReducedMotion();
  const [state, setState] = useState({ key: still ? key : '', at: still ? 1 : 0 });
  useEffect(() => {
    if (still) return;
    let frame = 0;
    const start = performance.now();
    const step = (now: number) => {
      const p = Math.min(1, Math.max(0, (now - start) / duration));
      setState({ key, at: 1 - (1 - p) ** 3 });
      if (p < 1) frame = requestAnimationFrame(step);
    };
    frame = requestAnimationFrame(step);
    return () => cancelAnimationFrame(frame);
  }, [duration, key, still]);
  return still ? 1 : state.key === key ? state.at : 0;
}
