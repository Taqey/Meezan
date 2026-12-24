import { useIsFocused } from 'expo-router';
import { use, useState } from 'react';
import type { ReactNode } from 'react';
import { ThemeContext } from './ThemeProvider';

/** A covered page keeps its colours until it is seen again. Without this, one change of theme draws every open page at once. */
export function HoldTheme({ children }: { children: ReactNode }) {
  const live = use(ThemeContext);
  const seen = useIsFocused();
  const [held, setHeld] = useState(live);
  if (seen && held !== live) setHeld(live);
  return <ThemeContext value={seen ? live : held}>{children}</ThemeContext>;
}
