'use client';

import React from 'react';
import Link from 'next/link';
import { motion } from 'framer-motion';
import { ChevronLeft } from 'lucide-react';
import { MarketTreemap } from '@/components/MarketTreemap';
import type { TreemapItem } from '@/lib/treemap';
import type { SortDir } from '@/lib/stock-valuation';
import type { IndexRow, SectorRow } from './types';
import { IndicesTableSkeletonRows, SectorsTableSkeletonRows, SortableTh } from './MarketsTableParts';

export function MarketsIndicesView({
  view,
  loading,
  isPending,
  search,
  selectedTreemapIndex,
  onSelectTreemapIndex,
  indexTreemapItems,
  indexDrilldownItems,
  loadingIndexCode,
  onOpenIndexInStocks,
  onEnsureIndexData,
  sortedIndices,
  indexSort,
  onIndexSortChange,
}: {
  view: 'treemap' | 'table';
  loading: boolean;
  isPending: boolean;
  search: string;
  selectedTreemapIndex: IndexRow | null;
  onSelectTreemapIndex: (idx: IndexRow | null) => void;
  indexTreemapItems: Array<TreemapItem & { meta?: IndexRow }>;
  indexDrilldownItems: TreemapItem[];
  loadingIndexCode: string | null;
  onOpenIndexInStocks: (code: string) => void;
  onEnsureIndexData: (code: string) => void;
  sortedIndices: IndexRow[];
  indexSort: { field: 'name' | 'code' | 'value' | 'changePct' | 'count'; dir: SortDir };
  onIndexSortChange: (field: 'name' | 'code' | 'value' | 'changePct' | 'count', defaultDir: SortDir) => void;
}) {
  if (view === 'treemap') {
    if (selectedTreemapIndex) {
      return (
        <MarketTreemap
          loading={loadingIndexCode === selectedTreemapIndex.code}
          items={indexDrilldownItems}
          layoutKey={`idx-drill-${selectedTreemapIndex.code}-${indexDrilldownItems.length}-${search.trim()}`}
          breadcrumbs={[
            { label: 'كل المؤشرات', onClick: () => onSelectTreemapIndex(null) },
            { label: selectedTreemapIndex.nameAr || selectedTreemapIndex.code },
          ]}
          title={`خريطة أسهم ${selectedTreemapIndex.nameAr || selectedTreemapIndex.code}`}
          subtitle="حجم كل مربع يمثل وزن السهم في المؤشر، واللون يمثل نسبة التغير اليومي"
          emptyMessage="لا توجد أسهم مطابقة داخل هذا المؤشر."
          headerAction={
            <div className="flex flex-wrap items-center gap-2">
              <button
                type="button"
                onClick={() => onOpenIndexInStocks(selectedTreemapIndex.code)}
                className="px-3 py-1.5 rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] border border-[var(--accent)]/30 text-[12px] font-bold cursor-pointer hover:opacity-90"
              >
                عرض في جدول الأسهم
              </button>
              <Link
                href={`/markets/indices/${encodeURIComponent(selectedTreemapIndex.code)}`}
                className="px-3 py-1.5 rounded-xl bg-[var(--bg)] text-[var(--ink)] border border-[var(--border)] text-[12px] font-bold no-underline hover:border-[var(--accent)]"
              >
                صفحة المؤشر
              </Link>
            </div>
          }
        />
      );
    }

    return (
      <MarketTreemap
        loading={loading}
        items={indexTreemapItems}
        layoutKey={`indices-map-${indexTreemapItems.length}-${search.trim()}`}
        title="الخريطة الحرارية لمؤشرات البورصة المصرية"
        subtitle="اضغط على أي مؤشر لعرض الخريطة الحرارية للأسهم المكونة له"
        onSelectItem={(item) => {
          const meta = (item as TreemapItem & { meta?: IndexRow }).meta;
          if (!meta) return;
          onEnsureIndexData(meta.code);
          onSelectTreemapIndex(meta);
        }}
      />
    );
  }

  return (
    <table className="w-full table-fixed lg:table-auto border-collapse text-[12px] sm:text-[13.5px]">
      <thead>
        <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[11px] sm:text-[12px] text-[var(--ink-muted)]">
          <SortableTh label="المؤشر" active={indexSort.field === 'name'} dir={indexSort.dir} onClick={() => onIndexSortChange('name', 'asc')} />
          <SortableTh
            label="الرمز"
            active={indexSort.field === 'code'}
            dir={indexSort.dir}
            className="w-[74px] sm:w-auto"
            onClick={() => onIndexSortChange('code', 'asc')}
          />
          <SortableTh
            label="القيمة"
            active={indexSort.field === 'value'}
            dir={indexSort.dir}
            className="hidden lg:table-cell"
            onClick={() => onIndexSortChange('value', 'desc')}
          />
          <SortableTh
            label="التغير %"
            active={indexSort.field === 'changePct'}
            dir={indexSort.dir}
            className="w-[68px] sm:w-auto"
            onClick={() => onIndexSortChange('changePct', 'desc')}
          />
          <SortableTh
            label="عدد الأسهم"
            active={indexSort.field === 'count'}
            dir={indexSort.dir}
            className="hidden lg:table-cell"
            onClick={() => onIndexSortChange('count', 'desc')}
          />
          <th className="w-[38px] sm:w-auto py-2.5 px-1 sm:py-3 sm:px-4"></th>
        </tr>
      </thead>
      <motion.tbody
        key={`indices-${loading || isPending ? 'sk' : 'data'}-${indexSort.field ?? 'def'}:${indexSort.dir}-${search.trim()}`}
        initial={{ opacity: 0, y: 14, scale: 0.995 }}
        animate={{ opacity: 1, y: 0, scale: 1 }}
        transition={{ duration: 0.32, ease: [0.16, 1, 0.3, 1] }}
      >
        {(loading || isPending) && <IndicesTableSkeletonRows rows={6} />}
        {!loading &&
          !isPending &&
          sortedIndices.map((i) => (
            <tr key={i.code} className="border-b border-[var(--border)] last:border-b-0 hover:bg-[var(--surface-subtle)]">
              <td className="py-2.5 px-2 sm:py-3 sm:px-4 text-start font-bold truncate">{i.nameAr}</td>
              <td className="py-2.5 px-1.5 sm:py-3 sm:px-4 text-start font-extrabold text-[var(--accent)] truncate">
                <span className="num-ltr">{i.code}</span>
              </td>
              <td className="py-3 px-4 text-start hidden lg:table-cell">
                <span className="num-ltr">{i.lastValue != null ? i.lastValue.toLocaleString('en-US', { maximumFractionDigits: 2 }) : '—'}</span>
              </td>
              <td className={`py-2.5 px-1.5 sm:py-3 sm:px-4 text-start font-bold whitespace-nowrap ${(i.changePct ?? 0) >= 0 ? 'text-[var(--good)]' : 'text-[var(--bad)]'}`}>
                <span className="num-ltr">{i.changePct != null ? `${i.changePct >= 0 ? '+' : ''}${i.changePct.toFixed(2)}%` : '—'}</span>
              </td>
              <td className="py-3 px-4 text-start hidden lg:table-cell">
                <span className="num-ltr">{i.constituentsCount ?? i.constituentCount ?? i.stockCount ?? '—'}</span>
              </td>
              <td className="py-2.5 px-1 sm:py-3 sm:px-4 text-end">
                <Link href={`/markets/indices/${encodeURIComponent(i.code)}`} className="inline-grid place-items-center w-7 h-7 sm:w-8 sm:h-8 rounded-lg text-[var(--ink-muted)]">
                  <ChevronLeft className="w-4 h-4" />
                </Link>
              </td>
            </tr>
          ))}
      </motion.tbody>
    </table>
  );
}

export function MarketsSectorsView({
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
}: {
  view: 'treemap' | 'table';
  loading: boolean;
  isPending: boolean;
  search: string;
  selectedTreemapSector: string | null;
  onSelectTreemapSector: (name: string | null) => void;
  allStocksLoaded: boolean;
  sectorTreemapItems: TreemapItem[];
  sectorDrilldownItems: TreemapItem[];
  onEnsureAllStocks: () => void;
  onOpenSectorInStocks: (secName: string) => void;
  onSwitchToTreemap: (secName: string) => void;
  sortedSectors: SectorRow[];
  sectorSort: { field: 'name' | 'count' | 'compliance'; dir: SortDir };
  onSectorSortChange: (field: 'name' | 'count' | 'compliance', defaultDir: SortDir) => void;
}) {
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
