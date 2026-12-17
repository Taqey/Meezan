'use client';

import type { StockRow } from '@/components/markets/types';
import { MarketsStocksTable } from '@/components/markets/MarketsStocksTable';
import type { SortDir, StockFilterState, StockSortField, SwsStockMetrics } from '@/lib/stock-valuation';
import type { TvStockQuote } from '@/hooks/markets/markets-helpers';

interface MarketsStocksTabSectionProps {
  displayedStocks: StockRow[];
  loading: boolean;
  isPending: boolean;
  loadingIndexCode: string | null;
  shariahOnly: boolean;
  stockFilters: StockFilterState;
  stockSort: { field: StockSortField; dir: SortDir };
  search: string;
  onSortChange: (field: StockSortField, defaultDir: SortDir) => void;
  swsMap: Record<string, SwsStockMetrics>;
  tvLiveMap: Record<string, TvStockQuote>;
  favs: string[];
  onToggleFav: (ticker: string) => void;
}

export function MarketsStocksTabSection({
  displayedStocks,
  loading,
  isPending,
  loadingIndexCode,
  shariahOnly,
  stockFilters,
  stockSort,
  search,
  onSortChange,
  swsMap,
  tvLiveMap,
  favs,
  onToggleFav,
}: MarketsStocksTabSectionProps) {
  const isBusy =
    loading || isPending || (Boolean(stockFilters.indexCode) && loadingIndexCode === stockFilters.indexCode);

  return (
    <MarketsStocksTable
      stocks={displayedStocks}
      isBusy={isBusy}
      motionKey={`stocks-${isBusy ? 'sk' : 'data'}-${shariahOnly}-${stockSort.field ?? 'def'}:${stockSort.dir}-${JSON.stringify(stockFilters)}-${search.trim()}`}
      stockSort={stockSort}
      onSortChange={onSortChange}
      swsMap={swsMap}
      tvLiveMap={tvLiveMap}
      favs={favs}
      onToggleFav={onToggleFav}
    />
  );
}
