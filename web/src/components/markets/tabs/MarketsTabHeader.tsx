'use client';

import { motion } from 'framer-motion';
import { LayoutGrid, Table2 } from 'lucide-react';
import type { TransitionStartFunction } from 'react';
import {
  AnimatedBarChartIcon,
  AnimatedLayersIcon,
  AnimatedPieChartIcon,
  AnimatedTrendingUpIcon,
} from '@/components/AnimatedIcons';
import { FundFilterPopover, FundSortMenu, type ShariahMode } from '@/components/FundEntityPicker';
import { SearchInput, SortMenu, StockFilterPopover } from '@/components/MarketControls';
import type { MarketTab } from '@/components/markets/types';
import {
  getBankFilterOptions,
  getManagerFilterOptions,
  type FundCategoryNodeId,
  type FundCategoryTreeNode,
  type FundEntitySelection,
} from '@/lib/fund-display';
import { EMPTY_STOCK_FILTERS, type SortDir, type StockFilterState, type StockSortField } from '@/lib/stock-valuation';

const MARKET_TABS = [
  { id: 'funds', label: 'الصناديق', icon: AnimatedPieChartIcon },
  { id: 'stocks', label: 'الأسهم', icon: AnimatedTrendingUpIcon },
  { id: 'indices', label: 'المؤشرات', icon: AnimatedBarChartIcon },
  { id: 'sectors', label: 'القطاعات', icon: AnimatedLayersIcon },
] as const;

interface MarketsTabHeaderProps {
  tab: MarketTab;
  hoveredTab: MarketTab | null;
  onHoverTab: (tab: MarketTab | null) => void;
  onSelectTab: (tab: MarketTab) => void;
  search: string;
  onSearchChange: (val: string) => void;
  startTransition: TransitionStartFunction;
  setPage: (page: number) => void;
  // Funds controls
  fundShariahMode: ShariahMode;
  onChangeFundShariah: (mode: ShariahMode) => void;
  selectedCategories: FundCategoryNodeId[];
  onToggleFundCategory: (id: FundCategoryNodeId) => void;
  fundCategoryTree: FundCategoryTreeNode[];
  selectedEntity: FundEntitySelection;
  onChangeFundEntity: (entity: FundEntitySelection) => void;
  onResetFundFilters: () => void;
  fundSort: { field: 'name' | 'price' | 'return1Y' | 'dailyChange'; dir: SortDir };
  onChangeFundSortField: (field: 'name' | 'price' | 'return1Y' | 'dailyChange') => void;
  onToggleFundSortDir: () => void;
  // Stocks controls
  shariahOnly: boolean;
  onToggleShariahOnly: (next: boolean) => void;
  stockFilters: StockFilterState;
  onChangeStockFilters: (updater: (prev: StockFilterState) => StockFilterState) => void;
  stockSectorFilterOptions: Array<{ label: string; count: number }>;
  stockIndexFilterOptions: Array<{ code: string; label: string; count?: number }>;
  onResetStockFilters: () => void;
  onOpenStockFilterData: () => void;
  stockSort: { field: StockSortField; dir: SortDir };
  onChangeStockSortField: (field: StockSortField) => void;
  onToggleStockSortDir: () => void;
  // Indices & Sectors controls
  indexSort: { field: 'name' | 'code' | 'value' | 'changePct' | 'count'; dir: SortDir };
  onChangeIndexSortField: (field: 'name' | 'code' | 'value' | 'changePct' | 'count') => void;
  onToggleIndexSortDir: () => void;
  sectorSort: { field: 'name' | 'count' | 'compliance'; dir: SortDir };
  onChangeSectorSortField: (field: 'name' | 'count' | 'compliance') => void;
  onToggleSectorSortDir: () => void;
  sectorsView: 'treemap' | 'table';
  onChangeSectorsView: (view: 'treemap' | 'table') => void;
  indicesView: 'treemap' | 'table';
  onChangeIndicesView: (view: 'treemap' | 'table') => void;
}

