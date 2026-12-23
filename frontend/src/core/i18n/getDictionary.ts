import { AR_DICTIONARY } from './ar';
import { EN_DICTIONARY } from './en';
import type { Locale } from './Locale';

export type Dictionary = typeof AR_DICTIONARY | typeof EN_DICTIONARY;

export function getDictionary(locale: Locale): Dictionary {
  return locale === 'en' ? EN_DICTIONARY : AR_DICTIONARY;
}
