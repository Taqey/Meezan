'use client';

import type { SectorRow, StockRow } from '@/components/markets/types';
import { MarketsSectorsView } from '@/components/markets/MarketsIndicesSectorsView';
import type { SortDir } from '@/lib/stock-valuation';
import type { TreemapItem } from '@/lib/treemap';

interface MarketsSectorsTabSectionProps {
  view: 'treemap' | 'table';
  loading: boolean;
  isPending: boolean;
  search: string;
  selectedTreemapSector: string | null;
  onSelectTreemapSector: (secName: string | null) => void;
  allStocksLoaded: boolean;
  sectorTreemapItems: TreemapItem<SectorRow>[];
  sectorDrilldownItems: TreemapItem<StockRow>[];
  onEnsureAllStocks: () => void;
  onOpenSectorInStocks: (secName: string) => void;
  onSwitchToTreemap: (secName: string) => void;
  sortedSectors: SectorRow[];
  sectorSort: { field: 'name' | 'count' | 'compliance'; dir: SortDir };
  onSectorSortChange: (field: 'name' | 'count' | 'compliance', defaultDir: SortDir) => void;
}

export function MarketsSectorsTabSection(props: MarketsSectorsTabSectionProps) {
  return <MarketsSectorsView {...props} />;
}
