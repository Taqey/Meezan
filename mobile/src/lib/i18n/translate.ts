import type { Lang } from '@meezan/core/contracts/common/Lang';
import { formatNumber } from '@/lib/format/formatNumber';
import { ar } from './ar';
import { en } from './en';
import { isolate } from './isolate';
import type { TextKey } from './types';

export type TextParams = Record<string, string | number>;

const LATIN = /[A-Za-z]/;
const ARABIC = /[\u0600-\u06FF]/;

/** Fills {name} places. Numbers are formatted and isolated; strings are inserted as they are. */
export function translate(lang: Lang, key: TextKey, params?: TextParams): string {
  const source: string = lang === 'ar' ? ar[key] : en[key];
  const text = params
    ? source.replace(/\{(\w+)\}/g, (whole, name: string) => {
        const value = params[name];
        return value === undefined ? whole : typeof value === 'number' ? isolate(formatNumber(value)) : value;
      })
    : source;
  const first = [...text].find((c) => LATIN.test(c) || ARABIC.test(c));
  if (!first) return text;
  // The paragraph direction follows the first strong letter, so it is pinned to the language.
  return lang === 'ar' ? (LATIN.test(first) ? `\u200F${text}` : text) : ARABIC.test(first) ? `\u200E${text}` : text;
}