export function MarketsTabHeader(props: MarketsTabHeaderProps) {
  const { tab, hoveredTab, onHoverTab, onSelectTab, search, onSearchChange, startTransition, setPage } = props;

  return (
    <>
      <header className="mb-7">
        <h1 className="text-[clamp(26px,3.2vw,36px)] font-extrabold m-0 mb-2">
          محطة الأسواق المصرية
        </h1>
        <p className="text-[15px] text-[var(--ink-secondary)] m-0">
          قارن الصناديق جنباً إلى جنب، وتابع الأسهم والقيمة العادلة والتوافق الشرعي والمؤشرات والقطاعات.
        </p>
      </header>

      <div className="flex flex-col xl:flex-row xl:items-start justify-between gap-2.5 mb-3">
        <div className="grid grid-cols-4 w-full xl:w-auto xl:inline-flex shrink-0 gap-1 p-1 rounded-2xl bg-[var(--surface)] border border-[var(--border)]">
          {MARKET_TABS.map((t) => {
            const Icon = t.icon;
            const active = tab === t.id;
            const hovered = hoveredTab === t.id;
            return (
              <button
                key={t.id}
                type="button"
                onMouseEnter={() => onHoverTab(t.id)}
                onMouseLeave={() => onHoverTab(null)}
                onClick={() => onSelectTab(t.id)}
                className={`relative inline-flex items-center justify-center gap-1 sm:gap-1.5 px-1 sm:px-3.5 md:px-4 py-2 rounded-xl text-[10.5px] min-[375px]:text-[11.5px] sm:text-[13.5px] font-bold whitespace-nowrap cursor-pointer ${
                  active ? 'text-[var(--accent-fg)]' : 'text-[var(--ink-secondary)] hover:text-[var(--ink)]'
                }`}
              >
                {active && (
                  <motion.span
                    layoutId="markets-tab-pill"
                    transition={{ duration: 0.22, ease: [0.16, 1, 0.3, 1] }}
                    className="absolute inset-0 rounded-xl bg-[var(--accent)]"
                  />
                )}
                <Icon
                  hovered={hovered}
                  active={active}
                  className="w-3.5 h-3.5 sm:w-4 sm:h-4 shrink-0 relative z-10"
                />
                <span className="relative z-10">{t.label}</span>
              </button>
            );
          })}
        </div>

        <div className="flex flex-wrap items-center gap-2 w-full xl:w-auto xl:flex-1 xl:justify-end">
          <SearchInput
            value={search}
            onChange={(val) => {
              onSearchChange(val);
              setPage(1);
            }}
            placeholder="ابحث بالاسم أو الكود..."
            className="flex-1 min-w-[200px] xl:flex-initial xl:w-[230px] xl:focus-within:w-[285px]"
          />

          {tab === 'funds' && (
            <>
              <FundFilterPopover
                shariahMode={props.fundShariahMode}
                onChangeShariah={(mode) => {
                  startTransition(() => {
                    props.onChangeFundShariah(mode);
                    setPage(1);
                  });
                }}
                selectedCategories={props.selectedCategories}
                onToggleCategory={(id) => {
                  startTransition(() => {
                    props.onToggleFundCategory(id);
                    setPage(1);
                  });
                }}
                categoryTree={props.fundCategoryTree}
                selectedEntity={props.selectedEntity}
                onChangeEntity={(next) => {
                  startTransition(() => {
                    props.onChangeFundEntity(next);
                    setPage(1);
                  });
                }}
                banks={getBankFilterOptions()}
                managers={getManagerFilterOptions()}
                onResetAll={() => {
                  startTransition(() => {
                    props.onResetFundFilters();
                    setPage(1);
                  });
                }}
              />

              <FundSortMenu
                field={props.fundSort.field}
                dir={props.fundSort.dir}
                onChangeField={(field) => {
                  startTransition(() => {
                    props.onChangeFundSortField(field);
                    setPage(1);
                  });
                }}
                onToggleDir={() => {
                  startTransition(() => {
                    props.onToggleFundSortDir();
                    setPage(1);
                  });
                }}
              />
            </>
          )}

          {tab === 'stocks' && (
            <>
              <StockFilterPopover
                shariahOnly={props.shariahOnly}
                onToggleShariah={(next) => {
                  startTransition(() => {
                    props.onToggleShariahOnly(next);
                    setPage(1);
                  });
                }}
                filters={props.stockFilters}
                onChangeFilters={(updater) => {
                  startTransition(() => {
                    props.onChangeStockFilters(updater);
                    setPage(1);
                  });
                }}
                sectors={props.stockSectorFilterOptions}
                indices={props.stockIndexFilterOptions}
                onResetAll={() => {
                  startTransition(() => {
                    props.onToggleShariahOnly(false);
                    props.onChangeStockFilters(() => EMPTY_STOCK_FILTERS);
                    props.onResetStockFilters();
                    setPage(1);
                  });
                }}
                onOpenLoadData={props.onOpenStockFilterData}
              />

              <SortMenu
                field={props.stockSort.field ?? 'changePct'}
                dir={props.stockSort.dir}
                onChangeField={(val: string) => {
                  startTransition(() => {
                    props.onChangeStockSortField(val as StockSortField);
                    setPage(1);
                  });
                }}
                onToggleDir={() => {
                  startTransition(() => {
                    props.onToggleStockSortDir();
                    setPage(1);
                  });
                }}
                options={[
                  { value: 'changePct', label: 'التغير اليومي' },
                  { value: 'price', label: 'السعر' },
                  { value: 'fairValue', label: 'القيمة العادلة' },
                  { value: 'sector', label: 'القطاع' },
                  { value: 'ticker', label: 'الاسم' },
                ]}
              />
            </>
          )}

          {tab === 'indices' && (
            <SortMenu
              field={props.indexSort.field}
              dir={props.indexSort.dir}
              onChangeField={(val: string) =>
                props.onChangeIndexSortField(val as 'name' | 'code' | 'value' | 'changePct' | 'count')
              }
              onToggleDir={props.onToggleIndexSortDir}
              options={[
                { value: 'changePct', label: 'التغير اليومي' },
                { value: 'value', label: 'القيمة' },
                { value: 'count', label: 'عدد الأسهم' },
                { value: 'name', label: 'الاسم' },
                { value: 'code', label: 'الرمز' },
              ]}
            />
          )}

          {tab === 'sectors' && (
            <SortMenu
              field={props.sectorSort.field}
              dir={props.sectorSort.dir}
              onChangeField={(val: string) => props.onChangeSectorSortField(val as 'name' | 'count' | 'compliance')}
              onToggleDir={props.onToggleSectorSortDir}
              options={[
                { value: 'count', label: 'عدد الأسهم' },
                { value: 'compliance', label: 'نسبة الشرعية' },
                { value: 'name', label: 'الاسم' },
              ]}
            />
          )}

          {(tab === 'sectors' || tab === 'indices') && (
            <div className="h-[40px] inline-flex items-center gap-1 p-1 rounded-xl border border-[var(--border)] bg-[var(--surface)]">
              <button
                type="button"
                onClick={() => {
                  if (tab === 'sectors') props.onChangeSectorsView('treemap');
                  else props.onChangeIndicesView('treemap');
                }}
                className={`inline-flex items-center gap-1.5 px-2.5 py-1 rounded-lg text-[12px] font-bold cursor-pointer transition-colors ${
                  (tab === 'sectors' ? props.sectorsView : props.indicesView) === 'treemap'
                    ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                    : 'text-[var(--ink-secondary)] hover:text-[var(--ink)]'
                }`}
              >
                <LayoutGrid className="w-3.5 h-3.5" />
                <span>خريطة حرارية</span>
              </button>
              <button
                type="button"
                onClick={() => {
                  if (tab === 'sectors') props.onChangeSectorsView('table');
                  else props.onChangeIndicesView('table');
                }}
                className={`inline-flex items-center gap-1.5 px-2.5 py-1 rounded-lg text-[12px] font-bold cursor-pointer transition-colors ${
                  (tab === 'sectors' ? props.sectorsView : props.indicesView) === 'table'
                    ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                    : 'text-[var(--ink-secondary)] hover:text-[var(--ink)]'
                }`}
              >
                <Table2 className="w-3.5 h-3.5" />
                <span>جدول</span>
              </button>
            </div>
          )}
        </div>
      </div>
    </>
  );
}
