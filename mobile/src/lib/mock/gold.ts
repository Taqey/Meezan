import type { ChartDto } from '@meezan/core/contracts/market/ChartDto';
import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';
import type { GoldDto } from '@meezan/core/contracts/market/GoldDto';
import type { SavingsBody } from '@meezan/core/contracts/money/SavingsBody';
import { GOLD_KARATS, goldPrice, POUND_GRAMS } from '@meezan/core/gold/goldPrices';
import { goldValue } from '@meezan/core/gold/goldValue';
import { addDays } from '@meezan/core/money/dates/addDays';
import { roundMoney } from '@meezan/core/money/roundMoney';
import { GOLD_DAYS, GOLD_FROM } from './data/goldHistory';

/** What the page of the source said on the evening of 24 December 2026. */
export const GOLD = { gold21: 5625, gold24: 6428.57, goldOn: '2026-12-24', goldSource: 'iSagha', goldBuy21: 5575, goldAt: '2026-12-24T18:44:27Z' } as const;

const SPAN: Partial<Record<ChartRange, number>> = { week: 7, month: 30 };

export const goldNow = (): GoldDto => ({
  source: GOLD.goldSource, on: GOLD.goldOn, at: GOLD.goldAt, historyFrom: GOLD_FROM, pastUntil: '2026-12-23', pastSource: 'gold-price-today.com', chartRanges: ['day', 'week', 'month'],
  karats: GOLD_KARATS.map((karat) => ({ karat, sell: roundMoney(goldPrice(GOLD.gold21, karat)), buy: roundMoney(goldPrice(GOLD.goldBuy21, karat)) })), poundSell: GOLD.gold21 * POUND_GRAMS, poundBuy: GOLD.goldBuy21 * POUND_GRAMS,
});

export function goldChart(range: ChartRange): ChartDto | undefined {
  const span = SPAN[range];
  if (!span) return undefined;
  const v = GOLD_DAYS.slice(-span - 1);
  const skipped = GOLD_DAYS.length - v.length;
  return { range, changePct: Math.round(((v[v.length - 1] ?? 0) / (v[0] ?? 1) - 1) * 1000) / 10, low: Math.min(...v), high: Math.max(...v), t: v.map((_, i) => addDays(GOLD_FROM, skipped + i)), v: [...v] };
}

/** Gold by weight is worth what the shop pays; the amount that was sent is not used. */
export const priced = <T extends SavingsBody>(x: T): T => (x.grams !== undefined && x.karat ? { ...x, amount: goldValue(x.grams, x.karat, GOLD.goldBuy21) } : x);

/** Takes money out (negative) or puts it back, and the same share of the grams with it. */
export function changed<T extends SavingsBody>(x: T, by: number): T {
  const amount = roundMoney(x.amount + by);
  return x.grams === undefined || !x.karat ? { ...x, amount } : { ...x, amount, grams: Math.round((amount / goldValue(1, x.karat, GOLD.goldBuy21)) * 1000) / 1000 };
}
