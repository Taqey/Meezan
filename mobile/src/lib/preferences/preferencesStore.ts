import type { UserSettingsDto } from '@meezan/core/contracts/account/UserSettingsDto';
import { getLocales } from 'expo-localization';
import { create } from 'zustand';
import { kv } from '@/lib/storage/kv';

const KEY = 'preferences';

/** First run follows the phone's language and appearance. */
const initial = (): UserSettingsDto => {
  const defaults: UserSettingsDto = {
    lang: getLocales()[0]?.languageCode === 'en' ? 'en' : 'ar',
    theme: 'system', hideAmounts: false, notifyDueDates: true, notifyOverspend: true, notifyPayday: true,
  };
  try {
    return { ...defaults, ...(JSON.parse(kv.get(KEY) ?? '{}') as Partial<UserSettingsDto>) };
  } catch {
    return defaults;
  }
};

interface PreferencesState extends UserSettingsDto {
  update(change: Partial<UserSettingsDto>): void;
}

/** Language, appearance and choices of this phone. The profile screen also sends them to the server. */
export const usePreferences = create<PreferencesState>((set, get) => ({
  ...initial(),
  update: (change) => {
    set(change);
    const { update: _, ...values } = get();
    kv.set(KEY, JSON.stringify(values));
  },
}));
