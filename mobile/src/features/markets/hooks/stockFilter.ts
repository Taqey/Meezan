import type { SizeBand } from '@meezan/core/contracts/market/SizeBand';
import type { StockQuery } from '@meezan/core/contracts/market/StockQuery';

/** Which part of the market the list is about; it is not a filter the user can remove. */
export interface StockScope {
  shariah?: boolean;
  sectorId?: number;
  index?: string;
}

export interface StockFilter {
  shariah: boolean;
  size: SizeBand[];
  fair?: 'below' | 'above';
  profit?: 'profit' | 'loss';
  index?: string;
  sectors: number[];
}

export const noFilter: StockFilter = { shariah: false, size: [], sectors: [] };

export const filterCount = (f: StockFilter): number => Number(f.shariah) + f.size.length + Number(!!f.fair) + Number(!!f.profit) + Number(!!f.index) + f.sectors.length;

/** The server's query for a scope, a filter and a search. */
export function stockQuery(scope: StockScope, f: StockFilter, q = ''): StockQuery {
  return {
    q: q.trim() || undefined,
    shariah: scope.shariah || f.shariah || undefined,
    sectorId: scope.sectorId === undefined ? (f.sectors.length ? f.sectors : undefined) : [scope.sectorId],
    index: scope.index ?? f.index,
    size: f.size.length ? f.size : undefined,
    fair: f.fair,
    profit: f.profit,
  };
}
