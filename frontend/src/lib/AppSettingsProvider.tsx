'use client';

import React, { useEffect, useState } from 'react';
import { getDictionary } from '@meezan/core/i18n/getDictionary';
import type { Locale } from '@meezan/core/i18n/Locale';
import { AppSettingsContext, type AppSettingsContextValue } from './appSettingsContext';

export function AppSettingsProvider({ children }: { children: React.ReactNode }) {
  const [locale, setLocale] = useState<Locale>('ar');
  const [theme, setTheme] = useState<'dark' | 'light'>('dark');
  const [privacyMode, setPrivacyMode] = useState(false);

  useEffect(() => {
    const root = document.documentElement;
    root.lang = locale;
    root.dir = locale === 'ar' ? 'rtl' : 'ltr';
    root.setAttribute('data-theme', theme);
  }, [locale, theme]);

  const value: AppSettingsContextValue = {
    locale,
    theme,
    privacyMode,
    dict: getDictionary(locale),
    toggleLocale: () => setLocale((prev) => (prev === 'ar' ? 'en' : 'ar')),
    toggleTheme: () => setTheme((prev) => (prev === 'dark' ? 'light' : 'dark')),
    togglePrivacyMode: () => setPrivacyMode((prev) => !prev),
  };

  return (
    <AppSettingsContext.Provider value={value}>
      {children}
    </AppSettingsContext.Provider>
  );
}
