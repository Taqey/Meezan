'use client';

import type { ConstituentLite, IndexRow } from '@/components/markets/types';
import { MarketsIndicesView } from '@/components/markets/MarketsIndicesSectorsView';
import type { SortDir } from '@/lib/stock-valuation';
import type { TreemapItem } from '@/lib/treemap';

interface MarketsIndicesTabSectionProps {
  view: 'treemap' | 'table';
  loading: boolean;
  isPending: boolean;
  search: string;
  selectedTreemapIndex: IndexRow | null;
  onSelectTreemapIndex: (idx: IndexRow | null) => void;
  indexTreemapItems: TreemapItem<IndexRow>[];
  indexDrilldownItems: TreemapItem<ConstituentLite>[];
  loadingIndexCode: string | null;
  onEnsureIndexData: (code: string) => void;
  onOpenIndexInStocks: (code: string) => void;
  sortedIndices: IndexRow[];
  indexSort: { field: 'name' | 'code' | 'value' | 'changePct' | 'count'; dir: SortDir };
  onIndexSortChange: (
    field: 'name' | 'code' | 'value' | 'changePct' | 'count',
    defaultDir: SortDir
  ) => void;
}

export function MarketsIndicesTabSection(props: MarketsIndicesTabSectionProps) {
  return <MarketsIndicesView {...props} />;
}
