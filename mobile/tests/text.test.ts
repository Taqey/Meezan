import { countText } from '@/lib/i18n/countText';
import { ar } from '@/lib/i18n/ar';
import { en } from '@/lib/i18n/en';
import { translate } from '@/lib/i18n/translate';
import { formatNumber } from '@/lib/format/formatNumber';
import { formatPercent } from '@/lib/format/formatPercent';
import { parseNumber } from '@/lib/format/parseNumber';
import { typeDigit } from '@/components/ui/typeDigit';

const bare = (text: string) => text.replace(/[\u2066-\u2069\u200E\u200F]/g, '');

describe('texts', () => {
  it('has the same keys and the same places in both languages', () => {
    expect(Object.keys(en)).toEqual(Object.keys(ar));
    const places = (text: string) => [...new Set(text.match(/\{\w+\}/g) ?? [])].sort();
    for (const key of Object.keys(ar) as (keyof typeof ar)[]) expect([key, places(en[key])]).toEqual([key, places(ar[key])]);
  });

  it('counts in Arabic with four forms and in English with two', () => {
    expect([1, 2, 5, 11, 100].map((n) => bare(countText('ar', 'day', n)))).toEqual(['يوم واحد', 'يومين', '5 أيام', '11 يوم', '100 يوم']);
    expect([1, 2].map((n) => bare(countText('en', 'day', n)))).toEqual(['1 day', '2 days']);
  });

  it('isolates numbers inside a sentence', () => {
    expect(translate('ar', 'chart.low', { n: -1234.5 })).toContain('\u2066\u22121,234.5\u2069');
  });
});

describe('numbers', () => {
  it('formats and reads', () => {
    expect([formatNumber(1234567.891), formatNumber(-0.001), formatNumber(12.5), formatPercent(3, { sign: true })]).toEqual(['1,234,567.89', '0', '12.5', '+3%']);
    expect([parseNumber('١٢٫٥'), parseNumber('1,250 EGP'), parseNumber('x')]).toEqual([12.5, 1250, 0]);
  });

  it('types on the pad: a suggestion is replaced, seven digits at most', () => {
    expect([typeDigit(85, '9', true), typeDigit(85, '00'), typeDigit(85, 'del'), typeDigit(1234567, '1'), typeDigit(0, '000')]).toEqual([9, 8500, 8, 1234567, 0]);
  });
});
