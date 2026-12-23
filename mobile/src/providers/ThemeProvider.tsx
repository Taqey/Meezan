import { createContext, useMemo } from 'react';
import type { ReactNode } from 'react';
import { useColorScheme } from 'react-native';
import { usePreferences } from '@/lib/preferences/preferencesStore';
import { palette } from '@/lib/theme/palette';
import type { Palette } from '@/lib/theme/palette';

export interface Theme {
  c: Palette;
  dark: boolean;
}

export const ThemeContext = createContext<Theme>({ c: palette.light, dark: false });

export function ThemeProvider({ children }: { children: ReactNode }) {
  const choice = usePreferences((s) => s.theme);
  const system = useColorScheme();
  const dark = choice === 'dark' || (choice === 'system' && system === 'dark');
  const value = useMemo<Theme>(() => ({ c: dark ? palette.dark : palette.light, dark }), [dark]);
  return <ThemeContext value={value}>{children}</ThemeContext>;
}
