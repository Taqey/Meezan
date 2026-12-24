import type { ChartEventDto } from '@meezan/core/contracts/market/ChartEventDto';
import type { StockDividendDto } from '@meezan/core/contracts/market/StockDividendDto';
import { addDays } from '@meezan/core/money/dates/addDays';
import { cairoToday } from '@/lib/dates/cairoToday';

type Paid = Pick<StockDividendDto, 'exDay' | 'amount' | 'paidOn'>;

/** Seen on 2026-12-24, except that the coming one always lies four days ahead. */
const paid: Record<string, Paid[]> = {
  COMI: [{ exDay: '2026-04-07', amount: 6, paidOn: '2026-04-09' }],
  EFIH: [{ exDay: '2026-06-25', amount: 0.119, paidOn: '2026-06-29' }],
};
const splits: Record<string, ChartEventDto[]> = {
  COMI: [{ t: '2025-12-08', kind: 'split', ratio: 0.9091 }],
  JUFO: [{ t: '2025-10-28', kind: 'split', ratio: 0.8 }, { t: '2026-07-28', kind: 'split', ratio: 0.8 }],
};
const coming = (): Paid => ({ exDay: addDays(cairoToday(), 4), amount: 0.1137, paidOn: addDays(cairoToday(), 6) });

const dividends = (ticker: string): Paid[] => [...(ticker === 'EFIH' ? [coming()] : []), ...(paid[ticker] ?? [])];

export function dividendsOf(ticker: string, price?: number): StockDividendDto[] | undefined {
  const list = dividends(ticker);
  return list.length ? list.map((x) => ({ ...x, yieldPct: price ? Math.round((x.amount / price) * 1000) / 10 : undefined })) : undefined;
}

export function eventsOf(ticker: string, from: string, to: string): ChartEventDto[] | undefined {
  const list = [...(splits[ticker] ?? []), ...dividends(ticker).map((x): ChartEventDto => ({ t: x.exDay, kind: 'dividend', amount: x.amount }))].filter((e) => e.t >= from && e.t <= to).sort((a, b) => a.t.localeCompare(b.t));
  return list.length ? list : undefined;
}

export const comingOf = (ticker: string): (Paid & { firstSeenOn: string }) | undefined => (ticker === 'EFIH' ? { ...coming(), firstSeenOn: addDays(cairoToday(), -1) } : undefined);
