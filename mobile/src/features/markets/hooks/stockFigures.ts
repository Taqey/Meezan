import type { StockDetailDto } from '@meezan/core/contracts/market/StockDetailDto';

export type FigureKey = 'pe' | 'peg' | 'pb' | 'eps' | 'earnings' | 'revenue' | 'bvps' | 'cap' | 'fairPeg' | 'fairGraham';

/** The short Latin name people know the figure by. */
export const figureCode: Partial<Record<FigureKey, string>> = { pe: 'P/E', peg: 'PEG', pb: 'P/B', eps: 'EPS', bvps: 'BVPS' };

export const figureKeys = ['pe', 'peg', 'pb', 'eps', 'earnings', 'revenue', 'bvps', 'cap'] as const satisfies readonly FigureKey[];

export function figureOf(stock: StockDetailDto, key: FigureKey): number | undefined {
  switch (key) {
    case 'earnings': return stock.earningsGrowth;
    case 'revenue': return stock.revenueGrowth;
    case 'cap': return stock.marketCap;
    case 'fairPeg': return stock.fair.find((f) => f.method === 'peg')?.value;
    case 'fairGraham': return stock.fair.find((f) => f.method === 'graham')?.value;
    default: return stock[key];
  }
}
