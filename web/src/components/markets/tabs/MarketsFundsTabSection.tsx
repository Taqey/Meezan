'use client';

import type { FundRow } from '@/components/markets/types';
import { MarketsFundsTable } from '@/components/markets/MarketsFundsTable';
import type { ShariahMode } from '@/components/FundEntityPicker';
import type { FundCategoryNodeId, FundEntitySelection } from '@/lib/fund-display';
import type { SortDir } from '@/lib/stock-valuation';
import type { EnrichedFundRow } from '@/hooks/markets/useMarketsFundsTab';

interface MarketsFundsTabSectionProps {
  displayedFunds: FundRow[];
  loading: boolean;
  isPending: boolean;
  fundShariahMode: ShariahMode;
  selectedCategories: FundCategoryNodeId[];
  selectedEntity: FundEntitySelection;
  fundSort: { field: 'name' | 'price' | 'return1Y' | 'dailyChange'; dir: SortDir };
  search: string;
  onSortChange: (field: 'name' | 'price' | 'return1Y' | 'dailyChange', defaultDir: SortDir) => void;
  compareIds: FundRow[];
  onToggleCompare: (fund: FundRow) => void;
  enrichedBySlug: Map<string, EnrichedFundRow>;
}

export function MarketsFundsTabSection({
  displayedFunds,
  loading,
  isPending,
  fundShariahMode,
  selectedCategories,
  selectedEntity,
  fundSort,
  search,
  onSortChange,
  compareIds,
  onToggleCompare,
  enrichedBySlug,
}: MarketsFundsTabSectionProps) {
  return (
    <MarketsFundsTable
      funds={displayedFunds}
      loading={loading}
      isPending={isPending}
      motionKey={`funds-${loading || isPending ? 'sk' : 'data'}-${fundShariahMode}-${selectedCategories.join(',')}-${selectedEntity ? `${selectedEntity.kind}:${selectedEntity.id}` : ''}-${fundSort.field}:${fundSort.dir}-${search.trim()}`}
      fundSort={fundSort}
      onSortChange={onSortChange}
      compareIds={compareIds}
      onToggleCompare={onToggleCompare}
      enrichedBySlug={enrichedBySlug}
    />
  );
}
