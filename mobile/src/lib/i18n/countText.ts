import type { Lang } from '@meezan/core/contracts/common/Lang';
import type { TextKey } from './types';
import { translate } from './translate';

export type CountUnit = 'day' | 'month' | 'year' | 'stock' | 'fund' | 'payment' | 'question' | 'expense' | 'share';

/** Counted words. Arabic has four forms (one, two, few, many), English two; forms are split by "/". */
export function countText(lang: Lang, unit: CountUnit, n: number): string {
  const forms = translate(lang, `count.${unit}` as TextKey, { n }).split('/');
  const rest = Math.abs(n) % 100;
  const at = lang === 'en' ? (n === 1 ? 0 : 1) : n === 1 ? 0 : n === 2 ? 1 : rest >= 3 && rest <= 10 ? 2 : 3;
  return (forms[at] ?? forms[forms.length - 1] ?? '').trim();
}
