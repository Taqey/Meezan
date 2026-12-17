'use client';

import { motion } from 'framer-motion';
import { MarketTreemap } from '@/components/MarketTreemap';
import type { TreemapItem } from '@/lib/treemap';
import type { SortDir } from '@/lib/stock-valuation';
import type { SectorRow, StockRow } from '../types';
import { SectorsTableSkeletonRows, SortableTh } from '../MarketsTableParts';

interface MarketsSectorsTabSectionProps {
  view: 'treemap' | 'table';
  loading: boolean;
  isPending: boolean;
  search: string;
  selectedTreemapSector: string | null;
  onSelectTreemapSector: (name: string | null) => void;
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

export function MarketsSectorsTabSection({
  view,
  loading,
  isPending,
  search,
  selectedTreemapSector,
  onSelectTreemapSector,
  allStocksLoaded,
  sectorTreemapItems,
  sectorDrilldownItems,
  onEnsureAllStocks,
  onOpenSectorInStocks,
  onSwitchToTreemap,
  sortedSectors,
  sectorSort,
  onSectorSortChange,
}: MarketsSectorsTabSectionProps) {
  if (view === 'treemap') {
    if (selectedTreemapSector) {
      return (
        <MarketTreemap
          loading={!allStocksLoaded}
          items={sectorDrilldownItems}
          layoutKey={`sec-drill-${selectedTreemapSector}-${sectorDrilldownItems.length}-${search.trim()}`}
          breadcrumbs={[
            { label: 'كل القطاعات', onClick: () => onSelectTreemapSector(null) },
            { label: selectedTreemapSector },
          ]}
          title={`خريطة أسهم قطاع ${selectedTreemapSector}`}
          subtitle="اضغط على أي سهم لفتح صفحته التحليلية الكاملة"
          emptyMessage="لا توجد أسهم مطابقة داخل هذا القطاع."
          headerAction={
            <button
              type="button"
              onClick={() => onOpenSectorInStocks(selectedTreemapSector)}
              className="px-3 py-1.5 rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] border border-[var(--accent)]/30 text-[12px] font-bold cursor-pointer hover:opacity-90"
            >
              عرض في جدول الأسهم
            </button>
          }
        />
      );
    }

    return (
      <MarketTreemap
        loading={loading}
        items={sectorTreemapItems}
        layoutKey={`sectors-map-${sectorTreemapItems.length}-${search.trim()}`}
        title="الخريطة الحرارية لقطاعات البورصة المصرية"
        subtitle="اضغط على أي قطاع لفتح الخريطة الحرارية للأسهم المدرجة به"
        onSelectItem={(item) => {
          onEnsureAllStocks();
          onSelectTreemapSector(item.label);
        }}
      />
    );
  }

  return (
    <table className="w-full table-fixed lg:table-auto border-collapse text-[12px] sm:text-[13.5px]">
      <thead>
        <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[11px] sm:text-[12px] text-[var(--ink-muted)]">
          <SortableTh label="القطاع" active={sectorSort.field === 'name'} dir={sectorSort.dir} onClick={() => onSectorSortChange('name', 'asc')} />
          <SortableTh
            label="عدد الأسهم"
            active={sectorSort.field === 'count'}
            dir={sectorSort.dir}
            className="w-[78px] sm:w-auto"
            onClick={() => onSectorSortChange('count', 'desc')}
          />
          <SortableTh
            label="نسبة التوافق"
            active={sectorSort.field === 'compliance'}
            dir={sectorSort.dir}
            className="w-[82px] sm:w-auto"
            onClick={() => onSectorSortChange('compliance', 'desc')}
          />
        </tr>
      </thead>
      <motion.tbody
        key={`sectors-${loading || isPending ? 'sk' : 'data'}-${sectorSort.field}:${sectorSort.dir}-${search.trim()}`}
        initial={{ opacity: 0, y: 14, scale: 0.995 }}
        animate={{ opacity: 1, y: 0, scale: 1 }}
        transition={{ duration: 0.32, ease: [0.16, 1, 0.3, 1] }}
      >
        {(loading || isPending) && <SectorsTableSkeletonRows rows={8} />}
        {!loading &&
          !isPending &&
          sortedSectors.map((sec) => {
            const count = sec.stocksCount ?? sec.stockCount;
            const compliance = sec.complianceRatePct ?? sec.shariahCompliancePct;
            return (
              <tr
                key={sec.id}
                onClick={() => onSwitchToTreemap(sec.nameAr)}
                className="border-b border-[var(--border)] last:border-b-0 hover:bg-[var(--surface-subtle)] cursor-pointer transition-colors"
              >
                <td className="py-2.5 px-2.5 sm:py-3 sm:px-4 text-start font-bold truncate">{sec.nameAr}</td>
                <td className="py-2.5 px-2 sm:py-3 sm:px-4 text-start">
                  <span className="num-ltr">{count ?? '—'}</span>
                </td>
                <td className="py-2.5 px-2 sm:py-3 sm:px-4 text-start">
                  <span className="num-ltr">{compliance != null ? `${compliance}%` : '—'}</span>
                </td>
              </tr>
            );
          })}
      </motion.tbody>
    </table>
  );
}
