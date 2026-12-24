import { formatNumber } from '@/lib/format/formatNumber';
import { isolate } from '@/lib/i18n/isolate';

/** Small dividends are a few piasters, so four digits are kept. */
export const perShare = (amount: number): string => isolate(formatNumber(amount, 4));
