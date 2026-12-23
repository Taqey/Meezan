'use client';

import { useContext } from 'react';
import { AppSettingsContext, type AppSettingsContextValue } from './appSettingsContext';

export function useAppSettings(): AppSettingsContextValue {
  const ctx = useContext(AppSettingsContext);
  if (!ctx) {
    throw new Error('useAppSettings must be used inside AppSettingsProvider');
  }
  return ctx;
}
