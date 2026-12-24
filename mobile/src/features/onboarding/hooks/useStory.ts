import { useIsFocused } from 'expo-router';
import { useCallback, useEffect, useState } from 'react';
import { AppState } from 'react-native';
import { useReducedMotion } from 'react-native-reanimated';

/** Three slides that play by themselves and loop. Holding, swiping, tapping a segment or pausing takes over. */
export function useStory(count: number) {
  const still = useReducedMotion();
  const [at, setAt] = useState(0);
  const [way, setWay] = useState<1 | -1>(1);
  const [paused, setPaused] = useState(still);
  const [held, setHeld] = useState(false);
  // Nothing moves while another screen covers this one or the app is in the background.
  const focused = useIsFocused();
  const [active, setActive] = useState(true);
  useEffect(() => {
    const watch = AppState.addEventListener('change', (state) => setActive(state === 'active'));
    return () => watch.remove();
  }, []);
  const move = useCallback((by: 1 | -1) => { setWay(by); setAt((n) => (n + by + count) % count); }, [count]);
  const next = useCallback(() => move(1), [move]);
  return {
    at, way, paused, next, move,
    running: !paused && !held && focused && active,
    go: (index: number) => { setWay(index >= at ? 1 : -1); setAt(index); },
    toggle: () => setPaused(!paused),
    hold: () => setHeld(true),
    release: () => setHeld(false),
  };
}
