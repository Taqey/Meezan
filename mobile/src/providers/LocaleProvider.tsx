import type { Lang } from '@meezan/core/contracts/common/Lang';
import { createContext, useMemo } from 'react';
import type { ReactNode } from 'react';
import { View } from 'react-native';
import { countText } from '@/lib/i18n/countText';
import type { CountUnit } from '@/lib/i18n/countText';
import { translate } from '@/lib/i18n/translate';
import type { TextParams } from '@/lib/i18n/translate';
import type { TextKey } from '@/lib/i18n/types';
import { usePreferences } from '@/lib/preferences/preferencesStore';

export interface Locale {
  lang: Lang;
  rtl: boolean;
  t(key: TextKey, params?: TextParams): string;
  count(unit: CountUnit, n: number): string;
}

const make = (lang: Lang): Locale => ({
  lang,
  rtl: lang === 'ar',
  t: (key, params) => translate(lang, key, params),
  count: (unit, n) => countText(lang, unit, n),
});

export const LocaleContext = createContext<Locale>(make('ar'));

/**
 * The root view carries the direction, so changing the language mirrors the whole layout at once.
 * `direction` is the native (Yoga) way and `dir` the web one; no I18nManager and no restart.
 */
export function LocaleProvider({ children }: { children: ReactNode }) {
  const lang = usePreferences((s) => s.lang);
  const value = useMemo(() => make(lang), [lang]);
  const dir = value.rtl ? 'rtl' : 'ltr';
  return (
    <LocaleContext value={value}>
      <View {...{ dir, lang }} style={{ flex: 1, direction: dir }}>{children}</View>
    </LocaleContext>
  );
}
