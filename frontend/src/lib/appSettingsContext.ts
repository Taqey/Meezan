import { createContext } from 'react';
import type { Dictionary } from '@meezan/core/i18n/getDictionary';
import type { Locale } from '@meezan/core/i18n/Locale';

export interface AppSettingsContextValue {
  locale: Locale;
  theme: 'dark' | 'light';
  privacyMode: boolean;
  dict: Dictionary;
  toggleLocale: () => void;
  toggleTheme: () => void;
  togglePrivacyMode: () => void;
}

export const AppSettingsContext = createContext<AppSettingsContextValue | null>(null);
